# Chengdu South 3 ↔ Emei 4 original Main/TCP travel

Linear dependency: `a319c001b60cba1059a581a9edd4e664b5b600b2`.

Adds the explicit isolated fixture `--chengdu-emei`, requiring original portal keys `NEW-source-portal:3:203` and `NEW-source-portal:4:224`. Both maps must retain native navigation and both original portals must be available. No production coordinates, movement speed, admission rules or availability change.

Real headless map-button pointer events invoke current Main SelectPortal. Production Move/FlushMove, AcceptPosition and TickPortalTravel perform the walk/travel sequence over one actual GameConnection to actual Host source. The Host retains source navigation/contact/epoch enforcement, and WorldSave arrivals are checked again after cold reopen. Stale epoch and wrong source-spawn selections are rejected before commands.

This remains the isolated Main dispatch slice: launch callbacks and full Ready/Mount/rendered scenes are suppressed; completed real-roster ownership and original native navigation are supplied by the fixture. It is not full production scene startup or pixel acceptance. Map518 remains disabled. Private credentials and synthetic saves are not included.

## Validation command

Under the existing shared runtime lock and unchanged exclusive map guard (60 seconds, 2048 MiB group, 1024 MiB process):

`bash tests/WorldMapMainPortalDispatch/run.sh <fresh-ui-stage> <fresh-private-host-stage> <host-report.json> --chengdu-emei`

Current client and Host source membership is checked against loaded PE/PDB; original navigation and retained population identities are checked in QA only. This adds no runtime asset pinning. Earlier route modes are not rerun by this slice.





## Result

Passed: 1799 client checks (including frame-dependent owner polling), 125 Host checks, 196 authoritative State frames and 28 roster pages. Both builds reported zero warnings/errors. Loaded PE/PDB checks cover 272 current client and 116 current Host sources.

Original 3:203 reaches map4 arrival77; original 4:224 returns to map3 arrival80. Final client position matches cold WorldSave exactly: map3, epoch4, revision6, X=9.888520240783691, Z=62.836700439453125. Exact original portal coordinates and navigation identities are preserved in host-report.json.

The unchanged guard exited 0 in 29.61 seconds without trigger, peak group RSS 793408 KiB and process RSS 629908 KiB. No production files changed, no admission broadened, no map518 opening or full Ready/Mount/visual acceptance claimed.
