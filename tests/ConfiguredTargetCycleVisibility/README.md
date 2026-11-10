# Isolated target-cycle visibility candidate

First guarded real-engine run passed14 geometry/visibility checks. No target-cycle input/selection is wired into the client.

Candidate.NewConfiguredWorldPresentation.TargetCycle.cs is an isolated candidate adapter, not a production-enabled Main feature. The project compiles it plus the existing complete All31 presentation partial and ActorView MobileTargetCycle, SourceMeshPicking and SkinnedPicking partials. Actual Godot Camera3D, Node3D, BoxMesh and MeshInstance3D are used in a tiny independent engine scene.

FixtureContext provides only actor registration, registry/row/health shapes and owner-current fixtures. It does not restore an authenticated owner or perform actual map admission. Admission/health-mutator methods that are not exercised throw instead of pretending to validate. Thus the test proves candidate geometry/pick routing with supplied life/context, not real ownership, server HP, ordinary Main or a delivered keyboard feature.

The candidate uses the existing actual mesh sample points, actual frustum/projection and actual TryPickAll31Monster. A closer source mesh, including a readonly object, may win that picker. No new physics collider or world-wall obstruction rule is claimed. Test cases cover visible/hidden/dead/foreign-life/foreign-id/outside-frustum/behind-camera/retired context/singular transform/readonly and closer-object blocking/queued deletion.

Hard target budget32MiB includes all source, .godot build/import output, cache, userdata, tmp and logs. Original120s/group1024MiB/process768MiB,2415919104B preflight/2281701376B stop and shared runtime.lock remain unchanged. No scene or test that previously hit a limit is used. No full Main/client, imported model assets or default key binding is enabled.

Actual first run:4.01s, group333944KiB/process181296KiB,7,614,464B cumulative output, exit0/no guard failure. Engine exited0 with explicit PASS14; timeout fallback was not the success signal. All10 source/scene pins matched after execution. Shared lock independently reacquired/released. Both raw engine/guard logs have byte-identical .log.txt copies.
