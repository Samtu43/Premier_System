/* =====================================================================
   PREMIER DATABASE - 202_issuance_tables.sql
   Owner  : Sam      Branch: inventory
   Purpose: inventory_issuances, inventory_issuance_details (+ index)
   Needs  : 10_requisition/101, 201
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

-- MERGED: the old "Requisition Issuances" (PascalCase) and INVENTORY_ISSUANCES were the same concept.
CREATE TABLE inventory_issuances (
    issuance_id     INT IDENTITY(1,1) CONSTRAINT pk_inventory_issuances PRIMARY KEY,
    issuance_number VARCHAR(30)  NOT NULL CONSTRAINT uq_issuances_number UNIQUE,              -- IS-YYYY-00001
    requisition_id  INT          NOT NULL CONSTRAINT fk_issuances_requisition REFERENCES requisitions(requisition_id),
    issuance_date   DATETIME     NOT NULL CONSTRAINT df_issuances_date DEFAULT GETDATE(),
    issued_by       INT          NOT NULL CONSTRAINT fk_issuances_issued_by REFERENCES users(user_id),
    status          VARCHAR(30)  NOT NULL CONSTRAINT df_issuances_status DEFAULT 'Issued'
                    CONSTRAINT ck_issuances_status CHECK (status IN ('Issued','Cancelled')),
    remarks         VARCHAR(255) NULL
);
GO
CREATE TABLE inventory_issuance_details (
    issuance_detail_id    INT IDENTITY(1,1) CONSTRAINT pk_issuance_details PRIMARY KEY,
    issuance_id           INT NOT NULL CONSTRAINT fk_issdet_issuance REFERENCES inventory_issuances(issuance_id),
    requisition_detail_id INT NOT NULL CONSTRAINT fk_issdet_reqdet REFERENCES requisition_details(requisition_detail_id), -- ADDED (was missing)
    item_id               INT NOT NULL CONSTRAINT fk_issdet_item REFERENCES items(item_id),
    quantity_issued       INT NOT NULL CONSTRAINT ck_issdet_qty CHECK (quantity_issued > 0),
    CONSTRAINT uq_issdet_line UNIQUE (issuance_id, requisition_detail_id)
);
GO

CREATE INDEX ix_issuances_requisition ON inventory_issuances(requisition_id);
GO
