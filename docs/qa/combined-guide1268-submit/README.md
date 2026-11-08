# Original1268 payout under shared equipment/task CAS

Depends on 01f06ffae7fa37e971b1acf814fab12f9e213def. Original1268 uses verifier spawn13546/prototype1069/entity100013546 at (-6.039919853210449, 0, 4.296309947967529), source record a1b0503f9c4f95291e0d58ebb2bfda9ea63dffe9005e0c71d0df035e125d8925. The new explicit PrepareReviewedGuide1268Submit requires real entered owner, current root CAS, original NPC contact and the acknowledged Ready instance. The same-root transaction preserves completed1267, both original visit receipts, equipment and all existing upgrade receipts; it appends precisely one source650 receipt and changes only1268 to Completed.

ReadReviewedGuide1268Submit is an owner/CAS/instance-bound read-only outcome query. A faulted owner cannot query or retry; cold-open resolves the actual publication result. Repeating queries never publishes a root or grants another reward. The exact receipt, transaction identity, previous root hash and publishing revision are returned.

The original650 joins the existing shared reward ledger: original1207 supplies70,1267 supplies650,1268 supplies650 for1370 total. A subsequent real manual upgrade includes all these receipts and preserves earlier spending history. There is no separate balance or payout sidecar. Equipment claim/move policies and interfaces, profile/schema, source deployment and manifest remain unchanged.1269 remains closed.

Three independent fresh tests use actual Store/Core/native timed navigation and equipment claim/equip/unequip before1268 submission. They verify original verifier location, duplicate denial, exact cold receipt restoration and shared-ledger upgrade. BeforeCommitPublish and AfterCommitPublish use the existing production fault injector and prove cold outcome is respectively Ready/720 or Completed/1370 while equipment,1267 receipt and prior upgrade receipts remain intact. This does not simulate an actual power loss or exercise Host/UI/ACK/TCP. No protected timeout is retried and no old root is migrated.

## Results

Actual Store/Core source build passed with 0 warnings and 0 errors in 8.53 seconds. Normal flow passed 97 checks in 36.35 seconds. Before-publication and after-publication fresh fixtures each passed 87 checks in 36.10 and 35.83 seconds. All four unchanged 120-second / 1024-MiB-group / 768-MiB-process guard results exited 0 without bounded failure. All 86 formal dependency DLL hashes were verified before building. Exact source compilation and runtime boundaries are recorded in dependency-proof.json; no full Host/Client build is implied.
