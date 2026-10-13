# Original fragment receive core checks

Prerequisite: a .NET 8 SDK. No NuGet package downloads, original client/GS execution, network listener, game assets, or engine are needed.

From this directory:

```
dotnet restore OriginalFragmentReceiver.csproj --configfile NuGet.Config
dotnet run --project OriginalFragmentReceiver.csproj --no-restore -c Release
```

The project links only `../../shared/OriginalFragmentReceiver.cs`. It does not compile the shared business-protocol closure, FrameCodec, Packet, GameConnection or Host.

To run only the independent source transcription and golden byte validation:

```
dotnet run --project OriginalFragmentReceiver.csproj --no-restore -c Release -p:OracleOnly=true
```

SourceOracle.cs was written and run before the candidate core. Its storage mirrors valid original packets with exact fixture-sized initial arrays; its observable checks cover original ID prefix, rpos/wpos, first-packet identity, append, removal and failure order. It is an independent test transcription, not execution of the original Unity client or the full original allocator/pool implementation.

source-goldens.json is an unchanged copy of the source-derived static contract. Its original `no runtime execution` labels describe the source analysis, not the result of running this test project. Do not regenerate expected bytes from the candidate.

The source transcription runs all 29 traces; the candidate projects 27 core/Reset traces. The two excluded Session-only scenarios are `base_disconnect_only_preserves_pending` and `ordinary_nonrunning_ignored`. The candidate has no session state, so these cannot be claimed as candidate lifecycle tests.

ReceiverTests adds raw-byte/field-order boundaries, two pending interleaved groups, owned-buffer mutation probes, reset isolation, explicit NEW resource limits with equality/plus-one failures, and nine accepted-shape boundary cases. Shape construction is test input generation, not proof or implementation of the original sender. All numeric limits here are test configuration only. The checked-int overflow probe allocates no large array. Resource tests do not establish a process-memory/GC cap, throughput, or original C# runtime conformance.

See `../../docs/ORIGINAL_FRAGMENT_RECEIVER.md` and its companion source manifest for exact scope, NEW differences, source references and expected error-stage/group-state behavior.
