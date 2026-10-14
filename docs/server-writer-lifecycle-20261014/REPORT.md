# Server writer termination retires its peer

## Confirmed lifecycle gap

`BusinessServer.Run` starts `Peer.WriteLoop` independently, then awaits socket input. It only observes the writer task after the read loop has ended. Previously, a failed write exited the sole writer without signaling `Peer.Close`. The reader and selected peer could therefore remain alive until incoming activity, output-capacity closure, another lifecycle event, or the five-minute read timeout. A writer failure itself must terminate this transport lifetime.

There is only one server writer loop per peer. Unlike the rejected client implementation, a failed server writer does not release a semaphore to another writer: the loop stops, so this audit does not claim later queued frames were written after its partial failure. The defect is the independently live reader/socket and delayed cleanup.

## Minimal fix

Wrap the whole writer loop in `try/finally` and signal the existing `Close()` on every exit. `Close` is an idempotent TaskCompletionSource signal. The existing `CloseLoop` owns cancellation, queue completion and socket shutdown. The original writer exception/cancellation status is retained for `Run` to observe; no exception is converted into success and no error notice or gameplay correction is added.

Normal server cancellation and completed output channels also retire the associated peer. Calling Close again during Run's existing cleanup is harmless. A pending read is interrupted by the connection cancellation/socket close, without requiring any new client input. Run's existing finally then invokes Unselect and removes the peer. The standalone test directly exercises the real private Peer and pending socket read; full Host selected-character cleanup is a separate integration assertion and is not claimed by that standalone test.

## Regression scope

`tests/ServerWriterLifecycle` uses the production private Peer by reflection, real loopback TCP, and a test-only NetworkStream that transmits a two-byte prefix before raising an explicitly injected exception. There is no new production test seam. It covers IOException, unexpected OperationCanceledException, ObjectDisposedException and unexpected non-I/O failure; original exception identity; no second queued write; cancellation of the waiting reader; exact prefix followed by remote EOF; repeated Close; clean channel completion; and normal cancellation.

`--expect-vulnerable` runs against the unchanged baseline and proves that after the writer task has already failed, the read task, Stop token and close task remain live. The fixture then explicitly closes the baseline peer for cleanup. This is controlled fault injection, not a claim of naturally induced kernel send failure.

No original GS executable is run. No wire layout, map-generation, recipient-authority, persistence or gameplay rule is changed.

## Results

Baseline Debug reproduced the gap with 34 checks. Fixed Debug and Release each passed 30 checks, and five additional Release runs passed. Both builds had zero warnings and errors. `TEST_EVIDENCE.json` records the exact source inputs, output DLLs, commands and logs.

A separate full Host test in `docs/MOBILE_MAP_EGRESS_TEST_EVIDENCE.json` also verified the cleanup chain: an already-ready receiver is retired after an injected outbound-writer failure without new client input. The unchanged server fails that check; this candidate passes the four failure-retirement assertions in Debug and Release, alongside 84 normal selection-fence assertions. That evidence also includes three further Release runs. This integration result is distinct from the standalone partial-write injection.
