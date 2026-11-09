# Bianjing East 14 ↔ Tianbo Yang Mansion 35 original Main/TCP travel

Linear dependency: `e13efc9517aa09e1f7bab4a694240bde12575a2e`.

Adds the explicit isolated fixture `--bianjing-tianbo`, requiring original portal keys `NEW-source-portal:14:250` and `NEW-source-portal:35:305`. Both maps must retain native navigation and both original portals must be available. No production coordinates, movement speed, admission rules or availability change.

Real headless map-button pointer events invoke current Main SelectPortal. Production Move/FlushMove, AcceptPosition and TickPortalTravel perform the walk/travel sequence over one actual GameConnection to actual Host source. The Host retains source navigation/contact/epoch enforcement, and WorldSave arrivals are checked again after cold reopen. Stale epoch and wrong source-spawn selections are rejected before commands.

This remains the isolated Main dispatch slice: launch callbacks and full Ready/Mount/rendered scenes are suppressed; completed real-roster ownership and original native navigation are supplied by the fixture. It is not full production scene startup or pixel acceptance. Map518 remains disabled. Private credentials and synthetic saves are not included.

## Validation command

Under the existing shared runtime lock and unchanged exclusive map guard (60 seconds, 2048 MiB group, 1024 MiB process):

`bash tests/WorldMapMainPortalDispatch/run.sh <fresh-ui-stage> <fresh-private-host-stage> <host-report.json> --bianjing-tianbo`

Current client and Host source membership is checked against loaded PE/PDB; original navigation and retained population identities are checked in QA only. This adds no runtime asset pinning. Earlier route modes are not rerun by this slice.

## Recovery validation result

Passed under the unchanged shared lock and 60-second / 2048 MiB group / 1024 MiB process guard: 2378 client assertions (including frame-dependent owner polling), 125 Host source and cold-save assertions, 267 authoritative State frames and 46 roster pages. Both builds reported zero warnings/errors. Loaded PE/PDB checks cover 272 current client and 116 current Host sources.

Original 14:250 reaches Tianbo map35 and original 35:305 returns to Bianjing East map14. Final client position agrees with cold WorldSave: map14, epoch4, revision6, X=72.6417007446289, Z=10.0246000289917. Exact original portal and navigation identities are recorded in host-report.json.

Guard exit 0, no trigger, 32.65 seconds, peak group RSS 785960 KiB and process RSS 621492 KiB. This verifies the isolated Main/TCP travel slice, not full startup, rendering, Windows UI, or earlier route modes. No production files, admission rules, or map518 availability changed.
