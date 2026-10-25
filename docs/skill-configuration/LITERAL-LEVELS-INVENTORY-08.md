# Source literal levels: inventory 08

Data-only expansion for 唐门 and 唐门任侠, using the unchanged generic pinned-inventory compiler. All 87 original GS scripts are fixed to commit `5988037fa7f800370581c30c23d3b12a37655a9c`. GB18030 bytes are preserved as base64 and authenticated by original Git blob, size and SHA-256 against the independently pinned source index. No per-skill, family or batch code is added.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-08.v1.json 43779be1576d7ea8f98fced27e6556e2a8c64eed1e6f91a02dc6dc5bb16395dc config/skill-configuration/literal-levels.inventory-08.v1.json
```

Regenerate with `--write-inventory` and a new destination. Bundle: 167922 bytes, SHA-256 `43779be1576d7ea8f98fced27e6556e2a8c64eed1e6f91a02dc6dc5bb16395dc`. Output: 462867 bytes, SHA-256 `9bfe579881cd185d884ef5dfe25c7325c5c7c82d72d704c70bda92fbd2059d62`.

## Coverage

This inventory has 96 available rows: 91 fully parsed rows / 673 levels, and 5 rows / 17 unsupported levels. Unsupported identities and reasons:

```json
[
  {
    "sourceSkillId": 74,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1829,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1875,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2306,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2309,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  }
]
```

All unsupported raw source remains retained. No integer bounds, expressions or formulas are guessed or widened. This output is non-cumulative; its 2799 outside-inventory rows are not a global coverage verdict.

Its rows are disjoint from cumulative batch 03 and inventories 04 through 07. Their union covers 484 of 2895 available rows: 465 fully parsed rows / 2950 levels, 19 rows / 75 unsupported levels, and 2411 rows outside the union. Configuration coverage is not playability.

## Unchanged limits and validation

Each level uses its own source level and pinned helper semantics, never a copied level-one result. Table/script defaults are not merged where native precedence remains unproven; absent cost records do not imply free casting. Unknown targets, actions, effects and formulas remain unsupported. Runtime admission, existing 18 MP policies, 8 table-gas owners and six primary profile families remain unchanged.

All original body identities, index joins, deterministic repeated generation, canonical verification, output-tamper rejection and disjoint union accounting passed. No Lua or GS binary execution, gameplay test, listener, default launch or full Host/client build was performed or claimed.
