/* =====================================================================
   PREMIER DATABASE - 103_workflow_procs.sql
   Owner  : Daven      Branch: requisition
   Purpose: Screens 3-4: review, resubmit, cancel (+ reset_lines helper, t_approved_qty type)
   Needs  : 101, 102, 00_shared/004
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

IF TYPE_ID('dbo.t_approved_qty') IS NULL
    CREATE TYPE dbo.t_approved_qty AS TABLE (requisition_detail_id INT PRIMARY KEY, approved_qty INT NOT NULL);

GO

/* ===================== 1. REQUISITION: REVIEW / REVISE / CANCEL ===================== */
CREATE OR ALTER PROCEDURE usp_requisition_reset_lines @requisition_id INT      -- helper
AS BEGIN SET NOCOUNT ON;
    UPDATE requisition_details SET approved_qty = NULL, reserved_qty = 0 WHERE requisition_id = @requisition_id;
END
GO

-- "Is approved?"  Y = Approved  |  N = Revision Requested (returns RF for revision)
CREATE OR ALTER PROCEDURE usp_requisition_review
    @requisition_id INT, @reviewer_id INT, @approval_status_id INT, @remarks VARCHAR(500) = NULL,
    @approved_qty dbo.t_approved_qty READONLY               -- optional per-line override; empty = approve as requested
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @decision VARCHAR(20) = (SELECT status_name FROM approval_statuses WHERE approval_status_id=@approval_status_id);
    DECLARE @role VARCHAR(30), @rev_dept INT, @requestor INT, @req_dept INT;
    DECLARE @inventory_lock INT, @purchase_request_id INT, @purchase_request_no VARCHAR(30);
    SELECT @role = role, @rev_dept = department_id FROM users WHERE user_id=@reviewer_id AND is_active=1;
    BEGIN TRY
        BEGIN TRAN;
            SELECT @requestor = requestor_id, @req_dept = department_id
            FROM requisitions WITH (UPDLOCK)
            WHERE requisition_id=@requisition_id AND status_id=dbo.fn_req_status_id('Pending');
            IF @requestor IS NULL THROW 50410, 'Requisition not found or not Pending.', 1;
            IF @decision IS NULL  THROW 50411, 'Unknown approval status.', 1;
            IF ISNULL(@role,'') NOT IN ('Department Head','Staff In Charge','Admin')
                THROW 50412, 'Only the Department Head / staff in charge (or Admin) can review a requisition.', 1;
            IF @role <> 'Admin' AND @rev_dept <> @req_dept
                THROW 50413, 'Reviewer must belong to the requesting department.', 1;
            IF @reviewer_id = @requestor AND @role <> 'Admin' THROW 50414, 'Requestor cannot review their own requisition.', 1;
            IF NOT EXISTS (SELECT 1 FROM requisition_details WHERE requisition_id=@requisition_id)
                THROW 50415, 'Requisition has no line items.', 1;
            IF @decision = 'Revision Requested' AND NULLIF(LTRIM(RTRIM(ISNULL(@remarks,''))),'') IS NULL
                THROW 50416, 'Remarks are required when returning a requisition for revision.', 1;

            -- [P3] an approval with every line at 0 would leave the RF 'Reserved' with nothing to issue
            IF @decision = 'Approved' AND NOT EXISTS (
                   SELECT 1 FROM requisition_details rd
                   LEFT JOIN @approved_qty t ON t.requisition_detail_id = rd.requisition_detail_id
                   WHERE rd.requisition_id=@requisition_id AND COALESCE(t.approved_qty, rd.requested_qty) > 0)
                THROW 50417, 'At least one line must have an approved quantity above zero; otherwise return the requisition for revision.', 1;

            INSERT requisition_approvals(requisition_id, step_no, approver_id, approval_status_id, remarks)
            VALUES (@requisition_id, 1, @reviewer_id, @approval_status_id, @remarks);

            IF @decision = 'Approved'
            BEGIN
                UPDATE rd SET approved_qty = COALESCE(t.approved_qty, rd.requested_qty)
                FROM requisition_details rd
                LEFT JOIN @approved_qty t ON t.requisition_detail_id = rd.requisition_detail_id
                WHERE rd.requisition_id = @requisition_id;

                -- Approval hands the requisition to inventory automatically. Lock stock rows
                -- before reserving so simultaneous approvals cannot reserve the same stock.
                SELECT @inventory_lock = COUNT(*)
                FROM inventory WITH (UPDLOCK, HOLDLOCK)
                WHERE item_id IN (SELECT item_id FROM requisition_details WHERE requisition_id=@requisition_id);

                UPDATE rd
                SET reserved_qty = CASE WHEN COALESCE(s.available_qty, 0) <= 0 THEN 0
                                        WHEN COALESCE(s.available_qty, 0) < rd.approved_qty THEN COALESCE(s.available_qty, 0)
                                        ELSE rd.approved_qty END
                FROM requisition_details rd
                LEFT JOIN v_item_stock s ON s.item_id = rd.item_id
                WHERE rd.requisition_id = @requisition_id;

                UPDATE requisitions
                SET status_id = CASE WHEN EXISTS (
                        SELECT 1 FROM requisition_details
                        WHERE requisition_id=@requisition_id AND reserved_qty < approved_qty)
                    THEN dbo.fn_req_status_id('For Procurement')
                    ELSE dbo.fn_req_status_id('Reserved') END,
                    updated_at=GETDATE(), updated_by=@reviewer_id
                WHERE requisition_id=@requisition_id;

                -- Create a pending purchase request for the remaining shortfall in the same
                -- transaction. Purchasing can then enter prices and perform its normal review.
                IF EXISTS (SELECT 1 FROM v_requisition_line_progress
                           WHERE requisition_id=@requisition_id AND shortfall_qty > 0)
                   AND NOT EXISTS (SELECT 1 FROM purchase_requests
                                   WHERE requisition_id=@requisition_id
                                     AND approval_status IN ('Pending','Approved'))
                BEGIN
                    DECLARE @purchase_request_sequence INT = NEXT VALUE FOR seq_purchase_request_no;
                    SET @purchase_request_no = 'PR-' + CAST(YEAR(GETDATE()) AS CHAR(4)) + '-'
                        + RIGHT('00000' + CAST(@purchase_request_sequence AS VARCHAR(10)), 5);
                    INSERT purchase_requests(pr_number, requisition_id, requested_by)
                    VALUES (@purchase_request_no, @requisition_id, @reviewer_id);
                    SET @purchase_request_id = CAST(SCOPE_IDENTITY() AS INT);

                    INSERT purchase_request_details(purchase_request_id, item_id, quantity, estimated_unit_price)
                    SELECT @purchase_request_id, item_id, shortfall_qty, 0
                    FROM v_requisition_line_progress
                    WHERE requisition_id=@requisition_id AND shortfall_qty > 0;
                END
            END
            ELSE
            BEGIN
                EXEC usp_requisition_reset_lines @requisition_id;
                UPDATE requisitions SET status_id=dbo.fn_req_status_id('For Revision'), updated_at=GETDATE(), updated_by=@reviewer_id
                WHERE requisition_id=@requisition_id;
            END
        COMMIT;
    END TRY
    BEGIN CATCH IF @@TRANCOUNT > 0 ROLLBACK; THROW; END CATCH
END
GO

/* LINQ-to-SQL wrapper: accepts approved quantities as XML text because DBML cannot map TVPs. */
CREATE OR ALTER PROCEDURE usp_requisition_review_linq
    @requisition_id INT, @reviewer_id INT, @approval_status_id INT,
    @approved_qty_xml NVARCHAR(MAX), @remarks VARCHAR(500) = NULL
AS BEGIN SET NOCOUNT ON;
    DECLARE @payload XML = TRY_CONVERT(XML, @approved_qty_xml);
    IF @payload IS NULL THROW 50422, 'approved_qty_xml must contain valid XML.', 1;

    DECLARE @approved_qty dbo.t_approved_qty;
    INSERT @approved_qty (requisition_detail_id, approved_qty)
    SELECT n.value('(requisition_detail_id/text())[1]', 'INT'),
           n.value('(approved_qty/text())[1]', 'INT')
    FROM @payload.nodes('/lines/line') AS x(n);

    EXEC dbo.usp_requisition_review
        @requisition_id=@requisition_id, @reviewer_id=@reviewer_id,
        @approval_status_id=@approval_status_id, @remarks=@remarks, @approved_qty=@approved_qty;
END
GO

-- "Revise requisition?"  Y: requestor edits the RF (02 procs) then resubmits -> back to review (connector A)
CREATE OR ALTER PROCEDURE usp_requisition_resubmit @requisition_id INT, @user_id INT
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM requisitions WHERE requisition_id=@requisition_id
                   AND status_id=dbo.fn_req_status_id('For Revision')
                   AND (requestor_id=@user_id OR EXISTS (SELECT 1 FROM users WHERE user_id=@user_id AND role='Admin')))
        THROW 50420, 'Requisition is not For Revision, or you are not the requestor/Admin.', 1;
    IF NOT EXISTS (SELECT 1 FROM requisition_details WHERE requisition_id=@requisition_id)
        THROW 50421, 'Requisition has no line items.', 1;
    UPDATE requisitions SET status_id=dbo.fn_req_status_id('Pending'), updated_at=GETDATE(), updated_by=@user_id
    WHERE requisition_id=@requisition_id;
END
GO

-- "Revise requisition?"  N: stop (connector D). Also usable while the RF is still open.
CREATE OR ALTER PROCEDURE usp_requisition_cancel @requisition_id INT, @user_id INT
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
            IF NOT EXISTS (SELECT 1 FROM requisitions WITH (UPDLOCK)
                           WHERE requisition_id=@requisition_id
                             AND status_id IN (dbo.fn_req_status_id('Pending'), dbo.fn_req_status_id('For Revision'),
                                               dbo.fn_req_status_id('Approved'), dbo.fn_req_status_id('Reserved'),
                                               dbo.fn_req_status_id('For Procurement'))
                             AND (requestor_id=@user_id OR EXISTS (SELECT 1 FROM users WHERE user_id=@user_id AND role='Admin')))
                THROW 50430, 'Cannot cancel: not found, already processed, or you are not the requestor/Admin.', 1;
            IF EXISTS (SELECT 1 FROM inventory_issuances WHERE requisition_id=@requisition_id AND status='Issued')
                THROW 50431, 'Items were already issued; cancellation is not allowed.', 1;
            EXEC usp_requisition_reset_lines @requisition_id;                         -- release reservations
            -- [P2] cancel Open POs that have no deliveries yet, then PRs (Pending/Approved) with no active PO.
            --      A PO that already received goods stays open: the stock is physically here.
            UPDATE po SET status='Cancelled'
            FROM purchase_orders po
            JOIN purchase_requests pr ON pr.purchase_request_id = po.purchase_request_id
            WHERE pr.requisition_id=@requisition_id AND po.status='Open'
              AND NOT EXISTS (SELECT 1 FROM deliveries d WHERE d.purchase_order_id = po.purchase_order_id);
            UPDATE pr SET approval_status='Cancelled'
            FROM purchase_requests pr
            WHERE pr.requisition_id=@requisition_id AND pr.approval_status IN ('Pending','Approved')
              AND NOT EXISTS (SELECT 1 FROM purchase_orders po
                              WHERE po.purchase_request_id = pr.purchase_request_id AND po.status <> 'Cancelled');
            UPDATE requisitions SET status_id=dbo.fn_req_status_id('Cancelled'), updated_at=GETDATE(), updated_by=@user_id
            WHERE requisition_id=@requisition_id;
        COMMIT;
    END TRY
    BEGIN CATCH IF @@TRANCOUNT > 0 ROLLBACK; THROW; END CATCH
END
GO
