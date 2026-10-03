# Actual owned NPC block materialization

This finite NEW owner composes the published complete fresh KNpc constructor with a private pointer-table analogue and the unchanged observation-only ActorPool. It owns real distinct `Recovered_NpcFreshConstruction` roots. Callers cannot supply a materialized boolean, imported observation pool, substitute factory or completion callback. Materialization becomes an index-pool fact only after all actual constructors and pointer publications finish.

The module is `server/GS/NpcBlockMaterialization`, namespace `Jianxia2.Server.GS.Actors`, class `New_OwnedNpcBlockPool`. It does not create a source index/identity assignment, template, active NPC, heartbeat or registered world entity. Original GS, native allocation/unwind/destructors, Lua and worlddb never execute.

## Exact source count and publication order

The pinned ELF entry0x4bc7c8 has no exact recovered method symbol. Nearby objdump symbol labels are not its name.

1. Compute first table index `block*stride+1` at0x4bc7e4..0x4bc7ee. An already nonnull first pointer branches to source return0 at0x4bc940
2. Compute **n=stride−1** at0x4bc815..0x4bc81b. Local reserved zero is not an object in this array
3. `4bc81e: IMUL RAX,RBX,0x346`; `4bc825: ADD RAX,1`; `4bc829: SHL RAX,3`. Since0x346=838, the original allocation expression is **6704*n+8**, with object stride **0x1a30**, not0x19f0
4. Original array allocator `_Znam` at0x1355000 is called at0x4bc830. A QWORD element-count cookie is stored at0x4bc83b. The first object starts eight bytes later
5. Call complete fresh constructor0x5a8f9c at0x4bc854 for every element, advancing by0x1a30 at0x4bc859. The count-down starts atn−1 and stops at−1
6. **All constructors finish before any pointer is published.** Only then does0x4bc903 write table slots `block*stride+1` through `block*stride+stride−1` in ascending order, using each same array element in order
7. Increment raw pool DWORD+0x14 at0x4bc936, then return1 at0x4bc939

Thus a stride4 block contains3 actual NPCs, not4. The first array element belongs to local index1. This matches the independently proved source pointer/object stride and does not change the older root module's stated represented-prefix scope.

The exception region0x4bc871..0x4bc8c3 reverses already constructed elements through0x5a91fc, calls array delete at0x13543c0 and resumes original unwinding. Those original destructor/unwind semantics are **not** implemented here. NEW managed failure does not fabricate source return0, successful native cleanup or allocator equivalence. Source pointer/null guards outside the admitted normal domain remain unsupported.

## Finite API and authority

- Constructor `(totalIndexLimit, blockStride, newLimits?, newInitialLocalGeneration=0)` creates a **NEW empty managed registry** and private local index metadata. It does not claim complete0x4baeaa initialization or implicitly construct block0. That original initializer includes cleanup and eagerly attempts block0
- `New_MaterializeBlockAt4bc7c8(blockIndex, explicitWord14AtEntry=null)` constructs a private temporary array synchronously. Only complete success exposes roots. Duplicate materialization takes the existing-pointer source-return0 branch without replacing roots or consuming child resources
- `New_InspectRawStorageIndex(rawIndex)` returns out-of-range, reserved block zero, unmaterialized, actual-held inactive or actual-held locally reserved. Actual held references are the exact same roots created/published by the builder, not new fragments
- `New_ReserveLocalIndex()` reuses the private unchanged ActorPool's local index order, preferences and generation guards. It returns the same held root when reserved. A missing block reports `NeedsOwnedBlockMaterialization`; construction remains explicit. This does not claim complete original0x4d5f80, source index setup or identity allocation
- `New_ReleaseLocalIndexOnly(handle)` changes local membership only. The real root stays in the table and is reused with a new local generation. It is not NPC/world cleanup or destructor completion
- `New_DisposeOwnedRoots()` / `Dispose()` perform explicitly NEW ownership cleanup. Completed roots are actually disposed in reverse owner-publication order and reverse array order. Current root access then fails, while independent historical snapshots can remain readable

No mutable ActorPool or observed-materialization recorder is exposed. The owner itself records materialization only after real construction/publication. Operations use a NEW owner lock; no native concurrency/atomicity equivalence is implied. Borrowed roots must remain under this owner's lifetime and any separately authorized external operations must be serialized. Independently disposing a borrowed root is an ownership violation, detected before new construction/reservation. Cleanup still releases the remaining live roots; its receipt separately counts this call's actual Disposes, all unlinked references and roots already released elsewhere. Earlier external disposal is never credited as the owner's release.

### Index setup remains separate

This source function does not call0x5ae3ee. That later helper writes root+0xc, +0x108, associates child+0x118 with the same owner, then writes+0x14d8. The block module does not call it and does not create an independent `Recovered_NpcIndexSetupFragment` as a substitute. Fresh roots therefore retain their real constructor-written index0/identity0 until a separate explicit operation changes them. Local raw index5 can legitimately refer to a fresh root whose source index field is still0.

### Pool+0x14 is not “empty block count”

The API optionally accepts a separate nullable entry observation of DWORD+0x14. The immutable result records only this function's32-bit increment projection and source store checkpoint. Unknown remains unknown. It is **never labelled whole-pool current state** and is not stored as continuing pool authority. Later LocalIndex operations do not update the other original0x4d5f80/0x4d5000 bookkeeping, so the earlier receipt remains historical. This observation cannot grant materialization.

## Bounds and three distinct accounting domains

Default cap is8 actual owned roots; hard cap is32. Registry slots default to4096, hard65536. Exact divisibility and `total>=stride>=2` are required; no partial tail, stride shrink or implicit configured NPC maximum is allowed. The older ActorPool million-index metadata guard does not authorize a million fresh roots.

Independent NEW limits cover:

- Actual owned root instance count
- Source array logical request bytes:6704×elements+8 per block
- Actual child logical retained payload:1644 per successful fresh root
- Child logical requests per candidate block:9 requests /2776 cumulative bytes per successful root
- Logical child peak across sequential construction: previously held payload + completed temporary roots×1644 + the next actual constructor's peak1696

These are **not CLR heap estimates or production-performance claims**. The fresh root's current knownness store, historical snapshots, managed child objects, dictionaries, object/array headers and GC overhead are substantial and excluded from source/logical payload totals. Root-count and registry-count guards separately bound that representation. `ReadAccounting()` reports actual root counts and actual fresh-constructor accounting receipts; it never calls6704 or1644 the total managed object size.

All exact whole-block budget checks happen before any fresh-root construction. Rejection returns a NEW status with null original function return and the unreduced prospective count/array expression. Already published blocks stay unchanged.

## Failure, actual cleanup and publication audit

The builder is private and synchronous, with no public pause/cancel session. Every constructor-completion event samples the actual table and must see zero published slots for this block. Event/result storage and publication-order capacity are prepared before publication. The final publication segment performs prevalidated reference/value writes with no user callback; each struct event reads the actual table after its store and tests actual `ReferenceEquals`.

The internal test seam uses the real fresh constructor's finite backing-allocation failure ordinal1..9. It is not a public constructor callback or success token. On failure, that failed root's own partial backing is already ended by the fresh factory; all previously completed temporary roots receive **real reverse-order `Dispose()` calls**, and their actual release events/accounting are captured before references are dropped. No pointer or materialized index fact is published. The same block can then retry, while prior published roots retain identity and bytes.

A separate internal failure immediately before publication tests full temporary-array cleanup. Preparation exceptions also enter real cleanup. Cleanup failure propagates; no ordinary result calls it successful. Catastrophic CLR allocation failures were not forcibly induced, and none of these managed rules emulate native C++ unwinding.

Disposal is strict rather than idempotent. It releases+14d8 backing and EF8 owned resources through each root's real disposal implementation. It does not execute original KNpc destruction, identity-map removal, world removal or full pool teardown. A retained external reference can still keep managed diagnostic objects alive; ended ownership is not immediate GC or memory-zeroization evidence.

## Reproduction

Use the existing official SDK, the fixed original ELF and the published dependency checkout. No downloads or installation are needed.

```sh
export DOTNET=/path/to/official/dotnet
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
export GS_FOUNDATION_REPO=/path/to/published/repo
bash tests/GsFoundation.NpcBlockMaterialization/run-tests.sh
```

The runner snapshots the dependency project graph and unchanged ActorPool/ActorSubobjects/FreshNPC tests into runtime, verifies Debug and Release, and checks original byte spans, call targets, arithmetic and publication/cleanup evidence independently. Default-repository project references remain valid after integration. Original source/dependency repositories are read-only; all obj/bin, snapshots and generated reports stay under runtime. Exact source/dependency/test hashes and the delivery whitelist accompany this document.

Final managed validation: Debug/Release each9 scenarios/371 assertions;43 independent original-byte/math/publication/cleanup checks; a separate ordinary repository-relative Release graph produced byte-identical test evidence. Unchanged regressions passed both configurations: ActorPool12/883918, ActorSubobjects10/180842, FreshNPC21/681625. The fresh reflection count includes the separately added current-root index API, which this block module never calls. All builds reported0 warnings/errors.
