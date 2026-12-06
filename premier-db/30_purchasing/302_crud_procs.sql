/* =====================================================================
   PREMIER DATABASE - 302_crud_procs.sql
   Owner  : Roel      Branch: purchasing
   Purpose: CRUD: suppliers, PR details, quotations (+details); PR/PO headers read-only
   Needs  : 301, 00_shared/004
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

/* ============================== SUPPLIERS ============================== */
CREATE OR ALTER PROCEDURE usp_suppliers_insert
    @supplier_code VARCHAR(30), @supplier_name VARCHAR(150), @contact_person VARCHAR(100) = NULL,
    @phone VARCHAR(20) = NULL, @email VARCHAR(100) = NULL, @address VARCHAR(255) = NULL
AS BEGIN SET NOCOUNT ON;
    INSERT suppliers(supplier_code, supplier_name, contact_person, phone, email, address)
    VALUES (@supplier_code, @supplier_name, @contact_person, @phone, @email, @address);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS supplier_id;
END
GO
CREATE OR ALTER PROCEDURE usp_suppliers_update
    @supplier_id INT, @supplier_name VARCHAR(150), @contact_person VARCHAR(100) = NULL,
    @phone VARCHAR(20) = NULL, @email VARCHAR(100) = NULL, @address VARCHAR(255) = NULL, @is_active BIT
AS BEGIN SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @current_is_active BIT;
        SELECT @current_is_active = is_active
        FROM dbo.suppliers WITH (UPDLOCK, HOLDLOCK)
        WHERE supplier_id=@supplier_id;

        IF @current_is_active IS NULL
            THROW 50008, 'Supplier not found.', 1;

        IF @current_is_active = 1 AND @is_active = 0
           AND EXISTS (
                SELECT 1 FROM dbo.purchase_orders
                WHERE supplier_id=@supplier_id AND status IN ('Open','Partially Delivered')
           )
            THROW 50009, 'This supplier can''t be deactivated while it has open purchase orders.', 1;

        UPDATE dbo.suppliers SET supplier_name=@supplier_name, contact_person=@contact_person, phone=@phone,
               email=@email, address=@address, is_active=@is_active
        WHERE supplier_id=@supplier_id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END
GO
CREATE OR ALTER PROCEDURE usp_suppliers_get @supplier_id INT = NULL, @active_only BIT = 0
AS BEGIN SET NOCOUNT ON;
    SELECT * FROM suppliers
    WHERE (@supplier_id IS NULL OR supplier_id=@supplier_id) AND (@active_only=0 OR is_active=1)
    ORDER BY supplier_name;
END
GO
CREATE OR ALTER PROCEDURE usp_suppliers_deactivate @supplier_id INT
AS BEGIN SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM purchase_orders WHERE supplier_id=@supplier_id AND status IN ('Open','Partially Delivered'))
        THROW 50009, 'This supplier can''t be deactivated while it has open purchase orders.', 1;
    UPDATE suppliers SET is_active=0 WHERE supplier_id=@supplier_id;
    IF @@ROWCOUNT = 0 THROW 50008, 'Supplier not found.', 1;
END
GO

/* ============================ PURCHASE_REQUESTS (read-only header) ============================ */
CREATE OR ALTER PROCEDURE usp_purchase_requests_get
    @purchase_request_id INT = NULL, @requisition_id INT = NULL, @approval_status VARCHAR(30) = NULL
AS BEGIN SET NOCOUNT ON;
    SELECT pr.*, r.requisition_no, u.full_name AS requested_by_name
    FROM purchase_requests pr
    JOIN requisitions r ON r.requisition_id=pr.requisition_id
    JOIN users u ON u.user_id=pr.requested_by
    WHERE (@purchase_request_id IS NULL OR pr.purchase_request_id=@purchase_request_id)
      AND (@requisition_id IS NULL OR pr.requisition_id=@requisition_id)
      AND (@approval_status IS NULL OR pr.approval_status=@approval_status)
    ORDER BY pr.request_date DESC;
END
GO

/* ========================= PURCHASE_REQUEST_DETAILS ========================= */
CREATE OR ALTER PROCEDURE usp_purchase_request_details_insert
    @purchase_request_id INT, @item_id INT, @quantity INT, @estimated_unit_price DECIMAL(12,2) = 0
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM purchase_requests WHERE purchase_request_id=@purchase_request_id AND approval_status='Pending')
        THROW 50040, 'Purchase request is not Pending.', 1;
    BEGIN TRAN;
        INSERT purchase_request_details(purchase_request_id, item_id, quantity, estimated_unit_price)
        VALUES (@purchase_request_id, @item_id, @quantity, @estimated_unit_price);
        DECLARE @id INT = CAST(SCOPE_IDENTITY() AS INT);
        EXEC usp_purchase_request_recalc_total @purchase_request_id;
    COMMIT;
    SELECT @id AS pr_detail_id;
END
GO
CREATE OR ALTER PROCEDURE usp_purchase_request_details_update
    @pr_detail_id INT, @quantity INT, @estimated_unit_price DECIMAL(12,2)
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @pr INT = (SELECT purchase_request_id FROM purchase_request_details WHERE pr_detail_id=@pr_detail_id);
    IF @pr IS NULL THROW 50041, 'Purchase request line not found.', 1;
    IF NOT EXISTS (SELECT 1 FROM purchase_requests WHERE purchase_request_id=@pr AND approval_status='Pending')
        THROW 50040, 'Purchase request is not Pending.', 1;
    BEGIN TRAN;
        UPDATE purchase_request_details SET quantity=@quantity, estimated_unit_price=@estimated_unit_price WHERE pr_detail_id=@pr_detail_id;
        EXEC usp_purchase_request_recalc_total @pr;
    COMMIT;
END
GO
CREATE OR ALTER PROCEDURE usp_purchase_request_details_delete @pr_detail_id INT
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @pr INT = (SELECT purchase_request_id FROM purchase_request_details WHERE pr_detail_id=@pr_detail_id);
    IF @pr IS NULL THROW 50041, 'Purchase request line not found.', 1;
    IF NOT EXISTS (SELECT 1 FROM purchase_requests WHERE purchase_request_id=@pr AND approval_status='Pending')
        THROW 50040, 'Purchase request is not Pending.', 1;
    BEGIN TRAN;
        DELETE purchase_request_details WHERE pr_detail_id=@pr_detail_id;
        EXEC usp_purchase_request_recalc_total @pr;
    COMMIT;
END
GO
CREATE OR ALTER PROCEDURE usp_purchase_request_details_get @purchase_request_id INT
AS BEGIN SET NOCOUNT ON;
    SELECT d.pr_detail_id, d.purchase_request_id, d.item_id, i.item_code, i.item_name,
           d.quantity, d.estimated_unit_price, d.subtotal
    FROM purchase_request_details d JOIN items i ON i.item_id=d.item_id
    WHERE d.purchase_request_id=@purchase_request_id;
END
GO

/* =========================== SUPPLIER_QUOTATIONS =========================== */
CREATE OR ALTER PROCEDURE usp_supplier_quotations_insert
    @purchase_request_id INT, @supplier_id INT, @quotation_number VARCHAR(50),
    @quotation_date DATE, @valid_until DATE
AS BEGIN SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM suppliers WHERE supplier_id=@supplier_id AND is_active=1)
        THROW 50050, 'Supplier is missing or inactive.', 1;
    INSERT supplier_quotations(purchase_request_id, supplier_id, quotation_number, quotation_date, valid_until)
    VALUES (@purchase_request_id, @supplier_id, @quotation_number, @quotation_date, @valid_until);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS quotation_id;
END
GO
CREATE OR ALTER PROCEDURE usp_supplier_quotations_update
    @quotation_id INT, @quotation_number VARCHAR(50), @quotation_date DATE, @valid_until DATE
AS BEGIN SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM supplier_quotations WHERE quotation_id=@quotation_id AND status='Received')
        THROW 50051, 'Only quotations with status Received can be edited.', 1;
    UPDATE supplier_quotations SET quotation_number=@quotation_number, quotation_date=@quotation_date, valid_until=@valid_until
    WHERE quotation_id=@quotation_id;
END
GO
CREATE OR ALTER PROCEDURE usp_supplier_quotations_get
    @quotation_id INT = NULL, @purchase_request_id INT = NULL, @supplier_id INT = NULL
AS BEGIN SET NOCOUNT ON;
    SELECT q.*, s.supplier_name
    FROM supplier_quotations q JOIN suppliers s ON s.supplier_id=q.supplier_id
    WHERE (@quotation_id IS NULL OR q.quotation_id=@quotation_id)
      AND (@purchase_request_id IS NULL OR q.purchase_request_id=@purchase_request_id)
      AND (@supplier_id IS NULL OR q.supplier_id=@supplier_id)
    ORDER BY q.quotation_date DESC;
END
GO

/* ========================= SUPPLIER_QUOTATION_DETAILS ========================= */
CREATE OR ALTER PROCEDURE usp_supplier_quotation_details_insert
    @quotation_id INT, @pr_detail_id INT, @item_id INT, @quoted_quantity INT, @quoted_unit_price DECIMAL(12,2)
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM supplier_quotations WHERE quotation_id=@quotation_id AND status='Received')
        THROW 50051, 'Only quotations with status Received can be edited.', 1;
    IF NOT EXISTS (SELECT 1 FROM supplier_quotations q
                   JOIN purchase_request_details d ON d.purchase_request_id=q.purchase_request_id
                   WHERE q.quotation_id=@quotation_id AND d.pr_detail_id=@pr_detail_id AND d.item_id=@item_id)
        THROW 50052, 'Line does not belong to the quotation''s purchase request, or item mismatch.', 1;
    BEGIN TRAN;
        INSERT supplier_quotation_details(quotation_id, pr_detail_id, item_id, quoted_quantity, quoted_unit_price)
        VALUES (@quotation_id, @pr_detail_id, @item_id, @quoted_quantity, @quoted_unit_price);
        DECLARE @id INT = CAST(SCOPE_IDENTITY() AS INT);
        EXEC usp_supplier_quotation_recalc_total @quotation_id;
    COMMIT;
    SELECT @id AS quotation_detail_id;
END
GO
CREATE OR ALTER PROCEDURE usp_supplier_quotation_details_update
    @quotation_detail_id INT, @quoted_quantity INT, @quoted_unit_price DECIMAL(12,2)
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @q INT = (SELECT quotation_id FROM supplier_quotation_details WHERE quotation_detail_id=@quotation_detail_id);
    IF @q IS NULL THROW 50053, 'Quotation line not found.', 1;
    IF NOT EXISTS (SELECT 1 FROM supplier_quotations WHERE quotation_id=@q AND status='Received')
        THROW 50051, 'Only quotations with status Received can be edited.', 1;
    BEGIN TRAN;
        UPDATE supplier_quotation_details SET quoted_quantity=@quoted_quantity, quoted_unit_price=@quoted_unit_price
        WHERE quotation_detail_id=@quotation_detail_id;
        EXEC usp_supplier_quotation_recalc_total @q;
    COMMIT;
END
GO
CREATE OR ALTER PROCEDURE usp_supplier_quotation_details_delete @quotation_detail_id INT
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @q INT = (SELECT quotation_id FROM supplier_quotation_details WHERE quotation_detail_id=@quotation_detail_id);
    IF @q IS NULL THROW 50053, 'Quotation line not found.', 1;
    IF NOT EXISTS (SELECT 1 FROM supplier_quotations WHERE quotation_id=@q AND status='Received')
        THROW 50051, 'Only quotations with status Received can be edited.', 1;
    BEGIN TRAN;
        DELETE supplier_quotation_details WHERE quotation_detail_id=@quotation_detail_id;
        EXEC usp_supplier_quotation_recalc_total @q;
    COMMIT;
END
GO
CREATE OR ALTER PROCEDURE usp_supplier_quotation_details_get @quotation_id INT
AS BEGIN SET NOCOUNT ON;
    SELECT d.quotation_detail_id, d.quotation_id, d.pr_detail_id, d.item_id, i.item_code, i.item_name,
           d.quoted_quantity, d.quoted_unit_price, d.subtotal
    FROM supplier_quotation_details d JOIN items i ON i.item_id=d.item_id
    WHERE d.quotation_id=@quotation_id;
END
GO

/* ===================== PURCHASE_ORDERS / DETAILS (read-only) ===================== */
CREATE OR ALTER PROCEDURE usp_purchase_orders_get
    @purchase_order_id INT = NULL, @supplier_id INT = NULL, @status VARCHAR(30) = NULL
AS BEGIN SET NOCOUNT ON;
    SELECT po.*, s.supplier_name, u.full_name AS approved_by_name
    FROM purchase_orders po
    JOIN suppliers s ON s.supplier_id=po.supplier_id
    JOIN users u ON u.user_id=po.approved_by
    WHERE (@purchase_order_id IS NULL OR po.purchase_order_id=@purchase_order_id)
      AND (@supplier_id IS NULL OR po.supplier_id=@supplier_id)
      AND (@status IS NULL OR po.status=@status)
    ORDER BY po.po_date DESC;
END
GO
CREATE OR ALTER PROCEDURE usp_purchase_order_details_get @purchase_order_id INT
AS BEGIN SET NOCOUNT ON;
    SELECT d.po_detail_id, d.purchase_order_id, d.pr_detail_id, d.item_id, i.item_code, i.item_name,
           d.quantity_ordered, d.unit_price, d.subtotal,
           ISNULL((SELECT SUM(dd.quantity_accepted) FROM delivery_details dd WHERE dd.po_detail_id=d.po_detail_id),0) AS quantity_accepted_to_date
    FROM purchase_order_details d JOIN items i ON i.item_id=d.item_id
    WHERE d.purchase_order_id=@purchase_order_id;
END
GO
