# NEW incoming portal reference pagination, 2026-11-13

The detail view can now read every catalog incoming connection in pages of at most four. The old `Describe` still truncates at four and its original 29 assertions remain unchanged. The page text distinguishes reference location from permission; unknown/blocked entries keep their original labels. Buttons only update the reference label and previous/next availability. They do not select a map, move, request travel, retry or grant permission.

Callbacks are bound to generation, catalog, selected map, epoch, current content and control ancestry. Closed/rebuilt/replaced/hidden/retired controls reject stale callbacks. In six controlled queued cases the objects remain valid and inside the tree but are explicitly rejected through `IsQueuedForDeletion`. Artificial fixture emissions do not establish that Godot emits an actual late signal.

## Evidence
See [recorded tests](../../tests/WorldMapIncomingPages.Checks/README.md):
- 29 original assertions + 16 pure results, then 33 controlled results; four managed stages exit 0 in 3.020 s.
- Separate fixed 4a58 known-Client API compilation of only pagination's three-source overlay: 38.110 s whole, 37.811 s compiler; 1536 + 1 sources, 167 references, 12 informational diagnostics, zero warnings/errors, 2480 generated files.
- Complete actual matrices and ten logs are included. API diagnostic source paths are projected to repository-relative paths; raw log identities are retained. DLL/PDB identities are historical and their binaries are not included.

The new partial/helper/catalog are real source; UI and lifecycle in the controlled fixture are doubles. Full View and Main were compiled but never executed. Actual device layout, glyphs, scrolling/touch target sizing, native lifecycle, resources and server routing remain outside this evidence. The portable recipe is prepare-only and was not run. This is a NEW local reference feature, not completion of the original cart-driver/scripts or full-map acceptance.
