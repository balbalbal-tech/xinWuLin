# Mobile MoveProver54 payload only

Fixed jian2Code28a9d045635b830e32b03ef55364de13c1c4f6d8 source:
- GameSession1960–1975 enables MoveProver(session,54,7) on connection and disables it on disconnect. MoveProver158–188 creates the thread and a per-frame flush coroutine. Thread starts only after S2C6, handled at GameSessionHandler366–370/4391 with U64 server-system milliseconds.
- MoveProver122–154 sends C2S7 once elapsed monotonic time reaches1000ms: F32 min(AppTime.deltaTimeView,.125), F32 min(AppTime.surplusTime,.125), U64 anchored monotonic milliseconds. AppTime19–41 supplies frame timing, not Unix/GS frame. Existing MobileClockCodec already implements6/7 payloads. No idle timeout/ACK semantics are inferred.
- HeroController66/102 subscribes/unsubscribes AutoWay.OnAutoWayPartMove; AutoWay60–65 appends the actual PathMove fragment. PathMove262/311/316 emits actual final position/direction and consumed time, including zero-cost final fragment. MovementComponent364–373 separately records actual controlled Hero movement. Hero.HasMoveOwnership4Frame uses one-grab-per-render-frame guard.
- MoveProver64–96 flushes only when the fragment list is nonempty. Opcode54 is F32 sumCostSeconds, F32 MoveSpeedReal, U32 SpeedSyncInst, followed by positionVec3/directionVec3/costF32 for each fragment. There is no count field: payload size12+28N, N>=1 for the source sender. Flush coroutine runs each frame, not once per second.
- GameSession1791–1828 flushes old fragments before47/48/49 commands. Handler3427–3435 receives56(epoch,key,speed); SyncMoveSpeed44–49 flushes before replacing speed/epoch, then refreshes Hero speed and sends57(epoch,key). Existing NEW repeated path support does not imply proof collection is enabled.

This pure54 codec preserves raw stated total/speed/epoch and ordered fragments. NEW safety policy: finite vectors, finite nonnegative time/speed,1..256 fragments, complete28B records and existing payload/collection limits. Zero-cost fragments and zero speed are allowed. No undocumented aggregate-equality/anti-cheat verdict is invented; a structurally valid stated total is retained unchanged. Source reader/GS acceptance rules for these bounds are not claimed.

Current controlled Host handles47/49/57 and rejects7/54. No demonstrated original GS MoveProver endpoint exists in the recovered evidence. GS global frame/time24 or PC32 subtype46 is not established as mobile6/7. Consequently this increment does not start a collector/timer, send packets, fabricate a server response, or expand Host admission.

Validation: Debug build0warnings/errors,16 targeted golden/layout/limit checks; session23031 naturally exited0 with build/test/driver markers2026-10-15T10:53:39Z. No engine or end-to-end proof-validation claim.
