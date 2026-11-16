/* =====================================================================
   PREMIER DATABASE - 002_tables.sql
   Owner  : Daven (shared)      Branch: requisition
   Purpose: departments, users, requisition_statuses, approval_statuses (+ users index)
   Needs  : 001
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

/* ---------- 1. MASTER / REFERENCE TABLES ---------- */
CREATE TABLE departments (
    department_id   INT IDENTITY(1,1) CONSTRAINT pk_departments PRIMARY KEY,
    department_code VARCHAR(20)  NOT NULL CONSTRAINT uq_departments_code UNIQUE,
    department_name VARCHAR(100) NOT NULL CONSTRAINT uq_departments_name UNIQUE,
    is_active       BIT          NOT NULL CONSTRAINT df_departments_active DEFAULT 1
);
GO
CREATE TABLE users (
    user_id        INT IDENTITY(1,1) CONSTRAINT pk_users PRIMARY KEY,
    employee_no    VARCHAR(30)  NOT NULL CONSTRAINT uq_users_employee_no UNIQUE,
    username       VARCHAR(50)  NOT NULL CONSTRAINT uq_users_username UNIQUE,
    password_hash  VARCHAR(255) NOT NULL,
    full_name      VARCHAR(150) NOT NULL,
    email          VARCHAR(100) NULL,
    department_id  INT          NOT NULL CONSTRAINT fk_users_department REFERENCES departments(department_id),
    position_title VARCHAR(100) NULL,
    role           VARCHAR(30)  NOT NULL
        CONSTRAINT ck_users_role CHECK (role IN ('Requestor','Department Head','Staff In Charge','Purchasing','Warehouse','Admin')),
    is_active      BIT          NOT NULL CONSTRAINT df_users_active DEFAULT 1,
    created_at     DATETIME     NOT NULL CONSTRAINT df_users_created DEFAULT GETDATE()
);
GO

CREATE TABLE requisition_statuses (
    status_id   INT IDENTITY(1,1) CONSTRAINT pk_requisition_statuses PRIMARY KEY,
    status_name VARCHAR(30) NOT NULL CONSTRAINT uq_requisition_statuses_name UNIQUE
);
GO
CREATE TABLE approval_statuses (
    approval_status_id INT IDENTITY(1,1) CONSTRAINT pk_approval_statuses PRIMARY KEY,
    status_name        VARCHAR(20) NOT NULL CONSTRAINT uq_approval_statuses_name UNIQUE
);
GO

CREATE INDEX ix_users_department      ON users(department_id);
GO


USE PremierDB;
GO

SELECT 
    TABLE_SCHEMA, 
    TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE';