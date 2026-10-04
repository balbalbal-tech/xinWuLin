# One fixed mode0 setup attempt on the real candidate

`NewLinuxCandidateMode0Setup.SendOnce(candidate, out sourceOutputs)` uses the existing private Socket of a genuinely accepted candidate and calls the unchanged `NewLinuxProcessMode0Setup` service. It returns the real setup0/1. Result1 means the existing sender completed its44-byte envelope; the same candidate remains privately owned, blocking and **not installed**. No epoll ADD, Async initialization, authentication, callback selector or ready token is supplied.

The public facade accepts only the actual candidate and an output state pair. There is no caller mode override, producer/provider, seed, timeout, reset, Socket/fd or callback parameter. The actual source selector is copied from acceptor+0x18 into a private readonly candidate field while the existing acceptor gate is held. A nonzero selector is explicitly refused before calling the fixed process service, rather than silently sending mode0 on another source profile.

## Original mode, timeout and state provenance

Original ELF SHA-256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`, opened as data only.

At original caller0x4860b0, instructions0x48608e and0x486086 provide selector0 and selector2. Acceptor Init copies them to +0x18 and +0x1c. The later call sequence0x4ab813..0x4ab84c loads +0x18 into the fourth argument of0x4ab4e6, which passes it to setup0x4a77fe at0x4ab5fd. Thus +0x18 is the setup selector being fixed to0 here. The distinct +0x1c value2 proceeds toward Async installation and is not setup completion evidence. The same original caller supplies8, receive request0x2000 and send-buffer argument0x100000; these are not the setup timeout or its payload size.

The source producer's table at0x135cfc8 uses index(mode+1); mode0 selects index1 and destination0x4a765a. That branch requests42 payload bytes and obtains two successive full uint32 generator values. Caller locals at -0x40/-0x44 are initially zeroed at0x4ab52c/0x4ab533. Their addresses are passed to setup and then producer0x4a75cb, whose stores0x4a77ad and0x4a77b6 commit the two raw states before header/send. Existing `Outgoing`/`Incoming` pair names and their complete uint32 values are retained. Source later passes these values toward Async fields+0x78/+0x7c, but this slice never performs that installation.

Setup0x4a77fe itself constructs timeout pair(0,1000) at0x4a782b/0x4a7833. The unchanged sender preserves the existing source conversion and complete-send loop: each poll uses1ms; positive partial progress returns to poll and EINTR follows the established retry branches. This is **not a1ms whole-operation deadline**. A blocking send or repeated interruption can exceed it. The candidate gate remains held until the existing service returns or throws; this slice adds no cancellation or guessed timeout option.

At0x4ab605 the native caller requires setup result exactly1. Otherwise it closes that accepted fd through0x4a7086, writes local fd=-1 and retries accept. The new split method closes its one failed candidate and returns setup0, rather than claiming to implement the original outer retry/installation loop. On success the native source would continue through Async construction, epoll registration and Init; those remain distinct unfinished dependencies.

## Ownership, output commits and admission

The candidate's existing gate covers one-shot admission and the entire fixed service call. Lock order is candidate, existing process producer, existing buffer owner. The sender retains the same SafeSocketHandle while sending and releases its temporary actual KG_Buffer and borrow before returning. The composition does not create or dispose the process producer, replace its sequence or close its held libc reference.

A first admitted attempt initializes the candidate-owned output pair to zero and passes that field directly by ref into the unchanged process service. Its finally copies only the actual field value to the caller. Any state pair committed before a send failure or later managed exception stays committed. The global generator prefix likewise remains in the unchanged producer. There is no local-copy rollback, seed replacement or synthetic success pair.

Once a first attempt has entered, a non0 source selector refusal, actual setup0, or exception retires the same candidate owner. A NEW refusal/managed exception remains an exception; it is not disguised as the original setup return0. Success retains the same open owner with its actual state pair and actual returned result1, without changing native blocking flags.

The **NEW repeated-call rule is a separate admission rule**. Disposed or already-attempted candidates are rejected before any new output write, RNG operation or send. This guard is outside the first-attempt catch/finally: rejecting a repeat does not close a previously successful live candidate, clear its states or alter the caller's output storage. Repeated/concurrent misuse cannot send a second envelope. After a failed first attempt the owner is already closed, so a repeat remains a disposed-owner refusal. The saved attempt/result fields are internal observations of actual execution, not public readiness authority.

A published candidate already has an independent lifetime from the acceptor. Because the source selector was copied when it was accepted, setup needs no acceptor reference and can succeed after the listener/epoll owner has been disposed. Candidate Dispose serializes with an active setup. A later external Dispose can of course close a successfully prepared candidate; setup result1 does not promise indefinite lifetime.

## Actual tests and evidence limits

The new suite passes **9 scenarios / 467 assertions** in both Debug and Release and uses native-accepted own-loopback candidates throughout. Each normal run observes39 real connections,33 actual existing-service returns,24 complete44-byte envelopes and9 real native shutdown-send failures. Failed-peer bytes were not read, so their byte counts are explicitly null/unobserved, not zero. An independent recurrence and independent payload encoder compare the source states and actually received successful wire bytes. All service calls share one real first-use time observation; the existing process generator continues across successful and failed candidates. Actual temporary-buffer usage returns to zero.

One successful setup occurs after acceptor disposal. F_GETFL remains unchanged with O_NONBLOCK clear before/after actual poll/send. Sequential and concurrent repeats preserve the live candidate, its prior state pair, caller output sentinels and the absence of a second envelope. Another test holds the candidate gate across setup while a real Dispose waits, then verifies the inner borrow/buffer was released and only afterward the same owner is closed.

A real existing-service precondition exception is exercised by retiring the test's own wrapped Socket before the first setup attempt. Its SafeHandle remains retired; its old numeric fd is not treated as an ownership token because lazy framework initialization may naturally reuse that number. Separate still-owned native-send and injected managed-failure cases verify actual fd closure. Fixed before/after-service barriers and faults never provide a fake service result or alternate producer. An injected post-service exception follows a real complete send and preserves the already committed pair while closing the candidate.

The repeated24-connection success/failure exercise preserves the process producer identity and stable fd inventory. No rare EINTR, allocation failure, actual process-signal failure, abandoned-owner finalizer or all close-error schedules are claimed observed by this new suite. Existing producer/sender/clock tests retain their separately labelled rare-event models and own-peer evidence. No original GS, native vendor module or Lua is executed; no world/derived data or column16 original-parser safety block is touched.

## Exact scope

Baseline: `c214269ffeaf9ea8f72edfbb77cc673dea82a83a`. Thirty full before source/project files are retained. Exactly one existing production file changes: `server/GS/SetupSendLinuxX64/NewLinuxAcceptCandidate.cs`, before SHA-256 `f6cc245f2228cb9817f500c9afaf81310d1d97d50c4b0b301eb2c689f6354330`.

Its only functional additions are copying the actual +0x18 selector under the existing acceptor lock into the candidate's readonly field and making that candidate partial. The native accept/error/handle-installation critical sequence is unchanged. The new partial/facade is a separate source file. All29 other copied source/project dependencies, including sender, producer, process clock owner, libc binding and main project, remain byte-identical. No new native import or project/unsafe policy is introduced. Historical frozen artifacts and target are not rewritten.

Independent before-source/before-tests and current-source/before-tests snapshots run in Debug and Release: SocketStartup7/2189, TransportBuffer11/200380, SetupPayload11/79851, SetupSend8/147, SetupClock7/186, AcceptorStartup9/1338 and AcceptCandidate9/810. Their isolated binding modes retain the same results. Source verification covers28 instruction spans, five complete function hashes, one original caller block, eleven calls and the mode0 jump-table entry, rejecting four corrupt evidence categories. All **15 compiled mutants** fail executable assertions, including guessed/wrong mode capture, altered mode admission, destructive or state-changing repeat admission, missing once-only guard, detached/ref output handling, fake success, omitted failure cleanup, success closure, wrong lock and a replacement per-connection producer. Compilation errors and timeouts do not count.

The clean main build passes zero warnings/errors from `81a288a6bb7af6432bc393a9adc8ed365c3fcbd9` (266 own inputs, 164 main Compile items), plus the two reviewed source overlays. It verifies all four isolated directories remain excluded from main compilation, the four dependency DLLs exist and main unsafe=false. It never starts Program or copies original binary/world assets.

## Reproduction

Use a fresh writable acceptance copy. Source the existing shared official SDK environment and set DOTNET_GCHeapHardLimit=0x20000000, DOTNET_PROCESSOR_COUNT=2, GS_ELF and GS_ELF_READER. Run `bash tests/GsFoundation.CandidateMode0Setup/run-tests.sh`; builds stay serial with -m:1 and UseSharedCompilation=false using existing package caches.

For a fresh latest-main build run `python3 -B tests/GsFoundation.CandidateMode0Setup/verify_clean_server.py --target <read-only target>`. The clean-server directory for that commit must be new.
