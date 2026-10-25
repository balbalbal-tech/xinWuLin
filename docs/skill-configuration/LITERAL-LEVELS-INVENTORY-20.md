# Source literal levels: inventory 20

This data-only inventory uses the generic pinned source compiler and its bounded gzip carrier mode. It supersedes the unpublished plain-JSON candidate without changing any canonical configuration byte. The source bundle is unchanged; only the level artifact carrier is compressed. Original GS commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

## Reproduce

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`, then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-20.v1.json f62396ba2e17db623c42556e01665a00eb439643e181b7aa8721d809615bc3d9 config/skill-configuration/literal-levels.inventory-20.v1.json.gz
```

Use `--write-inventory` and a new `.json.gz` destination to regenerate. Source bundle SHA-256: `f62396ba2e17db623c42556e01665a00eb439643e181b7aa8721d809615bc3d9`. Gzip carrier: 43487 bytes, SHA-256 `cf494620e8f2ccc77bf881b0fe22ccb65e50815b9e9828e2901030918429388a`. Canonical uncompressed JSON: 690914 bytes, SHA-256 `4185bf52b620dd1e90245f9ac6e0d60722d61f952a6c3e3799d7173dec9090fc`; byte-identical to the previously reviewed plain candidate.

## Coverage and restrictions

150 exact original scripts map to 169 available source rows: 146 fully parsed rows / 1180 levels and 23 rows / 380 unsupported levels. The 2726 outside-inventory rows are not a global coverage verdict. Existing per-level records, unsupported reasons and original raw bodies are unchanged.

All source Git blobs, sizes, SHA-256 values, exact paths/case and master/index/level joins are authenticated before generation. Each level uses its source level and pinned helper semantics, not a copied level-one projection. Unknown grammar/formulas/targets/actions remain unsupported; missing costs do not imply free casting. Table defaults are not merged with scripts where native precedence is unproven. Runtime admission, existing18 MP policies,8 table-gas owners and six primary profile families are unchanged.

## Validation

Original source identity/disjointness checks, deterministic repeated carrier bytes, zero gzip MTIME, strict regenerated-carrier verification, trailing-carrier rejection and exact decoded equality to the reviewed canonical plain bytes passed. The verifier regenerates bounded expected bytes and compares the supplied carrier; it does not decompress untrusted input. Compression uses .NET SDK8.0.415/runtime8.0.21 Linuxx64. Cross-platform/runtime compressed-bit identity is not claimed; canonical payload SHA-256 is separately recorded. No bound was widened and no Lua/GS execution, gameplay test, listener, default launch or full Host/client build is claimed. See `GENERIC-GZIP-CARRIER.md` for the carrier contract.

## Unmaterialized source transport exception

`script/skill/外传新增/太一塔/荒火鎏金.lua` is indexed at original Git blob `5f80d4107ce592d98f59e60d298779a1199f0ebc`, 1260 bytes. The text connector replaced an invalid byte with a Unicode replacement character; reconstructed GB18030 was 1263 bytes and failed identity. Base64 mode also encoded the transformed text; the direct blob reader rejected non-UTF8 content. The source is excluded rather than repaired or guessed and remains within the unmaterialized denominator. All 150 included sources pass exact original identity checks.
