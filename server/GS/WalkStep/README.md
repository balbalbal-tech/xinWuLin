# Finite GS walk-step planner

This checkpoint plans actual finite source walking semantics; it does **not** apply movement to a live root, activate a world, wire a mobile protocol, run a heartbeat, or execute/emulate GS. `WalkState` remains the only existing mutable actor authority. The planner never changes it or its raw FIFO.

## Entry and integration boundary

Call `FiniteWalkStep.PlanAt5bbd96(snapshot, world, evidence)` only after the finite dispatcher reached its `UnsupportedKind.ActionStep` boundary for the same immutable snapshot. `WalkStepEvidence.DispatchVisit` must match that boundary and its last trace snapshot. The dispatcher has already performed the selected action1 prefix, mode clear and speed selection; this planner does not repeat those writes or select another callback.

The input world is an immutable, explicit observation: region origin, all 512-entry planes with null meaning unknown, provenance, identity and revision. Static barriers and trigger DWORDs are X-major; byte occupancy planes are Y-major. Required supplemental root observations include its positive +0c pool index, pool slot/root identity, context-owner/root identity, actual occupancy ownership and +110c cache. They remain evidence rather than an additional mutable actor. These attestations are not proof of map/actor provenance or a substitute for admission.

A successful `StepPlan` contains:
- The exact expected root snapshot, root identity/revision and world identity/revision
- Ordered proposed root, occupancy and trigger effects in `Trace`
- Final proposed root and trigger cache, successful substep count and terminal disposition

`CanApply` means the plan has no unsupported branch. There is intentionally no apply method. A future owner-gated adapter must validate all identity/revision/snapshot preconditions under the same serial actor/world lock, prevent duplicate frame application, and apply once. It must reject stale plans without mutation. It must not turn this immutable planning shadow into a second live actor/world authority. No statement that authority was mutated or gameplay integrated follows from a successful plan.

## Source semantics implemented

- On-foot action1 after its actual dispatcher prefix; A177==0, A182==0, A[b9]<=0, A[c2]&1==0, known player/no-companion relation and known kind other than4/7
- Selected current-C operand3 unsigned high16 speed, otherwise A99; nonnegative speed; >32 clamps31, 32 splits31+1, zero makes no substep but performs final source flag writes
- Fixed1024 coordinates, arithmetic native-unit truncation, strict near-distance-square <256, literal 64-entry X/Y tables, binary32 conversion before sqrt/truncation, source tie-breaking
- Existing `Recovered_MovementProbe` query against the same shadow overlay which preceding planned substeps updated; query occurs before occupancy removal
- Offset writes, mode0 old-cell remove even when unchanged, X then Y commit normalization with **>32768**, then new-cell add; probe retains source **>=32768** normalization
- Source occupancy saturation/return values and explicit known flag138&400 skip branch
- Destination known-zero trigger query after every successful substep, including cache reset from nonzero to zero
- Real near0 preserves earlier successful substep effects and near context/direction writes, then source stop counters and idle action selection; no same-frame idle invocation and no target snap
- End flags set1448&1000000 and clear1448&400 only if every substep finishes; these are distinct from flags138&400

`SourceDirectionMath` exposes finite pure arithmetic helpers for independent literal tests. Quantizer input outside squared-distance<2^24 throws `ArgumentOutOfRangeException`; the planner converts arithmetic-domain failures to typed Unsupported. Native process-wide FP mode is not inferred; the bound makes int-to-binary32 exact.

## NEW safety policy and domain restrictions

The planner executes only managed recovered semantics on a private shadow. Any unknown, obstacle or nonlocal branch discards **the entire planned 5bbd96 portion**, including hypothetical preceding planned substeps. Unsupported returns the original input root/cache, an empty applicable trace and zero committed/planned-success count. The already committed dispatcher prefix is retained externally and is explicitly not rolled back. This transactionality is NEW hosting policy, not native rollback.

Conversely, a supported source near0 is not Unsupported: all preceding successful substeps remain in the applicable plan. A speed32 move from native x64 toward x80 can finish at x95, then near-stop without snapping. The `StoppedSourceFailure` enum value is reserved for future recovered non-near source-failure coverage; this local clear/near profile currently emits no such outcome. A known source255 requires a nonlocal probe and therefore reaches NEW CrossRegion refusal before querying in this profile, rather than a fabricated source failure.

Targets use a half-open same-region native-unit rectangle [originX,originX+512) × [originY,originY+1024). Both probe and commit must stay in-region. The whole rectangle must fit fixed1024 int32 arithmetic. Profile observations are required up front even when speed0/near would avoid a corresponding native read; this is an intentional finite admission restriction. Unread map cells may remain unknown. Traversed commit trigger cells must be known zero, regardless of whether a nonzero cache would have suppressed a repeated script.

No obstacle steering, cross-region tail/list/player effects, generic occupancy inverse rollback, mounted walking, type4 activation, positive-speed accumulation, A[b9] positive callee, A182 recalculation or nonzero-trigger scripting is implemented. No fake callbacks or unknown-as-zero defaults are present.

## Trace granularity

Trace is a managed semantic plan, not an instruction emulator. PC names an actual relevant source instruction/block/callee entry; some grouped writes (near context, stop counters, action pair) share one event. `BaseX/BaseY` in `SourceLocation` are cached 6d99d0 projection values, recomputed after normalization to keep subsequent substeps consistent; their update is derived bookkeeping, not a new native root field. `DirectClearProbe.SourceReturn=1` is the resolver return, while its `Probe.SourceCode=0` is the existing terrain kernel return. `SourceStepReturn1/0` are separate step returns. Trigger query and changed-cache write are separate events. An unchanged zero cache has no write event.

## Validation status

Independent Debug and Release runs each pass 7,278 checks across 75 finite plans; both builds have zero warnings/errors. Production-relative default project references were used in a neutral root with exact published dependencies. Full-ELF read-only evidence verification passes 20 ranges/7,935 bytes and 528 table/pointer bytes. Five fixture tamper cases, one ASM tamper case, and a compiled-runner fixture-tamper negative all reject. This validates planning semantics only. The original ELF is never executed, loaded or emulated. Source evidence derives from ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf` and the static contract in `docs/gs-walk-step`.
