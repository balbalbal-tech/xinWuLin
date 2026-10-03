# Explicit NEW compact NPC storage, measured through all 1,990 source-valid slots

## Result and scope

This module adds an explicitly selected compact managed representation for the **same actual** `Recovered_NpcFreshConstruction` roots. It reduces measured steady retained storage from about **723,540 to 157,704 bytes per root**, including the existing actual children and all constructor evidence/history. It does not change the original source constructor plan, child instances, allocation requests, pool element count, pointer-publication order, index assignment, identity writes or heartbeat branch semantics.

A 2,000-slot registry with source stride 200 has ten reserved local-zero slots and **1,990 actual object slots**. Both the first **199-object** block and all ten blocks were actually constructed, retained, allocated, mutated, released and disposed under a **512 MiB managed GC heap hard limit**. No 20/30-object substitute fixture is presented as 2,000-slot capacity proof. The final acceptance measurements are in `evidence/first-block-memory.jsonl` and `evidence/full-pool-memory.jsonl`.

This is a local owned-storage result. It is not full GS gameplay, a native allocator/destructor implementation, a completed identity registry, a live world, original AI/body execution or a production-server memory guarantee. Original GS/native code/Lua never ran; worlddb and derivatives were not used. Source configuration and cold-pool initialization are not changed here. The original package's MaxNpcCount=60000 evidence remains unchanged; selection of the separately authorized 2000 self-server override belongs to the configuration composition.

## APIs and unchanged old behavior

- `Recovered_ConstructFreshAt5a8f9c(limits?)` remains the original audit factory. Its private rich-array test hooks still work and all old C# test files remain byte-identical
- `New_ConstructCompactFreshAt5a8f9c(limits?)` explicitly selects packed storage and returns the same root class, with all existing public read/write/history/lifetime APIs
- `New_OwnedNpcBlockPool.New_CompactRuntimeDefaultLimits()` returns the complete NEW runtime root/registry/source-logical/child-logical budget. Consumers must use this explicit profile rather than invent individual byte limits
- `New_OwnedNpcBlockPool.New_CreateCompactRuntimeOwner(total, stride, limits?, generation)` selects compact construction for the existing actual block owner
- The ordinary pool constructor still defaults to eight roots and retains `HardMaximumRoots=32`. Feeding it runtime-size limits still throws. The new profile has separately named hard limits of 1,990 roots and 2,000 registry slots. One-below budgets reject the unreduced 199-object first block before any actual child request

The new owner factory is an empty owner, just like the old owner constructor. It does not impersonate the original cold initializer, eagerly construct block zero, set up indices, assign identity or register a world entity. A later cold/config integration must explicitly select this exact owner; the existing cold default path stays unchanged in this delivery.

## Single authority and compact encoding

A compact root has an empty legacy `current` array, an empty legacy pre-reset array and no legacy rich history entries. There is no hidden duplicate 6,704-element audit array or duplicated rich history. All current accesses go through private `ReadCurrent`, `WriteCurrent` and `CopyFacts` dispatchers; constructor, index, identity and heartbeat operations select the same actual store.

The packed store uses one `ushort` per represented byte:

- 0 means source-unknown, distinct from CLR allocation zeros
- 1 through 256 encode known scalar byte values 0 through 255
- 257 and above index an owned catalog of `(source tag, source-relative offset)` reference facts

No native pointer number is invented. The existing authoritative typed-reference dictionary continues to hold the actual owners and resources. EF8 and +1240 owners remain `ReferenceEquals(owner, root)`; index setup subsequently writes this same root at +118. Catalog entries describe facts; they do not replace the actual held object references.

Each historical snapshot owns its cell array and reference catalog. It has no write lookup dictionary and rejects mutation. Current catalogs can grow without changing captured histories. Public snapshots expand into independent rich fact arrays only when requested. All 714 ordered constructor facts and all ten child snapshots plus the pre-reset snapshot remain available, including after root disposal. Unknown padding, the 120 inactive queue bytes and the EF8 node payload remain unknown.

The complete existing child construction and backing allocations still occur for every root. Actual trees, vectors, dual-sentinel lists, FIFO, EF8 maps/nodes and +14d8 backing are not replaced with placeholders or deferred objects. The remaining ~158 KB/root includes these child objects, their existing evidence, the constructor observation list, dictionaries, compact current state and compact histories. No constant `sizeof` multiplier is substituted for measured CLR costs.

## Source behavior preserved

The generated source plan is byte-identical to published baseline `0c14bb921eac1005aef2e479de6c749c24334f70`. The same private builder executes it in the same order. No source branch or resource guard was removed.

The original block allocation expression stays **6704 × (stride−1) + 8**. At stride 200, it is **1,334,104 logical bytes**, and the block has **199 actual roots**. All 199 constructors finish before its first pointer publication. Duplicate materialization returns the original zero branch without a new root. Local reserved-zero positions remain empty, including raw indices 0, 200, ..., 1800.

A fresh root retains the original 9 logical child requests / 2,776 cumulative requested bytes / 1,696 peak live bytes / 1,644 final held bytes. Those are source-adapter payload counts, not CLR heap usage. The full real pool therefore retains 3,271,560 child logical bytes and 13,341,040 source-array logical bytes, separately from hundreds of MB of measured managed storage.

Index/identity/heartbeat differential tests cover every current byte after operations, integer boundaries, all admitted heartbeat endpoints, unknown-field short circuits, stamp-before-kind behavior, actual owner identity and independent operation traces. Unsupported positive-index heartbeat bodies still stop at their original proved boundary; no successful AI/body result is fabricated.

## Measurement method and limits

The baseline was measured from an isolated archive of the exact published commit before modification: 1/4/8 roots, full GC before/after, `GC.GetTotalAllocatedBytes`, retained `GC.GetTotalMemory`, and actual process working set. Its probe source and raw measurements are retained. The stable 8-root baseline was 5,788,312 retained bytes and 7,705,880 allocated bytes. After compaction the same 8-root probe retained 1,261,656 bytes, a ~78.2% reduction.

The first measured 199-root sample retained 31,383,120 bytes. This bounded evidence justified measuring the real whole owner and all 1,990 roots under the same `DOTNET_GCHeapHardLimit=0x20000000`, not raising a cap based on native object size or host memory. The environment exposes `/proc/self/cgroup` but no `/sys/fs/cgroup`; no invisible cgroup limit was assumed. Host MemAvailable was recorded for context, not treated as an allocation entitlement.

The full-pool test uses the actual published block owner logic. Every slot is allocated, each same root receives index/identity/heartbeat operations, a subsequent allocation reports Full, and first/middle/last handle release rejects stale handles and reuses the same actual root with a new local generation. Cleanup verifies reverse source block/object order and exactly 1,990 actual Dispose calls. Final weak-reference checks occur after the method holding borrowed roots has returned, proving that all roots can be collected. Root disposal alone does not promise GC collection while callers retain references; historical diagnostics remain readable as designed.

Total cumulative allocations may exceed the heap cap because completed garbage is collected. Working-set measurements include process/GC/runtime overhead, while the managed hard limit bounds the GC heap, not total RSS. Diagnostic snapshot requests deliberately allocate owned rich arrays and can temporarily increase use. The result is a tested finite storage profile, not an unlimited-capacity or whole-server-headroom claim.

## Verification and historical source pins

All pre-existing regression C# test files are used unchanged against the modified integrated assemblies. Private reflection injection remains compatible on the old factory. Compact-specific corruption/unknownness tests use the new packed internal store rather than weakening old assertions or pretending the old private array is its authority.

The strict historical static verifier is run against an exact archived published dependency tree, not against rewritten dependency hashes. It independently checked the pinned read-only ELF SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`, 86 local functions, 714 mixed source writes/final facts, 53 reads, 23 decisions and 1,353 unknown represented bytes. Its 30 negative/preservation tests passed. The unchanged generated plan is separately hashed against the current integrated plan. The new store's behavior is established by current-assembly differential/resource/lifetime tests, not by claiming the historical hash checker reviewed a new implementation.

Exact before/after shared file hashes and boundaries are in `evidence/source-manifest.json`; `FILES.sha256` is the delivery whitelist. No prior dependency manifests were rewritten. Read-only baseline copies are explanatory evidence, not a replacement source tree for integration.

## Reproduce

With the already installed official .NET 8 SDK and existing package-source configuration:

```sh
source /path/to/shared-game-dev-tools-recovery/env.sh
bash tests/GsFoundation.NpcCompactRuntime/run-tests.sh
```

This runs serial Debug/Release builds, the new tests, unchanged relevant regressions, bounded standalone root measurements, actual199 first-block ownership and actual1990 whole-owner measurement/cleanup. All build/test outputs stay under `runtime/gs-foundation`.

To repeat historical static verification, archive the stated published commit's `server/GS`, `tools`, `docs/gs-foundation` and `tests/GsFoundation.NpcFreshConstruction` into a separate runtime directory, supply the authorized read-only original ELF via `GS_ELF`, and run its `verify_elf.py` and `test_elf_verifier.py` with `GS_DEPENDENCY_ROOT` pointing to that archive. This is read-only static analysis; do not execute the ELF.
