-- Run on PremierDB before deploying the updated Inventory client.
-- Existing lines remain NULL: historical stock values cannot be reconstructed.
-- Resubmission updates quantities without overwriting the original stock snapshot.
USE PremierDB;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
IF COL_LENGTH('dbo.purchase_request_details','available_at_submission') IS NULL
    ALTER TABLE dbo.purchase_request_details ADD available_at_submission INT NULL;
IF COL_LENGTH('dbo.purchase_request_details','reorder_point_at_submission') IS NULL
    ALTER TABLE dbo.purchase_request_details ADD reorder_point_at_submission INT NULL;
IF COL_LENGTH('dbo.purchase_request_details','unit_at_submission') IS NULL
    ALTER TABLE dbo.purchase_request_details ADD unit_at_submission VARCHAR(20) NULL;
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

        IF OBJECT_ID('dbo.usp_replenishment_guard','P') IS NOT NULL
            EXEC dbo.usp_replenishment_guard @lines_xml, NULL;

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
            (purchase_request_id, item_id, quantity, estimated_unit_price,
             available_at_submission, reorder_point_at_submission, unit_at_submission)
        SELECT @pr_id, L.item_id, L.quantity, 0,
            S.available_qty, I.reorder_point, I.unit_of_measure
        FROM @lines L
        JOIN dbo.items I ON I.item_id=L.item_id
        JOIN dbo.v_item_stock S ON S.item_id=L.item_id;

        COMMIT TRANSACTION;

        SELECT @pr_id AS purchase_request_id, @pr_number AS pr_number, @replenishment_no AS replenishment_no;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;


GO
