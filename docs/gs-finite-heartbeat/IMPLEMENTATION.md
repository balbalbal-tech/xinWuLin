# Opt-in finite ordinary held heartbeat

This overlay is layered after the frozen command-prefix, idle-continuation and heartbeat-maintenance overlays. It is not a replacement of those frozen trees. Original GS was not executed, loaded or emulated. This author performed no SDK, Git or Library operations.

## Public entry

`FiniteWalkAuthority.ContinueHeldFiniteHeartbeatAndApply(AcceptedCoreFrame, FiniteHeartbeatObservations)` is opt-in. Existing `ContinueHeldPrefixAndApply` retains its source prefix/action semantics and always reports incomplete full heartbeat, including TailPending. `FullHeartbeatCompleted` means only that this invocation reached a genuine source return, including same-frame, kind11 and other early returns. It does not prove a prior unsupported invocation was resumed: a same-frame retry may deduplicate at the already-written stamp, leaving the prior unfinished stage untouched. Inspect Prefix and BoundaryPc to distinguish early return from the ordinary completed tail. A private core is called while the new method's single nonreentrant owner guard remains active. No caller-provided prefix report or completion token can resume the new method.

Observations name the exact held object and expected pre-invocation root revision. The externally observed root address, global R, player lifetime/pool and player fields are immutable invocation inputs attested with provenance. The host must hold their backing stable for the complete serialized invocation; this implementation has no live host/player-pool adapter. Unknown is never default zero. RootAddress is used only to translate actual held `npc` reference tags into the exact numeric header topology; no source pointers are followed.

The prefix supplies the sole accepted frame. Maintenance explicitly reinterprets that source uint32 as int32 for native signed remainder semantics. There is no elapsed-time clock, new heartbeat or region deduplication.

## Same-owner source stages

1. Real 5aa094 prefix and post-dispatch selected callback on the canonical WalkState, raw FIFO and owned world.
2. Existing ordinary idle counter or walk application remains intact. Only the actual reached 5bc880 UnsupportedIdleRegen boundary may continue through the frozen idle plan and typed ordered application. The selected callback is not called twice, including a walk callback which changes action to idle.
3. Capture all maintenance structural observations from current held bytes, including real intrusive-list +8/+10/+20/+28 links, tree header, vectors and ring. Attributes/flags come from the post-action canonical WalkState. 18d4/18b4 remain in held backing; they are never maintained as duplicate live counters.
4. The frozen maintenance planner and independent revalidation prepare typed operations. Commit updates canonical attributes/flags or the narrowly typed held scalar route, in plan order. All source frame cadences are supported within the pure planner's observed profile. R=0 remains unsupported on divisor-use frames. Counter18d4 starts at actual2 and decrements with source wrapping rather than clamping.
5. Outer tail reads post-maintenance state, handles genuine player40000 early return, actual empty skill child, flag gates, trigger mapping and mandatory c1 mode0 store. It uses the owned current world's X-major trigger cell. Nonplayers never read player/map/skill inputs. Players require a bounded actual matching player slot, active+c nonzero (negative accepted), real child root index and empty17b0, same-root attribute owner and synchronized player flag2 versus c1 bit8. All six trigger values set4000; other values clear4000; every other bit is preserved. Equal c1 still stores at60acee and performs owner/player synchronization reads. No sender/networking/PC-pack reroute is introduced.

## Explicit NEW safety/observation adaptations

Each pure idle, maintenance or outer-tail stage uses whole-stage preflight. A refusal in a later stage retains every already committed prefix/action/maintenance effect, but makes no partial writes within the refused stage. In particular unsynchronized player flag2 is explicitly unsupported before the c1 store; native source would write c1 and player flags before its callback boundary. This ordering adaptation is deliberate and is not claimed as native rollback.

`ImportFiniteHeartbeatCurrentObservation(held, template14d0, expectedRevision, provenance)` is a separately named NEW current-observation import. It imports only an explicitly observed same-root attribute-owner pointer and template14d0 into canonical held backing and advances root revision. Constructor reset has null A+a90 and does not initialize14d0; fresh construction cannot supply these current facts. This import is not native606d74, does not execute its additional initialization, and is not a selected gameplay template, admission, or live readiness proof. Missing owner blocks the tail; the execution path never silently creates one.

The ordinary player finite subset rejects negative/null regions, nonempty skill state, timer1920>0, kind7 and unimplemented flag branches. Out-of-range cell coordinates retain the source trigger-zero result after verifying the actual region. Live player/template/host integration is explicitly unproved.

## Source and dependencies

Fixed source ELF SHA256: ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.
Frozen command-prefix manifest: 0e2f2b7e38be6181d72b89985a212a91c4627dab67a2ead4439643d026edfc47.
Baseline Authority45 main: 2834a4b63e4d06fcdb5088a9f494caf4b9b98552.

Exact supporting static contracts are command-boundary-contract, idle-continuation-contract, maintenance-gates, effect-maintenance-contract and heartbeat-tail-contract dated20261014. Idle sources compile into WalkStep to keep their internal prepared commits internal; HeartbeatMaintenance is an explicit production project reference. Independent test results are supplied separately; this note does not claim tests before their execution.

## Narrow movement-bit profile addendum

The frozen pure maintenance candidate admitted flags1448=0 only. This integration overlay carries one explicitly reviewed delta to FiniteMaintenance.cs: admit exactly0 or0x1000000. The real movement action establishes0x1000000; it must remain canonical, not be cleared to fit the old preflight. Complete maintenance source has mask4000 at5b079e passed to getter5b07a6, mask8 at5b3f77 passed to getter5b3f7f, and its only direct1448 read/write at5b14ea/5b14ff clears only80000. Thus1000000 follows the same finite maintenance branches and survives all writes. The outer tail tests80,1000 and400000, none of which are1000000. Other flags, including unknown/off-profile bits, remain unsupported. The earlier pure candidate is not modified. This is a proved narrow admitted-profile expansion, not a generic flags bypass or skipped maintenance.
