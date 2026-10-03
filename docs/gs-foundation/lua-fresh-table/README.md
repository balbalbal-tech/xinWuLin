# Fresh table allocation at 0xf8f6e8

This slice implements the finite **normal fresh-table state path with NEW managed allocation**. It owns real table headers, node storage, a table-root chain, mark/self identity and the final first-free position. It preserves the published partial header before node allocation and distinguishes terminal NEW failures from original return values. It does not create a Lua VM, registry, KLua object, script or NPC, and it is not connected to the existing registry or context-selection modules.

The original exception/diagnostic transfer, native allocator, collector, insertion/rehash and table destruction are not replaced with success callbacks. No original GS, native function or Lua script runs. Production changes are confined to the new `server/GS/LuaFreshTable` project; all prior modules are unchanged.

## Original normal closure

Fixed ELF SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

`f8f6e8..f8f79c` receives a runtime receiver in RDI and signed int32 requested size in ESI, returning a table pointer in RAX on the normal path. Its only calls are `f8b008` (allocation), `f8b0a0` (size rounding), and `f8f587` (node-vector setup). Those stripped functions have no exact dynamic method symbols, so production names remain address-qualified. Bounded instruction-aligned disassembly verifies this complete direct/indirect call footprint.

The exact order is:

1. `f8f708 -> f8b008(receiver, null, 40)` obtains a40-byte header
2. `f8f715` writes header+8 DWORD4; the exported `luaO_typenames` array labels type4 as `table`
3. `f8f728` stores old receiver+50 into header+18, then `f8f734` publishes the new header at receiver+50
4. `f8f740` stores self at header+20; `f8f748` stores header+c DWORD0
5. `f8f762` increases receiver+b0 QWORD by40, with original64-bit wrapping
6. `f8f76d` clears the header+0 node pointer; header+10 first-free is still unwritten
7. `f8f777` sign-extends the requested int32 to64 bits; `f8f77c -> f8b0a0` returns the strictly larger power of two, minimum4
8. `f8f792 -> f8f587` allocates and initializes that node vector
9. `f8f797` returns the same header pointer

Source publication is before node allocation. The managed API requires exclusive access and first exposes the partially initialized header after step6. Delayed external visibility until that point is NEW safety, not a claim about native thread visibility.

## Node-vector helper and known bytes

`f8f587` compares the unsigned64 node count with0x7ffffffd. Above that threshold it calls the unimplemented error path `f89a38`; it has no normal source rejection code. In the supported fresh path, the count is a small positive power of two and the prior header+c size is the proved source0.

The helper calls `f8b008(receiver, null, count*40)` at `f8f5da`, then publishes the node pointer at `f8f5e6`. For each40-byte node it writes, in order:

- value type DWORD1 at node+16 (`f8f62f`)
- key type DWORD1 at node+0 by copying the just-written type (`f8f636/f8f639`)
- next QWORD null at node+32 (`f8f65a`)

The exported type-name entry1 is `nil`. The two payload unions and the DWORD alignment padding are **not written**. They remain unknown, even though the NEW managed byte arrays happen to begin with CLR zeros. Exactly16 of40 node bytes become known. Nil type does not imply a known zero payload union.

After initialization the helper updates receiver+b0 by `(newCount - signedOldSize)*40` in64-bit machine arithmetic, stores header+c new count at `f8f6b5`, then stores header+10 as the actual last node address at `f8f6dd`. The fresh subset uses oldSize0 only; it does not implement resizing an existing nonempty table. The final first-free position in C# retains the actual node-storage object and last index rather than inventing a native address.

Both direct context callers supply16 (`f8e4e0/f8e4e8` and `f86c09/f86c11`). Because rounding is strict,16 produces32 nodes,1280 node bytes and1320 total logical native-request bytes including the header. An explicit edited operand32 creates64 nodes instead; no input ELF is modified for that test.

## Receiver initialization, lists and GC boundary

The receiver allocation path `f8e590` requests0xf0 bytes through `f8b008` with a null receiver; it checks allocation success before writing fields. Only afterward `f8e654` sets root+50 to null and `f8e6a8` sets accounted bytes+b0 to0xf0. The protected initializer call is later at `f8e737 -> f89b9d`. These addresses establish the original initialization producer and ordering. Importing an empty root and a raw counter into this module does not assert that allocation, protected initialization or the rest of a VM has run. The imported counter is not silently forced to0xf0.

The table root is a real later collector input. `f8a8c6` starts at receiver+50, reads table+20 and compares it with self. The equal branch unlinks through table+18 and calls `f8f79d`; the other branch resets mark to self and keeps the element. This proves the root/next/mark relationship. Neither this collector nor its broader marking dependencies run in the managed component. Publishing a table on this chain is not registry registration, a script reference, or proof of a complete collector implementation.

The later free routine `f8f79d` decreases b0 by40×(size+1), frees node backing, then frees the header. NEW cancellation/disposal below deliberately has its own result and lifetime contract; it does not claim to have executed that routine or original GC.

## Rounding and exact error boundaries

`f8b0a0..f8b0c5` initializes unsigned64 p=4, shifts left while p<=n, then returns p. It is strict round-up:0..3→4,4→8,15→16,16→32. Positive int32 requests below2^30 have a rounded count no greater than2^30; requests at least2^30 round to2^31 and reach `f8f587`'s original error call.

A negative signed int32 is sign-extended before the unsigned comparison. The shift eventually produces0;0 remains<=that unsigned request forever. The recovered arithmetic model detects this cycle without executing an unbounded native loop. Production rejects negative requests in a clearly NEW preflight. In the original code this rounding point occurs after header publication and accounting; the NEW early refusal must not be represented as an original untouched-state return.

`f8b008` uses the exact exported `__libc_realloc` on its normal nonzero-size path. A block size greater than unsigned64 0xfffffffffffffffc invokes `f89a38`; a null allocation result with nonnull receiver invokes `f89a75(receiver,4)`. With null receiver a failed allocation returns null. The fresh-table caller then requires a successful nonnull allocation before its dereferences.

The error routes are not all no-return:

- `f89a38` may first call the unclosed `f8997e` message path, then calls `f89a75(receiver,1)`
- `f89a75`, when receiver+28 is nonnull, stores the status at that recovery block+d0 and calls the imported `longjmp`
- with receiver+28 null it can enter original logging, including `fopen`, an indirect printf target, `fwrite` and `fclose`, and eventually reach a normal return at `f89b9b/f89b9c`

Thus the recovery does not assume that all errors unwind, retry, roll back, or return a convenient failure value. If the unprotected path returns after allocation failure, the original producer can subsequently dereference null. Error-message callbacks, longjmp state, logging, native OOM behavior and exceptional cleanup remain unimplemented. They are never called through a placeholder or acknowledged as successful.

## Concrete managed ownership and failure contract

Namespace: `Jianxia2.Server.GS.LuaFreshTable`. The standalone project has no VM/registry dependency.

`Recovered_TableOwner.NewFromObservedEmptyRoot(observedB0, limits)` is a NEW import of an explicit known-null root and explicit raw uint64 accounting observation. It does not accept a caller-supplied nonempty/foreign root. Subsequent nonempty roots can only arise from actual tables allocated by the same owner. This is an owned root/accounting fragment, not a VM token. Callers must serialize access; one pending operation owns the unpublished-completion boundary exclusively.

`NewBeginFreshAtF8f6e8(size)` performs NEW admission for unsupported arithmetic, per-table/node limits and header backing limits. These refusals precede allocation and carry no operation/source return. On admission it actually allocates the private header arrays, performs the original ordered header/root/counter writes and returns a `HeaderPublishedAwaitingNodes` operation. The linked header, previous root and self-mark are actual managed object identities.

`operation.NewAdvance(owner)` actually allocates node backing and knownness storage, applies the source node writes, accounting, size and first-free stores, and yields `ManagedNormalCompletion`. `ManagedNormalReturn` exposes the actual live table only then; it becomes null when that backing is later disposed. `OriginalReturn` stays null in **every** phase because this adapter never observes or creates an original native return address. A managed completion is not an original stream, Lua runtime or registry success claim.

Header and node properties keep numeric knownness separate from reference identity. In particular `FirstFreeAt10` returns `New_NodePositionObservation(IsKnown, Position)`: the partial header reports `IsKnown=false`, not a proved null pointer. After completion it reports the same storage object and last node index. `ObserveHeaderByte` identifies nonnull managed references without fabricating numeric pointer bytes. `ObserveByte` for nodes returns null/Unknown for all unwritten payload/padding.

If a node backing budget is insufficient, the actual new header stays published and b0 retains its earlier+40. The operation becomes terminal `NodeBackingBudgetUnavailable`; repeating Advance is rejected. An actual CLR `OutOfMemoryException` at node allocation likewise becomes terminal `ManagedNodeAllocationFailed` with the held prefix intact. No source `f89a75` is claimed to have run or returned. The first budget stop is before the normal node allocator call would have been replaced; it is a NEW resource condition, not an original source error observation.

`NewCancel(owner)` is explicit NEW rollback for the current exclusive incomplete head only. It restores the saved previous root/counter, drops the actual new header/node-array ownership and invalidates its views. It preserves all completed old tables and arrays. Foreign, repeated, stale and completed-operation cancellation is rejected before changes. No caller callback decides that release succeeded. A failed operation cannot be retried into an apparent original success.

`Dispose()` is explicitly NEW owner disposal: it walks its owned chain and drops actual header/node arrays, invalidates views and clears managed ownership. The last source b0 value remains historical metadata, not a claimed result of original table free. This does not force CLR collection or promise an immediate process-memory reduction. Small operation/table metadata objects can remain reachable through caller handles; disposed backing does not remain available through those handles.

## Resource bounds

Every live header owns40 data bytes plus40 evidence bytes. Each node owns40 data bytes plus40 evidence bytes within two contiguous arrays. The budget therefore uses `80*(1+nodeCount)` for completed table backing, not the compressed size, source counter or just the logical node payload. Source b0 arithmetic remains independent and wraps as the original QWORD instructions do.

Default limits are65536 nodes per table,256 held tables and8MiB total owned backing. Hard configurable ceilings are1048576 nodes,4096 tables and64MiB owned backing; the tighter applicable limit controls admission. Per-table rounding/limit checks precede header creation, while the node-backing check occurs after the source header prefix so failure can be represented honestly. Header/object/array headers, references, counters, result objects, temporary snapshots and CLR overhead are additional metadata, not included in the byte-array budget. The table-count cap bounds module-held metadata; external callers retaining unlimited completed/cancelled metadata handles are outside the module's allocation accounting.

Unexpected CLR OOM handling is present but was not forced by exhausting the process. Deterministic budget faults test actual prefix storage and cleanup without installing an allocator-success callback or running original failure paths.

## Verification and upstream comparison

Tests exercise explicit prior observations, real partial/complete identities, strict rounding boundaries, raw uint64 counter wrapping, unknown payload/padding, first-free knownness, actual maximum-default backing, edited requested size, real post-header budget failure, terminal retry rejection, two preserved old tables during cancellation, foreign/stale ownership, view bounds and actual backing invalidation on NEW disposal. Test input states are synthetic explicit observations, not snapshots of a running original VM.

The byte verifier checks10 bounded ranges/1893 original bytes,24 direct call targets, key machine instructions, exported names/type labels, original initialization/caller operands and the complete normal call footprint. An independent Python arithmetic/byte model compares110 C# normal-state vectors. Two compact evidence files regenerate identically. No full VM source, original binary, credentials, scripts, original package or worlddb input is included.

The official [ltable.c](https://www.lua.org/source/4.0/ltable.c.html) normal `luaH_new`/`setnodevector` structure matches the examined ELF sequence. [lobject.h](https://www.lua.org/source/4.0/lobject.h.html) supports the field/type interpretation; [lobject.c](https://www.lua.org/source/4.0/lobject.c.html) shows strict rounding. [lmem.c](https://www.lua.org/source/4.0/lmem.c.html) and [lstate.h](https://www.lua.org/source/4.0/lstate.h.html) provide allocator/state concepts. These official web pages are labelled4.0.1 while the ELF reports4.0. The comparison does not establish a complete fork revision, symbol name, ABI, native error behavior or drop-in runtime compatibility. Only those pages were read; no runtime/source archive was downloaded, built or executed.

## Reproduction

```sh
GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf \
bash tests/GsFoundation.LuaFreshTable/run-tests.sh
```

For isolated staging add `GS_FOUNDATION_REPO=/path/to/read-only/target` for unchanged dependency checks. Local project references need no override. All generated outputs are rooted under `runtime/gs-foundation/lua-fresh-table`; SDK output/intermediate paths are set before SDK.props. The frozen whitelist contains only this new module, tests, compact evidence and documentation.
