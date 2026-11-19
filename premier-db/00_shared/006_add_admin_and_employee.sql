
/*
    PREMIER SYSTEM
    Create one Admin, one Technician, and one Finance Employee.

    BEFORE RUNNING:
    1. Generate three password hashes using New-PremierPasswordHash.ps1.
    2. Paste the corresponding hashes below.
    3. Verify that OPS, TECH, and FIN exist and are active.
    4. Verify that Admin and Requestor roles exist.
    5. Check that the usernames and employee numbers are unique.
*/

USE PremierDB;
GO

SET NOCOUNT ON;

-- ==========================================
-- 1. DEPARTMENT ASSIGNMENTS
-- ==========================================

DECLARE @AdminDepartmentCode VARCHAR(20) = 'OPS';
DECLARE @TechDepartmentCode VARCHAR(20) = 'TECH';
DECLARE @FinanceDepartmentCode VARCHAR(20) = 'FIN';

DECLARE @AdminDepartmentId INT;
DECLARE @TechDepartmentId INT;
DECLARE @FinanceDepartmentId INT;

-- ==========================================
-- 2. PASSWORD HASHES
-- ==========================================

DECLARE @AdminPasswordHash VARCHAR(255) = 'PBKDF2-SHA256$120000$h/ZZ7by8GzQJNoins/a7Pg==$Wh/k8SWp58S117RxTM2uSd7H1VVFgR38/1xLfKOgNho=';

DECLARE @TechPasswordHash VARCHAR(255) = 'PBKDF2-SHA256$120000$VlUCqrHss3icqdXTVv3WDA==$Je6/mNWKzdFS0kILHJLP6/SCnYmGtgxyssaCqt1ZKUs=';

DECLARE @FinancePasswordHash VARCHAR(255) = 'PBKDF2-SHA256$120000$khq06EFAM5OQPDveEbj1Ow==$AZbOQip2My6/tg1oV5BMaJnmxZW1Hm4iK6AEMmm0odU=';

-- ==========================================
-- 3. RETRIEVE DEPARTMENT IDs
-- ==========================================

SELECT @AdminDepartmentId = department_id
FROM dbo.departments
WHERE department_code = @AdminDepartmentCode
AND is_active = 1;

SELECT @TechDepartmentId = department_id
FROM dbo.departments
WHERE department_code = @TechDepartmentCode
AND is_active = 1;

SELECT @FinanceDepartmentId = department_id
FROM dbo.departments
WHERE department_code = @FinanceDepartmentCode
AND is_active = 1;

-- ==========================================
-- 4. VALIDATIONS
-- ==========================================

IF @AdminDepartmentId IS NULL
    THROW 50100, 'Admin department OPS was not found or is inactive.', 1;

IF @TechDepartmentId IS NULL
    THROW 50101, 'Technical department TECH was not found or is inactive.', 1;

IF @FinanceDepartmentId IS NULL
    THROW 50102, 'Finance department FIN was not found or is inactive.', 1;

IF @AdminPasswordHash NOT LIKE 'PBKDF2-SHA256$%'
    THROW 50103, 'Invalid Admin password hash.', 1;

IF @TechPasswordHash NOT LIKE 'PBKDF2-SHA256$%'
    THROW 50104, 'Invalid Technician password hash.', 1;

IF @FinancePasswordHash NOT LIKE 'PBKDF2-SHA256$%'
    THROW 50105, 'Invalid Finance password hash.', 1;

IF EXISTS (
    SELECT 1
    FROM dbo.users
    WHERE username IN ('admin', 'technician1', 'finance1')
       OR employee_no IN (
           'EMP-ADMIN-001',
           'EMP-TECH-001',
           'EMP-FIN-001'
       )
)
    THROW 50106, 'A username or employee number already exists. Change the sample values.', 1;

-- ==========================================
-- 5. CREATE ACCOUNTS
-- ==========================================

BEGIN TRY

    BEGIN TRANSACTION;

    -- ADMIN ACCOUNT
    EXEC dbo.usp_users_insert
        @employee_no = 'EMP-ADMIN-001',
        @username = 'admin',
        @password_hash = @AdminPasswordHash,
        @full_name = 'System Administrator',
        @email = NULL,
        @department_id = @AdminDepartmentId,
        @position_title = 'System Administrator',
        @role = 'Admin';

    -- TECHNICIAN ACCOUNT
    EXEC dbo.usp_users_insert
        @employee_no = 'EMP-TECH-001',
        @username = 'technician1',
        @password_hash = @TechPasswordHash,
        @full_name = 'Technical Employee',
        @email = NULL,
        @department_id = @TechDepartmentId,
        @position_title = 'Technician',
        @role = 'Requestor';

    -- FINANCE EMPLOYEE ACCOUNT
    EXEC dbo.usp_users_insert
        @employee_no = 'EMP-FIN-001',
        @username = 'finance1',
        @password_hash = @FinancePasswordHash,
        @full_name = 'Finance Employee',
        @email = NULL,
        @department_id = @FinanceDepartmentId,
        @position_title = 'Finance Officer',
        @role = 'Requestor';

    COMMIT TRANSACTION;

    PRINT 'Successfully created all three accounts.';

END TRY

BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;
GO

-- ==========================================
-- 6. VERIFY CREATED ACCOUNTS
-- ==========================================

SELECT
    u.employee_no,
    u.username,
    u.full_name,
    d.department_code,
    d.department_name,
    u.position_title,
    u.role
FROM dbo.users u
INNER JOIN dbo.departments d
    ON u.department_id = d.department_id
WHERE u.username IN ('admin', 'technician1', 'finance1')
ORDER BY u.employee_no;
GO
