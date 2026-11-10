# Bag quantity: actual cache-consumer candidate

Status: focused current-source PASS, 20 assertions on 2026-11-09. This is a separate new pure-component
fixture; existing 60-contract WorldSync and 3672 gate results remain unchanged.
No production files are edited by this test-only slice.

The real WorldSyncBuffer, Envelope, ItemGate and equipment projection consume a
synthetic valid bag-equipment snapshot. Two malformed but wire-shaped snapshots
(quantity 2 and 99) have genuine codec-generated hashes, and must be rejected
without publishing a cursor or mutating the DTO. The prior valid unchanged reply
must still reconstruct quantity one. A later valid full reply must prepare without
publication, publish only on Commit, then reject the old hash and retain the new
server denial. Clear requires a full reply again.

All 20 assertions passed in the new first run. The
fixture distinguishes structural wire acceptance from ownership-shape admission;
it does not impersonate an authenticated Host, grant equipment, execute a save,
simulate network delivery or cover native UI. The production gate's source hash
must remain 18650ed2d16b0c7a83e258c751e9653dd9c6079c6cd1f9e7e843e63ff3eb8871
in the recorded run. A fixed existing Shared DLL may be reused with explicit
recorded identity, not described as a fresh Shared or full Client build.


## Actual focused verification

The current production component sources compiled with zero warnings/errors;
the first execution passed all 20 checks in 3.26 seconds. Peak group RSS was
347908 KiB and process RSS 197928 KiB. Final artifacts occupied 4808704 bytes;
minimum free disk was 11252158464 bytes. Exit 0, no bounded failure.

The unchanged original guard, runtime lock and disk thresholds were used with
90s / group 768MiB / process 512MiB / output 10MiB limits. A pinned existing Shared
DLL was reused; it was not rebuilt. Prepared source/resource/dependency hashes
were checked before execution and remained unchanged afterward. The wrapper,
input and assembly identities, safe transcript and disk/guard results are in
`evidence/`; explicit local paths record this run rather than a portable launcher.

The earlier 60 WorldSync lifecycle checks and 3672 ItemGate/FillEmpty checks
retain their own exact source and execution boundaries. This new run does not
relabel those results, test the optional real-Host path, or provide a full project,
network, save, renderer or native UI acceptance.
