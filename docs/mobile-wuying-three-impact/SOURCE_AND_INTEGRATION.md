# Wuying L1 three-impact incremental plan

This is an independent v2 delta. Do not overwrite the frozen single-primary v1
while its ordinary TCP and client integration tests are running. No part of this
file claims the v2 ordinary runtime is integrated or tested yet.

## Verified source, not X30 repeated three times

- GS42 -> GS188 -> GS189; actual L1 `damage_life` X values are 30,30,85.
  All three use DamageType1, Series7, UseAR1, PB20, PD100 and PX100. A/B/C/D/E/F/M/Y/Z
  are zero. The latter defaults and PD100 come from pinned skillfunctions.lua.
- GS42 costs Gas3 once. The children have no extra cost. All have empty state
  and immediate magic arrays.
- GS189 references replacements190/191. Both replacement probability and factor
  are zero at L1; replacement damage X values are136 and188. They are NOT admitted.
- Unity11076 effects189/201/202 are stage2, DelayTrigger0, DelayEffective0/300/600ms,
  EffectType2, Args `1,`, Chance1, MaxCount1. The first two have SubSkillDisable=true,
  and the third false. Those Unity effect IDs are NOT GS skill IDs.
- Original effect targeting is selection type5/mode2, args2m/120 degrees. The new
  finite plan keeps the already accepted single target creation, not original AOE.
- The GS table has NextWait12/12; Lua at L1 overrides these to6/2. Root has three
  missiles55. We do not convert GS waits to milliseconds or pretend the Unity
  delays prove native GS dispatch/activation/collision visits.
- Original Unity IsCanCancel=false, IsCantInterrupt=false, TargetDeadable=false.
  Current host cancellation/scope retirement remains an explicitly NEW lifecycle.

All five GS files in this delta are exact original GBK bytes. The connector's
UTF8-normalized payload was converted back only after exact Git blob validation;
SOURCE_PINS records the verified SHA1 and SHA256. Unity Lua WuYingJiao.lua itself
has not been acquired: the existing export's `literal_data_available` label is
not proof that this delta holds those original script bytes.

## Finite arithmetic API

`WuyingThreeImpactCombatArithmetic.Resolve(ordinal, snapshot, hp, probabilitySeed,
externalSeed, healthPolicy, dachengGrant)` admits only ordinals1..3. Result traces
have actual GS source42/188/189 and client11076, a distinct v2 Contract and the
same accepted real1005-glove snapshot. The caller must supply current live HP,
then commit each outcome independently. Each hit redoes hit, factor, actor/raw
weapon sample with both P0 override draws, and critical; miss consumes only its
hit draw. No result is multiplied or reused. Per-character probability/external
streams continue from the preceding committed outcome, never reset per ordinal.

The original substitution dispatcher can consume a separate byte-RNG even when
P=0. Its actual seeded ownership for this cast is not proved. v2 explicitly
suppresses190/191 and does not consume or claim restoration of original byte-RNG.

## Required common integration, owned by catalog lane

1. New immutable v2 definition/catalog identity, keeping v1 save and replay
   recognizability. Do not mutate v1 under its existing digest. No new wire opcode.
2. A closed three-ordinal authoritative schedule at 0/300/600ms from accepted
   cast-stage195, with a single Gas3 charge and existing NEW4s cooldown once.
3. Per ordinal: recheck exact caster/scope/target UID, epoch, creation, live HP and
   cancellation; settle against current HP; atomically persist trace, seeds, HP
   and ordinal guard; publish one actual176 and matching ordinal witness.
4. Duplicate, out-of-order, stale receipt and retry cannot rededuct resource,
   resample either stream, reapply HP or play feedback twice.
5. A miss/zero outcome consumes its own ordinal but is not a cancel. Death at any
   ordinal closes all remaining ordinals without extra draws or delayed damage.
   Cancel/departure/cold restart/scope or creation change also retire pending work.
   No delayed hit may target a newly respawned NPC sharing the UID.
6. The cast must remain authoritative through the third due point even though
   CastMilliseconds566 is shorter than the third600ms delay; use the verified
   1000ms normal-stop envelope or explicit closed-plan completion, not local
   animation timing. The source action's .70000005s key tail is not a damage clock.
7. Client and observer both allow exact ordinals1..3 only under the v2 definition.
   wyjB may play once per positive confirmed176, with up to three owned tails.
   193 action and194 wyjA remain single. Source Go remains explicitly unresolved.
8. Prove replay/save/reconnect, partial completion, death after first/second,
   cancel at each boundary, map leave, wrong/new creation, and ordinal duplicates
   in real ordinary TCP tests. Arithmetic-only tests do not prove these guards.

## Tests

`tests/WuyingThreeImpactArithmetic` exercises pinned source identities, all five
hashes, X30/30/85 settlements, continuous independent streams/current HP, miss,
lethal caller guard, exact finite domain and deterministic pure replay. It is not
an authoritative scheduler, cost/replay ledger, packet or live-world test.

v2 presentation loads `WuyingThreePresentationProfile`, not the v1 resource whose
metadata truthfully says single-primary. The v2 resource has identical original
curves but an explicit three-impact execution boundary. Keep v1 bytes unchanged.
Actual193/action and194/wyjA still occur only once; only verified ordinal1..3
positive176 events may create wyjB audio. Actual195 reports the same unresolved
Go diagnostic once, never inventing particle geometry.

Current independent results: source audit31/31 (including v2 unchanged curves and metadata), arithmetic25/25, narrow build
0 warnings/0 errors. These do not constitute a live authoritative three-hit pass.
