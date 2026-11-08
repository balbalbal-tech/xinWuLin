# Bianjing South 39 ↔ Xinghua Village 41 original Main/TCP travel

Linear dependency: `c7455a4a77363e0d841da3770108d9150909f184`.

Adds the explicit isolated fixture `--bianjing-south-xinghua`, requiring original portal keys `NEW-source-portal:39:316` and `NEW-source-portal:41:366`. Both maps must retain native navigation and both original portals must be available. No production coordinates, movement speed, admission rules or availability change.

Real headless map-button pointer events invoke current Main SelectPortal. Production Move/FlushMove, AcceptPosition and TickPortalTravel perform the walk/travel sequence over one actual GameConnection to actual Host source. The Host retains source navigation/contact/epoch enforcement, and WorldSave arrivals are checked again after cold reopen. Stale epoch and wrong source-spawn selections are rejected before commands.

This remains the isolated Main dispatch slice: launch callbacks and full Ready/Mount/rendered scenes are suppressed; completed real-roster ownership and original native navigation are supplied by the fixture. It is not full production scene startup or pixel acceptance. Map518 remains disabled. Private credentials and synthetic saves are not included.

## Validation command

Under the existing shared runtime lock and unchanged exclusive map guard (60 seconds, 2048 MiB group, 1024 MiB process):

`bash tests/WorldMapMainPortalDispatch/run.sh <fresh-ui-stage> <fresh-private-host-stage> <host-report.json> --bianjing-south-xinghua`

Current client and Host source membership is checked against loaded PE/PDB; original navigation and retained population identities are checked in QA only. This adds no runtime asset pinning. Earlier route modes are not rerun by this slice.



## Result

Passed: 1753 client checks (including frame-dependent owner polling), 125 Host checks, 187 authoritative State frames and 40 roster pages. Both builds reported zero warnings/errors. Loaded PE/PDB checks cover 272 current client and 116 current Host sources.

Original 39:316 reaches map41 arrival275; original 41:366 returns to map39 arrival196. Final client position matches cold WorldSave exactly: map39, epoch4, revision6, X=15.329999923706055, Z=12.140000343322754. Exact original portal coordinates and navigation identities are preserved in host-report.json.

The unchanged guard exited 0 in 28.38 seconds without trigger, peak group RSS 790220 KiB and process RSS 628348 KiB. No production files changed, no admission broadened, no map518 opening or full Ready/Mount/visual acceptance claimed. This independently validates the missing pair between previously tested 12/39 and 41/29; it does not claim a single four-map continuous session.
