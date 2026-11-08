# Current map View native component verification

This closes the explicit UI-validation gap in a8bec9e89 / 45c118211. The isolated project recompiles **21 current source files**, including every ConfiguredWorldMapView partial, the actual catalog/search/zoom helpers and original UI-resource helpers. Portable-PDB source checksums, PE/PDB pairing, loaded module MVID and View/catalog assembly ownership are asserted. No Main source is included or Main instance invoked. This is not a whole Client or Host build. The established source-overlay project/reference set and compiler configuration are reused unchanged; its existing duplicate-type warning suppression is paired with explicit current-module ownership checks, not a claim that old dependency DLLs contain new UI APIs.

The probe opens a real ConfiguredWorldMapView with the existing original map art/icons/font in a headless Godot tree. It tests actual map-button filtering for a prototype query, pointer clicks on the new proximity-sort button, stable row order during movement, explicit re-sort at the latest position, blocked portal controls, retired callbacks during the same event before deferred deletion, and pointer-driven emission of the original portal identity/epoch. Reopening resets the sort and a map/owner transition retires the view.

The source catalog is an explicit test fixture for existing map IDs 25 and 8, not invented original portal data or a server session. The callback is observed, not dispatched to a game server. Headless control/geometry validation is not pixel or full-player-session acceptance. Map 518 remains disabled and unknown prison qualifications/direction are untouched.

Run tests/WorldMapCurrentUi/run.sh with a fresh stage under the original exclusive runtime.lock and 60s / 2048 MiB aggregate / 1024 MiB process guard. No display permissions or guard parameters are changed. Preparation copies owned assets and the established dependency assemblies; it does not execute original source or copy any player account/save data.


## Result and first fixture failure

The first attempted harness reused a 253-file Main component closure. It built, but its PDB lookup failed because Godot's in-memory Assembly.Location is empty; no UI ran. Static review also caught that this old closure does not contain the View source. It was not accepted as current-UI evidence. The final test explicitly builds the 21-file current View closure and reads the known compiled PE/PDB paths with pairing checks. The initial log is retained to avoid conflating that build with the successful UI run.

Final: **42 checks passed**, zero build warnings/errors, actual headless Godot pointer events, 6.28 seconds under the unchanged guard, no protection trigger. Peak aggregate RSS 439,640 KiB. The current-view module, source checksums, assets and dependency hashes are recorded in receipt.json. No engine errors or leak warnings appeared. This verifies a fixture-driven UI callback, not server travel or pixels.
