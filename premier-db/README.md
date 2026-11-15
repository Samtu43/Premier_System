# Premier DB - SQL split by owner

Database name in the scripts: **PremierDB** (SQL Server / T-SQL).
Base files: `01_schema`, `02_crud_procedures`, `03_workflow_procedures_revise` (v2, includes patches P1-P3).
Nothing was rewritten - the original code was only cut into files by owner.

## Who owns what

| Branch | Owner | Folder | Files |
|---|---|---|---|
| `requisition` | Daven | `00_shared/` + `10_requisition/` | 001 database, 002 shared tables, 003 seed + sequences, 004 functions, 005 shared CRUD / 101 tables, 102 CRUD, 103 review-resubmit-cancel, 104 view, 105 tracker |
| `inventory` | Sam | `20_inventory/` | 201 master tables, 202 issuance tables, 203 ledger tables + view, 204 CRUD, 205 stock check / post movement / adjust / issue |
| `purchasing` | Roel | `30_purchasing/` | 301 tables, 302 CRUD, 303 PR prepare-review, PO create-cancel |
| `delivery` | Roel | `40_delivery/` | 401 tables, 402 CRUD, 403 receive, resupply, PO status refresh |

Tables: requisition = `requisitions`, `requisition_details`, `requisition_approvals`; shared = `departments`, `users`, `requisition_statuses`, `approval_statuses`; inventory = `categories`, `items`, `inventory`, `inventory_issuances`, `inventory_issuance_details`, `inventory_movement`; purchasing = `suppliers`, `purchase_requests`(+details), `supplier_quotations`(+details), `purchase_orders`(+details); delivery = `deliveries`, `delivery_details`, `delivery_replacements`.

## Which screen uses which procedure

| Screen | Procedures | File |
|---|---|---|
| 2 New requisition | `usp_requisitions_insert`, `usp_requisition_details_insert` | 10/102 |
| 3 Review | `usp_requisition_review` | 10/103 |
| 4 Returned for revision | `usp_requisition_details_update`, `usp_requisition_resubmit`, `usp_requisition_cancel` | 10/102, 10/103 |
| 5 Stock check | `usp_requisition_check_stock` | 20/205 |
| 6 Purchase request | `usp_purchase_request_prepare`, `usp_purchase_request_details_update`, `usp_purchase_request_review` | 30/302, 30/303 |
| 7 Purchase order | `usp_purchase_order_create` (`usp_purchase_order_cancel`) | 30/303 |
| 8 Receiving | `usp_delivery_receive`, `usp_delivery_request_resupply` | 40/403 |
| 9 Issuance | `usp_inventory_issue` | 20/205 |
| 10 Tracker / ledger | `usp_requisition_track`, `usp_inventory_movement_get` | 10/105, 20/204 |
| 1 Dashboard | `usp_requisitions_get`, `usp_items_get`, `usp_purchase_orders_get` | 10/102, 20/204, 30/302 |

## Handoffs (found in the code - a procedure in one folder touching another owner's tables)

| Procedure (owner) | Touches | Whose |
|---|---|---|
| `usp_requisition_check_stock` (Sam) | writes `requisition_details`, `requisitions` | Daven |
| `usp_inventory_issue` (Sam) | writes `requisition_details`, `requisitions` | Daven |
| `usp_purchase_request_review` (Roel) | writes `requisitions`; calls `usp_requisition_reset_lines` | Daven |
| `usp_delivery_receive` (Roel) | writes `requisition_details`, `requisitions`; calls `usp_inventory_post_movement` | Daven, Sam |
| `usp_requisition_cancel` (Daven) | cancels `purchase_requests` and `purchase_orders` (patch P2) | Roel |
| `usp_purchase_order_refresh_status` (Roel, delivery) | writes `purchase_orders` | Roel (purchasing branch) |
| `usp_requisition_track` (Daven) | calls `usp_inventory_issuances_get`, `usp_purchase_requests_get` | Sam, Roel |
| `inventory_movement` table (Sam) | foreign key to `delivery_details` | Roel |

If you change a signature or a status name used above, tell the owner and update this table in the same pull request.

## Run order (foreign keys decide it - see `run_all.sql`)

1. `00_shared` 001, 002, 003
2. Tables: 101, 201, 301, 401, 202, 203, then view 104
3. Functions: 00_shared/004 (needs all tables)
4. CRUD: 00_shared/005, 102, 204, 302, 402
5. Workflow: 103, 205, 303, 403, then 105 tracker

Merge into `main` in the same order: `requisition` tables, `inventory` 201, `purchasing`, `delivery`, `inventory` 202-203, then procedures.

## Rules
- Edit only your own folder; ask the owner (GitHub Issue) for changes elsewhere.
- Table files are **not** re-runnable (plain `CREATE TABLE/VIEW/INDEX`). To test, drop `PremierDB` and run `run_all.sql` on a clean server. Procedures use `CREATE OR ALTER`, so those can be re-run alone.
- Commit per table or procedure, with the issue number in the message.
