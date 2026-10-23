# Existing Wuying family consumes original Lua damage parameters

## Scope

The existing GS42 root-only and GS42→188→189 three-impact server arithmetic now consume original Lua `GetSkillLevelData` output through the bounded `OriginalManaBatch.ReadLevel` reader. This is an actual consumer change, not a new registration or a count of parsed table rows. No new playable skill, level, target, owner, missile, state, or child admission is introduced.

Changed production files (all under `server-business/Online/ActiveSkills`):

- `SourceSingleXzDamageParameters.cs`: reusable compiler for exactly one index1 `damage_life` with X/Z, no cap, no other damage coefficients, no probability-value/skill-level terms. It rejects damage companions, states and immediate effects rather than dropping them. It is parameter-only, never cast authority.
- `WuyingThreeImpactSource.cs`: cache the three existing L1 sources after original helper/script byte verification and actual bounded Lua evaluation. Readable levels are bounded by the existing source master catalog. The public-to-host parameter accessor admits only 42, 188 and 189; 190/191 remain unavailable.
- `WuyingRootCombatArithmetic.cs`: factor probability and X/Z passed into the existing settlement come from the parsed source parameters, not constants.
- `WuyingThreeImpactCombatArithmetic.cs`: same consumer change for each existing ordinal.

## Source semantics and exact boundary

Pinned GS commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

- 42: `script/skill/少林武僧/无影脚.lua`, original blob `7543e22c84e0bfffdc02dc86effe5abb3c07f76a`.
- 188: `script/skill/少林武僧/无影脚(子).lua`, original blob `c460bef6e6f8d0583d4abbb2fd8092010cdd1b4c`.
- 189: `script/skill/少林武僧/无影脚(子子).lua`, original blob `ee5f4b86daf2b0733aeb3d5729a12c153b8299eb`.

At L1 the actual `damage_life` vectors are X30/X30/X85, Z0, M0, PA0/PB20/PC0/PD100/PX100; A..F and Y are zero. Both state and immediate categories are empty. The verified `skillfunctions.lua` supplies the original default fields. The existing integer `ActiveSkillArithmetic.ResolveFactor` still truncates the X multiplication before adding Z and uses the same checked domain. Factor probability receives the same source coefficients and existing explicit value0, level-difference0, level1 inputs.

The seed schedule, actor/weapon sampling, miss behavior, target-health cap, finite equipment/route/level guards, contracts and serialized trace identity are unchanged. Static `Impact.DamageX` remains compatibility evidence for old callers/fixtures; neither changed production arithmetic method uses it to settle damage.

The two original source programs do not become generic runtime skill registrations. The owner still controls L1-only admission and three ordinals. The existing three-impact delays 0/300/600ms are explicitly NEW Unity-aligned scheduling, not a recovered native GS clock. Missile count/next waits and 189's 190/191 substitution are not newly dispatched. Skills52/56 with knockback and54/55 with state effects are not admitted by this compiler.

## Persistence and source validation

No Store schema or wire change is needed: the unchanged existing Store replay invokes the same Resolve methods, whose complete output is preserved. Source data is loaded into an immutable process cache; tampered helper/script bytes fail before settlement rather than silently yielding the previous constants. This preserves the existing process-pinned configuration model, not hot reload. Original-source hashes have not been changed.

## Validation

`tests/WuyingConfiguredParameters` includes frozen, renamed copies of both complete arithmetic methods fetched at main `1ba866a6ba51dea43643485c78fa6fb3b33c2c0c`. Across 513 seeds, three current HP values and all three ordinals, the new actual consumers are compared with these old complete trace records. This compares settlement, outcome, both seed streams, draw counts, sampled attack, sampled weapon, overrides and identity, not just damage. Tests additionally query all three real Lua files, verify each coefficient, reject tampered helper/script, reject unadmitted identities/ordinals and reject effect companions and malformed vectors. A synthetic X33/Z7 vector verifies truncate-then-add semantics without changing source pins or execution admission.

The validation executable creates no game, listener, login, live save or deployment. Build/run results must be recorded only after the new executable runs successfully.

Actual result: clean independent Host/test build using .NET8.0.426 and Lua5.5.1 succeeded with zero warnings/errors. Final rerun passed6206 checks, including6156 complete pure arithmetic consumer trace comparisons. Root outcomes covered1461 hits and78 misses. This is not a complete Store transaction/cold-reopen/network/end-to-end cast test. Read-only current-main Store call-site inspection confirms the existing production dispatch and replay call these same two arithmetic methods; that wiring was not modified.
