# Yangzhou 29 ↔ Beggars Sect 34 original Main/TCP travel

Linear dependency: `2a21e6915e610b95c4725bcbe07b658e6a7f76fd`.

Adds the explicit test-only `--yangzhou-beggars` mode, requiring the original retained portal keys `NEW-source-portal:29:294` and `NEW-source-portal:34:304`. The two maps already have native navigation; no production rule, availability, source coordinate, movement speed or permission is changed. Other existing fixture modes remain available.

Current production Main SelectPortal/Move/FlushMove/AcceptPosition/TickPortalTravel own the entire movement and travel after real headless Godot button input. A single actual GameConnection receives the real Host roster, movement and map transitions. Host Travel uses the original population link/arrival data and native contact geometry; WorldSave is committed and cold reopened. No test-written Move/Travel requests or shortened source positions are used.

Fixture boundary remains explicit: launch callbacks and full Ready/Mount/rendered scenes are suppressed; the fixture supplies completed real-roster ownership and original native navigation. It is not visual acceptance or full client launch verification. Credentials and private saves are excluded; map 518 stays disabled.

## Run

After exclusive runtime coordination, with the existing lock and unchanged map guard:

`bash tests/WorldMapMainPortalDispatch/run.sh <fresh-ui-stage> <fresh-private-host-stage> <host-report.json> --yangzhou-beggars`

## Validation

Passed: 1282 client checks (including frame-dependent receive-owner polling), 124 Host checks, 128 authoritative State frames and 27 roster pages. Current 272-file client and 116-file Host closures were rebuilt with zero warnings/errors and verified against PE/PDB.

Original 29:294 reached map 34 arrival 184; 34:304 returned to map 29 arrival 174. Final client position and cold-open WorldSave both map 29, epoch 4, revision 6, X=89.70999908447266, Z=12.40999984741211. Main rejected stale-epoch/wrong-spawn selections before issuing commands, then owned normal movement and automatic Travel on the real connection. Exact retained source rows appear in `host-report.json`.

The unchanged guard exited 0 in 24.34 seconds without trigger; peak group RSS 796244 KiB, process RSS 631660 KiB. An explicit QA assertion also verifies map 518 is still not navigation-ready in the full configuration, in addition to its absence from the advertised fixture roster. Previous 8/25, 22/36 and 29/41 modes were not rerun this slice. No production files changed; full Ready/Mount/visual acceptance remain outside this result.
