# IronSpear contact lifetime — current 703 revalidation

## Result

The original eight-file candidate is still applicable to observed main `703a35ef583f58390e02f07d037593750535a3ee`. The changed source remains exactly the original preimage: 10,252 bytes, SHA256 `8382fc967ea098cefe1c5c3314598b5fceaaa4fb26b1ec73ea1815495588759c`, Git blob `866984e83fdabecb944c9cfc4d8fe18a19c27b79`. All seven addition paths returned 404 on that pinned, accessible commit. The original manifest SHA256 is still `f09d7e6871df8e360c57147a839b3aa1c2f186fc6c90b57e5710f0e0f30dccbc`; every copied candidate byte matches it.

The 45 original pure checks were freshly compiled and executed in this isolated directory with actual current Shared SHA256 `bd1e464fa2852025e50dc8e7dfb029930551d9ea1a5e71984ccc603bc31d284d`: **45 pass, 0 build warnings, 0 build errors**. The full current client inventory has 1,124 sources; every source hash matched before and after testing. Source and existing engine output hashes are checked by `audit-current.py`.

## Expiry review

No defect requiring a candidate change was found. Expiry changes only ContactToken, ContactExpiresUnixMs, spear CanClaim, and catalog-row CanClaim. The record-copy projection preserves Claimed, wire item identity, bag/equipment slot, owner identity, revisions, request ID, Enabled/Saved/Code, and the unmodified load-state/error fields. Existing disabled claimed rows retain identity. The input DTO and nested rows are not mutated.

When a request is pending, the helper returns the identical original DTO. It neither clears pending IDs/deadlines nor calls RetireIronSpear. ReceiveIronSpearControl, correlation, ownership/inventory validation, catalog validation and retirement are byte-for-byte unchanged from the pinned preimage. The existing request watchdog stays 120,000 monotonic milliseconds; the original server contact stays 60,000 milliseconds with its authoritative precommit validator. Late successful no-contact receipts retain confirmed ownership.

Getter, claim entry and submit recheck contact expiry. Submit gates Claim only against the exact current nonempty, unexpired token. State/Open remain explicit recovery operations, not automatically renewed. Current UI still reads the snapshot every frame, includes token in its render signature, and rejects stale callbacks by snapshot identity. TestSupply likewise refuses a replaced stale snapshot instead of silently acquiring new authority.

This is local stale-capability revocation, not a new original gameplay rule. Server authority, grant conditions, costs, inventory updates, persistence, and other menu families are unchanged. Local wall-clock skew can affect how early/late the client presents expiry; the server remains authoritative. No broader timing redesign was attempted.

## Raw evidence

- `evidence/github-main-ref.json`: observed branch head.
- `evidence/github-pinned-preimage.json` and `pinned-703-IronSpear.cs`: exact remote source response and bytes.
- `evidence/github-added-paths-absent.json`: individual pinned 404 responses.
- `evidence/package-and-preimage-proof.json`: all eight file hashes, inventory identity, Shared identity.
- `evidence/restore.log`, `build.log`, `component-result.json`: fresh pure run.
- `evidence/current-scope-proof.json`: current source-path/static audit, explicitly distinct from runtime tests.
- `evidence/client-source-snapshot-before.json`: all 1,124 source hashes.

An initial whole-repository recursive tree read failed with `Transport closed`; it was not treated as evidence. Exact pinned file reads resolved the required preimage and addition-path checks.

## Handoff boundary

`manifest.json` describes the byte-identical eight-file isolated overlay. Its copied docs retain historical component evidence; use this directory's fresh evidence for the 703 revalidation. No publication, full candidate client compile, actual facade/UI/network execution, game traffic, grants, saves, engine launch, listener launch, or changes to main/Shared/current engine layout/assemblies occurred. Root owns the current map-engine acceptance and subsequent integration. Recheck main and preimage immediately before applying; do not replace the current running-engine source tree with this overlay.

Reproduce only the pure checks and read-only source audit with `bash reproduce-pure.sh`.
