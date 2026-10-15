# Fixed YP server-start construction

Driver 91331 exited 0: native build emitted no diagnostics, Debug had 0 warnings/errors, and the complete original `\script\missions\yp\vn\server_start.lua` graph constructed in 23 real modules. The actual `on_server_start` function was captured and validated through the existing owner/module/registry-reference mechanism. The function was not called: CreateChannel, CreateNpc and other gameplay operations remain deferred. This does not bind all oldSys targets or complete autoexec.

Four original resources are size/SHA256 checked on every read, with original Git blob IDs embedded in the reader (fixed GS ref 5988037fa7f800370581c30c23d3b12a37655a9c). All original bytes, Includes and function bodies remain intact. Only two counted table-iteration projections are made: server_start's NPC-list loop and floyd's active gencol loop. The commented example is untouched. All four resources were scanned for unknown quoted-string escapes; none were found. Existing published globalfunctions and SDB/class/tag readers provide the other dependencies.

## Actual date consumer

Original floyd.lua:43 runs `randomseed(tonumber(date("%S")*19364))` at top level. The GS date wrapper F98AD8 obtains current time at F98B3F, calls localtime at F98B4E and strftime at F98B8C, then pushes the result string. The new optional `EnableVerifiedLocalSeconds` installs before the first Load only. It accepts exactly `%S` or the existing `%y%m%d` domain with one string argument. Other formats, arity and embedded NUL suffixes fail explicitly. `%S` samples the loader's actual clock and local timezone, producing two ASCII digits; default construction uses TimeProvider.System and TimeZoneInfo.Local. Tests additionally use a fixed clock/timezone to check padding and the old date result across local midnight. This finite adapter does not expose arbitrary strftime or leap-second modeling.

The existing create ABI, original date callback, and `%y%m%d` implementation are retained. Owners that do not opt in still reject `%S`. The callback remains rooted in its loader and checks active/live owner state. Installation after Load is rejected. The native installer allocates its callback closure inside a protected call, and its userdata retains only the borrowed callback/context values.

The original floyd statement really invokes Lua 5.5 math.randomseed. Lua 4 and Lua 5 random algorithms/sequences are not asserted equivalent. No random gameplay function is invoked by this validation.

## Reproduction

Build tests/YpServerStartConstruction/YpServerStartConstruction.csproj and run its DLL with the published checkout root as its sole argument. Use the current fixed_module_lua rebuilt from module_loader_lua.c; its sole main-C change includes module_loader_local_seconds.inc and adds optional export module_loader_install_local_seconds. Existing Windows module-loader build includes this main C; its managed-import scanner discovers the new optional import. Windows execution was not performed here.

The published test uses the normal BusinessScripts ProjectReference. Local validation compiled the same new reader, partial and test Program against the existing production sources and original resource trees, and rebuilt only the native module-loader library. No compiled binaries, temporary candidates, bulk logs or unrelated Lua resources are included in this package.
