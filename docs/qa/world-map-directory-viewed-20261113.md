# NEW viewed-map directory label

`●` remains the player's current-map marker. `[正在查看]` identifies the selected detail row only while detail mode is active. The change is one FillMapList text expression plus a pure helper; state writes, row order, search/filtering, callbacks, disabled state, tooltips and permissions are unchanged. Published incoming pagination is retained.

Evidence: two exact 28-row controlled matrices, 13 intended Rows.Text differences, four exit-0 stages and empty compiler/run-error logs. A separate fixed80cbb known-Client API compilation passed with 12 existing informational diagnostics, zero warnings/errors and 2480 generated files. See tests/WorldMapDirectoryViewed.Checks for complete logs, assertions, source bindings and prepare-only recipe.

Controlled UI/lifecycle/rebuild objects are doubles, not a full View/native test. Actual visual wrapping/glyphs, pointer/keyboard behavior, scene/resource loading and Main/network are unverified. Generated bridge excerpts are compiler output, not loaded-MVID or raw PDB source-binding evidence.

Publication relationship is separate from compilation: 80cbb → de338110 NPC Model-only change plus tests → 24bd730a tests-only Stop35. Neither later commit modifies these map sources. This relationship does not turn the 80cbb compile into a 24bd runtime/whole-build claim. The old 4a58 viewed-label proposal was never executed.

Legacy audit: the existing incoming checker accepts the new View unchanged. IncomingPages recorded default remains readable; --repo remains an exact historical-source gate and rejects this changed View. CurrentUi's historical selector omitted public helpers already before this feature and does not discover the new public helper either. DirectoryEnter uses fixed absolute source pins/overrides. Neither native stage was run or repaired by this change.
