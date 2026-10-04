# Actual string lookup, insertion and bucket resizing

This function group implements the normal string path `f8ed61 → f8ecb9 → f8eb3a` using actual held string objects and the same `Recovered_BucketStorageOwner` and `Recovered_TableOwner`. The source's +58 size, +60 count and +68 bucket storage actually drive lookup and change on insertion/resizing. There is no auxiliary HashSet standing in for that state. Duplicate lookup returns the same object. Resizing releases the old bucket array while retaining and relinking the original string objects.

The authoritative decoded ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. No exact exported names exist at these three entries; managed names stay address-qualified. Original native code, GS and Lua are not executed. No worlddb or client-derived authority is used. This group does not initialize18 keywords, collect strings, register scripts, construct a VM or make one ready.

## Complete admitted normal source path

`f8ed61` receives receiver RDI, byte pointer RSI and unsigned64 length RDX. Its entire normal call set is the published hash `f8eacf`, memcmp, the previously audited allocator `f8b008`, memcpy and insertion helper `f8ecb9`.

1. Compute the exact published hash. Select a bucket using the low32 hash bits AND the DWORD(size−1), then sign-extend the selected index to address the original array. The managed domain admits actual positive, power-of-two arrays produced by this owner
2. Follow the actual head/next chain. Check QWORD length at node+10; only when equal, compare exactly that many bytes at node+24. A zero memcmp result returns that existing object. The stored hash itself is not an extra equality test
3. On a miss, allocate len+37 source bytes. Write DWORD+20=0, QWORD+18=null, QWORD+10=len, QWORD+00=hash and DWORD+08=0. Bytes+0c..0f remain unknown. Copy len actual bytes to+24 and write the trailing NUL
4. Add len+37 to the same receiver QWORD+b0 at `f8ee9e`, modulo64 bits. Only then call insertion
5. At `f8ecb9`, set node.next to the previous bucket head (`f8ecec`), publish that node as head (`f8ed0a`), read/increment/store QWORD count (`f8ed1d`)
6. Compare the new count unsigned against the sign-extended DWORD size. Resize only if count>size and the signed size≤0x3ffffffd; double size with a DWORD operation. The managed count/size are actually owned bounded states, not arbitrary imported counters
7. In `f8eb3a`, allocate8×newSize, then explicitly clear each new pointer slot. Visit old buckets in increasing index order and each old chain from head onward. Save each node's old next before changing it. In the admitted receiver+58 branch, choose the new bucket from that same node's QWORD hash, prepend it and proceed through the saved old next. Colliding chains can reverse; object identities never change
8. Release the old bucket allocation at `f8ec6a`; then add8×sign_extend32(newSize−oldSize) to the actual +b0 at `f8ec96`; store new DWORD size at `f8eca4`, then publish the new array pointer at `f8ecae`. Return the originally created object

The generic original resize helper also has a receiver-relative branch for another table. This implementation supports only the string table at receiver+58, proven by `f8eea9` before the insertion call. It does not claim the userdata branch is restored.

## Actual representation and byte semantics

The existing two-bucket initializer remains unchanged. `NewEnableStringStorage` requires its actual completed result, actual size1/count0 and the actual first bucket containing a source-known null. It allocates typed-head metadata corresponding to that existing eight-byte array. This is a NEW representation setup, not an observed boolean granting VM or registry readiness. No caller can import arbitrary string nodes or a fabricated registered set.

A resized `Recovered_SingleBucket` retains its historical API/type name but owns a real byte[8×N], actual managed-head array and head-knownness array. `StorageAt68` changes to that actual new object. The old object releases its raw and typed arrays and refuses observations afterward. `StorageAt80` and the second table's source fields remain untouched.

The old `ObserveWord`/`ObserveByte` API refers to the first eight-byte slot. When its head is non-null, its numerical pointer bytes are unknown, not zeros and not an encoding of a CLR address. A null first slot can truthfully read0 even if a different slot is populated. New per-slot observations distinguish known null, known managed object identity and unknown numerical pointer bits. Clearing a new array explicitly establishes source-known null slots; allocator-provided CLR null/zero values alone do not establish source knowledge.

Each `Recovered_StringAtF8ed61` owns len+37 raw bytes and len+37 byte-evidence entries. Its Next field is an actual object reference. Non-null next-pointer bytes are marked ManagedReference with no numerical value; a source null has known zero bytes. Unknown padding remains unknown. Node constructors and pointer mutation are internal; normal callers obtain bodies only from actual operations. Payload copies returned to a caller are defensive copies.

The source memcmp return is used only for zero/nonzero equality; exact span byte equality implements that branch, without culture, encoding or string normalization. The source memcpy copies from the actual input span into a distinct new allocation. Non-overlap follows from the new body allocation, and the managed method bounds both spans. Input mutation after return cannot change the owned payload. Embedded NUL and high-bit bytes are preserved; this is the explicit-length intern entry. The separate strlen wrapper remains unimplemented.

## Partial operations and resource lifetime

`NewBeginStringAtF8ed61` returns an existing object immediately on a hit. On a miss it performs actual allocation, header/body copy, charge, link and count writes. If resizing is required it returns an explicit `InsertedAwaitingResize` operation with no ManagedNormalReturn or numerical original pointer. The inserted node is inspectable as `InsertedObject`; this is not a successful native return.

The split before resize allocation is NEW. The original function makes that nested call synchronously. Required session/result allocation occurs before source publication. After the insertion charge/link/count block and after successful resize allocation, the admitted normal continuation requires no additional heap allocation or callback. Tests inspect compiled IL at both boundaries; normal result/observation constructors are value types. Helper span operations use already owned memory. Exception construction on an invalid lifetime or out-of-domain misuse is not treated as normal source behavior.

Capacity, steady-backing and resize-peak budget failures are checked at the resize allocation boundary, after the actual insertion prefix. They retain the node, current old array, chain, count and prior string charge. No rollback or automatic retry can convert this into original success. The allocator's error transfer/possible error-handler return remains unimplemented; managed OutOfMemoryException is a truthful NEW failure, not an invented native return code.

`NewAdvance(owner)` accepts only the exact owner's pending operation. It detects demonstrated changes to borrowed table root/counter/pending/disposed state and retained array/count/size before rehashing. `NewAbandon(owner)` preserves the inserted prefix and keeps continuation blocked; it does not unlink the node or subtract source accounting. Repeated/stale/foreign requests are rejected. This is a NEW exclusive single-threaded, non-reentrant domain, not a cross-fragment lock, ABA guarantee or security boundary.

`BucketStorageOwner.Dispose` concretely releases every string body/knownness array owned by its allocation chain, then releases its bucket raw and typed arrays. Hash links and allocation-ownership links are distinct; releasing an old array during resize does not release those strings. Dispose also works after a premature borrowed TableOwner disposal because it does not need to restore that borrowed state. Every released object invalidates content access. Historical +b0 and unrelated table/tag/stack objects survive. No native GC, callback, counter decrement or VM destructor is claimed.

## Bounds and accounting

Limits are immutable for an enabled owner. Defaults:1MiB input,16,384 held strings,65,536 buckets,32MiB steady backing and64MiB resize peak. Hard bounds are4MiB input,65,536 strings,1,048,576 buckets,256MiB steady and512MiB peak. Rejecting a nonexistent giant span is not simulated; actual input.Length controls all copies/hash reads. Native size_t overflow/unsafe memory outside this valid bounded domain is not executed.

The source charge for a string is exactlylen+37; a resize charge is exactly8×the signed32 difference after its DWORD subtraction. These source arithmetic operations are distinct from NEW memory budgets. The pure `Recovered_StringResizeArithmetic` tests raw widths/signs without claiming the presence of corresponding giant arrays or counters.

Backing budgets count actual raw/evidence byte-array lengths and managed head slots budgeted at IntPtr.Size, plus one knownness byte per slot. They include the existing second eight-byte bucket and old/new arrays simultaneously at resize peak. Object/array headers, operation metadata, allocation-chain fields, runtime and GC overhead are outside this count; the held-string cap bounds those object counts. `NewOwnedBackingBytes` retains its legacy bucket-raw-byte meaning, while `NewStringDomainBackingBytes` exposes the full counted string domain. This is not a measurement of total CLR/process heap or a promise of immediate GC collection.

Actual OS/CLR out-of-memory was not induced. Its catches release any partially allocated NEW backing still held locally. Deterministic budget failures exercise both pre-node rejection and post-insertion resize boundaries with real held objects; no arbitrary allocator-success callback is accepted.

## Exact shared modifications and historical proofs

Only two existing files change:

- `server/GS/LuaFreshTable/Recovered_BucketStorage.cs`: before a307b4c7ebb59134340817331c14312006d48c7d9fe4a3ae3ed3776733eac1da; after b24e8c39fb5320ba554346655f0d8533c4ab5124f51a2b35143e7444ebaf1807
- `server/GS/LuaFreshTable/GsFoundation.LuaFreshTable.csproj`: before67813069bcdd176a8b320a39307b7ad9e7db1638d73732693b7eb1495e29ffe3; after4a7cd56f3f7d90ed21103dfe9538bd6c0975c90bae43aa7de1011a2119546c81

The bucket edit adds partial declarations, moves the identical eight-byte initialization into an explicit public parameterless constructor and installs two concrete own-resource cleanup hooks. Old initialization/Begin/Advance/Cancel bodies and first-slot observation methods are unchanged. The project edit adds only the reference to the already published LuaStringHash module. All new functionality is in `Recovered_StringStorage.cs`; the original hash algorithm is reused, not copied.

`shared-delta.json` contains exact substitutions and whole-file before/after hashes. Both complete originals are retained under evidence/before. The new exact compatibility manifest accepts only the reviewed whole variants and companion source/evidence. It reverses each unique substitution and demands the complete original file SHA and original snapshot bytes. Changed methods, unknown additional sources, missing/changed manifests, altered original snapshots and mismatched project references fail. No historical manifest or checker is rewritten.

The aggregate reconstructs143 exact historical files and runs the unchanged bucket/stack/tag/context/fresh and hash proofs. Separately, it compiles the new assembly and runs all eight old C# programs with unchanged assertion sources, comparing their result/vector outputs with the historical snapshots. Old strict bucket checks directly against the new fifth source intentionally reject it; that rejection remains tested. This aggregate is the supported current combined verification path.

The new independent Python model constructs its own byte keys, stable test identities and bucket chains, and matches180 actual operations,144 real nodes,8 resizes and36 duplicate hits. Production chains are compared outputs, never fed back into the model. Test IDs denote actual object-identity observations and are not native addresses or game IDs. Two distinct64-byte strings with the same full source hash but different unread suffixes prove that lookup compares the entire payload. Three failed-resize fixtures preserve all prior effects. Source arithmetic tests and default ProjectReference tests remain separate from original native execution.

## Reproduction

Load the supplied .NET8 environment, then:

```sh
GS_ELF=/absolute/path/SO2GameSvrD.decoder-verified.elf \
GS_FOUNDATION_REPO=/absolute/path/to/integrated/repository \
bash tests/GsFoundation.LuaStringStorage/run-tests.sh
```

Every output and dependency snapshot stays under repository-root runtime/gs-foundation/lua-string-storage. All builds use Release and default project references are independently checked. Limited source evidence retains1,510 bytes across8 ranges, with input paths sanitized as `<input>`. No original binary or package is copied into the payload. The repository-relative SHA256SUMS is the frozen whitelist, plus the manifest itself.

The next unimplemented caller is the eighteen-keyword loop `f9d5c4 → f8f065`, including its returned-object+20 write. It is not synthesized from the keyword list here. Full receiver initialization, protected execution, GC, libraries, registry and script execution remain separate boundaries.
