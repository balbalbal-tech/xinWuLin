# Reproduce

From the normal repository root with installed .NET8 and Godot4.6.3 Mono dependencies:

- `dotnet run --project tests/OrdinaryMonsterSegmentReplaySmoke/OrdinaryMonsterSegmentReplaySmoke.csproj`
- `dotnet run --project tests/OrdinaryMonsterSegmentReplayPackets/OrdinaryMonsterSegmentReplayPackets.csproj -- docs/qa/ordinary-monster-pose-trace/packets.redacted.json REPOSITORY_ROOT CLIENT_ASSETS_MAPS OUTPUT_JSON`
- Build `tests/OrdinaryMonsterSegmentReplayActor/SourceActorProbe.csproj`, restore its verified original source assets (same existing CHARACTER_CLOSURE_VERIFIED closure), then run headless Godot at that test directory. Default project reference uses the compiled current Client. For the recorded isolated audit against the pre-hook Client, supply ClientAssembly/ClientAssemblyDirectory and CompileReplaySource=true so the one new component is compiled into the probe only. This is not Main activation.

Packet smoke may use HostAssemblyDirectory to reuse the audited Host closure without rebuilding Host. The normal default uses its repository project reference. The portable wrappers were actually built and run in a private repo-relative source stage; no frozen production stage was rebuilt.
