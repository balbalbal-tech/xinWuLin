# Existing NPC701/L2 consumer binding

Only `MobileNpc701PracticeSource.Resolve` and `MobileNpc701RootSource.Resolve` now obtain X and five probability coefficients from independent authenticated originals. Their existing NEW practice/root behavior is not original natural AI.

## Authority

Original repository `balbalbal-tech/gs`, commit `5988037fa7f800370581c30c23d3b12a37655a9c`:

| File | Bytes | SHA256 | Git blob |
|---|---:|---|---|
| `settings/skill/skills.txt` | 470245 | `6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5` | `965d2b04a914b5aa486dfa7ddb920beb4487b56d` |
| `script/skill/skillfunctions.lua` | 7016 | `1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818` | `2df0ce373692db6a3e2b807351070e50c304bce7` |
| `script/skill/普通攻击/npc普通攻击.lua` | 936 | `d1268abb96fafe4421ee35e99638f91aef20c71d8dc86b0960b84532a32b4f5f` | `4960409a88bb3f69334567ae7d5e0c1b6547aec7` |

Physical master row663, ID701, MaxLevel20, exact original path; row SHA256 `066755f52e03d328c9d2c387f9c74b2381b4715e79350eea465e7867e8a5a733`. Script authored X curve `(1,50) -> (20,1000)` gives L2 X100. Pinned helper supplies omitted factors, including probability `0,0,0,100,100`. Full accepted output is precisely one damage record:

`damage_life,0,0,0,0,0,0,0,100,0,0,0,0,0,100,100`

All other categories are empty. Master Type0 does not change any engine dispatch. No native template winner, current actor state, OnCreate, learning/cast admission or other level is inferred.

## Owned deployed configuration

`MobileNpc701OriginalParameters` bounds file lengths and validates all three source SHA256 seals, the exact master row, ID/max level and complete static L2 output. It uses `SourceSkillLiteralReader`, never a Lua VM. A single immutable lazy parameter record is shared by both wrappers. The script is deployed unchanged at `CombatSkills/Resources/npc701/701.lua` through the existing Host content wildcard. Existing native master/helper deployment paths are retained. Runtime-cost variants and caller-saved values are not authority.

The old `SourcePins`, `DamageVector`, profile strings and their digests remain unchanged compatibility contracts; `SourcePins` alone is no longer mistaken for source-byte validation. Attack8, hit factors, HP1..100 practice / HP1..105 Root domains, existing nonlethal/lethal caller policy, independent RNG stream/order, formulas, modifiers, actor identity, range, movement, schedules, saves and receipts are unchanged.

**Operational difference:** the old HP-domain errors occur before any source access. For valid HP, first use now validates original files before the hit draw, even if the attack would miss. Missing/truncated/tampered originals or unsupported static records fail closed; the lazy caches failures. There is no literal fallback. This adds configuration-failure modes and is not a claim of identical operational errors.

## Bounded verification

`tools/npc701-consumer-integrity` links the three actual production sources against an existing Host dependency; it does not rebuild the Host. Nineteen configuration/static-vector observations cover the exact factors/defaults, deployed cached parameter identity, foreign IDs/levels rejected before byte validation, byte tampering/truncation for all three inputs, and unchanged finite/source identity constants. No Resolve, Draw, original GS/Lua, gameplay, listener, GPU or broad test is invoked. A static inverse-diff check establishes that each wrapper differs only by loading the parameters after its HP gate and substituting X/probability operands.

Parent integration must compile the real Host/PDB graph and perform the versioned V14 configuration preflight; a thin component result is not that parent result. Existing V13 manifests/results remain immutable.
