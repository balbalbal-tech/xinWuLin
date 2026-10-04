# Next network boundary: owning accept batch, then mixed event records

This is a static contract and implementation proposal against main
6d7b5aaa2f8d6cee335ff98ffdaf249389c8c84f. No runtime code, .NET build, original
GS/vendor/Lua execution, signal change, public-network operation, world database
or paused column16 work was performed. The published formal-accept freeze is
unchanged. Addresses refer to the SHA-pinned, data-only original ELF.
The objdump listing uses nearest exported-symbol labels; those KG_Memory/KMutex
labels are not recovered names for these address-identified functions.

The next smallest executable slice is **0x4ab78a for a fresh owning batch**, plus
its real same-stream DWORD store at0x4ac0a4. It can use the already published
0x4ab4e6 composition without any fake event/callback. The combined provider at
0x4abb42 is also a separable source boundary, but including its event phase needs
additional concrete event storage and installed-lifetime matching interfaces.
Implementing the full application caller is substantially larger.

## Exact source relationships

| Address | Operation | Source result |
| --- | --- | --- |
| 0x4ab78a | Append newly accepted streams via0x4ab4e6 | 0/1; count is a separate in/out int |
| 0x4ab9ce | Append ready records from actual epoll_wait | 0/1; count is a separate in/out int |
| 0x4abb42 | Set count0, run accept batch, then event copy | 0/1, independent of resulting count |
| 0x48645e | Application consumer of combined records | Session admission, Recv and dispatch boundary |

The direct combined call is0x48649b. Its RDI is owner+0xb0 (embedded acceptor),
ESI is the capacity at owner+0x100, RDX is the output array at owner+0xf8, and RCX
points to a local int count. Records are16 bytes, with flags at0 and stream
pointer at8. These append/clear operations do not write padding bytes4..7.

Acceptor vtable symbol header is0x1c20740, address point0x1c20750, with Init,
UnInit and0x4abb42 at its first three slots. RTTI points to
`23KG_SocketServerAcceptor`. The bounded scan found the one direct rel32 caller
above and the vtable pointer; it did not exhaust every possible indirect caller.

## 0x4ab78a: limits, exit conditions and rollback

Arguments are this, signed capacity, output-record pointer and int* count. The
source rejects capacity<=0, null pointers, or count>capacity with result0. It
does not establish a count>=0 check; negative counts are outside a safe managed
profile. Count==capacity returns1 without accepting or loading the saved epoll
descriptor. Otherwise:

1. Read actual helper inputs from acceptor+14 (listener), +0c (receive size),
   +10 (send size), +18/+1c (selectors), and +20 (epoll)
2. Call0x4ab4e6 at0x4ab84c
3. Helper-2 is normal exhaustion: preserve accumulated records and return1
4. Helper1 appends; any other result, including the established -1, fails the
   batch and rolls back this invocation's newly appended records
5. For a nonnull successful stream, load acceptor+40 and call0x4ac0a4 at0x4ab881
6. Write flags0x800000, then stream at row+8, clear the pending local pointer,
   increment this invocation's accepted count, then increment *count
7. Stop normally when accepted count reaches acceptor+08 or output count reaches
   the caller's capacity; otherwise accept again

The two bounds have different provenance. **Output capacity is the method's ESI**
(the direct outer caller loads owner+0x100). **The successful-accept limit is
acceptor+08**, initialized from Init's ECX at0x4ab349, corresponding to the current
managed `parameter08`. Positive +0c/+10 are buffer sizes, not record capacity.
The +08 limit is checked after each success; the current supported Init already
requires it to be positive. The full original semantic field name is unproved.

On failure the function first Releases a nonnull pending local through virtual
slot+0x10 at0x4ab928. It then removes this invocation's appended suffix in reverse
order: decrement *count, zero flags, save row+8, zero row+8, and Release that saved
nonnull stream at0x4ab9a7. The prefix that existed before this call is preserved.
The local accepted counter uses a postdecrement loop; its terminal local -1 is
not an output count. The source array count returns to its initial value.

This is **source Release**, not unpublished direct destruction: these streams
already completed the helper and own their initial reference. Vtable+0x10 maps
to0x4aa144, whose zero result enters actual UnInit/Destructor/deallocation. No
AddRef is introduced when an accepted stream enters the output record. The
helper that failed earlier still uses its own separately proved failure cleanup.

## The +40 -> +98 prerequisite is established, not a CLR default

Native Init first tests the real epoll result against-1 at0x4ab405/0x4ab408, then
explicitly writes acceptor+40=0 at0x4ab40e, then returns success. The managed
acceptor uses `int? field40`: construction leaves it null/Unknown. Only after
real successful epoll acquisition does it assign field40=0 before publication.
Thus a successfully published current acceptor has a proved source Known0.
The proposed batch entry must require known +08 and +40 under the actual gate;
it must not use `?? 0` or default-zero substitution for an unknown source field.

Function0x4ac0a4 copies one DWORD into the same actual stream+98 at0x4ac0b6. The
caller ignores the machine return value, so no source return contract is inferred
for this store-only function. Preserve the full32-bit pattern and a real source
write even when the current value remains0 after Init. It is not the userdata
setter: application session userdata is at stream+50 and is a later dependency.

The missing managed operation must borrow the exact installed candidate/body
through ownership-validated interfaces, check its completed Init/sole reference
and pairing, then write the actual body's source field and knownness witness.
It must not call NewStateForTest/NewBodyForTest, substitute a witness-only store,
create a different Async body, or turn an unknown pointer into scalar0.

## Finite proposed implementation and ownership policy

Proposed public shape: one fixed fresh-batch method taking the actual acceptor
and a NEW bounded capacity1..32, returning source0/1 and an opaque owning batch.
On source1 the batch may contain zero connections. On source0, return no owning
output only after the actual source rollback finishes. Invalid managed arguments,
Unknown field values, budget/allocation failures and cleanup exceptions remain
explicit NEW refusals/exceptions, not fabricated source0.

The slice deliberately starts count0, matching the combined provider's real call
pattern. It does not yet expose append into arbitrary caller arrays/nonzero
prefixes; those source semantics are documented above. Preallocate the batch,
slots and bounded cleanup records before acquisition. Hold the actual acceptor
scope across the complete invocation. Preserve acceptor -> candidate -> body ->
buffer lock order, and explicitly refuse same-thread public acceptor shutdown
during the NEW batch scope. Every accepted item uses the unchanged real formal
helper, then the real +98 write, then nonthrowing record publication.

The batch privately owns each exact installed wrapper until a one-shot take
hands that same wrapper to its caller. This adds no source reference. Source row
metadata and NEW ownership permission are distinct: a copied flag/identity must
not duplicate disposal authority. Batch Dispose releases untaken owners in
reverse order; taken owners remain the taker's responsibility. New accepted
records must have a distinct owning type/responsibility from future borrowed
readiness records.

**NEW cleanup failure policy:** reserve all pending-owner tracking before native
effects. Preserve the source clear-before-Release prefix while retaining the
actual wrapper privately for a failed Release. Continue attempting the other
new owners in reverse order; do not abandon unattempted rows when the first
cleanup throws. Preserve the initiating exception separately from cleanup
errors. Each actual failed installed Dispose already retains its original
formal root, actual source-count prefix and PendingFailure state; explicit
matching cleanup can resume without another decrement. This works after
acceptor shutdown. A returned batch should also retain its bounded failed-owner
references for repeated Dispose; an unpublished failed batch can rely on those
already marked formal roots after every owned row has been attempted. Do not
lose an active root whose cleanup was never attempted, and do not claim original
C++ exception handling has been recovered. No finalizer/reaper is proposed.

The tentative minimum is **2 shared / 2 new** in `proposed-scope.json`: make the
existing installed owner partial (declaration only), add a batch-shutdown guard
to the acceptor, and add one Async source-store file and one Linux batch file.
New partial code can reach the actual existing private state. Exact new test
IVT lines belong in the new module files. Existing formal, Init/UnInit/Release,
Buffer, candidate, epoll syscall bodies and the five-DLL project graph need no
speculative changes. These are proposed boundaries, not implemented interfaces.

Required future real tests include zero-result exhaustion, capacity and +08 caps,
multiple successes, a later actual helper failure causing reverse Release of
earlier successes, exact +40-derived +98 writes, one-shot take and Dispose,
cleanup faults before/after source decrement, continued cleanup of other rows,
pending retry after shutdown, concurrency and bounded ownership. Rare native
errors remain labelled model/static when they cannot safely be forced.

## Why event copy and the combined result are the next separate closure

0x4ab9ce validates an actual epoll fd!=-1 and the output bounds. If full it
returns1 without polling. Otherwise it resizes the source vector at this+28 to
capacity-count using a zero12-byte value, gets element0, and performs
`epoll_wait(epoll, buffer, remaining, 0)`. Negative return fails immediately with0;
there is no source EINTR retry here. Zero events is success1. Returned packed
12-byte events are copied as flags@0/data@4 into output16-byte records, advancing
the source pointer by12 and output count by1. No AddRef, Release or application
callback appears in this copy path.

The current startup container proves empty/Clear semantics using a managed
placeholder. It does not yet provide this real packed12 resize/storage/Get[0]
operation. Current registration diagnostics also deliberately do not resolve
Installed entries into a dispatchable stream. A full event provider needs that
real scratch storage and a matching owner/generation/body lifetime interface.
Never replace them with an empty event list or a successful callback. Any later
operation on a returned borrowed event must reacquire a matching actual lifetime;
copied stale keys and foreign generations cannot resolve to a new connection.
DEL success never authorizes key reuse.

0x4abb42 first writes count0, then calls0x4ab78a, then0x4ab9ce. If accept fails it
returns0 after that function's rollback. **If event copy fails after successful
acceptance, it returns0 without rolling those owning records back**: count and
accepted records can remain populated. A managed combined result must retain
that actual partial ownership explicitly; return0 cannot imply an empty batch.
Any extra automatic rollback would be NEW policy and must not be labelled as
the original call. The direct caller skips the records on this zero result;
this bounded trace does not establish their ultimate cleanup elsewhere.

On success, newly accepted0x800000 records and borrowed readiness records can
refer to the same stream in one output. Disposal must never treat both as owning
references. The current scope stops before this mixed provider, rather than
claiming completion through a placeholder.

## Application boundary, not an unimplemented callback

The direct caller checks flag0x800000 and invokes actual session admission
0x49c282 at0x48650d. Successful admission stores the stream into a0x88-stride
session slot without AddRef, then sets userdata through vtable+0x50. Failure
sets userdata999999 and does not immediately Release; a later readable sentinel
record calls Release at0x4865d7. Normal readable records borrow the session's
stream, call receive through vtable+0x38 at0x486646 and Release returned buffers.
Disconnect removal0x49c00e is followed by stream Release at0x486424.

The caller loops over records and calls the combined provider again until
failure or zero count. Full session admission, receive/buffer/framing and protocol
dispatch0x486894 are not implemented by this plan. The source providers need no
generic application callback to return real records; adding such a callback
would not recover those downstream functions. Failed-admission lifetime, stale
native pointers and all indirect callers remain outside this bounded proof.

## Repeat the bounded verification

Run the read-only checker with the approved ELF and existing static reader:

```sh
python3 -B tools/gs_accept_batch_contract/verify.py \
  --elf /absolute/path/to/SO2GameSvrD.unpacked.elf \
  --reader /absolute/path/to/target/tools/gs_network/verify_elf.py \
  --target /absolute/path/to/the-pinned-target
```

The optional target check pins the proposed before files and confirms the
nullable field/explicit post-epoll initialization in our code. Against a later
changed production snapshot, omit that optional check or supply the stated
baseline. The ELF proof itself remains independent of later implementation.
No patch, binary or runtime implementation is included.
