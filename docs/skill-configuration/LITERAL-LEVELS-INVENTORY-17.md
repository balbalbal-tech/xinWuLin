# Source literal levels: inventory 17

This data-only inventory uses the generic pinned source compiler and its bounded gzip carrier mode. It supersedes the unpublished plain-JSON candidate without changing any canonical configuration byte. The source bundle is unchanged; only the level artifact carrier is compressed. Original GS commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-17.v1.json b34a31a2bf978e17db9abf3041c106b2c6819967dc61ea039f98d7ae1cec2618 config/skill-configuration/literal-levels.inventory-17.v1.json.gz
```

Use `--write-inventory` and a new `.json.gz` destination to regenerate. Source bundle SHA-256: `b34a31a2bf978e17db9abf3041c106b2c6819967dc61ea039f98d7ae1cec2618`. Gzip carrier: 41030 bytes, SHA-256 `0d2acf7495e6602054eee130c137755d3604b09e6d575b96a60571deefa77dfd`. Canonical uncompressed JSON: 1126326 bytes, SHA-256 `d4ace0e4d68cb92b56629a945e5b4816095404cf4a85ed2f1128fba6c4698f81`; byte-identical to the previously reviewed plain candidate.

## Coverage and restrictions

116 exact original scripts map to 119 available source rows: 114 fully parsed rows / 2280 levels and 5 rows / 100 unsupported levels. The 2776 outside-inventory rows are not a global coverage verdict. Existing per-level records, unsupported reasons and original raw bodies are unchanged.

All source Git blobs, sizes, SHA-256 values, exact paths/case and master/index/level joins are authenticated before generation. Each level uses its source level and pinned helper semantics, not a copied level-one projection. Unknown grammar/formulas/targets/actions remain unsupported; missing costs do not imply free casting. Table defaults are not merged with scripts where native precedence is unproven. Runtime admission, existing18 MP policies,8 table-gas owners and six primary profile families are unchanged.

## Validation

Original source identity/disjointness checks, deterministic repeated carrier bytes, zero gzip MTIME, strict regenerated-carrier verification, trailing-carrier rejection and exact decoded equality to the reviewed canonical plain bytes passed. The verifier regenerates bounded expected bytes and compares the supplied carrier; it does not decompress untrusted input. Compression uses .NET SDK8.0.415/runtime8.0.21 Linuxx64. Cross-platform/runtime compressed-bit identity is not claimed; canonical payload SHA-256 is separately recorded. No bound was widened and no Lua/GS execution, gameplay test, listener, default launch or full Host/client build is claimed. See `GENERIC-GZIP-CARRIER.md` for the carrier contract.
