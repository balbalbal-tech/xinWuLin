# Godot map control to real original-portal Host TCP

Linear dependency: `0c360ef051bc1a7c39a02ff0b0849f8a8a2c2830` (real Host TCP reconnect regression). No production admission, speed, coordinates or map availability changes.

This isolated test compiles current `ConfiguredWorldMapView`, `WorldMapCatalog`, all `GameConnection` partials and their required source closure. PE/PDB and source hashes verify the loaded module. It separately rebuilds and verifies the current 116-file configured Host module using the established dependency pins.

A genuine Godot headless scene receives the real Host roster through actual `GameConnection`, builds its map catalog from those advertised portal rows, and receives native pointer events on the original map controls. The isolated driver deliberately wires the emitted portal intent to a Move request, waits for authoritative arrival after normal movement, then sends Travel on that same connection. It consumes and ACKs the complete new roster, then repeats the original reverse portal. Actual WorldSave is cold reopened after Host shutdown.

**Boundary:** this is the actual map View + actual transport + actual Host integration, with explicit test-driver routing. It does not invoke production Main's auto-walk callback, mount the rendered map scene, validate pixels, test TLS, or open map 518. The fixture does not replace Host navigation, fabricate destination admission, or preload the player at an entrance. Credentials remain in an uncommitted private stage and are never printed.

## Run

Under the unchanged shared runtime lock and map guard, after coordinated exclusive access:

`bash tests/WorldMapOriginalTravelGodot/run.sh <fresh-ui-stage> <fresh-private-host-stage> <host-report.json>`

The UI result is `<fresh-ui-stage>/PASS.json`. Keep the private endpoint/token and save out of Git. No global display or home-directory permissions are changed; only official process-scoped XDG paths are used.

## Result

Passed in the unchanged guard: 23.83 seconds, exit 0, no protection trigger; peak group RSS 613012 KiB and process RSS 457596 KiB. Both source builds reported zero warnings and errors.

- Current Godot View/transport closure: 23 source files verified against the loaded PE/PDB.
- Real Host configured closure: 116 current source files verified before startup.
- Client: 600 checks, including polling/live-generation checks; 71 State frames and 25 roster pages. Check count depends on observed frame timing, not a fixed performance claim.
- Host: 122 source/admission/cold-save checks.
- Native pointer selection of portal 8:234 and then 25:283 led to two authoritative transitions on one actual GameConnection. Final UI position and cold WorldSave both map 8, epoch 4, revision 6, exact source arrival X=67.41000366210938, Z=7.599999904632568.

Evidence is in `client-report.json`, `host-report.json`, the source pin receipts, `output.txt`, and `bounded-result.json`. No private endpoint credential or save is included. The boundary above remains: actual map controls and TCP transport passed, production Main auto-walk and visual rendering were not exercised.
