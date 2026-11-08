# Quanzhou North 9 ↔ Quanzhou 25 original Main/TCP travel

Linear dependency: `b7a3f57a0f8abf183ef33f3a2dfb555fff50bfe8`.

Adds the explicit isolated fixture `--quanzhou-north`, requiring original portal keys `NEW-source-portal:9:238` and `NEW-source-portal:25:282`. Both maps must retain native navigation and both original portals must be available. No production coordinates, movement speed, admission rules or availability change.

Real headless map-button pointer events invoke current Main SelectPortal. Production Move/FlushMove, AcceptPosition and TickPortalTravel perform the walk/travel sequence over one actual GameConnection to actual Host source. The Host retains source navigation/contact/epoch enforcement, and WorldSave arrivals are checked again after cold reopen. Stale epoch and wrong source-spawn selections are rejected before commands.

This remains the isolated Main dispatch slice: launch callbacks and full Ready/Mount/rendered scenes are suppressed; completed real-roster ownership and original native navigation are supplied by the fixture. It is not full production scene startup or pixel acceptance. Map518 remains disabled. Private credentials and synthetic saves are not included.

## Validation command

Under the existing shared runtime lock and unchanged exclusive map guard (60 seconds, 2048 MiB group, 1024 MiB process):

`bash tests/WorldMapMainPortalDispatch/run.sh <fresh-ui-stage> <fresh-private-host-stage> <host-report.json> --quanzhou-north`

Current client and Host source membership is checked against loaded PE/PDB; original navigation and retained population identities are checked in QA only. This adds no runtime asset pinning. Earlier route modes are not rerun by this slice.






## Result

Passed: 1651 client checks (including frame-dependent owner polling), 125 Host checks, 179 authoritative State frames and 19 roster pages. Both builds reported zero warnings/errors. Loaded PE/PDB checks cover 272 current client and 116 current Host sources.

Original 9:238 reaches map25 arrival162; original 25:282 returns to map9 arrival119. Final client position matches cold WorldSave exactly: map9, epoch4, revision6, X=16.059999465942383, Z=10.289999961853027. Exact original portal coordinates and navigation identities are preserved in host-report.json.

The unchanged guard exited 0 in 27.86 seconds without trigger, peak group RSS 787308 KiB and process RSS 625504 KiB. No production files changed, no admission broadened, no map518 opening or full Ready/Mount/visual acceptance claimed.
