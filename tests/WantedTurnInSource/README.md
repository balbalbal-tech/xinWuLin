# Finite wanted turn-in source tests

This suite runs the actual source-derived `Task_Finish` through the production
`WantedLuaVm` and official Lua 5.5.1. It links the production source builder and
references ModernLua directly, so it can verify the source lane without compiling
an incomplete integration service. It never executes the original GS or its VM.

The 17 checks and 469 assertions cover eight pinned originals and selected span
hashes; raw GBK messages; tampered/truncated/oversized inputs; the complete ordered
host call sequence; quest-state rejection; every table17 draw endpoint; exact
four/thirteen-argument AddItem calls; nil arguments; normal AddItem returns0/1/2;
room/weight short-circuiting with the ignored reward return0; daily rollover and
observer mutation; strict point thresholds and final-double truncation; level100
failure position; late saved-state/inventory reads; explicit known-value/nil and
unknown verification binding; warrant absent/present branches; every host-call
failure prefix; and the unavailable dynamic NumberParamTrans string branch.

The task/inventory fixture is deliberately a test host. Its counters and writes
do not certify production inventory, persistence, receipts, or native GS behavior.
Those belong to the owning service/inventory suites. Getter-only probes replace
the fixed entry in memory to call the original daily helper; the deployed builder
does not expose another entry or accept client source.

## Reproduce

Use the shared .NET8 SDK and a fresh native library compiled from the pinned
official Lua archive and current production bridges:

```sh
python3 tools/modern_lua_business/build_native.py \
  --archive /absolute/path/to/lua-5.5.1.tar.gz \
  --output /absolute/path/to/fresh-native
dotnet build tests/WantedTurnInSource/WantedTurnInSource.Tests.csproj -m:1
LD_LIBRARY_PATH=/absolute/path/to/fresh-native \
  dotnet tests/WantedTurnInSource/bin/Debug/net8.0/Jianxia2.BusinessScripts.Tests.dll \
  --source-root server-business/Online/WantedQuest/TurnInSources \
  --report tests/WantedTurnInSource/results/source-report.json
```

`source-report.json` records the tested module SHA256, size, source commit,
runtime, named results and assertion count. `bridge-managed-report.json` records
the existing protected scalar bridge regression against the same native library.
Native sanitizer evidence is produced by `tests/WantedLuaBridge/run_native.py`.
