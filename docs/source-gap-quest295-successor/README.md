# Quest 295: source semantics and NEW implementation boundary

Independent source review, 2026-11-14T23:11:43.419959+00:00. Repository baseline: `061f0d98e6678353d65ba30150adfbe2c7c964b3` on main, which does not contain an integrated task295 feature. This review examines an independent, unintegrated draft as of that timestamp. The six original files are pinned in [SOURCE-PINS.json](SOURCE-PINS.json); their SHA256 and Git blob IDs were independently checked. No original Lua, persistence transaction, application or native engine was executed.

## Original evidence

- `gtask_main.txt:250`: task295, Huogong -> Xuanming; Ex_Condition1; no finish condition; Task_Action257; Task_Prize246; both Action_Room_Weight and Prize_Room_Weight are `3;50`; cancel and skip are -1.
- `gtask_condition.txt:3`: condition1 dispatches ExTask. `gtask_head.lua:1237–1248,1491–1497` invokes `check_taskid(currentTask-1,1)`, so the predecessor is completed294, not any prior accepted task.
- `gtask_prize.txt:177,188`: prize246 requests20Exp; prize257 increments task3360 by1. Source alone does not impose a 2→3 origin constraint.
- Two `3;50` fields are separate accept and finish capacity reservations, not double rewards.

- `gtask_head.lua:119–152` clears the active task and auxiliary fields at finish/skip, then for task flag0 computes `ceil(task/31)` and bit `task mod31` (zero becomes31). For295 this is table10/bit16; the candidate maps that to task3017/mask32768. This is a completion bit, not a durable receipt.
- The six inspected originals do not establish a task295-specific `NextTask` implementation or automatic acceptance of296. `globalfunctions.lua:123–132` only exposes `gf_Talk(fnNextTask, tbMsg)` forwarding a named dialogue callback to `Talk`; a callback parameter is not evidence of a full successor quest transaction. Task295/296-specific dialogue and asset inputs beyond these six files have not been verified; no equivalence is inferred.

## Current isolated candidate

The draft contains planning and transaction-related source, but is not integrated. The finite fresh chain requires counter2 and adds1 to3 at acceptance; completion retains3 and requests capped20Exp. This origin restriction, shared293 birth authority, durable receipt replay, atomic whole-root publication and Unknown fencing are NEW policies, not recovered original execution guarantees.

The catalog locates unique task/prize/condition IDs and retains bounded reads and required semantic fields; loaded byte digests are audit-only. Historical source-version and receipt identities remain distinct from resource admission.

## Publication and acceptance requirements

The published baseline `061f0d98e6678353d65ba30150adfbe2c7c964b3` contains no integrated task295 feature. The independent draft may continue changing after this review; source wiring alone is not evidence of a successful compile or runtime acceptance.

Before publication as a functional295 chain, verify acceptance's zero-balance checkpoint and the real completion event at all three XP consumers: LiveRabbitPolicy, Quest283Transactions.Models and Quest283Transactions.SkillCompatibility. Verify that existing293/294 validators permit counter3 only with a fully validated295 suffix, preserving every prior validator. Verify whole-root registration, Host/UI, field integration and prefix-retention paths against the exact candidate being released. A standalone BalanceCheckpoint class or source-only wiring does not establish these checks.

No new295 compile, transaction, native or online acceptance is established by this review. This document records the source comparison and remaining gaps, not a completed-feature or original-runtime equivalence claim.
