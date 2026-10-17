# Original mobile Fuhu stage timing: source and codec

This module pins the original mobile table/consumer contract and permits194 in
the existing shared stage codec. It does not yet schedule a Host cast or change
any of the six playable skills.

## Exact six-skill audit

`spell_level_info.spellStageTime` uses the original enum order
Chant / Channel / Cast / Cleanup, in milliseconds:

- GS35 → mobile11069: 0 / 166 / 300 / 0
- GS36 → mobile11070: 0 / 166 / 300 / 0
- GS38 → mobile11072: 0 / 166 / 300 / 0
- GS39 → mobile11073: 0 / 166 / 300 / 0
- GS41 → mobile11075: 0 / 433 / 266 / 0
- GS46 → mobile11046: 633 / 0 / 433 / 0

All six `auto_Spell_Cast.readyTime`, `chantTime`, and `channelTime` fields are0,
and all six `animIdGo` fields are empty. These are separate tables/fields: their
zeros do not erase the level table's nonzero stages. No extra wait is inferred
from an empty Go animation. Original level-table cooldown fields are also0;
this audit does not silently replace the current NEW practice cooldown policy.

## Original wire and presentation consumer

`GameSessionHandler.HandleSpellCastResp` reads188 as serial(u32), instance(u64),
error(i32). Its trailing0 means success. It is **not a cast duration**. Existing
comments calling the adapter “zero castbar” describe the absence of a193 stage,
not a duration encoded by188.

193,194 and195 have the same thirteen fields and dispatch respectively to
Chant, Channel and Cast. `SpellExhibitionMgr.PlayAnim` reads `animIdChant` only
for Chant and `animIdGo` for Cast. `ShowAll` calls `PlayAudio` for Channel. The
normal castbar branch starts on Chant, and `PlayUI` only calls `Castbar.Run` when
packet `AnimationTime` is at least100ms. Thus the narrow46 plan is193 immediately
with633, then194 with0 and195 with433 at the same +633ms point. Channel0 adds no
extra delay and195 must not restart the Chant animation. For11046, `soundGo` is
empty, so194 is correctly silent. `fhqgA` belongs to `missileSoundGo`; the missing
208 missile producer is not replaced by playing that audio at194.

The source pins include exact fixed-revision Git blobs (original bytes verified),
full decoded selected rows, and full-table decode validation. Protocol tests use
synthetic values through the actual production codec; they are not captured
server traffic.

## GS and adapter boundary

The separate GS46 table has BurstTime19, BurstSpeed100, Missile4 and Wait18.
Those numbers do not prove a633ms native schedule; no assumed division by30 or18
is made. The later integration will preserve the existing NEW633ms settlement
adapter and the already recovered GS46 damage formula. This module restores the
mobile presentation contract, not an entire original GS/native cast clock.
No additional skill, cleanup196/stop197 scheduler, speed formula, cast cancellation
policy, collision rule, or visual asset is invented here.

`tests/MobileFuhuTiming` checks the bounded timing values, zero-channel behavior,
188 Error semantics and real193/194/195 byte codec. Verified2026-10-17:
protocol-only build0 warnings/errors (4.91s), followed by26 checks and natural
exit0. No source/test correction was needed. No Host/TCP, Godot or original-model
visual result is claimed.
