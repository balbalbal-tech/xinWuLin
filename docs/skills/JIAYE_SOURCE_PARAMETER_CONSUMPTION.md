# GS36 L1 primary parameters, without new skill admission

This change removes the repeated GS36 damage X75 and probability inputs from the existing Type1 consumer. JiayeRootCombatArithmetic first performs every existing closed-source validation, then reads the already configured GS36 level-one source through RuntimeSkillCostSource.ReadConfiguredLevel, requires the unique index-one damage record to equal the complete known vector, and caches SourceDamageLifeParameters. The shared Luohan Type1 consumer uses this cache for GS36 just as it already did for GS35. Other four entry points remain unchanged.

The exact vector is damage_life,0,0,0,0,0,0,0,75,0,0,0,20,0,100,100. All coefficients, cap zero and probability fields must match; nonzero caps remain rejected. This is not a new configurable execution mechanism, nor permission to edit balance through this closed handler. RNG draw order, checked integer arithmetic, defense, caller modifiers, weapon sampling, target/equipment/owner gates and original contract strings are unchanged. No clock, client presentation, Next179, replacement180 or fetter execution is added. Existing NEW clocks are not asserted to be original timing units.

## Source and deployment

Source revision: balbalbal-tech/gs 5988037fa7f800370581c30c23d3b12a37655a9c.

- settings/skill/skills.txt: Git blob 965d2b04a914b5aa486dfa7ddb920beb4487b56d, SHA256 6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5, 470245 bytes.
- GS36 physical row36: SHA256 45509946fe83904c511ca1188cfed90f1505e6b4bba40be78db774c7659a9ddd.
- script/skill/少林武僧/迦叶腿.lua, deployed config/runtime-skill-sources/gas/36.lua: Git blob 7406c95dd6008b27b2c7a9a60ccd74b4e500a985, SHA256 45cd2fad54005dcc185f2167e7c7bd8ffc5864b4015695dce89ae4d930ed51a8, 1317 bytes. Connector text was restored to GBK and both source hashes and byte length verified; no source file is changed by this batch.
- skillfunctions.lua: Git blob 2df0ce373692db6a3e2b807351070e50c304bce7, SHA256 1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818, 7016 bytes.

The existing runtime configuration owns this (36,1) row. ReadConfiguredLevel checks the master row, legal configured level and script identity, hashes actual table/helper/script bytes, then invokes the existing Lua bridge. First GS36 ValidateSource/Resolve now requires that bridge and deployed inputs. Missing source, wrong hash, incompatible record or unavailable bridge is an error, not a constant fallback. Lazy caches both success and failure for the process lifetime; repair requires restart rather than a silent hot retry.

BusinessHost's existing Content glob copies all runtime-skill-sources to build and publish outputs. Shared's content entry supplies runtime-skill-costs.json through its project reference. The new JiayeConfiguredSource project references the real Host and additionally copies the four required inputs explicitly; its assembly name uses the existing Host InternalsVisibleTo. No replacement runtime, reflection or source stub is used. Project-reference content propagation was inspected, not run in MSBuild.

The current tests subtree's 1159 csproj/props/targets were matched to exact provider Git blobs and scanned. No explicit direct Compile entry names either modified arithmetic file. JingangRootArithmetic has a pre-existing conditional ActiveSkills/*.cs glob against a HostSnapshot; its source-mode dependencies already include GS35's same reader, and this batch does not claim to repair or execute that historical mode. Relevant Jiaye and whole-Host tests reference the real Host. This is a bounded test-project dependency scan, not whole-repository runtime acceptance.

## Checks and limits

The added C# regression reads the actual configured Lua output, compares all parameters, checks stable cache reference, compares factor draws and full Type1 traces against prior constant inputs across boundary values/seeds, verifies checked overflow agreement, and rejects unconfigured levels and child179 lookup. It has not been compiled or executed here. Python checks are source/pin/XML and arithmetic-input equivalence checks only, not Lua execution or game acceptance.

At the audited main 2cc56b6b9a14357329ff9712959d195afa9d9d71, the master catalog contains 2895 source rows and 61 columns. runtime-skill-costs contains 26 distinct existing level-one capability rows, constrained to pre-existing execution templates. Those 26 rows are not 26 universal mechanisms, and importing the master table is not support for every skill, level, state, missile or visual effect. This patch changes neither count nor execution admission.
