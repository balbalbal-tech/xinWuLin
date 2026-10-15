# Fixed globalfunctions construction

The complete fixed original `\script\lib\globalfunctions.lua` and its dependency graph now construct in actual Lua 5.5: 22 distinct modules, preserving complete function bodies and actual Include/Import calls. Driver 23435 exited 0; native compilation had no diagnostics, Debug had 0 warnings/errors. The same run exercised dynamic caller lookup, writes/shadowing, imported shared references and caching, recursive Include, and shared global-value mutation across separate VMs.

This is construction only. It does not call autoexec.main, run business handlers, complete all eight oldSys targets, or enable full event Fire. Original deferred APIs inside function bodies remain required before those bodies can execute.

## Actual dependencies and ownership

- A caller supplies one `New_FreshTaskGlobalValues` owner to every participating loader. Its actual 5000 signed-I32 slots start at the original fresh BSS zero state. Native GetGlbValue/SetGlbValue use 1-based bounds, original numeric truncation and return counts. Invalid keys do not mutate. This does not claim serverid.txt initialization; that occurs later in autoexec.main.
- A caller supplies one `New_VnChangeIniCache`, installs it before the first Load, and retains it across VMs. The original globalfunctions top-level opens the verified VnChangeMain.ini through actual Unload then Load callbacks. Values remain original bytes, and cache/reference-count behavior comes from the existing recovered INI provider. Closing a VM does not dispose shared owners.
- `date("%y%m%d")` uses the configured real TimeProvider and local TimeZoneInfo by default. No fixed fake date or game-API success stubs are installed.
- Include/Import use the recovered dynamic current-module behavior described in ORIGINAL_MODULE_SEMANTICS.md. Unlike a Lua 5 per-definition environment, imported Lua functions use the active caller module. Include marks before execution; modules cache before loading; import edges preserve insertion order and shared objects.

## Bounded adaptation

Source identities are fixed to GS commit 5988037fa7f800370581c30c23d3b12a37655a9c and checked by each reader. The full globalfunctions original is 123837 bytes, Git blob ad7881bad03bc7b8a2d4af627899b694ca70f7f6, SHA256 2bc3f7c1ab77174760b28a7677874d7dbf6e63f7efd2edec63eb781f7b2da4ae. Tail resources are the 19 originals captured in RESOURCE_PINS.json. Existing mission/team and eight-prefix resources are reused from the earlier published package, not duplicated.

Only counted fixed-source Lua 4 conversions are applied: table iteration, captured variables and per-call vararg tables, one original inheritance pattern, and original unknown string escapes. The GS lexer F9E6A7/F9E729 to F9EBAE/F9EBC0 drops an unknown escape's slash and stores its following byte. Active globalfunctions literals have one percent and three GBK-byte instances; xoyobi has four Earn log instances. Commented examples and all original resource bytes remain unchanged.

Memory, instruction, source-size, module-count and argument-size limits are NEW bounded safety policies. Construction failures close that loader; the original Include/Import wrappers instead log and return no values. This stricter failure policy is explicit. Unsupported game APIs fail visibly. There is no general-purpose Lua 4 translator or runtime compatibility claim.

## Reproduction and native integration

The test project is tests/FixedModuleConstruction. Its five arguments are the published autoexec-prefix resource directory, player-events directory (missionfunctions.lua/teamfunctions.lua), autoexec-tail directory, globalfunctions/globalfunctions.lua, and ini directory, respectively. Build fixed_module_lua from module_loader_lua.c, which includes module_loader_ini.inc, against the same Lua 5.5.1 headers/library used by business_lua. Both libraries must be discoverable by the runtime. Windows build/probe support is a paired tools change; Windows execution was not performed here.

Earlier parse/transform-count and missing GetGlbValue/IniFile_Unload failures remain local diagnostic logs. Only the final 23435 run is counted as full-construction success. No generated bin/obj, native DLL/SO, or bulk execution logs are included in this source package.
