# Fresh owning accept batch

This slice executes the fresh-output domain of source `0x4ab78a` using the
published real formal helper `0x4ab4e6`, then executes the actual DWORD setter at
`0x4ac0a4`. Each accepted connection goes through real accept, mode0 setup,
construction, epoll ADD, same-body Init and ownership transfer before it becomes
a batch item. The formal helper and its resource operations are unchanged.

The public entry is
`NewLinuxAcceptBatch.Recovered_AcceptFreshBatch(Recovered_KG_SocketServerAcceptor,
int capacity, out NewLinuxOwnedAcceptBatch?)`. A source result1 publishes an
owning batch, including a valid empty batch after real EAGAIN. A helper result-1
causes actual reverse rollback and source result0 only if cleanup returns.
NEW admission, allocation and cleanup exceptions are not recovered source0.

The published batch exposes `Count`, `NewRemainingOwners`,
`NewTryTakeNext(out NewLinuxInstalledAsyncOwner?)` and explicit `Dispose`.
Taking transfers the exact existing wrapper once, without source AddRef. Batch
Dispose releases only untaken wrappers, in reverse order, and can resume a
previous cleanup failure. `Count` preserves the returned source count;
`NewRemainingOwners` counts retained wrapper slots, not live kernel resources or
source references. Disposing a returned container does not rewrite its source
output history. No callback, Socket/fd borrow, event reader or authentication
entry is added.

## Original evidence and the bounded domain

The source batch receives a signed output capacity, a 16-byte-stride record
array, and an in/out count pointer. It checks positive capacity and count at most
capacity; the recovered bytes do not establish a nonnegative incoming count
check. It can append to a preexisting prefix. This API deliberately accepts only
a NEW fresh output, count0, and capacity1..32. It does not claim the complete
append-to-existing-array ABI or the source full-array shortcut.

Two independent limits remain distinct: the caller's output capacity and the
acceptor's positive source `+08` parameter, which limits successful new accepts
in this call. The original ECX parameter is captured at `0x4ab30b`, checked at
`0x4ab324`, and stored to `+08` at `0x4ab349`. Existing managed Init preserves that
actual input. The batch reads its Known positive value under the acceptor gate.
These limits count successful output items. The unchanged formal helper retries
failed setup connections internally; neither limit is a total native-accept
attempt budget or wall-clock deadline. Its source setup poll remains1ms per
iteration, not a new total timeout.

Source `+40` is Unknown after construction. Only successful real epoll creation
reaches the explicit `+40=0` store at `0x4ab40e`. The batch requires it to be
Known and reads that actual value for the setter; CLR initialization or a
post-shutdown Known0 is not ownership or initialization authority. Current public
startup produces0. The isolated setter test covers the complete DWORD bit
domain without claiming a recovered public nonzero setter for acceptor `+40`.

The successful source order is helper call `0x4ab84c`, read acceptor `+40`,
setter call `0x4ab881`, row flags `0x800000` at `0x4ab896`, row stream pointer at
`0x4ab8b0`, local pointer clear, local accepted count increment, then output count
increment at `0x4ab8cd`. The setter's concrete store is `0x4ac0b6`; its semantic
field name and ignored machine return are not inferred. The implementation
writes the actual installed body's `+98` value and knownness, after validating
the matching candidate, ownership authority, initialized state and source ref1.

The managed source row records flags knownness and the actual same-body object
binding. It does not invent a numeric native pointer or infer row padding4..7.
An unused row remains Unknown. A rollback-cleared row records source null. A
historical binding left by a partial source write is an observation, never a
permission to access or close a dropped body.

The static proof pins the ELF SHA256, 28 small byte ranges, 12 direct calls,
6 indirect call sites and 4 function hashes, plus four corrupt-evidence cases.
It includes the adjacent event/combined-provider contract as a boundary, not as
implemented behavior. Original instructions are read only.

## Ownership, failures and synchronization

The batch arrays and private current-owner holder exist before any helper
acquisition. The helper writes its output directly into that reserved field.
Thus a failure before the output count increment still has a real owner to
release. The final slot transfer, local clear and count increments have no
allocation, observer or callback between them. Ordinary scope exit only clears
the private lease and unlocks, preserving a returned batch.

On ordinary source failure the current local owner is released first, then each
committed row is removed in descending order. The output count is decremented,
its flags and pointer are cleared, and its actual installed owner is released.
Earlier helper successes use source Release1->0, UnInit, Destructor and Drop.
An unsuccessful helper retains its separate already-published formal contract:
its unpublished body uses direct Destructor/Drop with ref1. The batch never
substitutes that direct cleanup for an installed owner.

NEW exceptions can interrupt source publication. A partially written uncounted
row is not fabricated into the source count and is not rewritten as a counted
rollback row. Its current owner is independently retained and cleaned. When a
Release fails, cleanup still tries every other real owner. Failed wrappers stay
in fixed slots, and the existing bounded formal root retains the actual release
prefix and pending-cleanup responsibility. No catch path allocates an unbounded
owner/error list. An initiating exception remains distinct from a cleanup
exception. A cleanup exception following helper-1 propagates without minting
source0 or silently retrying the same Release during that catch.

For a published batch, repeated Dispose resumes retained wrappers; ordinary
taking permanently refuses after cleanup admission. The existing
`NewLinuxFormalAccept.NewRetryPendingCleanup` can also finish those same roots,
including after acceptor shutdown. A later batch Dispose then consumes completion
metadata and does not decrement a freed source reference. The actual UnInit
return journal preserves the distinction between partial UnInit and a completed
UnInit followed by an exception.

The fixed resource lock order remains acceptor -> candidate -> body/arena ->
buffer. A batch holds the acceptor gate across all helper calls and source row
stores. Same-thread public shutdown explicitly refuses its active lease;
other-thread shutdown waits. Scope use/disposal is restricted to the creating
thread. The returned container's independent metadata gate serializes take and
Dispose and precedes any resource cleanup lock acquisition. Source syscall
SafeHandle borrows remain short and end before cleanup.

The batch transfers no ownership to the acceptor shutdown path. Taken wrappers
and untaken published items can still complete matching cleanup after shutdown.
Existing epoll owner/generation, never-reused keys, DEL/close observations,
failure records and cleanup-only permissions remain unchanged. Closed managed
handles are not asserted to prove kernel unregistration.

Capacity1..32 is a NEW output budget, alongside the existing separate32 formal
owner slots,32 active/uncertain registration records and receive-buffer budget.
These are not interchangeable limits. The existing2MiB budget charges payload
plus8 backing bytes, so it does not promise32 maximum-size65536 payloads. No
finalizer or background reaper is added. Callers must explicitly Dispose the
batch and every taken owner. Losing wrappers before cleanup can retain slots;
this slice does not claim automatic reclamation.

## Exact scope and validation

There are two existing production edits: `New_LinuxInstalledAsyncOwner.cs` gains
only the partial declaration, and acceptor UnInit adds the active-batch lease to
its existing same-thread shutdown guard. Two files are new:
`New_LinuxAcceptBatch.cs` and `New_AsyncBatchField98.cs`. Each new module file
declares the precise independent `GsFoundation.AcceptBatch.Tests` friend.
Internal/friend code remains trusted. Test-only observations and fixed faults
do not furnish production ownership authority or arbitrary callbacks.

`baseline.json` pins34 before files:30 production/project files and4 unchanged
old test files. Project references and CompileRemove entries do not change;
the existing graph still has one Async identity and five foundation DLLs. The
formal helper, source Init/UnInit/Release, candidate, buffers and native exports
are byte-identical dependencies except for the two explicit shared deltas.

The final new suite passed Debug and Release, each8 scenarios /169 assertions /
42 actual own-loopback clients; both builds reported0 warnings and0 errors.
The initial suite also passed both configurations at8/161/40. The later test
addition specifically combines a real helper ADD/EEXIST failure with a preceding
owner's actual Release interruption. No production change or compilation fix
was needed between these runs. The actual tested source hashes are saved.

Coverage includes Known/Unknown startup fields, real EAGAIN, independent quota
and capacity, same-body setter writes, one-shot take, actual later ADD failure,
every fixed publication prefix, zero-count current-owner failure, continued
reverse cleanup after multiple failures, retry after actual UnInit returned,
formal-root-first retry, concurrent take/Dispose and acceptor shutdown. The
source-failure clients are not read, so no failed wire-byte count is claimed.
The strict source/scope checker has6 invariant groups and6 negative cases.

The only historical suites selected are Startup and FormalAccept, unchanged,
before/current and Debug/Release. The fixture reads were checked in advance;
there are no missing repository fixtures. Final regression and compiled-mutant
observations are recorded in the accompanying validation summary. Build
failures, timeouts or unrelated environment errors do not count as mutation
detection; terminal cleanup refusals are described as observed rather than
inventing an earlier masked assertion.

All8 historical builds and16 runs passed: Startup remains9/1338 per normal run,
with3 checks in each of its two isolated binding modes; FormalAccept remains
12/460/136 per run. Each startup process observed64 descriptors before and64
after. All baseline builds reported0 warnings/errors. The12 bounded mutants
also compiled with0 warnings/errors and exited nonzero:11 observed test
assertions (one wrapped in a Task aggregate) and1 directly related reserved-slot
guard. The stop-on-first-cleanup-error mutant reaches the earlier actual
helper-failure/cleanup-record assertion, so it is not described as having reached
the later multi-owner continuation assertion. There were no compiler failures,
timeouts or unrelated environment errors counted as detections.

Native Init0, rare EINTR/fatal accept errno and native close errors are not newly
forced here. Their existing static/model boundaries remain. The original
`0x4ab9ce` event records are borrowed, while these fresh accepted records own
source references. The combined `0x4abb42` can return0 after its event stage
fails while preserving already-accepted owning output, so it cannot be replaced
by this fresh owning API or an empty successful event callback. Packed event
storage, installed event consumption, session admission/receive processing,
cipher execution and authentication remain outside this slice.

## Reproduce

Source the approved SDK environment, then run:

```sh
bash tests/GsFoundation.AcceptBatch/run-tests.sh
python3 -B tools/gs_accept_batch/verify_scope.py
python3 -B tools/gs_accept_batch/verify_source_bytes.py --elf /absolute/path/SO2GameSvrD.unpacked.elf --reader tools/gs_network/verify_elf.py
python3 -B tools/gs_accept_batch/check_whitelist.py
```

The optional historical matrix uses `run_regressions.py --profile before` and
`--profile current`; the bounded mutation reproduction uses `run_mutations.py`.
Run all .NET commands serially with `DOTNET_GCHeapHardLimit=0x20000000` and
`DOTNET_PROCESSOR_COUNT=2`. The whitelist excludes every runtime/bin/obj/cache
artifact. The parent separately validates a source-only latest-main server
overlay before publication; worker component tests are not that clean build.
