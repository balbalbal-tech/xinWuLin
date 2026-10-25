# Opaque literal materialization: inventories 19-23

Data-only source syntax preservation, not numeric execution or added playable skills. No compiler or runtime code changes.

## Inventory 19

153 original scripts; 153 preserved syntax trees; 0 explicitly unsupported syntax scripts. 2550 exact integer lexemes include 90 opaque oversized tokens across 22 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-19.v1.json 8c8dd2df82cf12345c614f5b816f505515564fb1ca755cb12e35cec1da206759 config/skill-configuration/literal-opaque.inventory-19.v1.json.gz
```

Carrier: 68664 bytes, SHA-256 `d0ed24ebd63219493b54efd85a62f87ebcae97daf6a3323abfefbbc0bd91f163`. Canonical payload: 1650265 bytes, SHA-256 `1592ec46ee9b089a41c6e3b2a34331033cb6e3f0a609e275496e607bf969d4da`.

Computed-level SHA-256 `3e3db1934f20ef83ab4b2be5b5cb63cbcfc70b7e9ae037bd5b6062ea020f9c07` is unchanged: 164 available rows, 142 fully parsed rows / 970 levels, 22 rows / 102 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Inventory 20

150 original scripts; 149 preserved syntax trees; 1 explicitly unsupported syntax scripts. 3480 exact integer lexemes include 61 opaque oversized tokens across 21 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-20.v1.json f62396ba2e17db623c42556e01665a00eb439643e181b7aa8721d809615bc3d9 config/skill-configuration/literal-opaque.inventory-20.v1.json.gz
```

Carrier: 90955 bytes, SHA-256 `4d5ab2b20be10a0109af3913cf39e9fcc59d83e310893f957c13925eb8b33370`. Canonical payload: 2101736 bytes, SHA-256 `61c8fa428371f7027dad8c71fb4271e8af448a0f7bbe41a8e553fbc7b0de3f2c`.

Computed-level SHA-256 `4185bf52b620dd1e90245f9ac6e0d60722d61f952a6c3e3799d7173dec9090fc` is unchanged: 169 available rows, 146 fully parsed rows / 1180 levels, 23 rows / 380 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[{"path": "script/skill/外传新增/剑荡燕云/烟雨迷离标记.lua", "reason": "opaque_syntax_unsupported:duplicate_key"}]`.

## Inventory 21

137 original scripts; 137 preserved syntax trees; 0 explicitly unsupported syntax scripts. 3868 exact integer lexemes include 19 opaque oversized tokens across 9 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-21.v1.json a1a1212ecff9b8368b9878e6b39a863a07484c07df99d23865aef79d96f5ad05 config/skill-configuration/literal-opaque.inventory-21.v1.json.gz
```

Carrier: 101831 bytes, SHA-256 `1ed084967acdfdb3134fdbad28cc4162bbf2ec714d57ad6ae4ab70d8a8856c96`. Canonical payload: 2243998 bytes, SHA-256 `d482acf71e58dfe34d3765b23002b8001b42e1e9cd22f9fc1b3a80dc6213a2cc`.

Computed-level SHA-256 `0eb24cc1ad3af45ae7c106239c2e70f1226a6424c843b433e116ad80e3a3eecf` is unchanged: 279 available rows, 268 fully parsed rows / 2769 levels, 11 rows / 45 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Inventory 22

120 original scripts; 120 preserved syntax trees; 0 explicitly unsupported syntax scripts. 1500 exact integer lexemes include 15 opaque oversized tokens across 4 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-22.v1.json 8e53ed322fb751e7f315384233fc00a27087337bc8a64c9e54cf2c08ad882089 config/skill-configuration/literal-opaque.inventory-22.v1.json.gz
```

Carrier: 45590 bytes, SHA-256 `4f03bc4a92d806ab8ed7f7dafc9fc94a4a9b9fb5f282f5474f019afe04f977c5`. Canonical payload: 1014664 bytes, SHA-256 `8eed3237fb1995926beac8ee0619426358a8d51c81455347eeb829669ac0a48d`.

Computed-level SHA-256 `5dab4a197f1dca81db292f16ef57f170622ea0b421f48d88e28b33353f0382ec` is unchanged: 171 available rows, 163 fully parsed rows / 2863 levels, 8 rows / 150 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Inventory 23

190 original scripts; 190 preserved syntax trees; 0 explicitly unsupported syntax scripts. 3176 exact integer lexemes include 46 opaque oversized tokens across 22 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-23.v1.json cb61a0ad3cacc3b2b44d498c450f6194cc29a80b3dd442f32bb75bbb1b8a75ba config/skill-configuration/literal-opaque.inventory-23.v1.json.gz
```

Carrier: 81291 bytes, SHA-256 `c9aae67a0d1e1e668b947b44790f76805a2706aa8522803953ff78dab5acd623`. Canonical payload: 2055440 bytes, SHA-256 `d361d11e9f63b1d1bca33df051899ca0e28a0978799f0969da6f01afc0b210e2`.

Computed-level SHA-256 `87915a10aa560b551c3b94622b15082242c7391dcb87848182eb123e841e8df0` is unchanged: 225 available rows, 200 fully parsed rows / 3316 levels, 25 rows / 234 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Validation and restrictions

All 750 original bodies match the fixed GS index and commit `5988037fa7f800370581c30c23d3b12a37655a9c`; all 14574 integer-token original-byte slices roundtrip exactly, including 231 oversized tokens. Raw bodies remain in their pinned source inventories, including unsupported syntax. Repeated gzip identity, strict canonical verification, unchanged computed-level hashes/counts and trailing-carrier rejection passed for every output.

Use `--write-opaque-inventory` with a new destination to regenerate. Exact compressed-byte reproduction uses .NET SDK 8.0.415 / runtime 8.0.21 on Linux x64. Cross-platform/runtime deflate bit identity is not claimed; canonical payload hashes remain the semantic identity. Verification regenerates bounded bytes without decompressing supplied artifacts. All outputs fit the unchanged 12 MiB script-record, 16 MiB canonical and 8 MiB carrier limits. No limit was widened.

These are non-cumulative syntax inventories, not global computed-level or runtime coverage. No packed interpretation, oversized interpolation, unknown function, effect or target is inferred. The unchanged trust gate still computes existing bounded levels; only the opaque-token layer performs no numeric evaluation. Runtime admission, costs and primary profiles remain unchanged. No Lua/GS executable, gameplay test, listener or default launch ran. See `OPAQUE-LITERAL-SYNTAX.md` and `OPAQUE-GZIP-CARRIER.md` for contracts.
