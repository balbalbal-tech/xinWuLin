# Armory watcher registration stage

This optional scope owns two actual Lua VMs: the existing definitions center and the original armory registration module. It executes IsolateTaskManager:init(nil), then IsolateBase:_init_sys_batch_watch_list. The actual source first registers player-login and player-new-day-check callbacks even with no task list. The system callback scan adds server-start through BatchWatchList handler 1 with parameter {1}. Real Lua tables retain that row's on_event_server_start function reference. EventCenter's original watch_event/add methods store file/function/parameters and write the reached counts; the implementation does not merely declare three counts.

The explicitly NEW single-process typed WatchEvent route validates the current scope, exact module path and actual live target function. Both VMs have one owner and unreplaceable lifetime identities; construction failure closes the entire private scope. Receipts from a disposed or different scope are rejected. No SendScript2VM success is fabricated. Unsupported diagnostics/business APIs fail if reached.

This is not full Isolate initialization: Gdata remains ImportsNotLoaded, module completion and global WatchersLoaded remain false. Native String2Hash/access-code setup, Isolate-center ordering, Gdata import/export, open-time publication, Fire and Player/PreChecker integration are outside this stage. Original callback bodies are compiled/retained but not invoked. In particular CreateNpc/SetNpcScript and login/open-time/task APIs are not replaced with no-ops.

## Source and finite conversion

Fixed original gs commit 5988037fa7f800370581c30c23d3b12a37655a9c:
- script/isolate/functions/armory/main.lua: SHA256 fde4a654ba1ff12724070877d589feb61da56d0a3fc4e02a32958b035b914646
- settings/static_script/isolate/base/isolate_base.lua: a2c273f336c2fc04ce6641aa91ff3473bfc8df4624cf3ab0feb6806f88478cb2
- settings/static_script/isolate/base/isolate_task_mgr.lua: 40f52377f506a642730bdc8ca74f7263274872c60559c8fbc3574f1191aa604e
- settings/static_script/isolate/base/event_center/batch_watch_list.lua: 74bd7158355c6e2ce7856c149f0d399ef3322de9b2d59d2047cae5ef9a726b73

The prior definitions feature supplies the exact event_impl.lua input. All files and both final derived modules are hash checked. Fixed registration-only extraction preserves the called function bodies. One exact armory Include is replaced by the verified base slices; table-for and inherited upvalue/tag conversions follow the definitions implementation. No general Include interpreter or arbitrary script endpoint is introduced. Only the six optional globals proven absent in this armory file return nil; other unknown globals error.

Native armory_watch_lua.c is an additional optional translation unit alongside event_lua.c and the existing Lua 5.5.1 bridges. Current Host has no activation call and requires no new symbols. This package depends on definitions commit 7514d6dde5dd45ba3c78c414a6e9552a933da32d; its original package remains unchanged. Windows runtime is not claimed.

Linux native build completed without diagnostics. One Debug build passed with zero warnings/errors; 33 targeted checks passed, including actual three-handler storage, source callback references, reached counts, two-VM lifetime/foreign-receipt rejection, unsupported business/target calls, failed-route rejection and dirty-init retry rejection. A separate process using the earlier definitions-only library still initialized 43 definitions; explicitly constructing this new feature failed clearly and left the existing definitions usable. No original GS execution or full regression claim.

Test project: tests/ArmoryWatcherRegistration/ArmoryWatcherRegistration.csproj. Run its DLL with the ModernLua/data/player-events directory and the new optional library selected by the normal loader path; the --definitions-only-native argument selects the older-library compatibility check.
