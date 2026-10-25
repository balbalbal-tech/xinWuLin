# Pinned helper observables v3: preserve quirks, do not repair source

This bounded data-reader tranche audits all178 unique-script levels rejected after the Int32 expansion. Evidence for all12 affected scripts (source paths, original Git blobs, byte SHA256, examples, supported/rejected levels) is in `source-audit.json`. The original helper SHA remains `1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818`; no original Lua/ELF/gameplay was run.

## Source-proven distinctions

- **Singleton is not a constant:** helper Link lines129–132 returns-1 when getn(points)<2, before looking at any point. ID1100's `damage_factor_z={{1,18}}` therefore yields-1, not18. Empty curves likewise return-1. The v3 reader preserves that result.
- **Extra literal keys are not extra factors:** GetSkillLevelData's fixed MAGIC_FACTORS at lines204–223 never reads `probability_factor_z` (ID2539) or `damage_factor_h` (IDs2937/2938). These keys remain in preserved raw source but do not become factors. Defaults and vector ordering stay unchanged. V3 ignores unqueried named fields only after the entire input passes the same bounded literal parser; arbitrary expressions/functions/duplicate keys remain forbidden.
- **Misnested category is not repaired:** IDs2573/2576 place `magic` and factors directly on the category table, not an ordinal record. GetSkillLevelData lines199–201 sees category[1]==nil and returns the no-record sentinel-1. V3 emits no damage record for this category; it does not wrap it in an invented record. ID2576's valid missile records still appear. These source quirks are not evidence that the skill has intended working gameplay.
- **Unused repeated-X segment can be harmless:** Line's denominator is relevant only to the segment Link selects. ID118 has `{{1,8},{8,50},{8,75}}`; the first enclosing segment wins at level8, yielding50, not75. All eight indexed levels are finite.
- **A partly finite source stays partly blocked:** 龙腾四海 (IDs30067/30079/30085) uses `{{1,5},{10,50},{10,100}}`. Levels1–10 are finite, with level10 yielding50. Levels11–20 select the final zero-width segment for extrapolation and give non-finite results; they remain outside the reader's finite-Int32 contract. No clamp, endpoint substitution or forced success is introduced.

The remaining failures are not all equivalent: ID2444 selects a zero-width unequal-Y segment at level1 (0/0); it remains non-finite, with downstream native handling unclaimed. ID222 puts missile-shaped records in MAGIC_IMME without `magic`; the helper obtains nil and attempts concatenation, so no valid string record is proven. IDs1793/30023 contain duplicate keys; their assignment precedence is deliberately not emulated even though Lua can parse such table constructors. None is repaired or admitted.

## Narrow implementation and version boundaries

Current `ReadLevel` selects helper-observable v3 shapes. X remains1..1000 and nondecreasing; integer tokens and finite/floored result remain signedInt32. Selected zero denominators fail the unchanged result-domain gate. Unsupported syntax, category set, byte/node/depth/table budgets, integer parsing, helper hash, names and fixed factor order remain fenced. Conic is still unsupported. These Lua double/floor/extrapolation rules are unrelated to native binary32/nil LinearValue.

`ReadLevelMillionV1` still reproduces historical±1m snapshots. New explicit `ReadLevelInt32V2` preserves the prior shape gates for v2 Int32 cohorts and their authoring/integrity tool; the existing literal-configuration historical fixtures also call v2. The v2 pilot and complete2256-level generated output were reproduced byte-for-byte under the v3 production class. Older snapshots are not silently relabelled.

## Results and data cohort

Across all2420 pinned scripts,24032 previously accepted v2 levels have identical category/index/value strings. V3 newly reads119 unique-script levels across8scripts; an independent pinned-AST helper oracle matches397 records. Nineteen boundary/shape fixtures pass. Remaining59 unique-script levels:11non-finite-result,40duplicate-key,8missing-magic.

The separate gzip `literal-levels.helper-v3.v1.json.gz` has10 master rows (Dragon aliases included):139 readable row-levels and30 explicitly rejected Dragon row-levels. All original row/source identities and maxima remain. Fully blocked source rows are documented in the audit, not presented as successful data. Existing v1/v2 cohorts, embedded aggregate coverage and playable/learning registration are not changed. No raw source copies or deployment resources are added.

Only minimal pure-reader/tools compilation was performed here; parent coordinates Host integration/publication. No gameplay or original execution.
