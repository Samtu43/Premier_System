USE [PremierDB];
GO

/* Supplier DR numbers are optional and may be reused across deliveries. */
IF EXISTS (
    SELECT 1
    FROM sys.key_constraints
    WHERE parent_object_id = OBJECT_ID(N'dbo.deliveries')
      AND name = N'uq_del_dr'
      AND type = N'UQ'
)
    ALTER TABLE dbo.deliveries DROP CONSTRAINT uq_del_dr;
ELSE IF EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.deliveries')
      AND name = N'uq_del_dr'
      AND is_unique = 1
      AND is_unique_constraint = 0
)
    DROP INDEX uq_del_dr ON dbo.deliveries;
GO

IF EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.deliveries')
      AND name = N'dr_number'
      AND is_nullable = 0
)
    ALTER TABLE dbo.deliveries ALTER COLUMN dr_number VARCHAR(50) NULL;
GO
