-- Allow the same supplier DR number to be recorded on multiple deliveries.
USE [PremierDB];
GO
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @lock_result INT;
    EXEC @lock_result = sys.sp_getapplock
        @Resource = 'Premier.AllowDuplicateDeliveryDr',
        @LockMode = 'Exclusive',
        @LockOwner = 'Transaction',
        @LockTimeout = 15000;
    IF @lock_result < 0
        THROW 50720, 'Unable to lock the duplicate DR number migration.', 1;

    IF EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE parent_object_id = OBJECT_ID('dbo.deliveries')
          AND name = 'uq_del_dr'
          AND type = 'UQ'
    )
        EXEC ('ALTER TABLE dbo.deliveries DROP CONSTRAINT uq_del_dr;');
    ELSE IF EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID('dbo.deliveries')
          AND name = 'uq_del_dr'
          AND is_unique = 1
          AND is_unique_constraint = 0
    )
        EXEC ('DROP INDEX uq_del_dr ON dbo.deliveries;');

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
