# Independent held-root command-prefix tests

These are synthetic managed fixtures and static source-byte assertions. They neither run/load/emulate the original GS nor prove native admission, world liveness, or full NPC heartbeat completion.

The positive integration uses actual existing `KCoreServerShell.Breathe`, `AcceptedCoreFrame`, source held-root entry/stamp, finite alive prefix, private dispatch token, dispatcher, selected callback and actual same-root `Apply`. Only edge mapping cases fabricate an explicitly labelled `CoreBreatheResult` to exercise the new checked host/source32 boundary without billions of clock iterations.

## Run

Overlay these tests and the implementation candidate on the full neutral dependencies. Run SDK only through the root's single validation gate. The test project defaults to `../../server/GS/WalkStep/GsFoundation.WalkStep.csproj`; `GsWalkStepProject` can override this reference. Build/run output is isolated under `runtime/gs-foundation/command-prefix`.

Static-only source validation, requiring no SDK:

    python3 -B verify_evidence.py

The default evidence location is the bundled `evidence/EVIDENCE.json`; an optional directory argument can select another exact source-data snapshot. No executable is bundled.

Pins cover four complete byte ranges and eight independently fixed instruction anchors. Hashes pin provenance, not behavioral equivalence. The contract's ELF digest is checked against evidence metadata; this script does not claim a fresh hash of the original ELF.

## Coverage

- Real Breathe to entry, due fresh-null AI timer, command, callback and actual authority movement; old occupancy remove/new occupancy add; retained notification before movement.
- Every available overlapping current byte view: identity, flags, kind, action/callback pair, counters, attributes, position, movement context, C/D/S.
- Equality-only stamp suppression; entry stamp before kind/index; invalid/special kind stops; separate signed nonpositive-index source entry.
- Source flags200 and special10000000 paths; low32 counter overflow; dead/unknown HP preserving committed prefix and preventing replay.
- Actual flags138 bit2 skip; unsigned wrapped timer difference; strict-greater equality; skipped timer avoids unknown callback reads; due null fa0 avoids unknown fb0 and writes ef8; unresolved/unknown nonnull callback does not invent stamp.
- Checked host/source32 range; aliases blocked; caller-built CommandBoundaryEvidence cannot authorize bound operation.
- Opaque token has no public constructor; isolated test-only reflection checks owner gate, foreign owner, different accepted-event identity and single use. Those token fault injections never dispatch gameplay.
- Post-dispatch repaired callback selected; null pair skips without reading action/adjustment; unsupported callback remains unsupported.
- Empty FIFO still invokes selected action, backlog consumes exactly one command; repeated semantic region sampling continues while source stamp suppresses duplicate action.
- Explicit NEW observation import required to replace established fresh current fields; failed reconcile does not claim root.
- Invalidated/disposed ownership rejected before source writes; compact held storage projects same current state.
- Frames8/9/18 explicitly stop TailPending5aaada. FullHeartbeatCompleted remains false. The existing idle181→182 maintenance boundary is deliberately unsupported, never silently reset.

## Excluded source domains

The unchanged stable sampler explicitly rejects expiry-bearing subjects; native expired nonplayer removal/player bypass cannot be behaviorally asserted through that module. Prefix does not claim region lifecycle recovery. Nonpositive index uses the real unbound source-entry method because safe bound ownership deliberately requires a positive valid index.

Full post-action maintenance, idle182 regeneration continuation, virtual AI callbacks, and original live server/player admission are not closed by these tests. A successful finite prefix must not be reported as full gameplay acceptance.

## Validated result (2026-10-14)

Serial offline .NET8 validation, normal relative project bindings, Debug and Release:

- Command prefix:23 cases/494 assertions each
- Existing authority:27 cases/510 assertions each, unchanged
- Existing dispatcher:225 assertions each, unchanged
- Existing step planner:7278 checks/75 plans each, unchanged
- All eight final builds:zero warnings/errors
- Static pin validator:4 source byte ranges/8 literal instruction anchors
- Existing authority/step fixture verification and step fixture/ASM tamper negatives pass

Two test-plumbing corrections preceded these results: the command fixture named Tail conflicted with a method of the same name, and the repeated-sampling fixture needed source-valid initial cursor1 to sample visits1 and3. No production fix or assertion relaxation was used for either. A harness output-path correction accommodated the unchanged dispatcher test's tests/.../bin layout.
