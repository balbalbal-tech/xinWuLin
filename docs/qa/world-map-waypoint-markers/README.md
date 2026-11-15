# NEW local waypoint image annotations

The existing at-most-eight local waypoint draft now draws numbered read-only image annotations. The existing WorldMapCoordinateInspect.TryLocate projection is reused; no new resource, coordinate calibration, route or reachability rule is introduced. All annotation controls ignore mouse input and have no action handlers. There are no connecting lines or automatic movement requests.

A dedicated layer belongs to the actual map-image canvas shared by the existing preview and image. It checks the current map, owner, catalog, view generation, projection, image size and original holder references. Updates remove only this layer's children; window teardown retires the entire holder. Point anchors retain projected coordinates; only number captions are inset at edges. Coincident numbers can overlap and small anchors can extend across the image boundary. These are display limitations, not evidence of missing points or walkability.

Scope: LocalWaypoints.cs based on the individual-deletion version d9618ea30fc96cc7627a8ba2babc735ed40180b0, plus the new WaypointMarkers partial. The independently developed journal search is not part of this publication.

Verification: independent source review and actual combined Client type compilation passed on 2026-11-15 at 02:49:24 UTC in 61.298 seconds: exit 0, no warnings/errors and 12 existing CS9258 informational diagnostics. The graph contained 1,655 C# inputs / 1,826 pinned inputs, including journal-search and these two annotation sources. Both source hashes were checked against the actual response file and input manifest. The actual compiled holder source places image and preview at the same canvas origin with the same image size. Inputs remained unchanged and no compiler process remained.

Input manifest SHA-256: 4861bd081c3456d21c56930a460e46b9413f19dcfb1d42fbb3f7db5c9abe7353. Output DLL SHA-256: 9febc4695909b34b5371cd1e8b1a5d89e023bcb1ea51a41da016f95c14547f90. No generated artifact was executed. This is combined type evidence, not visual acceptance: native annotation alignment, overlap, clipping, pointer passthrough and real walking remain untested.
