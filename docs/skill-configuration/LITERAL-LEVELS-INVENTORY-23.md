# Source literal levels: inventory 23

This data-only inventory uses the generic pinned source compiler and its bounded gzip carrier mode. It supersedes the unpublished plain-JSON candidate without changing any canonical configuration byte. The source bundle is unchanged; only the level artifact carrier is compressed. Original GS commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-23.v1.json cb61a0ad3cacc3b2b44d498c450f6194cc29a80b3dd442f32bb75bbb1b8a75ba config/skill-configuration/literal-levels.inventory-23.v1.json.gz
```

Use `--write-inventory` and a new `.json.gz` destination to regenerate. Source bundle SHA-256: `cb61a0ad3cacc3b2b44d498c450f6194cc29a80b3dd442f32bb75bbb1b8a75ba`. Gzip carrier: 63539 bytes, SHA-256 `5d504622b2f18c6f8c7c3591d703119f9c9d814e8047bd9317df235f5602b231`. Canonical uncompressed JSON: 1692063 bytes, SHA-256 `87915a10aa560b551c3b94622b15082242c7391dcb87848182eb123e841e8df0`; byte-identical to the previously reviewed plain candidate.

## Coverage and restrictions

190 exact original scripts map to 225 available source rows: 200 fully parsed rows / 3316 levels and 25 rows / 234 unsupported levels. The 2670 outside-inventory rows are not a global coverage verdict. Existing per-level records, unsupported reasons and original raw bodies are unchanged.

All source Git blobs, sizes, SHA-256 values, exact paths/case and master/index/level joins are authenticated before generation. Each level uses its source level and pinned helper semantics, not a copied level-one projection. Unknown grammar/formulas/targets/actions remain unsupported; missing costs do not imply free casting. Table defaults are not merged with scripts where native precedence is unproven. Runtime admission, existing18 MP policies,8 table-gas owners and six primary profile families are unchanged.

## Validation

Original source identity/disjointness checks, deterministic repeated carrier bytes, zero gzip MTIME, strict regenerated-carrier verification, trailing-carrier rejection and exact decoded equality to the reviewed canonical plain bytes passed. The verifier regenerates bounded expected bytes and compares the supplied carrier; it does not decompress untrusted input. Compression uses .NET SDK8.0.415/runtime8.0.21 Linuxx64. Cross-platform/runtime compressed-bit identity is not claimed; canonical payload SHA-256 is separately recorded. No bound was widened and no Lua/GS execution, gameplay test, listener, default launch or full Host/client build is claimed. See `GENERIC-GZIP-CARRIER.md` for the carrier contract.
