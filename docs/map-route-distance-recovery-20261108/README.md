# Stable first-entry distance in map route previews

Independent branch based on bf11491a2. This changes only the optional first-entry straight-line tie-break of equal-hop, equal-unknown-link route previews. It shares the already-used scaled hypotenuse calculation from nearby-portal display ordering.

## Defect and scope

The catalog accepts finite double coordinates. Previously the route preview squared coordinate deltas directly: at scale1e200 distinct finite distances overflowed to the same infinity sentinel; at scale1e-200 they underflowed to zero. The stable spawn order could then select the farther first portal. Nearby-portal ordering already avoided these intermediate arithmetic failures, so the two views disagreed. These are numeric boundary cases; no current ordinary map-coordinate failure is claimed.

The helper now computes a scaled hypotenuse for both call sites. Invalid/missing origins retain the original stable route order. Hop count and unknown-link priority, first-leg availability, allowed-map filtering, immutable row identity, and all movement/navigation/admission behavior remain unchanged. True nonrepresentable distances remain tied at infinity, with stable ordering; no arbitrary-precision distance claim is made.

## Regression evidence

The actual production source is compiled into focused pure tests, without a Godot engine or network Host. Eight additional checks cover extreme large/small finite distances, agreement with nearby display ordering, and unchanged default ordering without an origin. Existing tests cover admission filtering, hop/unknown priorities, deterministic ties, merged routes and invalid origins.

Before the fix, the new regression fails at check28 (first overflow case); the unchanged guard records exit134, no guard trigger, 3.26 seconds. This is an intentional assertion failure, not a compiler or resource failure.

Validation uses the original shared runtime lock and unchanged 60-second / 2048 MiB group / 1024 MiB process guard. No four-leg travel candidate, old exact-ID full-build candidate, private credentials or synthetic save is included. This focused test does not claim a full client build, rendered UI or Windows acceptance.

After the fix: route-first-entry suite PASS35, nearby-portal suite PASS20. Guard exit0, no trigger, 6.02 seconds, peak group317432 KiB and process168140 KiB. No warnings/errors were printed. Source diff and whitespace checks passed.

## Later main integration

On main19025a0de, this published tip merged without conflict. The actual merged catalog and original FirstEntry35/Nearby20 suites passed again under the current integration guard (120s/group1024MiB/process768MiB), shared lock and unchanged disk thresholds. Result6.02s,316148KiB group/171688KiB process, stage778240B. This is new source-linked managed-component evidence only, not a new Godot/Main/Host run. The map branch's current destination-summary, row identities and travel admission remain intact. See main-integration.json; original pre-fix failure and historical guard records are unchanged.
