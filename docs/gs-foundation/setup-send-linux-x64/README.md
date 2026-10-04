# Actual mode0 setup send on own Linux loopback peers

This slice composes the existing real KG_Buffer producer with its actual in-place header, the source complete-send loop, and temporary-buffer Release. Four own loopback peers received complete 44-byte envelopes in each normal test run. Two further real calls observed shutdown/reset send failures while preserving the already committed output states and releasing the actual buffer. This implements a bounded setup/send operation; it does not start the reconstructed server or complete original accept/Async initialization.

## Public operation and scope

`Recovered_LinuxMode0SetupSender.Recovered_SetupMode0(socket, producer, ref outputs)` accepts an existing IPv4 TCP connection whose local and remote endpoint addresses are in 127/8. Endpoint checks establish loopback, not peer ownership. The caller must own both sides of the test/integration connection and hold exclusive sending/lifetime responsibility for the supplied socket. This feature opens no listener and performs no connect itself.

The current supported native profile is deliberately strict: Linux x64 little-endian, the inspected existing Debian glibc 2.41-12+deb13u4 at `/lib/x86_64-linux-gnu/libc.so.6`, SHA-256 `9792e3cbb541c8f44c7acf5f14f4022ea62998ecc787d326bed4d8b6547dfd92`. A library update fails the profile check explicitly; this is not a claim of support for every glibc version. No library is downloaded, copied into the repository or selected from caller/project paths.

The supplied producer retains its explicit first-use epoch-seconds scalar and isolated serialized state. Its two generated values are committed through `ref outputs` before writing the header and sending. The output pair is preserved after later failures. NEW managed precondition/allocation exceptions propagate after cleanup; they are not mislabeled as original malloc or OS errors. Native send timeout/error produces setup result 0. Only complete sending of the positive 44-byte range produces setup result 1. That result is not authentication, decoding, Async initialization or ServerReady authority.

## Real buffer and synchronous ownership

The production path performs:

1. Platform/libc binding, endpoint and actual self-SIGPIPE precondition checks
2. Producer lock, actual existing Produce, then state-output commit
3. Actual header write to the same KG_Buffer backing at `[6,8)`, leaving its 42-byte payload and both size fields unchanged
4. Allocator lock and internal synchronous readonly borrow of backing `[6,50)`
5. SafeSocketHandle retain and a synchronous `fixed` span over that same backing
6. Actual libc poll/send loop
7. End `fixed`, release SafeHandle reference, end allocator borrow, Release the real temporary payload, then exit producer lock

No second wire buffer or extra KG_Buffer reference is created. The two sealed internal lease classes share disposal state across aliases, record their creating thread and verify live/thread state before returning a span. Wrong-thread disposal refuses before changing owner state; duplicate disposal by the creating thread is idempotent. Span/native pointer access is internal and limited to the synchronous call; no public pointer, borrow or arbitrary success callback exists.

NEW active-borrow guards close Monitor's same-thread reentrancy loophole. While borrowed, allocator writers/header/Release/Dispose reject before mutation. Producer Produce/nested borrowing/Release/Dispose also reject before mutation. The allocator's NEW borrow count is bounded by its existing configured buffer-count budget. The normal producer scope is non-reentrant and holds one borrow. Guards decrement before ordinary cleanup so they do not prevent their own temporary Release. With active count zero, prior behavior is preserved and checked by the exact old suites.

The producer owns the reference privately throughout. A NEW failure while constructing either lease releases already acquired resources and keeps any committed state pair/RNG prefix. No time/state rollback is invented. The caller continues to own the socket on both success and failure; this wrapper never closes or transfers it.

## Native binding, signals and loop semantics

The Linux project validates the actual library's full hash and ELF64/x86-64 identity, loads its fixed system absolute path, checks `poll` and `send` exports, and installs an assembly resolver returning that same held handle only for `libc.so.6`. Other names return zero to retain normal resolution. An existing assembly resolver is never replaced: the conflict fails before Produce and the newly added native handle reference is freed. Other initialization failures do the same. A successful handle is intentionally held for the lifetime of this module assembly/process so cached P/Invoke addresses cannot outlive it. The supported host uses one normal module assembly instance and no concurrent replacement of the system library.

The ABI is isolated in `GsFoundation.SetupSend.LinuxX64`: pollfd has int32 descriptor at 0, int16 events at 4 and int16 revents at 6, total size 8. nfds_t/size_t use nuint and ssize_t uses nint. Both Cdecl imports use SetLastError, with errno read immediately after a negative result. Runtime layout checks and the local declaration hashes are recorded in `linux-abi.json`.

Before Produce, the actual executing .NET process reads `/proc/self/status` and requires the SIGPIPE bit `0x1000` in `SigIgn`. Missing, malformed, ambiguous or unignored state refuses the operation. Neither `SigBlk` nor `SigCgt` suffices. CoreCLR 8.0.31 initializes ignored SIGPIPE, but that source fact does not replace this process observation. It is a snapshot, so absence of concurrent signal-disposition writers remains a host precondition. The feature never calls signal/sigaction, changes masks or adds MSG_NOSIGNAL. Source send flags remain zero. The original GS process's signal policy has not been inferred.

For source `0x4a7188` and the sending branch of `0x4a7244`, each iteration polls one descriptor with events 4 and timeout 1 millisecond. Positive poll result proceeds without filtering revents. Poll timeout returns helper 0; negative poll/send retries only errno 4/EINTR. EAGAIN=11 and other errors fail. A zero send fails; positive partial progress advances the actual pointer and returns to poll. Only all 44 bytes exhausted returns helper 1. Other failures return -1, which setup maps to 0. No aggregate deadline or cancellation behavior is added: repeated interruptions or blocking send can exceed one millisecond.

Public Socket.Poll/Send would hide/filter several of these boundaries, so they are not used for this sender. The actual network tests create fresh **blocking** loopback fixtures. They do not reuse the earlier nonblocking listener's .NET accepted sockets or claim original `accept` ownership transitions.

## Exact shared and build scope

Complete before files and hashes are retained in `before/` and `baseline.json`; `exact-delta.json` reversibly reconstructs three changed existing files:

- `server/GS/TransportBuffer/Recovered_KgBufferAllocator.cs`
- `server/GS/SetupPayload/Recovered_Mode0SetupProducer.cs`
- `server/Jianxia2.Server.csproj`

All other delivered implementation/test/evidence files are new. Seven copied build/test dependencies stay byte-identical to the headroom baseline `66fc3f1de84e67dead5bafaf60b976b749460d54`. Old manifests, old acceptance source and earlier frozen directories are not re-signed or modified.

The main project now excludes `GS/TransportBuffer/**/*.cs`, `GS/SetupPayload/**/*.cs` and `GS/SetupSendLinuxX64/**/*.cs` from its recursive Compile list, and references the Linux project. Transitive references provide the other two components. The main project keeps unsafe disabled; unsafe native code and its resolver belong to the separate Linux assembly. Existing shared-project and data-copy items remain intact. This is build componentization, not a server-startup claim.

## Validation and its limits

Independent before-source/before-test and current-source/before-test snapshots both pass Debug and Release with the exact prior counts: TransportBuffer 11 scenarios / 200,380 assertions and SetupPayload 11 / 79,851. The current sender runs from its own fresh source snapshot in both configurations: 8 scenarios / 147 assertions, eight actual own loopback pairs and six real setup calls per normal run. Four calls deliver 44 bytes; real shutdown and peer-reset calls fail with source outputs preserved. Captured native-pointer comparison proves the source address equals the actual owned array plus six while fixed; captured arrays are scrubbed after release. Actual syscall traces are recorded separately from models.

Each configuration additionally runs two isolated binding processes: real resolver conflict and an explicit NEW failure after actual libc loading. Each passes eight assertions, confirms no Produce/send and records the added handle reference's Free call. Successful binding resolves only once in the ordinary module instance and leaves unrelated names to default resolution.

The eleven scripted sequences cover EINTR, partial progress, timeout, EAGAIN, send zero and unusual positive-poll revents. They feed the same loop through an internal friend-only model path; the public entry always selects real libc. **They are not evidence that those rare OS events occurred.** Five NEW injected failures are separately counted. Cross-thread reacquisition verifies cleanup after all three lease-publication faults and the post-SafeHandle fault. Tests also cover wrong-thread/duplicate leases, same-thread write/disposal refusal, the configured one-borrow capacity boundary and continued generator state across connections. They do not claim tests of every possible nested allocator-borrow schedule or concurrent socket/signal mutation.

All 18 compiled own-code mutants are killed by executable tests. The wrong-hash and missing-export variants explicitly test rejection of changed module expectations; they do not alter the system library. Identity/export observations use the pinned installed system file. No actual process signal disposition is changed merely to manufacture an unignored-SIGPIPE case; those refusals are covered by the parser and explicit NEW unavailable-observation injection.

Static source verification passes 21 instruction spans, five bounded function hashes, five direct calls and three imported-symbol bindings from the pinned GS ELF. Four installed system-header hashes and the library hash are checked. All source input is read as data; original GS, recovered vendor-native libraries, and Lua are never executed. Only our own managed code and the already installed operating-system libc perform the actual loopback operations.

A default clean committed-source server build passes zero warnings/errors without a CLI unsafe override. Its 149 main Compile items exclude all three directories, and the output contains all three transitive component DLLs. No historical Program is started. No world database, binary archive or assets are copied into that clean build fixture or this payload.

## Reproduction and remaining dependencies

Source the official .NET tool environment. Set `GS_ELF` to the authorized pinned source ELF, and in isolated staging set `GS_ELF_READER` to the existing SHA-pinned `tools/gs_network/verify_elf.py`. Run `bash tests/GsFoundation.SetupSend.LinuxX64/run-tests.sh`. Validation scripts write new result files, so use an independent copy when verifying a frozen payload.

The optional clean build check is `python3 -B tests/GsFoundation.SetupSend.LinuxX64/verify_clean_server.py --target <repository>`. It materializes only committed own C#/project inputs plus source-lock metadata and the reviewed overlay, never executes the server, and requires a fresh empty runtime clean-server directory.

Actual first-use clock sampling and process-global generator composition remain separate: sampling must occur after the first successful buffer allocation, not at service startup. Original nonblocking listener acceptance, accepted-descriptor ownership, epoll registration, Async initialization, payload decoding and authentication remain open. Nothing in this slice treats successful loopback transmission as their completion or as universal client compatibility.
