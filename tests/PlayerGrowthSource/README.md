# Finite player growth source and bridge checks

This suite exercises official Lua5.5.1 through the separate protected growth C ABI.
It checks exact original byte identities/finite derivation, level87 effects/order,
source99 forbid, low-level return, positive PK branch, all stopped effect prefixes,
timer gates and truthiness, authoritative int64 context/trigger framing, callback
failure, strict reply counts/types, reentry, memory/instruction limits and scope.
The fixture changes actual local fields; it does not claim production-host or GS
runtime behavior. The production authority suite is separate.

Build `tools/modern_lua_business/build_native.py` with the already approved pinned
Lua archive into a fresh output directory; set LD_LIBRARY_PATH to that directory.
Build this project serially, then invoke the emitted test DLL with:

```
--source-root server-business/ModernLua/data/player-growth --report /fresh/output/source-report.json
```

`--probe-growth-api` performs only the constant API-version export check. Running
it against an old library lacking the growth export must exit2 with
`growth_lua_api_unavailable`, before VM construction or source execution.

Run `python3 tests/PlayerGrowthSource/run_native.py --archive /approved/lua-5.5.1.tar.gz
--output /fresh/output` for a fresh official-source build of the actual production
C bridge and raw ABI harness with AddressSanitizer and UndefinedBehaviorSanitizer.
LeakSanitizer is disabled for compatibility with the controlled execution host.
No original GS executable or old VM is loaded or executed by either suite.
