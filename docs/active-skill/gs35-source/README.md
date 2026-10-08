# GS 35 罗汉拳: bounded source contract

Authority: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`.

This contract preserves all seven levels of the named 少林武僧 skill and its explicit `35 → 177 → 178` chain. It was derived statically from 11 byte-verified source files. Original GS and Lua were not executed. The earlier complete school inventory is frozen and its output hashes are unchanged.

Review `skill35-contract.json` for complete raw rows, literal tables, all defaults, source hashes/lines and runtime unknowns. `skill35-level-vectors.json` contains the exact 21 source parameter sets; the CSV gives the main changes.

## Values that implementations must retain

| Parameter | Levels 1–7 |
|---|---|
| 35 damage X | 95, 100, 105, 110, 115, 120, 125 |
| 177 damage X | 95, 100, 105, 110, 135, 145, 155 |
| 178 damage X | 145, 150, 155, 160, 185, 195, 205 |
| 35 burst-time override | 12, 12, 12, 12, 19, 19, 19 |
| 35 next-skill wait override | 9, 9, 9, 9, 14, 14, 14 |
| 35 missile count | 1, 1, 1, 1, 2, 2, 2 |
| 177 trigger-178 probability | 0, 0, 8, 9, 10, 12, 15 |
| 177 trigger factor | 0, 0, 10, 12, 15, 17, 20 |

All three stages declare `DamageType=1`, `Series=7`, weapon mask 1, target type 2 and target flags 456. Parent range is 144; child ranges are 96. Those are raw source values, not metres or client coordinates. Parent 35 defaults include `cost_gas_point=1`, `skill_cast_effect_time=3`, and `skill_interrupt_rate=-55`. No `skill_cast_interval` is declared. An absent cooldown field does not establish zero cooldown.

The original resource text explicitly calls the cost **怒气 1 格**, describes a **25% chance of 定身 for 2 seconds**, and permits a **next combo within 3 seconds**. These text declarations support the interpretation of those specific fields; they do not establish the native timebase of every Burst/Missile/Next field.

Both 35 and 177 declare `state_fetter` with Z=1 and PX=25. Stage 178 omits those factors: the shared source defaults produce **Z=0 and PX=100**. Its numeric state ID and application semantics remain unknown. Do not silently turn all three stages into the same 25% freeze.

All three refer to missile 45: stationary source Type 0, lifetime 2, height 60, collision/damage size 3×3. The original collision effect is `少林\009_c(罗汉拳).3e`, with sound `少林\罗汉拳.wav`. Skill-resource 178 has no independent row. This is preserved as absence, not an invented inherited animation.

## Learning

玄苦 teaches skill 35 to faction 1 / route 4. First acquisition requires skill 34 七宝神照心法 level 1. The literal learning nodes are `[1,12,1500,30]`, `[2,15,1200,30]`, and `[7,30,0,30]`. The generic source derives EXP from the current level using `floor(1500 + (n-1)*n*1200/2)` and pays half rounded down; the second node's 1200 is a coefficient, not the actual level-2 purchase cost.

The source displays the fourth-column reputation/contribution value, but the actual reputation check is commented out. `yeslearn` orders `ModifyExp`, `Pay`, then `LearnSkill` or `LevelUpSkill`. Native failure/atomicity and the `LinearValue` primitive for intermediate character-level thresholds are not proven here.

## Narrow reuse boundary

Existing `TrainingArithmetic.Factor`, `Probability` and `DrawProbability` provide bounded generic arithmetic. They do not prove skill 35's event order or RNG schedule. Existing `ResolveSettlement` explicitly admits DamageType 0 / X=100 only. GS 35's DamageType 1 and changing X cannot be passed off as that completed ordinary attack contract.

The remaining implementation gates are the original inner-damage settlement branch; actual gas resource/admission/debit; exact burst/next/missile scheduling; state_fetter identity, immunity, movement restrictions and expiry; target/range/horse/weapon semantics; and client animation/VFX equivalence. The contract does not authorize replacing unknowns with zero, guessed units or NEW monster statistics.

No runtime skill test, video, accepted commit or original-equivalence claim is produced by this artifact. Reproduce static checks with `python build_skill35_contract.py` in this directory.
