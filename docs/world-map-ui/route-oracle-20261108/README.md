# Independent exhaustive oracle for small directed map-route graphs

This adds regression coverage only, based directly on main b40e2c87871573553ad2340f415fc12a3b67d7a2. No production code, data, policy or UI is changed. The existing NEW directory planner minimizes portal hops, then unverified future legs. It is not original pathfinding, navigation, eligibility, automatic travel or a promise that a future link works.

## Independent expected result

The fixture links the actual production WorldMapCatalog.cs. Its oracle recursively enumerates every simple directed path and chooses the minimum (hop count, unknown count). It does not call the production planner to compute expectations and does not reuse its adjacency index, priority queue, best-map cache or predecessor reconstruction. With positive hop costs, a minimum-hop route cannot require a repeated map, so simple-path enumeration is complete within each tested graph.

Each of the six non-self directed edges between three maps independently has four states: absent, known blocked, known available, or unknown future. All 4^6 = 4096 graphs are enumerated. Each graph checks all eight allowed-map subsets and all nine source/destination pairs, including same-map and excluded endpoints. This exercises cycles, disconnected graphs, directionality, allowlists, current first-leg observation, and unknown future-link costs. Known blocked edges are not traversable; unknown entries cannot be a first leg.

Every returned path is checked for lexicographic optimality, original row identity, correct contiguous directed chain, allowed maps, no cycles, known-blocked exclusion, destination and available first leg. Sampled graphs additionally compare repeated queries and reversed input ordering by reference identity. A separate parallel-edge case checks ordinal key tie-breaking when one NPC spawn has multiple identical-cost rows. Unknown endpoint IDs are rejected. Catalog rows remain unchanged.

## Actual result and limits

478,239 assertions passed across 294,913 oracle comparisons. The single executed build/run printed no warnings or errors. The original shared runtime lock and unchanged tests/qa/active-click-current/run_bounded.py used 60 seconds, 2048 MiB group and 1024 MiB process RSS with the original GC cap. Exit 0 in 3.51 seconds; peak aggregate RSS 304,420 KiB and process RSS 163,756 KiB, no guard trigger. Raw output and guard result are retained beside this note.

No production defect was found in this bounded model, so none was invented or patched. This does not exhaust all larger graphs, test first-entry-distance overloads from other branches, or establish navigation, Host/TCP, persistence, full Client/Godot or visual acceptance. There is no new gameplay. It neither reruns the blocked exact-ID build nor imports the cumulative 518 branch. The denied b704b6387 is not an ancestor.

Reproduce inside the existing shared lock and unchanged 60s/2048MiB/1024MiB guard:

    dotnet run --project tests/WorldMapRouteOracle/WorldMapRouteOracle.csproj --disable-build-servers -v:minimal

Duplicate screening inspected 82 map-related remote-tracking branches and 27 distinct route/portal test source blobs; no independent exhaustive route oracle was present. This is a new regression, not a republished route implementation.
