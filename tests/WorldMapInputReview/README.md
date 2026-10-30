# Original-world-map adapter input regression

This developer-only Godot regression exercises the existing production `ConfiguredWorldMapView`. It uses unmodified original world art, title art, Quanzhou local map and icon atlases. The window is the current Godot adapter using original prefab coordinates, not an executed Unity prefab or original client. Its small read-only catalog and portal availability are controlled fixture inputs; no Host/TCP or teleport is run.

The preserved original-product run reproduces a stale-list callback: after a search replaces the map rows, a queued Pressed callback retained from a removed row still opens that filtered-out map. The one-file fix adds a row-list generation, without retiring the other controls in the same window. Map admission, portal identity/epoch validation, server navigation and normal launcher behavior do not change.

The regression checks original source-image dimensions, current-map list/flag, filtering, the removed-row callback, genuine pointer selection of the current map and available portal, disabled remote/unavailable portals, stale closed-window portal callbacks, release of the full-screen input blocker, map-epoch closure, new current-map highlight and Escape. The removed-row and closed-window callbacks are explicitly dispatched before deferred node disposal to model queued GUI callbacks; ordinary selections use Godot pointer input.

## Preparation

Use Godot 4.6.3 Mono and .NET 8; first build the current production Client. The project defaults to `client/.godot/mono/temp/bin/Debug` relative to the repository root, with `ClientAssemblyDirectory` override for an independently prepared build. Copy these files independently into this test's corresponding `assets/` paths:

- client/assets/fonts/simhei.ttf
- client/assets/ui/source_icons.png
- client/assets/ui/source/UI_Icon_0329f7e3ca.png
- client/assets/ui/source/worldmap/world.png
- client/assets/ui/source/worldmap/form_tbg2.png
- client/assets/ui/source/worldmap/local/25.png

The original world PNG is788x588 pixels; the adapter uses the original2600x1950 reference canvas for the authored region coordinates. Do not replace either with invented artwork or map positions.

Build the harness, then run Godot headless at this test directory. Serialize with the shared project QA runtime lock and bound each invocation to120seconds and2GiB group/1.5GiB process RSS. Normal gameplay still uses only `server.bat`/`client.bat`.

This is a native adapter/state/input test, not Windows GPU visual acceptance, full Main integration, proof of all-map assets, or an executed server portal transfer.

## Recorded validation

Final full Client rebuild102.73s0W0E, harness3.01s0W0E, native17checks1.50s/exit0 with no ERROR or WARNING lines. The native harness DLL matches the final full build. Source comparison against the prior generic-NPC full build differs only in `ConfiguredWorldMapView.cs`. The old implementation fails the retained queued-row callback assertion; all normal map-selection and portal admission behavior remains unchanged.
