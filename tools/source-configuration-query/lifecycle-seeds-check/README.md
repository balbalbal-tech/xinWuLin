# Focused lifecycle query integration

This checker references the actual prebuilt Host containing `SourceMonsterLifecycleSeeds`; it does not recompile the component into the checker. Assembly ownership is checked explicitly. No full source-tree copy or new Host build is performed by this integration lane; the parent-owned staged full Host build is independently identified in the integration proof.

The five selected exact source rows are2 (blank defaults0/1),13 (respawn720),1412 (authored regeneration0),4870 (regeneration58) and4871 (regeneration90). `Program.cs` retains complete direct API results from the authenticated NPC catalog. `check_queries.py` compares standalone-adapter and Python-wrapper payloads to those direct results, then checks exact identity rejection and old-view parity.

Prior-view parity is bounded to the seven NPC views, both placement views, the newly published task/progress-declarations view at main920, and map4/map7. All prior view catalogs and Python reader pins must be unchanged; only `npc/lifecycle-seeds` is appended. No task progress, NPC current state, regeneration effect or scheduler is evaluated.

`check_checkout_bytes.py` uses a small disposable no-remote Git index (no commits or publication-repository writes) with `core.autocrlf=true`. It demonstrates why the four exact native-proof text files need narrow `-text` attributes and keeps the compressed direct snapshot unchanged as a binary control. No broad attribute pattern is added.

## Reproduction

```sh
dotnet build tools/source-configuration-query/lifecycle-seeds-check/LifecycleSeeds.Check.csproj -c Release -m:1 -p:UseSharedCompilation=false -p:HostAssembly=/absolute/built/Jianxia2.BusinessHost.dll
dotnet tools/source-configuration-query/lifecycle-seeds-check/bin/Release/net8.0/LifecycleSeeds.Check.dll /absolute/npcs.original.txt /absolute/authenticated-config-root
```

The two Python harnesses take `PACKET_ROOT`, which contains `src` (only frozen packet and thin adapter/checker sources/builds), `base` (fresh published preimages), `baseline-reader` (previous adapter built against the same actual Host), `query-input-root` (ordinary copies of authenticated config/map files), `verification/direct-api.json`, `host-reference.json`, and `protected-paths.json`. `host-reference.json` records the actual Host identity and original source/resource root. The committed gzip snapshot is deterministic evidence, not a replacement for invoking the API.

The frozen all-row source proof remains under `docs/source-monster-lifecycle-seeds/`; it is not rerun by this integration. Raw cells, parsed nonempty integers, distinct empty defaults, getter values, full DWORDs and conditional actor stores remain separate. No Boolean normalization, missing-key default fabrication, current HP state, scheduling, time conversion, original execution, Host startup or gameplay is introduced.
