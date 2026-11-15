/* =====================================================================
   PREMIER DATABASE - 104_views.sql
   Owner  : Daven      Branch: requisition
   Purpose: v_requisition_line_progress (reads issuances, so run after 20_inventory/202)
   Needs  : 101, 20_inventory/202
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

CREATE VIEW v_requisition_line_progress AS
SELECT rd.requisition_detail_id, rd.requisition_id, rd.item_id, i.item_name,
       rd.requested_qty, rd.approved_qty, rd.reserved_qty,
       ISNULL(iss.issued_qty,0) AS issued_qty,
       ISNULL(rd.approved_qty,0) - rd.reserved_qty - ISNULL(iss.issued_qty,0) AS shortfall_qty   -- still to be procured
FROM requisition_details rd
JOIN items i ON i.item_id = rd.item_id
LEFT JOIN (SELECT d.requisition_detail_id, SUM(d.quantity_issued) AS issued_qty
           FROM inventory_issuance_details d
           JOIN inventory_issuances h ON h.issuance_id = d.issuance_id AND h.status = 'Issued'
           GROUP BY d.requisition_detail_id) iss ON iss.requisition_detail_id = rd.requisition_detail_id;
GO
