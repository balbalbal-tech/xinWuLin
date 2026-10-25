# Source literal levels: inventory 06

Data-only expansion using the unchanged generic pinned-inventory compiler: 85 exact original `script/skill/武当道家` scripts from GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`. GB18030 source bytes are preserved as base64 with original Git blob, size and SHA-256, independently authenticated against the fixed source index.

## Verify or regenerate

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-06.v1.json 3bc8a243f5dc40df0f458bb00dac35bedad9b2289fa1e1781203fab3164af92a config/skill-configuration/literal-levels.inventory-06.v1.json
```

Use `--write-inventory` and a new output path to regenerate. Source bundle: 165518 bytes, SHA-256 `3bc8a243f5dc40df0f458bb00dac35bedad9b2289fa1e1781203fab3164af92a`. Level output: 499374 bytes, SHA-256 `f22a528f1ab47894453f65fda4552daaf41a4dde7ec620104a53e22c77633a89`.

## Coverage and restrictions

This inventory maps 85 scripts to 93 source rows. 92 rows / 671 levels parse successfully. Row 2316 retains one unsupported level (`literal_skill_unsupported:integer_domain`) with its original bytes preserved. No packed integer interpretation or parser bound expansion is introduced.

The output is non-cumulative: its 2802 outside-inventory rows are not a global coverage statement. Rows are disjoint from cumulative batch 03 and inventories 04–05. Their union covers 303 of 2895 rows: 292 fully parsed rows / 1842 levels, 11 rows / 48 unsupported levels, and 2592 rows outside the union. These numbers describe configuration materialization, not playable skills.

Every level uses its source level and pinned helper semantics, not level-one reuse. Table/script defaults remain separate because native precedence is not established. Missing costs do not mean free casts. Unproven actions, targets, effects and formulas remain unsupported.

All 85 original source identities, original-index joins, deterministic repeated generation, canonical verification, output-tamper rejection and disjoint union accounting passed. No C# registration, parser, or runtime policy changed. Existing 18 MP policies, 8 table-gas owners and six primary profile families remain unchanged. No Lua or GS executable, gameplay test, listener or default launch was run; no full Host/client build is claimed.
