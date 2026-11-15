/* =====================================================================
   PREMIER DATABASE - 105_tracker_proc.sql
   Owner  : Daven      Branch: requisition
   Purpose: Screen 10: usp_requisition_track (reads everyone's tables, write last)
   Needs  : ALL tables
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

/* ===================== TRACKING (whole flow of one RF) ===================== */
CREATE OR ALTER PROCEDURE usp_requisition_track @requisition_id INT
AS BEGIN SET NOCOUNT ON;
    EXEC usp_requisitions_get @requisition_id = @requisition_id;                       -- 1 header + status
    SELECT * FROM v_requisition_line_progress WHERE requisition_id=@requisition_id;    -- 2 lines: approved/reserved/issued/shortfall
    EXEC usp_requisition_approvals_get @requisition_id = @requisition_id;              -- 3 reviews
    EXEC usp_purchase_requests_get @requisition_id = @requisition_id;                  -- 4 purchase requests
    SELECT po.* FROM purchase_orders po JOIN purchase_requests pr ON pr.purchase_request_id=po.purchase_request_id
    WHERE pr.requisition_id=@requisition_id;                                            -- 5 purchase orders
    SELECT d.* FROM deliveries d JOIN purchase_orders po ON po.purchase_order_id=d.purchase_order_id
    JOIN purchase_requests pr ON pr.purchase_request_id=po.purchase_request_id
    WHERE pr.requisition_id=@requisition_id;                                            -- 6 deliveries (DR / RM)
    EXEC usp_inventory_issuances_get @requisition_id = @requisition_id;                -- 7 issuances
END
GO
