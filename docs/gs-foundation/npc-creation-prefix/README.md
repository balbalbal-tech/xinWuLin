# Actual owned NPC creation prefix

This finite module composes the published real cold/compact NPC pool, same held root
index and identity operations, actual held identity-counter stores, and the actual
identity registry. It stops at an exact unimplemented call boundary. It does not
return a completed NPC creation, execute template/world/script/AI work, or confer
network authentication, activation, scheduler or original-startup authority.

Namespace: `Jianxia2.Server.GS.Actors`
Project: `server/GS/NpcCreationPrefix/GsFoundation.NpcCreationPrefix.csproj`
Published dependency baseline: `b881fbb3d738b44e6d3ad298bb8e277db8b05990`
All 56 source/project/reader dependency hashes are pinned. No shared file is changed.

## Exact normal source order

The finite target is `0x4ca9f6`, not its whole caller or all later creation stages.

1. `4caa14/4caa1b` gets the NPC pool at `g_GlobalVariable+12a9e8h`
2. `4caa2c -> 4d5220 -> 4d5f80` reserves an index. The wrapper's nonnull output
   argument receives the actual table entry at `4d5267`; its zero-index branch
   writes a null output at `4d5270`. Managed reservation uses the same actual held
   pool root, not a reconstructed object or a caller-provided root/freshness flag
3. On a nonzero index, `4caaa6 -> 5ae3ee` sets the same root's index/owner fields
4. `4caab2 -> 4cbb32 -> 4b3b5e` advances the shared source identity counter
5. `4caac2 -> 4d4878` stores the returned DWORD into that actual root's `+8`
6. `4caace -> 4b9eca` reads the root's identity back as the mapping key
7. `4caaeb -> 4d4c58` accesses the actual unsigned-key registry. `4caaf3` then writes
   the allocated index through its mapped-value slot, including on node reuse
8. The source prepares the call at `4cab1a -> 5ad3f6`: this same root, template id,
   subworld index, requested kind from stack argument `rbp+20h`, and an int flag
   equal to one exactly when template id is `-1`

The implementation stops **before** step 8's callee executes. `PendingTemplateCall`
exposes those prepared values and the actual borrowed root as a readonly value.
It is not a callback, template result or permission to activate the root. A template
id of `-1` is not assumed to make the callee empty: the original later still accesses
`g_NpcTemplate` and other state. All eight raw creation operands are retained as
explicit int32 values; they are not applied as world/position/kind writes by this slice.

### Receiver and global fields are different bases

On the proved fixed-NPC loader path, `6ce61b/6ce622` passes
`g_GlobalVariable+28h` to `4ca85e`. That same receiver is forwarded by
`4ca8d2 -> 4cb242` and `4cb2dd -> 4ca9f6`.

- The registry is `this+12a880h`; on this fixed path it is therefore
  `g_GlobalVariable+12a8a8h`, not `g_GlobalVariable+12a880h`
- The NPC pool pointer is independently read at `g_GlobalVariable+12a9e8h`
- The identity counter is independently read/written at `g_GlobalVariable+12ef0ch`

`4cbb32` supplies `g_GlobalFunction` as a receiver to `4b3b5e`, but the latter never
reloads its saved receiver. Its repeated GOT loads all select `g_GlobalVariable`.
Pool-local `+14h`, root-local `+8`, and global identity counter are three independent
state variables. None is initialized from another or from the local index.

The managed owner models this relationship with private actual objects and a held
scalar. These are NEW managed ownership relations, not native addresses or a copied
C++ object layout. No global live-memory values or credential data are read.

## Explicit counter context

`New_StandaloneNpcCreationPrefixOwner` has a private constructor and internally
creates/owns its pool, registry and counter. It accepts no pool/registry instance,
arbitrary factory/delegate, caller `isFresh` or `startupComplete` boolean.

Two deliberate entry points exist:

- `New_FromExplicitCounterObservation(uint, representation, configuredMaximum, registryLimits, poolLimits)`
  imports a mandatory **unverified external scalar observation** into this NEW
  standalone context. It is not a read from a native GS or an authentication token
- `New_FromSeedWriteFragmentAt4b0945(representation, configuredMaximum, registryLimits, poolLimits)`
  explicitly selects and applies the proved DWORD value **10000**. There is no
  default seed parameter or implicitly seeded generic constructor

The source seed store is at `4b0945`, inside the large `[4affe1,4b0efb)` initializer.
That initializer still contains unclosed operations, including its first call to
`f6d736` and an indirect call at `4b013a` receiving the global object as an argument.
Executing only the seed fragment does not prove that those operations, global
startup or its subsequent identity users ran. No such readiness flag is issued.
The counter remains unknown inside the private factory until actual pool creation
succeeds and the explicitly selected value is assigned; an implicit CLR zero never
escapes as a source observation. Factory publication is a NEW managed policy.

Every prefix advances the same held scalar in source order:

1. Actual wrapping DWORD store `counter = counter + 1` (`4b3b7d`)
2. Test `(counter + 1) & 7ffh`
3. If zero, another actual wrapping DWORD increment store (`4b3bb3`)
4. Return the same current held counter value

`LastCounterStep` keeps one immutable before/first-store/optional-second-store/return
observation. Zero is valid; this is not skip-zero arithmetic. Neither that observation
nor the source identity claims eternal uniqueness. Two separately constructed NEW
standalone contexts are isolated experiments and may hold equal counter/identity
values; they are not two native global singletons sharing an implicit authority.

## Pending and failure contracts

`Recovered_RunPrefixAt4ca9f6(arguments)` returns a readonly value result. Its
`OriginalReturn` is always null, `TemplateCalled` and `ActorActivated` always false.
These are bounded-prefix facts, not a source function returning null or an activated
NPC credential. No network/world code consumes the result in this module.

- Reserved and mapped: `PendingTemplate`, boundary `4cab1a`; actual root, local
  reservation, counter-step observation and actual registry entry are available
- Original full-pool path: `PendingFullDiagnostic`, boundary `4caa49`, before
  `5f816a` template lookup. Later `4d527c` and `f6029c` diagnostic work is also
  unimplemented. The prefix does not claim the later original null return
- NEW pool budget/materialization stop: `NewPoolReservationStopped` at the wrapper
  call boundary `4caa2c`. It is not mislabeled as the source full diagnostic
- NEW registry allocation/budget failure: `NewRegistryMappingStopped` at `4caaeb`.
  The actual reservation, index/owner stores, consumed counter and root identity
  remain. There is no automatic release, counter refund, fake mapped write or retry
  of this pending creation. A later invocation is a separate controlled prefix
- Unexpected dependency exceptions propagate. `LastPrefix` records the exact stage
  being entered and completed prior effects. It is not promoted to a successful
  result. For example, borrowed-root misuse is detected by the pool before reserve;
  the root's NEW index-trace overflow guard instead occurs after a real reservation

Multiple invocations are allowed only as an explicit controlled sequence of these
standalone partial operations. Earlier pending roots remain reserved until whole
owner disposal. No unknown tail is resumed, and this sequence does not claim to be
the original sequence of completed creations.

### The original template-failure cleanup is still separate

If `5ad3f6` eventually returns zero, the original caller logs at `4cab5c`, reads the
root index at `4cab68`, and calls `4ca324` at `4cab7d` with flag zero. That cleanup
checks source global limits and actual pool lookup. Its zero-flag path reaches:

1. `4ca4e7 -> 4d4fda`: erase the identity mapping
2. `4ca4f3 -> 5a998c`: reset the now-reused/nonempty actor
3. `4ca50e -> 4d5000`: release the local index

Those first two operations are not replaced by local index release or a fresh
constructor. The caller does not reach them in this slice. The source branch is
recorded, not reported as an executed rollback. Normal exceptions/unwind outside
the finite prefix also remain outside the recovered contract.

## Ownership, representation and cleanup

Representation is explicitly `Audit` or `Compact`. Configured maximum is mandatory
and goes to the existing cold initializer's signed maximum/10 calculation and NEW
bounds. The compact API preserves the real source count; it does not silently reduce
capacity. All child/backing construction, lazy allocation and pool `+14h` effects
come from the published concrete implementations. Registry limits are explicit.
No worlddb, derived Unity data or guessed template table is involved. Test template
arguments are synthetic numbers, never presented as validated GS templates.

One NEW outer lock serializes the private pool, held counter and registry. Returned
roots remain **borrowed and unfinished**. Callers must not independently dispose or
concurrently mutate them. Public diagnostics return values, copied observations or
readonly entry identities; they do not expose the mutable pool or registry owner.
`New_InspectUnfinishedStorage` is a storage observation independent of membership;
`New_IsCurrentReservation` checks only the existing local-handle scope.

Normal whole-context `Dispose` performs an explicitly NEW lifetime policy:

1. Release actual registry node backing with its published normal tree traversal
2. Record `RegistryReleased`
3. Dispose actual pool-owned roots using the existing owner cleanup
4. Record `PoolReleased` and its actual cleanup receipt

No per-actor `4ca324` completion is claimed. Counter and bounded histories are
retained as historical observations; current-state access and repeated normal
Dispose reject. No refund occurs. Borrowed-root misuse is separately reported by
the underlying pool receipt, rather than counted as source cleanup by this owner.

**Real OOM strong cleanup guarantees are not established.** Root/child cleanup
records and the pool's final readonly-list/class receipt may themselves allocate.
If cleanup throws, the exception propagates and the last completed phase stays
visible; a receipt, complete release or a safe retry is not fabricated. The owner
rejects further active work after registry release. This slice tests normal bounded
cleanup and explicit ownership violations, not injected real CLR OOM or native
unwind. Auditing the full release chain's allocation points is a later separate task.

## Verification

The source checker fingerprints 11 whole functions, verifies decoded instruction
bytes/coverage, exact argument and field dataflow, GOT owner symbols, counter seed
and stores, branch/call order, and explicit unsupported boundaries. It does not run
original code, an emulator, GS/native libraries, allocators or Lua.

The standalone tests exercise actual audit and compact root objects, same-root
index/identity/mapping, all uint32 edge cases including wrap to zero, random explicit
counter observations, lazy/full pools, every selected mapping allocation-failure
ordinal, source-field/history preservation, partial effects, private owner separation,
normal disposal and borrowed lifetime violations. Unchanged registry and cold-pool
suites are also rerun from pinned test-file copies. See `evidence/validation.txt`.

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
export GS_DEPENDENCY_ROOT="$PWD"
python tools/gs_npc_creation_prefix/verify_elf.py
python tests/GsFoundation.NpcCreationPrefix/test_elf_verifier.py
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
dotnet build tests/GsFoundation.NpcCreationPrefix/GsFoundation.NpcCreationPrefix.Tests.csproj \
  -c Release -p:UseSharedCompilation=false -m:1
dotnet runtime/gs-foundation/npc-creation-prefix/bin/tests/Release/net8.0/GsFoundation.NpcCreationPrefix.Tests.dll
```

For isolated staging, set `GS_DEPENDENCY_ROOT` to target and run
`python tools/gs_npc_creation_prefix/prepare_dependencies.py --dependency-root "$GS_DEPENDENCY_ROOT"`.
Add `-p:GsFoundationDependenciesRoot="$PWD/runtime/gs-foundation/npc-creation-prefix/dependencies/server/GS"`
to the build. Repeat Debug. All output is isolated under runtime; target stays
read-only. No sockets, scheduler or main-server runtime entry is modified or started.
