# Focused authored-script query integration

The checker references the real prebuilt Host containing `SourceMonsterScriptInitialHash`.
It never recompiles that producer into the checker; assembly ownership is checked.
The published HostReader project and its explicit HintPath/Framework/RawFileName
assembly search policy remain byte-identical. The new checker uses the same policy.
No full source-tree copy or new Host build is performed by this integration lane.

Selected physical source rows:2 (descriptive field retained but empty-name excluded),
48 (blank direct zero),4277 (AI32 script),4396 (蝶衣 AI2 script),4870 and4871
(the BodyRadius/schema warning rows, without radius mapping). `Program.cs` records
complete direct API results; `check_queries.py` verifies standalone and Python
wrapper equality, exact template identity and typed invalid/not-found behavior.
Actual actor DWORD+0x0c stays null. The conditional gate read and argument reread
stay distinct. Neither authored AI32 nor a retained nonzero hash proves runtime
selection, lookup, registration, Lua execution or any outcome.

Bounded prior parity covers8 old NPC views,2 placement views, task progress920,
item genre2-script2:1:1 and maps36/37. All reader pins and other catalogs remain
unchanged; only `npc/script-initial-hash` is appended. This is not a broad regression.
The frozen producer's all4,952-row proof is preserved, not rerun.

`check_checkout_bytes.py` uses a disposable no-remote Git index (no commits or
publication-repository writes) with core.autocrlf=true. It verifies why exactly6
native-proof text files require narrow -text attributes. The compressed direct
snapshot is a binary control. No source/query or broad attribute rules are added.

```sh
dotnet build tools/source-configuration-query/script-initial-hash-check/ScriptInitialHash.Check.csproj -c Release -m:1 -p:UseSharedCompilation=false -p:HostAssembly=/absolute/built/Jianxia2.BusinessHost.dll
dotnet tools/source-configuration-query/script-initial-hash-check/bin/Release/net8.0/ScriptInitialHash.Check.dll /absolute/npcs.original.txt /absolute/authenticated-config
```

The Python harnesses accept `PACKET_ROOT`, containing isolated `src` (frozen
producer packet plus thin adapter/checker), fresh `base` preimages, `baseline-reader`,
ordinary copied config in `query-input-root`, `host-reference.json`,
`verification/direct-api.json` and `protected-paths.json`. The gzip snapshot is
reproducibility evidence, not a replacement for invoking the API. No original
GS/Lua, Host startup, actor operation, natural AI or gameplay is executed.
