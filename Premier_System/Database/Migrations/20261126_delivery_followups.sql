-- Delivery follow-up tracking. Run all batches on one connection and stop/rollback on errors.
USE PremierDB;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @lock_result INT;
EXEC @lock_result=sys.sp_getapplock @Resource='Premier.DeliveryFollowups',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=15000;
IF @lock_result<0 THROW 50700,'Unable to lock delivery follow-up migration.',1;
IF COL_LENGTH('dbo.delivery_replacements','received_quantity') IS NULL
    ALTER TABLE dbo.delivery_replacements ADD received_quantity INT NOT NULL CONSTRAINT df_followup_received DEFAULT(0) WITH VALUES;
IF COL_LENGTH('dbo.delivery_replacements','cancelled_by') IS NULL
    ALTER TABLE dbo.delivery_replacements ADD cancelled_by INT NULL REFERENCES dbo.users(user_id),cancelled_at DATETIME NULL,cancellation_remarks VARCHAR(255) NULL;
GO
UPDATE dbo.delivery_replacements SET received_quantity=replacement_quantity WHERE status='Fulfilled' AND received_quantity=0;
IF EXISTS(SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID('dbo.delivery_replacements') AND name='ck_repl_status')
    ALTER TABLE dbo.delivery_replacements DROP CONSTRAINT ck_repl_status;
ALTER TABLE dbo.delivery_replacements ADD CONSTRAINT ck_repl_status CHECK(status IN('Requested','Partially Received','Fulfilled','Cancelled'));
IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID('dbo.delivery_replacements') AND name='ck_followup_received')
    ALTER TABLE dbo.delivery_replacements ADD CONSTRAINT ck_followup_received CHECK(received_quantity>=0 AND received_quantity<=replacement_quantity);
IF OBJECT_ID('dbo.delivery_followup_receipts','U') IS NULL
CREATE TABLE dbo.delivery_followup_receipts(
    replacement_id INT NOT NULL REFERENCES dbo.delivery_replacements(replacement_id),
    delivery_detail_id INT NOT NULL REFERENCES dbo.delivery_details(delivery_detail_id),
    accepted_quantity INT NOT NULL CHECK(accepted_quantity>0),
    CONSTRAINT pk_delivery_followup_receipts PRIMARY KEY(replacement_id,delivery_detail_id));
GO
CREATE OR ALTER PROCEDURE dbo.usp_delivery_request_resupply
 @delivery_detail_id INT,@request_type VARCHAR(20),@quantity INT,@requested_by INT,@remarks VARCHAR(255)=NULL
AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON;
 BEGIN TRY
  BEGIN TRANSACTION;
  IF NOT EXISTS(SELECT 1 FROM dbo.users WHERE user_id=@requested_by AND is_active=1 AND role IN('Warehouse','Purchasing','Admin'))
   THROW 50610,'Only Warehouse, Purchasing or Admin users can request follow-ups.',1;
  IF @request_type NOT IN('Replacement','Shortage') THROW 50611,'Invalid follow-up type.',1;
  DECLARE @po INT,@po_line INT,@supplier INT,@limit INT,@covered BIGINT,@open BIGINT,@remaining BIGINT;
  SELECT @po=d.purchase_order_id,@po_line=dd.po_detail_id FROM dbo.delivery_details dd JOIN dbo.deliveries d ON d.delivery_id=dd.delivery_id WHERE dd.delivery_detail_id=@delivery_detail_id;
  SELECT @supplier=supplier_id FROM dbo.purchase_orders WITH(UPDLOCK,HOLDLOCK) WHERE purchase_order_id=@po AND status IN('Open','Partially Delivered');
  IF @supplier IS NULL THROW 50701,'The PO is not open for follow-up requests.',1;
  SELECT @limit=CASE WHEN @request_type='Replacement' THEN quantity_damaged ELSE quantity_short END FROM dbo.delivery_details WHERE delivery_detail_id=@delivery_detail_id;
  IF @limit IS NULL THROW 50612,'Delivery item not found.',1;
  SELECT @covered=COALESCE(SUM(CONVERT(BIGINT,CASE WHEN status='Cancelled' THEN received_quantity ELSE replacement_quantity END)),0)
    FROM dbo.delivery_replacements WHERE delivery_detail_id=@delivery_detail_id AND request_type=@request_type;
  SELECT @remaining=pd.quantity_ordered-COALESCE((SELECT SUM(CONVERT(BIGINT,quantity_accepted)) FROM dbo.delivery_details WHERE po_detail_id=@po_line),0)
    FROM dbo.purchase_order_details pd WHERE pd.po_detail_id=@po_line;
  SELECT @open=COALESCE(SUM(CONVERT(BIGINT,r.replacement_quantity-r.received_quantity)),0) FROM dbo.delivery_replacements r
    JOIN dbo.delivery_details dd ON dd.delivery_detail_id=r.delivery_detail_id WHERE dd.po_detail_id=@po_line AND r.status IN('Requested','Partially Received');
  IF @quantity<=0 OR @quantity>@limit-@covered OR @quantity>@remaining-@open
    THROW 50613,'This quantity is already covered by requests or exceeds outstanding damaged/short items.',1;
  INSERT dbo.delivery_replacements(delivery_detail_id,supplier_id,request_type,replacement_quantity,remarks)
    VALUES(@delivery_detail_id,@supplier,@request_type,@quantity,@remarks);
  DECLARE @id INT=CONVERT(INT,SCOPE_IDENTITY());
  COMMIT TRANSACTION;
  SELECT @id AS replacement_id;
 END TRY
 BEGIN CATCH IF @@TRANCOUNT>0 ROLLBACK TRANSACTION; THROW; END CATCH
END;

GO
CREATE OR ALTER PROCEDURE dbo.usp_delivery_allocate_followups @delivery_id INT,@preferred_id INT=NULL
AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @detail INT,@line INT,@pool INT,@request INT,@need INT,@take INT,@date DATETIME;
 SELECT @date=delivery_date FROM dbo.deliveries WHERE delivery_id=@delivery_id;
 DECLARE incoming CURSOR LOCAL FAST_FORWARD FOR
 SELECT dd.delivery_detail_id,dd.po_detail_id,dd.quantity_accepted-COALESCE((SELECT SUM(fr.accepted_quantity) FROM dbo.delivery_followup_receipts fr WHERE fr.delivery_detail_id=dd.delivery_detail_id),0)
 FROM dbo.delivery_details dd WHERE dd.delivery_id=@delivery_id AND dd.quantity_accepted>0 ORDER BY dd.delivery_detail_id;
 OPEN incoming; FETCH NEXT FROM incoming INTO @detail,@line,@pool;
 WHILE @@FETCH_STATUS=0
 BEGIN
  WHILE @pool>0
  BEGIN
   SET @request=NULL;
   SELECT TOP(1) @request=r.replacement_id,@need=r.replacement_quantity-r.received_quantity
   FROM dbo.delivery_replacements r WITH(UPDLOCK,HOLDLOCK)
   JOIN dbo.delivery_details origin ON origin.delivery_detail_id=r.delivery_detail_id
   WHERE origin.po_detail_id=@line AND origin.delivery_id<>@delivery_id
     AND r.request_date<=@date AND r.status IN('Requested','Partially Received') AND r.received_quantity<r.replacement_quantity
     AND NOT EXISTS(SELECT 1 FROM dbo.delivery_followup_receipts f WHERE f.replacement_id=r.replacement_id AND f.delivery_detail_id=@detail)
   ORDER BY CASE WHEN r.replacement_id=@preferred_id THEN 0 ELSE 1 END,r.request_date,r.replacement_id;
   IF @request IS NULL BREAK;
   SET @take=CASE WHEN @pool<@need THEN @pool ELSE @need END;
   INSERT dbo.delivery_followup_receipts(replacement_id,delivery_detail_id,accepted_quantity) VALUES(@request,@detail,@take);
   UPDATE dbo.delivery_replacements SET received_quantity=received_quantity+@take,
      status=CASE WHEN received_quantity+@take>=replacement_quantity THEN 'Fulfilled' ELSE 'Partially Received' END WHERE replacement_id=@request;
   SET @pool=@pool-@take;
  END;
  FETCH NEXT FROM incoming INTO @detail,@line,@pool;
 END;
 CLOSE incoming; DEALLOCATE incoming;
END;

GO
CREATE OR ALTER PROCEDURE dbo.usp_delivery_create_followups @delivery_id INT
AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @detail INT,@line INT,@damaged INT,@short INT,@supplier INT,@rm VARCHAR(30),@remaining BIGINT,@covered BIGINT,@available INT,@quantity INT;
 SELECT @supplier=po.supplier_id,@rm=d.rm_number FROM dbo.deliveries d JOIN dbo.purchase_orders po ON po.purchase_order_id=d.purchase_order_id WHERE d.delivery_id=@delivery_id;
 DECLARE details CURSOR LOCAL FAST_FORWARD FOR SELECT delivery_detail_id,po_detail_id,quantity_damaged,quantity_short FROM dbo.delivery_details WHERE delivery_id=@delivery_id;
 OPEN details; FETCH NEXT FROM details INTO @detail,@line,@damaged,@short;
 WHILE @@FETCH_STATUS=0
 BEGIN
  SELECT @remaining=pd.quantity_ordered-COALESCE((SELECT SUM(CONVERT(BIGINT,quantity_accepted)) FROM dbo.delivery_details WHERE po_detail_id=@line),0)
   FROM dbo.purchase_order_details pd WHERE pd.po_detail_id=@line;
  SELECT @covered=COALESCE(SUM(CONVERT(BIGINT,r.replacement_quantity-r.received_quantity)),0) FROM dbo.delivery_replacements r
   JOIN dbo.delivery_details dd ON dd.delivery_detail_id=r.delivery_detail_id WHERE dd.po_detail_id=@line AND r.status IN('Requested','Partially Received');
  SET @available=CASE WHEN @remaining>@covered THEN CONVERT(INT,@remaining-@covered) ELSE 0 END;
  SET @quantity=CASE WHEN @damaged<@available THEN @damaged ELSE @available END;
  IF @quantity>0 INSERT dbo.delivery_replacements(delivery_detail_id,supplier_id,request_type,replacement_quantity,remarks)
    VALUES(@detail,@supplier,'Replacement',@quantity,'Auto-requested on '+@rm);
  SET @available=@available-@quantity;
  SET @quantity=CASE WHEN @short<@available THEN @short ELSE @available END;
  IF @quantity>0 INSERT dbo.delivery_replacements(delivery_detail_id,supplier_id,request_type,replacement_quantity,remarks)
    VALUES(@detail,@supplier,'Shortage',@quantity,'Auto-requested on '+@rm);
  FETCH NEXT FROM details INTO @detail,@line,@damaged,@short;
 END;
 CLOSE details; DEALLOCATE details;
END;

GO
CREATE OR ALTER PROCEDURE dbo.usp_delivery_followup_cancel @replacement_id INT,@cancelled_by INT,@remarks VARCHAR(255)
AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON;
 BEGIN TRY
  BEGIN TRANSACTION;
  IF NOT EXISTS(SELECT 1 FROM dbo.users WHERE user_id=@cancelled_by AND is_active=1 AND role IN('Warehouse','Purchasing','Admin')) THROW 50702,'Only authorized users can cancel follow-ups.',1;
  IF NULLIF(LTRIM(RTRIM(@remarks)),'') IS NULL THROW 50703,'A cancellation reason is required.',1;
  DECLARE @po INT,@locked INT;
  SELECT @po=d.purchase_order_id FROM dbo.delivery_replacements r JOIN dbo.delivery_details dd ON dd.delivery_detail_id=r.delivery_detail_id JOIN dbo.deliveries d ON d.delivery_id=dd.delivery_id WHERE r.replacement_id=@replacement_id;
  SELECT @locked=purchase_order_id FROM dbo.purchase_orders WITH(UPDLOCK,HOLDLOCK) WHERE purchase_order_id=@po;
  UPDATE dbo.delivery_replacements SET status='Cancelled',cancelled_by=@cancelled_by,cancelled_at=GETDATE(),cancellation_remarks=@remarks
   WHERE replacement_id=@replacement_id AND status IN('Requested','Partially Received');
  IF @@ROWCOUNT=0 THROW 50704,'Only an outstanding follow-up can be cancelled.',1;
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH IF @@TRANCOUNT>0 ROLLBACK TRANSACTION; THROW; END CATCH
END;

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

    UPDATE r SET status=CASE WHEN r.received_quantity>=r.replacement_quantity THEN 'Fulfilled'
        WHEN r.received_quantity>0 THEN 'Partially Received' ELSE 'Requested' END
    FROM dbo.delivery_replacements r JOIN dbo.delivery_details dd ON dd.delivery_detail_id=r.delivery_detail_id
    JOIN dbo.purchase_order_details pd ON pd.po_detail_id=dd.po_detail_id
    WHERE pd.purchase_order_id=@purchase_order_id AND r.status<>'Cancelled';
END;

GO

-- One call per physical delivery (each re-delivery = new DR number: connector E loops back here).
-- Good items -> stock + reserved for the approved requisition; damaged -> replacement request; short -> shortage request.
CREATE OR ALTER PROCEDURE usp_delivery_receive
    @purchase_order_id INT, @dr_number VARCHAR(50), @received_by INT,
    @lines dbo.t_receipt_line READONLY, @remarks VARCHAR(255) = NULL, @followup_id INT = NULL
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
            IF @followup_id IS NOT NULL
            BEGIN
                DECLARE @followup_line INT,@followup_remaining INT;
                SELECT @followup_line=dd.po_detail_id,@followup_remaining=r.replacement_quantity-r.received_quantity
                FROM dbo.delivery_replacements r WITH(UPDLOCK,HOLDLOCK)
                JOIN dbo.delivery_details dd ON dd.delivery_detail_id=r.delivery_detail_id
                JOIN dbo.deliveries origin ON origin.delivery_id=dd.delivery_id
                WHERE r.replacement_id=@followup_id AND origin.purchase_order_id=@purchase_order_id AND r.status IN('Requested','Partially Received');
                IF @followup_line IS NULL OR @followup_remaining<=0 THROW 50705,'The follow-up is no longer open for receiving.',1;
                IF (SELECT COUNT(*) FROM @lines)<>1 OR EXISTS(SELECT 1 FROM @lines WHERE po_detail_id<>@followup_line OR quantity_received>@followup_remaining)
                    THROW 50706,'Receive only the outstanding item and quantity for the selected follow-up.',1;
            END;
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

            EXEC dbo.usp_delivery_allocate_followups @delivery_id,@followup_id;
            EXEC dbo.usp_delivery_create_followups @delivery_id;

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

CREATE OR ALTER PROCEDURE dbo.usp_delivery_receive_linq
    @purchase_order_id INT,
    @dr_number VARCHAR(50),
    @received_by INT,
    @lines_xml NVARCHAR(MAX),
    @remarks VARCHAR(255) = NULL,
    @followup_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @payload XML = TRY_CONVERT(XML, @lines_xml);
    IF @payload IS NULL
        THROW 50620, 'lines_xml must contain valid XML.', 1;

    DECLARE @lines dbo.t_receipt_line;

    INSERT @lines
        (po_detail_id, quantity_received, quantity_damaged, condition_status, remarks)
    SELECT
        n.value('(po_detail_id/text())[1]', 'INT'),
        n.value('(quantity_received/text())[1]', 'INT'),
        n.value('(quantity_damaged/text())[1]', 'INT'),
        NULLIF(n.value('(condition_status/text())[1]', 'VARCHAR(30)'), ''),
        NULLIF(n.value('(remarks/text())[1]', 'VARCHAR(255)'), '')
    FROM @payload.nodes('/lines/line') AS x(n);

    EXEC dbo.usp_delivery_receive
        @purchase_order_id = @purchase_order_id,
        @dr_number = @dr_number,
        @received_by = @received_by,
        @lines = @lines,
        @remarks = @remarks,
        @followup_id = @followup_id
    WITH RESULT SETS ((delivery_id INT, rm_number VARCHAR(30)));
END;

GO
COMMIT TRANSACTION;
GO
