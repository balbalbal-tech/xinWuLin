# First stdin wrapper: static contract

This is a static specification and independent Python verification package. It contains no C# resource implementation, no host resource, no observed process pointer, and no runtime success claim. The prospective normal fragment starts at f992cc and ends when the first f97815 call returns to f992f0. The subsequent stdout setup is excluded.

The original ELF is fixed by SHA-256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. The source baseline is commit 10949494120078b8002107fa65d36751e01cf623. Its recovery index describes a partial checkout of 1,477 files, without a Git clone. The committed baseline-sources.json is sufficient for portable verification: all 14 relevant files are always checked against their original Git blob IDs, SHA-256 hashes and byte sizes, alongside the fixed contract commit, four prospective before hashes and ELF. The original recovery index is optional additional provenance and is not required from a normal Git checkout. When explicitly supplied, its original hash, fixed commit, all 1,477 indexed paths and each of the 14 pinned entries must match; a bad index is rejected. This package does not claim a full build or a repeated full-checkout acceptance.

## The resource boundary

The source has two distinct loads:

- f992d3 reads GOT slot1e8e008. Its R_X86_64_GLOB_DAT relocation resolves the address of the imported `stdin` object from libc, version GLIBC_2.2.5
- f992da reads the FILE* value stored in that variable

The GOT slot address, the address of the `stdin` variable, and its FILE* value are different things. The ELF's undefined symbol value0 is not a runtime NULL-stream observation. No actual stdin variable or process memory is read by this package.

f97815 receives the receiver, the original16-byte control payload view, the external FILE* and the `_INPUT` name. It reads the actual tag from control payload+8, which the accepted predecessor produced as6. f85b60 validates that tag, captures the destination stack slot, and calls f8efb2. The lookup first compares userdata payload identity at+08; only when that identity matches does it read/compare the object's tag. The request−1 wildcard check follows the actual tag comparison. This package does not broaden the future fixed caller beyond its real tag6 path.

On a miss, f8eece receives length0 and the non-NULL external identity. It allocates40 bytes, writes mark0, nextNULL, length0, tag0, and the external identity at+08, then charges source b0 by37. This is a header-only object. It must not expose the existing internal16-byte payload view or be padded into the old56-byte control object.

## First userdata-bucket growth

The actual predecessor has one userdata object, bucket size1 and count1. Insertion writes the new object's next to the existing control object, publishes the new head, then increments count to2. The unsigned count/size comparison necessarily reaches f8ed5a and requests size2.

The original userdata hash is:

```text
uint32(pointer >> 3) & uint32(size - 1)
```

The initial lookup/insertion mask is0. During growth, the new mask is1 and therefore depends on bit3 of each actual payload identity address. The control object's input is the address of its internal payload, while the external object's input is its external identity pointer. The source explicitly distinguishes the string-bucket field at receiver+58: strings load their stored hash; userdata uses the+08 payload pointer shifted by3. Reusing the string hash here would be incorrect.

The source sequence in f8eb3a is:

1. Allocate16 raw bucket bytes and clear each of the two slots
2. Read old buckets in increasing index order
3. For each object, save its old next before modifying that link
4. Compute the new bucket, write object.next from the new head, then publish the object as new head
5. Release only the old bucket allocation at f8ec6a
6. Charge source b0 by8 at f8ec96, publish size2 at f8eca4, then publish the new bucket pointer at f8ecae

The first traversal visits the new external object, then the control object. If both hashes select the same new bucket, head insertion produces control→external; otherwise each ends in its own bucket. The Python model checks all four pairs of symbolic bit3 residues. These are mathematical cases, not invented live addresses or resource handles.

Before the final size/pointer stores, a released old-array view can still be named by the source field prefix. The future implementation must preserve this diagnostic state while keeping independent ownership of every live object and the new array. It must not reconstruct ownership from a partially rewritten native next chain.

Only after the allocation/insertion/resize producer returns does f8f05d store tag6. The stack payload store at f85bcd follows that return; f85bd8 writes type0, then the limit check and f85c12 top advance follow. The actual global assignment and its captured-top pop occur afterward. An allocation, pin, owner or resize failure cannot be reported as a tagged, pushed or globally registered stdin object.

## First global and predicted boundary

The prior accepted reference vector has b0=171150 for raw10000, top1, strings80 and reference count3. The first wrapper adds source37 for its header and8 for bucket growth, giving the conditional normal prediction b0=171195. It leaves userdata count2/size2 and top1 after the global pop.

The actual `_INPUT` key already exists in the intern owner. Its hash selects main44 in the64-slot global table. The proven displaced-node branch moves the existing foreach closure44→18 and repairs predecessor22, then installs `_INPUT` at44 and leaves firstfree12. These positions are model results, not constants to write into a future implementation. That implementation must execute the current owner/node lookup and actual placement.

The conditional post-state has60 global keys, strings80, closures60, and the original control userdata still at stack cell0. The new global value is type0 with the real external-header reference. The candidate ends at f992f0 before the second binding is prepared. The containing library has not returned.

## Original close and GC ownership

f97815 performs no FILE read, write or close. The explicit close helper f978e3 compares its FILE* with the then-current stdin, stdout and stderr variables. A match returns1 without retagging or fclose. A nonmatching pointer is pushed with the open tag, retagged using control payload+12 (tag7), then passed to fclose; only fclose's zero return becomes success. The tag write precedes that call and is not rolled back on a close failure.

The GC helper f979e5 also skips fclose for a match with any of those then-current standard-stream identities. Its nonstandard path calls fclose and returns0 without the explicit-close retag sequence. This is not a permanent standard-stream flag in the userdata. Reassigning the external globals could change subsequent identity comparisons. Neither close helper, GC dispatch nor registered library function is executed here.

## Proposed NEW managed adapter, not implemented

The future managed initializer needs an explicit real resource owner. The bounded design is a test owner that actually owns a temporary input FileStream and pinned identity storage; the initializer receives a typed lease. It does not automatically open Console/stdin or a user file, and does not accept a bare numeric address, Stream.Null or an empty substitute handle as evidence of a FILE*.

The external hash witness comes from the stable address of provider-owned pinned identity storage. It is explicitly a NEW mapping, not the FileStream address, an OS descriptor or an original FILE*. The internal witness comes from the actual owned56-byte control backing plus checked offset40. Original native pointer contents remain unknown in a separate evidence layer. Applying the original arithmetic to NEW addresses can change bucket topology; matching the old process's FILE-address topology is not claimed.

Leases must be canonical for their actual owner and receiver. Logical owner disposal immediately revokes new acquisition and current hash access. Physical temporary-resource and pin release is deferred until the last borrow is released. Historical diagnostics may describe a past valid observation, but no operation may continue hashing a revoked or released witness. Userdata disposal only releases its borrowing obligation; original stdio close/GC functions remain absent.

The initializer itself can be tested with zero content reads, zero content writes and zero resource closes when given an already-owned lease. Temporary-resource creation and eventual owner cleanup are separate NEW actions and must be reported separately. No such resource or lifecycle test has been run in this deliverable.

## Prospective four-file scope

The exact before hashes are in evidence/baseline-sources.json. There are no shared source edits in this package.

- Recovered_Userdata.cs: preserve the56-byte internal object API; add a distinct40-byte external shape, actual typed ownership, pin lifetime, multiple-object lookup and bounded1→2 userdata bucket migration
- Recovered_TableNodeStrings.cs: hold/account/release userdata node-value references; clear a superseded userdata reference at the actual closure payload store
- Recovered_StringValue.cs: clear the superseded userdata reference at the actual string payload store
- Recovered_StringReferenceInitialization.cs: prove the same startup completed its prior boundary and borrow the original control payload

Existing bucket cleanup already invokes the userdata-head cleanup hook, stack cells already hold actual userdata objects, and the existing cold-storage/node-reference aggregates can account for new backing through those owners. The first relocation moves a closure and uses the already closed branch. No change is proposed to the old Capture input domain or to existing32→64 rehash. Unsupported relocation/rehash cases involving userdata must stop instead of dropping a typed reference.

The planned runtime matrix is recorded with NOT_RUN status in contract.json: real provider lifetime, owner mismatch/revocation, actual address witnesses, same/split bucket graphs, each failed source prefix, all mixed payload overwrite directions, actual global/pop behavior, zero initializer I/O and affected old-suite comparisons. Source charges37+8 are proved here. Future NEW backing/reference/pin budgets must be measured from the real implementation and must not be described as native FILE size or total CLR heap cost.

## Independent static verification

Only Python's standard library is required. No SDK, native-library loading, resource creation or original executable invocation occurs. From this staged root:

```bash
python3 -B tests/GsFoundation.LuaStdioInputContract/verify-static.py \
  --elf ../../analysis-inputs/SO2GameSvrD.unpacked.elf \
  --target ../../target \
  --output-dir runtime/static-verification
```

The command above is the portable entry point and does not read a recovery index. To additionally verify the original recovery provenance when that file is available, add `--recovery-index /path/to/verified-source-recovery.json`. The result explicitly records `recoveryIndexVerified` as false or true. An explicitly supplied missing or incorrect index is never silently ignored.

The script checks source Git blobs/SHA/size, ELF imports and instruction bytes, relative call targets, hash arithmetic, symbolic link order, lookup order and the first global-placement prediction. The disassembly file is a human-readable companion; nearby symbol labels are not adopted as helper names. No ELF binary is included in this package.

Later stdout binding, standard-stream aliases, the `_STDERR` insertion that reaches the64→128 node-rehash boundary, GC-method installation and full library return remain dependencies outside this first-item contract.

Frozen static results: portable mode passed 189 checks with recoveryIndexVerified=false; optional indexed mode passed 206 checks with recoveryIndexVerified=true. Both produced the identical source/symbol digest and byte-identical symbolic cases. A deliberately bad index was rejected before any success result was written. Both modes retain the same 14 source pins, four before hashes, fixed commit and ELF requirements, covering 12 original byte ranges (2,011 bytes), 66 instructions, 17 call edges, 4 import relocations and all 4 symbolic first-resize residue pairs. Resource implementation, runtime lifecycle tests, dotnet tests and original/native/Lua execution remain absent.

The checks are repeatable with `tests/GsFoundation.LuaStdioInputContract/test-portability.py`, using the same required ELF/target/output arguments. Its optional recovery-index argument enables the extra indexed comparison; its portable and bad-index checks work without the local provenance file. Results are recorded in evidence/static-results.json, evidence/static-results-with-recovery.json and evidence/portability-results.json.
