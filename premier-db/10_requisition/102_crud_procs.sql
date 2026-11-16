/* =====================================================================
   PREMIER DATABASE - 102_crud_procs.sql
   Owner  : Daven      Branch: requisition
   Purpose: CRUD: requisitions, requisition_details, approvals (read-only)
   Needs  : 101, 00_shared/004
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

/* ============================= REQUISITIONS ============================= */
CREATE OR ALTER PROCEDURE usp_requisitions_insert
    @requestor_id INT, @department_id INT, @purpose VARCHAR(500), @remarks VARCHAR(500) = NULL, @created_by INT
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM users WHERE user_id=@requestor_id AND is_active=1)
        THROW 50020, 'Requestor is missing or inactive.', 1;
    BEGIN TRAN;
        DECLARE @n INT = NEXT VALUE FOR seq_requisition_no;
        DECLARE @no VARCHAR(30) = 'RF-' + CAST(YEAR(GETDATE()) AS CHAR(4)) + '-' + RIGHT('00000' + CAST(@n AS VARCHAR(10)), 5);
        INSERT requisitions(requisition_no, requestor_id, department_id, purpose, status_id, remarks, created_by)
        VALUES (@no, @requestor_id, @department_id, @purpose, dbo.fn_req_status_id('Pending'), @remarks, @created_by);
        DECLARE @id INT = CAST(SCOPE_IDENTITY() AS INT);
    COMMIT;
    SELECT @id AS requisition_id, @no AS requisition_no;
END
GO
CREATE OR ALTER PROCEDURE usp_requisitions_update
    @requisition_id INT, @purpose VARCHAR(500), @remarks VARCHAR(500) = NULL, @updated_by INT
AS BEGIN SET NOCOUNT ON;
    IF dbo.fn_requisition_is_editable(@requisition_id) = 0
        THROW 50021, 'Only Pending or For Revision requisitions can be edited.', 1;
    UPDATE requisitions SET purpose=@purpose, remarks=@remarks, updated_at=GETDATE(), updated_by=@updated_by
    WHERE requisition_id=@requisition_id;
END
GO
CREATE OR ALTER PROCEDURE usp_requisitions_get
    @requisition_id INT = NULL, @requestor_id INT = NULL, @department_id INT = NULL, @status_name VARCHAR(30) = NULL
AS BEGIN SET NOCOUNT ON;
    SELECT r.requisition_id, r.requisition_no, r.requestor_id, u.full_name AS requestor_name,
           r.department_id, d.department_name, r.request_date, r.purpose, s.status_name,
           r.remarks, r.created_at, r.created_by, r.updated_at, r.updated_by
    FROM requisitions r
    JOIN users u ON u.user_id=r.requestor_id
    JOIN departments d ON d.department_id=r.department_id
    JOIN requisition_statuses s ON s.status_id=r.status_id
    WHERE (@requisition_id IS NULL OR r.requisition_id=@requisition_id)
      AND (@requestor_id  IS NULL OR r.requestor_id=@requestor_id)
      AND (@department_id IS NULL OR r.department_id=@department_id)
      AND (@status_name   IS NULL OR s.status_name=@status_name)
    ORDER BY r.request_date DESC;
END
GO

/* =========================== REQUISITION_DETAILS =========================== */
CREATE OR ALTER PROCEDURE usp_requisition_details_insert
    @requisition_id INT, @item_id INT, @requested_qty INT, @remarks VARCHAR(255) = NULL
AS BEGIN SET NOCOUNT ON;
    IF dbo.fn_requisition_is_editable(@requisition_id) = 0
        THROW 50030, 'Line items can only be changed while the requisition is Pending or For Revision.', 1;
    IF NOT EXISTS (SELECT 1 FROM items WHERE item_id=@item_id AND is_active=1)
        THROW 50031, 'Item is missing or inactive.', 1;
    INSERT requisition_details(requisition_id, item_id, requested_qty, remarks)
    VALUES (@requisition_id, @item_id, @requested_qty, @remarks);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS requisition_detail_id;
END
GO
CREATE OR ALTER PROCEDURE usp_requisition_details_update
    @requisition_detail_id INT, @requested_qty INT, @remarks VARCHAR(255) = NULL
AS BEGIN SET NOCOUNT ON;
    DECLARE @rid INT = (SELECT requisition_id FROM requisition_details WHERE requisition_detail_id=@requisition_detail_id);
    IF @rid IS NULL THROW 50032, 'Line item not found.', 1;
    IF dbo.fn_requisition_is_editable(@rid) = 0
        THROW 50030, 'Line items can only be changed while the requisition is Pending or For Revision.', 1;
    UPDATE requisition_details SET requested_qty=@requested_qty, remarks=@remarks
    WHERE requisition_detail_id=@requisition_detail_id;
END
GO
CREATE OR ALTER PROCEDURE usp_requisition_details_delete @requisition_detail_id INT
AS BEGIN SET NOCOUNT ON;
    DECLARE @rid INT = (SELECT requisition_id FROM requisition_details WHERE requisition_detail_id=@requisition_detail_id);
    IF @rid IS NULL THROW 50032, 'Line item not found.', 1;
    IF dbo.fn_requisition_is_editable(@rid) = 0
        THROW 50030, 'Line items can only be changed while the requisition is Pending or For Revision.', 1;
    DELETE requisition_details WHERE requisition_detail_id=@requisition_detail_id;
END
GO
CREATE OR ALTER PROCEDURE usp_requisition_details_get @requisition_id INT = NULL, @requisition_detail_id INT = NULL
AS BEGIN SET NOCOUNT ON;
    SELECT rd.requisition_detail_id, rd.requisition_id, rd.item_id, i.item_code, i.item_name, i.unit_of_measure,
           rd.requested_qty, rd.approved_qty, rd.reserved_qty,
           dbo.fn_issued_qty(rd.requisition_detail_id) AS issued_qty, rd.remarks
    FROM requisition_details rd JOIN items i ON i.item_id=rd.item_id
    WHERE (@requisition_id IS NULL OR rd.requisition_id=@requisition_id)
      AND (@requisition_detail_id IS NULL OR rd.requisition_detail_id=@requisition_detail_id);
END
GO

/* =========================== REQUISITION_APPROVALS (read-only) =========================== */
CREATE OR ALTER PROCEDURE usp_requisition_approvals_get @requisition_id INT = NULL, @approver_id INT = NULL
AS BEGIN SET NOCOUNT ON;
    SELECT a.approval_id, a.requisition_id, r.requisition_no, a.step_no, a.approver_id, u.full_name AS approver_name,
           s.status_name AS decision, a.approval_date, a.remarks
    FROM requisition_approvals a
    JOIN requisitions r ON r.requisition_id=a.requisition_id
    JOIN users u ON u.user_id=a.approver_id
    JOIN approval_statuses s ON s.approval_status_id=a.approval_status_id
    WHERE (@requisition_id IS NULL OR a.requisition_id=@requisition_id)
      AND (@approver_id IS NULL OR a.approver_id=@approver_id)
    ORDER BY a.requisition_id, a.approval_date;
END
GO
