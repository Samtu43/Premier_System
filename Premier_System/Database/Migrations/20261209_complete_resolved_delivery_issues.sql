USE [PremierDB];
GO

IF COL_LENGTH(N'dbo.delivery_replacements', N'received_quantity') IS NULL
    THROW 50820, 'Run the delivery follow-up migration first; received_quantity is missing.', 1;
GO

/* Mark the original damaged/short delivery complete once every affected unit
   has been received through its replacement or shortage follow-up. */
CREATE OR ALTER TRIGGER dbo.tr_delivery_replacements_complete_origin
ON dbo.delivery_replacements
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH affected_deliveries AS (
        SELECT DISTINCT origin.delivery_id
        FROM inserted AS changed
        JOIN dbo.delivery_details AS origin_detail
            ON origin_detail.delivery_detail_id = changed.delivery_detail_id
        JOIN dbo.deliveries AS origin
            ON origin.delivery_id = origin_detail.delivery_id
    )
    UPDATE origin
    SET delivery_status = 'Complete'
    FROM dbo.deliveries AS origin
    JOIN affected_deliveries AS affected
        ON affected.delivery_id = origin.delivery_id
    WHERE origin.delivery_status IN ('With Damage', 'Partial')
      AND EXISTS (
          SELECT 1
          FROM dbo.delivery_details AS issue
          WHERE issue.delivery_id = origin.delivery_id
            AND (issue.quantity_damaged > 0 OR issue.quantity_short > 0)
      )
      AND NOT EXISTS (
          SELECT 1
          FROM dbo.delivery_details AS issue
          WHERE issue.delivery_id = origin.delivery_id
            AND (
                issue.quantity_damaged > COALESCE((
                    SELECT SUM(request.received_quantity)
                    FROM dbo.delivery_replacements AS request
                    WHERE request.delivery_detail_id = issue.delivery_detail_id
                      AND request.request_type = 'Replacement'
                ), 0)
                OR issue.quantity_short > COALESCE((
                    SELECT SUM(request.received_quantity)
                    FROM dbo.delivery_replacements AS request
                    WHERE request.delivery_detail_id = issue.delivery_detail_id
                      AND request.request_type = 'Shortage'
                ), 0)
            )
      );
END;
GO

/* Apply the resolved status to follow-ups that were already received. */
;WITH damaged_deliveries AS (
    SELECT DISTINCT d.delivery_id
    FROM dbo.deliveries AS d
    JOIN dbo.delivery_details AS issue ON issue.delivery_id = d.delivery_id
    WHERE d.delivery_status IN ('With Damage', 'Partial')
      AND (issue.quantity_damaged > 0 OR issue.quantity_short > 0)
)
UPDATE origin
SET delivery_status = 'Complete'
FROM dbo.deliveries AS origin
JOIN damaged_deliveries AS affected ON affected.delivery_id = origin.delivery_id
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.delivery_details AS issue
    WHERE issue.delivery_id = origin.delivery_id
      AND (
          issue.quantity_damaged > COALESCE((
              SELECT SUM(request.received_quantity)
              FROM dbo.delivery_replacements AS request
              WHERE request.delivery_detail_id = issue.delivery_detail_id
                AND request.request_type = 'Replacement'
          ), 0)
          OR issue.quantity_short > COALESCE((
              SELECT SUM(request.received_quantity)
              FROM dbo.delivery_replacements AS request
              WHERE request.delivery_detail_id = issue.delivery_detail_id
                AND request.request_type = 'Shortage'
          ), 0)
      )
);
GO
