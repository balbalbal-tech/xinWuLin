# Yangzhou 29 ↔ Xinghua Village 41 original Main/TCP travel

Linear dependency: `8ce9789eab1db0f186c28221fc55e9add21742ce`.

The test-only `--yangzhou-xinghua` switch selects the two already-native-navigation maps and requires original retained portal keys `NEW-source-portal:29:293` and `NEW-source-portal:41:368`. No production rule, map availability, source position, speed or permission changes. Existing no-flag 8/25 and explicit 22/36 modes remain available.

Current Main SelectPortal, Move/FlushMove, AcceptPosition and TickPortalTravel perform the actual commands after native Godot map-button input on one real GameConnection. The Host compiles original source population/navigation, checks original contact and arrival authority, commits WorldSave, and cold reopens it. The fixture never sends Move or Travel itself.

The prerequisite's explicit boundary is retained: test launch owner with full Ready/Mount/rendered scenes suppressed, completed real roster ownership and original native navigation provided as a fixture. This is not visual acceptance or full launch acceptance. Map 518 remains disabled. Private endpoint/token/save files are not committed.

## Run

Under the original shared lock and unchanged map guard after runtime coordination:

`bash tests/WorldMapMainPortalDispatch/run.sh <fresh-ui-stage> <fresh-private-host-stage> <host-report.json> --yangzhou-xinghua`

## Validation

Passed: 1062 client checks (including frame-dependent receive-owner polling), 123 Host checks, 100 authoritative State frames and 24 roster pages. Current 272-file client and 116-file Host source closures were compiled with zero warnings/errors and checked against loaded PE/PDB.

Actual original portal 29:293 reached map 41 arrival 277, and original 41:368 returned to map 29 arrival 173. Final client and cold WorldSave position both map 29, epoch 4, revision 6, X=81.2699966430664, Z=40.318199157714844. Exact original rows are retained in `host-report.json`; no source coordinates were moved to shorten the test. Retired epoch and wrong spawn intents were also rejected by Main before commands.

The unchanged guard exited 0 in 25.85 seconds without trigger; peak group RSS 804496 KiB, process RSS 640344 KiB. Existing 8/25 and 22/36 modes were not rerun in this slice; their earlier receipts remain separate. No production file changed, full Ready/Mount and visual acceptance are still outside this test, and 518 remains disabled.
