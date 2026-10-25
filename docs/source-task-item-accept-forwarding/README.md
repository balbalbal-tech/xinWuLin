# Accept Item opt-in: per-leaf compiler forwarding

## Defect and narrow fix

`GsTaskSourceCatalog` checked each referenced condition before compiling its combined accept/finish rules. That first call omitted the trusted opt-in and item catalog, so the default `allowAcceptItems=false` rejected every synthetic Item accept leaf before the existing accept-only compiler could admit it.

One production line now forwards the same `ConditionExpressionsEnabled`, `AcceptItemAvailabilityEnabled`, and supplied `itemCatalog` as the existing combined call. The combined compiler remains the final phase gate: finish Item references, including hidden OR leaves and a leaf reused across both phases, remain denied. No consumer, receipt, inventory policy, identity algorithm, deployment binding, or consumption planner changed.

## Pure verification

- Independently compiled baseline: 29 checks; legal synthetic `0/0/10015` accept row rejected with `condition:Item:starter_condition_domain:row=9001` (defect reproduced).
- Fixed candidate: 37 checks; fresh trusted opt-in accepts that row and AND/OR/group variants; the compiled Item leaf and mobile capability remain present.
- Default false, finish (including unvisited OR alternatives), unknown key, quantity limits and extra executable fields remain denied. Ordinary profile cannot adopt the overlay or opt-in. Pure inventory adapter returns unknown for ordinary or mixed items rather than zero. Old receipt JSON remains unchanged and does not gain proof authority.
- Fresh source/definition identities agree; a stale source identity returns `mobile_task_v2_source_identity`, and constructing a whole stale catalog is rejected. Runtime world/save validation is not invoked; its unchanged source hashes are recorded separately in verification.json.
- Actual baseline and fixed Host Release builds: 0 warnings, 0 errors. A serial MSBuild invocation was used after an initial parallel build failed without diagnostics.
- Original source has 893 Item rows and **0 accept Item references**. Default and copied opt-in original catalogs both still admit only 261/262/263. Their complete admission/identity snapshots plus legacy receipt JSON are byte-identical before/after (1,014,891 bytes; checksum in verification.json).

Synthetic fixtures are explicitly NEW private content copies. Shipping resources and parent source are untouched. No original GS/Lua, listener, business store, live task, cold replay or gameplay execution was performed. This proves dormant configuration wiring only, not gameplay or new shipping admission.

## Re-run

Build `tools/source-task-configuration/item-accept-forwarding-check/ItemAcceptForwardingCheck.csproj` in Release. Run the resulting `Jianxia2.BusinessHost.Tests.dll` with four arguments:

1. Trusted `server-business/Online/StarterStory/Resources` directory.
2. A new, nonexistent temporary fixture directory (the check copies resources there).
3. `candidate` for fixed code, or `baseline` for the original call.
4. Output JSON path (also writes `<output>.parity`).

The executable needs the Host's `SourceItems/Resources` content beside it. Compare baseline and candidate `.parity` files byte-for-byte. Never run against a user world or alter shipping bindings.
