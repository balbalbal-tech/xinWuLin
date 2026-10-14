# Held-root command prefix candidate (2026-10-14)

Base: published WalkAuthority source checkpoint 2834a4b63e4d06fcdb5088a9f494caf4b9b98552, 45-file frozen overlay. This overlay changes only listed source/project files; unchanged dependencies come from the baseline neutral-validation root and original NpcFreshConstruction modules. No original GS binary was executed, loaded or emulated. No SDK/build/test was run by this implementation worker. Scalar attribute projection/import is restricted to the byte-evidenced fresh-reset memset0x7cc span; the gap word before the tree at0x7d0 is not inferred as an attribute. This is not a whole heartbeat or mobile adapter.

## Public API

- `FiniteWalkAuthority.BindHeldRoot(Recovered_NpcFreshConstruction, WalkInitialState, WalkWorldSeed, WalkRootSeed, HeldCurrentObservationImport? = null)`
- `ContinueHeldPrefixAndApply(AcceptedCoreFrame)` -> `HeldPrefixResult`
- `InvalidateHeldRegistration()` terminal NEW owner guard
- `DisposeHeldRoot()` serialized held resource disposal, idempotent

The existing unbound APIs remain available with their existing boundary attestation contract. All public `PrepareAtCommandBoundary`, `Apply`, and `ContinueAndApplyAtCommandBoundary` calls reject a bound held authority. Its only command/action entry is the actual held-root prefix. Enqueue is local FIFO storage, never recovered gameplay admission.

## One canonical owner

The factory uses the held construction's actual existing FIFO, not a new queue. WalkState owns one Data record. A trusted internal bridge resolves held current reads to that Data for source ID, kind, owner index, flags, counters, action/callback pair, position/context, source scalar attributes, C/D/S, EFC, trigger cache and FIFO current view. Untouched FIFO slots remain source-unknown rather than claiming CLR zeros as source initialization. A private source-knownness marker becomes true only after a complete six-word store, persists through pop/clear, and makes formerly written inactive slots expose their actual preserved bytes. Count/head expose the actual queue cursors. Map-base coordinates and player relation are managed observations, not invented native root byte fields.

All actual source stamp18e8 and EF8 timer state remain in the original held current store. Source counter18b0 increments modify Data and the held view immediately. Dispatch/action and movement Apply modify the same Data. Held range and dword APIs serialize whole reads on the identical queue gate; historical constructor snapshots intentionally remain historical. No position copy, secondary stamp, or public arbitrary-memory mutation callback exists.

Existing held entry, identity/index mutations and external Dispose are blocked after claim. Serialized public held reads remain available while live. Registration invalidation prevents all later source entry before mutation. Disposal invalidates registration and resources. The host must invalidate before changing actual registry/region membership; the finite root/world seed is an observation, not an implemented pool or an automatic lifetime monitor.

## Explicit NEW observation import

Without an import argument, the factory compares projected scalar bytes, including knownness, to held current bytes and refuses conflicts before claiming the world. An explicitly supplied nonblank `HeldCurrentObservationImport.Basis` opts into replacement of those current scalar observations, even if known construction values differ. This is NEW synthetic/host observation import, not native initialization, player admission, authentication or proof that a producer ran. The source identity/index/actual FIFO/stamp/timer cannot be replaced by this mechanism. The basis string records provenance only.

Fresh construction alone has index0, ordinary kind0, HP0 and null action pair. Tests that use later synthetic living observations MUST opt into the NEW import and must not describe their fixture as a source-admitted player. Real integration still needs independently recovered producers/admission.

## Exact prefix

Host accepted long frame is checked in1..uint.MaxValue before mutation. No silent truncation, independent timer, backward-frame test, catch-up scheduling or modulo-frame rejection is added. The original held entry retains equality dedup and stamp-before-kind/index/unknown behavior. A changed-frame positive-index result continues directly within that invocation; it does not re-enter stamped5aa094.

At5aa8be: flags200 source-return; flags10000000 action5 source-return or unsupported5aa907; low32 counter18b0 increment; A2 read and dead branch unsupported5aa992; flags138 bit2 legitimate timer skip; otherwise unsigned wrapped delta > period. A not-due timer does not read pointers. Due null-fa0 avoids reading fb0 and writes actual ef8 stamp at58b432. Nonnull fa0 and nonnull fb0 stop before unresolved virtual call58b41b with no timer stamp store.

Only a private reached token emitted after that prefix authorizes the dispatcher. It binds exact owner, held root, invocation, state and AcceptedCoreFrame object and is consumed once. No CommandBoundaryEvidence object is manufactured. The reached route reads/selects only the post-dispatch callback pair, allowing a source stop to replace the pair; null first word invokes nothing and does not require the adjustment word. Unsupported unknown/virtual pairs stay unsupported.

Same-frame replay hits the original18e8 equality return, including after an unsupported partial prefix. An upstream region sampler is not part of this method and must still run before every actual nonexpired semantic region visit. This candidate does not implement expiry/removal or a parallel Hero tick.

## Deliberate boundary

Completed finite dispatch/action, including successful movement Apply, returns `TailPending5aaada` and `FullHeartbeatCompleted=false`. Existing idle counter>180 remains explicit UnsupportedIdleRegen; the separate recovered idle contract has not been integrated in this checkpoint. No flags80, huge timer period, no-op callback, fabricated alive input, or maintenance substitution is introduced. Full ordinary heartbeat remains blocked by its actual tail recovery.

Evidence: /tmp/jianxia-gs-command-boundary-contract-20261014/COMMAND_BOUNDARY_CONTRACT.md and exact ASM/EVIDENCE.json; existing WALK_DISPATCH_CONTRACT.md and WALK_STEP_CONTRACT.md frozen with authority45. Read-only static inspection only performed here.
