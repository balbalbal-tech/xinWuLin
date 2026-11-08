# Yurong Peak 67 ↔ Emei 4 original Main/TCP travel

Linear dependency: `1e70ee728975dbc06d5ea85ed16a9c3ee73d5353`.

Adds the explicit isolated fixture `--yurong-emei`, requiring original portal keys `NEW-source-portal:67:357` and `NEW-source-portal:4:212`. Both maps must retain native navigation and both original portals must be available. No production coordinates, movement speed, admission rules or availability change.

Real headless map-button pointer events invoke current Main SelectPortal. Production Move/FlushMove, AcceptPosition and TickPortalTravel perform the walk/travel sequence over one actual GameConnection to actual Host source. The Host retains source navigation/contact/epoch enforcement, and WorldSave arrivals are checked again after cold reopen. Stale epoch and wrong source-spawn selections are rejected before commands.

This remains the isolated Main dispatch slice: launch callbacks and full Ready/Mount/rendered scenes are suppressed; completed real-roster ownership and original native navigation are supplied by the fixture. It is not full production scene startup or pixel acceptance. Map518 remains disabled. Private credentials and synthetic saves are not included.

## Validation command

Under the existing shared runtime lock and unchanged exclusive map guard (60 seconds, 2048 MiB group, 1024 MiB process):

`bash tests/WorldMapMainPortalDispatch/run.sh <fresh-ui-stage> <fresh-private-host-stage> <host-report.json> --yurong-emei`

Current client and Host source membership is checked against loaded PE/PDB; original navigation and retained population identities are checked in QA only. This adds no runtime asset pinning. Earlier route modes are not rerun by this slice.







## Result

Passed: 1135 client checks (including frame-dependent owner polling), 125 Host checks, 111 authoritative State frames and 16 roster pages. Both builds reported zero warnings/errors. Loaded PE/PDB checks cover 272 current client and 116 current Host sources.

Original 67:357 reaches map4 arrival89; original 4:212 returns to map67 arrival266. Final client position matches cold WorldSave exactly: map67, epoch4, revision6, X=46.85350036621094, Z=17.137699127197266. Exact original portal coordinates and navigation identities are preserved in host-report.json.

The unchanged guard exited 0 in 28.62 seconds without trigger, peak group RSS 811728 KiB and process RSS 628020 KiB. No production files changed, no admission broadened, no map518 opening or full Ready/Mount/visual acceptance claimed. This independently connects previously tested 134/67 and 4/3 pairs; it does not claim one continuous four-map session.
