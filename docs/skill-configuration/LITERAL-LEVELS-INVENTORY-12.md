# Source literal levels: inventory 12

Data-only expansion for 翠烟灵女 and 翠烟舞仙, using the unchanged generic pinned-inventory compiler. All 120 original GS scripts are fixed to commit `5988037fa7f800370581c30c23d3b12a37655a9c`. GB18030 bytes are preserved as base64 and authenticated by original Git blob, size and SHA-256 against the independently pinned source index. No per-skill, family or batch code is added.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-12.v1.json fb8ffa88f1f8ff82ff12dedbe031b38cad6ce8aa3e5f848805ab78b45661a374 config/skill-configuration/literal-levels.inventory-12.v1.json
```

Regenerate with `--write-inventory` and a new destination. Bundle: 225459 bytes, SHA-256 `fb8ffa88f1f8ff82ff12dedbe031b38cad6ce8aa3e5f848805ab78b45661a374`. Output: 492306 bytes, SHA-256 `e248101c13c6a24419305ac630f205091e83bf73469ad176646a2ea562a250d3`.

## Coverage

This inventory has 120 available rows: 117 fully parsed rows / 661 levels, and 3 rows / 13 unsupported levels. Unsupported identities and reasons:

```json
[
  {
    "sourceSkillId": 1172,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1224,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2400,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  }
]
```

All unsupported raw source remains retained. No integer bounds, expressions or formulas are guessed or widened. This output is non-cumulative; its 2775 outside-inventory rows are not a global coverage verdict.

Its rows are disjoint from cumulative batch 03 and inventories 04 through 11. Their union covers 887 of 2895 available rows: 796 fully parsed rows / 4828 levels, 91 rows / 480 unsupported levels, and 2008 rows outside the union. Configuration coverage is not playability.

## Unchanged limits and validation

Each level uses its own source level and pinned helper semantics, never a copied level-one result. Table/script defaults are not merged where native precedence remains unproven; absent cost records do not imply free casting. Unknown targets, actions, effects and formulas remain unsupported. Runtime admission, existing 18 MP policies, 8 table-gas owners and six primary profile families remain unchanged.

All original body identities, index joins, deterministic repeated generation, canonical verification, output-tamper rejection and disjoint union accounting passed. No Lua or GS binary execution, gameplay test, listener, default launch or full Host/client build was performed or claimed.
