# Source literal levels: inventory 16

This data-only inventory uses the generic pinned source compiler and its bounded gzip carrier mode. It supersedes the unpublished plain-JSON candidate without changing any canonical configuration byte. The source bundle is unchanged; only the level artifact carrier is compressed. Original GS commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-16.v1.json dd2b0c7e5e43ad94958b235efd079bb3b1a5c948df446ab6c30e57de812d6f3c config/skill-configuration/literal-levels.inventory-16.v1.json.gz
```

Use `--write-inventory` and a new `.json.gz` destination to regenerate. Source bundle SHA-256: `dd2b0c7e5e43ad94958b235efd079bb3b1a5c948df446ab6c30e57de812d6f3c`. Gzip carrier: 47436 bytes, SHA-256 `32e3e402f7d2d319bddc9fde0bc8ba8a304bde93ea2f84dea7d44af5c4b2ef8a`. Canonical uncompressed JSON: 1154457 bytes, SHA-256 `4a952166c30ddc5e49d90f44cb83616c1671adcf3808647dff72c171d6a694cd`; byte-identical to the previously reviewed plain candidate.

## Coverage and restrictions

132 exact original scripts map to 134 available source rows: 125 fully parsed rows / 1682 levels and 9 rows / 62 unsupported levels. The 2761 outside-inventory rows are not a global coverage verdict. Existing per-level records, unsupported reasons and original raw bodies are unchanged.

All source Git blobs, sizes, SHA-256 values, exact paths/case and master/index/level joins are authenticated before generation. Each level uses its source level and pinned helper semantics, not a copied level-one projection. Unknown grammar/formulas/targets/actions remain unsupported; missing costs do not imply free casting. Table defaults are not merged with scripts where native precedence is unproven. Runtime admission, existing18 MP policies,8 table-gas owners and six primary profile families are unchanged.

## Validation

Original source identity/disjointness checks, deterministic repeated carrier bytes, zero gzip MTIME, strict regenerated-carrier verification, trailing-carrier rejection and exact decoded equality to the reviewed canonical plain bytes passed. The verifier regenerates bounded expected bytes and compares the supplied carrier; it does not decompress untrusted input. Compression uses .NET SDK8.0.415/runtime8.0.21 Linuxx64. Cross-platform/runtime compressed-bit identity is not claimed; canonical payload SHA-256 is separately recorded. No bound was widened and no Lua/GS execution, gameplay test, listener, default launch or full Host/client build is claimed. See `GENERIC-GZIP-CARRIER.md` for the carrier contract.
