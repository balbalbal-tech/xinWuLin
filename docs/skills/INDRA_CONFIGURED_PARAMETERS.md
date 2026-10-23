# GS51 existing consumer reuses the X/Z source compiler

This batch changes only `server-business/Online/ActiveSkills/IndraRootCombatArithmetic.cs` in production. The existing staff51/L1 settlement now obtains X/Z and PA/PB/PC/PD/PX from actual bounded original Lua evaluation and the already-published `SourceSingleXzDamageParameters` compiler. It adds no new skill, level, child201, target, state, missile or equipment admission.

## Verified source and execution

Original GS commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.
Original script: `script/skill/少林禅僧/因陀罗雷印破.lua`.
Original blob: `cd679f339ad32cac31148ab046c9fc944e3a2a23`.
Original SHA256: `0662677a5e34bf1548cabeb90d3eedcd33402f8534dcdce7b72b72c5484aef78`, 1246 bytes.

The existing source hash and byte-count check remain mandatory. The new consumer also verifies the original7016-byte `skillfunctions.lua` and its existing SHA256 before `OriginalManaBatch.ReadLevel`. The source master catalog supplies the maximum8 bound, but this caller still reads and executes L1 only.

The actual L1 records contain exactly one `damage_life` with X180, Z100, M0, A..F/Y0, PA0/PB20/PC0/PD100/PX100. Both state and immediate categories are empty. The base category has child1 probability0 and factor0; no child201 is executed. Cost is `cost_mana_point,65` and remains the separate existing cost owner's responsibility.

The existing `ActiveSkillArithmetic.ResolveFactor` receives parsed X and Z in their original argument positions. Its checked integer truncate-X-then-add-Z behavior, staff sampling, two probability0 override draws, factor probability and critical draw schedule remain unchanged. The source value0/level-difference0/skill-level1 probability inputs remain unchanged. Contracts, neutral-Series NEW settlement, hit handling despite original UseAR0, fixed defense, cooldowns and other explicitly NEW behavior are not altered or presented as original GS parity.

## Cost-only variants cannot expand damage authority

Do not load damage through `RuntimeSkillCostSource.ReadConfiguredLevel` here: its existing `NEW-test-variant` format deliberately permits alternate mana scripts. Before this batch, such a variant changed cost, not the hardcoded original damage. Reading that alternate script for damage would silently expand its authority.

Instead the damage consumer reads the already deployed and pinned `CombatSkills/Resources/indra/51.lua`, while the cost owner continues reading its configured runtime-skill source. No pin, cost schema or cost behavior is changed. The original damage bytes and helper are verified before compilation; an altered damage script or even a cost-only modified script cannot replace the original damage source. The process-local parsed-parameter cache is immutable and is not a hot reload mechanism.

## Validation boundaries

The new executable includes a complete frozen oracle of `IndraRootCombatArithmetic` from main `286810ff9971d9d16eef72ded3aed9d7c680920b`, with only the class name changed. It compares complete traces, including actual sampled attack/weapon, HP, outcome, both random streams, draw counts and identity, across1025 probability seeds, three external seeds and three current HP values (9225 traces).

The test also uses the existing cost manifest parser and actual runtime Lua reader with an isolated output-directory mana65→66 variant. Original damage remains unchanged. Original damage/helper mutation, wrong staff identity, level, generation, inventory revision and HP domains are rejected. It creates no Store, listener, game, deployment or user save. Therefore these are real pure arithmetic consumer tests, not full Store transaction, cold-reopen, network or end-to-end cast tests.

Read-only inspection of current-main `BusinessStore.MobileBladeRootCombat.cs` confirms its existing51 branch invokes this Resolve method after the existing staff snapshot validation. That production call site is unchanged.

Actual verification: clean independent Host/test build using .NET8.0.426 and Lua5.5.1 completed with zero warnings/errors. Final test passed9250 checks, including9225 whole arithmetic trace equalities (8757 hit cases,468 miss cases). The first production parameter-cache load occurred while the mana66 variant source was active, and still returned the original X180/Z100. The test restored its isolated runtime source bytes in a finally block. No live user data was used.
