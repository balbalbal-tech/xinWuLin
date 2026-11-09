# Queued unified owner: explicit task inspection only

This second local slice extends the authenticated one-owner handoff in commit 67299a885. It is not Main/Host wiring and exposes no movement, task acceptance, restoration, contact, submission or reward action. Publication remains frozen for this commit and every descendant until the separate repository/data-sharing approval is resolved.

## Actual protocol context and dispatch

The owner retains the complete decoded task Ready and movement Ready privately, including both nonces and the movement state with character, connection, map, epoch, world revision and root. It does not reconstruct authority from the display-facing ReadySnapshot. Only InspectTasksAsync is exposed. Its reference-exact current observation, same receive generation and single pending slot are required; copied/stale observations, a busy slot and an already-cancelled token are rejected locally without a frame or sequence increment.

Requests use the retained task identity/nonce and a monotonic shared sequence through GameConnection.SendPacketForGenerationAsync. There remains exactly one GameConnection read loop and one Pump/ConnectionReceiveDispatcher path. Response canonical decoding enforces version/mode/shape: NewRebindGuideProtocol.DecodeReply calls EncodeReply for exact byte comparison, and EncodeReply rejects any Version other than 7 or Mode other than NEW-rebind-guide1267-1269-explicit-restore-v7. Ready admission verifies the same constants. Preserve this invariant if refactoring the decoder; dispatch additionally correlates task identity, nonce, request id, opcode, allowed outcome and root. Ready, wrong-channel, duplicate, unknown-outcome or otherwise unmatched replies retire the owner. Cancellation, actual request timeout, Dispose, active-owner retirement and generation loss likewise retire pending authority, without reconnect or retry.

A successful Inspect returns TaskState at the requested root. The actual service rejects a stale root and can legitimately report a newer committed root in Rejected. The client accepts this correlated monotonic update but never a revision regression or a different hash at the same revision. Rejected does not trigger an automatic retry. The caller must explicitly Inspect again using the newly issued observation. Every valid response advances the observation sequence, including unchanged-root reads, so an older observation is not reusable. Task rows are copied into a read-only collection; they are display facts, not mutation capabilities.

## Scope of read-only behavior

NewRebindGuideContactService.InspectTasks validates the request and reads the committed task projection. It does not restore owner bindings or grant rewards. The existing unified server route calls mobile.Stop before ANY task request, including Inspect. Thus this API is not a promise of no motion effects in a future combined client. This queued owner currently has no movement API and establishes no path, so the fixture has no active path to stop. Future movement integration must preserve the retained movement nonce/worldRevision and all scope fences, rather than treating inspection results as a movement resynchronization.

The external-change case deliberately performs a real server-side explicit level upgrade before Inspect. It verifies a genuine Rejected with the new root, then a separate explicit successful Inspect. That setup mutation is not caused by Inspect. Every Inspect case compares actual persisted root bytes immediately before and after the request; no automatic Restore or payout is introduced.

## Reproducibility and limits

Uses the existing tests/RebindQueuedHandoff component closure and pinned loopback TLS directory authentication/selection, followed by the real unified server route. Fault tests modify real outgoing replies after authentication; they do not claim naturally occurring network faults. Deferred replies are actual GameConnection-queued packets. No synthetic authentication witness or extra stream reader is used. No full Client/Godot scene, ordinary launcher, production Host registration or external service is involved.

Prepare a fresh small stage using tests/RebindQueuedHandoff/prepare.py and run its existing run.sh under the same recovery-2350/runtime.lock and unchanged run_bounded.py limits: 120 seconds, 1024 MiB group, 768 MiB single process. Keep at least 2 GiB disk free. No assets or saves are copied into the stage. Authentication values are fixture-only, and ephemeral TLS key material is not exported. Logs contain PASS labels, not credential values or character data.

## Results

Final run: 222 checks across 21 real TLS cases, exit 0, 65.23 seconds, peak group 845328 KiB/process 655068 KiB, no guard trigger. The actual 15-second Inspect deadline, pending Dispose, pending active-owner retirement and pre-cancelled local refusal all passed. All 86 pinned DLLs and the compiled stage source hashes were verified. Final free disk was above 2 GiB (about 2.26 GiB); small stages were 32–36 MiB, not asset copies.

Initial 177-check run passed. The subsequent expanded run exited 134 at a fixture baseline assertion because the intentional server upgrade case preceded added cases sharing that saved test root. The upgrade case was moved to the end; no production behavior, limits or assertion was weakened. Both initial and failed-run logs are retained beside the final log. All staging source snapshots remain local and preserved.
