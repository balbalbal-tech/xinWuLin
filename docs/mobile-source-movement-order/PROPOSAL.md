# Source-stamped movement ordering model (NEW)

This independent, synchronous model has no Host caller, socket, payload buffer, timer, CLI flag or client capability. The current Host writer remains unchanged. First validation: the three-project build completed with 0 warnings and 0 errors; the focused fixture completed 44 checks with exit 0. Code and fixture required no corrections. These tests use explicit observations, not a running native GS or live network.

## Proven producer association

The original `5AF3CC` consumer peeks and checks readiness, copies the actual queue head to C, pops it, copies C to D, and calls `5AE43E`. Only a successful dispatcher result copies C to S and reaches command notification. The dispatch jump table at `1387714` maps command 1 to `5B6276` (stop) and command 2 to `5B63E0` (walk). The non-player branch reaches `5AFB01 -> 64935A`; the player branch has an additional control-suppression gate. `64935A` produces PC byte `0x26`, broadcasts through `64844A -> 6D1478`, and uses the callback installed as `485DF4 -> 49B88E -> 4A6906` to append to a recipient buffer. These PC bytes are evidence of the producer route, not mobile packet IDs.

The rebuilt successful queue consumer calls `CaptureEstablishedEvent` after the successful C-to-S copy and notification suppression decision. Its actual held-root callback reaches `ContinueHeartbeat`, then the ordinary/wander publishers construct mobile 215 or 217 using the current metric snapshot. This establishes a narrow eligible route; neither a wire opcode nor a shared publisher proves that route.

In particular, `StopPracticeChase` directly applies a NEW live stop and constructs a `WalkNotice` outside the successful queued-command callback. It currently reaches the same wander publisher. That 217 must remain an immediate control entry, with an ordering barrier against previously buffered movement. Other command producers, player movement, 82/83 and unrelated control messages are not declared source-buffer eligible by this work.

## Observation and ordering contract

- A provenance observation requires a positive accepted frame, actual UID and exact creation object, command 1 or 2, a popped head, successful dispatch, committed successful copy and permitted notification. The future trusted callback must provide those actual facts. This managed factory validates observations; it is not a cryptographic or external-input trust boundary.
- Admission cross-checks the mobile opcode, actual UID and reference-identical creation against that provenance. Unproven traffic enters only the immediate lane.
- Entries share one FIFO. A source entry waits for an observed original drain opportunity. An immediate entry releases the whole preceding prefix and itself, while later source entries remain held. Thus an old 215 cannot overtake the immediate Chase 217. There is no latest-position replacement or coalescing.
- Main-tail and outer-return decisions reuse `Recovered_DrainOpportunities`. Normal accepted rounds alternate their opportunities; this is not a blanket odd-frame throttle. Rejected/exceptional outer turns do not flip the source toggle. This model has no wall-clock fallback.
- Exact scope, selection, ticket and session authority is rechecked by a synchronous callback at write start. Retired queued entries are discarded. A future real writer must perform that observation and start the write inside its existing send/ticket gates, then await outside them. The model itself is single-consumer and supplies no locking. Producers must enqueue synchronously under the same Host ownership gate; it does not detect a fabricated or deliberately delayed duplicate callback after a later control event.
- An active write cannot be overtaken or completed twice. Authority-observation exceptions close the model and rethrow. A send failure may already have transmitted an unknown prefix: the model closes, drops all queued suffix entries and never retries. It never rolls back accepted source actions. Closing cannot recall an active write; its reservation is released only on actual completion.
- All held, ready and active entries share a NEW strict limit of 64 total frames and 1 MiB. Capacity overflow closes rather than allocating an extra holding queue. This is conservatively stricter than the existing 64-slot channel, whose active read has left its slot. It does not expand either limit.

## Original behavior and deliberate differences

The original all-recipient drain wrapper ignores individual false results and returns success after visiting its sockets. A failed drain/reset can preserve source buffer contents; the original branch does not establish this model's connection termination policy. The NEW mobile policy is fail-closed on unknown/failed writes to avoid replaying a possibly sent prefix. It is not described as original GS per-connection recovery.

No native send, OS delivery, current writer integration, multi-peer throughput, full visibility cycle or visual result is claimed. A provenance test double proves only the managed admission/order boundaries. Full original network flush behavior is not restored by this model.

## Narrow integration proposal, after this model is validated

Use a default-off, server-only profile. Mint provenance only within the actual held-root successful-command callback, pass it to the two existing ordinary/wander publishers, and retain every existing envelope's scope/selection/ticket/session fields. The explicit NEW Chase-stop path supplies no provenance. Keep one peer writer, unified capacity accounting, and per-envelope write-start fences. Immediate control/82/83 entries become prefix barriers rather than eligible source traffic. Invoke only known main/outer drain opportunities; do not guess them from elapsed milliseconds or mobile opcodes. Reconnection creates a new ordering owner and cannot replay old bytes. A later integration must independently test this exact route and cancellation/backpressure without changing source actions or the default writer.
