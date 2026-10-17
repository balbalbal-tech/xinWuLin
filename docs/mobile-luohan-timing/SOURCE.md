# Luohan35 mobile presentation timing

The original mobile11069 level-one row has `spellStageTime=[0,166,300,0]` in
Chant/Channel/Cast/Cleanup order. The full pinned table decode and exact original
consumer bytes are already published in `docs/mobile-fuhu-timing/SOURCE_PINS.json`.
This module includes a compact selected-row pin and reuses the existing
193/194/195 thirteen-field codec. It does not dispatch a Host skill yet.

The bounded proposed NEW wall-clock presentation schedule is:
- Actual successful188, then193 with AnimationTime0 and194 with166 immediately.
-195 with AnimationTime300 when acceptedUnixMs+166 is reached, never rounded168.
- The original193 consumer still starts `skill_sl_3011`;0ms creates no castbar.
- Original11069 soundGo and animIdGo are empty:194 is silent and195 starts no
  second animation. Positive176 retains the original lhq impact catalog.

The current Host35 sends195 immediately with400 as AnimationTime, while actual
source-formula impact checks use the explicit NEW400/900ms adapter. The later
presentation integration must preserve both damage deadlines, all target/range
proof, Gas, RNG, learning and child selection.166ms authorizes no damage.
GS BurstTime27/BurstSpeed150 do not establish this mobile millisecond clock.
No native clock conversion,196/197 scheduler or extra wait is inferred.

Only35 is proposed.36 currently uses NEW300/600ms impacts.38/39/41 already
dispatch missile roots at actual acceptance and advance under accepted Core
frames; their timing is intentionally outside this change. In particular39 can
activate and collide on distinct early accepted frames, so delaying its195 by a
wall-clock166 without reworking its real receiver would be unsafe.

Planned independent capability `CombatLuohanTiming` requires Practice. Old peers
keep their existing195-only behavior. Every stage must bind the actual nonzero
188 serial/instance, current scope, exact target creation, display11069, level1,
Sub0, Speed1 and Flags0. A NEW authoritative empty-pending notification with no
176 yet received can stop the action, including a cancellation after195 but
before the first400ms impact. A normal terminal after176 is not a cancellation.
Scope/death retirement clears held ownership. Original197 is not claimed.

`tests/MobileLuohanTiming` exercises exact durations/deadlines, zero castbar,
checked clock boundaries, the production codec and unchanged46 values. Verified2026-10-17: protocol-only build0 warnings/errors (4.76s),22 checks
and natural exit0, with no source/test correction. No Host/TCP, Godot or
original-model visual result is claimed.
