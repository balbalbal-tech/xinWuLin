# NEW copy all local waypoints

A Copy all waypoints button explicitly writes the current map ID and numbered X/Z list to the system clipboard. It is disabled with no points. The click handler requires the current owner/map/catalog/view and live controls, captures a bounded snapshot of the at-most-eight points, formats invariant numbers, and rechecks the row generation before writing. Unsupported clipboard environments are reported without writing.

This is a single user-initiated write, with no clipboard readback, persistence, navigation, transfer or automatic execution. The notice says a copy was requested, not that OS contents were verified. Coordinates are local draft references, not proof of reachability. Published per-point deletion and image annotations remain intact.

Scope: LocalWaypoints.cs only, based on marker version 72a909d352261667631f0c7f4d552c264b23b938. No held input or other pending change is included.

Verification: independent source review passed; shared actual Client type compilation passed on 2026-11-15 at 03:00:13 UTC in 65.441 seconds: exit 0, no warnings/errors, 12 existing CS9258 informational diagnostics. The graph contained 1,655 C# inputs / 1,826 pinned inputs, combining the published journal-search/waypoint-marker baseline, independent crafting-count keys and this copy-all source. The actual response file and input manifest contain source SHA-256 de412791198bdd42e8c7d6ed991d2df3cecf90e45abf534403ea2fd1fd8d8da1. Inputs remained unchanged and no compiler process remained. This publication contains no crafting-count source.

Input manifest SHA-256: e1f4ae8e0705af95520a302ed1c10bd5a9e348342f14ed032973d2f5791a115b. Output DLL SHA-256: 12879ad75823a725e42318c134abc5f2a9c85ecae6f8de0acd6c2e2b16b12426. Combined compilation is type evidence, not native clipboard acceptance. Native clipboard, layout and input behavior have not been exercised. No generated artifact or gameplay was run for this change.
