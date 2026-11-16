/* =====================================================================
   PREMIER DATABASE - 201_master_tables.sql
   Owner  : Sam      Branch: inventory
   Purpose: categories, items, inventory (+ items index)
   Needs  : 00_shared/002
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

CREATE TABLE categories (
    category_id   INT IDENTITY(1,1) CONSTRAINT pk_categories PRIMARY KEY,
    category_name VARCHAR(100) NOT NULL CONSTRAINT uq_categories_name UNIQUE,
    is_active     BIT          NOT NULL CONSTRAINT df_categories_active DEFAULT 1
);
GO
CREATE TABLE items (
    item_id         INT IDENTITY(1,1) CONSTRAINT pk_items PRIMARY KEY,
    item_code       VARCHAR(30)  NOT NULL CONSTRAINT uq_items_code UNIQUE,
    item_name       VARCHAR(150) NOT NULL,
    category_id     INT          NOT NULL CONSTRAINT fk_items_category REFERENCES categories(category_id),
    unit_of_measure VARCHAR(20)  NOT NULL,
    reorder_point   INT          NOT NULL CONSTRAINT df_items_reorder DEFAULT 0 CONSTRAINT ck_items_reorder CHECK (reorder_point >= 0),
    is_active       BIT          NOT NULL CONSTRAINT df_items_active DEFAULT 1
);
GO
CREATE TABLE inventory (
    inventory_id     INT IDENTITY(1,1) CONSTRAINT pk_inventory PRIMARY KEY,
    item_id          INT      NOT NULL CONSTRAINT uq_inventory_item UNIQUE      -- one stock row per item
                              CONSTRAINT fk_inventory_item REFERENCES items(item_id),
    quantity_on_hand INT      NOT NULL CONSTRAINT df_inventory_qty DEFAULT 0 CONSTRAINT ck_inventory_qty CHECK (quantity_on_hand >= 0),
    last_updated     DATETIME NOT NULL CONSTRAINT df_inventory_updated DEFAULT GETDATE()
);
GO

CREATE INDEX ix_items_category        ON items(category_id);
GO
