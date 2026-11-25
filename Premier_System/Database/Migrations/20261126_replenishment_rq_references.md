# Replenishment RQ references

Run `20261126_replenishment_rq_references.sql` on PremierDB before deploying this client. Run all batches on the same connection and stop on errors; roll back an open transaction on failure.

Adds a unique replenishment reference and sequence, backfills existing replenishment PRs in date/ID order, and updates submission, listing, review and PO creation procedures. RF linkage remains nullable for replenishment; employee RF procurement is preserved. Re-running preserves assigned references. RQ and PR sequences can have gaps after rolled-back requests.

No stock, prices, approvals, RF numbers or PR numbers are changed by this migration.
