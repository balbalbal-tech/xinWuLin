# Refresh world-map route hints at tooltip lookup

The preceding first-entry distance feature used the coordinates present when the map list was built. Moving while keeping the window open left that hint stale. Route buttons now use Godot's supported `_GetTooltip(Vector2)` override to calculate read-only text from the current state when requested, instead of rebuilding the list or recomputing every route each movement update.

The callback is fenced by the existing view generation, map-row generation and exact catalog instance. Closed/rebuilt/filtered/replaced rows return only the original base label, not a stale route. Existing button styling, dimensions and click callback are preserved by the small `WorldMapRouteButton.Create` factory. Tooltip lookup never invokes Pressed, movement or portal events.

The isolated test compiles actual WorldMapRouteButton, WorldMapCatalog and WorldMapWindowState source against Godot 4.6.3. It calls the real Control.GetTooltip virtual path before/after same-map position changes, invalid coordinates, row replacement and close/reopen; verifies zero unsolicited button presses; and verifies the explicit existing Pressed callback still works. It does not compile the entire View/Main or claim rendered pixels. The production View's one button construction/callback wiring change is separately reviewed.

This changes no map data, navigation algorithm, server admission or defaults. Mobile 518 prison authority is still unknown and 518 remains disabled. The newly inspected original Arrest handlers 699–705 manipulate request/solo-PK state and do not establish map 518 prison entrance or exit permission; no rule was inferred from that name.

Branch is linear after 50f42c137; no Host/shared startup files are changed. Execution uses the established exclusive runtime lock and unchanged bounded guard with headless Godot only, without touching denied display configuration.

Result: 11 actual Godot checks passed; zero build warnings/errors; 8.78 seconds including package restore, no guard trigger or engine errors. No displayed-pixel validation.
