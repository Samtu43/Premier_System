/* =====================================================================
   PREMIER DATABASE - 101_tables.sql
   Owner  : Daven      Branch: requisition
   Purpose: requisitions, requisition_details, requisition_approvals (+ indexes)
   Needs  : 00_shared/002, items (20_inventory/201)
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

/* ---------- 2. REQUISITION FLOW ---------- */
CREATE TABLE requisitions (
    requisition_id INT IDENTITY(1,1) CONSTRAINT pk_requisitions PRIMARY KEY,
    requisition_no VARCHAR(30)  NOT NULL CONSTRAINT uq_requisitions_no UNIQUE,          -- RF-YYYY-00001
    requestor_id   INT          NOT NULL CONSTRAINT fk_requisitions_requestor REFERENCES users(user_id),
    department_id  INT          NOT NULL CONSTRAINT fk_requisitions_department REFERENCES departments(department_id),
    request_date   DATETIME     NOT NULL CONSTRAINT df_requisitions_date DEFAULT GETDATE(),
    purpose        VARCHAR(500) NOT NULL,
    status_id      INT          NOT NULL CONSTRAINT fk_requisitions_status REFERENCES requisition_statuses(status_id),
    remarks        VARCHAR(500) NULL,
    created_at     DATETIME     NOT NULL CONSTRAINT df_requisitions_created DEFAULT GETDATE(),
    created_by     INT          NOT NULL CONSTRAINT fk_requisitions_created_by REFERENCES users(user_id),
    updated_at     DATETIME     NULL,
    updated_by     INT          NULL CONSTRAINT fk_requisitions_updated_by REFERENCES users(user_id),
    CONSTRAINT ck_requisitions_updated CHECK (updated_at IS NULL OR updated_at >= created_at)
);
GO
CREATE TABLE requisition_details (
    requisition_detail_id INT IDENTITY(1,1) CONSTRAINT pk_requisition_details PRIMARY KEY,
    requisition_id        INT          NOT NULL CONSTRAINT fk_reqdet_requisition REFERENCES requisitions(requisition_id),
    item_id               INT          NOT NULL CONSTRAINT fk_reqdet_item REFERENCES items(item_id),   -- was InventoryItems
    requested_qty         INT          NOT NULL CONSTRAINT ck_reqdet_requested CHECK (requested_qty > 0),
    approved_qty          INT          NULL,
    reserved_qty          INT          NOT NULL CONSTRAINT df_reqdet_reserved DEFAULT 0,   -- OUTSTANDING reservation (drops as items are issued)
    remarks               VARCHAR(255) NULL,
    CONSTRAINT uq_reqdet_item_per_rf UNIQUE (requisition_id, item_id),
    CONSTRAINT ck_reqdet_approved CHECK (approved_qty IS NULL OR approved_qty BETWEEN 0 AND requested_qty),
    CONSTRAINT ck_reqdet_reserved CHECK (reserved_qty >= 0 AND (reserved_qty = 0 OR reserved_qty <= approved_qty))
);
GO
CREATE TABLE requisition_approvals (
    approval_id        INT IDENTITY(1,1) CONSTRAINT pk_requisition_approvals PRIMARY KEY,
    requisition_id     INT          NOT NULL CONSTRAINT fk_reqappr_requisition REFERENCES requisitions(requisition_id),
    step_no            TINYINT      NOT NULL,                       -- 1 = Department Head / staff in charge review
    approver_id        INT          NOT NULL CONSTRAINT fk_reqappr_approver REFERENCES users(user_id),
    approval_status_id INT          NOT NULL CONSTRAINT fk_reqappr_status REFERENCES approval_statuses(approval_status_id),
    approval_date      DATETIME     NOT NULL CONSTRAINT df_reqappr_date DEFAULT GETDATE(),
    remarks            VARCHAR(500) NULL
);
GO

CREATE INDEX ix_requisitions_status   ON requisitions(status_id) INCLUDE (requestor_id, department_id);
CREATE INDEX ix_reqdet_item           ON requisition_details(item_id);
CREATE INDEX ix_reqappr_requisition   ON requisition_approvals(requisition_id, step_no);
GO
