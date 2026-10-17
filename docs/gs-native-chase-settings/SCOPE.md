# Original NPC settings and actual held-target timeout/dispatch

## Source and finite owner

The 517-byte `Resources/npc_settings.ini` is the exact original GBK/CRLF file from `settings_s.pak`, not a rewritten configuration. SHA256 is `2e48b8e8f66621dba050fa58997152b8e51d2ea578051b6833af0ecde0c947de`. The source loader receives `g_GlobalVariable+0x28`; its `this+126f60` ChaseTime destination is therefore global `126f88`. Recovered INI virtual+50 reads MoveRule keys with default0. ChaseTime15, GiveUpChaseTime10, EscapeTime3 and BeFightTimes6 remain separate fields; SOURCE_PINS records each destination and call.

`NewOriginalNpcAiSettings.FromOriginal` verifies resource hash/length and parses the actual bytes. Its immutable canonical identity is accepted only by `NewCreateNativeTable5PairWithOriginalSettings`. This is a bounded typed configuration projection, not a complete original global initialization implementation. The old private pair factory has no capability and keeps its e092c7 unknown-input stop. No Host flag or scene is enabled. Existing business Hero kind1 and scene AI4 are untouched.

## Executed path this batch adds

The actual same-pool region UID resolver and existing target gates run first. With source1448 bit4000 clear, the new profile reads actual root F20 and accepted original frame1C. Wrapped signed-int32 `(frame-F20)` is compared to wrapped `ChaseTime*18`; e092d8 is signed JL, so equality expires. This is source frame arithmetic. No wall-clock conversion is asserted.

At expiry, the exception comparison uses the actual registry allocation member20 bytes and adjustor. Original token41 does not match this table5 object's token49. The existing ordered clear writes EFC0, F000, F241, F5C0, then the caller stamps the same root at58b432. EFC is updated through actual WalkState, and the command FIFO is neither replaced nor appended.

Before expiry, real F1C/F18/attribute2F are read under the root owner. The original threshold is wrapped `F18 + trunc0(wrapped(F18*attr2F)/100)`, with signed elapsed strictly greater to dispatch member30. The frame getter4d4a8a is proven to return global1C. Actual registry scalar token59/adjustor0 resolves e09e1c. Execution stops at e09e6f before original58b442 skill selection; there is no synthetic successful attack. The not-due branch resolves actual memberC0 tokene1 to e0b4d0 and stops before movement. Vtable symbol1c25ac0 and stored address point1c25ad0 are distinct (+10).

## Boundaries

- GiveUp/Escape/BeFight are parsed source projections, not newly installed runtime branches. Existing escape-time input remains unchanged.
- Other owner/state/status, target-action5 and target-flag8 cases remain explicit unsupported exits in this finite pair.
- Skill weights, RNG selection, native skill manager, attack-success writes, movement/escape behavior and command3 are not restored by this batch.
- Original ELF is static evidence only; it was never executed.
- Separate actual lifetimes cover valid-target unknown dispatch and timeout; no test unfreezes the runtime's permanent fail-stop latch or writes native scalar fields directly.

## Validation

The first build completed with 0 warnings / 0 errors in 00:01:22.01. The eight actual fixture checks passed and exited naturally with code0: original resource producer, actual acquisition, just-before timeout dispatch, actual interval arithmetic with unchanged FIFO, equality expiry/member identity, ordered owner-consistent clear/stamp, actual unlink/release, and old-profile compatibility. No production or fixture repairs were needed.

Acquisition at original frame10 produced the real F20 target state. Separate owned pair lifetimes exercised frame279 (elapsed269, limit270, actual member30 dispatch, stop before58b442) and frame280 (elapsed270, original equality-expiry clear/stamp). The command FIFO remained empty and exact-owned. No fake native scalar setup or unknown-latch reset was used.

All 420 actual staged input files were hash-checked against the integrated tree before compilation and again after natural completion. The preceding Timing29 Protocol delta was recorded separately before the build. Only the two documents were updated after the first build. SOURCE_PINS records input and log hashes. This batch did not run Host/TCP, Godot or a broader legacy matrix.

Required existing-target10 is now officially `73189ed15bb664888acc322d670b3edda1be5b84`; its freeze manifest is `1ea44739c52f057b31aee43ef88d6000ae38f51bb3af185ab1cb5747fc5b8b5d`.
