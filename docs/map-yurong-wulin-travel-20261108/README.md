# Yurong Peak 67 ↔ Wulin Alliance 134 original Main/TCP travel

Linear dependency: `e0ba41f45dba11c023df1f2c8cf4fcab390b2aa4`.

Adds the explicit isolated fixture `--yurong-wulin`, requiring original portal keys `NEW-source-portal:67:356` and `NEW-source-portal:134:494`. Both maps must retain native navigation and both original portals must be available. No production coordinates, movement speed, admission rules or availability change.

Real headless map-button pointer events invoke current Main SelectPortal. Production Move/FlushMove, AcceptPosition and TickPortalTravel perform the walk/travel sequence over one actual GameConnection to actual Host source. The Host retains source navigation/contact/epoch enforcement, and WorldSave arrivals are checked again after cold reopen. Stale epoch and wrong source-spawn selections are rejected before commands.

This remains the isolated Main dispatch slice: launch callbacks and full Ready/Mount/rendered scenes are suppressed; completed real-roster ownership and original native navigation are supplied by the fixture. It is not full production scene startup or pixel acceptance. Map518 remains disabled. Private credentials and synthetic saves are not included.

## Validation command

Under the existing shared runtime lock and unchanged exclusive map guard (60 seconds, 2048 MiB group, 1024 MiB process):

`bash tests/WorldMapMainPortalDispatch/run.sh <fresh-ui-stage> <fresh-private-host-stage> <host-report.json> --yurong-wulin`

Current client and Host source membership is checked against loaded PE/PDB; original navigation and retained population identities are checked in QA only. This adds no runtime asset pinning. Earlier route modes are not rerun by this slice.




## Result

Passed: 1711 client checks (including frame-dependent owner polling), 125 Host checks, 187 authoritative State frames and 18 roster pages. Both builds reported zero warnings/errors. Loaded PE/PDB checks cover 272 current client and 116 current Host sources.

Original 67:356 reaches map134 arrival611; original 134:494 returns to map67 arrival265. Final client position matches cold WorldSave exactly: map67, epoch4, revision6, X=38.08259963989258, Z=61.7421989440918. Exact original portal coordinates and navigation identities are preserved in host-report.json.

The unchanged guard exited 0 in 27.35 seconds without trigger, peak group RSS 792056 KiB and process RSS 629356 KiB. No production files changed, no admission broadened, no map518 opening or full Ready/Mount/visual acceptance claimed.
