# Role access deployment

Run `20261126_role_access.sql` in PremierDB after the delivery follow-ups migration. Sign out and sign in after deployment. No DBML regeneration is required; procedure parameters remain unchanged.

- admin: Admin; full existing application modules.
- technician1: Requestor; personal dashboard, own requisitions, read-only active item availability. Returned requisitions can be edited/resubmitted. Eligible unissued requests can be cancelled. Other departments cannot be selected for new requests.
- finance1: Purchasing; combined finance/purchasing responsibility for PR review, budgets, suppliers, quotations and POs. Delivery and follow-up history are read-only.
- Warehouse: stock management, release, replenishment, receiving and follow-up operations; no purchasing mutations.
- Existing department reviewers retain department-scoped requisition lists and review access. Explicit review of one's own request is blocked in the repository; existing Admin auto-approval at creation is preserved.

The migration changes only the three named accounts' roles, preserves credentials, restricts follow-up mutations to active Warehouse/Admin users, and restricts header editing to the owner of a returned requisition. Keep separate database backups.

Application authorization is enforced in navigation and repository actions. Existing actor-aware stock/purchasing procedures continue to validate database roles. Direct SQL access through shared application database credentials is not an authenticated per-user API; SQL credentials should not be given to ordinary staff. The actorless requisition line procedures are protected through the application's owner/status checks, not a new SQL identity boundary.

This change does not add user administration, supplier-invoice entry, or payments; those screens/workflows do not currently exist. It does not rename existing database roles or change passwords.

Verify each account after login: technician sees only owned RFs and no purchasing prices; finance can review PRs and view receipts but cannot receive/cancel follow-ups; Warehouse can receive/issue; Admin retains existing full access.
