# GS35 primary source-parameter consumption

This increment changes only the already admitted GS35 level-one primary handler. It does not migrate the other five Luohan-family entry points, grant new levels/children, dispatch fetter, change target policy, or recover original clock units. Existing NEW timing, RNG order, defense inputs and health/proof gates remain unchanged.

Previously LuohanRootCombatArithmetic validated C# LuohanSource.Row data and repeated X95 / probability constants. It now lazily validates the same complete legacy row, then reads the pinned deployed GS script with the shared six-category reader, requires the exact known damage_life record, and caches parsed coefficients. The actual primary damage X and probability inputs consume that cache. LuohanSource.Row's remaining C# arrays are not claimed to have been migrated.

RuntimeSkillCostSource.ReadConfiguredLevel is source-data access, not execution admission. It requires an existing (SourceSkillId, Level) runtime configuration row, matching master-row identity and script path, legal source level, pinned table/helper/script bytes, and existing path/symlink checks. Missing/mismatched source data fails; there is no constant fallback. Lazy caches both the successful parse and any first-load exception for the process lifetime. After repairing a deployment input or native bridge, restart the process; changing a file does not retry a previously failed Lazy instance. Existing cost validation behavior is preserved.

## Explicit runtime dependency

Unlike the old pure C# GS35 row check, first GS35 ValidateSource/Resolve now requires the existing native Lua bridge and these deployed inputs:

- config/runtime-skill-costs.json, unchanged current 26-row capability configuration.
- config/runtime-skill-sources/native/skills.txt: 470245 bytes, SHA256 6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5.
- config/runtime-skill-sources/native/skillfunctions.lua: 7016 bytes, SHA256 1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818.
- config/runtime-skill-sources/gas/35.lua: 1319 bytes, SHA256 43cf934188f3603fe8d9838f789fdb1d48466772c3b33ac7d168eda96c1ed734.

The runtime-skill-costs.json content item is declared in shared/Jianxia2.Shared.csproj with build/publish copy metadata; BusinessHost references that project, so ordinary SDK project-reference content propagation supplies it. The new focused regression project additionally copies it explicitly. This copy chain has been inspected, not executed with MSBuild here.

The existing BusinessHost project copies config/runtime-skill-sources/**/* to both build and publish outputs, links OriginalManaBatch, references the existing ModernLua project, and embeds SourceSkills.MasterTable. The new LuohanConfiguredSource test project references BusinessHost and explicitly copies the four source/config inputs above. Existing inspected Luohan-family Host tests reference BusinessHost rather than directly compiling this arithmetic file; client/shared-only projects do not use it. This was a targeted 39-project inspection, not a full test-repository proof.

Source35 and helper were fetched at b9167f5eeab66c88ab023d68cf7d31e2a896795e. Connector text normalization was reversed to GBK and independently checked against Git blob IDs 89b36bfea8d85595879d0c98f68e0df9b5d726eb / 2df0ce373692db6a3e2b807351070e50c304bce7 and the SHA256 values above. No source asset was rewritten.

Prepared regression checks cover the exact Lua damage vector, parameter projection, state remaining data-only, repeated lazy validation, and rejection of unconfigured level/child lookups. They require the existing Lua bridge in the user's environment. They have not been compiled or run here. No cloud game acceptance was performed.
