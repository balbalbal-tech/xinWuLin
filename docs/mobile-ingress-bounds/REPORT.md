# Mobile ingress bounds and source FIFO review

2026-10-15. Read-only review of the enabled Host47/49 path. No production changes, new limit, timer, pressure test, SDK run or fresh runtime-pass claim.

## Finding

No concrete single-peer refill/starvation defect was found in the current receive drain. Although DrainMobileReceivePhase uses while rather than a numerical budget, production already imposes a finite batch through actual ownership and locking:

1. AcceptLoop admits at most16 peers under the Host gate.
2. Each peer has one Run reader. It awaits DispatchMobileAtOuterPhaseAsync before reading its next FrameCodec packet.
3. Dispatch appends exactly one MobileReceiveItem under the same Host gate, then awaits its completion. There is no second concurrent reader for that peer.
4. The mobile timer and PollMobileBootstrapOnce hold that gate across the entire PollMobileBootstrapCore call, including drain and subsequent Core.Breathe.
5. Drain removes each item before dispatch. Its completion uses RunContinuationsAsynchronously. Even if the reader resumes immediately elsewhere, its next append must acquire the still-held Host gate.
6. Consequently the pending list cannot be replenished by live socket readers during this drain. A normal production invocation dispatches at most the initial pending batch: one item per peer, at most16. The same sender cannot keep this while loop running by continuously sending47/49. Other peers already queued in this batch are processed before Core runs. The claim is bounded drain progression, not a hard wall-clock SLA or a formal OS scheduler fairness guarantee.

Receive happens before recovery, save and accepted-frame gates. A rejected Core-frame poll can process another packet, so one-per-outer-poll must not be described as one-per-accepted-game-frame. The existing60/second per-peer limiter is independent NEW Host policy. This review neither alters it nor calls it native behavior.

## Source receive stage is not the managed policy

Existing pinned GS research establishes outer4536e0 -> client service48645e ->486894 -> state3/674fc0 -> PlayerPool4d4f3c ->64863a ->663a7a. It precedes Core gating. WorldSet6e8744 -> world6dced2 instead drains world-internal messages, and cannot serve as a socket ingress budget.

Native client ingress drains event/stream buffers. It captures selected-link+54 before dispatch; captured<=30 can allow another receive, but opcode0x26/byte1==0 skips the increment and a separate outer453def resets the counter. Event polling can repeat. This is not a proved30 packets per frame or30 global budget. The current one-pending-packet managed adapter is an explicit NEW backpressure policy, not exact reproduction of native stream batching. No new guessed fairness limit is justified by this source.

## Actual movement capacity and failed reservation

The real authority-owned Recovered_RawNpcCommandQueue has five24-byte slots. Recovered_StoreRaw checks full before any cursor/version/slot write, then stores at(head+count)%5, increments count and mutation version. Its knownness metadata and atomic complete-value storage are declared managed adaptations of native reserve-then-write.

QueueMetric calls the raw queue, with typed metadata keyed to that exact store/version. A full result returns metric_fifo_full before adding metadata/token or executing the successful queued suffix. Registry marks only that affected repeated runtime frozen on refusal. The Host's RefuseMetricInput retires the affected selection and closes that peer. It does not set the global unpublished-recovery latch and does not turn fullness into global heartbeat failure. At most-five pending raw commands is distinct from the at-most-one pending transport item per peer.

The retained native5aca52 listing calls allocator5daa0c at5acc2b; a null reservation branches directly to5accdb, skipping the six-word writes and the successful suffix. The original protocol caller does not establish a refusal correction. Current close-on-refusal is the previously documented NEW safety choice; it is not original silent failure, and changing it requires a different live client rejection contract. This audit found no capacity off-by-one or Host-global freeze caused by normal FIFO-full return.

## Scope and decision

The existing40-check actual MobileReceivePhase suite already covers pre-poll pending, rejected-frame processing, cancellation, per-reader failure, travel and shutdown. This review reuses that evidence without claiming a rerun or extending it into a flood benchmark. Successful source suffix and newer guard checks belong to their separate queue/skill batches. No slot, callback or predicate is invented to force alignment.

Keep the present scheduling and refusal behavior. There is no demonstrated Host timing/binding defect warranting a patch from this review. The native socket event constructor/framing and selective link counter remain a separate unimplemented fidelity boundary, not an excuse to replace the current bounded adapter with a guessed limit.
