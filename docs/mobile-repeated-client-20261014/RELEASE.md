# Repeated client state: isolated tested module

Adds an inactive client state module; no default entry, facade, server, or gameplay behavior is switched. Original one-path files remain unchanged.

Independent root builds with SDK 8.0.425 passed Debug and Release, 119 checks each, zero build warnings/errors. The source and evaluated project inputs are pinned in TEST_EVIDENCE.json. Tests use synthetic navigation geometry and ordered batch models, not real TCP, Godot, or visual acceptance.

Direct replacement emits 47 without old-path 49. Completion or explicit stop snapshots and queues 49 before the next 47 can be accepted. Local callback ownership suppresses obsolete completions; already-enqueued legitimate stops remain ordered. All accesses require the constructing thread, and future integration must transfer each complete action batch synchronously to the existing scope writer. FlushProof is a barrier contract, not implemented proof54 traffic. Repeated server authority and correction producers remain separate pending work.

Reproduce from repository root:

    dotnet build tests/MobileRepeatedClient/MobileRepeatedClient.csproj -c Debug --no-incremental -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false --disable-build-servers
    dotnet tests/MobileRepeatedClient/bin/Debug/net8.0/MobileRepeatedClient.dll

Repeat with Release. No original GS executable is used.
