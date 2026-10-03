# +0xef8 fresh empty storage with NEW managed lifetime

This executable component implements the local successful-empty state of the child constructor at `0x58af20`, using explicitly NEW owned managed allocation and release. The [published conditional allocation contract](../ef8-allocation-contract/README.md) supplies the local sizes, copy relations and normal lifetime order. Its original TCMalloc routines and unknown allocation/deletion callbacks are not executed or replaced by fake successful callbacks.

The finite factory actually creates eight owned backing byte arrays, retains two independent held map/node pairs, releases both temporary pairs, and then establishes the final two root zero stores. It has no nonempty-container, gameplay, login, native-pointer, scheduler, or NPC/pool readiness API.

## What is held

Namespace: `Jianxia2.Server.GS.Actors`. Project: `server/GS/Ef8ManagedStorage/GsFoundation.Ef8ManagedStorage.csproj`.

`Recovered_Ef8ManagedStorage.Recovered_ConstructEmptyAt58af20(limits)` accepts only NEW budget/failure controls. It internally constructs temporary-12, copies empty state into the first held allocation pair, destroys temporary-12, then repeats for width 20. No caller supplies a mutable temporary, callback or purported fresh token.

- `HeldHeaderAtC0` has a 64-byte map and 504-byte node; width 12, 42 elements per node
- `HeldHeaderAt110` has its own 64-byte map and 500-byte node; width 20, 25 elements per node
- Both maps have eight source pointer slots, with only slot 3 known to contain the corresponding typed node identity
- The other seven slots remain source-unknown. All node payload bytes remain source-unknown
- The start and finish iterator observations each have current=first=node offset 0, last=node offset 504/500, and map-position=slot 3 at map byte offset 24
- `Recovered_Ef8NodePosition` and `Recovered_Ef8MapPosition` are different types. Region identities are opaque managed objects, never invented native pointer numbers. `RequestOrdinal` is a NEW local audit ordinal, not a source identity
- The two iterator records are distinct immutable observation objects; their source empty relations are equal

Each region owns a real `byte[]` of its exact logical request size. Managed CLR zero-fill is deliberately not exposed as source knowledge. The map's known pointer slot is represented separately as a typed reference rather than encoding a numeric pointer in its backing bytes. `ReadMapSlot`, `ReadNodeSourceByte` and copy-observation methods check owner and liveness. Returned arrays are caller-owned copies.

The source default header entries are `0x59280a` / `0x592c7c`; the actual held-copy header entries are `0x593632` / `0x5939d6`. The latter are not mislabeled as calls to the former merely because their empty shapes agree. The historical [header-only API](../npc-child-ef8/README.md) is unchanged. This adapter publishes the completed managed local state, not an instruction-by-instruction native ABI or externally observable intermediate header memory.

The published `Recovered_BufferElementCount.Recovered_ComputeAt591bf9` is a direct project dependency; no duplicate size arithmetic is used in production. Source count remains fixed at zero. The proved zero copy distance skips element bodies; no unknown element copy/destructor is silently fabricated.

## Scalar knownness and ordering

The bounded represented child prefix is `[0,0x160)`, not a recovered native sizeof. Two 80-byte typed held headers occupy `[0xc0,0x110)` and `[0x110,0x160)`.

`CopySourceScalarObservations` covers `[0,0xc0)`. Only `[0xa8,0xb8)` is known zero: the QWORD stores at `0x58afee` and `0x58b000`, reached after both normal temporary destructors. The other **176 scalar bytes** remain unknown: `[0,0xa8)` and `[0xb8,0xc0)`. Unknown means unestablished source contents, not known zero and not a claim that native allocator hooks could never touch memory.

This factory takes no surrounding Character/attribute/NPC memory, so it cannot mutate those managed states. That API boundary does not prove whole-original-NPC preservation across unexecuted native hooks. It does not move attribute reset earlier or grant materialization of an NPC pool block.

## Exact events: 12 storage events, then 2 scalar stores

`NormalConstructionAudit.CopySourceMappedStorageEvents()` returns the exact **12-event** storage subsequence directly comparable to the frozen source contract:

1. Allocate temporary-12 map (64), then node (504)
2. Allocate held-12 map (64), then node (504)
3. Release temporary-12 node, then map
4. Allocate temporary-20 map (64), then node (500)
5. Allocate held-20 map (64), then node (500)
6. Release temporary-20 node, then map

`NormalConstructionAudit.CopyEvents()` contains those same 12 events followed by the two scalar stores, making **14**. The extra events do not redefine the source allocation/release count. Event sites are source attribution for the adapted local behavior; they are not claims that native allocation calls ran.

The normal audit and its counters are immutable snapshots. Later owner disposal never modifies them. `CopyNewOwnerDisposalEvents()` is a separate trace: explicit NEW cleanup releases held-20 node/map then held-12 node/map. That order is a managed ownership policy, not a claimed recovery of the unreviewed outer C++ destructor. A second `Dispose` throws `ObjectDisposedException` intentionally under the NEW double-release policy. Retained immutable header/audit observations are historical metadata and do not extend the regions' storage lifetime.

## Logical budgets and failure before publication

Default and maximum supported NEW limits:

- Eight allocation requests
- 2,264 cumulative logical requested bytes
- 1,696 peak live logical requested bytes
- 1,132 live logical requested bytes after normal construction

These totals count the eight source-shaped map/node requests only. They do **not** estimate CLR headers, reference objects, byte-array alignment, iterator/audit objects, observation copies, exceptions or GC overhead. The 192 nullable scalar observations and managed object allocations are also outside this logical-request budget. The module is not a process heap cap.

Limits can be lowered through `Recovered_Ef8ManagedLimits`; negative or above-bound values are rejected before construction. `FailBeforeAllocationRequest=1..8` deterministically rejects that request, before any corresponding region exists; 0 disables injection. Rejection priority is injection, request limit, cumulative limit, live limit.

A failure returns no `State`. Already acquired regions are released in reverse acquisition order, skipping temporary regions already normally released. This rollback is **NEW**, not recovered C++ exception unwinding. Failure events distinguish rejection from actual allocation, and NEW cleanup carries no invented original source call site. Root scalar writes do not occur after request rejection.

All acquired backing-array references are dropped before a failure result is returned. Unexpected managed exceptions also trigger cleanup before propagating. Actual process-wide out-of-memory may prevent construction of a diagnostic exception/audit; no guarantee is made that such a failure can always be reported as a result. CLR collection timing and physical return of memory to the OS are not modeled as native `delete[]` behavior.

NEW guards reject wrong-owner region access, double release, released temporary use, later owner use, and out-of-range reads. Public reads/disposal are serialized on the owner. There is no arbitrary external allocation callback or native-hook success flag.

## Validation and boundaries

Debug and Release both pass **16 scenarios / 272,082 assertions**, with zero build warnings or errors. The dependency/observation suite passes **18/18**, and the existing original-code contract suite was rerun at **20/20**. Debug and Release observation JSON is byte-identical. The module compile item list contains only the three intended production C# files.

The standalone suite covers exact storage/scalar order, four independent held regions, unknown observations and copy ownership, all eight injected failures, every cumulative budget from 0 through 2,264, every live budget from 0 through 1,696, every request budget from 0 through 8, 3,000 seeded mixed cases, ownership/release guards, and parallel owners/disposal. Mutation tests compare runtime observations to pinned published source contracts, including swapped release order, aliasing, invented initialized bytes, changed iterator relations and wrong source sites.

The dependency manifest pins the published size helper, source contracts and static verifiers. Re-running the original static verifier reads the pinned ELF and decodes its instructions only. No original GS, native allocator/library, Lua, worlddb, deployment state or credential is used.

This completes the adapted local fresh empty `+0xef8` state only. Native hook equivalence, arbitrary nonempty copy, the original outer destructor, full NPC construction/reset, global preservation and pool/runtime readiness remain unestablished. Existing modules and their truthful partial boundaries are unchanged.

## Reproduce

From an integrated repository root, using .NET 8:

```sh
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
export GS_ELF=/path/to/approved/SO2GameSvrD.decoder-verified.elf
dotnet build tests/GsFoundation.Ef8ManagedStorage/GsFoundation.Ef8ManagedStorage.Tests.csproj \
  -c Release -p:UseSharedCompilation=false -m:1 --verbosity quiet
dotnet runtime/gs-foundation/ef8-managed-storage/bin/tests/Release/net8.0/GsFoundation.Ef8ManagedStorage.Tests.dll \
  runtime/gs-foundation/ef8-managed-storage/observed-constructor.json
python3 tools/gs_ef8_managed_storage/verify_dependencies.py \
  --observations runtime/gs-foundation/ef8-managed-storage/observed-constructor.json
python3 tests/GsFoundation.Ef8ManagedStorage/test_dependencies.py
python3 tests/GsFoundation.Ef8AllocationContract/test_elf_verifier.py
```

Isolated staging sets `-p:GsFoundationDependenciesRoot="$PUBLISHED_REPO/server/GS"` for the build, `GS_DEPENDENCY_ROOT="$PUBLISHED_REPO"` for the new Python tests, and `--dependency-root "$PUBLISHED_REPO"` for the verifier. All compiled/test artifacts go to `runtime`; no generated sources appear under `server`. No network port or existing runtime entry point is used.
