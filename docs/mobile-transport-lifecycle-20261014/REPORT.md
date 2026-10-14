# Binary writer failure after map retirement

2026-10-14. One transport correctness fix, independent of unknown original GS correction policy. No server movement rules, owner47/48/49 producers, path acknowledgment, wire fields, default launcher, or prediction rule are changed.

## Confirmed defect and reproducer

Before this patch, `GameConnection.SendPacketCoreAsync` catches IOException/SocketException/OperationCanceledException/ObjectDisposedException but closes the connection only when BOTH connection and map-scope tokens remain uncancelled. That is correct for normal cancellation while waiting for the writer. It is incorrect once frame writing begins: the write deliberately uses only the connection token, so a subsequent map retirement cannot make a write failure harmless.

The baseline production file SHA256 is `c88e00bec4afc3b404c2fddb4c1e7de7196a1542661b457402b72c2533649025`. A deterministic test used the unchanged baseline and real loopback TCP:

1. The instrumented NetworkStream writes the first two bytes of an encoded47 frame to the real socket, then waits.
2. The test retires the map scope, then explicitly injects an IOException (and, separately, an unexpected OperationCanceledException) from the already-started write.
3. The original method swallows each failure, leaves Connected true and publishes no disconnect notice.
4. A following complete frame is actually written to that same TCP stream after the incomplete prefix. The test reads and verifies those exact bytes, demonstrating broken framing under the injected fault.

This is deterministic fault injection, not a claim that a kernel socket error was induced or that this race happens in every disconnect. The test-only stream is installed by reflection against .NET8's TcpClient NetworkStream field; it fails explicitly if that runtime implementation detail changes. No public/internal test hook, mutable writer override, or extra production interface was introduced.

The baseline run reports REPRODUCED with6 checks. The companion non-failing started-write case completes the entire frame after scope cancellation, establishing the intended distinction.

## Additional pre-publication race found and reproduced

Independent review rejected the first candidate (`f5106a7ab4cd28d5208e0d45775778365a922ac366e21279f9545b8d6e928ea1`): its inner finally released `_sendLock` before the outer catch called CloseGeneration. A writer already queued on the shared semaphore could acquire it and emit another frame before the failing connection was retired. The same release-before-close ordering existed in JSON and path writers.

A separate deterministic regression reproduces this rejected candidate across eight cross-type combinations of binary/JSON/path first writer and queued next writer. Path→path is already ordered by its path tail and is excluded from the semaphore-pair matrix. The test uses a test-only controlled ValueTask to execute the fault continuation synchronously on one dedicated thread. It deliberately holds the existing lifecycle monitor, waits until that exact continuation blocks at connection closure, and inspects the previously captured real SemaphoreSlim waiter Task. In the rejected candidate the waiter has already been granted, and the test verifies actual next-frame bytes on TCP before allowing closure. All eight combinations reproduced (40 checks). This is a checked waiter-grant invariant and explicit synchronization, not a claim based solely on sleeping and observing no bytes.

## Final fix

All three shared writer paths (JSON, binary, path) now retain the writer semaphore through their exception handler. Their outer finally releases it only after generation-guarded connection retirement has completed. A queued writer cannot start on the failed connection between a partial-frame failure and closure. Captured connection cancellation and generation checks still isolate reconnects; there is no retry/replay or changed message schema.

Binary writes additionally retain the `writeStarted` distinction: normal scope-caused OperationCanceledException before writing is a skipped queued frame. An I/O failure, or unexpected cancellation after writing started, closes the captured connection even if the map scope has retired. Started frames continue using only connection cancellation; ordinary map retirement does not truncate healthy writes. Already-transmitted bytes cannot be recalled.

Final production SHA256: `62b8e7d0e2c608065de94b292644926c5ed22cbfc70e7250ceeaf3777748cc71`. The rejected f510 candidate is not the final deliverable.

## Final tests and evidence

`tests/MobileTransportLifecycle` passed72 checks in BOTH Debug and Release:

- Retired-scope IOException/unexpected write OCE after a real TCP prefix close the connection.
- Eight prequeued binary/JSON/path combinations retain the writer grant until close, with no later frame bytes after the failed prefix.
- Scope cancellation while waiting skips only the queued frame and keeps the connection usable.
- Healthy in-flight frames finish despite map retirement.
- Delayed old-generation failures and queued bytes do not affect a replacement connection.
- Small real TCP fragmentation/coalescing/maximum-frame and partial-EOF smoke cases.
- Synthetic protocol peer over real TCP: queued unsent47 cancelled before leave; same-Hero reselect has a fresh predictor; stale completion is inert; movement tail still sends; EOF Pump retires active scope.

The existing `MobileBootstrapGodotControl` suite passed72 checks in BOTH Debug and Release against the FINAL transport. `TEST_EVIDENCE.json` includes exact build/run commands, executed DLL SHA256, complete direct networking/shared/test compile-input pins, project/config inputs and log hashes. Shared SDK8.0.425/runtime8.0.31 dependencies are pinned. SDK-generated obj sources are distinguished from direct repository inputs.

The earlier six-check original-code reproduction and the40-check rejected-candidate reproduction are diagnostic baseline results, not final-code passes. No production Host, renderer, original GS or correction producer is claimed by this test batch. Broader independent framing-prefix coverage is recorded separately.

Default test command: `dotnet run --project tests/MobileTransportLifecycle/MobileTransportLifecycle.csproj -c Debug` (or Release). `--expect-vulnerable` is for the original c88 baseline; `--expect-release-race` is for rejected f510. These diagnostic flags deliberately fail on the final implementation.

## Read-only lifecycle conclusions

The existing shared FrameCodec uses exact header/body reads, so TCP read boundaries are not packet boundaries. Incoming publication and close notices are generation-guarded under the lifecycle gate; reconnect clears the old queue. The facade's main-thread Pump and per-scope cancellation prevent normal retired movement from entering the next selection. The new actual TCP tests support those bounded cases; they do not claim stock untagged packets encode a path generation or recover missing server correction rules.
