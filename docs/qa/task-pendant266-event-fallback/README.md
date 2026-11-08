# Original event-center NPC fallback boundary

Follows d6fe71f8e (native event emission). This is static source validation only;
no Lua, GS, Host, Store or reward operation was executed. Original 266/267 remain
disabled. Source files are already retained in the original player-event corpus;
this leaf pins their complete bytes, without modifying or copying them.

## Exact source branch

`event_def_ks.lua:60` defines `event_npc_talk` with converted data
`{szName,nMap,nIndex}` and two selection keys. In `event_impl.lua:718–735`, the
selection recursion reaches `_trigger_npc_talk_event` even for the no-watcher
branch. The exact installed event-center/VM and live conversion inputs remain
runtime prerequisites, not proved by these text checks.

`event_impl.lua:778–807` first checks new-date handling. The target index is
`data[3]`. With registered watchers it either dispatches the sole watcher when
there is no object script, or offers watcher choices and an explicit ordinary
NPC option. Without watchers it calls `_npc_talk_main(nIndex)`.

`event_impl.lua:856–873` performs the ordinary NPC continuation:

1. Call `TriggerMisEvent("event_talk_npc", GetNpcName(nIndex), nIndex, prompt)`.
2. Return early only when `bRet` is truthy **and greater than zero**.
3. Otherwise obtain the actual target's script via `_get_obj_script`/GetNpcScript.
4. For a missing script show the original no-interest dialogue and return.
5. For a present script set that exact player script and SendScript2VM `main()`.

This branch neither names nor directly invokes `global_task/npc_talk.lua`.
Its mission-event `bRet > 0` test is **not evidence** about the global task
script's `1`/`nil` return. The Lua emitter's return and the native event function's
local-zero return are also separate boundaries.

The retained `original-isolate-init/function_list.lua:18` entry for
`global_task/gtask_event.lua` is commented out. This prevents treating that line
as an enabled registration in this initialization list; it does not prove that
all task interceptors or registrations are absent elsewhere.

## Still missing before admission

- The specific installed hook from native/event/mission machinery to the global
  task script, and the actual handling of its `1`/`nil` result.
- Any relevant mission-watch installation and dispatch state for the selected
  source NPC, including its system switches.
- Authenticated live target/position/reachability and valid 264/265 completion.
- A fresh GS authority domain owning active tasks, completion words, variable3359,
  reward item identity and XP atomically. Schema16's Unity guide receipts and old
  Adventure long item IDs cannot be substituted.

The source verifier checks complete hashes, changed-source negatives, exact
branch anchors/order and the commented initialization entry. It does not emulate
Lua control flow or assert successful gameplay. Run under the unchanged QA guard:

    python3 tools/task_sources/review_pendant266_event_fallback.py
