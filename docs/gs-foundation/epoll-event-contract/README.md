# Packed epoll storage and borrowed-event contract

This is a static contract, not an event-reader implementation or a runtime test.
It closes the original storage/call boundary required by source `0x4ab9ce` and
compares it with the accepted managed foundation. The first actual missing
resource is a contiguous12-byte scratch backing. The next missing lifetime is a
live-installed event borrow distinct from installed cleanup ownership.

The managed input is the frozen accept-batch production overlay, subsequently
published by the parent at `525186d2954b1b5dcb1fab12b53010564a3bb602`. The local
source recovery does not contain a Git checkout, so no local HEAD is asserted.
`proposed-scope.json` pins15 exact files from that accepted overlay, including
the two batch-modified files. This contract changes no production/test source,
target file or previous freeze. It executes no original GS/Lua or .NET code.

## Exact source storage

The vector subobject is at acceptor `+28`; its native begin/end/capacity-end are
at subobject `+0/+8/+10`, or acceptor `+28/+30/+38`. Source resize `0x4ac0e2`
calls size `0x4ac1ec`, which computes `(end-begin)/12`. Get(index) at `0x4ac17e`
returns `begin + 12*index` with no local bounds check. The event caller uses
index0 only after the valid count/capacity domain gives positive remaining.

The resize branches are concrete:

- Smaller requested size: compute `begin+12*requested`, call `0x4ac1a8`, and
  store only the new end at `0x4ac1e6`. Element destruction reaches the trivial
  body `0x48ec50`; it does not erase bytes, free capacity or Release a stream
- Equal size: insertion count0 reaches `0x4ac2dc -> 0x4ac897`. Existing bytes
  are retained; this is not an unconditional zeroing operation
- Growth within capacity: append at old end; the resize caller always inserts
  at end, so the generic insert tail-distance is0. The new elements are filled,
  then the end advances. No middle-insertion semantics are required here
- Growth beyond capacity: `0x4aca04` computes size+max(size,additional), capped
  for overflow/max_size. It first rejects `max_size-size < additional` with a
  length-error call. Allocation `0x4acc88` passes12*capacity to `0x1355000`.
  The append fill occurs before copying the old prefix; the contiguous copy
  chain ends at `0x4acff4 -> memmove`. Old trivial elements are dropped and the
  old allocation deallocated, then `0x4ac799/+7a7/+7ca` commit all three pointers

The fill argument passed by `0x4ab9ce` is exactly12 zero bytes: a QWORD store at
`0x4aba63` plus DWORD at `0x4aba6b`. `fill_n` at `0x4acece` copies8+4 bytes per
element and advances12. It initializes only newly added logical elements. A
managed zero-initialized capacity tail must not be labelled a source write.
The original allocator max_size is the immediate `0x1555555555555555`, equal to
floor(UINT64_MAX/12). No native allocation is made during this investigation.

For a proposed NEW logical limit32, preserving the source growth formula permits
capacity62: logical31 ->32 grows to31+max(31,1)=62, requiring744 bytes. A32-item
logical output budget therefore is not a32-element backing budget. The future
implementation should preserve this distinction and actual retained capacity.

The allocation address has `_Znwm` and `_Znam` aliases; the deallocation address
`0x13543c0` has free/cfree/__libc_free and delete aliases. A direct address alone
does not uniquely prove original new[]/delete[] syntax. The generic insert body
contains cleanup/rethrow landing-pad bytes, but complete C++ exception routing
and allocator failure behavior are not reconstructed here. Future managed
allocation failures remain explicitly NEW exceptions, not source result0.

## Actual epoll_wait and output writes

`0x4ab9ce(this, signed capacity, output16*, int*count)` starts with source result0.
It checks source fd `+20 != -1`, positive capacity, nonnull output/count and
`*count <= capacity`. It does not prove an incoming count>=0 check. The fd check
precedes the count==capacity shortcut; equality returns1 without resize/wait.
Any managed fresh/append domain must declare its additional safe bounds.

For an admitted partial output, remaining is the signed32 subtraction
capacity-*count, then sign-extended for resize. At `0x4aba94` the actual `+28`
vector is resized to remaining with the zero fill. `0x4abaa9` obtains Get[0].
The actual call at `0x4abaca` passes the source epoll fd, that buffer pointer,
remaining as maxevents and timeout0. PLT `0x44b6f8` resolves through GOT
`0x1e8ea20`, relocation type7/addend0, to the real `epoll_wait` symbol.

Installed system headers independently describe a packed event containing a
32-bit flags word and a64-bit data union. Existing `NewNativeEpollEvent` already
has Pack1 and validates size12/data offset4. That proves a single entry layout;
it does not supply the missing variable-length scratch backing or wait import.

The returned value N is stored at `0x4abacf`. Any negative value branches to
source0 at `0x4abad6`; the original provider neither reads errno nor retries
EINTR. Zero returns1 with no appended records. For positive N, only the first N
entries are copied: input flags at0 to output flags at0, input QWORD at4 to
output pointer at8, scratch advances12 and output uses stride16. The output
count increments once per copied record. Output padding4..7 is not written.
No sorting, coalescing, added flags, AddRef, Release or application callback
appears in the complete provider; its only calls are resize, Get[0] and wait.

Scratch logical Count stays equal to remaining after all outcomes, including
N=0, N<0 and N<remaining. It is never changed to N. A negative result appends no
source rows and preserves the incoming output count, but it does not establish
that the kernel left scratch bytes untouched. The future native adapter should
capture errno immediately as NEW diagnostics, and it must not read or publish
entries beyond the actual successful N.

The proposed adapter will use the already-held pinned system libc and a private
Cdecl `epoll_wait(int, pointer-to-packed12, int, int)` import with SetLastError.
Actual backing pinning and epoll SafeHandle DangerousAddRef must cover only the
syscall. Both end before cleanup or any later fallible operation. There is no
original-library loader, signal change, epoll_pwait substitution or callback.

## Borrowed identity is not installed cleanup authority

The original wait copies data pointers; the managed registration deliberately
stores process-unique positive keys instead of unsafe native body pointers.
The actual registry/epoll owner and immutable generation therefore accompany
each captured record. Raw flags/key copies may remain diagnostic data after a
scope ends; they do not remain callable body access or a source reference.

Current `ObserveUnpublished` accepts only AddedUnpublished and matching supplied
body/candidate sessions. `NewObserveCopiedKeyForTest` exposes that diagnostic.
Neither is an installed-event resolver. `RequireOwned` proves only registry
reference equality. `NewFormalOwnershipState.RequireInstalled` intentionally
continues to work after event eligibility ends, including shutdown and partial
Release, because that exact owner must still clean its resources. Strengthening
it globally to demand live event eligibility would break that cleanup contract.

A separate event predicate must validate, under the actual acceptor gate:

- Open acceptor, same actual registry/epoll owner, unretired generation, live
  noninvalid epoll handle, and key membership in that registry's current entries
- Record exactly Installed, successful returned ADD, exact retained formal slot,
  no Released/PendingFailure state, and the matching committed binding identity
- Exact agreement of record, formal state, installed authority, candidate, body
  owner and arena member; candidate live/noninvalid with exact installed
  authority, record association and actual body pair
- Actual initialized body, source ref1 still unconsumed, Release progress None,
  actual receive buffer/data binding and the same installed authority

The existing candidate access admits a paired retired handle for cleanup, and
its pre-Init epoll predicate permits a null body pair. Existing body borrowing
also permits cleanup phases. New strict event checks cannot rely on those
permissive predicates alone. They may be added as narrow partial methods without
changing source Init/UnInit/Release or strengthening cleanup-only operations.

The smallest proposed lifetime is a synchronous creating-thread event scope.
It holds the acceptor gate across wait and the lifetime of accessible records,
using an exact private scope identity and an ended state. No second wait may
overwrite backing during that lifetime. Per-item access uses acceptor ->
candidate -> body -> buffer order, and those private resource borrows cannot
escape. After scope disposal every body-access operation through an old record
must refuse; a copied Span/raw body/session is not exposed for later use.

The event scope has its own Dispose: revoke access and unlock only. It is not
`NewEpollRegistrationSession`, whose ordinary Dispose calls RetireAll. It can
share the existing exclusive-epoll counter to keep shutdown, registration,
formal/batch admission and cleanup retry guards effective. Internal/friend code
remains trusted; that private counter is not a source refcount or Ready flag.

Monitor is reentrant. Installed Release currently retires its record before
candidate/body acquisition; relying on a later resource-borrow refusal would
already destroy event eligibility. The explicit active-event refusal must occur
before retirement and outside Release's cleanup catch, so a rejected call also
does not incorrectly set PendingFailure. Same-thread direct native acceptance
will be an explicit NEW exclusive-scope refusal before its syscall. Cross-thread
shutdown/cleanup waits on the gate. Wrong-thread scope disposal refuses without
ending the original lease. No source AddRef, Release, DEL, UnInit or installed
Dispose authority belongs to a borrowed record.

Retirement already makes keys ineligible before DEL and clears actual bindings.
Successful removal may yield Unknown for a later copied key; uncertain results
retain bounded diagnostic tombstones. Shutdown invalidates the generation and
bindings before epoll close. DEL success does not erase a previously copied
event, and no old key is reused for a new body. Unknown, foreign, unpublished,
retired or wrong-binding events must remain non-dispatchable. A future reader
must preserve actual raw record count/order/flags and label NEW rejection
separately, rather than silently filtering entries and calling the smaller
count the recovered result. It must never DEL a returned integer or recreate
ownership from flags, key, descriptor, test getters or a success bool.

## Mixed provider boundary remains separate

Combined `0x4abb42` validates its arguments, zeroes output count at `0x4abb80`,
calls owning accept batch at `0x4abb9a`, and calls the event provider at
`0x4abbbc` only after batch success. If the event provider then returns0,
`0x4abbc8 -> 0x4abbd1` returns0 without rolling back the already accepted prefix.
Thus combined source0 can coexist with a positive count and real owned streams.

A future mixed result must distinguish an owning accepted prefix from borrowed
event rows, including a borrowed event for a body accepted in that same call.
It cannot determine ownership solely from event flags, duplicate the prefix's
source reference, or discard/Dispose that prefix merely because the later wait
failed. Ownership must stay in a reserved result holder and be transferable even
on that source0 outcome. NEW exceptions require their own retained failure policy
without inventing source0. No combined implementation, application session
admission, Recv/framing or callable cipher/verification implementation is part of
this contract or the next proposed event-borrow core.

## Proposed scope, validation and next acceptance

`proposed-scope.json` fixes five proposed shared production files, two new files
and one exact Startup test delta. The five shared purposes are real scratch
storage, same-held-libc export preflight, registry partial/resolver access,
early installed Release admission, and direct native-accept admission. New
Linux and Async partial files hold the fixed event core and narrow live-body
checks. No project references/CompileRemove changes are needed. The independent
test identity is `GsFoundation.EpollEvents.Tests`.

Startup's two existing Clear fixture lines107-108 currently use nint values.
They must switch to actual packed12 elements while retaining the same tests for
backing identity, count0, retained capacity4 and unchanged element bytes. This is
an explicit fixture migration, not removal of the old Clear contract.

The static verifier checks31 byte ranges,48 direct call targets,14 function
hashes,11 branch targets,5 PLT/GOT bindings,2 complete provider call lists,
2 installed-header pins,15 managed input pins and6 current-gap groups. Five
deliberately corrupted evidence inputs must fail. These are static results only.

The next actual suite should cover fresh/grow/shrink/equal/regrow/Clear storage,
31->32 capacity62, exact packed12/high-key-bit layout and untouched bytes; real
timeout0 empty/readable events; N versus scratch Count; foreign/stale/retired
keys and wrong body pairing; invalidated old records; same-thread rejection
before any retirement/PendingFailure mutation; wrong-thread disposal; concurrent
shutdown; and copied old events after real Release/fd reuse. Native wait errors
not safely triggerable remain explicitly static/model evidence. Finite injected
failures must retain actual backing, raw-read/output prefixes and live owners.
Original GS, application sessions and system settings remain outside testing.

Reproduce from this contract directory, using the original pinned ELF and the
accepted batch directory as the immutable managed-input root:

```sh
python3 -B tools/gs_epoll_event_contract/verify.py \
  --elf /absolute/path/SO2GameSvrD.unpacked.elf \
  --reader /absolute/path/target/tools/gs_network/verify_elf.py \
  --managed-root /absolute/path/analysis-staging/gs-accept-batch
sha256sum -c docs/gs-foundation/epoll-event-contract/MANIFEST.sha256
```
