# Captured event records and short actual access

This is a finite static contract. No new runtime implementation, .NET invocation, original GS/Lua execution or application handler is included. It uses the mixed provider published at main `139a3b162e2434bbd1e5196641c26f1e1deb7876` (parent-verified tree `671b0737323ca15248945c8a16209bfc26c00ab4`) and published caller bytes. The local recovered source tree has no Git checkout; no local HEAD is asserted. The two separately paused areas remain outside this work.

The earliest remaining access gap is provenance after the mixed operation ends its full-frame lease. Its existing raw row/key copies are diagnostics. They cannot authorize later body access. The smallest next slice creates sealed non-owning event records from the actual captured frame, then uses a short **real existing event scope** for each later live inspection. It needs no second live validator, new native wait, source AddRef or new cleanup authority.

## Source facts and implementation limits

Published analysis identifies the direct application consumer at `0x48645e`, its combined call at `0x48649b -> 0x4abb42`, accepted-row admission at `0x48650d -> 0x49c282`, and receive at virtual slot+0x38 at `0x486646`. The existing source combined provider resets one count, appends owning accepted rows, then appends borrowed events. The same connection can occur as an owning accepted prefix row and a later event row without another source reference.

The caller's sentinel/readable path invokes virtual slot+0x10 at `0x4865d7`; the pinned Async vtable maps that slot to source Release `0x4aa144`. The caller subsequently zeros that source row's pointer at `0x4865dd`. This contract rechecks those published call and clear bytes. It does not claim recovery of the entire sentinel/session path, all indirect callers or the original exception policy. The provider itself copies event flags and data into 16-byte source rows; it does not AddRef the copied event pointer.

The proposed snapshot and short-lease strategy is entirely NEW managed access policy. It does not execute the caller's clear, userdata setter, session admission/removal, Recv, framing, dispatch, cipher, authentication or login. In particular, a successful access bridge is not proof that the original caller or a complete event pump has been restored. Copied metadata, an enum observation or the existence of a sealed record never means that a connection remains live.

## Fixed one-shared / one-new scope

The sole shared change would add `partial` to the existing `NewMixedAcceptOperation` class declaration in `server/GS/SetupSendLinuxX64/New_LinuxMixedAccept.cs`. Its before SHA256 is `9331bcaec1fca33b9191bd37a28fc7328c005c87b47a9b45117c69c972b53bbd`. Every current method body stays unchanged.

The new `New_LinuxCapturedEventFrame.cs` would contain the fixed capture bridge, sealed frame/record/row-lease types, and new partial members on the already-partial acceptor and event-scope classes. Same-class bridge members can call existing private `RequireRecord` and `InspectCopied` directly; no public or test getter is needed. A precise `GsFoundation.CapturedEventFrame.Tests` Linux friend line belongs in this new file. No Async friend, native export, project reference, Compile item, existing C# test or source resource method needs changing. The proposed signatures and nine exact managed input pins are in `proposed-scope.json`.

## Capture and detach commit

`NewCaptureEventsAndEndBorrow()` belongs to the existing mixed operation. It is NEW and has no source integer return. It refuses wrong-thread use, cleanup admission, an already disposed operation, or a second publication before touching data. It requires the actual event scope to exist and have entered its real append attempt. A batch-only result, an ended scope with no previously prepared capture, and the fault prefix immediately after event acquisition but before the append attempt cannot mint a frame.

While the original lease still holds the acceptor gate, reserve the bounded immutable frame, every record object and all copy storage. Copy only actual fully counted event-suffix rows through that scope's `RequireRecord`: exact original borrowed-record object, index inside `[eventStart, sourceCount)`, Event role, FlagsKnown and KeyKnown. Never derive permission from `NewCopyRow`, `NewCopiedEpollEvent`, native scratch beyond committed source count, arbitrary external flags/key values or a fake successful source return. No raw-copy constructor is exposed. Internal/friend code remains trusted implementation code; these types are not a security boundary against reflection or malicious assembly code.

The frame records original source count and accepted boundary separately from event-record count. Accepted prefix rows are not converted into event records or duplicated references. Their actual installed wrappers remain held by the mixed operation or by the caller who previously took them. A full-capacity source shortcut may produce a valid empty event frame with no native wait; its native result remains unknown/unobserved, not invented N=0. If a NEW event exception followed one or more complete row/count commits, those actual completed event rows can be captured; an uncounted flags-only or flags/key-only row cannot become a record. The actual source return remains null/0/1 as already observed, independent of capture success.

After preparation, retain the frame privately in this same operation and invoke its unchanged actual `NewEndBorrow()`. A copy/allocation failure leaves the original lease and actual owners intact. An EndBorrow failure leaves the prepared frame unpublished, the original resource/lease prefix intact, and the out result absent; retry can reuse the same completed private capture. Cleanup admission or disposal prevents later publication of an abandoned pending capture. There is at most one such prepared/published frame per operation, with at most32 event records.

Only after the existing EndBorrow returns may publication assign the already prepared references/state and return the frame. This commit contains no allocation, formatting, hooks, callbacks or fallible diagnostic work. It does not inspect source data after freeing it or pretend that EndingBorrow itself produced a new source record. Other-thread shutdown or installed-owner Release may win the race between gate release and publication; that is safe because publication carries no liveness promise, and each later row lease revalidates actual current resources.

Old full-frame borrowed tokens stay permanently invalid. The new frame does not retain the old scope as an executable token. It stores immutable origin metadata, original row index, flags/key and exact acceptor/epoll-owner/generation identity, never the actual body, candidate, source reference, installed ownership authority or native descriptor. Managed references to origin objects may preserve metadata object reachability; they do not prevent explicit owner disposal, add a native SafeHandle reference or confer native cleanup permission.

## Short row access reuses real current validation

The fixed entry takes a sealed record and an actual acceptor, not raw fields. It checks the record's creating thread, frame state and exact record membership. A foreign acceptor is rejected before acquiring its scope. A disposed frame or wrong-thread operation refuses without changing state. There is at most one active row lease per frame, and the existing acceptor scope already excludes concurrent/nested event, registration, batch and cleanup sessions for that acceptor.

Allocate the row wrapper before acquisition. Its private factory calls the real existing `NewEpollEventScope.Acquire`, stores the acquired scope immediately, and invokes that scope's actual `InspectCopied` with the sealed captured values. The bridge additionally checks the captured actual epoll owner identity, not a reused integer. The existing validator already follows registry/generation/key -> retained formal state -> committed installed authority -> matching actual candidate and body -> initialized resource bindings/source ref1/Release progress None. Preserve acceptor -> candidate -> body -> buffer lock order.

This newly acquired scope is used only as an exclusive lifetime lease. It does not call `ReadFresh`, append, resize, `epoll_wait` or any source output/count mutation. Its privately allocated fresh Count0/empty rows are not evidence of a new read. The only record provenance remains the sealed original frame. Existing ABI/export preflight and bounded managed allocations still occur during scope acquisition; their failures are NEW admission failures.

Non-live observations and exceptions must end the newly acquired scope before returning or rethrowing. Success transfers that exact private scope to the prepared row wrapper using only nonthrowing reference/state stores. The caller sees copied scalar facts or a raw observation, never the scope, body, data Span, fd or installed wrapper. Each new lease, and each fixed inspection operation within it, goes through the actual validator. A previously copied LiveInstalled enum/fact record cannot authorize a later operation.

The existing `newActiveEventScope` and shared session counter are really set by Acquire. Therefore the unchanged `NewRequireNoEventBorrow()` in installed Release rejects same-thread reentry **before retirement and outside the cleanup catch**, without setting PendingFailure or decrementing the source ref. No new marker or weaker parallel validator is needed. Row-lease Dispose only calls the actual event-scope Dispose, revokes that lease and unlocks. It never DELs, Releases, clears source rows or retries a native fd.

## States, owning prefix and failure responsibility

| State or action | Actual effect and required result |
| --- | --- |
| Private capture preparation fails | No frame published; old operation, lease, current/countable owners and source prefix remain |
| Existing EndBorrow fails | Prepared capture stays private; actual lease prefix stays owned; retry or existing operation cleanup remains explicit |
| Published frame, no row lease | Metadata alone grants no liveness or source ownership; shutdown/Release may proceed |
| Frame Dispose during its active row lease | NEW refusal before metadata change; it cannot silently end that lease or release a connection |
| Wrong-thread capture/lease/frame disposal | Refuse before changing guards, frame state, source refcount or holders |
| Row lease acquired | Real original exclusivity guards block retirement/cleanup; source inspection uses the same current validator |
| Row lease ends | Only access ends; the caller's actual installed wrapper remains the sole cleanup authority |
| Actual owner Release fails after retirement/decrement/UnInit | Keep that real owner/root and its existing progress journal; record access is non-live and never resumes cleanup |
| Frame Dispose with no active lease | Revoke frame/record access only; existing raw copied observations remain data, not permission |
| Repeated/stale record after Release | Revalidate; typically Unknown after completed DEL removal or Retired for retained retirement diagnostics; never resolve a new connection |

The valid caller sequence is capture -> actual EndBorrow -> take/retain the real accepted wrapper if required -> short row borrow/inspection -> end that row borrow -> separately invoke that actual owner's Release. Existing older connections already have their owners elsewhere. A key never manufactures ownership and an event never receives another source reference.

The mixed operation's existing Dispose still starts its own NEW cleanup bookkeeping before releasing retained owners. If misused during a row lease, the actual owner Releases are refused safely, but mixed cleanupStarted/closing bookkeeping can already change. This contract does not promise unchanged operation bookkeeping after such misuse and does not narrow or rewrite that existing API. End the row lease before mixed cleanup, then use its established retry path for retained failures.

Same-thread acceptor shutdown during the actual row lease is refused by the existing shared-scope gate; other-thread shutdown/Release waits for its monitor. Once the lease ends, shutdown can retire the generation and close epoll while matching real installed owners retain cleanup responsibility. A later open against a closed acceptor remains a NEW refusal, not source event0. A new acceptor/epoll generation, even with a naturally reused fd integer, cannot accept an old record's origin. Existing process-wide keys/generations are never reset/reused; successful DEL does not cancel already copied rows.

A connection occurring first in an owning prefix and later as an event retains one real owner. Reusing the same captured event record for another short inspection adds no source output row or count. After that owner is released, every further occurrence must be revalidated. Duplicate kernel rows are not fabricated merely to test this: same-record replay, actual owning-plus-event occurrence, and separate genuine captures must be labelled accurately.

## Bounded future verification

The future implementation needs real own-loopback checks for capture/old-token expiry, current live inspection, an actual same-body owning prefix plus event, repeated inspection then stale rejection after real Release, and unrelated connection survival. Preserve source count/rows during capture, frame disposal and access. Cover allocation/copy and existing EndBorrow failures with no exposed usable frame; counted partial events versus uncounted partial writes; invalid publication after cleanup; exact rollback/ref journal preservation.

Also cover same-thread Release and frame-Dispose admission before resource mutation, wrong-thread refusal, other-thread shutdown waiting, actual cleanup continuation after Release interruption and shutdown, foreign acceptor origins and natural descriptor reuse where observed. A failed row inspection must leave no extra scope count/active marker behind. Test immutable frame lifetime independently of its original mixed operation. Commit-gap safety is verified by the no-throw code region and subsequent actual validator; no after-EndBorrow hook may be inserted to manufacture a deterministic gap.

The directly affected old suites would be MixedAccept and EpollEvents before/current, both configurations. Native negative wait, rare native errors and impossible-to-safely-force reuse remain static/model-labelled. No default mutation-test expansion is proposed. Implementation and any .NET execution require the parent's next explicit step/window; none occurred for this contract.

## Repeat this contract verification

Run the Python-only verifier with the approved ELF, static reader, published evidence root and the exact parent-accepted mixed source tree:

```sh
python3 -B tools/gs_event_record_access_contract/verify.py \
  --elf /absolute/path/to/SO2GameSvrD.unpacked.elf \
  --reader /absolute/path/to/target/tools/gs_network/verify_elf.py \
  --published-root /absolute/path/to/target \
  --managed-root /absolute/path/to/analysis-staging/gs-mixed-accept
```

The verifier requires unchanged published byte subsets, exact managed hashes and actual existing lifetime guards. It does not execute original code or infer that these proposed runtime interfaces already exist.
