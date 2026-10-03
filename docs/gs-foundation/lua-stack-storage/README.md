# Owned stack-storage initializer

This slice closes the finite normal initializer at `f88c20`, using an actual owned buffer and the same TableOwner accounting word already used by context tables and tag rows. It creates typed positions into that buffer and preserves source ordering. It does not initialize a complete Lua receiver, set up protected execution, create a VM-ready state, or implement stack pushes or Lua instructions.

Only `server/GS/LuaFreshTable/Recovered_StackStorage.cs` is added to production. The existing FreshTable and TagTable sources are unchanged. It adds one internal, address-specific counter operation to the existing partial TableOwner; there is no public arbitrary-counter setter.

## Source closure

The fixed decoded ELF has SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Eight bounded ranges totaling717 bytes and selected disassembly are included. `f88c20..f88cca` contains exactly one normal direct call, `f88c4a -> f8b008`, the previously audited allocator. No exact exported symbol for `f88c20` is established, so the implementation remains address-qualified.

The actual caller is `f8e518`, after context-array/first-table setup in `f8e38b`. Its input adjustment is proved at `f8e3ac..f8e3bb`: raw argument0 becomes1024; any nonzero argument receives a wrapping DWORD addition of20. Thus the earlier startup argument10000 supplies logical size10020 to this helper.

The helper has two deliberately different sizes:

- Allocation: **first** compute `size+40` as a wrapping32-bit addition at `f88c32`, **then** sign-extend and shift left4, modulo2^64
- Source accounting: sign-extend the **original** size and add `size*16` to the same QWORD `+b0`; the extra40 cells are not charged

The pointer boundary uses yet another width order: sign-extend the original size, subtract1 in64 bits, then multiply by16. Computing `int32(size-1)` would be wrong for `INT_MIN`.

After normal allocation, the six source stores are:

| Instruction | Receiver field | Effect |
|---|---|---|
| `f88c56` | `+08` | publish allocated backing |
| `f88c77` | `+b0` | add logical size×16 to existing source counter |
| `f88c9c` | `+10` | backing position at logical cell size−1 |
| `f88ca7` | `+18` | original size DWORD |
| `f88cb6` | `+00` | backing position at cell0 |
| `f88cc4` | `+20` | copy the same position from `+00` |

For logical1024, this means1064 physical cells and17,024 allocated bytes, but only16,384 added to `+b0`. For raw caller argument10000, logical10020 means10060 physical cells and160,960 bytes, while source charge is160,320.

The entire function contains **no write into any cell payload**. Every one of the16 bytes in each logical and reserve cell remains unknown. CLR allocation zeros do not become evidence for nil, a type tag, pointer null, or a value.

The adjacent consumer `f88cca` compares `(+10−+00)>>4` with a requested cell count. Its failure path at `f88d54` raises `+10` by `0x280=40×16`, then calls the unresolved error routine at `f88d71`. This directly supports the40-cell reserve interpretation. That consumer and its error behavior remain unimplemented by this slice.

## Held state and admitted domain

`Recovered_StackStorageOwner.NewFromObservedNullStorage(tables, observedField18, limits)` borrows the **same actual** TableOwner. It imports an explicitly observed null `+08`, consistent with the source write at `f8e5c8`. The optional prior `+18` is an explicit nullable observation. Prior `+00/+10/+20` are unknown, not assumed null or zero. Import is not the original receiver constructor.

`Recovered_InitializeAtF88c20(logicalSize)` runs the finite normal owned-state operation. A successful result records the six proved stores; the incidental native receiver address left in the return register is not manufactured. The result and position observations are value types. `New_StackPosition` contains the actual same `Recovered_StackCells` object and a cell index; no native address encoding is used.

After publication and charge, the admitted normal block only writes value-type observations and existing fields. It has no required reference-object or array allocation. An IL architecture check covers the actual compiled block after the counter call, permitting only value-type constructors and rejecting boxing/reference-array/reference-object allocation instructions. Bounds are established before publication, so the later position construction does not require an allocation/error path in the exclusive normal domain.

The NEW admission domain is positive logical size, a positive unwrapped allocation-cell count, explicit cell/byte budgets, and exclusive non-reentrant use of the borrowed fragments. Zero, negative and wrapping/extreme input arithmetic is still modeled exactly by a pure arithmetic helper and independent static vectors, but those cases do not allocate or claim a normal native result. NEW refusal does not imply that the native allocator returned null or that an original error callback ran.

An unfinished fresh-table operation blocks stack mutation because its cancellation owns restoration of the same source counter. Root/counter observations are checked again after allocation and before publication. This detects some external drift; it is not a concurrency guarantee. Claim locking prevents two live stack wrappers for one TableOwner, while allowing the distinct context-array and tag components to share it. Imports and operations require exclusive access to all borrowed state.

A repeated initialization is rejected before writes. The original helper does not free an old stack before replacing its pointer; this managed component deliberately supports the fresh-storage domain instead of claiming that such a repeat is a recovered cleanup operation.

## Ownership, failures and limits

Each cell is backed by16 actual owned bytes. Because this initializer never writes payload bytes and this component exposes no payload writer, one explicit all-unknown evidence invariant covers the buffer; no per-byte knownness array is needed. `ObserveByte` checks actual capacity/lifetime and returns unknown throughout. The physical40-cell reserve is present and observable as unknown; its presence is not permission to perform a Lua push.

Default limits are65,536 logical cells and2MiB backing, with hard maxima1,048,576 logical cells and64MiB backing. The actual byte request includes the40 reserve cells. Limits count the byte array only; CLR object headers, owner/claim metadata and caller data are outside that count. The independent table/node and tag limits remain separate and are not advertised as a global heap cap.

Budget refusal or managed allocation failure occurs before source publication/accounting and preserves the previous observations. Actual OutOfMemoryException is not forced in tests; deterministic budget edges exercise the failure contract. Native allocator errors, protected transfer and error logging remain unimplemented. No later mandatory allocation is inserted after the source counter store.

`Dispose` releases only this owner's actual byte-array reference and claim. Old cell views then reject reads and report released storage. The borrowed table/tag/context components and historical source counter remain unchanged. This is NEW managed disposal, not an original VM destructor or a source counter decrement. Physical GC timing is not asserted. Own disposal remains possible if the caller prematurely disposed TableOwner, since no pending cross-owner allocation requires rollback.

## Verification and unchanged history

The baseline includes published tag commit `832b9fce736ba49de2b9764d70ce4be7e6bf3b2e`; the parent reported current repository HEAD `59719ca` when this work began. Ninety-three existing files are pinned by hash, and no existing source, checker, assertion program or historical manifest is edited.

The new compatibility manifest accepts only the exact published two-source FreshTable assembly or those same bytes plus the exact reviewed stack partial. Missing/changed manifest, changed old source, changed stack source, and additional unknown assembly files are rejected. The frozen tag checker intentionally continues to reject a third unreviewed source file; its rejection against the new stack assembly is tested rather than presented as an unchanged old command succeeding.

Run the new aggregate with .NET8 and explicit original input:

```sh
GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf \
GS_FOUNDATION_REPO=/path/to/target \
bash tests/GsFoundation.LuaStackStorage/run-tests.sh
```

It creates separate exact historical and integrated trees under `runtime/gs-foundation/lua-stack-storage`:

- Historical proof: the published tag aggregate runs unchanged on its two-source assembly, including all earlier byte checks and compatibility cases
- Integrated behavior: all five previous C# suites compile with the new stack partial; twelve JSON results match their historical results
- Stack proof: actual backing/positions/lifetime, same accounting with context and tags, all-unknown cells, positive allocation boundaries, no post-charge mandatory heap allocation,2,023 arithmetic vectors and80 owned-state vectors
- Reproducibility: ordinary default references reproduce four new outputs; both source evidence files regenerate identically; the reviewed-after foundation reconstructs the same93 historical files

During one development-only dependency read, Python was invoked without `-B` and created `tests/GsFoundation.LuaTagTable/__pycache__/compatibility.cpython-312.pyc` under the source foundation. Production and evidence files were unchanged. This generated cache was reported; all reproducible aggregate imports use `-B` and all build/test outputs stay in stage runtime copies.

The next receiver helpers `f8e994`, `f9d5c4`, `f861af`, `f86477`, `f85b35`, `f86223`, protected invocation `f89b9d` and full close `f8e773` remain explicit boundaries. No whole receiver/VM/registry-ready state, original native execution, Lua script execution, game-world creation or worlddb-derived input is introduced.
