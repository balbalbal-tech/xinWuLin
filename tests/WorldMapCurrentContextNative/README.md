# Current-map view context candidate, not executed

NEW explicit `返回本图视图` entry keeps one window-local current-map view bookmark after inspecting another map or overview. Existing `当前位置` and `定位自己` stay unchanged. No original history feature is claimed: original RoleMapForm.cs lines 365–390 center current-map loading, not cross-map history.

Candidate only: production untouched. Query is captured from the live LineEdit, kind/page/zoom and normalized viewport center are values only. Exact catalog reference, map and owner are required; close/open, owner/map/catalog/scope change retire the bookmark. Filter members are recalculated and page is clamped before rebuild. No entity/portal callbacks, outline, permission, coordinate drafts, or walk request is stored or replayed. Current generation and exact scroll identity fence deferred restoration. Narrow layout adds its own flow row instead of crowding the existing title buttons.

Prepared native matrix: 1920 and 560 width, roundtrip + latest text/page clamp + catalog retirement + owner retirement + scope retirement + close retirement. State setup uses explicit reflection, not claimed as directory keyboard coverage. Restoration and old current-position buttons use actual engine mouse events and visible geometry checks. Retired button callback injection only checks generation fencing. Three gameplay event channels must remain zero. Assertions include exact restored current rows, zoom, query, viewport center and no entity highlight. PE/PDB paired and all 35 source hashes verified. Not full Main, OS input, online server or screenshot acceptance.

One new target budget requested: 60s, process512MiB, group768MiB, cumulative32MiB including any retained failures; preflight2304MiB and stop2176MiB preserve2GiB. Runtime is not launched until coordinator grants exclusive lock window.

Execution update: first-01 passed151, requests0. See docs/world-map-ui/current-map-view-context-20261110/RESULTS.md. Original preparation and compile pins retained.
