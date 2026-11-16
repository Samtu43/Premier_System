/* =====================================================================
   PREMIER DATABASE - 203_ledger_tables.sql
   Owner  : Sam      Branch: inventory
   Purpose: inventory_movement (stock ledger) + v_item_stock view
   Needs  : 202 AND 40_delivery/401 (FK to delivery_details)
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

/* ---------- 5. STOCK LEDGER ---------- */
CREATE TABLE inventory_movement (
    movement_id        INT IDENTITY(1,1) CONSTRAINT pk_inventory_movement PRIMARY KEY,
    item_id            INT         NOT NULL CONSTRAINT fk_mov_item REFERENCES items(item_id),
    delivery_detail_id INT         NULL CONSTRAINT fk_mov_deldet REFERENCES delivery_details(delivery_detail_id),   -- was "receiptdetail_id" (no such table)
    issuance_detail_id INT         NULL CONSTRAINT fk_mov_issdet REFERENCES inventory_issuance_details(issuance_detail_id),
    movement_type      VARCHAR(20) NOT NULL CONSTRAINT ck_mov_type CHECK (movement_type IN ('RECEIPT','ISSUANCE','ADJUSTMENT')),
    quantity_before    INT         NOT NULL,
    quantity_change    INT         NOT NULL,
    quantity_after     INT         NOT NULL,
    movement_date      DATETIME    NOT NULL CONSTRAINT df_mov_date DEFAULT GETDATE(),
    performed_by       INT         NOT NULL CONSTRAINT fk_mov_performed_by REFERENCES users(user_id),
    CONSTRAINT ck_mov_math CHECK (quantity_after = quantity_before + quantity_change),
    CONSTRAINT ck_mov_source CHECK (
        (movement_type = 'RECEIPT'    AND delivery_detail_id IS NOT NULL AND issuance_detail_id IS NULL) OR
        (movement_type = 'ISSUANCE'   AND issuance_detail_id IS NOT NULL AND delivery_detail_id IS NULL) OR
        (movement_type = 'ADJUSTMENT' AND delivery_detail_id IS NULL     AND issuance_detail_id IS NULL))
);
GO

CREATE INDEX ix_mov_item_date         ON inventory_movement(item_id, movement_date);
GO
/* ---------- 6. VIEW, INDEXES, SEED DATA ---------- */
CREATE VIEW v_item_stsock AS
SELECT i.item_id, i.quantity_on_hand,
       ISNULL(r.reserved,0)                    AS reserved_qty,
       i.quantity_on_hand - ISNULL(r.reserved,0) AS available_qty
FROM inventory i
LEFT JOIN (SELECT item_id, SUM(reserved_qty) AS reserved FROM requisition_details GROUP BY item_id) r
       ON r.item_id = i.item_id;
GO
