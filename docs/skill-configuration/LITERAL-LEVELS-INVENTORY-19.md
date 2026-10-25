# Source literal levels: inventory 19

This data-only inventory uses the generic pinned source compiler and its bounded gzip carrier mode. It supersedes the unpublished plain-JSON candidate without changing any canonical configuration byte. The source bundle is unchanged; only the level artifact carrier is compressed. Original GS commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-19.v1.json 8c8dd2df82cf12345c614f5b816f505515564fb1ca755cb12e35cec1da206759 config/skill-configuration/literal-levels.inventory-19.v1.json.gz
```

Use `--write-inventory` and a new `.json.gz` destination to regenerate. Source bundle SHA-256: `8c8dd2df82cf12345c614f5b816f505515564fb1ca755cb12e35cec1da206759`. Gzip carrier: 40762 bytes, SHA-256 `8302ed8d5dde3a248966d900debb6f8e5a2f265b0990fc0f2c177ea86d611ff1`. Canonical uncompressed JSON: 573651 bytes, SHA-256 `3e3db1934f20ef83ab4b2be5b5cb63cbcfc70b7e9ae037bd5b6062ea020f9c07`; byte-identical to the previously reviewed plain candidate.

## Coverage and restrictions

153 exact original scripts map to 164 available source rows: 142 fully parsed rows / 970 levels and 22 rows / 102 unsupported levels. The 2731 outside-inventory rows are not a global coverage verdict. Existing per-level records, unsupported reasons and original raw bodies are unchanged.

All source Git blobs, sizes, SHA-256 values, exact paths/case and master/index/level joins are authenticated before generation. Each level uses its source level and pinned helper semantics, not a copied level-one projection. Unknown grammar/formulas/targets/actions remain unsupported; missing costs do not imply free casting. Table defaults are not merged with scripts where native precedence is unproven. Runtime admission, existing18 MP policies,8 table-gas owners and six primary profile families are unchanged.

## Validation

Original source identity/disjointness checks, deterministic repeated carrier bytes, zero gzip MTIME, strict regenerated-carrier verification, trailing-carrier rejection and exact decoded equality to the reviewed canonical plain bytes passed. The verifier regenerates bounded expected bytes and compares the supplied carrier; it does not decompress untrusted input. Compression uses .NET SDK8.0.415/runtime8.0.21 Linuxx64. Cross-platform/runtime compressed-bit identity is not claimed; canonical payload SHA-256 is separately recorded. No bound was widened and no Lua/GS execution, gameplay test, listener, default launch or full Host/client build is claimed. See `GENERIC-GZIP-CARRIER.md` for the carrier contract.
