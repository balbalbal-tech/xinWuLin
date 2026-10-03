# Owned context-array normal producer

This module holds the actual managed context array and composes the normal `0xf86a67` path with the **same** `Recovered_ContextSelectionFragment` and `Recovered_TableOwner`. Array growth copies real table references and byte evidence, releases the old array backing, and publishes a new array. The next context receives a real fresh table from that owner. No second count/current pair, table root, or accounting counter is created.

It is an explicitly bounded managed adaptation of the closed normal producer. It does not construct a Lua receiver, register scripts, execute Lua, allocate a native pointer, or establish a VM/registry-ready state. No existing production source, old regression test, verifier, or frozen manifest is changed.

## Source and proved order

The fixed decoded ELF has SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Exact bytes, selected disassembly, direct call witnesses and dependency hashes are under `evidence/`. Address-qualified names are used because no exact exported name for `f86a67` has been established; objdump's nearby `lua_dostring+offset` is not its name.

Receiver fields are signed DWORD count `+d4`, current `+d8`, capacity `+dc`, and array pointer `+e0`. The same receiver's table root `+50` and wrapping QWORD `+b0` are represented by the borrowed TableOwner. Entries are 24 bytes.

1. Compare count with capacity. Only equality enters growth, not `>=`. The source computes DWORD `capacity + trunc(capacity/2) + 1`, with DWORD wrapping, sign-extends the result, and requests 24 times that value from `f8b008` at `f86ae1`.
2. On normal non-null allocation, copy exactly count entries as three QWORDs (`f86b40..f86b52`). Spare new entries are uninitialized. Free the old array through `f8b008(old,0)` at `f86b83`, then publish pointer `+e0` at `f86b90`, capacity at `f86b9e`.
3. If supplied, output old current at `f86bb9`. **Re-read** count at `f86bbf`, assign current at `f86bc9`, then increment count at `f86bd6`. The unchanged ProducerWords module performs these stores on the same actual words.
4. Capture the chosen slot destination at `f86c01`, then call `f8f6e8(receiver,16)` at `f86c11`. Its strict rounding creates 32 real nodes. Header publication and `+b0 += 40` occur before node allocation; normal node initialization adds 1280 to `+b0`.
5. Store the actual table to captured slot `+0` at `f86c16`, then zero `+14` DWORD at `f86c42`, `+10` DWORD at `f86c72`, and `+8` QWORD at `f86ca2`. These later source destinations reload current/array. Within the admitted exclusive normal domain, the fresh-table call does not modify either field, so the captured and recomputed destinations agree.
6. Optional final output at `f86cbf`, then literal zero return at `f86cc1`.

There are exactly three normal direct calls in the producer: allocate, free, fresh table. The producer and the successful array allocate/free wrapper do not charge array bytes to `+b0`. Array resource budgets are NEW accounting, separate from the source counter. The managed normal result's `OriginalReturn=0` is the modeled literal source scalar return after all these normal effects. `NativeExecutionOccurred` is false.

## Initialization observations are explicit

The existing original initializer's capacity is 5120 (`f8e3c3`), then it allocates/publishes the array (`f8e3f6`, `f8e402`). Its loop writes each entry in this exact order:

| Instruction | Store | Bytes made known |
|---|---|---|
| `f8e437` | DWORD zero at `+14` | 20–23 |
| `f8e460` | DWORD zero at `+10` | 16–19 |
| `f8e489` | QWORD zero at `+8` | 8–15 |
| `f8e4b3` | QWORD null at `+0` | 0–7 |

The union really covers all 24 bytes. After the loop, `f8e4e8` calls the fresh-table producer, `f8e4ed` replaces entry zero's `+0` with its returned table, and only then `f8e4f4`/`f8e502` write count1/current0. The outer initialization had already written current0 at `f8e71b`. None of these observations proves that the rest of the protected initialization or VM exists.

`NewFromObservedArray` imports an explicitly supplied capacity and one observation per slot. It does not run this initializer. The 5120-entry test explicitly supplies the proved initial observations and an actual completed table belonging to the same TableOwner. Unknown input bytes stay unknown. Growth does **not** reuse initialization's zero rule: new spare entries remain entirely unknown until actual producer stores occur.

Each slot import has sixteen byte/knownness observations for `+08..+17` and a separate typed `+00` observation: unknown, known null, or an actual same-owner completed table. A foreign table, unknown table marked non-null, malformed byte evidence, or incomplete source chain is rejected. Native pointer bytes or catalog tokens cannot be imported as a table identity. All caller-owned payload/evidence arrays are copied.

## API and result/lifetime contract

Production namespace: `Jianxia2.Server.GS.LuaContextArrayOwned`.

- `Recovered_ContextArrayOwner.NewFromObservedArray(selection, tables, capacity, slots, limits)` owns the new array only. The two passed fragments are borrowed by identity; their source fields are not copied. Both fragments can belong to only one live array wrapper. This NEW claim rule is not a VM certificate.
- `NewBeginAtF86a67(newIndexOutput, oldSelectionOutput)` performs permitted growth and word stores, then starts the actual fresh table header stage. A result either reports NEW admission rejection with no producer writes, or exposes an inspectable operation, including partial writes and table admission failures.
- `operation.NewAdvance(owner)` can advance only `TableHeaderPending`, once. It allocates/initializes actual nodes through the same TableOwner, then performs the slot and final-output stores. A table-node failure keeps its actual header, old chain, counter, array and words inspectable. There is no retry that converts a terminal failure into original success.
- `NewCancel(owner)` validates actual active owner/operation identity. If a table header is pending, it first invokes that actual TableOwner's NEW Cancel. Only after that succeeds is the operation marked cancelled. This releases the unfinished new table and restores its prior table root/counter; **array publication, released old array, and count/current prefix are retained**. That wrapper becomes terminal and cannot start a fresh call as an implicit retry.
- `Dispose` cancels its pending table through the same mechanism and releases its own actual array buffers/references. It does not dispose the borrowed table owner or old/completed tables, and it does not rewrite count/current. Completed tables remain in the table owner's actual chain until that owner is disposed. Repeated successful Dispose is harmless.

At all incomplete/admission/error boundaries `OriginalReturn` is null. Source `-1` at `f86af1` occurs only when the native growing allocator actually returns null. A NEW budget rejection or managed allocation exception is not evidence that this branch ran. `f89a75`, longjmp/error logging, GC, tag-table allocation, library registration and later KLua calls remain outside this module.

The supported producer domain requires nonnegative capacity and count in `[0, capacity]`, representable bounded allocations, live complete borrowed table state, and exclusive non-reentrant access. These are NEW admission restrictions, not newly inferred native checks. The native signed/wrapping expression, including excluded negative/extreme cases, is checked statically without attempting native nontermination or huge allocation.

The full adapter accepts only independent external output cells, matching the proved KLua caller's object `+118` and stack-local outputs (`f650a9..f650be`). Either output may be absent, and both may be the same external cell; old store history and final value are reported separately. Receiver-word output aliases are rejected before any writes. The previously published ProducerWords leaves still support the broader exact whole-word aliases. No unaligned/partial alias or output overlapping the array/capacity is represented by this API.

During import and throughout each operation, including the interval between Begin and Advance, callers must not concurrently mutate/dispose/reenter the borrowed fragments or import buffers. The adapter checks recorded count/current observations and pending table-root identity before advancing. Detectable drift returns `DependencyChanged`; this check is not synchronization or complete detection of all possible external mutations. If a caller prematurely disposes the borrowed TableOwner, Cancel/Dispose fail truthfully and retain the array/session state; they do not pretend to have received a successful release. This is a tested violation of the exclusive lifetime domain. There is no repair/rebind API or automatic retry for that violation: the caller must maintain borrowed-owner lifetime until completion or successful cancellation. The retained array has not been deterministically released; eventual CLR collection after all related references are abandoned is outside the release contract. A subsequent Dispose is not advertised as recovery while the borrowed owner remains disposed.

## Resource budgets

A context array has actual backing of `24N` bytes plus `24N` evidence bytes and `N` managed table reference slots, counted as `(48 + IntPtr.Size)N`. The original allocation request is only `24N`. Default caps are 65,536 entries, 8 MiB array backing, and 16 MiB simultaneous old+new array backing during growth; hard bounds are 1,048,576 entries, 128 MiB backing, 256 MiB growth peak. The count/capacity cap is checked before allocation. The fresh-table owner independently enforces its actual header/node backing budgets; those bytes are not included in the array cap or charged twice to the original counter.

These limits describe backing arrays/reference slots, not total CLR/process heap. Array object headers, owner/operation/trace metadata, claim-table metadata, the import's bounded temporary table-reference set (at most 4096), caller observations and CLR allocator overhead are additional. Growth releases the old buffer's actual byte/evidence/reference-array fields; externally held old views then reject reads. Physical GC timing is not asserted. Allocation exception catches exist, but actual OutOfMemoryException injection is not claimed as tested; deterministic budget faults exercise the real held-resource cleanup paths.

## Verification and reproducibility

The pinned baseline is `82b7a95fb0a8d69fe33ef53a1c40c57ed6b8659d`. All 58 dependency files are copied by exact SHA into this stage's `runtime`, including unchanged old C# assertion sources and strict known-variant verifier. No shared source additions are required.

Run with .NET 8 and explicit original input:

```sh
GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf \
GS_FOUNDATION_REPO=/path/to/target \
bash tests/GsFoundation.LuaContextArrayOwned/run-tests.sh
```

The runner builds only against verified runtime copies, runs the new suite and all three previous suites, verifies original byte ranges and an independent scalar/failure-prefix model, regenerates evidence, and builds/runs a separate default ProjectReference layout. Outputs stay under `runtime/gs-foundation/lua-context-array-owned`.

Coverage includes actual 5120-entry initialization observations; zero and nonzero capacity; growth versus spare capacity; exact copy/free/publication order; 120 normal portable vectors; two source-prefix failure vectors; unknown evidence preservation; defensive copies; real same-owner reference chains; 100 sequential additions; real buffer disposal and invalid old views; table header/node failure and cancellation; stale/foreign/repeated operations; output alias admission; borrowed dependency drift; no source counter charge for arrays; and four deterministic outputs reproduced under default project references.

During the first development-only build, explicit references accidentally generated ignored dependency build outputs under `<foundation>/runtime`. Production sources and frozen dependencies were unchanged and were rechecked by SHA. The reproducible runner and subsequent acceptance use runtime dependency copies exclusively. This scope correction is recorded here rather than representing that initial build as read-only.

No original GS, native library, Lua script, package file, world data, or game runtime is executed or read by these tests. The ELF is read solely as static bytes/disassembly. All broader VM, registry, NPC and world readiness remains unestablished.
