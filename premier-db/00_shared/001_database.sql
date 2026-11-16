/* =====================================================================
   PREMIER DATABASE - 001_database.sql
   Owner  : Daven (shared)      Branch: requisition
   Purpose: Creates PremierDB. Header comment explains the whole flow.
   Needs  : nothing (run first)
   Source : split unchanged from 01_schema / 02_crud_procedures / 03_workflow_procedures (revise v2)
   ===================================================================== */
/* =====================================================================
   PREMIER DATABASE - 01_schema.sql   (SQL Server / T-SQL)
   Run on an empty database, then 02_crud_procedures.sql, then
   03_workflow_procedures.sql.

   FLOWCHART ALIGNMENT (Requisition -> Stock check -> Purchase -> Delivery -> Issue)
   - One review level: Department Head / staff in charge ("Is approved?").
     N = Revision Requested -> RF status 'For Revision' -> requestor revises
     (resubmit) or cancels ("Revise requisition?").
   - Stock check: sufficient -> 'Reserved'; insufficient -> 'For Procurement'.
   - Purchase Request (PR) -> budget/purchasing approval; N returns the RF for
     revision (connector C). Y -> Purchase Order (PO) to supplier (connector B).
   - Delivery: DR + PO checked; damaged -> replacement request; short ->
     shortage request (both loop back to 'Supplier delivers', connector E).
     Good items update inventory (Receiving Memo, RM).
   - Distribute to approved requisition (connector F) -> inventory updated ->
     RF closed ('Fulfilled').

   KEY DESIGN DECISION
   - Employees table is REMOVED. USERS is the single person/account table
     (employee data + login + role). Every former employee_id FK now points
     to users.user_id.
   - All names standardised to snake_case (the Requisition section used
     PascalCase; Inventory/Procurement used snake_case).
   ===================================================================== */
IF DB_ID('PremierDB') IS NULL CREATE DATABASE PremierDB;
GO
USE PremierDB;
GO

SELECT DB_ID('PremierDB');