# Independent actual Host-session boundary supplement

18/18 PASS, build 0 warnings/errors. References the actual compiled Host/Shared/Core/Store assemblies pinned in `source-and-dll-pins.json`; it does not replace the Host session classes with mocks. Existing workspace resource paths and compiled DLLs are prerequisites, so this supplement is not a standalone deployment. The separate frozen30-file combined aggregate review is independently rebuildable in isolation.

## Exercised

Fresh combined save, actual1201 Host NPC Accept/page-nonce/Submit flow, actual1202 sourceNPC13420 provenance, wrong/cancel/replaced/stale-world capabilities, current roster dead/generation/role/raw-hash/spawn/prototype rejection, actual native geometry and12 hits/3kills, Ready without reward, read-only progress, faulted submission cleanup and published reward recovery.

The review identified `Invalidate()` calling the fault-latched store's cancellation method from an IOException handler, throwing again before the intended Unknown response. Integrator fixed local lease cleanup, bounded store cancellation and no-read Unknown projection. The independent executable injects a real AfterCommitPublish IOException into the actual store via its existing private fault-injector field (reflection; no production edit), then invokes actual1202 Handle. It now returns `CommitOutcomeUnknown`, no outward reward receipt, and cleanup does not throw. Reopening the actual save proves exactly270 total XP / Completed /3kills. Subsequent Progress is historical Snapshot, not a second reward or write.

## Boundaries

The fixture assigns trusted server poses directly at valid source locations; this does not prove travel or movement admission over TCP. Native geometry is real for the attacks. No engine, GPU or Windows execution; no TCP claim from this executable. Current native source catalog errors may close the session instead of producing a formatted rejection; they are fail-closed. Host source review confirms frozen profile selection, map1-only combat, saved core generation/HP projected into current roster, and no secondary population lifecycle producer.

## Reproduce in the reviewed cloud workspace

With .NET8 environment loaded:

```sh
dotnet build Review.csproj --configfile NuGet.Config --nologo -m:1 --disable-build-servers -p:UseSharedCompilation=false
dotnet bin/Debug/net8.0/Review.dll /workspace/scratch/82170c2f696a /tmp/new-unique-host-review-fixture
```

The fixture output directory must be fresh. Token and nonce contents are not included in test output or this package. Do not publish fixture save directories.
