# Same-map saved-note fill (NEW convenience)

Saved-note “查看并填草稿” now fills the current detail map’s coordinate inputs without selecting/rebuilding that same map, preserving local waypoints. Cross-map viewing retains the existing rebuild behavior and explicitly warns that local waypoints clear. Failed same-map filling does not fall back to rebuilding. No automatic locating, centering, walking, teleporting or network request is added; confirmed coordinate markers remain unchanged.

The dedicated note callback checks current input generation, catalog/owner/map, draft identity and saved-note reference membership before and after text setters. Before clearing the new callback, the build checks its generation, preventing an old build entry from clearing a newer callback. Publishing the callback also checks the current inputs/draft so an older reentrant build cannot replace a newer callback. Existing copy/rename/delete controls remain.

## Verification

Independent narrow source review passed. MapSameMapFinal-A compiled the complete Client graph of 1,677 C# sources and 1,850 pinned inputs on 2026-11-15 at 08:23:35.873911 UTC, taking 57.699 seconds. Compiler and wrapper exited 0: zero warnings/errors, 12 existing CS9258 informational messages, empty stderr, unchanged inputs and no remaining compiler process-group members. The graph combined these two map sources with the separate NPC progress-guide source; that guide is not included in this package.

Input manifest SHA-256: 36b5a5cf77149164016e6f43d52ef0356bf53ea673fabc66a03974d71f9b0258.
Client DLL SHA-256: 55857d353ab8f236e9d1f68bee4a571ed948e27a3b19237b9dfbc44da06144e8.

The compiled output was not executed. Native layout, focus, synchronous Godot signal ordering, actual waypoint preservation during interaction and cross-map behavior remain untested in the running UI. This is a local convenience change, not original-game equivalence or movement authorization.

This final compilation includes the one-line entry guard added after the earlier compilation. The earlier result only covered the previous source; it was not relabeled as a result for this revision. The limited guards do not establish reentrancy safety for the entire pre-existing build method.
