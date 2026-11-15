/* =====================================================================
   PREMIER DATABASE - 301_tables.sql
   Owner  : Roel      Branch: purchasing
   Purpose: suppliers, purchase_requests(+details), supplier_quotations(+details), purchase_orders(+details)
   Needs  : 00_shared/002, 10_requisition/101, 20_inventory/201
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

CREATE TABLE suppliers (
    supplier_id    INT IDENTITY(1,1) CONSTRAINT pk_suppliers PRIMARY KEY,
    supplier_code  VARCHAR(30)  NOT NULL CONSTRAINT uq_suppliers_code UNIQUE,
    supplier_name  VARCHAR(150) NOT NULL,
    contact_person VARCHAR(100) NULL,
    phone          VARCHAR(20)  NULL,
    email          VARCHAR(100) NULL,
    address        VARCHAR(255) NULL,
    is_active      BIT          NOT NULL CONSTRAINT df_suppliers_active DEFAULT 1
);
GO

/* ---------- 3. PROCUREMENT FLOW ---------- */
CREATE TABLE purchase_requests (
    purchase_request_id INT IDENTITY(1,1) CONSTRAINT pk_purchase_requests PRIMARY KEY,
    pr_number           VARCHAR(30)   NOT NULL CONSTRAINT uq_pr_number UNIQUE,            -- PR-YYYY-00001 (flowchart document "PR")
    requisition_id      INT           NOT NULL CONSTRAINT fk_pr_requisition REFERENCES requisitions(requisition_id),
    request_date        DATETIME      NOT NULL CONSTRAINT df_pr_date DEFAULT GETDATE(),
    requested_by        INT           NOT NULL CONSTRAINT fk_pr_requested_by REFERENCES users(user_id),
    total_amount        DECIMAL(12,2) NOT NULL CONSTRAINT df_pr_total DEFAULT 0 CONSTRAINT ck_pr_total CHECK (total_amount >= 0),
    budget_status       VARCHAR(30)   NOT NULL CONSTRAINT df_pr_budget DEFAULT 'Pending'
                        CONSTRAINT ck_pr_budget CHECK (budget_status IN ('Pending','Within Budget','Over Budget')),
    approval_status     VARCHAR(30)   NOT NULL CONSTRAINT df_pr_approval DEFAULT 'Pending'
                        CONSTRAINT ck_pr_approval CHECK (approval_status IN ('Pending','Approved','Returned','Cancelled')),
    approved_by         INT           NULL CONSTRAINT fk_pr_approved_by REFERENCES users(user_id),
    approval_date       DATETIME      NULL,
    review_remarks      VARCHAR(500)  NULL
);
GO
CREATE TABLE purchase_request_details (
    pr_detail_id         INT IDENTITY(1,1) CONSTRAINT pk_pr_details PRIMARY KEY,
    purchase_request_id  INT           NOT NULL CONSTRAINT fk_prdet_pr REFERENCES purchase_requests(purchase_request_id),
    item_id              INT           NOT NULL CONSTRAINT fk_prdet_item REFERENCES items(item_id),
    quantity             INT           NOT NULL CONSTRAINT ck_prdet_qty CHECK (quantity > 0),
    estimated_unit_price DECIMAL(12,2) NOT NULL CONSTRAINT df_prdet_price DEFAULT 0 CONSTRAINT ck_prdet_price CHECK (estimated_unit_price >= 0),
    subtotal AS (CAST(quantity * estimated_unit_price AS DECIMAL(12,2))) PERSISTED,
    CONSTRAINT uq_prdet_item UNIQUE (purchase_request_id, item_id)
);
GO
CREATE TABLE supplier_quotations (
    quotation_id        INT IDENTITY(1,1) CONSTRAINT pk_supplier_quotations PRIMARY KEY,
    purchase_request_id INT           NOT NULL CONSTRAINT fk_quo_pr REFERENCES purchase_requests(purchase_request_id),
    supplier_id         INT           NOT NULL CONSTRAINT fk_quo_supplier REFERENCES suppliers(supplier_id),
    quotation_number    VARCHAR(50)   NOT NULL,
    quotation_date      DATE          NOT NULL,
    valid_until         DATE          NOT NULL,
    total_amount        DECIMAL(12,2) NOT NULL CONSTRAINT df_quo_total DEFAULT 0 CONSTRAINT ck_quo_total CHECK (total_amount >= 0),
    status              VARCHAR(30)   NOT NULL CONSTRAINT df_quo_status DEFAULT 'Received'
                        CONSTRAINT ck_quo_status CHECK (status IN ('Received','Selected','Not Selected','Expired')),
    CONSTRAINT ck_quo_dates CHECK (valid_until >= quotation_date),
    CONSTRAINT uq_quo_supplier_number UNIQUE (supplier_id, quotation_number)
);
GO
CREATE TABLE supplier_quotation_details (
    quotation_detail_id INT IDENTITY(1,1) CONSTRAINT pk_quotation_details PRIMARY KEY,
    quotation_id        INT           NOT NULL CONSTRAINT fk_quodet_quotation REFERENCES supplier_quotations(quotation_id),
    pr_detail_id        INT           NOT NULL CONSTRAINT fk_quodet_prdet REFERENCES purchase_request_details(pr_detail_id),
    item_id             INT           NOT NULL CONSTRAINT fk_quodet_item REFERENCES items(item_id),
    quoted_quantity     INT           NOT NULL CONSTRAINT ck_quodet_qty CHECK (quoted_quantity > 0),
    quoted_unit_price   DECIMAL(12,2) NOT NULL CONSTRAINT ck_quodet_price CHECK (quoted_unit_price >= 0),
    subtotal AS (CAST(quoted_quantity * quoted_unit_price AS DECIMAL(12,2))) PERSISTED,
    CONSTRAINT uq_quodet_line UNIQUE (quotation_id, pr_detail_id)
);
GO
CREATE TABLE purchase_orders (
    purchase_order_id      INT IDENTITY(1,1) CONSTRAINT pk_purchase_orders PRIMARY KEY,
    po_number              VARCHAR(30)   NOT NULL CONSTRAINT uq_po_number UNIQUE,         -- PO-YYYY-00001 (flowchart document "PO")
    purchase_request_id    INT           NOT NULL CONSTRAINT fk_po_pr REFERENCES purchase_requests(purchase_request_id),
    supplier_id            INT           NOT NULL CONSTRAINT fk_po_supplier REFERENCES suppliers(supplier_id),
    po_date                DATETIME      NOT NULL CONSTRAINT df_po_date DEFAULT GETDATE(),
    expected_delivery_date DATE          NULL,
    total_amount           DECIMAL(12,2) NOT NULL CONSTRAINT df_po_total DEFAULT 0 CONSTRAINT ck_po_total CHECK (total_amount >= 0),
    status                 VARCHAR(30)   NOT NULL CONSTRAINT df_po_status DEFAULT 'Open'
                           CONSTRAINT ck_po_status CHECK (status IN ('Open','Partially Delivered','Completed','Cancelled')),
    approved_by            INT           NOT NULL CONSTRAINT fk_po_approved_by REFERENCES users(user_id)
);
GO
CREATE TABLE purchase_order_details (
    po_detail_id      INT IDENTITY(1,1) CONSTRAINT pk_po_details PRIMARY KEY,
    purchase_order_id INT           NOT NULL CONSTRAINT fk_podet_po REFERENCES purchase_orders(purchase_order_id),
    pr_detail_id      INT           NOT NULL CONSTRAINT fk_podet_prdet REFERENCES purchase_request_details(pr_detail_id),
    item_id           INT           NOT NULL CONSTRAINT fk_podet_item REFERENCES items(item_id),
    quantity_ordered  INT           NOT NULL CONSTRAINT ck_podet_qty CHECK (quantity_ordered > 0),
    unit_price        DECIMAL(12,2) NOT NULL CONSTRAINT ck_podet_price CHECK (unit_price >= 0),
    subtotal AS (CAST(quantity_ordered * unit_price AS DECIMAL(12,2))) PERSISTED,
    CONSTRAINT uq_podet_line UNIQUE (purchase_order_id, pr_detail_id)
);
GO

CREATE INDEX ix_pr_requisition        ON purchase_requests(requisition_id);
CREATE INDEX ix_po_pr                 ON purchase_orders(purchase_request_id);
GO
