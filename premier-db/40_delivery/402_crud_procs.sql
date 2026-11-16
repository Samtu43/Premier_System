/* =====================================================================
   PREMIER DATABASE - 402_crud_procs.sql
   Owner  : Roel      Branch: delivery
   Purpose: CRUD (read-only): deliveries, delivery_details, delivery_replacements
   Needs  : 401, 00_shared/004
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

/* ============ DELIVERIES / DELIVERY_DETAILS / DELIVERY_REPLACEMENTS (read-only) ============ */
CREATE OR ALTER PROCEDURE usp_deliveries_get @delivery_id INT = NULL, @purchase_order_id INT = NULL
AS BEGIN SET NOCOUNT ON;
    SELECT d.*, u.full_name AS received_by_name
    FROM deliveries d JOIN users u ON u.user_id=d.received_by
    WHERE (@delivery_id IS NULL OR d.delivery_id=@delivery_id)
      AND (@purchase_order_id IS NULL OR d.purchase_order_id=@purchase_order_id)
    ORDER BY d.delivery_date DESC;
END
GO
CREATE OR ALTER PROCEDURE usp_delivery_details_get @delivery_id INT
AS BEGIN SET NOCOUNT ON;
    SELECT dd.*, pd.item_id, i.item_name, pd.quantity_ordered
    FROM delivery_details dd
    JOIN purchase_order_details pd ON pd.po_detail_id=dd.po_detail_id
    JOIN items i ON i.item_id=pd.item_id
    WHERE dd.delivery_id=@delivery_id;
END
GO
CREATE OR ALTER PROCEDURE usp_delivery_replacements_get @replacement_id INT = NULL, @delivery_detail_id INT = NULL, @status VARCHAR(30) = NULL
AS BEGIN SET NOCOUNT ON;
    SELECT r.*, s.supplier_name
    FROM delivery_replacements r JOIN suppliers s ON s.supplier_id=r.supplier_id
    WHERE (@replacement_id IS NULL OR r.replacement_id=@replacement_id)
      AND (@delivery_detail_id IS NULL OR r.delivery_detail_id=@delivery_detail_id)
      AND (@status IS NULL OR r.status=@status)
    ORDER BY r.request_date DESC;
END
GO
