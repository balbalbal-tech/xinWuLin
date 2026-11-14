# ExTask prerequisites: prove the relation, do not infer it from numbering

This note audits six preserved GS-source files at `xinWuLin@1fd4153db4ac338fa267ed3fe2a130929643b1d0`. Their local bytes match the fixed Git blobs in `source-pins.json`. It is a static source comparison, not a run of the original task engine or an acceptance test of the reconstructed server.

## How the prerequisite is actually selected

The main table chooses a condition row. Task 294's row (main table line 249) names condition ID 1; condition-table line 3 identifies that condition as `ExTask`. In `gtask_head.lua`, the condition dispatch table maps `ExTask` to `tGtCondition.check_ex_task` (line 1497).

That function (lines 1237–1249) reads the current task ID from the temporary task variable, rejects ID zero, and calls `check_taskid(currentTaskId - 1, 1)`. The admission path first sets that temporary task ID before evaluating the selected condition (lines 469–470). Thus task 294's selected prerequisite really checks task 293. Merely seeing adjacent numbers would not have established this: other main-table rows can select different conditions.

The second argument matters. `check_taskid` (lines 1163 onward) distinguishes completed, not accepted, and accepted checks. Argument 1 checks the completion bit. Argument 0 also checks the current-task list; argument 2 has the accepted-task path. Consequently an accepted-but-unfinished 293 does not satisfy 294's `ExTask` condition.

The completion lookup groups 31 task IDs per task variable, maps a zero remainder to bit argument 31, and uses the `tGtTaskID` list. The inspected list and arithmetic put task 293 at task variable 3017, bit argument 14, and task 294 at the same variable, bit argument 15. These are the Lua API's bit arguments; this note does not infer an unrelated wire bitset layout from them.

## What the task-294 row additionally establishes

- The named issuing NPC is 玄明 and the named submitting NPC is 伙工头. A name in the table does not prove a currently loaded client NPC instance, location, path or interaction binding.
- The acceptance reward selects prize 257, whose row is `Tv`, variable 3360, amount 1. The finish reward selects prize 246, whose row is `Exp`, amount 20. These are separate acceptance and completion stages, not two grants at one UI click.
- Both capacity fields contain `3;50`; the task engine parses those fields and calls its room/weight helper at the corresponding stages. A reconstructed implementation must check authoritative current capacity rather than infer eligibility from a stale task-list display.
- The finish-condition field is empty. That does not itself call the finish action or grant experience when the player approaches the NPC. The engine still has explicit finish-dialog/action paths. The cancellation and skip entries are both `-1` in this row.

## Reconstruction boundary

For a new task-294 transaction, a complete retained 293 completion record is the appropriate prerequisite, not a local UI label, acceptance flag or a guessed numerical sequence. The reconstructed operation must preserve request replay, current ownership and capacity checks, acceptance-variable change, completion experience and the ordered task history. It must not rewrite the earlier task's birth record or manufacture past completion when the feature is enabled.

The six files establish the generic condition and table-reward relation above. They do not establish all possible NPC-specific scripts, original scene behavior, networking or commercial-server side effects. A NEW contact bridge should be identified as such. Neither the existence of this source note nor a successful type compilation means that task 293 or 294 has been published or accepted end to end.
