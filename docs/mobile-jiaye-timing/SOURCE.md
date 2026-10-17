# Jiaye36 mobile presentation timing

The fixed original mobile11070 level-one row has stage durations0/166/300/0ms
in Chant/Channel/Cast/Cleanup order. Selected rows and original consumer blob
pins are in `SOURCE_PINS.json`; the full independent table decode is in the
published Fuhu timing source pins. This module reuses the existing thirteen-field
193/194/195 codec and does not dispatch a Host cast.

Proposed NEW accepted-Unix-ms presentation schedule: actual188 success, then
193 with0 and194 with166 immediately;195 with300 at accepted+166 exactly. The
original Chant animation is skill_sl_3010.0ms has no castbar. Both soundGo and
animIdGo are empty, so194 is silent and195 starts no second animation. Actual
positive176 retains the original jyt impact sound/resources.

The current36 Host sends195 immediately with AnimationTime300. Its actual
first/child impacts use an explicit NEW300/600ms clock. The closed L1 source
rows retain root range160/32=5m and child range96/32=3m. Neither damage deadline,
range proof, Gas, source formula, RNG nor child179/180 selection is changed by
this presentation proposal. GS raw Burst/NextWait values are not converted to
mobile milliseconds or native visit clocks.

Planned independent `CombatJiayeTiming` requires Practice and Second. It does
not require LuohanTiming or FuhuTiming. Old peers keep195-only presentation.
Stages require current scope/target creation, actual nonzero188 serial/instance,
root36/display11070, level1, Sub0, Speed1, Flags0 and strict once-only ordering.
A NEW empty-pending notification before any actual176 cancels the action,
including the166–300ms interval.0-damage176 counts as a real impact; its later
normal terminal is not reported as cancellation. Scope/death clears ownership.
Original197 scheduling and the38/39/41 missile clocks are outside this module.

`tests/MobileJiayeTiming` checks the precise values, zero bar, checked clock
boundaries and production codec. The first protocol-only build completed with 0 warnings and 0 errors (4.95s),
and all 22 checks exited naturally with code 0. Source and test bytes required
no correction. Logs are `integration/validation/jiaye-timing-source-build-first.log`
and `integration/validation/jiaye-timing-source-first.log`. This validates the
source values and existing byte codec only; Host scheduling, TCP, Godot and
rendered original-model playback are not part of this source batch.
