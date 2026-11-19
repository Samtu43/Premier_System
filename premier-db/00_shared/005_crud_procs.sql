/* =====================================================================
   PREMIER DATABASE - 005_crud_procs.sql
   Owner  : Daven (shared)      Branch: requisition
   Purpose: CRUD: departments, users, requisition_statuses, approval_statuses
   Needs  : 002, 004
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

/* =========================== DEPARTMENTS =========================== */
CREATE OR ALTER PROCEDURE usp_departments_insert
    @department_code VARCHAR(20), @department_name VARCHAR(100)
AS BEGIN SET NOCOUNT ON;
    INSERT departments(department_code, department_name) VALUES (@department_code, @department_name);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS department_id;
END
GO
CREATE OR ALTER PROCEDURE usp_departments_update
    @department_id INT, @department_code VARCHAR(20), @department_name VARCHAR(100), @is_active BIT
AS BEGIN SET NOCOUNT ON;
    UPDATE departments SET department_code=@department_code, department_name=@department_name, is_active=@is_active
    WHERE department_id=@department_id;
    IF @@ROWCOUNT = 0 THROW 50001, 'Department not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE usp_departments_get @department_id INT = NULL, @active_only BIT = 0
AS BEGIN SET NOCOUNT ON;
    SELECT * FROM departments
    WHERE (@department_id IS NULL OR department_id=@department_id) AND (@active_only=0 OR is_active=1)
    ORDER BY department_name;
END
GO
CREATE OR ALTER PROCEDURE usp_departments_deactivate @department_id INT
AS BEGIN SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM users WHERE department_id=@department_id AND is_active=1)
        THROW 50002, 'Department still has active users.', 1;
    UPDATE departments SET is_active=0 WHERE department_id=@department_id;
    IF @@ROWCOUNT = 0 THROW 50001, 'Department not found.', 1;
END
GO

/* ============================== USERS ============================== */
CREATE OR ALTER PROCEDURE usp_user_authenticate @username VARCHAR(50)
AS BEGIN SET NOCOUNT ON;
    -- Password verification is performed by the client using the versioned PBKDF2-SHA256 format.
    -- Only active accounts are returned; never use usp_users_get for credential verification.
    SELECT user_id, username, password_hash, full_name, role, department_id
    FROM users
    WHERE username=@username AND is_active=1;
END
GO

CREATE OR ALTER PROCEDURE usp_users_insert
    @employee_no VARCHAR(30), @username VARCHAR(50), @password_hash VARCHAR(255), @full_name VARCHAR(150),
    @email VARCHAR(100) = NULL, @department_id INT, @position_title VARCHAR(100) = NULL, @role VARCHAR(30)
AS BEGIN SET NOCOUNT ON;
    INSERT users(employee_no, username, password_hash, full_name, email, department_id, position_title, role)
    VALUES (@employee_no, @username, @password_hash, @full_name, @email, @department_id, @position_title, @role);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS user_id;
END
GO
CREATE OR ALTER PROCEDURE usp_users_update
    @user_id INT, @full_name VARCHAR(150), @email VARCHAR(100) = NULL, @department_id INT,
    @position_title VARCHAR(100) = NULL, @role VARCHAR(30), @is_active BIT,
    @password_hash VARCHAR(255) = NULL                         -- NULL = keep current password
AS BEGIN SET NOCOUNT ON;
    UPDATE users SET full_name=@full_name, email=@email, department_id=@department_id,
           position_title=@position_title, role=@role, is_active=@is_active,
           password_hash = ISNULL(@password_hash, password_hash)
    WHERE user_id=@user_id;
    IF @@ROWCOUNT = 0 THROW 50003, 'User not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE usp_users_get @user_id INT = NULL, @role VARCHAR(30) = NULL, @active_only BIT = 0
AS BEGIN SET NOCOUNT ON;                                       -- never returns password_hash
    SELECT u.user_id, u.employee_no, u.username, u.full_name, u.email, u.department_id,
           d.department_name, u.position_title, u.role, u.is_active, u.created_at
    FROM users u JOIN departments d ON d.department_id=u.department_id
    WHERE (@user_id IS NULL OR u.user_id=@user_id) AND (@role IS NULL OR u.role=@role)
      AND (@active_only=0 OR u.is_active=1)
    ORDER BY u.full_name;
END
GO
CREATE OR ALTER PROCEDURE usp_users_deactivate @user_id INT
AS BEGIN SET NOCOUNT ON;
    UPDATE users SET is_active=0 WHERE user_id=@user_id;
    IF @@ROWCOUNT = 0 THROW 50003, 'User not found.', 1;
END
GO

/* ====================== REQUISITION_STATUSES / APPROVAL_STATUSES ====================== */
CREATE OR ALTER PROCEDURE usp_requisition_statuses_insert @status_name VARCHAR(30)
AS BEGIN SET NOCOUNT ON;
    INSERT requisition_statuses(status_name) VALUES (@status_name);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS status_id;
END
GO
CREATE OR ALTER PROCEDURE usp_requisition_statuses_update @status_id INT, @status_name VARCHAR(30)
AS BEGIN SET NOCOUNT ON;
    UPDATE requisition_statuses SET status_name=@status_name WHERE status_id=@status_id;
    IF @@ROWCOUNT = 0 THROW 50010, 'Requisition status not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE usp_requisition_statuses_get @status_id INT = NULL
AS BEGIN SET NOCOUNT ON;
    SELECT * FROM requisition_statuses WHERE (@status_id IS NULL OR status_id=@status_id) ORDER BY status_id;
END
GO
CREATE OR ALTER PROCEDURE usp_approval_statuses_insert @status_name VARCHAR(20)
AS BEGIN SET NOCOUNT ON;
    INSERT approval_statuses(status_name) VALUES (@status_name);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS approval_status_id;
END
GO
CREATE OR ALTER PROCEDURE usp_approval_statuses_update @approval_status_id INT, @status_name VARCHAR(20)
AS BEGIN SET NOCOUNT ON;
    UPDATE approval_statuses SET status_name=@status_name WHERE approval_status_id=@approval_status_id;
    IF @@ROWCOUNT = 0 THROW 50011, 'Approval status not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE usp_approval_statuses_get @approval_status_id INT = NULL
AS BEGIN SET NOCOUNT ON;
    SELECT * FROM approval_statuses WHERE (@approval_status_id IS NULL OR approval_status_id=@approval_status_id) ORDER BY approval_status_id;
END
GO
