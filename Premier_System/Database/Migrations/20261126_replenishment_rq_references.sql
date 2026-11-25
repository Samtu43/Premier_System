-- RQ references for replenishment PRs. Run on PremierDB before deploying the updated client.
-- Re-runnable: existing PR/RF numbers and existing RQ references are preserved.
USE PremierDB;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @lock_result INT;
EXEC @lock_result = sys.sp_getapplock @Resource = 'Premier.RQReferenceMigration', @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 15000;
IF @lock_result < 0 THROW 50601, 'Unable to lock RQ migration.', 1;
IF COL_LENGTH('dbo.purchase_requests', 'replenishment_no') IS NULL
    ALTER TABLE dbo.purchase_requests ADD replenishment_no VARCHAR(40) NULL;
GO
IF OBJECT_ID('dbo.seq_replenishment_request_no', 'SO') IS NULL
    EXEC('CREATE SEQUENCE dbo.seq_replenishment_request_no AS BIGINT START WITH 1 INCREMENT BY 1 NO CYCLE');
GO
DECLARE @id INT, @year INT, @number BIGINT, @digits VARCHAR(20);
WHILE EXISTS (SELECT 1 FROM dbo.purchase_requests WITH (UPDLOCK, HOLDLOCK) WHERE source_type = 'Replenishment' AND replenishment_no IS NULL)
BEGIN
    SELECT TOP (1) @id = purchase_request_id, @year = YEAR(request_date)
    FROM dbo.purchase_requests WITH (UPDLOCK, HOLDLOCK)
    WHERE source_type = 'Replenishment' AND replenishment_no IS NULL
    ORDER BY request_date, purchase_request_id;
    SET @number = NEXT VALUE FOR dbo.seq_replenishment_request_no;
    SET @digits = CONVERT(VARCHAR(20), @number);
    UPDATE dbo.purchase_requests SET replenishment_no = 'RQ-' + CONVERT(CHAR(4), @year) + '-'
        + REPLICATE('0', CASE WHEN LEN(@digits) < 5 THEN 5 - LEN(@digits) ELSE 0 END) + @digits
    WHERE purchase_request_id = @id;
END;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.purchase_requests') AND name = 'uq_pr_replenishment_no')
    CREATE UNIQUE INDEX uq_pr_replenishment_no ON dbo.purchase_requests(replenishment_no) WHERE replenishment_no IS NOT NULL;
GO
CREATE OR ALTER PROCEDURE dbo.usp_inventory_replenishment_submit
    @requested_by INT,
    @lines_xml XML,
    @remarks VARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @parsed TABLE
    (
        item_id INT NOT NULL,
        quantity INT NOT NULL
    );

    INSERT INTO @parsed (item_id, quantity)
    SELECT
        X.N.value('(ItemId/text())[1]', 'INT'),
        X.N.value('(Quantity/text())[1]', 'INT')
    FROM @lines_xml.nodes('/Lines/Line') AS X(N);

    IF NOT EXISTS (SELECT 1 FROM @parsed)
        THROW 50501, 'Select at least one item.', 1;

    IF EXISTS (SELECT 1 FROM @parsed WHERE quantity <= 0)
        THROW 50502, 'Quantities must be greater than zero.', 1;

    DECLARE @lines TABLE
    (
        item_id INT NOT NULL PRIMARY KEY,
        quantity INT NOT NULL
    );

    INSERT INTO @lines (item_id, quantity)
    SELECT item_id, SUM(quantity)
    FROM @parsed
    GROUP BY item_id;

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.users
        WHERE user_id = @requested_by
          AND role IN ('Warehouse', 'Admin')
          AND is_active = 1
    )
        THROW 50503, 'Only active Warehouse or Admin users can submit replenishment requests.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM @lines L
        LEFT JOIN dbo.items I ON I.item_id = L.item_id
        WHERE I.item_id IS NULL OR I.is_active = 0
    )
        THROW 50504, 'A selected item does not exist or is inactive.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @n INT = NEXT VALUE FOR dbo.seq_purchase_request_no;
        DECLARE @pr_number VARCHAR(30) =
            'PR-' + CAST(YEAR(GETDATE()) AS CHAR(4)) + '-'
            + RIGHT('00000' + CAST(@n AS VARCHAR(10)), 5);

        DECLARE @rq_n BIGINT = NEXT VALUE FOR dbo.seq_replenishment_request_no;
        DECLARE @rq_digits VARCHAR(20) = CONVERT(VARCHAR(20), @rq_n);
        DECLARE @replenishment_no VARCHAR(40) = 'RQ-' + CONVERT(CHAR(4), YEAR(GETDATE())) + '-'
            + REPLICATE('0', CASE WHEN LEN(@rq_digits) < 5 THEN 5 - LEN(@rq_digits) ELSE 0 END) + @rq_digits;

        INSERT INTO dbo.purchase_requests
            (pr_number, requisition_id, requested_by, source_type, source_remarks, replenishment_no)
        VALUES
            (@pr_number, NULL, @requested_by, 'Replenishment', @remarks, @replenishment_no);

        DECLARE @pr_id INT = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO dbo.purchase_request_details
            (purchase_request_id, item_id, quantity, estimated_unit_price)
        SELECT @pr_id, item_id, quantity, 0
        FROM @lines;

        COMMIT TRANSACTION;

        SELECT @pr_id AS purchase_request_id, @pr_number AS pr_number, @replenishment_no AS replenishment_no;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;

GO

/* 3. Show replenishment PRs even though they have no RF */
CREATE OR ALTER PROCEDURE dbo.usp_purchase_requests_get
    @purchase_request_id INT = NULL,
    @requisition_id INT = NULL,
    @approval_status VARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT pr.*, r.requisition_no,
           CASE WHEN pr.source_type = 'Replenishment' THEN pr.replenishment_no ELSE r.requisition_no END AS source_reference,
           CASE WHEN pr.source_type = 'Replenishment'
                THEN 'Inventory replenishment'
                ELSE r.requisition_no
           END AS request_source,
           u.full_name AS requested_by_name
    FROM dbo.purchase_requests pr
    LEFT JOIN dbo.requisitions r ON r.requisition_id = pr.requisition_id
    JOIN dbo.users u ON u.user_id = pr.requested_by
    WHERE (@purchase_request_id IS NULL OR pr.purchase_request_id = @purchase_request_id)
      AND (@requisition_id IS NULL OR pr.requisition_id = @requisition_id)
      AND (@approval_status IS NULL OR pr.approval_status = @approval_status)
    ORDER BY pr.request_date DESC;
END;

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
            DECLARE @req INT, @total DECIMAL(12,2), @found BIT = 0;
            SELECT @found = 1, @req = requisition_id, @total = total_amount
            FROM purchase_requests WITH (UPDLOCK) WHERE purchase_request_id=@purchase_request_id AND approval_status='Pending';
            IF @found = 0 THROW 50463, 'Purchase request not found or not Pending.', 1;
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

            IF @decision = 'Returned' AND @req IS NOT NULL             -- connector C: the whole RF goes back for revision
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
                           LEFT JOIN requisitions r ON r.requisition_id = pr.requisition_id
                           WHERE pr.purchase_request_id=@purchase_request_id
                             AND ((pr.source_type = 'Replenishment' AND pr.requisition_id IS NULL AND pr.replenishment_no IS NOT NULL)
                                  OR (pr.source_type = 'Requisition' AND r.status_id = dbo.fn_req_status_id('For Procurement'))))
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
COMMIT TRANSACTION;
GO
