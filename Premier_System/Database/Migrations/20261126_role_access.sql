USE PremierDB;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
-- Account roles only; existing passwords and departments are preserved.
UPDATE dbo.users SET role='Purchasing' WHERE username='finance1';
UPDATE dbo.users SET role='Requestor' WHERE username='technician1';
UPDATE dbo.users SET role='Admin' WHERE username='admin';
DECLARE @name SYSNAME, @definition NVARCHAR(MAX);
DECLARE procedures CURSOR LOCAL FAST_FORWARD FOR
 SELECT name FROM sys.procedures WHERE schema_id=SCHEMA_ID('dbo')
 AND name IN ('usp_delivery_request_resupply','usp_delivery_followup_cancel');
OPEN procedures;
FETCH NEXT FROM procedures INTO @name;
WHILE @@FETCH_STATUS=0
BEGIN
 SET @definition=OBJECT_DEFINITION(OBJECT_ID('dbo.'+@name));
 IF @definition IS NULL THROW 50801,'Follow-up procedure definition is unavailable.',1;
 SET @definition=REPLACE(@definition, 'IN(''Warehouse'',''Purchasing'',''Admin'')', 'IN(''Warehouse'',''Admin'')');
 SET @definition=REPLACE(@definition, 'Only Warehouse, Purchasing or Admin users', 'Only Warehouse or Admin users');
 SET @definition='ALTER '+SUBSTRING(@definition,CHARINDEX('PROCEDURE',UPPER(@definition)),LEN(@definition));
 EXEC sys.sp_executesql @definition;
 FETCH NEXT FROM procedures INTO @name;
END;
CLOSE procedures;
DEALLOCATE procedures;
COMMIT TRANSACTION;
GO
CREATE OR ALTER PROCEDURE dbo.usp_requisitions_update
 @requisition_id INT, @purpose VARCHAR(500), @remarks VARCHAR(500)=NULL, @updated_by INT
AS
BEGIN
 SET NOCOUNT ON;
 IF NOT EXISTS(SELECT 1 FROM dbo.users WHERE user_id=@updated_by AND is_active=1)
  THROW 50802,'An active signed-in account is required.',1;
 UPDATE dbo.requisitions
 SET purpose=@purpose,remarks=@remarks,updated_at=GETDATE(),updated_by=@updated_by
 WHERE requisition_id=@requisition_id AND requestor_id=@updated_by
 AND status_id=dbo.fn_req_status_id('For Revision');
 IF @@ROWCOUNT=0 THROW 50803,'Only the owner can edit a returned requisition.',1;
END;
GO
