# Isolated repeated-client state candidate

2026-10-14. This overlay adds only `MobileRepeatedPathState.cs`, its standalone test project, and this document. The existing `MobileOnePathState`, facade, UI, default entry, server, stock codec, and accepted one-path profile are unchanged. No production wiring or authoritative repeated-movement completion is claimed. Author implementation pass has not invoked an SDK; compilation and test execution belong to the independent tester.

## Contract

- A ready instance owns one selected hero/connection/map scope and one constructing thread. Every public read/write verifies that thread. Marshal clicks, render callbacks, completion, and retirement onto it. There is no external callback or await inside a transition.
- Install speed4, drain57, synchronously append57 to that scope's single writer, then call `AcknowledgmentQueued`. No ordinary owner47/49 ACK is required. Invalid settings or a reused/retired instance are rejected. New selection requires a new instance even if hero and epoch happen to match.
- `TryWalk` returns an opaque reference token and installs a new operation. Replacement captures current predicted/displayed P/D for47 and changes direction immediately. It does not send49 for A. Invalid B preserves A. Tokens are local only, not wire sequence fields.
- `Advance(token, seconds)` rejects obsolete/cross-instance callbacks before changing pose or queuing output. Arrival captures current endpoint P/D, queues49(false), and clears operation/target/time synchronously before any later click. `RequestStop` does the same with the current midpath P/D. Neither waits for a server terminal.
- `TryComplete(token)` is a guarded optional callback entry. It cannot force early completion or supply arbitrary P/D. Arrival normally completes within `Advance`; later completions and cleanup attempts are harmless no-ops. First/Move/Last are deliberately not exposed as interleavable delegates. A future notification callback may execute only after the transition; it must never clear shared path fields independently.
- Zero-length path is a declared NEW scheduling choice: one transaction queues47 followed immediately by49 at current P/D and clears its operation. This preserves an observable start/stop order without a stuck inactive operation. The original path implementation would discover exhaustion in its movement update; the exact update timing is not reproduced.
- Packet snapshots are immutable from the consumer's perspective: `Packet` returns a cloned payload. Already-queued49 has no operation tag and survives subsequent replacement. Do not filter it based on `ActiveOperation`.
- `DrainActions` transfers an immutable FIFO batch once. On the same thread, append the complete batch to the one ordered facade writer before yielding. A blocked writer still receives49(A) before47(B); replacement must not cancel either. Drain is NOT delivery or server admission. There is no wire retransmission, proof of delivery, or writer implementation here.
- Each movement packet is preceded by a `FlushProof` action. This is an ordering requirement, NOT a packet54 implementation. The candidate generates no movement proof54 and has no proof collector. When proof is added, collect/freeze proof fragments at each original transition boundary and bind them to that barrier before allowing later movement. A delayed drain MUST NOT flush today's global fragment list ahead of an older packet or reconstruct old proof from current operation/P/D. Enabling proof without that adapter is unsupported.
- The local outbox has a NEW bound of256 actions. It raises `repeated_writer_backpressure` before a new replacement/stop changes state; `Advance` reserves completion room before any movement. Nothing is silently coalesced/dropped in a live scope. This bound is unrelated to server FIFO5 or admission; a caller must fail closed/retire on unrecoverable writer failure. Server queue refusal policy remains a separate integration requirement.
- `Retire` permanently clears readiness, navigation, speed settings, active token, target, time, and all not-yet-transferred actions. It preserves final pose only for harmless presentation inspection. It cannot recall transferred/in-flight bytes. The facade must retire its matching writer scope and await/order lifecycle before selecting another scope; operation cancellation must not replace scope retirement. Old tokens cannot affect a new instance. No claim is made that a local token identifies stale untagged wire packets.

## NEW domain and unresolved authority

The predictor uses one native-navigation-shaped clear segment, Y=0, coordinates0..100000, max path length256, keepDistance0, pathIndex0, exactly one target, fixed speed4 world units/sec,18 callbacks/sec, immediate turn, and exact endpoint. Per-advance elapsed time is clamped to1 second as in the prior narrow predictor. Native `ContainsSegment` is used; arbitrary multipoint routing, off-mesh links, manual movement, suspension, and source turn timing are not implemented. Test geometry is a synthetic native-shaped square, not proof of real scene identity. A future facade must use the pinned source navigation loader/provenance validation; merely setting `kind` does not authenticate geometry.

C2S49 reports prediction, never server authority. No method applies that position to server state. GS command admission/FIFO/backlog, near16 stopping, server/display drift, exceptional owner49/64 corrections, observer termination and scene lifecycle remain separate tests. This module has no owner terminal49/64 consumer: it is not permission to ignore genuine exceptional correction events in production. No original GS was run, loaded or emulated.

## Source evidence

Read from `/tmp/jianxia-mobile-movement-contract-20261014/source`:

- AutoWay.cs44–47: clear manual movement, copy displayed P/D, install replacement, send47.
- PathMoveComponent.cs138–158: direct field replacement;318–330: natural completion synchronous First/Move/Last;333–344: control stop invokes callbacks once while moving.
- HeroController.cs291–318: Move sends49(false); Last can clear shared path. This candidate collapses the transaction and never exposes that old cleanup against B.
- GameSession.cs1791–1827: proof flush before47/48/49.

Direction follows `DIRECT_REPLACE_REASSESSMENT.md` in the read-only repeated-movement study. The original stock47/49 codec is reused without changes.

## Independent test instructions

Stage this overlay over a neutral source root containing the existing shared projects AND `MobileMovementCodec.cs` from the frozen movement overlay. Do not change the frozen candidate. Run `tests/MobileRepeatedClient/MobileRepeatedClient.csproj` against the staged shared projects (SourceRoot can select the neutral root). The test project compiles this overlay's new source by a relative Compile include and does not compile or modify the one-path state.

Tests cover readiness, unchanged wire shapes, replace A→B, final49→next47, stop49→next47, opposite event order, zero-length, stale frame/completion/cleanup, duplicate stop, rejected replacement, cross-scope callbacks, retire, delayed writer transfer, immutable packet copies, wrong-thread rejection, proof barrier ordering, and local backpressure with no coalescing. These are state/unit ordering checks, not Godot UI, socket scheduling, source scene, server FIFO or original GS execution tests.
