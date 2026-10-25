# Source literal levels: inventory 11

Data-only expansion for 昆仑剑尊 and 昆仑天师, using the unchanged generic pinned-inventory compiler. All 96 original GS scripts are fixed to commit `5988037fa7f800370581c30c23d3b12a37655a9c`. GB18030 bytes are preserved as base64 and authenticated by original Git blob, size and SHA-256 against the independently pinned source index. No per-skill, family or batch code is added.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-11.v1.json bb3017ef94ca989960a4263d99219be84803984a1391d286ed9c0328fb6618ea config/skill-configuration/literal-levels.inventory-11.v1.json
```

Regenerate with `--write-inventory` and a new destination. Bundle: 181157 bytes, SHA-256 `bb3017ef94ca989960a4263d99219be84803984a1391d286ed9c0328fb6618ea`. Output: 366237 bytes, SHA-256 `d1cb6b29d0e547bd450b03809fcb150f253f2bfabbcc022437bf121833b196b4`.

## Coverage

This inventory has 108 available rows: 95 fully parsed rows / 471 levels, and 13 rows / 49 unsupported levels. Unsupported identities and reasons:

```json
[
  {
    "sourceSkillId": 1031,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1046,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1052,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1839,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1841,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1843,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1887,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1888,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1889,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 1890,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2347,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2349,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2352,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  }
]
```

All unsupported raw source remains retained. No integer bounds, expressions or formulas are guessed or widened. This output is non-cumulative; its 2787 outside-inventory rows are not a global coverage verdict.

Its rows are disjoint from cumulative batch 03 and inventories 04 through 10. Their union covers 767 of 2895 available rows: 679 fully parsed rows / 4167 levels, 88 rows / 467 unsupported levels, and 2128 rows outside the union. Configuration coverage is not playability.

## Unchanged limits and validation

Each level uses its own source level and pinned helper semantics, never a copied level-one result. Table/script defaults are not merged where native precedence remains unproven; absent cost records do not imply free casting. Unknown targets, actions, effects and formulas remain unsupported. Runtime admission, existing 18 MP policies, 8 table-gas owners and six primary profile families remain unchanged.

All original body identities, index joins, deterministic repeated generation, canonical verification, output-tamper rejection and disjoint union accounting passed. No Lua or GS binary execution, gameplay test, listener, default launch or full Host/client build was performed or claimed.
