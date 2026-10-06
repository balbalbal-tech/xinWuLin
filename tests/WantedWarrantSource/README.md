# Warrant source and protected ABI verification

Verified 2026-10-06 against a fresh pinned official Lua 5.5.1 build:

- Warrant source: 16/16 checks, 1,747 assertions
- Unchanged bridge, lifecycle, turn-in and death source regressions: 63 checks,
  5,542 assertions
- Dedicated native ASan/UBSan harness: 6,943 assertions, including 400 typed travel
  iterations, raw native reentry and malformed callback replies
- Missing warrant capability in the previously accepted death library rejects
  startup with `wanted_warrant_api_unavailable`, exit 2, without allocating a VM
- All five managed builds and both native builds completed without warnings or
  errors; LeakSanitizer is explicitly disabled for the container environment

The source module is 63,167 bytes, SHA-256
`1981c0ef5a51d75ab4583acf85c13430ec5b43c2ab28a3c75c87fbbbdde81eab`.
Reports, build logs, invocation commands and exact native source/library hashes
are in `results/`. The new runtime lives outside the candidate at
`../runtime/wanted-warrant-native-api1-20261006/libbusiness_lua.so`; no accepted
old runtime was overwritten. The sanitizer executable and freshly verified Lua
extraction live at `../runtime/wanted-warrant-asan-20261006`.

## Coverage and limits

The executable references the production WantedLuaVm and WantedWarrantSource,
not copies of their implementation. Its fixture supplies explicit per-call
observations and evolves only test state. Checks cover all eight source pins and
raw spans, item-script binding, all 329 source position rows, original GBK menus,
both GetTime calls, unused task1300 reads, strict VIP expiry, unknown observations,
idle/complete/negative-time paths, source zero-time/backward-clock semantics,
every host-failure prefix, ordered NewWorld→Fight1, unchanged raw close, typed
int32 endpoints, fixed-entry rejection, module-local Say shape/grammar,
unavailable globals and specialized managed/native reentry.

The test intentionally shows that source ignores NewWorld's normal return value.
Production failure must throw at that effect. The endpoint test intentionally
permits invalid-world/out-of-int32 destination values in the fixture only, to
verify exact source arithmetic; it does not authorize such destinations in the
production host. Source zero remaining time likewise does not establish the
live scheduler's deadline-equality policy.

This suite proves source semantics and the new official Lua ABI. It does not
establish production ownership, persistence, resource admission, world movement,
arrival receipts, entity spawn, client behavior or original GS equivalence.

## Reproduce under the serial build lease

Use a fresh native output directory and the official archive with SHA-256
`1c4b4068d67061f2a2231ad2b5422e77acea1487ea9890f6320af614f4373dce`:

```sh
python3 tools/modern_lua_business/build_native.py \
  --archive /absolute/path/to/lua-5.5.1.tar.gz \
  --output /absolute/path/to/fresh-native
dotnet build tests/WantedWarrantSource/WantedWarrantSource.Tests.csproj \
  -m:1 /p:UseSharedCompilation=false
LD_LIBRARY_PATH=/absolute/path/to/fresh-native \
  dotnet tests/WantedWarrantSource/bin/Debug/net8.0/Jianxia2.BusinessScripts.Tests.dll \
  --source-root server-business/Online/WantedQuest/WarrantSources \
  --report /absolute/path/to/results/WantedWarrantSource.json
python3 tests/WantedWarrantSource/run_native.py \
  --archive /absolute/path/to/lua-5.5.1.tar.gz \
  --output /absolute/path/to/fresh-sanitizer-output
```

The independent `--probe-warrant-api` mode returns 0 and prints
`wanted_warrant_api_v1` for ABI 1, otherwise returns 2 with a normalized unavailable
or unsupported-version startup error. The unchanged source regression suites
must use the same fresh native runtime, each built and run serially.
