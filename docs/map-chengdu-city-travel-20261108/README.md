# Chengdu South 3 ↔ Chengdu 2 original Main/TCP travel

Linear dependency: `2d7c97a56411c490985a79e55632da6d98f49ab9`.

Adds the explicit isolated fixture `--chengdu-city`, requiring original portal keys `NEW-source-portal:3:201` and `NEW-source-portal:2:198`. Both maps must retain native navigation and both original portals must be available. No production coordinates, movement speed, admission rules or availability change.

Real headless map-button pointer events invoke current Main SelectPortal. Production Move/FlushMove, AcceptPosition and TickPortalTravel perform the walk/travel sequence over one actual GameConnection to actual Host source. The Host retains source navigation/contact/epoch enforcement, and WorldSave arrivals are checked again after cold reopen. Stale epoch and wrong source-spawn selections are rejected before commands.

This remains the isolated Main dispatch slice: launch callbacks and full Ready/Mount/rendered scenes are suppressed; completed real-roster ownership and original native navigation are supplied by the fixture. It is not full production scene startup or pixel acceptance. Map518 remains disabled. Private credentials and synthetic saves are not included.

## Validation command

Under the existing shared runtime lock and unchanged exclusive map guard (60 seconds, 2048 MiB group, 1024 MiB process):

`bash tests/WorldMapMainPortalDispatch/run.sh <fresh-ui-stage> <fresh-private-host-stage> <host-report.json> --chengdu-city`

Current client and Host source membership is checked against loaded PE/PDB; original navigation and retained population identities are checked in QA only. This adds no runtime asset pinning. Earlier route modes are not rerun by this slice.







## Initial ordinary fixture failure

The first run exited 1 after 18.08 seconds without a guard trigger. The fixture incorrectly expected roster IDs in travel order `[3,2]`, while the Host contract advertises ascending IDs `[2,3]`. This aborted before roster acknowledgment, so the Host correctly closed the session for missing ACK. The test now sorts only the expected two IDs; the actual roster must still match the exact ascending pair, preserving exclusion of map518 and all other IDs. No production behavior, timeout or assertion is relaxed. Initial evidence is retained.

## Result

Passed: 572 client checks (including frame-dependent owner polling), 125 Host checks, 36 authoritative State frames and 20 roster pages. Both builds reported zero warnings/errors. Loaded PE/PDB checks cover 272 current client and 116 current Host sources.

Original 3:201 reaches map2 arrival74; original 2:198 returns to map3 arrival75. Final client position matches cold WorldSave exactly: map3, epoch4, revision6, X=65.95110321044922, Z=66.74089813232422. Exact original portal coordinates and navigation identities are preserved in host-report.json.

The unchanged guard exited 0 in 18.57 seconds without trigger, peak group RSS 800208 KiB and process RSS 636536 KiB. No production files changed, no admission broadened, no map518 opening or full Ready/Mount/visual acceptance claimed.
