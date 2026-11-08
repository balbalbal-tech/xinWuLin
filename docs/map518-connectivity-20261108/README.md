# Tianlao 518: verified source-preserving navigation connectivity, not open

Depends on `f2db3d177ff887a81c554615bbdc4726357ebb8d` and its static-scene/source-recovery chain. This commit repairs an isolated NavigationMesh conversion and verifies paths. It does not install or admit a playable map, merge main, invent entry coordinates, or claim visual/client movement acceptance.

## Root causes and fixes

1. Native tiles contain partial shared edges.24 of332 source portal pairs were not complete shared edges in the first exported resource. Godot initially reached only77 of300 target polygon centers. `stitch_portals.py` splits the relevant boundary edges only at explicit original portal endpoints. Exact cross-polygon shared-edge adjacency must equal all332 native portal pairs, with neither missing nor additional connections.
2. Adjacent native tiles have float-coordinate seams. Canonical source portal endpoints reconcile only within1e-5 units;50 endpoint occurrences change, maximum displacement7.62939453125e-6. The largest original polygon area delta is1.567204890307039e-5. Every adjustment is recorded. No arbitrary off-mesh link or nearest-neighbor bridge is added; the engine connection margin stays0.001.
3. Those splits introduce collinear boundary vertices. Godot4.6.3 chooses closest start/end polygons using first-vertex Face3 fans; the intermediate mesh contained six zero-area faces. That mesh reached286 strict targets, but a funnel segment to polygon78 crossed5.068 units outside the original union. Rotating or ignoring the failure was not accepted. The final export uses an interior-center fan:1122 nondegenerate triangles,790 vertices,301 original polygon owners. It preserves every split boundary, winding and area. Triangle adjacency contracted by original owner must still exactly equal the332 source portal pairs. See the pinned official source excerpts in godot-query-evidence.md.
4. Godot region mesh publication is asynchronous independently of map iteration. The probe waits for both a region iteration and actual map ownership of the original starting QA point, bounded to120 physics frames. Immediate and map-only queries failed previously; their evidence remains separate.

## Strict actual results

- Four Python regressions pass, including deterministic source-graph-preserving export and positive/negative whole-segment clipping cases (a gap between valid endpoints must fail).
- Godot4.6.3 loads the final triangulated resource and queries the same301 original polygon centers. They are synthetic QA points only, not player spawn locations.
- All300 paths reach their requested original centers within the unchanged1e-4 endpoint tolerance.
- All16289 path segments are covered by the original convex-polygon union, using interval clipping over the entire segment, not endpoint sampling. Spatial tolerance is1e-5 for original float seams. Both endpoints retain original height. Every final endpoint belongs to the requested original polygon.
- All301 source polygons form one connected component. Original navigation height is0.009411288425326347. Coordinates remain Unity(x,y,z)→Godot(x,y,-z), matching the previously verified static scene transform.
- The default validator still rejects failed strict endpoint assertions. Its separately labeled `--regions-only` diagnostic mode never converts a failed exact-endpoint test into a strict pass. The final result used the default strict mode.

## Runtime and receipts

Original shared lock and unmodified guard:60seconds,2048MiB group,1024MiB process. Four other work routes yielded an exclusive window. Final engine execution:exit0,1.0second,150608KiB sampled peak. Final Python regressions/full path containment:exit0,9.27seconds,13784KiB peak. No guard triggered. Workspace XDG directories only; no /home permission changes. No processes remained and the window was released.

PASS.json and the two verified guard receipts are actual results. Full path arrays are compressed once; path-archives.json gives original-byte SHA256 and sizes. Prior failed stages remain clearly named, including the whole-path containment failure. The earlier non-triangulated resource in Map518NavigationResource is preserved as source evidence, not silently replaced.

## Entry and integration boundary

admission-snapshot.json records both current project registry/configured-world entries at f2db3d177:518 still has null entryX,entryZ,entryPolicy,navigationSha256 and SourceReferenceConversionFailed. This is a current project boundary, not proof that original entry data never existed. No verified original entry coordinate was recovered in this increment. Runtime profiles remain unchanged.

This proves isolated navigation reachability and containment for the tested original-center paths. It does not prove every possible path, source animated obstacles, collision, portal eligibility, server-authoritative movement, or screenshot alignment. Formal client integration and a sourced entry remain separate work;518 is still not open.

## Reproduce

1. Run `python3 tests/Map518NavigationConnectivity/stitch_portals.py --out tests/Map518NavigationConnectivity/resources` and unittest discovery in that directory.
2. Copy its `.tres`, `probe.gd`, the original Map518NavigationResource/resources/navigation.manifest.json and Map518EngineResources/engine/project.godot into a fresh isolated stage. Set process-local workspace XDG paths.
3. In a coordinated exclusive window, use the verified shared lock and original guard to run the pinned Godot `--headless --path <stage> --script res://probe.gd`.
4. Under the same protection run `python3 tests/Map518NavigationConnectivity/validate_paths.py <stage>/paths.json` without diagnostic flags. Any engine, endpoint or segment-containment failure is a failure; do not widen margins to obtain a pass.
