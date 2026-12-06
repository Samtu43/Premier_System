/* =====================================================================
   PREMIER DATABASE - 401_tables.sql
   Owner  : Roel      Branch: delivery
   Purpose: deliveries, delivery_details, delivery_replacements (+ indexes)
   Needs  : 30_purchasing/301
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

/* ---------- 4. DELIVERY FLOW ---------- */
CREATE TABLE deliveries (
    delivery_id       INT IDENTITY(1,1) CONSTRAINT pk_deliveries PRIMARY KEY,
    purchase_order_id INT          NOT NULL CONSTRAINT fk_del_po REFERENCES purchase_orders(purchase_order_id),
    dr_number         VARCHAR(50)  NULL,                                               -- optional supplier Delivery Receipt ("DR"); may repeat
    rm_number         VARCHAR(30)  NOT NULL CONSTRAINT uq_del_rm UNIQUE,                -- Receiving Memo ("RM"): RM-YYYY-00001
    delivery_date     DATETIME     NOT NULL CONSTRAINT df_del_date DEFAULT GETDATE(),
    received_by       INT          NOT NULL CONSTRAINT fk_del_received_by REFERENCES users(user_id),
    delivery_status   VARCHAR(30)  NOT NULL CONSTRAINT df_del_status DEFAULT 'Complete'
                      CONSTRAINT ck_del_status CHECK (delivery_status IN ('Complete','Partial','With Damage')),
    remarks           VARCHAR(255) NULL
);
GO
CREATE TABLE delivery_details (
    delivery_detail_id INT IDENTITY(1,1) CONSTRAINT pk_delivery_details PRIMARY KEY,
    delivery_id        INT          NOT NULL CONSTRAINT fk_deldet_delivery REFERENCES deliveries(delivery_id),
    po_detail_id       INT          NOT NULL CONSTRAINT fk_deldet_podet REFERENCES purchase_order_details(po_detail_id),
    quantity_received  INT          NOT NULL CONSTRAINT ck_deldet_received CHECK (quantity_received >= 0),
    quantity_accepted  INT          NOT NULL CONSTRAINT ck_deldet_accepted CHECK (quantity_accepted >= 0),
    quantity_damaged   INT          NOT NULL CONSTRAINT df_deldet_damaged DEFAULT 0 CONSTRAINT ck_deldet_damaged CHECK (quantity_damaged >= 0),
    quantity_short     INT          NOT NULL CONSTRAINT df_deldet_short DEFAULT 0 CONSTRAINT ck_deldet_short CHECK (quantity_short >= 0),
    condition_status   VARCHAR(30)  NOT NULL CONSTRAINT df_deldet_condition DEFAULT 'Good',
    remarks            VARCHAR(255) NULL,
    CONSTRAINT ck_deldet_balance CHECK (quantity_accepted + quantity_damaged = quantity_received),
    CONSTRAINT uq_deldet_line UNIQUE (delivery_id, po_detail_id)
);
GO
CREATE TABLE delivery_replacements (
    replacement_id       INT IDENTITY(1,1) CONSTRAINT pk_delivery_replacements PRIMARY KEY,
    delivery_detail_id   INT          NOT NULL CONSTRAINT fk_repl_deldet REFERENCES delivery_details(delivery_detail_id),
    supplier_id          INT          NOT NULL CONSTRAINT fk_repl_supplier REFERENCES suppliers(supplier_id),  -- column was missing, only the FK reference text existed
    request_type         VARCHAR(20)  NOT NULL CONSTRAINT df_repl_type DEFAULT 'Replacement'
                         CONSTRAINT ck_repl_type CHECK (request_type IN ('Replacement','Shortage')),   -- flowchart: "request replacement" / "request delivery of shortage"
    replacement_quantity INT          NOT NULL CONSTRAINT ck_repl_qty CHECK (replacement_quantity > 0),
    request_date         DATETIME     NOT NULL CONSTRAINT df_repl_date DEFAULT GETDATE(),
    status               VARCHAR(30)  NOT NULL CONSTRAINT df_repl_status DEFAULT 'Requested'
                         CONSTRAINT ck_repl_status CHECK (status IN ('Requested','Fulfilled','Cancelled')),
    remarks              VARCHAR(255) NULL
);
GO

CREATE INDEX ix_deliveries_po         ON deliveries(purchase_order_id);
CREATE INDEX ix_deldet_podet          ON delivery_details(po_detail_id);
GO
