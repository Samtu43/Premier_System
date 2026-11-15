/* =====================================================================
   PREMIER DATABASE - 003_seed_and_sequences.sql
   Owner  : Daven (shared)      Branch: requisition
   Purpose: Status seed rows and the RF/PR/PO/RM/IS number sequences
   Needs  : 002
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
USE PremierDB;
GO

INSERT requisition_statuses(status_name) VALUES
 ('Pending'),('For Revision'),('Approved'),('Reserved'),('For Procurement'),
 ('Partially Fulfilled'),('Fulfilled'),('Cancelled');
INSERT approval_statuses(status_name) VALUES ('Approved'),('Revision Requested');

-- document numbers: RF / PR / PO / RM / IS  (format PREFIX-YYYY-00001)
CREATE SEQUENCE seq_requisition_no      AS INT START WITH 1 INCREMENT BY 1;
CREATE SEQUENCE seq_purchase_request_no AS INT START WITH 1 INCREMENT BY 1;
CREATE SEQUENCE seq_purchase_order_no   AS INT START WITH 1 INCREMENT BY 1;
CREATE SEQUENCE seq_receiving_memo_no   AS INT START WITH 1 INCREMENT BY 1;
CREATE SEQUENCE seq_issuance_no         AS INT START WITH 1 INCREMENT BY 1;
GO

SELECT COUNT(*) AS requisition_status_count FROM requisition_statuses;
SELECT COUNT(*) AS approval_status_count FROM approval_statuses;