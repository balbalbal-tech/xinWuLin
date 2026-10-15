# Windows optional event bridge build

The prior Windows builder compiled only business_lua.c, wanted_lua.c and growth_lua.c. It therefore omitted the already added event definitions and armory watcher bridges. New builds now include event_lua.c and armory_watch_lua.c and record both source hashes in build.json.

The probe keeps the original required ABI unchanged. Optional imports are discovered from the managed source being built and reported separately as complete, partial (with exact missing symbols), or absent. Default probing permits absent/partial optional groups for older DLLs and legacy Host startup. Present API version exports must report 1, matching the current managed checks. No callbacks, Lua scripts, event initialization or gameplay run during probing.

New Windows builds invoke --require-optional: definitions, event watchers, and armory watchers must be present, as must any additional optional imports actually present in that checkout. Gdata extensions have separate groups and reuse their owner API version; no future symbols are hardcoded as required. Thus a pre-Gdata checkout does not require Gdata exports, while a checkout that contains those imports verifies them. Missing symbols are not treated as supported functionality.

Validation: 18 small Python command/export-rule checks passed, including generated C source list, retained Lua table/string units, x64 flags, legacy absence, partial groups, wrong API version, and Gdata opt-in grouping. Python syntax compilation passed. No Windows MSVC build or Windows DLL load was run here; this is command generation and export policy validation only. No Host startup or user DLL replacement was changed.
