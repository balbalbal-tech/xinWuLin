# Source literal levels: inventory 05

Data-only expansion using the unchanged generic pinned-inventory compiler: 55 exact original `script/skill/武当俗家` scripts from GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`. Original GB18030 bytes are retained as base64 with original Git blob, byte count and SHA-256. Every identity and row/max-level binding is independently checked against the pinned original source index.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then verify:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-05.v1.json 9ee834ef83c8dbeaffdba4a94fad73866da9ee3a4426cfe52c7a373dfb369677 config/skill-configuration/literal-levels.inventory-05.v1.json
```

To regenerate, use `--write-inventory` with a new output path. Bundle: 102786 bytes, SHA-256 `9ee834ef83c8dbeaffdba4a94fad73866da9ee3a4426cfe52c7a373dfb369677`. Level data: 236858 bytes, SHA-256 `ae5983b0333ca7978d19f0422dfdd9b52b6e6a0a47e681a0ea6502705b18e8ae`.

## Coverage

This inventory maps 55 scripts to 61 source rows: 59 fully parsed rows / 387 levels, plus rows 149 and 2326 with 6 unsupported levels (`literal_skill_unsupported:integer_domain`). Original unsupported bodies are preserved; no parser bounds are widened or packed values guessed.

The artifact is not cumulative: its 2834 outside-inventory rows are not a global coverage verdict. Its rows are disjoint from cumulative batch 03 and inventory 04. Their union materializes 210 of 2895 rows, comprising 200 fully parsed rows / 1171 levels and 10 rows / 47 unsupported levels; 2685 rows remain outside that union.

Each level uses its own source level and the pinned helper Line semantics, not a copied level-one projection. Table defaults and script records are not merged where native precedence is unknown. Unsupported action, target, formula or effect execution remains unsupported. Missing cost records never imply free casting.

## Validation and unchanged policy

All 55 original blob/size/SHA identities, independent source-index joins, deterministic repeated generation, strict canonical verification, output-tamper rejection and disjoint union accounting passed. No C# tool/handler/registration changed for this inventory. No Lua/native GS execution, gameplay test or listener was used, and no full Host/client build is claimed. Existing runtime admission, 18 MP policies, 8 table-gas owners and six primary profile families are unchanged. Materialized configuration is not a claim that these skills are playable.
