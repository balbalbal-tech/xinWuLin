# Source literal levels: inventory 14

This data-only inventory uses the generic pinned source compiler and its bounded gzip carrier mode. It supersedes the unpublished plain-JSON candidate without changing any canonical configuration byte. The source bundle is unchanged; only the level artifact carrier is compressed. Original GS commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-14.v1.json a9706d65700f6311469aaea8c030eeced4682895205c5768e58f4c224225e39c config/skill-configuration/literal-levels.inventory-14.v1.json.gz
```

Use `--write-inventory` and a new `.json.gz` destination to regenerate. Source bundle SHA-256: `a9706d65700f6311469aaea8c030eeced4682895205c5768e58f4c224225e39c`. Gzip carrier: 64183 bytes, SHA-256 `b1b64333b93ce832df9f843aa03e099c91ea39aee9ffec02c7eba3713878239d`. Canonical uncompressed JSON: 1146599 bytes, SHA-256 `8ceb93c3ba19520051b979f12f26ad4291378263fe8c4655e5a5b05c4602ac20`; byte-identical to the previously reviewed plain candidate.

## Coverage and restrictions

192 exact original scripts map to 219 available source rows: 164 fully parsed rows / 1640 levels and 55 rows / 523 unsupported levels. The 2676 outside-inventory rows are not a global coverage verdict. Existing per-level records, unsupported reasons and original raw bodies are unchanged.

All source Git blobs, sizes, SHA-256 values, exact paths/case and master/index/level joins are authenticated before generation. Each level uses its source level and pinned helper semantics, not a copied level-one projection. Unknown grammar/formulas/targets/actions remain unsupported; missing costs do not imply free casting. Table defaults are not merged with scripts where native precedence is unproven. Runtime admission, existing18 MP policies,8 table-gas owners and six primary profile families are unchanged.

## Validation

Original source identity/disjointness checks, deterministic repeated carrier bytes, zero gzip MTIME, strict regenerated-carrier verification, trailing-carrier rejection and exact decoded equality to the reviewed canonical plain bytes passed. The verifier regenerates bounded expected bytes and compares the supplied carrier; it does not decompress untrusted input. Compression uses .NET SDK8.0.415/runtime8.0.21 Linuxx64. Cross-platform/runtime compressed-bit identity is not claimed; canonical payload SHA-256 is separately recorded. No bound was widened and no Lua/GS execution, gameplay test, listener, default launch or full Host/client build is claimed. See `GENERIC-GZIP-CARRIER.md` for the carrier contract.
