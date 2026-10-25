# Source literal levels: inventory 07

Data-only expansion for 峨嵋俗家 and 峨嵋出家, using the unchanged generic pinned-inventory compiler. All 83 original GS scripts are fixed to commit `5988037fa7f800370581c30c23d3b12a37655a9c`. GB18030 bytes are preserved as base64 and authenticated by original Git blob, size and SHA-256 against the independently pinned source index. No per-skill, family or batch code is added.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-07.v1.json c7782f637a3b94ffc3d597bf3c1c3a9814a342b8722fc72a6d86826f1a3943e7 config/skill-configuration/literal-levels.inventory-07.v1.json
```

Regenerate with `--write-inventory` and a new destination. Bundle: 170824 bytes, SHA-256 `c7782f637a3b94ffc3d597bf3c1c3a9814a342b8722fc72a6d86826f1a3943e7`. Output: 404320 bytes, SHA-256 `63a3925fb082d7fffece8f371260ccd6165414980135a0248cc8a0bfd6b5b848`.

## Coverage

This inventory has 85 available rows: 82 fully parsed rows / 435 levels, and 3 rows / 10 unsupported levels. Unsupported identities and reasons:

```json
[
  {
    "sourceSkillId": 222,
    "reasons": [
      "literal_skill_unsupported:magic_record_shape"
    ]
  },
  {
    "sourceSkillId": 89,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2409,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  }
]
```

All unsupported raw source remains retained. No integer bounds, expressions or formulas are guessed or widened. This output is non-cumulative; its 2810 outside-inventory rows are not a global coverage verdict.

Its rows are disjoint from cumulative batch 03 and inventories 04 through 06. Their union covers 388 of 2895 available rows: 374 fully parsed rows / 2277 levels, 14 rows / 58 unsupported levels, and 2507 rows outside the union. Configuration coverage is not playability.

## Unchanged limits and validation

Each level uses its own source level and pinned helper semantics, never a copied level-one result. Table/script defaults are not merged where native precedence remains unproven; absent cost records do not imply free casting. Unknown targets, actions, effects and formulas remain unsupported. Runtime admission, existing 18 MP policies, 8 table-gas owners and six primary profile families remain unchanged.

All original body identities, index joins, deterministic repeated generation, canonical verification, output-tamper rejection and disjoint union accounting passed. No Lua or GS binary execution, gameplay test, listener, default launch or full Host/client build was performed or claimed.
