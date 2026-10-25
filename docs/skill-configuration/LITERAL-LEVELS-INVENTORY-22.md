# Source literal levels: inventory 22

This data-only inventory uses the generic pinned source compiler and its bounded gzip carrier mode. It supersedes the unpublished plain-JSON candidate without changing any canonical configuration byte. The source bundle is unchanged; only the level artifact carrier is compressed. Original GS commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-22.v1.json 8e53ed322fb751e7f315384233fc00a27087337bc8a64c9e54cf2c08ad882089 config/skill-configuration/literal-levels.inventory-22.v1.json.gz
```

Use `--write-inventory` and a new `.json.gz` destination to regenerate. Source bundle SHA-256: `8e53ed322fb751e7f315384233fc00a27087337bc8a64c9e54cf2c08ad882089`. Gzip carrier: 44492 bytes, SHA-256 `3df4616ae39f8596860d4b04cbf76300fc6285e1d188a7ff7e716a2af91bd646`. Canonical uncompressed JSON: 988215 bytes, SHA-256 `5dab4a197f1dca81db292f16ef57f170622ea0b421f48d88e28b33353f0382ec`; byte-identical to the previously reviewed plain candidate.

## Coverage and restrictions

120 exact original scripts map to 171 available source rows: 163 fully parsed rows / 2863 levels and 8 rows / 150 unsupported levels. The 2724 outside-inventory rows are not a global coverage verdict. Existing per-level records, unsupported reasons and original raw bodies are unchanged.

All source Git blobs, sizes, SHA-256 values, exact paths/case and master/index/level joins are authenticated before generation. Each level uses its source level and pinned helper semantics, not a copied level-one projection. Unknown grammar/formulas/targets/actions remain unsupported; missing costs do not imply free casting. Table defaults are not merged with scripts where native precedence is unproven. Runtime admission, existing18 MP policies,8 table-gas owners and six primary profile families are unchanged.

## Validation

Original source identity/disjointness checks, deterministic repeated carrier bytes, zero gzip MTIME, strict regenerated-carrier verification, trailing-carrier rejection and exact decoded equality to the reviewed canonical plain bytes passed. The verifier regenerates bounded expected bytes and compares the supplied carrier; it does not decompress untrusted input. Compression uses .NET SDK8.0.415/runtime8.0.21 Linuxx64. Cross-platform/runtime compressed-bit identity is not claimed; canonical payload SHA-256 is separately recorded. No bound was widened and no Lua/GS execution, gameplay test, listener, default launch or full Host/client build is claimed. See `GENERIC-GZIP-CARRIER.md` for the carrier contract.
