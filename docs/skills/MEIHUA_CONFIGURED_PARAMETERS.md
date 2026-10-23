# GS2374 consumes pinned monster-damage parameters

## Production change and bounds

Only three production files change, all under `server-business/Online/ActiveSkills`:

- `SourceDamageMonsterParameters.cs`: retains the original `Parse` entry's2336/2337 identity, L1, exact five-record count and ordering gates. It extracts the existing lexical parser into a private method and adds a parameter-only `CompileSingle` entry that requires exactly one index1 `damage_life_monster`, capM0, no state/immediate/damage companions and no unknown categories. Neither entry grants actor, target, NPC or cast authority.
- `MeihuaSource.cs`: keeps all original root2374, child2377, helper and skills-table pin checks. A separate immutable parameter cache evaluates the pinned root Lua through `OriginalManaBatch.ReadLevel` and the shared monster parameter compiler. It never obtains damage data from alternate cost scripts.
- `MeihuaRootCombatArithmetic.cs`: the already invoked `Resolve` feeds the source coefficients and probability parameters into its actual Factor/Probability calculation instead of literal200 and probability constants.

No item policy, Service, source table, wire, Store schema, cooldown, timing or admission changes. The mandatory `targetIsNpc` check, explicit nullable five-attribute witness, producer/revision fence, glove identity and snapshot validation remain. The existing NEW Type1 fixed4/percent3/penetration10/neutral-Series defense policy is preserved, not presented as original defense recovery. External RNG remains unchanged with zero draws. Next2377, aggregated-qi gain, missile604, AOE and PVP remain unimplemented and are not admitted by the compiler.

## Source evidence

GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`:
`script/skill/少林武僧/梅花.lua`, blob `9efd99a9ace7eb3bfcdad0b31fb624af142cd5f4`, SHA256 `e0e64d5ba1be85f44ba79ea52117463f7908ff67c89220e27291c7eae90d2ad7`,1386 bytes. The source was fetched again and matched both its original Git blob and deployment bytes. The skills row2069 bounds2374 to maximum level1.

Actual L1 categories contain six records: gaslimit-10, mana1, three missile metadata records, and one `damage_life_monster`. The damage vector is A/B/C/D/E200, F/M/X/Y/Z0, PA0/PB20/PC0/PD100/PX100. State and immediate categories are empty. The helper's original defaults remain part of the pinned evaluation. The missile records are still metadata, not dispatched effects. Child2377's immediate aggregated-qi operation is separately pinned but not included as root damage or cast permission.

Cost-only `NEW-test-variant` scripts remain under the existing cost owner's authority. Their ability to change mana is not expanded to damage: the damage cache loads only `CombatSkills/Resources/meihua/2374.lua` after original byte checks. Altered damage bytes and even a cost-only replacement of that original damage file are rejected.

## Verification

The complete arithmetic class is frozen from main `9fbfbd68421b1fef0dd87eff38b7fd37557dfbce` as a renamed oracle; record declarations are shared unchanged with production to compare the complete `MeihuaRootResolution`, nested Combat, both seeds, draw counts, HP, outcome and identity. Four explicit five-attribute sets include zero, old tens, unequal values and maximum10050;513 probability seeds, three external seeds and three HP values yield18468 complete comparisons.

A second frozen oracle preserves the original monster parameter parser. Actual2336/2337 Lua configurations compare all coefficients and probabilities and their raw arithmetic, while identity, level, count, ordering, operation, cap and noncanonical integer mutations must reject with the same exception types/messages. This batch does not broaden those old entry gates.

Additional tests cover actual root Lua records, tampered helper/damage, companion/unknown effects, missing damage, wrong index, NPC-only and explicit witness/glove rejection. The isolated test-output cost configuration is changed from mana1 to2, read through the actual runtime reader, then the first original damage cache load still produces A..E200. Modified output source bytes are restored in finally.

These are pure actual arithmetic consumers and parameter-reader tests, not complete Store transaction, cold-reopen, network or end-to-end cast tests. No game/listener/deployment/user save is started or touched. The existing Store2374 branch already calls the same Resolve with NPC authority; that call site is unchanged.

## Existing regression digest caveat

The unchanged main `MonsterSourceParameters` regression's historical default digest (`851b5163...56ff`) does not match even the original three production leaves compiled in this dependency closure. This was not bypassed by editing that constant. A separately compiled baseline restored all three exact main leaves, and runtime reflection asserted that the new compiler entry and Meihua parameter cache were absent. Its3084 full2336/2337 traces produced `7ead00b5e945c923cffd45bed4696c6aaabdd5fc0f61caed8e5db94b7d91f7a0`. The candidate regression is compared against that freshly measured same-closure baseline through the test's existing optional expected-digest argument. The historical default mismatch is retained in the logs and is not claimed fixed by this batch.

Actual results: clean independent Host build and final candidate rebuild completed with zero warnings/errors using .NET8.0.426/Lua5.5.1. New Meihua test passed18526 checks including18468 complete Resolution/Combat equalities (17532 hit cases,936 miss cases). The separately rebuilt original2336/2337 regression passed9951 checks and all3084 traces matched the freshly compiled original-leaf baseline digest exactly. No Store transaction or end-to-end gameplay claim is made.
