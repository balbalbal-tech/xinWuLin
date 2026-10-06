# Wanted death source verification

The test executable uses the production protected Lua bridge and pinned `WantedDeathSource` assembly. Its host is an explicitly test-only evolving state fixture. It verifies call order and actual fixture mutations, not production world entities, persistence, death attribution, or original native GS behavior.

Coverage includes all nine source identities and exact emitted spans; mutation rejection; all 36 primary-to-companion source selections; nonmatching task prefix behavior; exact messages and RNG order; unsupported experience and companion stops preserving preceding effects; a real fixture experience transition from level30 to31; all 100 outer/inner special draws and 100 spirit chance outcomes; all spirit-level bucket boundaries including the level>100/task2320 edge; every possible failure along the successful host-call path; missing task values and invalid RNG; the protected decimal-string entry; and rejection of changed player context, unsafe globals and infinite execution.

The experience fixture has its own declared constant threshold and updates the state actually read by the later GetLevel. It never supplies a separate fake post-experience level. RNG injections are test inputs; they do not change or restrict the production random distribution. Unsupported companion calls honestly stop at the actual nine-scalar CreateNpc boundary. Supported fixture creation first mutates its real entity dictionary, returns six scalars, and exercises the production local zero-based table adapter for every actual count0..requested3–5. Additional cases cover malformed replies, exact script/lifetime suffix effects, each suffix failure, and the separate original companion death module.

Build/run only under the lead's shared build lease:

```sh
python tools/modern_lua_business/build_native.py \
  --archive /absolute/path/to/lua-5.5.1.tar.gz \
  --output /absolute/path/to/fresh-native
dotnet build tests/WantedDeathSource/WantedDeathSource.Tests.csproj -m:1 --disable-build-servers
LD_LIBRARY_PATH=/absolute/path/to/fresh-native \
  dotnet tests/WantedDeathSource/bin/Debug/net8.0/Jianxia2.BusinessScripts.Tests.dll \
  --source-root server-business/Online/WantedCombat/DeathSources \
  --report tests/WantedDeathSource/results/source-report.json
```

The separate unchanged WantedLuaBridge, WantedLifecycleSource and WantedTurnInSource suites should be run against that same newly built native library to check the narrow additive entry change. `--probe-death-api` is an independent no-VM process mode: it prints `wanted_death_api_v1` and exits0 for the required ABI, or prints the normalized startup exception and exits2 for an unavailable/unsupported ABI.

Verified 2026-10-06: 18/18 source checks and 1,881 assertions passed. Against the same fresh official Lua5.5.1 library, unchanged bridge regression passed16/16 checks and493 assertions, lifecycle source passed12/12 and2,699, and turn-in source passed17/17 and469. Total:63 checks and5,542 assertions. All four managed builds completed with zero warnings/errors; the native build passed `-Wall -Wextra -Werror`. No Online host or original GS was built/run by this lane.

Main module: 18710 bytes, SHA256 `fcfe0bec48487d405c4b87136ac79ce211374229563813dc84eddcbb90c985ea`. Companion module: 344 bytes, SHA256 `66c026b6d11d1cab23e1ff2030048af89fa1e3cae7ead7011f099598a074200b`. Native library SHA256 `1ddce1163e9ae37be351fa00ed66ca14a5be235c68bc2d90da7de2d2060841b1`; native wanted bridge source SHA256 `eec2f34e4c0a2d3379f6b1b027943ab31357e0f1e44e4dc48ee9571a4a7d1ca9`. Reports, managed build logs and native build metadata are in `results/`. The verified library is outside the candidate at `../runtime/wanted-death-native-api1-20261006/libbusiness_lua.so`.

Startup admission was also verified in separate processes without creating a VM or invoking OnDeath: final library returned version1/exit0; the previous library lacking the capability export returned `wanted_death_api_unavailable`/exit2. The current managed ordinary bridge suite also passed16/16 checks and493 assertions against that old library, confirming the new capability is opt-in for world mode. These additional probes/compatibility results are recorded in `results/startup-probes.json` and `results/old-library-ordinary-bridge.json`, separately from the63 final-library checks.
