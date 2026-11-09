# Bianjing East 14 ↔ Yanmen Pass 86 original Main/TCP travel

Linear dependency: `591571adf435ab778a4c3e6e59de8ac73eb08509`.

Adds only the explicit test fixture `--bianjing-east-yanmen` selection. It requires exact original portal keys `NEW-source-portal:14:247` and `NEW-source-portal:86:406`, preserves the retained arrival rows, and uses the two already-native-navigation maps. No production coordinates, speed, map availability or admission rules change.

Real headless map-button input invokes current Main SelectPortal; production Move/FlushMove, AcceptPosition and TickPortalTravel perform the complete walk/travel sequence over one actual GameConnection to the real Host. Host source navigation/contact/epoch rules remain authoritative, WorldSave commits each arrival, and a final cold reopen is checked. Retired epoch/wrong source-spawn intents are rejected before commands.

Scope remains the established isolated Main dispatch slice: launch callbacks and full Ready/Mount/rendered scenes are suppressed, while completed real-roster ownership and original native navigation are supplied by the fixture. No probe Move/Travel sender, fabricated geometry, visual acceptance or map518 opening is claimed. Credentials and synthetic saves stay private.

## Run

With existing shared lock, unchanged map guard and exclusive coordinated window:

`bash tests/WorldMapMainPortalDispatch/run.sh <fresh-ui-stage> <fresh-private-host-stage> <host-report.json> --bianjing-east-yanmen`

## Validation

Passed: 1371 client checks (including frame-dependent receive-owner polling), 125 Host checks, 139 authoritative State frames and 29 roster pages. Both builds reported zero warnings/errors; 272 current client files and 116 current Host files were checked against loaded PE/PDB.

Original 14:247 reached map86 arrival444, and original 86:406 returned to map14 arrival127. Final client position and cold WorldSave agree: map14, epoch4, revision6, X=87.87000274658203, Z=99.58000183105469. Source coordinates were not shortened or substituted. Original portal rows and navigation identities are in `host-report.json`; the retained population packed file is additionally SHA-checked in QA only. This does not introduce any runtime asset gate.

The unchanged guard exited 0 in 26.60 seconds without trigger; peak group RSS 795444 KiB, process RSS 631460 KiB. Map518’s unavailable configuration and exclusion from the fixture roster are checked. Earlier route modes were not rerun this slice. No production file changed; full Ready/Mount and visual acceptance remain outside this result.
