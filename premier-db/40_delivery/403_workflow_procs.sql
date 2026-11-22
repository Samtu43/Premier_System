/* =====================================================================
   PREMIER DATABASE - 403_workflow_procs.sql
   Owner  : Roel      Branch: delivery
   Purpose: Screen 8: PO status refresh, delivery_receive, delivery_request_resupply (+ t_receipt_line type)
   Needs  : 401, 402, 20_inventory/205 (calls usp_inventory_post_movement)
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF TYPE_ID('dbo.t_receipt_line') IS NULL
    CREATE TYPE dbo.t_receipt_line AS TABLE (
        po_detail_id INT PRIMARY KEY, quantity_received INT NOT NULL,
        quantity_damaged INT NOT NULL DEFAULT 0, condition_status VARCHAR(30) NULL, remarks VARCHAR(255) NULL);

GO

/* ===================== 5. SUPPLIER DELIVERS / CHECK AGAINST PO ===================== */
-- Recomputes PO status and closes replacement/shortage requests once the PO line is fully accepted
CREATE OR ALTER PROCEDURE usp_purchase_order_refresh_status @purchase_order_id INT
AS BEGIN SET NOCOUNT ON;
    DECLARE @outstanding INT = (SELECT COUNT(*) FROM purchase_order_details d
        WHERE d.purchase_order_id=@purchase_order_id
          AND d.quantity_ordered > ISNULL((SELECT SUM(x.quantity_accepted) FROM delivery_details x WHERE x.po_detail_id=d.po_detail_id),0));
    DECLARE @any INT = (SELECT COUNT(*) FROM delivery_details x JOIN purchase_order_details d ON d.po_detail_id=x.po_detail_id
                        WHERE d.purchase_order_id=@purchase_order_id);
    UPDATE purchase_orders
    SET status = CASE WHEN @outstanding = 0 THEN 'Completed' WHEN @any > 0 THEN 'Partially Delivered' ELSE status END
    WHERE purchase_order_id=@purchase_order_id AND status <> 'Cancelled';

    UPDATE r SET status='Fulfilled'
    FROM delivery_replacements r
    JOIN delivery_details dd ON dd.delivery_detail_id = r.delivery_detail_id
    JOIN purchase_order_details d ON d.po_detail_id = dd.po_detail_id
    WHERE d.purchase_order_id=@purchase_order_id AND r.status='Requested'
      AND d.quantity_ordered <= ISNULL((SELECT SUM(x.quantity_accepted) FROM delivery_details x WHERE x.po_detail_id=d.po_detail_id),0);
END
GO

-- One call per physical delivery (each re-delivery = new DR number: connector E loops back here).
-- Good items -> stock + reserved for the approved requisition; damaged -> replacement request; short -> shortage request.
CREATE OR ALTER PROCEDURE usp_delivery_receive
    @purchase_order_id INT, @dr_number VARCHAR(50), @received_by INT,
    @lines dbo.t_receipt_line READONLY, @remarks VARCHAR(255) = NULL
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
            IF NOT EXISTS (SELECT 1 FROM users WHERE user_id=@received_by AND role IN ('Warehouse','Admin') AND is_active=1)
                THROW 50600, 'Only Warehouse or Admin users can receive deliveries.', 1;
            DECLARE @supplier INT, @req INT;
            SELECT @supplier = po.supplier_id, @req = pr.requisition_id
            FROM purchase_orders po WITH (UPDLOCK)
            JOIN purchase_requests pr ON pr.purchase_request_id = po.purchase_request_id
            WHERE po.purchase_order_id=@purchase_order_id AND po.status IN ('Open','Partially Delivered');
            IF @supplier IS NULL THROW 50601, 'Purchase order not found or not open for delivery.', 1;
            IF NOT EXISTS (SELECT 1 FROM @lines) THROW 50602, 'No delivery lines supplied.', 1;
            IF EXISTS (SELECT 1 FROM @lines l
                       LEFT JOIN purchase_order_details d ON d.po_detail_id=l.po_detail_id AND d.purchase_order_id=@purchase_order_id
                       WHERE d.po_detail_id IS NULL)
                THROW 50603, 'A delivered line is not on this purchase order.', 1;
            IF EXISTS (SELECT 1 FROM @lines WHERE quantity_received <= 0 OR quantity_damaged < 0 OR quantity_damaged > quantity_received)
                THROW 50604, 'Invalid received/damaged quantities.', 1;

            -- check the materials/tools against the PO
            DECLARE @calc TABLE (po_detail_id INT PRIMARY KEY, item_id INT, ordered INT, prior_qty INT,
                                 received INT, damaged INT, accepted INT, qty_short INT,
                                 condition_status VARCHAR(30), remarks VARCHAR(255));
            INSERT @calc
            SELECT l.po_detail_id, d.item_id, d.quantity_ordered, pa.prior_qty,
                   l.quantity_received, l.quantity_damaged, l.quantity_received - l.quantity_damaged,
                   CASE WHEN d.quantity_ordered - pa.prior_qty - l.quantity_received > 0
                        THEN d.quantity_ordered - pa.prior_qty - l.quantity_received ELSE 0 END,
                   ISNULL(l.condition_status, CASE WHEN l.quantity_damaged > 0 THEN 'Damaged' ELSE 'Good' END), l.remarks
            FROM @lines l
            JOIN purchase_order_details d ON d.po_detail_id = l.po_detail_id
            CROSS APPLY (SELECT ISNULL(SUM(x.quantity_accepted),0) AS prior_qty
                         FROM delivery_details x WHERE x.po_detail_id = l.po_detail_id) pa;
            IF EXISTS (SELECT 1 FROM @calc WHERE prior_qty + accepted > ordered)
                THROW 50605, 'Over-delivery: accepted quantity would exceed the quantity ordered.', 1;

            DECLARE @n INT = NEXT VALUE FOR seq_receiving_memo_no;
            DECLARE @rm VARCHAR(30) = 'RM-' + CAST(YEAR(GETDATE()) AS CHAR(4)) + '-' + RIGHT('00000' + CAST(@n AS VARCHAR(10)), 5);
            INSERT deliveries(purchase_order_id, dr_number, rm_number, received_by, remarks)
            VALUES (@purchase_order_id, @dr_number, @rm, @received_by, @remarks);
            DECLARE @delivery_id INT = CAST(SCOPE_IDENTITY() AS INT);

            INSERT delivery_details(delivery_id, po_detail_id, quantity_received, quantity_accepted,
                                    quantity_damaged, quantity_short, condition_status, remarks)
            SELECT @delivery_id, po_detail_id, received, accepted, damaged, qty_short, condition_status, remarks FROM @calc;

            -- update the inventory (quantity) and reserve for the approved requisition
            DECLARE @dd INT, @item INT, @acc INT, @rdid INT, @need INT;
            DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
                SELECT dd.delivery_detail_id, k.item_id, k.accepted
                FROM delivery_details dd JOIN @calc k ON k.po_detail_id = dd.po_detail_id
                WHERE dd.delivery_id=@delivery_id AND k.accepted > 0;
            OPEN cur; FETCH NEXT FROM cur INTO @dd, @item, @acc;
            WHILE @@FETCH_STATUS = 0
            BEGIN
                EXEC usp_inventory_post_movement @item, @acc, 'RECEIPT', @dd, NULL, @received_by;
                SET @rdid = NULL; SET @need = 0;
                SELECT @rdid = p.requisition_detail_id, @need = p.shortfall_qty
                FROM v_requisition_line_progress p JOIN requisitions r ON r.requisition_id = p.requisition_id
                WHERE p.requisition_id=@req AND p.item_id=@item
                  AND r.status_id IN (dbo.fn_req_status_id('For Procurement'), dbo.fn_req_status_id('Partially Fulfilled'));
                IF @rdid IS NOT NULL AND @need > 0
                    UPDATE requisition_details
                    SET reserved_qty = reserved_qty + CASE WHEN @acc < @need THEN @acc ELSE @need END
                    WHERE requisition_detail_id=@rdid;
                FETCH NEXT FROM cur INTO @dd, @item, @acc;
            END
            CLOSE cur; DEALLOCATE cur;

            UPDATE requisitions                                              -- everything reserved -> ready to distribute
            SET status_id=dbo.fn_req_status_id('Reserved'), updated_at=GETDATE(), updated_by=@received_by
            WHERE requisition_id=@req AND status_id=dbo.fn_req_status_id('For Procurement')
              AND NOT EXISTS (SELECT 1 FROM v_requisition_line_progress WHERE requisition_id=@req AND shortfall_qty > 0);

            -- "request replacement" (damaged) and "request delivery of shortage"
            INSERT delivery_replacements(delivery_detail_id, supplier_id, request_type, replacement_quantity, remarks)
            SELECT delivery_detail_id, @supplier, 'Replacement', quantity_damaged, 'Auto-requested on ' + @rm
            FROM delivery_details WHERE delivery_id=@delivery_id AND quantity_damaged > 0
            UNION ALL
            SELECT delivery_detail_id, @supplier, 'Shortage', quantity_short, 'Auto-requested on ' + @rm
            FROM delivery_details WHERE delivery_id=@delivery_id AND quantity_short > 0;

            UPDATE deliveries SET delivery_status = CASE
                WHEN EXISTS (SELECT 1 FROM delivery_details WHERE delivery_id=@delivery_id AND quantity_damaged > 0) THEN 'With Damage'
                WHEN EXISTS (SELECT 1 FROM purchase_order_details d WHERE d.purchase_order_id=@purchase_order_id
                             AND d.quantity_ordered > ISNULL((SELECT SUM(x.quantity_accepted) FROM delivery_details x WHERE x.po_detail_id=d.po_detail_id),0))
                     THEN 'Partial'
                ELSE 'Complete' END
            WHERE delivery_id=@delivery_id;

            EXEC usp_purchase_order_refresh_status @purchase_order_id;
        COMMIT;
        SELECT @delivery_id AS delivery_id, @rm AS rm_number;
    END TRY
    BEGIN CATCH IF @@TRANCOUNT > 0 ROLLBACK; THROW; END CATCH
END
GO

-- Manual request (e.g. damage found after receiving). Receiving already auto-creates the normal ones.
CREATE OR ALTER PROCEDURE usp_delivery_request_resupply
    @delivery_detail_id INT, @request_type VARCHAR(20), @quantity INT, @requested_by INT, @remarks VARCHAR(255) = NULL
AS BEGIN SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM users WHERE user_id=@requested_by AND role IN ('Warehouse','Purchasing','Admin') AND is_active=1)
        THROW 50610, 'Only Warehouse, Purchasing or Admin users can request replacements/shortages.', 1;
    IF @request_type NOT IN ('Replacement','Shortage') THROW 50611, 'Request type must be Replacement or Shortage.', 1;
    DECLARE @supplier INT, @limit INT;
    SELECT @supplier = po.supplier_id,
           @limit = CASE WHEN @request_type='Replacement' THEN dd.quantity_damaged ELSE dd.quantity_short END
    FROM delivery_details dd
    JOIN deliveries d ON d.delivery_id = dd.delivery_id
    JOIN purchase_orders po ON po.purchase_order_id = d.purchase_order_id
    WHERE dd.delivery_detail_id=@delivery_detail_id;
    IF @limit IS NULL THROW 50612, 'Delivery line not found.', 1;
    DECLARE @already INT = (SELECT ISNULL(SUM(replacement_quantity),0) FROM delivery_replacements
                            WHERE delivery_detail_id=@delivery_detail_id AND request_type=@request_type AND status IN ('Requested','Fulfilled'));
    IF @quantity <= 0 OR @already + @quantity > @limit
        THROW 50613, 'Requested quantity exceeds the damaged/short quantity on this delivery line.', 1;
    INSERT delivery_replacements(delivery_detail_id, supplier_id, request_type, replacement_quantity, remarks)
    VALUES (@delivery_detail_id, @supplier, @request_type, @quantity, @remarks);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS replacement_id;
END
GO

/* LINQ-to-SQL wrapper: accepts line data as XML text because DBML cannot map TVPs. */
CREATE OR ALTER PROCEDURE usp_delivery_receive_linq
    @purchase_order_id INT, @dr_number VARCHAR(50), @received_by INT,
    @lines_xml NVARCHAR(MAX), @remarks VARCHAR(255) = NULL
AS BEGIN SET NOCOUNT ON;
    DECLARE @payload XML = TRY_CONVERT(XML, @lines_xml);
    IF @payload IS NULL THROW 50620, 'lines_xml must contain valid XML.', 1;

    DECLARE @lines dbo.t_receipt_line;
    INSERT @lines (po_detail_id, quantity_received, quantity_damaged, condition_status, remarks)
    SELECT n.value('(po_detail_id/text())[1]', 'INT'),
           n.value('(quantity_received/text())[1]', 'INT'),
           n.value('(quantity_damaged/text())[1]', 'INT'),
           NULLIF(n.value('(condition_status/text())[1]', 'VARCHAR(30)'), ''),
           NULLIF(n.value('(remarks/text())[1]', 'VARCHAR(255)'), '')
    FROM @payload.nodes('/lines/line') AS x(n);

    EXEC dbo.usp_delivery_receive
        @purchase_order_id=@purchase_order_id, @dr_number=@dr_number, @received_by=@received_by,
        @lines=@lines, @remarks=@remarks
    WITH RESULT SETS ((delivery_id INT, rm_number VARCHAR(30)));
END
GO
