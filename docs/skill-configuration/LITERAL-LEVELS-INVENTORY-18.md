# Source literal levels: inventory 18

This data-only inventory uses the generic pinned source compiler and its bounded gzip carrier mode. It supersedes the unpublished plain-JSON candidate without changing any canonical configuration byte. The source bundle is unchanged; only the level artifact carrier is compressed. Original GS commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-18.v1.json c8885c23d5c652203922bd98d709009ac5ac730232a11ecd8b4af4acff934878 config/skill-configuration/literal-levels.inventory-18.v1.json.gz
```

Use `--write-inventory` and a new `.json.gz` destination to regenerate. Source bundle SHA-256: `c8885c23d5c652203922bd98d709009ac5ac730232a11ecd8b4af4acff934878`. Gzip carrier: 34865 bytes, SHA-256 `0702626bd03f736b3e63387a5cdcf5326ab5269d37596386395e1d5c4fceadd3`. Canonical uncompressed JSON: 823179 bytes, SHA-256 `1d78ae7580a55deeea6a44516ca2a2475c34e071dd7d34c5c1f584dce4274b4a`; byte-identical to the previously reviewed plain candidate.

## Coverage and restrictions

99 exact original scripts map to 105 available source rows: 92 fully parsed rows / 1551 levels and 13 rows / 242 unsupported levels. The 2790 outside-inventory rows are not a global coverage verdict. Existing per-level records, unsupported reasons and original raw bodies are unchanged.

All source Git blobs, sizes, SHA-256 values, exact paths/case and master/index/level joins are authenticated before generation. Each level uses its source level and pinned helper semantics, not a copied level-one projection. Unknown grammar/formulas/targets/actions remain unsupported; missing costs do not imply free casting. Table defaults are not merged with scripts where native precedence is unproven. Runtime admission, existing18 MP policies,8 table-gas owners and six primary profile families are unchanged.

## Validation

Original source identity/disjointness checks, deterministic repeated carrier bytes, zero gzip MTIME, strict regenerated-carrier verification, trailing-carrier rejection and exact decoded equality to the reviewed canonical plain bytes passed. The verifier regenerates bounded expected bytes and compares the supplied carrier; it does not decompress untrusted input. Compression uses .NET SDK8.0.415/runtime8.0.21 Linuxx64. Cross-platform/runtime compressed-bit identity is not claimed; canonical payload SHA-256 is separately recorded. No bound was widened and no Lua/GS execution, gameplay test, listener, default launch or full Host/client build is claimed. See `GENERIC-GZIP-CARRIER.md` for the carrier contract.
