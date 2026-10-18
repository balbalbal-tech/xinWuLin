# Optional isolated-route timing diagnostics

This is a NEW, local, read-only diagnostic adapter. Production recorder references remain null. There is no new CLI option, capability, wire field, sender, scheduler, sleep, position correction, or core/GS change. Its purpose is to measure a future isolated route; it does not retroactively prove the historical 218 callbacks or explain their timing.

## Explicit test-only enablement

On the Host, call the internal `EnableMobilePathTimingForTest()` before any connection. It requires the existing `GodotSingleHeroRepeatedAdmission`, initial map 25 and enabled `MultiCornerPath`. Other audiences, repeated enablement and enablement after connections are refused. The two-map mixed-peer profile is not a diagnostic test target in this batch.

On the corresponding test client, after the ordinary repeated-path state exists and before its first route, call the internal `client.RepeatedPath.EnableTimingDiagnosticsForTest()`. It returns the local recorder for bounded summary inspection. It requires that state's existing multicorner mode and cannot be enabled after start or retirement. The local path object has no audience/map authority; the test pairs it with the restricted Host above. Both adapters construct their own recorder using `Stopwatch.Frequency` and stamp with `Stopwatch.GetTimestamp()`.

`CaptureMobilePathTimingForTest()` returns the current or last server summary under the existing Host gate. Neither side writes logs automatically. No application caller currently enables these internal test methods.

## Exact observation boundaries

1. A 47 starts a Host summary only after the original FIFO enqueue succeeds, with the actual pre-enqueue metric origin, target, idle state and empty-queue observation. This stamp is acceptance, not socket receipt.
2. The real command-2 establishment callback supplies its original snapshot and the start timestamp. The existing remote-notification callback is retained.
3. After a successful `ContinueMetric` return, a changed `LastAcceptedFrame` counts one actual metric walk callback. A numerical frame gap never becomes multiple steps. First/last frame IDs and the actual before/after relationship are retained; inconsistent observations close only the diagnostic trace.
4. A validated 49 is stamped at the Host receive-queue handler immediately before the unchanged stop enqueue. This is **queue consumption**, not socket arrival, successful enqueue, or application.
5. The real command-1 callback supplies the applied-stop snapshot. Only a matching held scope, started route, prior consumed 49, unchanged last accepted frame and last observed position complete the trace. No 49 coordinate becomes authority.

The server summary retains monotonic timestamps/frequency, actual callback count, origin/target, actual last position, straight endpoint distance, and the remaining length along the actual waypoint suffix before stop clears it. A consumed 49 with no command-1 callback does not claim application.

Client observations are the existing local 47 append/start, actual `Advance` caller delta and local 49 append/completion boundary. Raw delta and the sum of `min(delta,0.125)` budgets remain separate. The latter is not exact consumed movement time because the final frame can have unused budget. Explicit stop and local endpoint completion are distinct outcomes. The predictor receives the original delta unchanged.

`Stopwatch` is a diagnostic monotonic clock, separate from the source-loop wall/CPU inputs and any controlled `TimeProvider`. Compare each process's local intervals; do not subtract Host and client timestamp origins on separate machines. No new wire correlation ID is introduced.

## Boundedness and lifecycle

Each recorder retains one active immutable summary and one latest completed summary, with no event history, account names, credentials or actor IDs. An opaque scope/operation reference is never serialized. The Host holds at most one diagnostic selection reference; a summary read or next candidate route retires it if the selection is no longer the live authoritative peer scope. The existing authority checks prevent callbacks from a retired selection being observed. Client death/retirement explicitly retires its active trace.

Overlapping accepted routes are `overlap_not_decomposable`, not attributed to a newer route. After that, a new Host trace requires a genuinely idle metric and empty FIFO. Old scope/operation observations are ignored. Invalid/backwards observations close the recorder without changing movement admission or throwing from its input-validation methods. Default null paths do not sample Stopwatch or enumerate waypoint lengths.

## Source boundary and verification

This observes the existing NEW metric/predictor implementation. Original server 54 proof validation or reconciliation remains unknown and is not enabled. The previously measured endpoint difference of 0.252752576 m, exactly reproduced by 218 fixed 4/18 m arithmetic steps, remains a numerical result rather than a measured callback count or network delay.

The independent `tests/MobilePathTimingDiagnostics` links the exact production recorder and supplies deterministic vectors for callback counts, timestamp order, remaining distance, raw/capped delta, duplicates, stale identity, overlap and retirement. It does not start a Host or exercise networking. The actual Host and client hooks additionally require a compilation of the existing `tests/MobileMultiCornerPath` project, which includes Host dependencies and real Networking sources; do not run its TCP executable for this batch.

Validation on 2026-10-18: the recorder project built with 0 warnings and 0 errors; all 31 supplied-observation checks exited naturally with code 0. The existing `MobileMultiCornerPath` project then built its actual Host and Networking sources with 0 warnings and 0 errors. All 1,100 evaluated project/source/resource/configuration inputs were rehashed unchanged after the run. Production and fixture source had no runtime revisions.

The optional live hooks were compiled but not exercised over TCP in this batch. No new TCP/Godot run or historical 218-callback timing claim is made. When the original control gate suppresses a command notification, a trace without its command-2 start becomes `invalid_observation`; that is incomplete evidence, not a verified zero-step route.
