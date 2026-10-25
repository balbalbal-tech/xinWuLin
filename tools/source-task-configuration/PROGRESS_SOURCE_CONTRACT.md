# Item / Killer / Trigger: recovered contracts and execution blockers

Status: read-only source-contract recovery. No runtime admission or mutation changes.

Pins: GS `5988037fa7f800370581c30c23d3b12a37655a9c`, reference client `10997606fbcb870f23762487239e6a5fa9f7db72`, current host inspection `a594960770f8e20b3ec2750d26ce72e9b6a2f5ee`. `progress-source-pins.v1.json` records exact URLs, Git blobs, byte sizes, SHA256 and encodings for 16 inspected inputs. Text-transport CP936 reconstruction was accepted only when its original Git blob matched. Original GS code was never executed.

## 1. Item is both a predicate and a separate destructive completion phase

`script/task/global_task/gtask_head.lua:1459–1470` defines check_item:

- condition cell 1: source condition ID; cell 2: Item.
- cells 3,4,5: genre/detail/particular (tonumber).
- cell 6: required quantity (tonumber).
- cell 7: source display name (tostring); the actual count query does not compare it.
- cell 8 survives in the raw row but this handler does not consume it; do not infer a new semantic from it.
- Predicate: GetItemCount(genre, detail, particular) >= quantity. The wrapper does not prove inventory-location scope, stack selection, binding/provenance matching or native numeric domains.

Do not put deletion in a read-only condition evaluator. Completion separately invokes `del_item_confirm` at `gtask_data.lua:370`, after IsTaskCanOver and before DeleteTask(...,1) and DoPrize. `gtask_head.lua:1544–1563` invokes DelItem for Item conditions, returning true only when the native result is 1. `1594–1603` replaces '&' / '|' with Lua and/or and evaluates those destructive calls with normal short-circuit semantics. Exp conditions may also subtract experience in this phase. Flattening to “delete every referenced item” or selecting an OR branch independently is not equivalent.

Cancellation/forced deletion is different: `1566–1590` invokes BigDelItem and replaces both operators with sequential statement separators. It first populates the condition cache through check(). These are not evidence that ordinary DelItem and BigDelItem have identical scope.

Blocking native contract: exact GetItemCount/DelItem/BigDelItem ownership/location domain, stack splitting, instance selection order, bind/expiry handling, partial failure effects, return-code domain, and recovery/restart behavior are not established by the inspected Lua wrappers or client serializers. The source visibly performs multiple mutations before task completion; no atomic rollback or receipt contract appears in this wrapper. Do not claim native atomicity or reproduce partial deletion accidentally.

## 2. Killer rows are not an authoritative count evaluator

`gtask_head.lua:1251–1253` check_kill() simply returns 1 and ignores the row parameters. The 470 Killer rows retain target/count/display fields for source inventory/presentation, but those fields alone cannot authorize progress.

Real completion additionally calls trigger_finish_state (`187–200`, `642–651`):

- active task slot s is looked up from slots 2968..2977.
- the second byte of task variable s+10 stores the number of triggers.
- task variable s+20 stores completion bits, one per trigger ordinal.
- zero registered triggers reports complete; otherwise every registered bit must be 1.

This zero-count behavior is source evidence, not permission to initialize missing trigger state as zero. No-trigger and missing/unloaded trigger configuration are different states. Existing 26 absent main expression cells remain absent.

## 3. Trigger registration, source table and callback producer

`gtask_head.lua:1609–1629` create_trigger takes the first three parameter cells. It reads current task from temp variable 201, locates active slot s, increments byte2 of s+10, and creates custom ID `4000 + taskId*10 + previousCount + 1`. It passes CreateTrigger(tonumber(value1), tonumber(value2), generatedId, 1). Its third input is checked against nil, then shadowed by the generated custom ID. Empty string is not Lua nil. Do not treat that source cell as a custom-ID override. Type1 additionally calls ContinueTimer, but no numeric type1 Trigger prize row occurs in this pinned table.

For numeric type0 source rows, `settings/trigger/kill.txt` fields are:
ID, EventType, TriggerType, TargetName, TargetMap, TotalCount, ScriptFile, ScriptFunc.
Preserve empty target/map/count, source line and duplicate IDs. This recovery does not assign undocumented meanings to EventType=0 or TriggerType=1.

The producer is the native trigger engine, not a generic NPC-name comparison in the task evaluator. `gtask_head.lua:625–639` callback reads the running trigger custom ID, decodes ordinal as modulo10 and task ID from the remainder, locates the active task, sets bit ordinal of s+20, then removes the running trigger. Native threshold accumulation and event attribution occur before this callback and are not implemented by this Lua function.

`remove_trigger` (204–216) iterates derived custom IDs and removes them. No active-slot match in callback leaves s=0 before writing its offset; this is an unsafe source edge, not a behavior to copy into the reconstruction. Ordinal10 would collide with the decimal decoding scheme. The source table's direct per-main-phase lexical Trigger references peak at four; callbacks/scripts can still create additional triggers, so that observation is not a global runtime bound.

## 4. Concrete source joins and contradictions

Full source read: 1,870 condition rows (893 Item, 470 Killer), 1,648 prize rows (512 Trigger), and 800 numeric kill-table rows. See the machine-readable finding file for complete contradictory candidate rows.

- 482 Trigger prize rows have type cell '0'. Every referenced kill ID has at least one row; 18 references are ambiguous because IDs 6000..6017 appear twice.
- Three duplicated IDs conflict: 6003 selects SW_LGJG_Trigger versus gt_trigger_callback; 6012 selects SW_WXZZHF_Trigger versus gt_trigger_callback; 6017 has target 天阴教密探 versus 红莲山贼 (and an empty TotalCount). Other duplicate pairs happen to match, but native duplicate-selection behavior is still unproved.
- 30 Trigger prize rows use a nonnumeric target name in the type cell. Example source prize5210 is Trigger / 山贼喽啰 / 6026 / empty. The inspected wrapper converts the first value with tonumber, yielding nil. No alias/type repair is authorized by that observation.
- Existing task273 source chain is explicit: main line228 has finish condition825 and accept action706; condition825 line775 says Killer / 新手练功木桩 / 3; prize706 line599 says Trigger / 0 / 1806; kill1806 line497 says target 新手练功木桩, total3, gtask_head.lua / gt_trigger_callback. The current task273 training simulation has its own explicit NEW receipt/profile constraints and does not prove generic kill attribution.

## 5. Callbacks can do more than complete a bitmap bit

`trigger.lua` is not uniformly a wrapper around gt_trigger_callback. For example KillN_WMYS_Trigger (174) can grant an item, SW_HMSZ_Trigger (480) updates task3521 until a threshold, and other callbacks spawn NPCs, apply randomness, show dialogue, or invoke additional script modules. TSDL_Trigger (126) implements special-drop processing and removes/recreates its own trigger. Never collapse every ScriptFunc to the standard completion callback.

`trigger_login.lua:7` resets selected task variables on login; `trigger_time.lua:7` and `trigger_leave.lua:7` remove related triggers and fail escort state. These files show lifecycle side effects, not a complete generic persistence/replay protocol.

## 6. Reference client is a serialization/presentation witness only

Inspected Assets/Scripts/Assembly-CSharp/Data files at the pinned reference client:

- QuestCondition.cs serializes conditionType, IDs, quantity, args, flags and navigation reference.
- QuestItemReq.cs serializes isDestroy/isRefund/isBinding.
- QuestItemReward.cs serializes extra/binding/chance.
- QuestObjInst.cs serializes object type and ID.

They do not establish GS native item-deletion scope, kill-event ownership, table duplicate policy or server durability. No GS source IDs were joined to client IDs by name or resemblance.

## 7. Implementation-ready boundary and receipt requirements

Ready for a read-only configuration plan: preserve complete source row and origin; resolve each Trigger type0 reference to ALL kill candidates; retain raw type, target, map, total-count and callback script/function; attach explicit unsupported/ambiguous diagnostics. Link condition, prize, kill-table and callback evidence by exact source IDs/paths, never by NPC display name alone.

Before execution, the implementation must obtain or explicitly label NEW contracts for: authoritative kill producer and owner/team attribution; stable event identity and repeat suppression; trigger-instance generation/active-slot association; progress persistence and restart; callback side effects; cancellation/late-event races; native item selection/consumption and failure atomicity. Required future receipts would have to bind owner+generation, task+source catalog, action/condition source ID, source-row identity, event/operation identity, before/after revision and exact item-instance or trigger-instance changes. This is an engineering requirement, NOT a recovered original receipt format.

Current mobile item grants already use a separate proven reconstruction contract: operation/request digests bind catalog, owner/generation, task/action IDs and source arguments; StageTaskGrant observes inventory, validates source authority/receipts, returns a cloned proposal, and the task owner publishes inventory and its receipt with other task changes. Ordinary GrantWeapon mutates the private proposal with a fixed pinned weapon and its existing effect record. A common plan must preserve those adapters and action order; reusing mobile preflight output as an ordinary mutation/receipt would not be justified.

Stopping boundary: no generic Item consumption, Killer counter or Trigger execution was implemented. The inspected original scripts determine the configuration/dispatch shape but not the missing native producer/deletion contracts. This source-only pass therefore ends with explicit blocked execution rather than invented semantics. No functional tests, listeners, desktop or original binary use occurred.
