# GS same-held-root NPC heartbeat entry

## Executable boundary

`Recovered_NpcFreshConstruction.Recovered_EnterHeartbeatAt5aa094(uint observedStableGlobalFrame)`
reads and, when reached, writes the **same held root**. The operation closes three
actual source early-return paths and stops precisely before every other body path.
It is an additive partial file in the existing `GsFoundation.NpcFreshConstruction`
assembly. No existing constructor, index operation, history, scheduler, or pool
policy is changed.

The complete native function has more work than this component implements. None of
these outcomes means an NPC's AI, attribute, commands, combat, template or world was
updated. Reaching an original early return is separately reported from an unsupported
body boundary or an unknown required current field.

## Proved order and complete early returns

1. `0x5aa0a8` loads root DWORD `+0x18e8`
2. `0x5aa0b5` is the first source global `g_GlobalVariable+0x1c` load
3. `0x5aa0ba` compares equal uint32 bit patterns. Equality jumps through `0x5aae9f`
   to the epilogue at `0x5aaebb`, returning at `0x5aaec4`. It never reads kind or index
4. Otherwise, the second source global load is `0x5aa0c7`; `0x5aa0ce` writes the
   observed frame to the same root `+0x18e8` **before any kind read**
5. `0x5aa0d8` reads kind DWORD `+0x15c`; equality with 11 at `0x5aa0e1` jumps through
   `0x5aaea2` to the same complete return
6. Otherwise `0x5aa0eb` reads kind again. `kind!=4` at `0x5aa0f4` jumps to `0x5aa78e`
7. `0x5aa792` reads kind a third time. `kind!=14` at `0x5aa79b` jumps to `0x5aa8af`
8. `0x5aa8b3` reads index DWORD `+0x0c`; **signed** `index<=0` at `0x5aa8b8` jumps
   through `0x5aaeb1` to the complete return

These selected paths have no calls, allocator, virtual dispatch, callback, or other
host-state dependency. The pinned full fresh-constructor final-write proof establishes
kind=0, index=0 and stamp=0. Therefore an actual fresh root reaches the same-frame
return for input frame 0, or writes a differing frame and reaches the nonpositive-index
return. This conclusion is derived from actual constructor writes and the intervening
kind-4 and kind-14 branches; it is not a shortcut based on a naked index condition.

### Precise pending body boundaries

- Kind 4: stop at `0x5aa0fa`, before its linkage and NPC-pool reads
- Kind 14: stop at `0x5aa7a1`, before its linkage and NPC-pool reads
- Other non-11 kinds with positive signed index: stop at `0x5aa8be`, before reading
  flags at `+0x1448` or running the remaining attribute/command body

The stamp write has already occurred on every one of these pending paths. It is
retained. A second invocation for that same frame reaches the ordinary same-frame
return; it does not resume or complete the previously unimplemented body. The API
does not issue a continuation token or accept a callback-completed assertion.

## Explicit NEW stable-frame observation domain

The uint32 frame argument is mandatory and has no default. It is an observed **logical
frame**, not seconds, milliseconds, a wall clock, or an inferred dt. No clock is sampled
inside the method, and no original global is read at runtime.

The original prefix contains two distinct global loads. This managed API operates in
an explicitly NEW stable-snapshot domain: one caller-supplied observed value stands
for both loads if both sites are reached. Trace entries are deliberately named
`SuppliedStableFrameObservation`, not successful host reads. No claim is made about
equivalence when the original global changes concurrently between its two loads.
Root reads and disposal must likewise be serialized by the caller. The trace retains
all three separate source kind-load PCs even though the root is stable during this
single-owner operation.

All 32-bit patterns, including `0x80000000`, `0xffffffff`, wrap to zero and decreasing
frame values, use equality only. No positive-frame, monotonicity, initial-minus-one,
time conversion or implicit reset rule is invented.

## Unknown fields and partial effects

The root's authoritative current knownness store is the only source of stamp, kind
and index observations. Unknown or reference-valued bytes never become CLR zero data.

- Unknown stamp stops at `0x5aa0a8` before any frame observation or state write
- Same-frame return does not inspect an unknown kind or index
- Unknown kind stops at its actual reached read PC, after retaining the already
  executed stamp write
- Unknown index at `0x5aa8b3` likewise retains the stamp and follows three known
  kind reads. Kind 11, 4 and 14 paths do not pre-read index
- Disposal is a NEW guard that throws before reads, writes or clearing the prior trace
- Any NEW diagnostic capacity allocation is reserved before the first source observation

No whole-entry validation hoists kind/index reads ahead of their source positions,
and no transaction rolls the stamp back after an unsupported or unknown later read.
This operation does not call the earlier value-only `EvaluateNpcEntry` projection;
that unchanged projection is used solely as a synthetic test oracle for the common
prefix. Production has no arbitrary kind, template, unknown-state or byte setter.
Tests for kind 11/4/14 and unknown fields explicitly use test-only observation injection.

## API and bounded diagnostics

Namespace: `Jianxia2.Server.GS.Actors`.

The result contains:

- `Outcome`: three source-return reasons, three pending body reasons, or
  `UnknownCurrentField`
- `BoundaryPc`: `0x5aaec4` for a complete source return, otherwise the precise
  unexecuted body point or unknown field-read PC
- `StampWritten`: whether this invocation actually wrote the held stamp
- `UnknownRootOffset`: only present when an unknown current field stopped the operation
- `ReachedSourceReturn`: descriptive path fact, not the native function's return
  value, gameplay success, membership, identity, authorization, or scheduler readiness

`CopyLastHeartbeatEntryTrace()` returns an owned value snapshot with at most 14
observations. The root retains only its latest entry trace; no unbounded log or
version counter is added. Each observation carries source PC, kind, offset, optional
uint32 bits and optional branch decision. This is a read/write/branch observation
sequence, not a claim to log every native instruction. Full selected instruction
paths are separately retained in the static contract's 13 witnesses.

The latest trace remains readable after disposal. Historical constructor facts and
child/pre-reset snapshots, the independent latest index trace, all typed owner
references, every held tree/list/map/node/backing identity, and all non-stamp current
bytes remain unchanged. The operation writes at most four bytes, at `+0x18e8`.

## Evidence, composition and reproduction

The static verifier decodes six exact code spans, verifies the global GOT relocation
as `g_GlobalVariable`, and propagates only bounded symbolic argument/address/value
observations over the selected CFG. It never runs original GS, native libraries,
allocators, Lua, or an emulator. No source memory credentials or worlddb are used.
The original entry has no exact recovered dynamic function symbol, so its method is
named `Recovered_*` rather than claiming an original `KNpc::Breathe` symbol.

Published index/root baseline: `f953f4a39dce1ac3a789216f19cb187219dae5ff`.
`source-manifest.json` pins 62 actual published dependency files. There is no reference
to the separate block-materialization project and no dependency on its publication. This module adds
one partial source file and has no shared source edits. The old root/index tests are
copied byte-identically into isolated runtime for regression; their assertions are
not weakened to accommodate the new API.

From an integrated repository using the existing SDK, Python3 and objdump:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
export GS_DEPENDENCY_ROOT="$PWD"
python tools/gs_npc_heartbeat_entry/verify_elf.py
python tests/GsFoundation.NpcHeartbeatEntry/test_elf_verifier.py
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
dotnet build tests/GsFoundation.NpcHeartbeatEntry/GsFoundation.NpcHeartbeatEntry.Tests.csproj \
  -c Release -p:UseSharedCompilation=false -m:1
dotnet runtime/gs-foundation/npc-heartbeat-entry/bin/tests/Release/net8.0/GsFoundation.NpcHeartbeatEntry.Tests.dll
```

For isolated staging set `GS_DEPENDENCY_ROOT` to the published checkout, run
`python tools/gs_npc_heartbeat_entry/prepare_dependencies.py --dependency-root "$GS_DEPENDENCY_ROOT"`,
then add `-p:GsFoundationDependenciesRoot="$PWD/runtime/gs-foundation/npc-heartbeat-entry/dependencies/server/GS"`
to the build command. Only copied runtime files and the new partial are built; the
published checkout stays read-only. Repeat with Debug. Tests live outside `server`;
all bin/obj output stays under repository-root `runtime`.

See `evidence/validation.txt` for final managed/static/regression results and the
root `FILES.sha256` for the frozen integration whitelist.
