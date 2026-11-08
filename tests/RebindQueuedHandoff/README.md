> Current ReadMovement extension and approved fresh-root reuse: docs/qa/task-queued-movement-read/README.md.

> Historical Ready-only baseline: commit 67299a885. The current fixture also tests explicit read-only InspectTasks; see docs/qa/task-queued-inspect/README.md. No mutation or Main/Host wiring is exposed.

# Authenticated lobby to one GameConnection: Ready-only phase

## API and authority

NewRebindTaskTlsLobbyClient.BeginQueuedUnifiedAsync is an alternative to JoinUnifiedAsync, not an additional reader attached beside it. It reuses the existing authenticated/encrypted client TLS stream, actual explicit task intent, Directory Authenticate/List and Select exchange. The reference-exact issued listing/row and returned directory/revision/character are checked before a private selection witness is stored. A QueuedUnifiedHandoff can consume that witness only once; constructing it earlier or replaying it is refused. Identity strings are expected configuration, not caller-created authentication proof.

Under the lobby's existing serial gate, after its last response has been read, the lobby permanently becomes handed-off. The new owner's private GameConnection.AttachOwnedStream then starts the sole read loop on that SAME stream. AttachOwnedStream itself remains an unauthenticated seam; authentication comes from the privately issued lobby witness and preserved TLS object, not the seam. A shared unified reader claim excludes the old direct unified receiver, while GameConnection's own stream claim excludes another GameConnection. Lobby disposal or a later attempted lobby read/select cannot close or use the transferred receiver. Constructor/Join failure retires the transferred stream and never rolls ownership back.

The new owner sends the original Join through SendPacketForGenerationAsync and observes the actual write outcome. SocketWriteCompleted is not Ready. The caller must Pump the existing ConnectionReceiveDispatcher; no new stream reader or independent queue consumer exists. Received packets require actual GameConnection generation provenance. The first reply must be the expected task Ready, the second the expected movement Ready; versions/modes/identities/request0, selected character and common committed root/revision must match. Reordered/duplicate/foreign replies retire the owner without retries.

ReadySnapshot is a reference-exact observation, NOT a task/movement/equipment capability. It contains the initial selected map/epoch/root, not an authorization to change them. This slice deliberately has NO action API, Main handler, production Host registration, launcher change, credential setup, profile change or cross-map support. A future action layer must retain and correlate both protocol nonces, request sequences, movement worldRevision and all original map/epoch/root fences; it cannot substitute this simplified snapshot for those contracts.

## Cancellation and lifecycle

For this NEW API, the supplied stop token covers the handshake AND resulting owner lifetime. The15-second timer covers only the handshake and stops when Ready is admitted; explicit token cancellation remains linked and invalidates the owner even after Ready. This differs from the older direct OpenAsync per-call cancellation lifetime. active() retirement also makes IsCurrent false and Pump retires the connection. Disposing the new owner closes its own GameConnection; disposing the already-transferred lobby does not. Old actual Ready frames buffered before Dispose/cancellation/owner retirement cannot later establish authority.

## Actual TLS tests

This component derives the already verified RebindUnifiedPresentation source preparation and uses real pinned-certificate loopback TLS, real authenticated directory selection and actual RebindUnifiedFrameRoute for every case. No fake authenticated witness is supplied. Fault cases deliberately corrupt/replay real server Ready frames after authentication and are labelled test-only; they do not claim natural network corruption.

Coverage includes copied listing/row local refusal; unissued/replayed handoff refusal; exact dual Ready; copied snapshot refusal; single Join; old direct receiver/second GameConnection exclusion; handed-off lobby disposal/read/select; actual queued old-generation frames at retirement; pending cancellation and active-owner retirement; post-Ready lifetime cancellation and active retirement; task identity, root, character, order and replay failures. Join must not restore saved task bindings or grant rewards. Timeout code is present, but the15-second expiration itself is not dynamically tested here.

Prepare a fresh SMALL component stage using python3 tests/RebindQueuedHandoff/prepare.py <fresh-stage>. It compiles the same actual business closure plus GameConnection, graceful-close support and existing generation helpers; it does not copy assets or compile full Client. Use the existing shared recovery-2350/runtime.lock and unchanged tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 around bash tests/RebindQueuedHandoff/run.sh <stage>. Keep at least2GiB free; preparation retains the existing2GiB+256MiB reserve. No resource limit or wrapper is relaxed.
