# Opaque literal materialization: inventories 15-18

Data-only source syntax preservation, not numeric execution or added playable skills. No compiler or runtime code changes.

## Inventory 15

155 original scripts; 154 preserved syntax trees; 1 explicitly unsupported syntax scripts. 3752 exact integer lexemes include 22 opaque oversized tokens across 7 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-15.v1.json e026e812e22af1b966a1e449de48bf560e6afead5c85d4b2f1f7155c401a714f config/skill-configuration/literal-opaque.inventory-15.v1.json.gz
```

Carrier: 90277 bytes, SHA-256 `f92cfc274699d0f75c692d998d8573a7b7667eacf1437d47c82e856825f3539d`. Canonical payload: 2159025 bytes, SHA-256 `cd40f27418e3b6b81a20ea61fa41853945c0d4ef1797d56ac6083b7dd13913b3`.

Computed-level SHA-256 `03ac4b720b0313cd946643c49c050b376a9a645917f15e1b2ab3027b1d5e588c` is unchanged: 207 available rows, 199 fully parsed rows / 3521 levels, 8 rows / 112 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[{"path": "script/skill/npc技能/孙悟空冲撞.lua", "reason": "opaque_syntax_unsupported:duplicate_key"}]`.

## Inventory 16

132 original scripts; 132 preserved syntax trees; 0 explicitly unsupported syntax scripts. 4274 exact integer lexemes include 20 opaque oversized tokens across 9 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-16.v1.json dd2b0c7e5e43ad94958b235efd079bb3b1a5c948df446ab6c30e57de812d6f3c config/skill-configuration/literal-opaque.inventory-16.v1.json.gz
```

Carrier: 108353 bytes, SHA-256 `754b04e4761bc49c0461b8bdc072ff683fb9384ce5c4f730ec8c2ad0a574c901`. Canonical payload: 2412930 bytes, SHA-256 `4e951dc47dd47810a10d860acd7190af24a6efac2f82902da4655e34d27b800a`.

Computed-level SHA-256 `4a952166c30ddc5e49d90f44cb83616c1671adcf3808647dff72c171d6a694cd` is unchanged: 134 available rows, 125 fully parsed rows / 1682 levels, 9 rows / 62 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Inventory 17

116 original scripts; 116 preserved syntax trees; 0 explicitly unsupported syntax scripts. 1806 exact integer lexemes include 10 opaque oversized tokens across 5 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-17.v1.json b34a31a2bf978e17db9abf3041c106b2c6819967dc61ea039f98d7ae1cec2618 config/skill-configuration/literal-opaque.inventory-17.v1.json.gz
```

Carrier: 51848 bytes, SHA-256 `5e17988e9ecb33e0e93c357f06700626404b4cc7c9fb458a45a91d6fc637d1a5`. Canonical payload: 1199227 bytes, SHA-256 `af19fc8552a09af316abd3765bbbd2eb395d0e8447992d8130cdc7fe949ae90b`.

Computed-level SHA-256 `d4ace0e4d68cb92b56629a945e5b4816095404cf4a85ed2f1128fba6c4698f81` is unchanged: 119 available rows, 114 fully parsed rows / 2280 levels, 5 rows / 100 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Inventory 18

99 original scripts; 99 preserved syntax trees; 0 explicitly unsupported syntax scripts. 1914 exact integer lexemes include 34 opaque oversized tokens across 13 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-18.v1.json c8885c23d5c652203922bd98d709009ac5ac730232a11ecd8b4af4acff934878 config/skill-configuration/literal-opaque.inventory-18.v1.json.gz
```

Carrier: 53558 bytes, SHA-256 `f86dac9cfb4470d056edfabbc234e3a7e5df1c80af612cf6eb2f0d71f5c599be`. Canonical payload: 1211747 bytes, SHA-256 `9a0584c5b13926d4372b4fab8a7fc0b1b7bc7004431e2af0eeab79e46f23aab9`.

Computed-level SHA-256 `1d78ae7580a55deeea6a44516ca2a2475c34e071dd7d34c5c1f584dce4274b4a` is unchanged: 105 available rows, 92 fully parsed rows / 1551 levels, 13 rows / 242 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Validation and restrictions

All 502 original bodies match the fixed GS index and commit `5988037fa7f800370581c30c23d3b12a37655a9c`; all 11746 integer-token original-byte slices roundtrip exactly, including 86 oversized tokens. Raw bodies remain in their pinned source inventories, including unsupported syntax. Repeated gzip identity, strict canonical verification, unchanged computed-level hashes/counts and trailing-carrier rejection passed for every output.

Use `--write-opaque-inventory` with a new destination to regenerate. Exact compressed-byte reproduction uses .NET SDK 8.0.415 / runtime 8.0.21 on Linux x64. Cross-platform/runtime deflate bit identity is not claimed; canonical payload hashes remain the semantic identity. Verification regenerates bounded bytes without decompressing supplied artifacts. All outputs fit the unchanged 12 MiB script-record, 16 MiB canonical and 8 MiB carrier limits. No limit was widened.

These are non-cumulative syntax inventories, not global computed-level or runtime coverage. No packed interpretation, oversized interpolation, unknown function, effect or target is inferred. The unchanged trust gate still computes existing bounded levels; only the opaque-token layer performs no numeric evaluation. Runtime admission, costs and primary profiles remain unchanged. No Lua/GS executable, gameplay test, listener or default launch ran. See `OPAQUE-LITERAL-SYNTAX.md` and `OPAQUE-GZIP-CARRIER.md` for contracts.
