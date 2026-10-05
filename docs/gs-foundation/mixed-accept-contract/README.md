# Fixed mixed accept/event composition contract

This is a bounded source contract and implementation proposal. It reuses the
published batch/event byte evidence and the current real managed owners. No
mixed runtime code, application handler or new .NET test is implemented here.
The baseline is parent-published `e56d538948ce9504737e3c26708384a68d2962aa`; the
local recovered source tree has no Git HEAD. Only the named published network
sources and their existing evidence are inputs.

## Original order, shared count and returns

Source `0x4abb42` checks positive capacity and nonnull output/count, then writes
count0 at `0x4abb80`. It passes the same this/capacity/output/count to batch
`0x4ab78a` at `0x4abb9a`, and, only on batch success, to event provider
`0x4ab9ce` at `0x4abbbc`. The combiner does not independently copy records or
recompute a count by adding two provider return values.

Batch writes flags0x800000, the actual body binding, clears its local current
owner, then advances its local accepted count and the shared output count. The
positive acceptor `+08` limits successes in this invocation independently of
output capacity. Helper-2 is ordinary batch completion; helper-non1 triggers
current-owner Release then reverse rollback of the committed suffix. Count and
row fields are cleared before each actual Release. Those source steps remain.

Event provider validates source epoll fd != -1 before its count==capacity
shortcut. With a full output it returns1 without resize, Get[0], epoll_wait or
kernel-write knownness invalidation. This ordering differs from the batch's
own full-output shortcut, which occurs before its epoll-fd load. The combined
fresh domain starts0, so its important full path is a batch-filled prefix.

For a nonfull output, event remaining=capacity-current count. Scratch resizes to
remaining; actual timeout0 wait receives that same maxevents. Each actual event
appends at the shared count, writing flags, then data/key, then count++. Scratch
Count remains remaining, not returned N or combined output count. Output is
16-byte-stride source records; kernel input remains packed12. Padding and
numeric native body-pointer values are not reconstructed from managed defaults.

The source result table is:

| Batch stage | Event stage | Combined result | Actual output/ownership |
| --- | --- | --- | --- |
|0, rollback completed|Not called|0|Shared count returns0 in this fresh domain; completed rollback consumed its source owners|
|1|0, native wait negative|0|Accepted prefix and all its real owners remain; event appends no source rows|
|1|1, including full-capacity or N0|1|Accepted prefix plus actual appended event rows; total count may be0|
|NEW exception|Not reached or interrupted|No recovered result|Keep the actual source writes, stage journals, current owner, counted owners and cleanup responsibility|

At `0x4abbc8 -> 0x4abbd1`, event0 returns0 without rolling back the accepted
prefix. Thus source0 does not imply count0 or no ownership. Original event
negative-result handling has no EINTR retry. A rare negative wait must not be
fabricated by forcing maxevents0, closing an unowned fd, changing signals or
using an event-success callback.

## Current concrete gaps

Published `NewLinuxOwnedAcceptBatch` holds real installed wrappers in fixed
slots plus `pendingCurrent`, but its row array and count are private to that
provider. Its public take/Dispose require publication. Its NEW exception policy
automatically rolls back, unlike the proposed mixed-result retention policy.

Published `NewEpollEventScope` has a different private row array/count, starts
at0, resizes/waits for the entire requested capacity and has no append/full
shortcut. It holds the acceptor gate and exclusive event lease until Dispose.
Its records are creating-thread, active-scope borrows, not source references.

Calling both fresh facades and copying their arrays afterward is insufficient:
it loses their partial output writes on an exception, conflates the two counts,
and cannot represent an owning accepted row and a borrowed event for that same
body without risking duplicate ownership. Reading their test snapshots is not a
production composition interface.

## Reserved operation and one actual output store

The proposed three-file implementation changes only the two provider files and
adds `New_LinuxMixedAccept.cs`. Exact before hashes are in
`proposed-scope.json`. No project reference, CompileRemove, native syscall,
source Init/UnInit/Release, installed transfer or application-handler change is
needed. The independent new test identity is `GsFoundation.MixedAccept.Tests`.

A sealed mixed operation is created before `Recovered_RunOnce`. It reserves the
common row array/count cell, actual accepted-owner holder and bounded diagnostic
storage. The caller already owns this operation if execution later returns0 or
throws. Construction is preparation, not a recovered success or readiness flag.
Run admission validates the fixed own-loopback profile/capacity1..32, then
explicitly performs the source count0 store before the batch stage. CLR default0
alone is not that recovered source write.

Both providers write directly to the same reserved rows and count cell. No
post-success copy supplies the source result. Standalone wrappers use a private
fresh store through the same actual source actions and retain their accepted
behavior. Existing test observations may project this store for comparison;
production execution must not call test getters.

Rows distinguish an accepted managed body binding from a kernel key/borrowed
event. Flags are preserved, including any unfamiliar bits, but never decide
ownership. The accepted prefix boundary is journaled separately from total
count. Owner taking checks a real nonnull accepted wrapper slot and consumes it
once without AddRef. It cannot take an event row, an already-taken slot or the
uncounted current owner. Event borrowing accepts only fully written, counted
event rows after that boundary; accepted rows and partially written rows cannot
be converted to event tokens.

One actual connection can occur twice in source output, first as an owning
accepted row and then as a readable event. It still has one actual source
reference. The event occurrence never duplicates the accepted wrapper or gains
Dispose/Release permission. Copied row observations expose metadata, not raw
body/resource sessions or a native pointer capability.

The proposed fixed interface is prepare -> RunOnce -> inspect/take -> EndBorrow
-> Dispose. Its exact tentative signatures are recorded separately. Only a
single admitted run is allowed; repeat admission occurs before any new count
reset, accept, setup or wait. Stage return journals are separate from ownership,
count and cleanup state. No synthetic Published=true or source-return1 is used
to make an interrupted operation accessible.

## Failure retention and cleanup

Keep the two managed exception policies explicit. The existing standalone
batch retains its automatic exception rollback. The fixed mixed batch instead
retains actual `pendingCurrent`, counted owners and common source writes after
a NEW exception; it stops before events and leaves explicit cleanup to the
already-held mixed operation. This is a NEW policy, not recovered C++ EH.

An actual helper-non1 still performs the proved source reverse rollback. Source0
is returned only if that rollback completes. If a Release throws, source count
may already be0 and the cleared row may no longer contain its binding, while a
real wrapper remains in a private slot. The mixed operation must retain that
wrapper and the existing formal pending-cleanup root. Retry scans current plus
every retained slot in reverse order, not just indexes below current source
count. It attempts the other owners, preserves the first cleanup error and
clears a holder only after its actual Dispose returns. Zero-count source Release
continues its existing journal without decrementing again.

Once batch1 has completed, neither event0 nor any NEW event error disposes,
relabels or loses the accepted prefix. Partial event flags/data writes and each
real count increment remain in the common output store. A flags-only or
data-written-but-uncounted row remains diagnostic partial output, not borrowable
success. The accepted-prefix boundary is fixed before entering events, so its
owner count cannot accidentally expand with event count.

Current scratch is reusable acceptor storage. Before ending a failed/read scope,
the mixed holder should retain bounded raw-read diagnostics in storage reserved
before execution: returned/attempted journal, remaining size, actual native N,
and the accessible packed bytes with their knownness. This capture is observation
of actual bytes, not an added source output write/count or a successful event.
It prevents a later poll from erasing the retained failure observation. No new
allocation, formatting, callback or growing error list belongs in this closing
tail. Unknown bytes after negative/uncertain wait stay labelled unknown.

Explicit mixed Dispose works after source0, source1 and NEW exceptions; it must
not call the standalone published-only gate or fake publication to bypass it.
It first successfully ends any active event borrow, then releases untaken
accepted wrappers through their actual installed owner. Wrong-thread disposal
refuses before either step. Repeated cleanup preserves retained failures and
can resume them, including after acceptor shutdown. A formal root may complete
the same failed owner first; later holder cleanup consumes only completion
metadata. Taking stops permanently once cleanup is admitted. Historical source
rows/count are not rewritten by this NEW result-container disposal.

No finalizer, reaper or second source-reference owner is added. The caller must
retain and Dispose the operation, and separately Dispose any taken installed
owners. Existing32 formal slots,32 active/uncertain registrations and buffer
budgets remain actual independent limits. Each mixed output/diagnostic store is
bounded32 entries; scratch growth may still retain62 packed entries/744 bytes.

## Lock transition and the deliberately restricted observation domain

RunOnce acquires the actual acceptor monitor before batch admission and retains
it through event admission. The inner batch scope ends before the event scope
starts, while the outer monitor remains held. Existing guards prohibit those
inner scopes from overlapping. There is no inter-stage shutdown gap and no
event lease during native accept/setup/ADD/Init. If no event lease was acquired,
the outer monitor can be released when the stage terminates; real accepted
owners remain retained by the operation.

If the event scope is active at return or at an exception, the mixed result
keeps the existing synchronous/creating-thread restriction until EndBorrow.
EndBorrow invalidates its event tokens and releases that actual lease before
owning cleanup. No result-lock -> acceptor-lock path may oppose RunOnce's
acceptor-lock -> result path; a first implementation can keep this operation
thread-affine and avoid introducing a cross-thread metadata lock. Wrong-thread
calls must leave the real lease and retained owners untouched.

This full-frame borrowed scope is NOT yet compatible with the original
application caller. Previously published bytes at `0x4865d7` show an actual
Release in its readable/sentinel branch, followed by clearing that output row's
pointer. The current event lease intentionally prohibits Release during the
whole frame. Ending borrow only during result Dispose does not make that caller
chain callable or restore its handler behavior. The first combination remains
the restricted observation domain; it must not be presented as an application
event pump or a complete caller restoration.

The minimal later access strategy is separate:

1. Retain the complete nonowning frame snapshot produced by the actual capture,
   with private actual acceptor/registry/generation provenance and per-row
   complete/partial state; end the read lease after capture
2. For each row, obtain a fresh short live-validation/borrow scope from that
   captured frame. Recheck membership, owner, generation, installed binding,
   candidate/body/arena and live resources on every use
3. End that row's borrow before the holder of the genuine installed ownership
   performs Release. Revalidate the next row; a repeated or stale event after
   that Release must not resolve into another connection

Such future snapshots cannot be constructed from arbitrary outside flags/key
inputs to regain authority. Old full-frame scope tokens stay permanently
invalid; new per-row access is a new validated lease from an actual captured
frame. Snapshot disposal only drops nonowning metadata. It does not AddRef,
Release or reveal a body/cleanup capability. No application handler or this new
per-row protocol is implemented by the present contract.

## Finite next validation

The next suite should exercise real accepted-only/full-capacity output with no
resize/wait, no accepted output plus existing readable events, mixed prefix and
events including the same newly accepted body twice, and capacity-count passed
to the real wait. A real later ADD failure should prove batch0 skips events and
keeps source rollback. NEW failures before/after count reset, helper output,
row flags/binding/count, batch completion, event admission, native return and
event append must retain their exact owners and common output prefixes.

Check current-owner retention before counting; source count0 with a failed
rollback owner still held; continued reverse cleanup; EndBorrow before Release;
wrong-thread no-mutation refusal; repeat-run refusal; post-shutdown cleanup;
and take eligibility derived from real slots rather than flags. Existing
standalone batch/event behavior must retain its before/current regression.
Native negative-wait/source0 coverage remains static or explicitly model-only
unless a safe actual error is naturally available; managed faults are not
renamed native errors and no callback may fake successful event execution.

This contract rechecks only20 already-published ranges,8 direct calls,3 function
hashes,3 indirect call sites and7 branch targets, plus5 named managed input pins.
It performs no new generalized network audit or original execution. Reproduce:

```sh
python3 -B tools/gs_mixed_accept_contract/verify.py \
  --elf /absolute/path/SO2GameSvrD.unpacked.elf \
  --reader /absolute/path/target/tools/gs_network/verify_elf.py \
  --published-root /absolute/path/target
sha256sum -c docs/gs-foundation/mixed-accept-contract/MANIFEST.sha256
```
