/* =====================================================================
   PREMIER DATABASE - 204_crud_procs.sql
   Owner  : Sam      Branch: inventory
   Purpose: CRUD: categories, items, inventory, issuances (read-only), movement (read-only)
   Needs  : 201-203, 00_shared/004
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

/* ============================ CATEGORIES ============================ */
CREATE OR ALTER PROCEDURE usp_categories_insert @category_name VARCHAR(100)
AS BEGIN SET NOCOUNT ON;
    INSERT categories(category_name) VALUES (@category_name);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS category_id;
END
GO
CREATE OR ALTER PROCEDURE usp_categories_update @category_id INT, @category_name VARCHAR(100), @is_active BIT
AS BEGIN SET NOCOUNT ON;
    UPDATE categories SET category_name=@category_name, is_active=@is_active WHERE category_id=@category_id;
    IF @@ROWCOUNT = 0 THROW 50004, 'Category not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE usp_categories_get @category_id INT = NULL, @active_only BIT = 0
AS BEGIN SET NOCOUNT ON;
    SELECT * FROM categories
    WHERE (@category_id IS NULL OR category_id=@category_id) AND (@active_only=0 OR is_active=1)
    ORDER BY category_name;
END
GO
CREATE OR ALTER PROCEDURE usp_categories_deactivate @category_id INT
AS BEGIN SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM items WHERE category_id=@category_id AND is_active=1)
        THROW 50005, 'Category still has active items.', 1;
    UPDATE categories SET is_active=0 WHERE category_id=@category_id;
    IF @@ROWCOUNT = 0 THROW 50004, 'Category not found.', 1;
END
GO

/* =============================== ITEMS =============================== */
CREATE OR ALTER PROCEDURE usp_items_insert
    @item_code VARCHAR(30), @item_name VARCHAR(150), @category_id INT,
    @unit_of_measure VARCHAR(20), @reorder_point INT = 0
AS BEGIN SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRAN;
        INSERT items(item_code, item_name, category_id, unit_of_measure, reorder_point)
        VALUES (@item_code, @item_name, @category_id, @unit_of_measure, @reorder_point);
        DECLARE @id INT = CAST(SCOPE_IDENTITY() AS INT);
        INSERT inventory(item_id) VALUES (@id);                 -- every item gets a zero-stock row
    COMMIT;
    SELECT @id AS item_id;
END
GO
CREATE OR ALTER PROCEDURE usp_items_update
    @item_id INT, @item_name VARCHAR(150), @category_id INT, @unit_of_measure VARCHAR(20),
    @reorder_point INT, @is_active BIT
AS BEGIN SET NOCOUNT ON;
    UPDATE items SET item_name=@item_name, category_id=@category_id, unit_of_measure=@unit_of_measure,
           reorder_point=@reorder_point, is_active=@is_active
    WHERE item_id=@item_id;
    IF @@ROWCOUNT = 0 THROW 50006, 'Item not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE usp_items_get @item_id INT = NULL, @category_id INT = NULL, @active_only BIT = 0, @below_reorder_only BIT = 0
AS BEGIN SET NOCOUNT ON;
    SELECT i.item_id, i.item_code, i.item_name, i.category_id, c.category_name, i.unit_of_measure,
           i.reorder_point, i.is_active, s.quantity_on_hand, s.reserved_qty, s.available_qty
    FROM items i
    JOIN categories c ON c.category_id=i.category_id
    JOIN v_item_stock s ON s.item_id=i.item_id
    WHERE (@item_id IS NULL OR i.item_id=@item_id) AND (@category_id IS NULL OR i.category_id=@category_id)
      AND (@active_only=0 OR i.is_active=1)
      AND (@below_reorder_only=0 OR s.available_qty <= i.reorder_point)
    ORDER BY i.item_name;
END
GO
CREATE OR ALTER PROCEDURE usp_items_deactivate @item_id INT
AS BEGIN SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM v_item_stock WHERE item_id=@item_id AND (quantity_on_hand>0 OR reserved_qty>0))
        THROW 50007, 'Item still has stock or reservations.', 1;
    UPDATE items SET is_active=0 WHERE item_id=@item_id;
    IF @@ROWCOUNT = 0 THROW 50006, 'Item not found.', 1;
END
GO

/* ============================== INVENTORY ============================== */
-- Read-only. Quantity changes go through usp_inventory_adjust / issue / receive
-- so every change is written to inventory_movement.
CREATE OR ALTER PROCEDURE usp_inventory_get @item_id INT = NULL
AS BEGIN SET NOCOUNT ON;
    SELECT inv.inventory_id, inv.item_id, i.item_code, i.item_name, inv.quantity_on_hand,
           s.reserved_qty, s.available_qty, i.reorder_point, inv.last_updated
    FROM inventory inv
    JOIN items i ON i.item_id=inv.item_id
    JOIN v_item_stock s ON s.item_id=inv.item_id
    WHERE (@item_id IS NULL OR inv.item_id=@item_id)
    ORDER BY i.item_name;
END
GO

/* =================== INVENTORY_ISSUANCES / DETAILS (read-only) =================== */
CREATE OR ALTER PROCEDURE usp_inventory_issuances_get @issuance_id INT = NULL, @requisition_id INT = NULL
AS BEGIN SET NOCOUNT ON;
    SELECT h.issuance_id, h.issuance_number, h.requisition_id, r.requisition_no, h.issuance_date,
           h.issued_by, u.full_name AS issued_by_name, h.status, h.remarks
    FROM inventory_issuances h
    JOIN requisitions r ON r.requisition_id=h.requisition_id
    JOIN users u ON u.user_id=h.issued_by
    WHERE (@issuance_id IS NULL OR h.issuance_id=@issuance_id)
      AND (@requisition_id IS NULL OR h.requisition_id=@requisition_id)
    ORDER BY h.issuance_date DESC;
END
GO
CREATE OR ALTER PROCEDURE usp_inventory_issuance_details_get @issuance_id INT
AS BEGIN SET NOCOUNT ON;
    SELECT d.issuance_detail_id, d.issuance_id, d.requisition_detail_id, d.item_id, i.item_code, i.item_name, d.quantity_issued
    FROM inventory_issuance_details d JOIN items i ON i.item_id=d.item_id
    WHERE d.issuance_id=@issuance_id;
END
GO

/* ========================= INVENTORY_MOVEMENT (read-only ledger) ========================= */
CREATE OR ALTER PROCEDURE usp_inventory_movement_get
    @item_id INT = NULL, @movement_type VARCHAR(20) = NULL, @date_from DATETIME = NULL, @date_to DATETIME = NULL
AS BEGIN SET NOCOUNT ON;
    SELECT m.*, i.item_code, i.item_name, u.full_name AS performed_by_name
    FROM inventory_movement m
    JOIN items i ON i.item_id=m.item_id
    JOIN users u ON u.user_id=m.performed_by
    WHERE (@item_id IS NULL OR m.item_id=@item_id)
      AND (@movement_type IS NULL OR m.movement_type=@movement_type)
      AND (@date_from IS NULL OR m.movement_date>=@date_from)
      AND (@date_to   IS NULL OR m.movement_date< @date_to)
    ORDER BY m.movement_date DESC, m.movement_id DESC;
END
GO
