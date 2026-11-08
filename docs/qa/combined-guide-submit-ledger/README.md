# Schema16 single-root1267 reward and shared experience ledger

Depends on `f6cb9d6f6ecbe204b4d38762c49c3e3344ef81f4`. Profile/schema, manifest, CareersV2 creation and equipment authority remain unchanged. The equipment lane owns the separate schema16 Host factory/session identity work; this branch changes only Store/domain tests.

Submit is the fourth reviewed-guide transaction. It requires the exact original verifier identity and3D position, actual entered map owner, live contact adapter, current root CAS and a single-use Core capability. The validator checks Ready/visit evidence, original transaction hashes, preserved source/role/world scope, exactly one deterministic650 receipt and no other task or inventory changes. Completed and its reward receipt are published in the same immutable root. MultiEquipment remains unchanged. There is no independent XP balance or payout file.

TotalExperience now includes the last reviewed partition's earned receipts once. Existing zero-guide-income roots, schema14/15 and their old upgrade receipts retain their original reward-ledger hash. Only an upgrade performed after reviewed income uses a new combined ledger hash that includes both old and reviewed receipts. Cold validation replays actual before/after roots for reward publication and every level spend. The source reward650 is used according to the reviewed NEW task policy; no guessed extra reward, currency or item is granted.

`ReadReviewedGuide1267Submit` is a read-only, owner/CAS/instance-bound outcome query. It returns the exact durable receipt, publishing root revision, previous-root identity and transaction identity. It does not recreate a command or pay again. A faulted owner cannot query or retry; close and cold-open are required before resolving an uncertain result. Cold reopening a pre-publication failure returns Ready/no receipt; after publication it returns Completed/one receipt. A new playable session after cold open still requires the separate restore/Host integration work, which is not claimed here.

The test extends the actual schema16 Store/MapJournal/native navigation/Core path, not Host UI/ACK/TCP. Original1207 supplies70, actual upgrades spend30, then original1267 produces650 for720 earned/690 available. A further actual level upgrade consumes this shared ledger while preserving both earlier spend receipts and the equipment partition. Duplicate submit/upgrade capabilities and second payout preparation are rejected; outcome queries do not write. Separate fresh fixture runs use the existing Store fault injector at BeforeCommitPublish and AfterCommitPublish; they do not simulate a successful reward by altering data. The normal run also rejects a rehashed receipt rewrite.

No old directory is migrated, no sidecar is imported, no full Host/Client build is implied, and no previously protected TCP run is retried. All tests retain the existing runtime resource guard and coordinate the shared build slot.

## Validation results (2026-11-08)

- Actual production Store/Core source build: 0 warnings, 0 errors, 8.28 seconds.
- Normal fresh fixture: 45 checks, 31.33 seconds. Includes exact cold outcome, post-reward level spend, duplicate rejection, equipment preservation, tamper rejection and opening a copied prior Ready root without changing its bytes.
- BeforeCommitPublish fresh fixture: 33 checks, 30.82 seconds. Unknown outcome faults the live owner; cold open retains Ready, 70 earned experience, 30 spent and no reviewed reward.
- AfterCommitPublish fresh fixture: 33 checks, 30.57 seconds. Unknown outcome faults the live owner; cold open retains Completed, 720 earned experience, 30 spent and exactly one 650 receipt.
- Existing schema14/schema15/schema16 bootstrap compatibility: 45 checks, 3.26-second build plus 3.01-second run.

All six guarded build/run results have exit 0 and no bounded failure. No Host or Client was rebuilt or launched. Fault tests use the existing production publication fault hook, not a simulated power loss. Source bindings and unchanged formal dependency references are recorded in dependency-proof.json. The profile manifest and Create/Open APIs are unchanged, so the equipment lane can use this commit as the next fixed dependency for its independent factory integration.
