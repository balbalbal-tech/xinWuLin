# Original two-bucket initialization at f8e994

This slice implements the complete finite normal writes of `f8e994..f8ea55` on two actual owned eight-byte buffers and the existing, borrowed `Recovered_TableOwner`. It does not construct a Lua VM, insert any string/userdata element, initialize a script registry, execute native code or run Lua. No worlddb input is used.

The authoritative ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The helper's complete 194 bytes hash to `59c0be95b6607757ace959ae3f6de0fd4895217c2e8dfa48619bd55ebbd51fc8`. There is no exact exported symbol at this address. Address-qualified managed names are used; objdump's nearest `lua_dostring+offset` label is not a recovered function name.

## Exact normal source order

The sole input is RDI, the receiver. Both normal calls are the already audited allocator `f8b008`, with RSI=null and RDX=8. The helper has no branch, loop, virtual call or string operation.

1. Allocate eight bytes at `f8e9b1`; publish the returned pointer to receiver+68 at `f8e9bd`
2. Allocate another eight bytes at `f8e9d2`; publish to +80 at `f8e9de`
3. Read the existing QWORD +b0, add 16 modulo 64 bits, store at `f8e9f8`
4. Write DWORD +70=1 at `f8ea03`; read it back, copy to DWORD +58 at `f8ea15`
5. Write QWORD +78=0 at `f8ea1c`; read it back, copy to QWORD +60 at `f8ea30`
6. Load the two held pointers; write QWORD zero into the second bucket at `f8ea47`; read that actual QWORD at `f8ea4e`; copy that value into the first bucket at `f8ea51`

Allocation does not establish source-known bucket bytes. Both buffers are unknown until their respective final writes. The first remains unknown while the second allocation is pending. Padding +5c..5f and +74..77 is not written or assigned a value. These fragments do not pretend to own the complete receiver layout.

The implementation uses actual buffer read-back for the last copy, and actual numeric field read-back for the two copies. C# tests inspect compiled IL to prove that the copy argument uses the exact local holding the second bucket's read result, with no intervening local rewrite. A separate source assertion pins the read/copy statements. These checks distinguish data flow from a coincidentally equal constant-zero output. The normal post-charge block has no boxing, array allocation or reference-type construction instruction; its results and observations are value types. Called clear/read/write helpers operate on already held backing. Failure-only exception creation is outside this admitted normal block.

## Producers, consumers and the next boundary

The original receiver setup writes +70=0 at `f8e5d4`, copies to +58 at `f8e5e6`, writes +78=0 at `f8e5ed`, copies to +60 at `f8e601`, then +68=null at `f8e609` and +80=null at `f8e615`. Same-receiver +b0=f0 is written at `f8e6a8`. Managed imports are explicit observations of those fields; calling an import is not evidence that this native setup or protected invocation ran.

The normal startup order is context/first table, count/current, stack `f8e518→f88c20`, this helper `f8e524→f8e994`, then `f8e530→f9d5c4`, then tag initialization `f8e53c→f8fe40`. The first bucket is read by `f8ed61` through +58/+68 for a hash bucket and byte-string length/content lookup. The second is read by `f8efb2` through +70/+80 for pointer/tag lookup. These consumer observations support the two-bucket interpretation; they do not mean their insertion or element lifetimes have been implemented here.

The first unclosed next helper, `f9d5c4`, iterates indices 0..17 inclusive over the original table at `1c1e480`. The strings are `and`, `break`, `do`, `else`, `elseif`, `end`, `for`, `function`, `if`, `local`, `nil`, `not`, `or`, `repeat`, `return`, `then`, `until`, `while`. Each calls `f8f065`, which calls strlen then `f8ed61`; the returned object's DWORD+20 is assigned the zero-extended low byte of index+3 at `f9d611`. These bytes are verified as the boundary, not inserted into a synthetic registry. Hash/intern allocation, insertion/rehashing, element lifetime and that next helper remain a later function group.

The adjacent native release `f8ea56` subtracts a source arithmetic count of bucket pointers from +b0 before freeing +68 and +80. It is not implemented or silently invoked by managed Dispose. Full original error recovery, protected invocation, native cleanup and VM close remain unclosed.

## Actual managed ownership and failure states

`Recovered_BucketStorageOwner.NewFromObservedNullBuckets(tables, prior, limits)` borrows the same actual TableOwner already used by table, context, tag and stack fragments. Only +68/+80 are explicitly observed null. The caller supplies nullable prior +58/+60/+70/+78 values. Unknown priors stay unknown until individually overwritten; there is no implicit constructor-zero assumption. Normal tests include the proved all-zero startup observations and arbitrary/unknown observations because this helper overwrites rather than reads those old numeric fields.

`NewBeginAtF8e994()` and operation `NewAdvance(owner)` are NEW split execution points. The original native function has no such suspension. Begin obtains the first actual buffer, publishes it, and returns a live operation. Advance obtains the second buffer and executes all remaining normal writes without required later allocation. Exactly one internal address-qualified +16 method mutates the TableOwner's own +b0; there is no public arbitrary counter setter or shadow counter.

Budgets and OutOfMemoryException catches distinguish first and second allocation boundaries. A second-stage rejection retains the first actual eight-byte buffer, its source publication history, unknown bytes, unchanged second pointer and unchanged prior numeric fields/+b0. It has no original return code and cannot be retried as a successful original call. The tests deterministically exercise the NEW first-budget and second-budget boundaries. Actual OS/CLR out-of-memory conditions are caught but were not forced in acceptance; no fake allocator callback stands in for them.

Every operation result records completed source stores separately from its NEW phase. `OriginalReturn` is always null: this void-like helper's incidental register value and unclosed allocator error returns are not invented. `NormalInitializationEffectsCompleted` means only these finite managed effects completed.

`NewCancel(owner)` accepts only this owner's one incomplete operation. It actually drops its first/second backing and restores its own pointer observations to their explicitly imported nulls. The completed source-write history remains in the operation. Numeric fields have not yet been changed in any cancellable phase. Cancel does not roll back or rewrite any borrowed +b0/root/table, even if an external action violated the exclusive profile. Completed operations cannot be cancelled, and a cancelled/failed operation cannot be restarted. A disposed owner rejects stale operations; another owner rejects foreign ones.

Dispose cancels an incomplete own operation when necessary and drops only its own buffers and exclusive claim. It leaves borrowed tables, contexts, stack, tags and historical source accounting intact. Held buffer views truthfully report release and refuse byte/word reads. If the borrowed TableOwner is prematurely disposed, Advance reports SharedOwnerChanged; own Cancel/Dispose can still release the independent bucket backing without accessing or restoring borrowed state. Tests cover this violation as well as external fresh-table and tag mutations between phases.

This is a NEW single-threaded, non-reentrant exclusive profile. A weak-table claim prevents duplicate bucket wrappers for the same borrowed TableOwner; it is not a VM registry, cross-fragment lock, concurrency guarantee or security check. Shared counter/root/disposed/pending-table observations detect demonstrated drift, but do not promise ABA detection or make external mutation supported. Starting while FreshTable has a pending operation is rejected.

The backing budget is bounded 0..16 bytes, default16. Each buffer owns exactly eight bytes; metadata/objects, two knownness flags, operation records and CLR overhead are outside that backing count. The source charge is independently and exactly16 after both publications. No memory count claims total process/heap use or forces garbage collection.

## Reproduction and compatibility

Source the supplied .NET 8 environment. Run:

```sh
GS_ELF=/absolute/path/SO2GameSvrD.decoder-verified.elf \
GS_FOUNDATION_REPO=/absolute/path/to/integrated/repository \
bash tests/GsFoundation.LuaBucketStorage/run-tests.sh
```

All outputs and generated dependency snapshots stay under this repository's `runtime/gs-foundation/lua-bucket-storage`. The exact published baseline is stack commit `6ae49ad7be72f695e2edf466c30180f8298dc560`, represented by 111 pinned files. No old production source, C# assertion source, checker or manifest is changed. The only new production file is a partial source in the existing LuaFreshTable assembly.

The new aggregate separately proves:

- Historical proof: reconstruct the exact three-source stack snapshot and run its unchanged aggregate, including its own exact historical tag/fresh/context proofs
- Integrated behavior: compile the new four-source assembly and run all six unchanged old C# assertion programs against it; compare their 15 result/vector JSON files byte-for-byte
- Strict compatibility: accept only the exact reviewed baseline or exact reviewed baseline plus this source and its exact manifest; altered sources/manifests and extra/missing assembly files fail
- Default project references, regenerated original evidence and unchanged strict-stack rejection of the additional fourth source

The old strict stack runner directly against the expanded current assembly intentionally rejects the additional source. It is not claimed to keep accepting arbitrary new partial files. Use this aggregate for the combined current assembly. No historical facts or hashes are rewritten.

Compact acceptance results are in `evidence/acceptance-summary.json`; the complete logs and deterministic vectors are reproducible in runtime. Exact input bytes and the limited original machine-code ranges are in `elf-witness.json` and `selected-instructions.asm`, with temporary absolute paths replaced by `<input>`. No original executable/package is copied into this slice.
