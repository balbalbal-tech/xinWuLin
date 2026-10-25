# Opaque literal materialization: inventories 11-13

Data-only source syntax preservation, not numeric execution or added playable skills. No compiler or runtime code changes.

## Inventory 11

96 original scripts; 96 preserved syntax trees; 0 explicitly unsupported syntax scripts. 3038 exact integer lexemes include 30 opaque oversized tokens across 13 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-11.v1.json bb3017ef94ca989960a4263d99219be84803984a1391d286ed9c0328fb6618ea config/skill-configuration/literal-opaque.inventory-11.v1.json.gz
```

Carrier: 78194 bytes, SHA-256 `a7a3638363e0afc2d17bf2e94cc83e4429429c63027231b9b73697360134c192`. Canonical payload: 1744046 bytes, SHA-256 `c7383d6f441cedc9bdbee39ac4b4ea68be833d6372ae0549130e0180d8488dce`.

Computed-level SHA-256 `d1cb6b29d0e547bd450b03809fcb150f253f2bfabbcc022437bf121833b196b4` is unchanged: 108 available rows, 95 fully parsed rows / 471 levels, 13 rows / 49 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Inventory 12

120 original scripts; 120 preserved syntax trees; 0 explicitly unsupported syntax scripts. 3696 exact integer lexemes include 8 opaque oversized tokens across 3 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-12.v1.json fb8ffa88f1f8ff82ff12dedbe031b38cad6ce8aa3e5f848805ab78b45661a374 config/skill-configuration/literal-opaque.inventory-12.v1.json.gz
```

Carrier: 95430 bytes, SHA-256 `2d2e992cf5fa843958d57b839d17958b66abc9435fd755642e2b1de73ba772e7`. Canonical payload: 2132146 bytes, SHA-256 `bd10c8a318f9e2186053298d029b99dfe1b7235ec32e579cdc4e79042eefee20`.

Computed-level SHA-256 `e248101c13c6a24419305ac630f205091e83bf73469ad176646a2ea562a250d3` is unchanged: 120 available rows, 117 fully parsed rows / 661 levels, 3 rows / 13 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Inventory 13

155 original scripts; 155 preserved syntax trees; 0 explicitly unsupported syntax scripts. 4340 exact integer lexemes include 84 opaque oversized tokens across 32 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-13.v1.json 85f7a99363d472a6bf8fad1e0d36247802b23935836489e519e375a6db019d25 config/skill-configuration/literal-opaque.inventory-13.v1.json.gz
```

Carrier: 110810 bytes, SHA-256 `90695aa5f868ed852ba72466561e9d8f5aa0f61a90e502a61fb816499a9dad85`. Canonical payload: 2542785 bytes, SHA-256 `a4e4696ee299be8cac2ceb28c50c8af2a9dfda8eea3867702e85f09590318df5`.

Computed-level SHA-256 `7b342277bbdc5d58aecb0ca92dc34dd9e881aa77943f0c94b7ee43eb8f56d684` is unchanged: 155 available rows, 122 fully parsed rows / 724 levels, 33 rows / 229 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Validation and restrictions

All 371 original bodies match the fixed GS index and commit `5988037fa7f800370581c30c23d3b12a37655a9c`; all 11074 integer-token original-byte slices roundtrip exactly, including 122 oversized tokens. Raw bodies remain in their pinned source inventories, including unsupported syntax. Repeated gzip identity, strict canonical verification, unchanged computed-level hashes/counts and trailing-carrier rejection passed for every output.

Use `--write-opaque-inventory` with a new destination to regenerate. Exact compressed-byte reproduction uses .NET SDK 8.0.415 / runtime 8.0.21 on Linux x64. Cross-platform/runtime deflate bit identity is not claimed; canonical payload hashes remain the semantic identity. Verification regenerates bounded bytes without decompressing supplied artifacts. All outputs fit the unchanged 12 MiB script-record, 16 MiB canonical and 8 MiB carrier limits. No limit was widened.

These are non-cumulative syntax inventories, not global computed-level or runtime coverage. No packed interpretation, oversized interpolation, unknown function, effect or target is inferred. The unchanged trust gate still computes existing bounded levels; only the opaque-token layer performs no numeric evaluation. Runtime admission, costs and primary profiles remain unchanged. No Lua/GS executable, gameplay test, listener or default launch ran. See `OPAQUE-LITERAL-SYNTAX.md` and `OPAQUE-GZIP-CARRIER.md` for contracts.
