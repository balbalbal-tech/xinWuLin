# Mobile 56/57 speed-instance lifecycle audit

Read-only, 2026-10-15. No production edit or SDK execution. Reuses the earlier mobile-input-lifecycle-study and mobile-prediction-budget-study. Current implementation below means the pinned local mobile-worldset-time24-next/source build snapshot, not a newly fetched complete main tree. PINS.json identifies all inspected bytes.

## Source contract

Original jian2Code commit 28a9d045635b830e32b03ef55364de13c1c4f6d8, GameSessionHandler.HandleMoveSpeedSync (3427): read U32 instance, U32 key, F32 speed; MoveProver.SyncMoveSpeed; Hero movement RefreshSpeed; SendMoveSpeedSyncResp. MoveProver.SyncMoveSpeed (44) flushes previous fragments BEFORE assigning SpeedSyncInst and MoveSpeedReal. GameSession.SendMoveSpeedSyncResp (1868) echoes the two U32 fields, no transformation or further acknowledgment. Movement producers 47/48/49/51/52/53 flush old proof first and carry the currently installed U32 instance.

OnConnected enables MoveProver(54,7); OnDisconnected disables it. Neither Enable nor Disable explicitly resets SpeedSyncInst or MoveSpeedReal. This singleton source does not prove instance reset on map change or reconnect. It also does not prove the original server's allocation, randomness, monotonicity, rejection policy, or restart persistence. Current Host allocation and challenge are explicitly NEW. Neither field is a source frame counter.

## Actual bounded Host/client order

Host BeginMobileSelection allocates a new non-reused process-local U32 epoch and random U32 acknowledgment key. CompleteMobilePortal reserves the next epoch, prepares target runtime, durably publishes, retires old scope, publishes the new selection, then sends 43/44. BeginMobileSelection with prepared runtime uses that reserved epoch rather than incrementing twice. Same-map reselect and reconnect allocate another epoch in the same Host process; process restart starts this NEW domain again, with a separate transport/lifetime.

Client 43 retires movement; each 44 retires map scope, even for numerically identical instance/position. Hero82 creates a new movement owner. Server's successful45 commits Ready, then emits42,82,56 in that order. Duplicate45 returns without re-emitting56. The sole currently enabled Host56 producer supplies fixed speed4 once per selection. Client installs settings, appends57 to the same ordered writer, then marks local readiness. New47/49 append behind57. Server checks active authority/runtime and exact instance/key for57, then sets SpeedReady;47/49 require readiness and exact instance. Local readiness is queue admission, not an invented second network acknowledgment.

During cross-map load, old47/49 or exact old57 are discarded only while new scope Ready=false and matching previous instance (and previous key for57). Current client cancels the retired movement writer token before enqueueing new load completion. Its serialized transport checks scope cancellation and captured connection generation after obtaining the write lock. A previously started old frame finishes on the same transport before later45; it cannot jump behind45 through this ordered path. Once Ready=true old-instance input is a visible refusal. No source-valid current bounded client ordering was found that requires broadening this discard window.

Disconnect/ConnectAsync retires movement and map ownership and advances connection/authentication generations. GameConnection captures client, cancellation and generation, rechecks generation under writer serialization, and prevents old queued writes entering a replacement transport. No cross-connection instance carryover defect established.

## Boundaries and result

Original consumer accepts subsequent56 updates and arbitrary F32 speed; the bounded live profile accepts one fixed speed4 installation. That is a documented NEW restriction, not newly discovered corruption: no live Host producer changes speed within a selection. The proof collector remains disabled in live constructors; the original old54 flush requirement is not permission to create a no-op Host54 receiver or change its ownership rules.

U32 exhaustion is explicit refusal rather than wrap/reuse. The portal path's final value edge can fail after durable replacement because BeginMobileSelection also refuses MaxValue; this requires exhausting the process-local U32 selection domain and is not evidence of ordinary cross-map/reconnect failure. No producer evidence authorizes inventing original wrap semantics, so this audit makes no change.

Conclusion: no new actionable defect established in the currently enabled56/57 path. Preserve raw U32 fields, existing ordered ACK and lifetime isolation. Do not substitute Core.Frame, wall time, or native0x60. Native0x60 remains a protocol difference, not a mobile56/57 equivalent.
