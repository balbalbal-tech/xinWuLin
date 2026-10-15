# C2S51 codec and original input boundary

Source jian2Code28a9d045635b830e32b03ef55364de13c1c4f6d8, hash-verified in PINS.json.

GameSession1838–1845 SendPlayerTurn first flushes existing MoveProver path fragments, then writes opcode51 body U32 SpeedSyncInst and F32 Hero mesh transform.localEulerAngles.y. The payload is8 bytes; it has no GUID. Existing S2C51 is a distinct16-byte GUID/U32/yaw body. The new PlayerTurnRequest and Encode/DecodePlayerTurnRequest preserve full U32 and F32 values, enforce complete payload consumption, and reject nonfinite yaw as the explicit bounded port admission. The codec does not normalize, quantize, derive a heading or replace the speed instance with a local packet counter.

Actual call sites across the full2024-file source cache:
- PlayerController1833–1866 MouseUp: zero joystick direction; return without51 if IsOutOfMove or IsAnimMoveNetMoving; otherwise stop direct movement for non-CHAR_NAV and send51. Spell/prospect state affects enterState, not an invented universal no-cast gate.
- TouchInput.CheckMoveTouch: TP_Move is acquired in the left movement region on generic scene input, and ended/cancelled TP_Move calls MouseUp. Ordinary short click dispatch follows independently; a normal click is not a generic direction-change command. ResetInput also forwards MouseUp. processGO must be present before forwarding to PlayerController.
- PlayerController2697–2725 ChangeDirectionForCommonAttack stops navigation/direct displacement, optionally turns to the selected target or movement direction, then sends51. Its caller SpellSync.ActiveSpellCombo is combat and remains outside this network-only task.

Current Godot MobileUnhandledInput has left-button press→47 destination and Space→49 stop. It has no original TP_Move joystick release state, no standalone facing input and no mesh-local yaw consumer corresponding to either source call site. Therefore this batch does not attach51 to mouse release, Space, click destination or every frame. It does not claim a playable natural turning input has been restored. The Host's separately authored idle yaw bridge is explicitly NEW cross-version adaptation, not original GS immediate9's targetUID operand semantics.

Original FlushAllPathFrags emits only when stored fragments exist. Current live facade disables54 collection and the server rejects54; do not enable it or invent a flush ACK to attach51. A later faithful input port must preserve source flush-before51 on the same writer, current speed instance, local movement/anim-move gates and active connection/selection cancellation. IsAnimMoveNetMoving is a separate AnimMoveComponent state, not equivalent to merely testing path.Moving.

The codec is consumed by the paired Host admission and its end-to-end fixture. No unconsumed facade method or alternate local yaw storage is needed unless that fixture explicitly requires it. No Client/BusinessMain/movement algorithm change is included. Validation is coordinated with the Host batch; this report alone is not a claim of compilation or execution.
