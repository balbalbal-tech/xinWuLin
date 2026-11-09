# Xiangyang 22 ↔ Wudang 36: actual Main original-portal travel

Linear dependency: `8515267b2f94577afa944702485d3410fbe02762`. No production runtime or map availability changes.

Adds an explicit test-only `--xiangyang-wudang` option to the already verified Host fixture and parameterizes the current Main probe using that fixture's private authenticated endpoint. Without the option the original 8/25 fixture remains selected. The option selects only two already-native-navigation maps and requires the exact retained portal keys `NEW-source-portal:22:272` and `NEW-source-portal:36:307`.

The test sends no fabricated destination coordinates: original source-population portal rows and arrival points feed real Host Travel. Native map View pointer clicks call actual production Main SelectPortal, Move/FlushMove and TickPortalTravel; State frames pass actual AcceptPosition, and the same GameConnection carries the entire roundtrip. Server-side original contact/nav/epoch rules remain authoritative. The real save is cold reopened afterward.

Same scoped boundary as the prerequisite: launch callbacks, full Ready/Mount and pixels are not tested. The fixture supplies only the completed-roster ownership and real original native NavigationMesh. Main itself owns the outgoing Move/Travel. 518 stays disabled. The exact source rows and final cold position are reported, with no credential or player save.

## Run

With existing shared lock, route coordination and unchanged map guard:

`bash tests/WorldMapMainPortalDispatch/run.sh <fresh-ui-stage> <fresh-private-host-stage> <host-report.json> --xiangyang-wudang`

## Validation

Passed: 602 client checks (including frame-dependent receive polling), 123 Host checks, 29 authoritative State frames, 46 roster pages. Both current-source builds reported zero warnings/errors (272 client sources and 116 Host sources verified against PE/PDB). Original 22:272 → entry 187 and 36:307 → entry 152 completed on the same transport. Actual Main rejected stale epoch/wrong spawn intents before commands, automatically walked and dispatched Travel, and retired old mount/travel ownership after server-confirmed arrival.

Final client and cold-save position: map 22, epoch 4, revision 6, X=16.65760040283203, Z=62.06999969482422. The full original source portal rows are in `host-report.json`.

The unchanged guard exited 0 in 21.07 seconds without trigger; peak group RSS 793956 KiB, process RSS 629648 KiB. No production files changed in this commit. The default 8/25 run is retained but was not repeated in this slice; its previous result is the prerequisite. This is not a full rendered Mount or proof of new map availability.

Full-scene budget review was read-only: declared map 25 texture RGBA alone is about 578 MiB and map 36 about 770 MiB, excluding geometry and actors. Their full rendered scenes were not attempted under the current resource protection; no guard was relaxed and no blocked display route was retried.
