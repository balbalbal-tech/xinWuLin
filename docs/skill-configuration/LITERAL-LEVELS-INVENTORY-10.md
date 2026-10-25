# Source literal levels: inventory 10

Data-only expansion for 五毒 source directories, using the unchanged generic pinned-inventory compiler. All 76 original GS scripts are fixed to commit `5988037fa7f800370581c30c23d3b12a37655a9c`. GB18030 bytes are preserved as base64 and authenticated by original Git blob, size and SHA-256 against the independently pinned source index. No per-skill, family or batch code is added.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-10.v1.json 19145815bb0cc64870e50c8016619d9e359c52c46e1ccd7246fc47d2a704ae36 config/skill-configuration/literal-levels.inventory-10.v1.json
```

Regenerate with `--write-inventory` and a new destination. Bundle: 157201 bytes, SHA-256 `19145815bb0cc64870e50c8016619d9e359c52c46e1ccd7246fc47d2a704ae36`. Output: 216632 bytes, SHA-256 `6fc6e73c8cc091fbac33d41833425dd0508facd7fcba37fc34244bae0a657f41`.

## Coverage

This inventory has 85 available rows: 44 fully parsed rows / 192 levels, and 41 rows / 222 unsupported levels. Unsupported identities and reasons:

```json
[
  {
    "sourceSkillId": 348,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 351,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 352,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 354,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 356,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 357,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 358,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 359,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 360,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 361,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 362,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 363,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 376,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 377,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 384,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 385,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 386,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 387,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 388,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 389,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 390,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 391,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 392,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 393,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 394,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 395,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 396,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 397,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 398,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 399,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 774,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2430,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2431,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2433,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2434,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2435,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2436,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2437,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2438,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2439,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  },
  {
    "sourceSkillId": 2440,
    "reasons": [
      "literal_skill_unsupported:integer_domain"
    ]
  }
]
```

All unsupported raw source remains retained. No integer bounds, expressions or formulas are guessed or widened. This output is non-cumulative; its 2810 outside-inventory rows are not a global coverage verdict.

Its rows are disjoint from cumulative batch 03 and inventories 04 through 09. Their union covers 659 of 2895 available rows: 584 fully parsed rows / 3696 levels, 75 rows / 418 unsupported levels, and 2236 rows outside the union. Configuration coverage is not playability.

## Unchanged limits and validation

Each level uses its own source level and pinned helper semantics, never a copied level-one result. Table/script defaults are not merged where native precedence remains unproven; absent cost records do not imply free casting. Unknown targets, actions, effects and formulas remain unsupported. Runtime admission, existing 18 MP policies, 8 table-gas owners and six primary profile families remain unchanged.

All original body identities, index joins, deterministic repeated generation, canonical verification, output-tamper rejection and disjoint union accounting passed. No Lua or GS binary execution, gameplay test, listener, default launch or full Host/client build was performed or claimed.
