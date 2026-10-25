# NPC701/L2: additive V14 startup closure

This six-file packet complements the NPC owner's frozen seven-file `npc701-consumer-binding-20261025` packet. It does not change production code. Base main `b19222ccdc462dfd5cdd95ae54154d446d6044a2`; V13 historical lock/results remain untouched.

## Exact source and consumer closure

V14 appends four reviewed files: `MobileNpc701OriginalParameters.cs`, both existing NPC701 wrappers, and the unchanged936-byte original at `CombatSkills/Resources/npc701/701.lua`. None was previously pinned. Existing75 pins remain byte-identical. The existing native master/helper and static literal/damage parser pins are reused; Host csproj is unchanged. The original source is SHA `d1268abb96fafe4421ee35e99638f91aef20c71d8dc86b0960b84532a32b4f5f`, remote blob `4960409a88bb3f69334567ae7d5e0c1b6547aec7`, GS5988037, exact master701 physical663 rowSHA `066755f52e03d328c9d2c387f9c74b2381b4715e79350eea465e7867e8a5a733`.

One new deployment seal checks the fixed original file before any stdout/Host consumer. Its error is `preflight_npc701_original_pin:CombatSkills/Resources/npc701/701.lua`. The private owned reader separately enforces master/helper/script lengths/hashes, exact master row, L2-only domain and sole full static vector. No runtime-cost row, source level, NPC/actor or AI capability is added.

After existing observations, two new records report original701/L2 typed parameters and deployed source identity. Expected totals:79 reviewed source/43 resources/29 runtime source pins,26 cost rows,13 independently deployed originals,87 lines. Require all84 prior V13 noncheckpoint observations byte-identical. Only checkpoint counts may differ.

## Minimal verification and review

The root actual Host `fbf27212be12f29c05149147c6398da7bfbeed087336f680cb17d427f08f2fc9` (root proof682 documents/0 mismatches) supplies copied managed dependencies. A tiny probe loads only the actual original parameter owner, checks its full vector and serializes it; no source shadows or stubs. Parameter SHA `0831747ef21baa6b390d33802ad90ff68bcc50e62e6c7250ca3de0ddfb73e80e`. Probe and V14 runner compile with0 warnings/errors. The runner has not been executed here; root deployed result remains pending.

Bounded independent source review found no blocker. Exact inverse diffs restore both old wrappers after removing only the owned load and operand substitutions. HP errors remain before source access; source access precedes RNG. Fixed Attack8, HP100/105 domains, level2, profile strings/digests, caller nonlethal/lethal policy and all traces/order are unchanged. New first-use IO/identity/parser failures, including Lazy-cached failures on would-miss calls, are explicitly documented. No native VM or original Lua/GS execution path is introduced. No complete natural-AI/runtime parity claim.

## Root integration

Apply source owner packet and this lock/runner packet together; preserve disjoint work. Add exact `-text` for the four newly pinned files and expected.v14 (listed in delta JSON). Compile/run the real current preflight, retain the dated result additively, verify87/84 observations and narrowly tamper/restore the one new deployed original in isolated output. Root alone publishes and verifies remote bytes. This packet contains no invented parent result and no shared/Git writes.
