/* =====================================================================
   PREMIER DATABASE - 303_workflow_procs.sql
   Owner  : Roel      Branch: purchasing
   Purpose: Screens 6-7: PR prepare/review, quotation+PO totals, PO create, PO cancel
   Needs  : 301, 302, 00_shared/004
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

/* ===================== 3. PURCHASE REQUEST / BUDGET APPROVAL ===================== */
CREATE OR ALTER PROCEDURE usp_purchase_request_recalc_total @purchase_request_id INT
AS BEGIN SET NOCOUNT ON;
    UPDATE purchase_requests
    SET total_amount = ISNULL((SELECT SUM(subtotal) FROM purchase_request_details WHERE purchase_request_id=@purchase_request_id),0)
    WHERE purchase_request_id=@purchase_request_id;
END
GO

-- "Prepare Purchase Request" for the shortfall only
CREATE OR ALTER PROCEDURE usp_purchase_request_prepare @requisition_id INT, @requested_by INT
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
            IF NOT EXISTS (SELECT 1 FROM users WHERE user_id=@requested_by AND role IN ('Purchasing','Warehouse','Admin') AND is_active=1)
                THROW 50450, 'Only Purchasing, Warehouse or Admin users can prepare a purchase request.', 1;
            IF NOT EXISTS (SELECT 1 FROM requisitions WITH (UPDLOCK)
                           WHERE requisition_id=@requisition_id AND status_id=dbo.fn_req_status_id('For Procurement'))
                THROW 50451, 'Requisition must be For Procurement.', 1;
            IF EXISTS (SELECT 1 FROM purchase_requests WHERE requisition_id=@requisition_id AND approval_status IN ('Pending','Approved'))
                THROW 50452, 'An active purchase request already exists for this requisition.', 1;
            IF NOT EXISTS (SELECT 1 FROM v_requisition_line_progress WHERE requisition_id=@requisition_id AND shortfall_qty > 0)
                THROW 50453, 'There is no shortfall to purchase.', 1;

            DECLARE @n INT = NEXT VALUE FOR seq_purchase_request_no;
            DECLARE @no VARCHAR(30) = 'PR-' + CAST(YEAR(GETDATE()) AS CHAR(4)) + '-' + RIGHT('00000' + CAST(@n AS VARCHAR(10)), 5);
            INSERT purchase_requests(pr_number, requisition_id, requested_by) VALUES (@no, @requisition_id, @requested_by);
            DECLARE @pr INT = CAST(SCOPE_IDENTITY() AS INT);
            INSERT purchase_request_details(purchase_request_id, item_id, quantity, estimated_unit_price)
            SELECT @pr, item_id, shortfall_qty, 0 FROM v_requisition_line_progress
            WHERE requisition_id=@requisition_id AND shortfall_qty > 0;      -- Purchasing then enters estimated prices
        COMMIT;
        SELECT @pr AS purchase_request_id, @no AS pr_number;
    END TRY
    BEGIN CATCH IF @@TRANCOUNT > 0 ROLLBACK; THROW; END CATCH
END
GO

-- "Check budget/total amount and purchasing approval"  Approved (B)  |  Returned -> RF for revision (C)
CREATE OR ALTER PROCEDURE usp_purchase_request_review
    @purchase_request_id INT, @reviewer_id INT, @decision VARCHAR(20),     -- 'Approved' | 'Returned'
    @budget_status VARCHAR(30), @remarks VARCHAR(500) = NULL                -- 'Within Budget' | 'Over Budget'
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
            IF NOT EXISTS (SELECT 1 FROM users WHERE user_id=@reviewer_id AND role IN ('Purchasing','Admin') AND is_active=1)
                THROW 50460, 'Only Purchasing or Admin users can review a purchase request.', 1;
            IF @decision NOT IN ('Approved','Returned') THROW 50461, 'Decision must be Approved or Returned.', 1;
            IF @budget_status NOT IN ('Within Budget','Over Budget') THROW 50462, 'Budget status must be Within Budget or Over Budget.', 1;
            DECLARE @req INT, @total DECIMAL(12,2);
            SELECT @req = requisition_id, @total = total_amount
            FROM purchase_requests WITH (UPDLOCK) WHERE purchase_request_id=@purchase_request_id AND approval_status='Pending';
            IF @req IS NULL THROW 50463, 'Purchase request not found or not Pending.', 1;
            IF @decision = 'Approved' AND @budget_status = 'Over Budget'
                THROW 50464, 'An over-budget request cannot be approved; return it for revision.', 1;
            IF @decision = 'Approved' AND @total <= 0
                THROW 50465, 'Enter the estimated prices before approving (total amount is zero).', 1;
            IF @decision = 'Returned' AND NULLIF(LTRIM(RTRIM(ISNULL(@remarks,''))),'') IS NULL
                THROW 50466, 'Remarks are required when returning a purchase request.', 1;

            UPDATE purchase_requests
            SET budget_status=@budget_status, approval_status=@decision, approved_by=@reviewer_id,
                approval_date=GETDATE(), review_remarks=@remarks
            WHERE purchase_request_id=@purchase_request_id;

            IF @decision = 'Returned'                                  -- connector C: the whole RF goes back for revision
            BEGIN
                EXEC usp_requisition_reset_lines @req;
                UPDATE requisitions SET status_id=dbo.fn_req_status_id('For Revision'), updated_at=GETDATE(), updated_by=@reviewer_id
                WHERE requisition_id=@req AND status_id=dbo.fn_req_status_id('For Procurement');
            END
        COMMIT;
    END TRY
    BEGIN CATCH IF @@TRANCOUNT > 0 ROLLBACK; THROW; END CATCH
END
GO

/* ===================== 4. PURCHASE ORDER TO SUPPLIER ===================== */
CREATE OR ALTER PROCEDURE usp_supplier_quotation_recalc_total @quotation_id INT
AS BEGIN SET NOCOUNT ON;
    UPDATE supplier_quotations
    SET total_amount = ISNULL((SELECT SUM(subtotal) FROM supplier_quotation_details WHERE quotation_id=@quotation_id),0)
    WHERE quotation_id=@quotation_id;
END
GO
CREATE OR ALTER PROCEDURE usp_purchase_order_recalc_total @purchase_order_id INT
AS BEGIN SET NOCOUNT ON;
    UPDATE purchase_orders
    SET total_amount = ISNULL((SELECT SUM(subtotal) FROM purchase_order_details WHERE purchase_order_id=@purchase_order_id),0)
    WHERE purchase_order_id=@purchase_order_id;
END
GO

-- One PO per approved PR. With @quotation_id the supplier and prices come from that (optional) quotation;
-- without it, pass @supplier_id and the PR's estimated prices are used.
CREATE OR ALTER PROCEDURE usp_purchase_order_create
    @purchase_request_id INT, @supplier_id INT = NULL, @quotation_id INT = NULL,
    @expected_delivery_date DATE = NULL, @approved_by INT
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
            IF NOT EXISTS (SELECT 1 FROM users WHERE user_id=@approved_by AND role IN ('Purchasing','Admin') AND is_active=1)
                THROW 50470, 'Only Purchasing or Admin users can issue a purchase order.', 1;
            IF NOT EXISTS (SELECT 1 FROM purchase_requests WITH (UPDLOCK) WHERE purchase_request_id=@purchase_request_id AND approval_status='Approved')
                THROW 50471, 'Purchase request must be Approved.', 1;
            IF EXISTS (SELECT 1 FROM purchase_orders WHERE purchase_request_id=@purchase_request_id AND status<>'Cancelled')
                THROW 50472, 'A purchase order already exists for this purchase request.', 1;
            -- [P1] do not buy for an RF that was cancelled or sent back for revision
            IF NOT EXISTS (SELECT 1 FROM purchase_requests pr
                           JOIN requisitions r ON r.requisition_id = pr.requisition_id
                           WHERE pr.purchase_request_id=@purchase_request_id
                             AND r.status_id = dbo.fn_req_status_id('For Procurement'))
                THROW 50476, 'The requisition for this purchase request is no longer For Procurement (cancelled or returned).', 1;

            IF @quotation_id IS NOT NULL
            BEGIN
                SET @supplier_id = NULL;
                SELECT @supplier_id = supplier_id FROM supplier_quotations
                WHERE quotation_id=@quotation_id AND purchase_request_id=@purchase_request_id
                  AND status IN ('Received','Selected') AND valid_until >= CAST(GETDATE() AS DATE);
                IF @supplier_id IS NULL THROW 50473, 'Quotation not found for this request, or it is expired.', 1;
                IF (SELECT COUNT(*) FROM purchase_request_details WHERE purchase_request_id=@purchase_request_id)
                   <> (SELECT COUNT(*) FROM supplier_quotation_details WHERE quotation_id=@quotation_id)
                    THROW 50474, 'Quotation does not cover every line of the purchase request.', 1;
            END
            IF NOT EXISTS (SELECT 1 FROM suppliers WHERE supplier_id=@supplier_id AND is_active=1)
                THROW 50475, 'Supplier is missing or inactive.', 1;

            DECLARE @n INT = NEXT VALUE FOR seq_purchase_order_no;
            DECLARE @no VARCHAR(30) = 'PO-' + CAST(YEAR(GETDATE()) AS CHAR(4)) + '-' + RIGHT('00000' + CAST(@n AS VARCHAR(10)), 5);
            INSERT purchase_orders(po_number, purchase_request_id, supplier_id, expected_delivery_date, approved_by)
            VALUES (@no, @purchase_request_id, @supplier_id, @expected_delivery_date, @approved_by);
            DECLARE @po INT = CAST(SCOPE_IDENTITY() AS INT);

            IF @quotation_id IS NOT NULL
            BEGIN
                INSERT purchase_order_details(purchase_order_id, pr_detail_id, item_id, quantity_ordered, unit_price)
                SELECT @po, pr_detail_id, item_id, quoted_quantity, quoted_unit_price
                FROM supplier_quotation_details WHERE quotation_id=@quotation_id;
                UPDATE supplier_quotations SET status = CASE WHEN quotation_id=@quotation_id THEN 'Selected' ELSE 'Not Selected' END
                WHERE purchase_request_id=@purchase_request_id AND status IN ('Received','Selected');
            END
            ELSE
                INSERT purchase_order_details(purchase_order_id, pr_detail_id, item_id, quantity_ordered, unit_price)
                SELECT @po, pr_detail_id, item_id, quantity, estimated_unit_price
                FROM purchase_request_details WHERE purchase_request_id=@purchase_request_id;

            EXEC usp_purchase_order_recalc_total @po;
        COMMIT;
        SELECT @po AS purchase_order_id, @no AS po_number;                     -- "PO to supplier"
    END TRY
    BEGIN CATCH IF @@TRANCOUNT > 0 ROLLBACK; THROW; END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_purchase_order_cancel @purchase_order_id INT, @user_id INT
AS BEGIN SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM users WHERE user_id=@user_id AND role IN ('Purchasing','Admin') AND is_active=1)
        THROW 50480, 'Only Purchasing or Admin users can cancel a purchase order.', 1;
    IF EXISTS (SELECT 1 FROM deliveries WHERE purchase_order_id=@purchase_order_id)
        THROW 50481, 'Deliveries were already received against this purchase order.', 1;
    UPDATE purchase_orders SET status='Cancelled' WHERE purchase_order_id=@purchase_order_id AND status='Open';
    IF @@ROWCOUNT = 0 THROW 50482, 'Purchase order not found or not Open.', 1;
END
GO
