# Source movement buffer: bounded opt-in Host adapter

`EnableSourceMovementBuffer` / `--mobile-source-movement-buffer true` defaults off. It requires `--mobile-source-loop true`, map25, and `new-mobile-ordinary-creature-walk-demo-v1`. No client capability or packet layout changes. Existing profiles keep their prior channel/writer path. This is not an enabled combat/remote-player combination.

## Recovered evidence and explicit limits

The already-restored [send-buffer evidence](../gs-send-buffer/SOURCE_PINS.json) and [command association](../mobile-source-movement-order/SOURCE_ASSOCIATION.json) identify successful queued command1/2 notification callbacks through 5AFB01 / 64935A / 64844A / 6D1478 / 485DF4 / 49B88E / 4A6906. PC0x26 and mobile215/217 are distinct protocol formats. Only the existing actual walk-demo success callback mints a typed observation with the accepted frame, UID, exact creation, command kind and already-established successful copy/notification facts. Natural arrival, Wander's synthesized notice, NEW Chase, path216 and face64 are not source-buffer admissions.

The recovered main-tail opportunity is 453E2B at odd accepted stored frames. The normal nonzero main return at 453264 owns one global alternating byte; the first outer return does not drain, the next does. A running Host has one `New_GlobalDrainClock`, even before a peer connects. Late peers consume its observations without resetting phase. Only a normal accepted tail return reaches the outer hook, outside the Host gate and before the existing yield0. Rejected, paused, exceptional and cancelled iterations do not fabricate an opportunity. Manual test polling is rejected in this profile, preserving the sole production scheduler. The existing source-loop positive managed frame domain remains; this adapter does not restore unsupported wraparound consumers.

## One writer, exact authority, shared limits

The existing bounded payload channel and socket writer remain the only payload queue and writer. The small order model stores metadata/reservations, not another copy of the payload. All enabled-profile packets reserve against the same 64-frame / 1MiB limits, including held source entries, ready entries and the active write. These are this project's limits, not claimed original GS allocation sizes.

Source entries wait for a genuine global drain observation. Every immediate packet and existing atomic ordered batch is a prefix barrier: the earlier source prefix is released before that immediate packet/group, and later source entries stay held. Therefore an immediate stop cannot be overtaken by an older held walk. Atomic batches still use the existing send-gate critical section and preflight their whole reservation. Byte encoding and individual packet order are unchanged.

The writer waits without holding either Host/send gate. On wake it retains the existing recovery, travel, selection, exact ticket, expiry and session checks at write start; stale bytes are dropped rather than rebound to a replacement owner. A socket write can fail after sending an unknown prefix. Such a failure closes the connection, discards the unsent suffix and never retries/replays either prefix or committed source action. Active reservations survive close until their actual completion. The original all-recipient wrapper's ignored per-connection false result is not reproduced: closing the current mobile connection is an explicit NEW fail-closed policy.

This is a managed queue-release adaptation of evidenced opportunities. It does not establish the original encrypted socket buffer, allocation/flush implementation, wall-clock batching, full GS AOI, or complete original network equivalence. The original packet byte layouts continue to come from the mobile codec.

## Validation scope

Actual local validation on 2026-10-18:
- Resource-free order/global-clock/SourceLoop hook fixture: 41 checks, natural exit0. Its six-project /21-input closure is byte-identical in the final tree; it was not rerun after unrelated predecessor updates.
- Final Host + actual Networking build: 0 warnings, 0 errors. Its 69-project /1095-input closure was locked before this run and checked unchanged afterward.
- Fresh default-off walk-demo, followed by fresh enabled walk-demo: 30 total actual TCP checks, natural exit0. Both deliver real82/215/queued217/immediate64 in order, preserve the actual partial westward stop position/current creation, retain auth/native3/4, and shut down cleanly.
- Enabled observation: main19 / outer19 / toggle1; exactly two typed source packets admitted and written, one released by a source opportunity and one by an immediate prefix barrier; peak reserved frames2. This is one observed run, not a periodicity or load guarantee.

The first three TCP attempts ended134 and remain preserved. Diagnostic-only fixture revisions exposed the same failure with the buffer disabled: the existing walk-demo failed at the actual stop-reader requirement. The separate one-file prerequisite in `NewOrdinaryNpcRuntime` now binds its live root's +138 reader through the existing `ContinueHeldMetricWithActualStop` entry. The recovered prefix itself chooses NonPlayer from actual flags0; Player lookup/read methods still refuse. This repairs an omitted default-path owner binding without changing the recovered stop/action0 implementation or fabricating Player state. The fourth actual run first proves that default path, then the enabled buffer path. Buffer production code did not change during these attempts.

The finite pure fixture covers late-peer phase, immediate/atomic prefix barriers, in-flight frame/byte limits, stale authority retirement, normal/exception/cancel hook boundaries, and failed-prefix no replay. Those failure/pressure boundaries are model tests; this batch does not claim an actual socket-fault or full-queue live stress test.

No remote-combat combination, GUI/visual result, or larger network stress matrix is claimed. Prior pure49/44 are historical source/model results, not this batch's live validation.
