# Lazy world-map route tooltip: controlled regression

Fixed source: `f28e203f0664256620ee78a577d3f13ee49a5d49`, including the published
viewed-map label and incoming pagination. This package changes no production code.

The new test calls the real WorldMapRouteButton._GetTooltip and the actual
FillMapList-created closure, instead of inspecting only static TooltipText.
The two recorded stages exited 0 in 1.639 seconds total, with closed process groups.
The complete 23-row JSON oracle matched; compilation stdout/stderr and runtime
stderr were empty.

The same retained remote-map button uses changed live coordinates for first-entry
selection/distance. Replaced rows, generations, catalog, owner and closed/reopened
windows fall back to static text. When the old target becomes current, the old
closure is retired by the normal generation change; the new current row has no
route callback, and the direct same-map Catalog description is empty. Every lookup
preserves selected map, owner, query, row order and recorded state.

These are controlled managed tests, not engine hover events. Godot controls,
BuildWindow and lifecycle wrappers are doubles. The real WindowState transitions
are used, without adding a stronger tooltip fence. Normal catalog/owner changes
also change generation, so individual short-circuit branches are not isolated.
Native scheduling/disposal, visual layout, full View/Main and travel admission
remain outside this evidence. No new API or native run is claimed.

See `tests/WorldMapLazyRouteTooltip.Checks/README.md` for the exact source binding,
byte-exact logs, full oracle, read-only validator and unexecuted prepare-only recipe.
