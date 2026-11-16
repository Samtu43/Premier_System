/* =====================================================================
   PREMIER DATABASE - run_all.sql
   Runs every file in the order the foreign keys require.
   HOW TO USE (SSMS): Query menu > turn ON "SQLCMD Mode", set the folder
   below to where you cloned the repo, then Execute.
   Start from an empty server state:  DROP DATABASE PremierDB;  (if it exists)
   ===================================================================== */
:setvar root "C:\Users\Daven\source\repos\Samtu43\Premier_System"

-- 1. database + shared tables
:r $(root)\00_shared\001_database.sql
:r $(root)\00_shared\002_tables.sql
:r $(root)\00_shared\003_seed_and_sequences.sql
-- 2. tables, in foreign-key order
:r $(root)\10_requisition\101_tables.sql
:r $(root)\20_inventory\201_master_tables.sql
:r $(root)\30_purchasing\301_tables.sql
:r $(root)\40_delivery\401_tables.sql
:r $(root)\20_inventory\202_issuance_tables.sql
:r $(root)\20_inventory\203_ledger_tables.sql
:r $(root)\10_requisition\104_views.sql
-- 3. helper functions (need all tables)
:r $(root)\00_shared\004_functions.sql
-- 4. CRUD procedures
:r $(root)\00_shared\005_crud_procs.sql
:r $(root)\10_requisition\102_crud_procs.sql
:r $(root)\20_inventory\204_crud_procs.sql
:r $(root)\30_purchasing\302_crud_procs.sql
:r $(root)\40_delivery\402_crud_procs.sql
-- 5. workflow procedures (flow order)
:r $(root)\10_requisition\103_workflow_procs.sql
:r $(root)\20_inventory\205_workflow_procs.sql
:r $(root)\30_purchasing\303_workflow_procs.sql
:r $(root)\40_delivery\403_workflow_procs.sql
:r $(root)\10_requisition\105_tracker_proc.sql
