# Original four-module center initialization

Opt-in `IsolatePreExportScope.CreateOriginalInitialization(directory, readInitializationTime, host, targets, writeConsole)` now executes the original `IsolateCenterImpl:_init` on a fresh owned center. The existing factories retain their previous partial-initialization behavior. This is not a Host hookup, a login-handler execution, midnight/day-change support, or a claim that `WatchersLoaded` is globally complete.

## Source and actual consumption

Fixed GS commit5988037fa7f800370581c30c23d3b12a37655a9c. The existing pinned isolate_center_impl.lua lines4–224 contain the complete lifecycle definitions. The four newly retained original lists are verified by SHA256 and original Git blob OID (SOURCE_PINS.json). Their source statements are expanded at the original Include locations into the same center chunk. The fixed list files contain global table assignments, no local declarations or nested Includes. This finite textual composition is not a general Include implementation. The center's first two original export Includes use the already recovered pinned gDebug and gVal2String function bodies; no claim is made to restoring every script_data_center top-level subsystem.

The original `_init` reads a fresh date, calls base/function/activity/VNG lists in its original order, registers four modules, sorts and initializes them, then performs three complete per-module step passes. Each of its20 SendScript2VM calls synchronously executes the actual generated source in the retained destination VM. The new registration support uses the original `_verify_isolate_register_base` and `isolate_register_self` functions, including each of four fresh date observations and actual RegIsolate return. The latter reaches this same center's actual add_isolate. OldSys step3 runs once and registers its real typed batches against the adopted eight external VM roots/nine function references.

The source itself produces today_date, `_script_map`, row[11] load dates, load/init counters and has_finish_init. Managed receipts only read and validate these fields; they do not assign or normalize them. `tonumber` yields the original numeric value; readback accepts finite exact integral numbers without requiring Lua5's integer subtype. Exact source path bytes remain the `_script_map` keys. Mandatory console output consumes original gDebug:show_msg/print, separately from phase3 WriteGsLog.

## Ownership, budget and failure

Pre-adoption argument/target validation leaves caller-owned host/targets live on failure. Bind validates the complete target set; after successful Bind the scope owns it and the phase host. No completed partial scope can be upgraded by stamping missing dates or replaying oldSys.

Only the new lifecycle entry establishes a nested capability. Center-native nested calls require the same active center, a synchronous Send lease, exact current target path, and no already nested operation. Managed routing additionally validates the fixed20-call phase/order/current VM. Regular event entrypoints retain their active guards. The native exports are trusted internal ABI, not untrusted public script APIs.

Module execution borrows the actual center remaining-instruction pointer. Each module hook and nested center operation consumes that same budget; inner calls do not reset it. The pointer, stack and temporary date/RegIsolate callback closures are restored/removed before returning. An internal bounded factory only reduces the usual100000-instruction budget for focused checks.

Unexpected native, callback, logger or required-provider failures unwind native execution before retiring the entire scope, its four modules, all adopted external targets and the host. Earlier successful open-time persistence remains durable. Dependencies retired from a real callback are detected before a successful factory can escape. Inspection of a completed scope validates live original references; foreign/repeated adoption is rejected without taking the existing owner's targets.

## Validation and limitations

Driver98743 ended naturally with exit0: strict GCC `-Wall -Wextra -Werror` emitted no diagnostics; managed Debug build had0 warnings/errors;51 actual checks passed. See FIXTURE.md and VERIFICATION.json. Tests cover real source-produced fields, all four completion passes, same-owner retained references, fresh changing dates, shared-budget exhaustion, late fourth-module logger failure with prior save retained, dependency retirement, wrong-owner/rebind and normal disposal.

Earlier75793/14238 native compile errors and15952 snapshot subtype rejection remain local failed records, not passing evidence. The immutable final1357-file input table is retained locally, not uploaded as a large manifest. Publication must follow the full-target/oldSys batch and the daytime-calendar batch: native event_lua.c preserves its calendar ledger. Linux native validation is complete; Windows must rebuild the business native library for the new symbols and was not run on a Windows machine.

Day change remains a separate next consumer. The original retained-VM flow must invoke handle_on_new_date, fresh `_init`, actual optional callback lookup, open-time/dispatch operations and center date notification without repeating step3. The existing daytime-only restriction and original KSystemTimeTask-before-calendar Host boundary remain.
