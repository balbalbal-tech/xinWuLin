# Reverse local waypoint reference order (NEW)

One production source: ConfiguredWorldMapView.LocalWaypoints.cs, before blob 7d03582d5e2a09ee03feafb677f770cc2580b734.

The existing local waypoint toolbar now offers Reverse order when at least two of its maximum eight points exist. The action reverses only the function-local draft list and calls the existing refresh, which retires old row callbacks and rebuilds row numbers and read-only markers. Copy all then uses the new order. Existing individual up/down controls remain.

This list is not a submitted or executing movement queue. Its consumers are local row actions, read-only marker rendering and a copied text snapshot; selecting a row only fills coordinates. Reversal does not change coordinate inputs, an accepted server request, or any movement/attack/transfer permission. It never sends a request, starts a return trip or proves reachability. Close/refresh/map/owner retirement retains existing draft-clearing semantics. Current owner/map/catalog/render and live-control guards remain; the new Disabled setter is followed by the existing refresh-revision check.

## Actual type compilation
WaypointReverseClient-A: 2026-11-15T07:34:27.130545+00:00, 61.753 seconds. Complete Client: 1676 C# / 1849 pinned inputs, based on the preceding published f7e72 graph with only this one source replacement. Compiler exit 0, zero warnings/errors, 12 existing CS9258 informational diagnostics. Inputs unchanged; compiler process group empty.

INPUTS SHA256: 7de9d23d7c42e1ae7513a18a34c01c47ac947c384cea69d32829f8ffc0dbfbb2

Output SHA256: f32f68d7742f68024bd50adc229ddbb5e6c8b5f0c05c044fbf4f3344fb2a7143. Output was not executed. Independent source review passed. Native toolbar wrapping, keyboard/mouse interaction and marker rendering were not exercised; compilation does not establish visual acceptance.
