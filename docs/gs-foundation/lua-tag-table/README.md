# Actual owned tag-table prerequisite

This slice closes the normal `f8fe40` tag initializer, `f8fef3` append operation, `f8fdda` row clearing, and the finite integer decisions in `f8af60`. Actual tag arrays and byte evidence are owned. The operations charge the **same existing TableOwner's actual `+b0` field**, so context tables and tags do not acquire separate accounting copies. This is a finite managed receiver fragment, not a completed Lua/KLua constructor, VM, registry or script execution path.

## Exact source boundary

The original ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Seven bounded ranges, 1,831 bytes, are recorded in `evidence/elf-witness.json`; the verifier checks exact instructions, call targets, widths and the absence of exact exported names for these helpers. Address-qualified names remain authoritative. The nearby disassembler label `lua_dostring+offset` is not an original name for them.

The proved KLua constructor calls the context producer at `f650be`, the tag producer at `f650ca`, stores its DWORD return to KLua `+10c` at `f650d3`, then restores saved current context through `f86ce1` at `f650ea`. The context producer's return is not checked there. This module does not turn that call sequence into a completed constructor.

The original receiver's tag pointer is `+88`, last tag is signed DWORD `+90`, and each row is 128 bytes. They are separate from the 24-byte context array at `+e0` and count/current at `+d4/+d8`. Receiver initialization explicitly writes tag pointer null at `f8e660` and last index `-1` at `f8e66f`. `+b0=0xf0` is written at `f8e6a8`; importing a raw prior counter does not execute that receiver initialization.

### Initial tag helper `f8fe40`

The grow call at `f8fe81` supplies old count0, increment6, element size128 and limit `0x7ffffffd`. Strict power rounding allocates **8 rows**, or 1,024 source allocation bytes. After pointer publication at `f8fe8d`, the source adds only **768** to `+b0` at `f8feaa`, writes last index5 at `f8feb5`, then clears rows0 through5. Rows6 and7 remain unknown. Source accounting measures these logical row charges; it is not the allocated capacity or the CLR heap budget.

### Appending a tag `f8fef3`

The last DWORD is sign-extended before entering the unsigned64 grow helper. The normal sequence is:

1. `f8ff3c`: grow with old=last, increment1, stride128, limit `0x7ffffffd`
2. `f8ff48`: publish the returned pointer, including when the same array is retained
3. `f8ff65`: add128 to the same wrapping QWORD `+b0`
4. `f8ff7d`: increment the DWORD last index
5. `f8ff96`: clear the new row
6. `f8ff9f`: read the last DWORD as the returned tag

Starting at last5/capacity8, returns6 and7 retain the actual array; return8 reallocates to16 rows. Allocation/growth is the only allocating step in this normal helper. After it, all remaining counter/index/row stores are closed, with no intervening allocator or callback to skip.

`f8fdda` writes fifteen QWORD nulls at offsets0,8,...,112 (`f8fe0c`, inclusive loop test `i<=14`), then one QWORD null at120 (`f8fe36`). All128 bytes become known zero because of these stores, never because CLR allocation happened to zero memory.

### Grow-vector arithmetic `f8af60`

All saved count/increment/stride/limit operands are64-bit values in the original code. It first computes `new = old + increment` modulo2^64. If unsigned `old >= (limit-increment) modulo2^64`, it calls the unimplemented error routine at `f8afb5`; the model stops at that call and does not assert that it cannot return.

Otherwise it retains the existing block when `(old XOR new) <= old`, or when `old!=0` and `new<4`. Reallocation uses the strict next power of two from minimum4: input4 rounds to8, input8 to16. The final stride multiplication wraps to64 bits. The standalone arithmetic helper reports when the original shift loop would reach zero and never terminate instead of running that loop. Actual tag operations are constrained to a bounded allocation domain.

Negative signed last indices sign-extend to large unsigned values and reach the original error-call boundary. Nonnegative values from `0x7ffffffc` upward also reach that boundary for increment1. Unknown last is a distinct NEW unavailable observation, not zero.

The official [Lua4.0.1 tag source](https://www.lua.org/source/4.0/ltm.c.html) has the same broad initialize/grow/charge/index/clear structure and a separate final row field. The official [memory source](https://www.lua.org/source/4.0/lmem.c.html) supports the power-boundary comparison. These are structural comparisons only. The ELF contains its own Lua4.0 evidence and is authoritative for widths, layout, allocator/error calls and additional context fields; no drop-in ABI or exact exported `lua_newtag` symbol is asserted. No upstream runtime was downloaded, installed or executed.

## Owned API and lifetime

`Recovered_TagTableOwner` is in the existing `Jianxia2.Server.GS.LuaFreshTable` assembly. It borrows an actual TableOwner by identity and owns only its tag byte/evidence arrays.

- `NewFromObservedNullTable(tables, observedLastIndex)` imports an explicitly observed null tag pointer and nullable prior last word. It neither creates a receiver nor runs the original initializer. `Recovered_InitializeAtF8fe40` does not read old last and can overwrite an unknown last with the proved5.
- `NewFromObservedRows` defensively copies a supplied bounded row buffer and per-byte evidence. Unknown bytes remain unknown. Nonzero pointer-shaped bytes remain uninterpreted observations; no callable, Lua closure or executable address is created from them.
- `Recovered_AppendAtF8fef3` performs one complete normal managed operation or returns an explicit unavailable/error/budget outcome with no source return claimed. A normal result returns the actual tag scalar. The initializer reports its finite completed effects without manufacturing an incidental native pointer return.
- Source `+b0` writes are internal, fixed `+768` and `+128` operations at their proved addresses. There is no public arbitrary-charge setter. The earlier TableOwner methods, fields and enums are otherwise unchanged.
- One live tag owner can borrow a given TableOwner. It can coexist with the actual context-array owner, since those represent separate parts of the same receiver. The tag helper rejects mutation while that TableOwner holds an unfinished fresh-table operation; otherwise cancellation of that table could erase an intervening tag charge.
- Tag operations are synchronous. There is no pending cross-owner allocation or cancel-success callback. A successful managed realloc allocates/copies actual backing, releases the old byte/evidence arrays, then publishes the new object. This is a NEW moving-realloc adaptation; it does not claim a native address moved or that native realloc always moves.
- `Dispose` drops only the tag owner's actual buffers and claim. Completed context tables, table root and historical source counter remain in the borrowed owner. Tag Dispose remains possible if the borrower incorrectly disposed TableOwner earlier, because there is no pending fresh-table resource to roll back. Repeated Dispose is harmless; old row views reject access.

The full import and operation require NEW exclusive, non-reentrant access to the borrowed state and caller input buffers. Claim locking prevents two tag wrappers; it does not synchronize all receiver operations. A prepublication observation check detects some root/counter drift and releases any prepared array. This is not a complete concurrency guarantee or VM validation.

All deterministic budget failures occur before publication or charge and preserve old array/index/counter. Managed allocation exceptions are caught in the same prepublication area. There is no allocation after source charge in the closed normal path, so no fake post-charge allocator-failure case is introduced. If native error handling returns null or performs a nonlocal transfer, its later behavior remains unimplemented; NEW refusal is not labelled an original return code. Physical GC timing and actual forced OutOfMemoryException are not claimed as tested.

## Budgets and evidence

Each owned row consumes128 data bytes plus128 evidence bytes. Default caps are65,536 rows,32MiB owned backing,64MiB simultaneous old+new backing during reallocation. Hard caps are1,048,576 rows,256MiB backing,512MiB reallocation peak. These are NEW limits, independent of the original logical `+b0` charge. TableOwner's table/node storage budget remains separate; the two budgets are not advertised as a global process-heap limit.

Object headers, claims, result metadata, and caller-supplied import observations are outside these backing-array counts. Old buffers lose their actual array references on successful realloc or Dispose; externally retained view objects do not keep the arrays accessible. There is no promise of immediate CLR garbage collection.

## Remaining constructor dependencies

Protected receiver creation invokes `f89b9d` at `f8e737`. The initializer still calls `f88c20`, `f8e994`, `f9d5c4`, then this tag initializer, followed by `f861af`, `f86477`, `f85b35` with function address `f8e328`, and `f86223`. Full error cleanup through `f8e773`, VM stacks, strings, closures, native library registration and protected execution are not closed by this slice. KLua's child construction at `4ba7b6`, null-receiver diagnostic, exception cleanup and later registry/reference side effects remain separate boundaries. An actual context/tag/restore test proves those finite held effects only.

## Compatibility and reproducible acceptance

Baseline: `0c14bb921eac1005aef2e479de6c749c24334f70`. The only existing production change is one class declaration gaining `partial`:

- Before FreshTable SHA256: `2a9ee60cc693fec1e9a28eb40a1a516bd6e962bd7dff1bef3b0ce7e08ccde2ad`
- After: `862139b36cd0dab5bb2d18cf22a1dd72022a7da05be71df9abbdae73468c91ad`

`fresh-table-compatibility.json` pins those complete files, the exact one-occurrence inverse, and the required new partial's complete hash. The aggregate driver pins that manifest's own hash. It rejects a changed old function, another declaration variant, a changed/missing required partial, additional unreviewed assembly source, or changed/missing manifest. No historical manifest, C# assertion source or strict checker is altered.

**The four old ProducerWords/ContextArrayOwned dependency checker/copy commands directly against the new declaration remain strict and reject its changed hash.** This behavior is tested and recorded, not described as those old commands succeeding unchanged. This stage instead provides one reproducible aggregate entry:

```sh
GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf \
GS_FOUNDATION_REPO=/path/to/current-target \
bash tests/GsFoundation.LuaTagTable/run-tests.sh
```

It accepts only the pinned historical before or reviewed exact after version, reconstructs a complete historical dependency snapshot, and builds a separate integrated snapshot containing the new partial. It reports separately:

- Historical proof: four unchanged original-byte verifiers run against74 exact historical files
- Integrated behavior: all four old C# suites compile against the new assembly; their nine JSON results match historical results exactly
- New tag behavior: actual owned allocation, same-state integration, row evidence, limits and disposal tests
- Exact compatibility: ten positive/negative cases and four reproduced historical strict-command rejections
- Default references: an independent ordinary project layout reproduces all four new outputs

Both dependency trees, build products and test outputs are under `runtime/gs-foundation/lua-tag-table`; no build targets the source foundation tree. Source code is statically read; original GS/native/Lua code is never executed. The source ELF is not included in this payload. No worlddb, derived authority, game-world creation or script evaluation is involved.
