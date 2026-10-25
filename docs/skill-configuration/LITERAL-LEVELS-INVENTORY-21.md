# Source literal levels: inventory 21

This data-only inventory uses the generic pinned source compiler and its bounded gzip carrier mode. It supersedes the unpublished plain-JSON candidate without changing any canonical configuration byte. The source bundle is unchanged; only the level artifact carrier is compressed. Original GS commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-21.v1.json a1a1212ecff9b8368b9878e6b39a863a07484c07df99d23865aef79d96f5ad05 config/skill-configuration/literal-levels.inventory-21.v1.json.gz
```

Use `--write-inventory` and a new `.json.gz` destination to regenerate. Source bundle SHA-256: `a1a1212ecff9b8368b9878e6b39a863a07484c07df99d23865aef79d96f5ad05`. Gzip carrier: 50244 bytes, SHA-256 `fa989bd8cf1765152786700cbe011f86d595a895683681c8a755a3bae661a99f`. Canonical uncompressed JSON: 926738 bytes, SHA-256 `0eb24cc1ad3af45ae7c106239c2e70f1226a6424c843b433e116ad80e3a3eecf`; byte-identical to the previously reviewed plain candidate.

## Coverage and restrictions

137 exact original scripts map to 279 available source rows: 268 fully parsed rows / 2769 levels and 11 rows / 45 unsupported levels. The 2616 outside-inventory rows are not a global coverage verdict. Existing per-level records, unsupported reasons and original raw bodies are unchanged.

All source Git blobs, sizes, SHA-256 values, exact paths/case and master/index/level joins are authenticated before generation. Each level uses its source level and pinned helper semantics, not a copied level-one projection. Unknown grammar/formulas/targets/actions remain unsupported; missing costs do not imply free casting. Table defaults are not merged with scripts where native precedence is unproven. Runtime admission, existing18 MP policies,8 table-gas owners and six primary profile families are unchanged.

## Validation

Original source identity/disjointness checks, deterministic repeated carrier bytes, zero gzip MTIME, strict regenerated-carrier verification, trailing-carrier rejection and exact decoded equality to the reviewed canonical plain bytes passed. The verifier regenerates bounded expected bytes and compares the supplied carrier; it does not decompress untrusted input. Compression uses .NET SDK8.0.415/runtime8.0.21 Linuxx64. Cross-platform/runtime compressed-bit identity is not claimed; canonical payload SHA-256 is separately recorded. No bound was widened and no Lua/GS execution, gameplay test, listener, default launch or full Host/client build is claimed. See `GENERIC-GZIP-CARRIER.md` for the carrier contract.
