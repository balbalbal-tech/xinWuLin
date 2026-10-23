# Full GS skill master-table configuration

This change imports all 2,895 unique source skill IDs and all 61 source columns from GS commit 5988037fa7f800370581c30c23d3b12a37655a9c. It does not use the truncated client worlddb table. Source byte identity and each physical row hash are retained. Five empty maximum-level values and one empty name are preserved rather than invented.

The generic importer produces one deployment JSON. BusinessServer loads its shared immutable embedded snapshot before opening the store or starting networking, and exposes the immutable catalogue through SourceSkills.Find/Require. No per-skill C# case is added. ConfiguredSkillResourceCost.Require also resolves the source skill through this catalogue and enforces its configured maximum level before the existing cost and owner gates. The existing cost amounts and combat owners remain unchanged.

Client presentation joins SourceSkillId to its GS skill key. All columns remain indexed exactly as the original header, including the two trailing empty columns; do not convert the header directly into a dictionary that would drop duplicate empty names.

## Boundaries

Master-table availability is not cast admission. 2,854 rows reference level scripts. This batch does not execute all those Lua scripts or implement all their effects, summons, states, missiles, callbacks or chains. The machine-readable capabilities report lists configured cost levels from the existing cost configuration, unexpanded level scripts, unresolved source references and presentation dependencies. It is a coverage report, not a new allowlist.

FormerSkillID values 35876 and 38951 are absent as direct IDs in this table; their original encoding/semantics remain unresolved and are retained, not silently corrected. Existing execution handlers and permission checks are not relaxed.

## Regenerate

Run tools/SkillConfiguration/import_gs_skills.py with the original GS settings/skill/skills.txt and the output server-business/Online/ActiveSkills/Resources/source-skill-catalog-v1.json. Optionally pass --cost-configuration config/runtime-skill-costs.json and --capability-report docs/skills/source-skill-capabilities-v1.json. The importer rejects source bytes that do not match the pinned GS table. A deliberate source-version update changes tools/SkillConfiguration/source-manifest.json (or --source-manifest), not runtime C# or hundreds of entries. The runtime validates source identity formats rather than hardcoding a particular commit. Source lines are provenance, must be positive and unique, and need not be contiguous or sorted.

The JSON is embedded, so deployment requires rebuilding the Host. No cloud gameplay acceptance is performed; functional acceptance belongs to the user. Python importer tests and deterministic regeneration are development checks only. Full Host compilation has not been performed in this restored environment.
