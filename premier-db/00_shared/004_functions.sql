/* =====================================================================
   PREMIER DATABASE - 004_functions.sql
   Owner  : Daven (shared)      Branch: requisition
   Purpose: Helper functions fn_req_status_id, fn_appr_status_id, fn_requisition_is_editable, fn_issued_qty
   Needs  : ALL tables (run after every table file)
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

/* ---------- helper functions ---------- */
CREATE OR ALTER FUNCTION dbo.fn_req_status_id (@name VARCHAR(30)) RETURNS INT AS
BEGIN RETURN (SELECT status_id FROM requisition_statuses WHERE status_name = @name); END
GO
CREATE OR ALTER FUNCTION dbo.fn_appr_status_id (@name VARCHAR(20)) RETURNS INT AS
BEGIN RETURN (SELECT approval_status_id FROM approval_statuses WHERE status_name = @name); END
GO
CREATE OR ALTER FUNCTION dbo.fn_requisition_is_editable (@requisition_id INT) RETURNS BIT AS
BEGIN
    RETURN CASE WHEN EXISTS (SELECT 1 FROM requisitions
                             WHERE requisition_id = @requisition_id
                               AND status_id IN (dbo.fn_req_status_id('Pending'), dbo.fn_req_status_id('For Revision'))) THEN 1 ELSE 0 END;
END
GO
CREATE OR ALTER FUNCTION dbo.fn_issued_qty (@requisition_detail_id INT) RETURNS INT AS
BEGIN
    RETURN ISNULL((SELECT SUM(d.quantity_issued)
                   FROM inventory_issuance_details d
                   JOIN inventory_issuances h ON h.issuance_id = d.issuance_id AND h.status = 'Issued'
                   WHERE d.requisition_detail_id = @requisition_detail_id), 0);
END
GO
