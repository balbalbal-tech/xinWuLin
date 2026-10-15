# Optional Player event definitions

`PlayerEventDefinitions` executes the fixed original definitions initialization in an owned Lua VM. Its actual callbacks populate a persistent name/ID registry, Player switch indices and initial watch-count writes. There are 43 active definitions and two Player switches. `event_player_tick` is commented out; minute/hour/daily-online are active. The server-tick statement is active despite its stale comment. Switch numbering follows this VM's actual table traversal; it does not claim identical Lua4 hash ordering.

This is a definitions stage only. `WatchersLoaded` remains false. Initial watch counts are not final subscriber counts. There is no Fire, watch-registration, dispatch-count or cross-VM API, and no Host/PreChecker/startup call. The required time provider is observed once by the real GetTime call; no Frame/raw24/Region-time substitute is inferred.

## Fixed original inputs and adaptation

Repository `balbalbal-tech/gs`, commit `5988037fa7f800370581c30c23d3b12a37655a9c`, directory `settings/static_script/isolate/base/event_center/`:
- `event_impl.lua`: blob `44324f858f2c2b7917a20d51cc2c8474b8fd8870`; SHA256 `49dc111b839d506015b33f4542dd8e80698105ef13a0ade75229927e2b0d23d6`.
- `event_def_ks.lua`: blob `7328e4def78f1c082d79a43bc439b9de61b31ca8`; SHA256 `ad995f14d124791f26f08605fc63df24379af2659af549d82517b063a37f38f9`.

Original GBK bytes/CRLF are retained. The verified loader hashes both inputs, extracts fixed ranges 8–55, 125–141, 288–329, 434–468, 891–904, includes the definitions file, and checks the complete derived module hash. Five exact conversions: three table-for expressions become `pairs`; `%base` becomes a lexical upvalue; fresh tag/index setup becomes the same fallback function in a fresh metatable. This preserves the reached inheritance path. It is not a general Lua4 translator or Include loader. Converter functions are compiled but never invoked. Unsupported globals fail, including Include and missing converter/dispatch APIs.

Static GS boundaries: DefineEvent e7d28a→d6e14c allocates map-size+1; DefPlayerEventSwitch e7d461→d6e568 writes the switch index; SetEventWatchCount e7d369→d6e452 locks definitions before writing initial counts; TeamEvent e7dad2→d6f1ac uses `TEAM_`. Managed owned records preserve this finite initialization contract, not native container addresses. Full Gdata/Isolate/module/watch initialization and d6d774 event delivery are still unconnected.

## Optional native feature and verification

`native/event_lua.c` is an additional translation unit for the existing `business_lua` library, using the same official Lua 5.5.1 dependency. Add it alongside the existing three bridges when explicitly enabling this feature. No new external dependency or default library name/export/startup change. Existing Windows DLLs remain usable by current Host; only explicit construction of this new service needs the new exports and otherwise reports `event_definitions_optional_native_api_unavailable`. Windows compilation/runtime was not tested.

Linux native compilation completed without diagnostics. One managed Debug build passed with zero warnings/errors; 24 targeted checks passed using the actual Lua resources, plus a separate process proved the existing profile still works with the old DLL before and after an explicit optional-feature failure. Checks include persistent registrations, required time callback failure, source tampering, unsupported Include, dirty-load retry rejection and disposal. No original GS was executed. No full regression claim.

Targeted project: `tests/PlayerEventDefinitions/PlayerEventDefinitions.csproj`. Run its DLL with the resource directory `server-business/ModernLua/data/player-events`; select the newly built native library using the platform's normal loader path. A second process with the old library and an added `--legacy-native` argument checks backward compatibility.
