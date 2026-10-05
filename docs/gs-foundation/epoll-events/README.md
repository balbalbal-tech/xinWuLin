# Actual packed epoll storage and synchronous event borrow

This slice supplies real packed12 scratch storage, timeout0 `epoll_wait`, and a
synchronous borrowed-event lifetime over the same installed owners. It is the
internal fresh-output domain of source `0x4ab9ce`. The combined `0x4abb42`, owning
accept output, application sessions, Recv, cipher execution and authentication
are outside this entry. It adds no public Ready token or event callback.

The internal sequence is `acceptor.NewBorrowEpollEvents()`, then one
`scope.Recovered_ReadFresh(capacity)`, indexed `GetBorrowed(i)` and explicit
scope Dispose on the creating thread. The NEW capacity domain is1..32 and the
incoming output count is0. Existing-prefix/full-array source ABI behavior is
not advertised by this limited entry. Native negative wait returns source0;
zero or positive wait returns source1 after copying its actual output. Admission,
allocation and injected managed exceptions remain NEW exceptions. An interrupted
copy retains its actual counted prefix without manufacturing source success.

Borrowed records expose copied raw flags/key metadata and one fixed read-only
inspection of the same live body's scalar buffer/cursor/+98 facts. They expose
no body, source reference, data Span, Socket, fd, generic resource session,
allocator, callback or cleanup authority. A raw diagnostic copy can remain in
memory after scope disposal; all access through the borrowed object refuses
after its originating scope ends.

## Real backing and actual syscall

The same `NewAcceptorContainer` now owns a `NewNativeEpollEvent[]` backing with
Pack1, size12 and data offset4. Its logical Count represents the requested
scratch size. It never becomes the native number N returned by wait.

Resize preserves the recovered end-insertion domain: shrinking only moves the
logical end; equal size leaves all bytes alone; in-capacity growth explicitly
zeros the new tail; reallocation uses size+max(size,additional), fills the new
tail, then copies the old prefix. Logical31->32 therefore gives capacity62 and
744 backing bytes. The NEW logical32 limit and retained capacity62 are distinct.
Clear retains backing identity/capacity and element bytes.

The private knownness array distinguishes source writes and actual returned
kernel data from spare CLR-initialized bytes. A new capacity tail is not made
known merely because array allocation zeroed it. Before a native write attempt
the accessible region becomes conservatively unknown; a successful returned N
marks exactly its first N*12 bytes known. Tail bytes remain conservative unknown.
A negative result does not establish that the kernel left scratch unchanged.
This bookkeeping does not itself clear the real event data.

Before reallocation commits, `next` and `nextKnown` are NEW local managed
allocations, while the old container remains the actual scratch holder. A
precommit failure discards those locals through managed lifetime and preserves
the old backing/count/capacity. The fixed test probe's `NewAllocation` is only a
diagnostic reference; it is not production retention or a reconstructed C++ EH
owner. An in-capacity fill interrupted before the end update retains the real
changed tail bytes with the old Count. A postcommit interruption retains the new
actual backing. No original allocator/free instruction is executed.

The private Cdecl import resolves `epoll_wait` through the existing process-held
pinned libc. It uses the actual epoll SafeHandle, pins the actual packed array,
passes maxevents=capacity and timeout0, captures errno immediately, and writes
the preallocated Started/Returned/result/error journal before releasing pin and
SafeHandle borrow. Started denotes a native-call attempt; only Returned proves
a returned result. No test callback, allocation or observer occurs in that
sequence. No DangerousAddRef spans cleanup or later event inspection.

After return, the implementation validates the bound and commits successful
returned-byte knownness before its AfterWaitReturned checkpoint. It copies only
the actual N entries, preserving flags then key then output count order. It
does not sort, filter, add source accepted flags, or turn unknown keys into
fake streams. Kernel data stores the existing NEW process-unique key; no native
body-pointer numeric value or output padding bytes are fabricated.

## Scope, liveness and cleanup

The scope holds the actual acceptor monitor and an exact private scope token.
It shares the existing epoll exclusivity counter, so registration, formal/batch
acceptance, retry cleanup and shutdown cannot enter on that same thread. Direct
candidate acceptance has an explicit event-scope guard before its syscall.
Installed Release has its new guard before registration retirement and outside
the cleanup try/catch, so a rejected operation does not become PendingFailure.
An already-completed installed wrapper may still return from its existing
metadata-only idempotence check; it reads no freed source fields or fd.

Other-thread shutdown/Release waits for the scope's gate. Wrong-thread disposal
rejects without ending the original lease. Exactly one admitted wait is allowed
per scope, including after a NEW failure, so no later read overwrites a live
borrow or its retained failure prefix. Scope disposal only marks ended, clears
its private lease, decrements the NEW exclusivity count and unlocks. It never
calls RetireAll, DEL, UnInit, AddRef, source Release or installed-owner Dispose.

A key lookup starts from the actual captured epoll registry and generation.
It checks current membership, an unretired generation and actual live epoll,
successful returned ADD and Installed state. It then finds the exact retained
formal slot and validates nonpending/unreleased committed ownership, binding
identity, actual candidate/body/arena pairing, noninvalid live candidate handle,
source descriptor, initialized resource phase, unconsumed source ref1 and the
actual buffer/data identity. A copied key/generation, test getter, bool or source
scalar alone is never borrowing authority.

The strict candidate/body methods are additional event predicates. Existing
cleanup predicates remain permissive where necessary for paired retired
candidates, completed UnInit, interrupted source Release and cleanup after
acceptor shutdown. Resource acquisition order remains acceptor -> candidate ->
body/arena -> buffer. Those private sessions end inside each fixed inspection;
only scalar observations escape. Original symbols stay noncallable identities.

Unknown, foreign, unpublished, retired and wrong-binding rows remain real raw
records with non-dispatchable observations. They are not silently removed from
the recovered output count. Missing current body/resource invariants refuse
explicitly. A historical copied record after Release cannot resolve to a new
body, even when the OS naturally reuses its fd. Existing key monotonicity,
retirement-before-DEL, uncertain tombstones and close observations are unchanged.
DEL success is not proof that every previously copied event disappeared.

This is an explicit synchronous lifecycle. The caller must Dispose the scope
on its creating thread; abandoning it can retain the gate/lease. There is no
finalizer, reaper, source AddRef or deferred-Release scheme. Internal/friend
callers are trusted. This does not claim protection from arbitrary friend code
mutating unrelated internal fields.

## Exact changes and evidence

The baseline is parent-confirmed source at
`62efafd5c979435740de1f7173d5bbf95016fd0b`; this recovery directory has no local
Git HEAD. `baseline.json` pins40 production/project and historical test files.
Exactly five existing production files change: the container's partial/typed
backing declaration, the same-libc wait export preflight, the registry partial
declaration, the early installed Release guard and direct candidate-accept
guard. Two new module files implement the fixed Linux event operation and
strict Async read-only facts. Exact IVT identity is
`GsFoundation.EpollEvents.Tests` in each new file.

The one old-test delta changes only Startup's two Clear-fixture lines from nint
elements to actual packed12 elements. It retains backing identity, Count0,
capacity4 and unchanged-byte assertions. `old-test-delta.json` includes before
SHA and exact reversible old/new text. Other historical tests, project
references, CompileRemove graph, source Init/UnInit/Release, actual registration
retirement, candidate ownership and formal transfer remain unchanged. There is
still one Async type identity across five foundation DLLs.

Static proof reuses the separately published event contract:31 ranges,48 direct
calls,14 function hashes,11 branches,5 PLT/GOT bindings,2 complete provider call
lists,2 header pins and5 deliberately corrupted evidence cases. The new scope
checker additionally validates8 invariant groups and8 source negative cases.
Only the static reader reads the original ELF; it never loads or executes it.

Before the first build, a read-only reviewer identified that AfterWaitReturned
preceded successful returned-byte knownness. That ordering was corrected and an
exact failure-prefix assertion added. `review-correction.json` and the preserved
precompile source record the original block and correction. The earlier block
was not runtime-tested; it is not a claimed runtime failure. Both first actual
builds used the corrected source and passed directly, with no compilation/test
fixes afterward.

## Actual validation and limits

The new suite passed Debug and Release: each11 scenarios,291 assertions and28
actual own-loopback clients, with0 warnings/errors. Both configurations observed
natural descriptor reuse. Source/project hashes actually tested are recorded.

The suite covers packed bytes with high data bits; equal/shrink/regrow/Clear and
31->32 capacity62; allocation/fill/copy/commit prefixes; real empty wait; two
adjacent native entries and a later remaining edge; Count versus N; body/source
knownness unchanged by observation; exclusive-scope admission and thread rules;
foreign owner/generation; a real owned-registration MOD yielding an unknown
high-bit key; actual matching UnInit followed by live-event refusal and later
successful source Release; all read/copy checkpoints; concurrent shutdown and
Release; late copied keys and natural fd reuse. Test-only poll waits for real
own-peer readability without consuming the epoll edge; production timeout is0.

The actual-UnInit fixture uses the existing internal matching resource core on
its own installed connection. It preserves ref1, verifies event refusal, then
finishes through the actual installed Release. It does not create a new public
cleanup or accept path. No fake callback or fabricated native-success result is
used. The failure fixture retains actual raw read bytes/journal and source row
prefixes while leaving installed owners intact.

Native negative wait/EINTR was not forced. Its branch is static evidence;
NEW injected failures around real successful calls are not renamed native errors.
Original source count<0/full-prefix behavior, C++ allocation/EH behavior,
application receive execution and mixed provider0x4abb42 remain unimplemented.
The latter may return0 while still holding accepted owning output; this event
scope must never be substituted for that mixed ownership result.

Only Startup, FormalAccept, AcceptBatch and EpollRegistration are selected for
before/current regression in both configurations. Their final observed results,
descriptor counts and the finite compiled-mutant outcomes are recorded in
`evidence/validation-summary.json`. A compiler failure, timeout or unrelated
environment error is not a mutation detection. Any terminal cleanup refusal is
reported as observed, without inferring an earlier masked assertion.

All16 historical builds/24 runs passed. Normal summaries remain Startup9/1338
(plus3 checks in each isolated binding mode), FormalAccept12/460/136,
AcceptBatch8/169/42 and EpollRegistration8/310/42. Each Startup process observed
64 descriptors before and64 afterward. All12 paired per-run final lines match
before/current; complete aggregate logs have distinct paths/timings and are not
claimed byte-identical.

A separate fresh source-only Release control passed11/291/28 before mutation.
All12 finite mutants then compiled with0 warnings/errors and exited nonzero at
directly observed target assertions. These include incorrect62-capacity growth,
equal-resize clearing, false spare-byte knownness, Count=N, late returned-byte
knownness, maxevents forced1, duplicate keys, late cleanup admission, native
accept during borrow, ignored generation, expired-scope access and consuming
installed ownership from borrow disposal. There were no compile failures,
timeouts, unrelated errors or cleanup-guard terminations counted as detections.

## Reproduce

After sourcing the approved SDK environment, run serially:

```sh
bash tests/GsFoundation.EpollEvents/run-tests.sh
python3 -B tools/gs_epoll_events/verify_scope.py
python3 -B tools/gs_epoll_events/verify_source_bytes.py --elf /absolute/path/SO2GameSvrD.unpacked.elf --reader tools/gs_network/verify_elf.py
python3 -B tools/gs_epoll_events/check_whitelist.py
```

Historical reproduction is `run_regressions.py --profile before` and `--profile
current`; bounded mutation reproduction is `run_mutations.py`. .NET runs use
`DOTNET_GCHeapHardLimit=0x20000000`, `DOTNET_PROCESSOR_COUNT=2`, `-m:1` and disabled
shared compilation. Runtime/bin/obj/cache files are not delivery payload. A
separate parent source-only latest-main server build verifies integration;
component-suite results do not claim that clean build.
