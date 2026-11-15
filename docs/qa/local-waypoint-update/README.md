# Update one local waypoint (NEW)

Each current waypoint row has an explicit “更新坐标” button. It replaces that point with the current X/Z input after the existing finite-number and same-map bounds validation. The point retains its list position; numbering, markers and copied order refresh together. Invalid input leaves the old point unchanged. This local list is not a submitted movement queue: no walking, automatic return, teleport, request, persistent save or reachability claim is added.

Current owner/map/catalog/render and row generation, sender and exact point-reference guards apply. Replacement uses a new point object and Refresh retires old row callbacks before rebuilding. Independent source review passed; it does not establish all UI callback behavior at runtime.

## Verification

WaypointDownClient-A compiled 1,677 C# sources with 1,850 pinned inputs on 2026-11-15 at 08:28:23.575536 UTC, taking 61.483 seconds. Compiler and wrapper exited 0 with zero warnings/errors, 12 existing CS9258 informational messages, empty stderr, unchanged inputs and an empty remaining process group. This joint graph includes the separate two-source journal search-to-row focus change, not included in this package.

Input manifest SHA-256: ab2c71b3ea1eab2a0dc047320ba4031ef89fda05f4061f932de092b67ca73257.
Client DLL SHA-256: e081dcd7e07fbf6baffac2f2f72603604aa1c4f9a0fb38eef0efe176df69bccc.

The output was never executed. Native row layout, input/focus behavior, marker redraw and actual map interaction remain untested. No application, engine or resource-loading test was run.
