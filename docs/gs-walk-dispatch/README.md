# Finite ordinary command/action slice

This is a pure source-derived dispatcher candidate. It does not implement admission, a complete positive-index NPC heartbeat, a moving controller, terrain approval, displacement, occupancy, trigger scripts, a mobile notification, or a playable walk loop. No old controller is changed. No original GS was executed or emulated.

## Entry and authority

`WalkDispatcher.ContinueAtCommandBoundary(AcceptedCoreFrame, WalkState, CommandBoundaryEvidence)` consumes at most one raw record, then invokes the selected post-dispatch semantic action once. `WalkState.Queue` is the existing five-slot FIFO object supplied by the caller. No second FIFO, tick, time credit, or stamp is introduced. `WalkState.Snapshot()` and trace snapshots are immutable value projections, including a privately copied read-only attribute dictionary.

The evidence argument is a NEW caller attestation, not a proof generator. It must identify the same accepted frame/source ID and explain how this held root reached the original command boundary. The adapter must perform existing NPC stamp handling exactly once outside this module and must not register a second Hero update path. An accepted frame alone is insufficient. This module cannot validate an external pre-command heartbeat or its unrecovered tail. Repeated API calls are repeated semantic visits; it is not a deduplication layer.

All source values read by a supported branch must be explicitly known. `Known<T>.Of` marks known values; default means unknown. The attribute dictionary must contain each accessed index. Untouched unknown fields remain unknown. `SourceLocation.BaseX/BaseY` are externally supplied actual 5ffd12/6d99d0 results for the exact map/region/cell snapshot; the module neither computes nor guesses them. `PlayerRelation` attests a real lookup through the supplied positive owner index. It must never be a fabricated non-null player. This is a caller trust boundary, not a live map/player adapter.

## Recovered finite semantics

- Action0/1, exact semantic callback pairs, player flag138 bit200, known kind other than7; only command1/2 heads.
- Copy head to C, pop once, copy to D, clear158. Command2 with remaining Count>1 returns failure while keeping new C/D and old S. The old selected action can read the new target.
- Command1 checks explicit companion byte ff, resets18b0/18c4, installs action0/callback, updates S and notification disposition. Same-frame idle callback increments counter0 to1.
- Command2 A177<=0 resets18cc; finite mode helper requires A182==0. On-foot A99<=0 consumes without establishment after earlier writes. Positive speed enters establishment; C1 bit8 clear writesEFC=0 and checks explicit companion ff.
- Near resolver uses fixed1024 assembled coordinates, arithmetic right shift10 and signed-int32-representable square distance<256. It clears context10/14/1c, retains18 and direction. Return0 still installs/refreshes action1. Equality256 is unsupported non-near.
- Successful command copies S then records immutable `CommandNotificationRequested` or `SuppressedByPlayerControl` before `ActionInvocation`. This is an intent/disposition boundary, never a delivery/ACK or owner packet.
- Action0 counter<=180 increments once. >180 is typed unsupported regeneration. Action1 A[a8]&2 stops via the real finite stop prefix without a second idle callback. Otherwise mode/A177/high16-speed prefix reaches typed unsupported5bbd96. Near establishment is not inferred to mean action completion.

## NEW bounded policies and partial execution

Identity, action, kind and exact callback-pair profile checks precede dequeue. Unknowns/profile failures here are `UnsupportedBeforePop`, not native false readiness. Once popped, supported source writes are retained if a later branch is unsupported; no rollback, requeue, replay, or old-target restoration occurs. A C2 unsupported setter is reached after action/pair writes, before158. A182 nonzero is refused before entering that helper's bit write, even if a particular full helper branch could avoid recalculation. This conservative refusal is NEW. Unknown notification position can stop after S was committed.

A source dispatch failure still permits the action callback. An unsupported dispatch does not: stopping at an unknown program point is NEW fail-closed continuation policy. Unsupported after notification retains the successful dispatch status and separately reports action unsupported. These results must not be interpreted as atomic gameplay rejection or a completed heartbeat. Resolve missing evidence before arranging any separate new visit; do not replay the already-popped command.

No external callback/sink runs during the transaction. All trace events are collected as immutable values. Nonreentrancy is guarded; external queue access must also be serialized by the owner. Unexpected programmer exceptions propagate with any prefix already committed. Memory-allocation failure is not native semantics. The managed arithmetic domain explicitly rejects overflow-dependent coordinate/distance cases.

## Future step integration

This checkpoint deliberately exposes a typed `UnsupportedKind.ActionStep` at5bbd96 rather than an injectable success stub. A future separately tested planner must use this same authority, current C, selected speed and accepted event, plus explicit pool/root identity, map/overlay/trigger evidence. It must preserve any completed substeps and callback selection. Current step research is a separate artifact and has not been wired here.

## Reproduction

.NET8, offline NuGet feeds, serial build, no compiler servers. The project normally lives at `server/GS/WalkDispatch`. Override `GsActorCommandsProject` and `GsMobileRegionSamplingProject` with the corresponding pinned existing source projects. The independent tests normally live at `tests/GsWalkDispatch`; override `WalkDispatchProject` if a different layout is used. The test folder contains its clear-feed NuGet.Config and static byte verifier. Existing dependent projects remain unchanged.

`source-pins.json` retains fixed ELF SHA256 and the six relevant pre-existing C# SHA256/Git blob pins, with the original source manifest commit explicitly distinguished from the parent's current main. ASM copies use neutral filenames. Static instruction evidence is not an implementation test; consult validation separately.
