# Learning experience: exact source parameters, unchanged admission

One bounded teacher-point reader now supplies experience parameters for Luohan35 and the existing live CombatTeacher1228 consumer. It extracts the first and optional second teacher keypoint's third cells, after verifying the complete teacher and helper source hashes. It does not execute Lua, interpolate player-level requirements, evaluate prerequisites, grant skills or deduct anything.

## Proven mechanism

The original `script/global/技能树操作.lua` function `get_learn_need_exp` uses **current** skill level, not next level:

`floor(baseExperience + (currentLevel - 1) * currentLevel * incrementExperience / 2)`.

Numeric zero is valid in Lua, not nil/false; both first acquisition (current0) and first upgrade (current1) cost the base amount. Within this bounded nonnegative integer domain, current×(current−1) is even, so checked integer arithmetic is exactly the source floor expression. The parser obtains the existing maximum from the final teacher point and rejects outside-domain current levels.

- Luohan35: base1500, increment1200, existing maximum7; costs1500,1500,2700,5100,8700,13500,19500.
- Existing1228: base90000, increment24000, existing maximum8; costs90000,90000,114000,162000,234000,330000,450000,594000.

`LuohanSource.LearningExperience` is lazily derived when queried, rather than adding source reads to every cast/row construction. The active `CombatTeacher1228.ExperienceCost` now consumes parsed parameters; its prior invalid-current-level guard remains first. Its existing Quote, cash=experience/2, maximum handling, prerequisites, faction/route checks and deduction paths are untouched.

## Source identity and explicit dependency

Original GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`.

- `script/中原一区/少林/npc/玄苦.lua`: Git blob `bb9a06191ce2131ccdeaadbd0004fd435ca76f04`, SHA-256 `38a0a045df27eb274cf6e57a939667959aec76609efb0f99cbfe0cea857228d3`,2247 original GB18030 bytes. The exact bytes are newly packaged as ASCII `CombatSkills/Resources/teacher/luohan35.source.base64` (2997 bytes including newline), decoded and hash-verified before parsing. Existing Host wildcard content wiring already copies this directory; no project/resource edit is required.
- Existing1228 teacher `script/西南区/翠烟/npc/胡曼成.lua`: Git blob `f34ed22a60afca7a8eff64c19e76ad14db8ce1b7`, SHA-256 `dade0a4b34c7c095f5888fd2120bf0a4fb9add8a911ed1c5a8f6fe48fd3863e7`. Existing deployed `teacher.lua` is reused, not duplicated.
- Existing deployed `skill_tree.lua`: Git blob `f29dd8887093ed360db3112f39abd7e5b8ec1c94`, SHA-256 `e00f08664e7e00b68f30326e767edbf6db5038b469599fc05ca36317847db361`,3661 bytes. Exact original helper bytes were independently recovered and matched the already-deployed file.

Successful parameter reads are immutable process-local lazy snapshots. Missing/tampered source fails closed, not back to numeric constants. Static cost queries now require the already-deployed1228 teacher/helper; Luohan experience queries additionally require the new base64 source file. No new runtime-cost row, skills, levels or source evaluator expression is admitted.

## Deliberately unchanged learning-level requirements

The teacher points and source caller for `LinearValue(nextLevel,2,...)` were found, but the native `LinearValue` implementation has not been established in this tranche. Therefore Luohan `LearningLevels` and1228 `RequiredLevel` remain unchanged. No generalized interpolation, original-learning-completeness claim or alteration of player-level admission is inferred from the experience formula. Luohan prerequisites, current receipts, source caches, clocks and gameplay remain as before.

## Bounded verification

Standalone real-reader compile: zero warnings/errors. All15 existing experience values match;21 source identity, malformed teacher, duplicate/missing/noncanonical point and current-level-domain cases reject. Tool links production parser directly without Host or signature stubs.

```sh
dotnet run --project tools/learning-experience-integrity/LearningExperienceIntegrity.csproj -c Release -- <repository-root> [luohan-teacher-base64]
```

Cumulative Host/source-deployment integration compilation remains parent-coordinated. No learning transaction, cast, RNG, Host entry point or Lua/GS runtime was executed.
