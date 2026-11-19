/*
   Create one Admin and one regular employee (Requestor).

   Before running:
   1. Run New-PremierPasswordHash.ps1 twice and paste each generated value below.
   2. Replace both department codes with department_code values in dbo.departments.
   3. Change employee numbers/usernames if they already exist.
*/
USE PremierDB;
GO

DECLARE @AdminDepartmentCode VARCHAR(20) = 'REPLACE_WITH_ADMIN_DEPARTMENT_CODE';
DECLARE @EmployeeDepartmentCode VARCHAR(20) = 'REPLACE_WITH_EMPLOYEE_DEPARTMENT_CODE';
DECLARE @AdminPasswordHash VARCHAR(255) = 'PASTE_ADMIN_PBKDF2_HASH_HERE';
DECLARE @EmployeePasswordHash VARCHAR(255) = 'PASTE_EMPLOYEE_PBKDF2_HASH_HERE';
DECLARE @AdminDepartmentId INT;
DECLARE @EmployeeDepartmentId INT;

SELECT @AdminDepartmentId = department_id FROM dbo.departments
WHERE department_code = @AdminDepartmentCode AND is_active = 1;
SELECT @EmployeeDepartmentId = department_id FROM dbo.departments
WHERE department_code = @EmployeeDepartmentCode AND is_active = 1;

IF @AdminDepartmentId IS NULL
    THROW 50100, 'Admin department code was not found or is inactive.', 1;
IF @EmployeeDepartmentId IS NULL
    THROW 50101, 'Employee department code was not found or is inactive.', 1;
IF @AdminPasswordHash NOT LIKE 'PBKDF2-SHA256$%'
    THROW 50102, 'Paste a generated PBKDF2-SHA256 hash for the Admin.', 1;
IF @EmployeePasswordHash NOT LIKE 'PBKDF2-SHA256$%'
    THROW 50103, 'Paste a generated PBKDF2-SHA256 hash for the employee.', 1;
IF EXISTS (SELECT 1 FROM dbo.users WHERE username IN ('admin', 'employee1')
           OR employee_no IN ('EMP-ADMIN-001', 'EMP-0001'))
    THROW 50104, 'One of the sample usernames or employee numbers already exists. Change the values first.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    EXEC dbo.usp_users_insert
        @employee_no = 'EMP-ADMIN-001',
        @username = 'admin',
        @password_hash = @AdminPasswordHash,
        @full_name = 'System Administrator',
        @email = NULL,
        @department_id = @AdminDepartmentId,
        @position_title = 'System Administrator',
        @role = 'Admin';

    EXEC dbo.usp_users_insert
        @employee_no = 'EMP-0001',
        @username = 'employee1',
        @password_hash = @EmployeePasswordHash,
        @full_name = 'Premier Employee',
        @email = NULL,
        @department_id = @EmployeeDepartmentId,
        @position_title = 'Employee',
        @role = 'Requestor';

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
