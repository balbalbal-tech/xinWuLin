# Held movement followed by bounded same-world membership migration

`MoveHeldWithBoundMigration` extends the existing actual-body movement composition.
It reuses recovered displacement, cell and neighbor resolution. For a changed region,
it requires an explicitly bound target whose current readiness is nonzero. Dynamic
RegionActivityCounter observations are reread rather than using an old bool snapshot.
After preflight, the body position is written first, then the same actual intrusive
node is unlinked from its prior owned region and appended to the target. The source
member counter remains1 after decrement/append/increment; active index count is not
changed. The body+114 mirror is updated from the actual member owner.

This preserves the supported original order: e26cbe commits fields, the caller then
uses6dd394, which removes through6cf252 and appends through6cf16c. Migration is not a
replacement for position writes and is not object allocation. The private list's
readiness observation is refreshed only after current target readiness was checked.
This refresh does not implement native region activation or dynamic region scheduling.

NEW finite safety domain: one world, known stable slots, canonical counts0/1, owned
old-region identity and a bound nonzero target. Missing/inactive targets stop BEFORE
body writes. Original6dd394 can instead queue0xFA1 after position writes when target
region is negative/inactive; this partial-failure behavior is NOT simulated here.
Cross-world ownership, asynchronous observations, message allocation failure and
unsupported relative-position branches remain explicit gaps. Unexpected internal
mutation exceptions fail-stop the owner without a fabricated rollback.

The existing MoveHeldSameRegion still rejects changed regions, preserving its prior
contract. Terrain/collision observations and return codes retain their previous
boundaries; no impact effect, phase2/3 transition or real Host entry is added.
The final message-release test resolves the migrated object's CURRENT body region,
showing that release removes the actual relocated node rather than stale membership.

4096 new checks passed:64 two-region fixtures with20 alternating transfers each,
inactive-target no-write checks, dynamic target reactivation, tail ordering, stable
active counts, current body region/count and subsequent message-driven release.
Existing held-movement regression1274 checks also passed. Both small builds zero
warnings/errors. Fresh source checks:8 membership functions1048 bytes with FDEs,
plus1346 movement/projection disassembly bytes against the hashed derived ELF.
No original execution/full Client build; frozen runtime files unchanged.
