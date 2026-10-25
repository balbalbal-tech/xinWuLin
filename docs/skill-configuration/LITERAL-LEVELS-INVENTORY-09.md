# Source literal levels: inventory 09

Data-only expansion for 丐帮净衣 and 丐帮污衣, using the unchanged generic pinned-inventory compiler. All 74 original GS scripts are fixed to commit `5988037fa7f800370581c30c23d3b12a37655a9c`. GB18030 bytes are preserved as base64 and authenticated by original Git blob, size and SHA-256 against the independently pinned source index. No per-skill, family or batch code is added.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-09.v1.json 572d015a6fb3e8162dd40ab4993ebc5af6871638b8ac2c2366d0410d4844cc63 config/skill-configuration/literal-levels.inventory-09.v1.json
```

Regenerate with `--write-inventory` and a new destination. Bundle: 142557 bytes, SHA-256 `572d015a6fb3e8162dd40ab4993ebc5af6871638b8ac2c2366d0410d4844cc63`. Output: 420876 bytes, SHA-256 `dc1815bb75a42f2eda01731f110411f11ad0e52118a23aee175db5b08c91b290`.

## Coverage

This inventory has 90 available rows: 75 fully parsed rows / 554 levels, and 15 rows / 121 unsupported levels. Unsupported identities and reasons:

```json
[
  {
    "sourceSkillId": 105,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 118,
    "reasons": [
      "literal_skill_unsupported:curve_point_or_function"
    ]
  },
  {
    "sourceSkillId": 530,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 533,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 536,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 539,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 542,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1960,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1963,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1966,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1969,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1972,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2330,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2333,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2338,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  }
]
```

All unsupported raw source remains retained. No integer bounds, expressions or formulas are guessed or widened. This output is non-cumulative; its 2805 outside-inventory rows are not a global coverage verdict.

Its rows are disjoint from cumulative batch 03 and inventories 04 through 08. Their union covers 574 of 2895 available rows: 540 fully parsed rows / 3504 levels, 34 rows / 196 unsupported levels, and 2321 rows outside the union. Configuration coverage is not playability.

## Unchanged limits and validation

Each level uses its own source level and pinned helper semantics, never a copied level-one result. Table/script defaults are not merged where native precedence remains unproven; absent cost records do not imply free casting. Unknown targets, actions, effects and formulas remain unsupported. Runtime admission, existing 18 MP policies, 8 table-gas owners and six primary profile families remain unchanged.

All original body identities, index joins, deterministic repeated generation, canonical verification, output-tamper rejection and disjoint union accounting passed. No Lua or GS binary execution, gameplay test, listener, default launch or full Host/client build was performed or claimed.
