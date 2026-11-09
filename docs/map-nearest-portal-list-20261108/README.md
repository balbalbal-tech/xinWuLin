# Explicit nearby portal ordering in the current map

The current-map detail now offers “按当前位置就近排列入口” when it contains multiple portal rows. A click takes the current finite X/Z and owner epoch, retires the old view callbacks, and rebuilds the list sorted by straight-line distance. The snapshot remains stable while the player moves; another click refreshes it. Opening the map again resets the sort. A stored origin is ignored on a different map or owner epoch.

This is a NEW presentation convenience over existing supplied portal records, not original pathfinding. Blocked entrances remain present and disabled. Catalog order, default route choice, underlying source row identity and existing server-side travel validation do not change. No click on this sort button requests movement or travel. The label tooltip explains that direct distance is neither walking distance nor reachability. No map catalog/availability or 518 eligibility changes.

WorldMapCatalog.PortalsNear uses a scaled hypotenuse to avoid squaring large finite coordinates, stable ordering for ties, and original catalog ordering for missing/nonfinite coordinates. Returned lists retain original records and are read-only. The current-map control checks view generation at activation and retains the normal portal callbacks/gates.

The lightweight regression compiles the actual catalog source and checks sorting, stable ties, blocked/remote entries, identity preservation, invalid inputs, large-coordinate arithmetic and unchanged route/admission behavior. The existing first-entry route suite is rerun. This is not a whole Client build or a rendered/mouse-tested UI; the view wiring is reviewed source, not a newly compiled full View. No display configuration is touched.

This branch follows a8bec9e89 and edits WorldMapCatalog.cs / ConfiguredWorldMapView.cs; independent changes to these files require integration review. No unrelated branch is merged. Older precompiled client modules must not be represented as matching these edited files.

Validation: 20 new actual-catalog checks and 27 existing route checks passed; both builds zero warnings/errors. Original 60s / 2048 MiB aggregate / 1024 MiB process guard completed in 6.27 seconds, no trigger, peak aggregate RSS 316,016 KiB. See output.txt and bounded-result.json. The UI wiring limitation above remains explicit.
