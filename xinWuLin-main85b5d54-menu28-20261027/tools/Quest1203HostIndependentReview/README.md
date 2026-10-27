# Independent actual1203 Host glue and client-state supplement

Actual Host/Disk/NativeGeometry17 checks PASS, plus independent Shared/authority binary codec comparison for65536 operation/action byte pairs and10000 deterministic random/length payloads. Actual client presentation-state20 tests PASS. Builds0 warnings/errors. Nine production store/authority files are independently proven to change only the old/new namespace; this is not based on the authors' report.

The Host fixture runs genuine1201 NPC/source-page nonce flow, Core12 hits/3deaths,1202 opaque submission200, then actual1203 Host wrapper Accept/Explore/Submit. A real disk AfterCommitPublish failure exposes no650 receipt; reopening retains exactly920 with no new historicalRead receipt. Native source locations/geometry are real; server poses are directly assigned by the fixture, not mouse movement.

## Fixed review findings

The first actual Host run was13/14: controlled roster-provider mutation on the third read changed13420 generation after authority had returned, and the old wrapper still published Accepted with the changed SourceNpc. This is a defensive/reentrant-provider case, not an ordinary cross-thread race (the Host gate already serializes state). Wrapper now compares pre/post full position/NPC, bounds mapping exceptions, retires pending authority and fault-closes itself. Fourth-read mutation now produces no Prompt/Receipt; a second Handle remains closed. All17 final cases pass.

ClientState's fatal/no-retry list was extended for newly introduced host_mapping_uncertain, world_changed_after_authority and host_session_closed. Independent20 synthetic reply/state tests show reset, no retained capability, no retry before new Bind, correct10s/late/cancel behavior and no historical reward masquerading as current650.

## Static integration checks and limits

Read source confirms M path calls CloseNpc -> guide.Cancel(true), FocusOut calls Cancel(true), close callback retires pending, and pendingOpen/Confirm counts as an open interaction. Server shares its gate for accepted movement, roster replacement, quest/combat mutation and Guide.Handle, and has no original363 dispatch. These are source checks, NOT actual focus/key/Godot/engine execution. No listener/TCP was started by this review. Other QA raw/engine evidence remains separate.

Old and new store types coexist as distinct loaded assemblies. Old1202 opens independently; each envelope rejects the other profile without migration. Explicit guide flag requires the existing combat/quest modes; ordinary readonly remains opt-in unchanged.

## Reproduce

Requires the pinned cloud Host/Shared/native resources and referenced assemblies at paths in Review.csproj (not a standalone deployable build):

```
dotnet build Review.csproj --configfile NuGet.Config
dotnet bin/Debug/net8.0/Review.dll /workspace/scratch/82170c2f696a /tmp/fresh-unique-guide-host-fixture
dotnet build ClientStateReview.csproj --configfile NuGet.Config
dotnet bin/Debug/net8.0/ClientStateReview.dll
python3 audit_namespace.py
```

Fixture save/token directories are excluded from delivery. Actual tested DLL copies are byte-equal to the paths pinned in source-and-dll-pins.json. Earlier frozen49-file independent1203 review and frozen1202 packages remain untouched.
