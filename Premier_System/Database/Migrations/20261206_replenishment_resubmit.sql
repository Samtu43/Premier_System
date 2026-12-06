USE PremierDB;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
SET XACT_ABORT ON;
IF OBJECT_ID('dbo.replenishment_revision_history','U') IS NULL
BEGIN
    CREATE TABLE dbo.replenishment_revision_history (
        revision_id INT IDENTITY PRIMARY KEY,
        purchase_request_id INT NOT NULL REFERENCES dbo.purchase_requests(purchase_request_id),
        revised_by INT NOT NULL REFERENCES dbo.users(user_id),
        revised_at DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        previous_reviewed_by INT NULL,
        previous_reviewed_at DATETIME NULL,
        return_remarks VARCHAR(500) NULL,
        previous_budget_status VARCHAR(30) NOT NULL,
        previous_total DECIMAL(12,2) NOT NULL,
        previous_request_remarks VARCHAR(500) NULL,
        revised_request_remarks VARCHAR(500) NOT NULL,
        previous_lines XML NOT NULL,
        revised_lines XML NOT NULL
    );
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_inventory_replenishment_resubmit
    @purchase_request_id INT,
    @requested_by INT,
    @expected_reviewed_at DATETIME = NULL,
    @lines_xml XML,
    @remarks VARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET ANSI_PADDING ON;
    SET ANSI_WARNINGS ON;
    SET ARITHABORT ON;
    SET CONCAT_NULL_YIELDS_NULL ON;
    SET NUMERIC_ROUNDABORT OFF;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.users WHERE user_id=@requested_by
                       AND is_active=1 AND role IN ('Admin','Warehouse'))
            THROW 50900, 'Only active Warehouse or Admin users can resubmit replenishment requests.', 1;
        DECLARE @found BIT=0, @pr_number VARCHAR(30), @rq_number VARCHAR(40),
            @reviewed_at DATETIME, @reviewed_by INT, @return_remarks VARCHAR(500),
            @old_remarks VARCHAR(500), @budget VARCHAR(30), @total DECIMAL(12,2), @old_lines XML;
        SELECT @found=1, @pr_number=pr_number, @rq_number=replenishment_no,
            @reviewed_at=approval_date, @reviewed_by=approved_by, @return_remarks=review_remarks,
            @old_remarks=source_remarks, @budget=budget_status, @total=total_amount
        FROM dbo.purchase_requests WITH (UPDLOCK,HOLDLOCK)
        WHERE purchase_request_id=@purchase_request_id AND source_type='Replenishment'
          AND requisition_id IS NULL AND approval_status='Returned';
        IF @found=0 THROW 50901, 'This replenishment request is no longer Returned. Refresh the record.', 1;
        IF @reviewed_at<>@expected_reviewed_at
           OR (@reviewed_at IS NULL AND @expected_reviewed_at IS NOT NULL)
           OR (@reviewed_at IS NOT NULL AND @expected_reviewed_at IS NULL)
            THROW 50902, 'The return review changed. Reopen the record before revising it.', 1;
        IF EXISTS (SELECT 1 FROM dbo.purchase_orders WITH (UPDLOCK,HOLDLOCK)
                   WHERE purchase_request_id=@purchase_request_id AND status<>'Cancelled')
            THROW 50903, 'A purchase order already exists for this request. It cannot be revised.', 1;
        IF NULLIF(LTRIM(RTRIM(@remarks)), '') IS NULL
            THROW 50904, 'Select a replenishment reason.', 1;
        DECLARE @lines TABLE(item_id INT NOT NULL PRIMARY KEY, quantity INT NOT NULL);
        INSERT @lines(item_id,quantity)
        SELECT N.value('(ItemId/text())[1]','INT'),N.value('(Quantity/text())[1]','INT')
        FROM @lines_xml.nodes('/Lines/Line') X(N);
        IF NOT EXISTS(SELECT 1 FROM @lines) OR EXISTS(SELECT 1 FROM @lines WHERE quantity<=0)
            THROW 50905, 'Every item requires a quantity greater than zero.', 1;
        IF EXISTS(SELECT item_id FROM @lines EXCEPT SELECT item_id FROM dbo.purchase_request_details WHERE purchase_request_id=@purchase_request_id)
           OR EXISTS(SELECT item_id FROM dbo.purchase_request_details WHERE purchase_request_id=@purchase_request_id EXCEPT SELECT item_id FROM @lines)
            THROW 50906, 'The item list changed. Reopen the saved request.', 1;
        IF EXISTS(SELECT 1 FROM @lines l LEFT JOIN dbo.items i ON i.item_id=l.item_id
                  WHERE i.item_id IS NULL OR ISNULL(i.is_active,0)=0)
            THROW 50907, 'An item is inactive or no longer exists.', 1;
        SET @old_lines=(SELECT pr_detail_id AS DetailId,item_id AS ItemId,quantity AS Quantity,
            estimated_unit_price AS EstimatedUnitPrice FROM dbo.purchase_request_details
            WHERE purchase_request_id=@purchase_request_id ORDER BY pr_detail_id FOR XML PATH('Line'),ROOT('Lines'),TYPE);
        INSERT dbo.replenishment_revision_history(purchase_request_id,revised_by,previous_reviewed_by,
            previous_reviewed_at,return_remarks,previous_budget_status,previous_total,previous_request_remarks,
            revised_request_remarks,previous_lines,revised_lines)
        VALUES(@purchase_request_id,@requested_by,@reviewed_by,@reviewed_at,@return_remarks,@budget,@total,
            @old_remarks,@remarks,@old_lines,@lines_xml);
        UPDATE pd SET quantity=l.quantity,estimated_unit_price=0
        FROM dbo.purchase_request_details pd JOIN @lines l ON l.item_id=pd.item_id
        WHERE pd.purchase_request_id=@purchase_request_id;
        -- Preserve old offers as history; they must not price the revised quantities.
        UPDATE dbo.supplier_quotations SET status='Not Selected'
        WHERE purchase_request_id=@purchase_request_id AND status IN ('Received','Selected');
        UPDATE dbo.purchase_requests SET source_remarks=@remarks,approval_status='Pending',
            budget_status='Pending',total_amount=0,approved_by=NULL,approval_date=NULL,review_remarks=NULL
        WHERE purchase_request_id=@purchase_request_id;
        COMMIT TRANSACTION;
        SELECT @purchase_request_id AS purchase_request_id,@pr_number AS pr_number,@rq_number AS replenishment_no;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
