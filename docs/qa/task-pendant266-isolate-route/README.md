# Excluded candidate: original gtask isolate talk registration

This leaf follows 5d26d0f6d and narrows one plausible event-center route. It does
not establish that all possible global-task hooks are absent. No runtime profile,
Store, task permission, source switch, original Lua or reward was changed/executed.

## Authenticated new sources

Three original files at GS commit
5988037fa7f800370581c30c23d3b12a37655a9c were retrieved through Git blob responses.
The retained bytes reproduce each original Git object ID exactly:

- isolate/functions/gtask/main.lua: 65491eb59183e99ad8961743a822f2479a375c34
- isolate/functions/gtask/handler.lua: 286eb0668ae13c4fc49fa1e2f087e50e2d3c47bf
- isolate/functions/gtask/talk_event_config.lua: 0a5922c449aa4596cecabbda15c0843875c2c5c5

All paths have the `script/` prefix. Exact URLs and SHA256 are in the pin file.
Original encodings/CRLF and trailing whitespace are preserved for blob identity;
these data files are not normalized or interpreted as executable task authority.

## Actual configuration chain and its limits

1. The retained original function_list comments out the entry for
   isolate/functions/gtask/main.lua. A commented row is not a module registration.
2. That main includes handler.lua and talk_event_config.lua, but its
   on_add_watches body also comments out fn_reg_talk_events(). The function exists
   but is not called by this callback in these exact source bytes.
3. The talk table's active rows name tasks 433, 436, 445, 453 and 460. Commented
   task446 is not counted. This is not the starter261–267 task family.
4. If called from some other proven path, fn_reg_talk_events would select
   event_npc_talk for string keys and event_item_talk for numeric keys, then call
   isolate_watch_event with its table parameters. This conditional source path
   does not prove runtime registration.
5. The handler dispatch first checks check_cur_task(nTaskId)==1 before invoking
   the configured handler. Merely having a configured item/NPC is not acceptance
   of that task, and no 261–267 row is synthesized.
6. None of these three exact files directly names npc_talk.lua. This bounded
   result cannot prove absence of another dynamic, mission or native hook.

Thus this candidate route cannot close the earlier gap from event_npc_talk to
`global_task/npc_talk.lua`, nor explain the latter's `1`/`nil` fallback. Those
remain unresolved, and 266/267 remain disabled. Sex1/2, exact prerequisite item
and completion conditions, full item+XP rewards and same-root authority also
remain required; reviewed Unity1267–1269 progress cannot replace GS261–267.

## Validation

The Python verifier checks full hashes/Git objects, four changed-file negatives,
the exact commented entry/callback and active table row IDs, plus dispatch
anchors. It is a pinned source assertion tool, not a general Lua interpreter.
No C# build, native execution or player flow is claimed. The original guard is
unchanged at 120s/1024MiB group/768MiB process.

    python3 tools/task_sources/review_pendant266_isolate.py
