# Source literal levels: inventory 15

This data-only inventory uses the generic pinned source compiler and its bounded gzip carrier mode. It supersedes the unpublished plain-JSON candidate without changing any canonical configuration byte. The source bundle is unchanged; only the level artifact carrier is compressed. Original GS commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-15.v1.json e026e812e22af1b966a1e449de48bf560e6afead5c85d4b2f1f7155c401a714f config/skill-configuration/literal-levels.inventory-15.v1.json.gz
```

Use `--write-inventory` and a new `.json.gz` destination to regenerate. Source bundle SHA-256: `e026e812e22af1b966a1e449de48bf560e6afead5c85d4b2f1f7155c401a714f`. Gzip carrier: 61280 bytes, SHA-256 `941c17b2653d0fa2df68d97b119619d429b37099f9ae355cf8a3080019d04906`. Canonical uncompressed JSON: 1661810 bytes, SHA-256 `03ac4b720b0313cd946643c49c050b376a9a645917f15e1b2ab3027b1d5e588c`; byte-identical to the previously reviewed plain candidate.

## Coverage and restrictions

155 exact original scripts map to 207 available source rows: 199 fully parsed rows / 3521 levels and 8 rows / 112 unsupported levels. The 2688 outside-inventory rows are not a global coverage verdict. Existing per-level records, unsupported reasons and original raw bodies are unchanged.

All source Git blobs, sizes, SHA-256 values, exact paths/case and master/index/level joins are authenticated before generation. Each level uses its source level and pinned helper semantics, not a copied level-one projection. Unknown grammar/formulas/targets/actions remain unsupported; missing costs do not imply free casting. Table defaults are not merged with scripts where native precedence is unproven. Runtime admission, existing18 MP policies,8 table-gas owners and six primary profile families are unchanged.

## Validation

Original source identity/disjointness checks, deterministic repeated carrier bytes, zero gzip MTIME, strict regenerated-carrier verification, trailing-carrier rejection and exact decoded equality to the reviewed canonical plain bytes passed. The verifier regenerates bounded expected bytes and compares the supplied carrier; it does not decompress untrusted input. Compression uses .NET SDK8.0.415/runtime8.0.21 Linuxx64. Cross-platform/runtime compressed-bit identity is not claimed; canonical payload SHA-256 is separately recorded. No bound was widened and no Lua/GS execution, gameplay test, listener, default launch or full Host/client build is claimed. See `GENERIC-GZIP-CARRIER.md` for the carrier contract.
