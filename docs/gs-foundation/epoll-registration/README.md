# Owned unpublished epoll registration

This slice executes real system `epoll_ctl` ADD/DEL against the existing actual acceptor epoll and the existing accepted candidate. A registration binds one actual `KG_AsyncSocketStream` body, one candidate and one epoll owner/generation before ADD. The kernel receives a nonzero NEW key instead of a native object pointer. Actual ADD return0 establishes `AddedUnpublished`; it does not publish an installed stream, invoke a callback, expose an event-read API or implement the original complete accept helper.

Baseline: `85582277781e5ed754638bcd5ddcc0b05816bb4e`. The complete seven-file production overlay and SHA-256 values are in `production-overlay.json`: five shared edits and two new Linux implementation files. Main/project references and Compile exclusions are unchanged. The only Async production delta is one exact `InternalsVisibleTo("GsFoundation.EpollRegistration.Tests")` line in the existing resource-session file. The new tests have their own assembly identity and output directory.

## Original sequence and NEW representation

The source helper `0x4ab4e6` calls setup at `0x4ab5fd`. Non1 setup closes at `0x4ab616`, clears the caller fd and loops back through `0x4ab6fe→0x4ab57f`. After setup succeeds, actual construction at `0x4ab63a` precedes ADD at `0x4ab68f`; Init at `0x4ab6d8` follows ADD. The caller transfers its source fd scalar only at `0x4ab6e6`, and sets its initialized flag at `0x4ab6ed`.

The source event has events `0x80000001` at `0x4ab66c` and actual body pointer at offset4 (`0x4ab677`). The installed Linux x64 headers independently describe a packed12 event with 32-bit events and 64-bit userdata. The actual managed ABI is checked at runtime. ADD=1 and NEW DEL=2 use one private Cdecl import, immediate errno capture and the existing process-held pinned libc. No extra resolver or library owner is introduced. The source tests a negative ADD result; the actual supported libc API returns0 or-1, and only its real0 establishes registration here.

The original failure chain has no DEL. Before successful Init, it skips full UnInit and performs direct Destructor/deallocation, then caller fd close. Successful initialized resources later use actual source Release: decrement the same body to zero, UnInit, Destructor, then managed ownership drop. This registration layer performs none of those source ownership operations. Its DEL policy is explicitly NEW and does not become an inferred original call.

## Ownership and locking

The internal interface is `acceptor.New_BorrowEpollRegistrationSession()`, followed by `session.AddUnpublished(actualBodySession, actualCandidateAccess)` and one-shot `RetireUnpublished(record, sameBodySession, sameCandidateAccess)`. A native result and its observed/returned flags are stored on the actual registration. Prepared/default0 is never evidence of a syscall's success. Real failed ADD owns no pre-existing registration, so it cannot authorize DEL; the EEXIST fixture verifies that the prior kernel entry remains intact.

The required lock order is **acceptor → candidate → body → buffer**. Future formal composition must acquire its sessions in that order. Each syscall takes short SafeHandle borrows and releases both before cleanup. No registration-long DangerousAddRef exists. Same-thread public acceptor Dispose explicitly refuses an active registration session, despite Monitor being reentrant; another thread waits on the real gate. Session and existing body/candidate access objects remain creator-thread bound.

A private process association table prevents one actual body from being reserved by multiple candidates or epoll owners. Its insertion completes before ADD; retirement removes it without touching the source reference count. The same candidate also has one actual association. An uncertain retired association prevents that candidate from being assigned another key. Neither an event record nor this association table performs source AddRef or Release.

The independent existing Init core is still internal and can be called with a different actual body by an internal caller. If that changes the candidate's actual pairing, registration diagnosis returns `WrongBinding`. This slice does not claim to have locked the complete ADD→Init installation to one body. Formal composition must close that boundary with the real same-body owner, not a success boolean or callback. Its current normal fixture uses the actual same body throughout.

## Identity and retirement

Keys and generations share a monotonic positive identity sequence, with no resetting, wrapping or reuse. Exhaustion refuses before ADD. The supported NEW host profile is the single default AssemblyLoadContext version of the Linux module; another context refuses before native registration. Tests do not reset the actual counter. Counter exhaustion arithmetic is labelled model-only.

Each epoll generation permits at most32 active or uncertain retired records. Actual records, body/candidate binding, key and slot reservation precede the syscall. Post-call result stores do not allocate or invoke observers. A NEW exception after successful ADD enters fixed retirement; a session's Dispose retires every remaining unpublished registration. It does not close the candidate or destroy the body.

Retirement first makes the key non-resolvable, then attempts DEL using the same actual epoll and candidate owners. A successful DEL removes the active slot, clears strong body/candidate references and never makes its key reusable. An already copied event remains possible, so later lookup rejects the missing old key. Foreign generations, different actual bindings and retired entries also refuse. Diagnostic `BoundButUnpublished` is not permission to dispatch or a ready token; no production epoll_wait or event consumer exists here.

Failed or uncertain DEL retains the slot and exact native result/error or explicit no-call reason. Strong body/candidate bindings and the global body association are cleared; the retained record is diagnostic and does not own a source reference. If the candidate has already retired, no DEL is attempted using its old integer. Natural fd reuse is tested with a new real socket owner; the old record cannot operate on that new fd. There is no retry of a consumed record. Explicit repeated retirement is a NEW admission refusal, while session Dispose remains idempotent.

Acceptor shutdown invalidates the generation and preserves actual epoll-close-before-listener-close order. `CloseCallStarted`/`CloseReturned` and result/errno live in the SafeHandle allocated before actual epoll creation. ReleaseHandle retires its stored integer before one close, captures the result, then publishes Returned with a nonthrowing scalar write. Its cleanup path adds no allocating log or external callback. Not-called, started-without-result, actual0 and actual error remain distinct. IsClosed is never substituted for proof of kernel unregister/close. A later observed successful epoll close does not erase an earlier DEL error; unknown/error closure never authorizes reuse or raw fd retry.

## Validation

Debug and Release each pass8 scenarios /310 assertions /42 actual own-loopback candidates. The fixtures execute real setup and read its44-byte envelope before registration. They observe actual kernel userdata, edge-trigger behavior, real EEXIST and ENOENT, stale copied events after DEL, foreign owner/body/candidate refusal, default-context refusal, three injected acquisition prefixes,32 uncertain records, natural fd reuse, session retirement and concurrent acceptor Dispose. The normal resource fixture then executes actual Init and source Release on the same body; it never publishes a formal accepted connection.

The affected historical before/current matrix has16 successful builds and24 runs: AcceptorStartup9/1338 plus its two isolated binding modes (3 checks each), AcceptCandidate9/810, AsyncInitResources9/492 and AsyncResourceRelease8/203, each Debug/Release. No historical test source is changed. Their only external File.Read input is the established read-only `/proc/self/status`; no missing repository fixture is synthesized.

Five static groups verify the exact five shared deltas, headers/ABI, source call order, source-byte negatives, unchanged project graph, independent test identity and nonallocating close recording. All14 bounded mutants compile and exit nonzero. Some terminal errors may be cleanup refusals, so this is not a claim that every intended primary assertion was the observed terminal failure. Compiler failures and timeouts do not count. All18 final baseline builds have zero warnings/errors.

Real normal close and real ADD EEXIST/DEL ENOENT are observed. Actual native close errors, fd0 acquisition, key exhaustion and abandoned-owner finalizer behavior are not runtime claims. The original GS, vendor code, Lua, world/config-derived inputs and paused column16 path are never executed. The parent performs the latest-main clean server build separately.

Validation entry points: `python3 -B tools/gs_epoll_registration/check_whitelist.py`, `bash tests/GsFoundation.EpollRegistration/run-tests.sh`, and, with `GS_ELF` plus `GS_NETWORK_VERIFIER`, `python3 -B tests/GsFoundation.EpollRegistration/test_evidence.py`.
