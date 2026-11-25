# Delivery follow-ups

Run the SQL migration before the new client on one connection, stopping on errors and rolling back any open transaction. Re-running preserves quantities and receipt links. Legacy Fulfilled requests retain their completed quantities; no historical receipt links are invented. Legacy open requests start from their recorded status and are credited by future receipts.

Adds accepted receipt allocations and partial progress. Receiving remains the only stock-posting path. Open claims are reconciled before automatically creating uncovered damage/shortage requests. Manual requesting and receiving serialize on the PO row; cancellation keeps accepted quantities and audit metadata. Completed is the display name for the existing Fulfilled status.
