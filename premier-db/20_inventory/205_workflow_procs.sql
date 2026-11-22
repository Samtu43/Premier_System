/* =====================================================================
   PREMIER DATABASE - 205_workflow_procs.sql
   Owner  : Sam      Branch: inventory
   Purpose: Screens 5 and 9: post_movement, inventory_adjust, check_stock, inventory_issue (+ t_issue_line type)
   Needs  : 201-203, 00_shared/004
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ===================== STOCK POSTING (single writer of stock) ===================== */
CREATE OR ALTER PROCEDURE usp_inventory_post_movement
    @item_id INT, @quantity_change INT, @movement_type VARCHAR(20),
    @delivery_detail_id INT = NULL, @issuance_detail_id INT = NULL, @performed_by INT
AS BEGIN SET NOCOUNT ON;                                   -- call inside a transaction
    DECLARE @out TABLE (qty_before INT, qty_after INT);
    UPDATE inventory SET quantity_on_hand = quantity_on_hand + @quantity_change, last_updated = GETDATE()
    OUTPUT deleted.quantity_on_hand, inserted.quantity_on_hand INTO @out
    WHERE item_id = @item_id;
    IF @@ROWCOUNT = 0 THROW 50400, 'Inventory row not found for item.', 1;
    INSERT inventory_movement(item_id, delivery_detail_id, issuance_detail_id, movement_type,
                              quantity_before, quantity_change, quantity_after, performed_by)
    SELECT @item_id, @delivery_detail_id, @issuance_detail_id, @movement_type,
           qty_before, @quantity_change, qty_after, @performed_by
    FROM @out;
END
GO

CREATE OR ALTER PROCEDURE usp_inventory_adjust            -- stock-count correction (+/-)
    @item_id INT, @quantity_change INT, @performed_by INT
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    IF @quantity_change = 0 THROW 50401, 'Quantity change cannot be zero.', 1;
    IF NOT EXISTS (SELECT 1 FROM users WHERE user_id=@performed_by AND role IN ('Warehouse','Admin') AND is_active=1)
        THROW 50402, 'Only Warehouse or Admin users can adjust stock.', 1;
    BEGIN TRY
        BEGIN TRAN;
            IF @quantity_change < 0
               AND (SELECT available_qty FROM v_item_stock WHERE item_id=@item_id) + @quantity_change < 0
                THROW 50403, 'Adjustment would cut into reserved stock or go negative.', 1;
            EXEC usp_inventory_post_movement @item_id, @quantity_change, 'ADJUSTMENT', NULL, NULL, @performed_by;
        COMMIT;
    END TRY
    BEGIN CATCH IF @@TRANCOUNT > 0 ROLLBACK; THROW; END CATCH
END
GO

/* ===================== 2. INVENTORY CHECKS AVAILABILITY / RESERVE ===================== */
-- "Is sufficient?"  Y -> Reserved   |   N -> For Procurement (available part is still reserved)
CREATE OR ALTER PROCEDURE usp_requisition_check_stock @requisition_id INT, @checked_by INT
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
            IF NOT EXISTS (SELECT 1 FROM users WHERE user_id=@checked_by AND role IN ('Purchasing','Warehouse','Admin') AND is_active=1)
                THROW 50440, 'Only Purchasing, Warehouse or Admin users can check stock.', 1;
            IF NOT EXISTS (SELECT 1 FROM requisitions WITH (UPDLOCK)
                           WHERE requisition_id=@requisition_id AND status_id=dbo.fn_req_status_id('Approved'))
                THROW 50441, 'Requisition must be Approved before the stock check.', 1;

            DECLARE @lock INT;
            SELECT @lock = 1 FROM inventory WITH (UPDLOCK, HOLDLOCK)                   -- serialise competing reservations
            WHERE item_id IN (SELECT item_id FROM requisition_details WHERE requisition_id=@requisition_id);

            UPDATE rd SET reserved_qty = CASE WHEN s.available_qty <= 0 THEN 0
                                              WHEN s.available_qty < rd.approved_qty THEN s.available_qty
                                              ELSE rd.approved_qty END
            FROM requisition_details rd JOIN v_item_stock s ON s.item_id = rd.item_id
            WHERE rd.requisition_id = @requisition_id;

            UPDATE requisitions
            SET status_id = CASE WHEN EXISTS (SELECT 1 FROM requisition_details
                                              WHERE requisition_id=@requisition_id AND reserved_qty < approved_qty)
                                 THEN dbo.fn_req_status_id('For Procurement')
                                 ELSE dbo.fn_req_status_id('Reserved') END,
                updated_at = GETDATE(), updated_by = @checked_by
            WHERE requisition_id = @requisition_id;
        COMMIT;
        SELECT s.status_name AS requisition_status
        FROM requisitions r JOIN requisition_statuses s ON s.status_id=r.status_id WHERE r.requisition_id=@requisition_id;
        SELECT * FROM v_requisition_line_progress WHERE requisition_id=@requisition_id;   -- shortfall_qty > 0 = needs a PR
    END TRY
    BEGIN CATCH IF @@TRANCOUNT > 0 ROLLBACK; THROW; END CATCH
END
GO

IF TYPE_ID('dbo.t_issue_line') IS NULL
    CREATE TYPE dbo.t_issue_line AS TABLE (requisition_detail_id INT PRIMARY KEY, quantity_issued INT NOT NULL);

GO

/* ===================== 6. DISTRIBUTE ITEMS / CLOSE REQUISITION ===================== */
-- Only reserved stock can be issued. When every approved quantity has been issued the RF is closed (Fulfilled).
CREATE OR ALTER PROCEDURE usp_inventory_issue
    @requisition_id INT, @issued_by INT, @lines dbo.t_issue_line READONLY, @remarks VARCHAR(255) = NULL
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
            IF NOT EXISTS (SELECT 1 FROM users WHERE user_id=@issued_by AND role IN ('Warehouse','Admin') AND is_active=1)
                THROW 50500, 'Only Warehouse or Admin users can issue items.', 1;
            IF NOT EXISTS (SELECT 1 FROM requisitions WITH (UPDLOCK)
                           WHERE requisition_id=@requisition_id
                             AND status_id IN (dbo.fn_req_status_id('Reserved'), dbo.fn_req_status_id('Partially Fulfilled')))
                THROW 50501, 'Requisition must be Reserved (all stock available) or Partially Fulfilled.', 1;
            IF NOT EXISTS (SELECT 1 FROM @lines) THROW 50502, 'No lines supplied.', 1;
            IF EXISTS (SELECT 1 FROM @lines WHERE quantity_issued <= 0) THROW 50503, 'Issued quantity must be greater than 0.', 1;
            IF EXISTS (SELECT 1 FROM @lines l
                       LEFT JOIN requisition_details rd ON rd.requisition_detail_id=l.requisition_detail_id AND rd.requisition_id=@requisition_id
                       WHERE rd.requisition_detail_id IS NULL)
                THROW 50504, 'A line does not belong to this requisition.', 1;
            IF EXISTS (SELECT 1 FROM @lines l JOIN requisition_details rd ON rd.requisition_detail_id=l.requisition_detail_id
                       WHERE l.quantity_issued > rd.reserved_qty)
                THROW 50505, 'Cannot issue more than the quantity reserved for the requestor.', 1;

            DECLARE @n INT = NEXT VALUE FOR seq_issuance_no;
            DECLARE @no VARCHAR(30) = 'IS-' + CAST(YEAR(GETDATE()) AS CHAR(4)) + '-' + RIGHT('00000' + CAST(@n AS VARCHAR(10)), 5);
            INSERT inventory_issuances(issuance_number, requisition_id, issued_by, remarks) VALUES (@no, @requisition_id, @issued_by, @remarks);
            DECLARE @issuance_id INT = CAST(SCOPE_IDENTITY() AS INT);
            INSERT inventory_issuance_details(issuance_id, requisition_detail_id, item_id, quantity_issued)
            SELECT @issuance_id, l.requisition_detail_id, rd.item_id, l.quantity_issued
            FROM @lines l JOIN requisition_details rd ON rd.requisition_detail_id = l.requisition_detail_id;

            DECLARE @det INT, @rdid INT, @item INT, @q INT, @neg INT;
            DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
                SELECT issuance_detail_id, requisition_detail_id, item_id, quantity_issued
                FROM inventory_issuance_details WHERE issuance_id=@issuance_id;
            OPEN cur; FETCH NEXT FROM cur INTO @det, @rdid, @item, @q;
            WHILE @@FETCH_STATUS = 0
            BEGIN
                SET @neg = -@q;
                EXEC usp_inventory_post_movement @item, @neg, 'ISSUANCE', NULL, @det, @issued_by;   -- update the inventory record
                UPDATE requisition_details SET reserved_qty = reserved_qty - @q WHERE requisition_detail_id=@rdid;
                FETCH NEXT FROM cur INTO @det, @rdid, @item, @q;
            END
            CLOSE cur; DEALLOCATE cur;

            UPDATE requisitions                                              -- close requisition when fully issued
            SET status_id = CASE WHEN NOT EXISTS (SELECT 1 FROM v_requisition_line_progress
                                                  WHERE requisition_id=@requisition_id AND ISNULL(approved_qty,0) > issued_qty)
                                 THEN dbo.fn_req_status_id('Fulfilled')
                                 ELSE dbo.fn_req_status_id('Partially Fulfilled') END,
                updated_at = GETDATE(), updated_by = @issued_by
            WHERE requisition_id = @requisition_id;
        COMMIT;
        SELECT @issuance_id AS issuance_id, @no AS issuance_number;
    END TRY
    BEGIN CATCH IF @@TRANCOUNT > 0 ROLLBACK; THROW; END CATCH
END
GO

/* LINQ-to-SQL wrapper: accepts line data as XML text because DBML cannot map TVPs. */
CREATE OR ALTER PROCEDURE usp_inventory_issue_linq
    @requisition_id INT, @issued_by INT, @lines_xml NVARCHAR(MAX), @remarks VARCHAR(255) = NULL
AS BEGIN SET NOCOUNT ON;
    DECLARE @payload XML = TRY_CONVERT(XML, @lines_xml);
    IF @payload IS NULL THROW 50520, 'lines_xml must contain valid XML.', 1;

    DECLARE @lines dbo.t_issue_line;
    INSERT @lines (requisition_detail_id, quantity_issued)
    SELECT n.value('(requisition_detail_id/text())[1]', 'INT'),
           n.value('(quantity_issued/text())[1]', 'INT')
    FROM @payload.nodes('/lines/line') AS x(n);

    EXEC dbo.usp_inventory_issue
        @requisition_id=@requisition_id, @issued_by=@issued_by, @lines=@lines, @remarks=@remarks
    WITH RESULT SETS ((issuance_id INT, issuance_number VARCHAR(30)));
END
GO
