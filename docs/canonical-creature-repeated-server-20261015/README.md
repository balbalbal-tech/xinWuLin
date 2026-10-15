# Ordinary Creature plus repeated Hero movement: server delta

## Scope and status

Exact opt-in contract: `new-mobile-ordinary-creature-repeated-v1`. Three server production files change: audience/capability gates, exact launch/save-marker mapping, and the startup capability message. The old static `new-mobile-ordinary-creature-v1` stays static. Old repeated-only behavior remains available. The new profile requires its own fresh save directory and rejects existing static/idle/other-profile markers and records; there is no MetricV1-to-Repeated conversion.

This small candidate extends the separately frozen canonical75 union. That earlier package is still unpublished, and this tree is not a fresh official main checkout. Publication approval is blocked separately; this seal is only a private reviewed candidate. It does not authorize Git. BUILD_INPUTS lists463 inputs:454 identical to the original460,6 changed and3 added. NuGet.Config is the74-byte historical offline validation configuration, not a repository file. Client2 source dependencies and the prior75 are explicitly pinned in COMBINED_INPUTS.

The runtime uses the existing MetricRepeatedV1 authority, five-slot FIFO, SaveMetric,56/57 speed negotiation,47 path and49 local stop. No algorithm, wire field, ACK, clock mapping, combat, neighbor AOI or Player capacity was added. Capacity remains one selected Hero. The ordinary Creature uses the identical process-owned canonical state/config and remains stationary; its state is not a persistent NPC save. Unknown receiver discovery and83 retirement are unchanged. HP transactions do not create82/84/85 refreshes.

## Launch and native prerequisites

After applying the earlier canonical75 and both later movement overlays, build the normal Host and paired client. Use a new absolute save directory. The supported entry is the direct Host executable; existing Windows launcher profile allowlists were not expanded.

Linux execution in this environment used the verified native bridge directory through `LD_LIBRARY_PATH=/tmp/jianxia-runtime-dependencies-20261014/native-build`. For another machine, prepend its verified directory containing the matching `libbusiness_lua.so` and dependent native libraries to LD_LIBRARY_PATH before launching. The managed Host calls the Lua bridge before listening; these DLL imports are not optional. There is no invented native-path CLI option.

On Windows, this is a source/script-derived prerequisite, not a Windows test result: use matching x64 .NET/Python and x64 business_lua.dll; run `python <repo>/tools/modern_lua_business/probe_native.py --library <verified-native-directory>/business_lua.dll`, copy the verified bridge beside the Host DLL you will run, and include its dependency directories in PATH. The existing probe checks architecture/exports and required Lua/4api versions. Use only the verified project native build/dependencies.

```text
dotnet <repo>/server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll --mobile-bootstrap-profile new-mobile-ordinary-creature-repeated-v1 --mobile-bootstrap-projection <repo>/docs/mobile-bootstrap-godot/godot-static-projection.json --business-data <repo>/server-business/ModernLua/data/npc-learning --maps <verified>/maps_s.pak --data-dir <absolute-new-ordinary-repeated-save> --adventure-navigation <repo>/server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz --port 9001
<Godot-mono-4.6.3> --path <repo>/client res://Business/Business.tscn -- --business-world-profile mobile-decompressed-bootstrap-v1 --mobile-ordinary-creature-v1 --mobile-repeated-v1 --business-port 9001
```

Register/login, create the offered male1011, select, and enter through actual geometry Ready. Click clear walkable terrain for a bounded repeated path; Space stops. Existing limits remain: speed4, clear planar segments<=256, finite source maintenance domain, no automatic prediction correction, no NPC HP bar. Normal UI launch was exercised by a Godot test calling existing authentication/create/select and input-handler methods; OS window-event routing/manual mouse input was not tested.

## Sampling and transaction boundary

The same Host gate protects Ready/input/accepted visits. Ready sends42/Hero82/56 before a later accepted sample can enqueue NPC82. The client can accept ordinary82 before movement negotiation completes; discovery does not require57. Creature ordinal0 and admitted Player ordinal1 retain the existing alternating sampler cursor. An eligible subject sample occurs before that subject's update; Player ContinueMetric still runs on every accepted visit. NPC82 does not consume Hero commands. No Ready enumeration or cursor reset was introduced.

The reused walk callback is0x5bcb1e and finite heartbeat return is0x5aaec4. The existing SaveMetric/publication ordering is unchanged. NPC82 can precede the Hero update/save within a visit, so those actions are not a single atomic transaction or delivery acknowledgment. Existing selection/lease/ticket writer gates remain responsible for stale writes. Stop/reselection retires the old Hero movement scope while the Host-owned Creature creation/age/HP survives;83 removes only the Creature.

## Execution evidence

- New actual TCP Host/facade suite:90 checks Debug and90 Release on the final v2 test source. Historical v1 Debug90 also passed. The v2 two-line test tightening compares the initial canonical authority rather than a float wire coordinate. Production bytes did not change.
- The suite verifies exact marker/auth isolation, pre-Ready inactivity,42/82/56/57/47, NPC-before-same-visit-Player-update ordering, path replacement, FIFO49 before later47, no fabricated owner47/48/49/54/64, duplicate45, stale lease refusal, durable Hero reselect, NPC identity/age/health retention, and83 while Hero remains movable. It uses an inert TestClock and controlled production Poll/Breathe, not a real timer or renderer.
- Minimal old-profile regressions: static canonical Debug187 across8 groups, including real PeriodicTimer age refusal and old47/49/57 rejection; repeated-only Debug70. All final builds had zero warnings/errors. EngineHost Debug compiled successfully. Sessions95643 and63212 exited0 and the SDK was released.
- Paired actual Host+Godot:19 checks, both processes exit0, zero ERROR/WARNING resources, normal UI authentication/create/select and automatic geometry45, no authentication-state injection. Input-handler click advances server authority and the actual Hero Actor independently while the NPC Actor/creation/position remain stable. Space followed by capture observes stopped authority/empty queue. This observation is not a unique49-consumption counter; the explicit controlled TCP FIFO assertions provide the separate49 ordering evidence.
- Actual X observations: authority75.316 ->75.53822222222213 ->stopped75.76044444444426; prediction75.636. No equality/convergence is asserted. Reselect reads the pre-leave committed authority and creates fresh movement ownership. Same NPC creation has age6068 ->8899; HP100/100 ->0/120 appears only on fresh discovery, with actual dead Actor and83 removal. Weapons are raw supported fields, not a rendered equipment claim.
- Final physical proof:93 distinct PE/PDB bindings and132 byte-identical copies,225 physical pairs,664 physical source documents. The historical first-v1 test pair is separately pinned. No new mutation campaign was needed for these gates; no old negative result is relabeled as a new run.

The EngineHost optional fourth argument `--ordinary-repeated` is test-only; default remains static. Its local stdin readback captures canonical Hero/lease/queue/state under the Host gate. It adds no game command, network authorization bypass, forced tick, or position write. Test-only health/retire operations remain the prior controlled local interface. BusinessEntry's corrected capability message was source-reviewed for both repeated enums; this batch did not rerun production CLI smoke.

## Frozen evidence

SOURCE_PINS contains7 server-owned source files:3 production,3 new console-test files and1 existing EngineHost test change. Unchanged dependencies are not republished. SOURCE_DIFF binds all4 existing preimages. PDB_BINDINGS plus BUILD_INPUTS bind executable source identity; retained physical binaries remain outside the small publication payload. TEST_RESULTS and EXECUTION_LOGS keep actual counts, scope and terminal records. STATIC_REVIEW is the earlier source/API review; final independent review is separate and must not be inferred solely from this document.
