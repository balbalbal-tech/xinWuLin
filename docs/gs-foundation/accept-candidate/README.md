# Native accept into one independently owned candidate

`NewLinuxAcceptCandidate.TryAccept(acceptor, out candidate, out nativeError)` performs real native accept on the existing private loopback listener and publishes one exclusive candidate owner. The NEW `Candidate=1` result means only that a real accepted connection and its verified endpoints are privately owned. It is not original 0x4ab4e6 success, setup completion, registration, Async installation, authentication or server readiness.

The native operation preserves source EINTR retry, errno11/WouldBlock=-2 and other native errors/-1. `nativeError` preserves actual accept errno on failure; success reports zero rather than stale errno. NEW endpoint/ABI/managed refusals remain exceptions. The candidate exposes independent endpoint copies and Dispose only: no constructor, fd, Socket, SafeHandle, callback, arbitrary installation or setup entry is public. The existing acceptor public methods are unchanged; the public facade is a new type and the locked internal entry lives in a new partial file.

## Source boundary and blocked next stages

Original ELF SHA-256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. It is read as bytes only. Source helper 0x4ab4e6..0x4ab78a has SHA-256 `15ff8731f9c2c64f5dcf860220c2078fadc38ac05eae14805f0d7dd25a51dde0`.

At 0x4ab57f source initializes socklen to16, clears16 bytes at 0x4ab597, calls accept at 0x4ab5ac, and stores its signed32 result. Only -1 is invalid; fd0 remains valid. Error helper 0x4a7043 compares errno4, causing a retry via 0x4ab6fe back to the address/length reset. Helper 0x4a7059 compares errno11 twice (the Linux EAGAIN/EWOULDBLOCK aliases), leading to return -2. Other accept errors keep return -1. The reconstruction does not broaden retries to other modern recommended network errors. Each actual attempt uses a fresh zeroed 16-byte struct and uint32 length16.

The complete original operation then runs setup 0x4a77fe at 0x4ab5fd, allocates/constructs Async, performs epoll_ctl(ADD, EPOLLIN|EPOLLET) at 0x4ab68f, and calls Async Init at 0x4ab6d8. Async only saves the descriptor at 0x4aa49c after its own dependencies; the caller relinquishes its local fd at 0x4ab6e6. Setup failure instead closes that candidate, writes local fd=-1 and retries accept. Those continuation stages are not implemented by this split operation and no completed-source-helper return is claimed.

The source does not verify returned peer length/family before passing the 16-byte address onward. This NEW restricted profile explicitly refuses returned length other than16, family other than AF_INET, non-loopback or zero peer port. It then independently requires the real managed Socket metadata to report IPv4/TCP/stream, loopback local and remote endpoints, and the same actual peer returned by native accept. Best-effort framework metadata queries may leave missing data without throwing; such missing data is refused rather than filled from guesses. Failure after native acquisition always disposes the actual accepted owner.

## Blocking state is measured, not inferred

The listener remains nonblocking, but Linux accept does not inherit O_NONBLOCK into the accepted fd. Source only changes the candidate to nonblocking later, inside Async Init at 0x4aa3a0. This slice uses accept, not accept4 or AcceptAsync, and never sets Blocking or performs async I/O on the candidate. Setting a managed Blocking property back to true after async use would not establish that the native flag was removed. [Linux accept contract](https://man7.org/linux/man-pages/man2/accept.2.html)

Actual wrapper tests pause only after installation and after wrapping, while ownership and listener borrowing remain held. Test-only F_GETFL reads report **2 before and 2 after**, proving O_NONBLOCK stays clear. F_GETFD reports **0 before and 0 after**, so wrapping also did not add close-on-exec. Actual TCP metadata and both endpoints match the own client. These are observations of the installed Linux/.NET profile, not portable claims about every runtime. No setup or other bytes are sent by the candidate operation.

## One handle, from acquisition through every failure

A default owning SafeSocketHandle and the candidate holder are allocated before accept. A successful native int result is installed into that same fresh handle immediately after errno capture. No observer, allocation, logging or validation is inserted between acquisition and installation. Failure/EINTR leaves the wrapper invalid; retries retain the unclosed invalid wrapper. No disposed wrapper is reinitialized.

Before acquisition, constructor/binding/ABI exceptions own no native candidate. After installation, peer refusal, Socket construction, metadata-copy or publication exceptions converge on disposal of that same handle. Socket wraps the same SafeSocketHandle object, not a second owning wrapper around the integer. It is safe to dispose the shared handle again after Socket disposal; there is never a raw-fd fallback close. This prevents a failed wrapper from closing an unrelated later resource that reuses the number.

This contract is backed by the installed official runtime **8.0.31+1219a42122cf5190c7f512850557e38c422430dc**, not a main-branch assumption. The saved inspection program reads managed IL without creating a Socket or invoking accept. It verifies:

- Default SafeSocketHandle passes ownsHandle=true and its base initializes -1; IsInvalid recognizes -1 or closed state, not fd0
- Marshal.InitHandle only invokes SetHandle, whose body only stores the handle field; no allocation or OS call lies inside this normal installation path
- Socket(handle) constructor failure clears its own reference, suppresses its finalizer and rethrows; it does not dispose the passed handle
- Linux metadata loading queries actual socket type and blocking state
- Owning SafeSocketHandle.ReleaseHandle selects the abortive cleanup path; the saved CloseHandle/OnHandleClose/DoCloseHandle bodies retain the framework's existing close/linger behavior

The official InitHandle API is specifically for a freshly created SafeHandle. [API contract](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.interopservices.marshal.inithandle?view=net-10.0) · [8.0.31 Socket constructor](https://raw.githubusercontent.com/dotnet/runtime/v8.0.31/src/libraries/System.Net.Sockets/src/System/Net/Sockets/Socket.cs)

Pinned inspected assemblies are System.Net.Sockets.dll SHA-256 `28582b9c67b1fc870c4dee09dbabcf8f135e4ec9dc44dd91e625bd21331b8bea` and System.Private.CoreLib.dll `1f6ae40a2fa4e568b047960527056c5ff771dc3286c419f0a1082adb6e915740`. Only textual IL/contract evidence and the small inspector source/project are included; runtime binary packages are not copied into the payload.

Candidate Dispose is serialized and performs the established normal-domain linger(1,0)/Socket disposal when wrapping succeeded, followed by disposal of the same SafeSocketHandle. An unwrapped failure follows the framework SafeHandle abortive cleanup path. Tests count actual candidate retirement decisions using a real increment under the candidate gate. This is not a counter of libc close invocations, and rare native linger/close failures are not claimed as runtime observations. The framework's error handling is not replaced with an unsafe raw close retry.

## Listener borrow and NEW independent lifetime

The original acceptor's gate covers disposed/listener checks, export/ABI preflight, DangerousAddRef, the entire accept/retry/wrapper/publication sequence and DangerousRelease. Acceptor Dispose cannot pass the gate during that operation. No callback runs outside this contract; fixed internal test barriers occur only after installation, and their exceptions still take the same cleanup path. Test-only probes never supply fabricated successful native results.

After publication, the candidate owns a distinct accepted connection and retains no owner relationship with the acceptor's listener/epoll resources. Disposing the acceptor leaves published candidates alive until their own Dispose. This is explicitly the NEW split-operation lifetime, not original completed accept/install behavior. Candidates are not inserted into the acceptor vector or epoll. Future setup and stream installation must add their own reviewed ownership transfer before claiming any further initialization stage.

## Exact shared scope and validation

Baseline is `f3a6220b5788e786cce4bd6bf7df63439c0ede72`. There are 27 complete before source/project files. Exactly two existing production files change:

- Recovered_KG_SocketServerAcceptor.cs: add only the partial modifier; all original method bodies and the public surface remain unchanged
- NewPinnedSystemLibc.cs: resolve accept on the existing held verified system-libc handle; no new resolver, library owner or path policy

The candidate implementation, tests, inspector and this evidence are new. Twenty-five copied dependencies remain byte-identical. Historical frozen evidence and target files are untouched. The production native import is private Cdecl int accept(int, ref sockaddr_in16, ref uint socklen32), with immediate errno capture. System libc keeps its existing SHA-256 pin; five installed headers corroborate ABI/errno constants. Test-only fcntl commands are read-only F_GETFD/F_GETFL.

Independent before-source/before-test and current-source/before-test snapshots pass Debug and Release unchanged: listener7/2189, buffer11/200380, payload11/79851, sender8/147, clock7/186 and acceptor startup9/1338. Existing isolated binding-failure tests also retain their results. New tests pass **9 scenarios / 810 assertions** in both Debug and Release. Each run includes 79 published real candidates, 66 real WouldBlock results and nine labelled managed/refusal failures. Existing regression fixtures retain their own accepted-peer/setup exercises; the new candidate suite sends no setup. New tests cover actual EAGAIN, five queued own clients, blocking flags before/after wrapping, copied real endpoints, refusal/fault cleanup, actual Socket constructor rejection after same-handle retirement, natural fd reuse, explicit outer-lock exclusion, acceptor/candidate lifetime separation, concurrent/repeated candidate Dispose and stable fd inventory. Error4 and other rare accept errors are labelled pure model cases; no signals or resource limits are changed to manufacture them.

The source verifier checks 26 instruction spans, five bounded function hashes, sixteen direct calls and four PLT/GOT bindings, plus the ELF and installed ABI pins. Four corrupted-evidence categories must be rejected. All **14 compiled mutants** fail executable assertions, including missing/late installation, nonowning/second-owning wrappers, added nonblocking mode, omitted disposal, metadata refusals, errno classification, native buffer reset and wrong locking. The retirement counter uses a real increment; removing its duplicate-retirement guard is also killed. Build failures/timeouts do not count. Fresh main validation passes zero warnings/errors from `b9dc434144cd03958d93a9efa5f7dbf60eca6b2c` (264 own inputs, 163 main Compile items) plus the three reviewed overlays, checking all four native dependency exclusions, DLLs and main unsafe=false without starting Program.

The original GS/native-vendor/Lua code, world/database/derived inputs, column16 original-parser safety block, epoll ADD, setup transmission and Async installation are untouched. No actual EINTR, other rare accept error, natural fd0 acquisition, native close/linger error or abandoned-candidate finalizer execution is claimed. Real ordinary fd closure and preservation of a different naturally reused fd are observed.

## Reproduction

Use a fresh writable acceptance copy. Source the existing official SDK environment, set DOTNET_GCHeapHardLimit=0x20000000 and DOTNET_PROCESSOR_COUNT=2, and provide GS_ELF plus GS_ELF_READER. Run `bash tests/GsFoundation.AcceptCandidate/run-tests.sh`. Builds use -m:1 and UseSharedCompilation=false; the shared SDK/package cache is reused.

For the latest clean main build run `python3 -B tests/GsFoundation.AcceptCandidate/verify_clean_server.py --target <read-only target>`. It requires a fresh clean-server directory for that exact commit and builds but never executes Program.
