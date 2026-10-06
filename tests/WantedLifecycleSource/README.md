# Wanted lifecycle source verification

The production `WantedLifecycleSource` assembly runs through the protected `WantedLuaVm` using a fresh official Lua5.5.1 library. The fixture supplies actual per-call state changes for testing source order. It is not the production scheduler/inventory/persistence implementation and does not establish original native world-spawn or trigger behavior.

Current results: 12/12 checks, 2,699 assertions. Module: 95,755 bytes, SHA256 `c549cd033f843aa1ab82f7bfc4ce8d40d9112db6b45cdfdce0486a03376a0e12`. The same newly built native library passes the unchanged TurnInSource suite (17 checks,469 assertions) and protected scalar bridge suite (16 checks,493 assertions). All three managed builds finished with zero warnings/errors. Results are in `results/`.

Coverage includes:

- All eleven original byte identities, emitted source-span hashes, all five table domains, and the existing Task_Finish module composition
- Modified input rejection for each original before source assembly
- Every one of the329 ordinary position draws, exact source ordering, all map trigger mappings, first/last name and template endpoints, preserved duplicate name text and four draws per acceptance
- The complete32-call successful acceptance sequence and every possible host-failure prefix
- Map5100 and switch26 gates, rejected level69 and admitted level86, 01:00/01:01/23:59 time boundaries, daily20 rejection, daily rollover before cooldown rejection, one-second cooldown and backward clocks
- Actual saved player level versus the capped selection level, fresh timestamp after timer continuation, and normal ignored AddItem return values
- Exact raw GBK acceptance dialogue and integral coordinate/cooldown spelling under Lua5.5
- Cancellation and timeout call order, negative/zero/one/two reputation boundaries, conditional versus unconditional warrant deletion, and unchanged daily/target metadata
- Both source explanatory callbacks, empty Taks_Exit and explicit close-only Task_Exit alias, and stage1 incomplete Task_Finish rejection
- Actual CreateKiller's exact CreateNpc vector and immediate genuine unsupported-host failure, with no task1105/lifetime suffix
- Finite numeric-display errors and unavailable IO/OS/dynamic-loader globals

The original `GetTask`/`GetLevel` replies are binary64 throughout. The display-only compatibility insertions, entry rename, table adapter and close-only alias are listed in `LifecycleSources/manifest.json` and explained in its README. Old GS/Lua, native game NPC creation, native actor/task lifetime and native table parsing are not executed or claimed.

## Reproduce

Use a fresh output directory for the native builder and serialize builds with the project build owner:

```sh
python tools/modern_lua_business/build_native.py \
  --archive /absolute/path/to/lua-5.5.1.tar.gz \
  --output /absolute/path/to/fresh-native
dotnet build tests/WantedLifecycleSource/WantedLifecycleSource.Tests.csproj -m:1 --disable-build-servers
LD_LIBRARY_PATH=/absolute/path/to/fresh-native \
  dotnet tests/WantedLifecycleSource/bin/Debug/net8.0/Jianxia2.BusinessScripts.Tests.dll \
  --source-root server-business/Online/WantedQuest/LifecycleSources \
  --report tests/WantedLifecycleSource/results/source-report.json
```

`LifecycleSources` must sit beside the unchanged `TurnInSources`. Existing suites can write their regression reports into this suite's results directory without modifying their frozen test sources. Native build metadata is in `native-build.log`; the runtime library and verified official source extraction live outside the candidate at `../runtime/wanted-lifecycle-native`.
