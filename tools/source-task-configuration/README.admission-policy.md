# Current admission-policy data

This is NEW reconstruction admission policy, not a claim that the GS source allows only two task variables or one statistic. The GS tables remain preserved in full. The original source revision is recorded to identify the source family against which this host policy was established.

`current-task-admission-policy.v1.json` owns only:

- Current variable IDs3359 and3378.
- Current statistic name `MainTask_New1B` with amount1.

The action compiler, condition compiler and MobileV2 capability checks now query one immutable policy reader. Condition-variable and statistic raw text retain their original canonical lexical restrictions; action-variable parsing still happens first and retains its existing numeric lexical acceptance. Existing diagnostic codes and all surrounding parameter/tail/assignment-mode checks are unchanged. Statistic output uses the validated source amount instead of repeating a literal1.

The resource is embedded as `StarterStory.CurrentAdmissionPolicy` and checked against an exact SHA256 before strict schema parsing. It is not selected by saves or clients, and editing the copied loose file does not change execution. Changing the resource requires an explicit code-pin update and new review; the current accepted IDs and values do not widen. The reader snapshots bytes, bounds resource size, checks duplicate/unknown/missing properties, and retains its sets privately.

Excluded deliberately: source row kinds, bitmap1240 and initialized-word restrictions, level/slot/item-key domains, legacy261/earned10 wire compatibility, reference/row/character budgets, source-item grants, task-specific mutation/receipt code and ordinary/mobile profile differences. Those are not gratuitously converted into configurable knobs.

The offline parity CLI compiles each original condition/prize row separately and emits accepted compiled data or the unchanged denial code. Its inputs are exact-SHA-checked original tables. It uses the existing friend-assembly name only for internal compiler access; it is not a gameplay test runner. Compare baseline and candidate emitted bytes. This source-compiler comparison does not claim all1272 tasks are runnable, does not invoke evaluators or mutations, and does not execute original GS.

Host resource integration is a separately coordinated shared-project change; publication must include the exact resource name once. No current catalog/save identity changes are needed because the pinned policy reproduces the existing predicates exactly.

Validation: the actual isolated Release Host builds with zero warnings/errors. Baseline and candidate serialized results are byte-identical for1870 condition rows,1648 prize rows and30 lexical boundary cases. Individual accepted-row counts136/93 are compiler coverage, not runtime task counts. Full gameplay testing remains deferred.
