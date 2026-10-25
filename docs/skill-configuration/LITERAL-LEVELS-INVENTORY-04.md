# Source literal levels: inventory 04

This data-only inventory uses the generic pinned-inventory compiler. No skill, family, or batch-specific C# registration is added. It preserves 52 original `script/skill/少林俗家` files as base64 GB18030 bytes from GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`. Every path, case, size and original Git blob is independently checked against the fixed original source index before parsing.

## Reproduce and verify

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-04.v1.json 30ff2d9851521a862f00f9707ae6790d78018d4fe655c7363d9676ea2d3707af config/skill-configuration/literal-levels.inventory-04.v1.json
```

Use `--write-inventory` with a new destination to regenerate. The source bundle is 102551 bytes, SHA-256 `30ff2d9851521a862f00f9707ae6790d78018d4fe655c7363d9676ea2d3707af`. Generated levels are 198332 bytes, SHA-256 `8e1d196e42c23015256acc34498b0f07081d61cc5bb737ca6ca0fe1a0979a168`.

## Coverage and limits

- This inventory alone: 52 scripts map to 54 source rows; 52 rows have 267 supported literal/helper-Line levels.
- Rows 23 and 2361 retain 11 unsupported levels with `literal_skill_unsupported:integer_domain`; original bytes remain available. Packed or out-of-domain integers are not silently coerced, omitted, or interpreted as free costs.
- The output is explicitly non-cumulative. Its 2841 outside-inventory rows do not mean globally unconfigured rows.
- Its rows are disjoint from cumulative batch 03. Their union covers 149 of 2895 source rows: 141 fully parsed rows / 784 levels, 8 rows / 41 unsupported levels, and 2746 rows outside the materialized union. This is configuration coverage, not gameplay support.
- Each level is parsed using its own source level and pinned helper rules; level-one results are not copied across levels. Original table and script values remain separate because native default precedence has not been established.
- No Lua, original GS executable, listener, or gameplay test is executed. Runtime admission, existing 18 MP policies, 8 table-gas owners and six primary profile families remain unchanged. Unknown effects, targets and executable actions remain unsupported by this export.

Validation: original Git blob/size/SHA checks for all 52 bodies, independent source-index joins, deterministic repeated generation, canonical verification, output-tamper rejection, and disjoint union accounting passed with the unchanged generic authoring compiler. This data-only increment does not claim a full Host/client build or runtime playability.
