# Opaque literal materialization: inventories 04-08

Data-only source syntax preservation, not numeric execution or added playable skills. No compiler or runtime code changes.

## Inventory 04

52 original scripts; 52 preserved syntax trees; 0 explicitly unsupported syntax scripts. 1902 exact integer lexemes include 6 opaque oversized tokens across 2 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-04.v1.json 30ff2d9851521a862f00f9707ae6790d78018d4fe655c7363d9676ea2d3707af config/skill-configuration/literal-opaque.inventory-04.v1.json.gz
```

Carrier: 50095 bytes, SHA-256 `1aef3987cbfb94973a95aac99ff0718cbe86efde0bc8c9d81b30449fb5d8220b`. Canonical payload: 1069579 bytes, SHA-256 `f3b745584783e86b2193303f04f1b908c86175cdf9734e55f33f6c01942a92d5`.

Computed-level SHA-256 `8e1d196e42c23015256acc34498b0f07081d61cc5bb737ca6ca0fe1a0979a168` is unchanged: 54 available rows, 52 fully parsed rows / 267 levels, 2 rows / 11 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Inventory 05

55 original scripts; 55 preserved syntax trees; 0 explicitly unsupported syntax scripts. 1952 exact integer lexemes include 4 opaque oversized tokens across 2 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-05.v1.json 9ee834ef83c8dbeaffdba4a94fad73866da9ee3a4426cfe52c7a373dfb369677 config/skill-configuration/literal-opaque.inventory-05.v1.json.gz
```

Carrier: 47268 bytes, SHA-256 `e7f7484c3dc7852d7ed0b8f2454e04658d375828f505e26833a31713af2f0205`. Canonical payload: 1073444 bytes, SHA-256 `5912752393bbb50a45c65267f504271329c8c2f1a989051e400a47f7567488d1`.

Computed-level SHA-256 `ae5983b0333ca7978d19f0422dfdd9b52b6e6a0a47e681a0ea6502705b18e8ae` is unchanged: 61 available rows, 59 fully parsed rows / 387 levels, 2 rows / 6 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Inventory 06

85 original scripts; 85 preserved syntax trees; 0 explicitly unsupported syntax scripts. 3958 exact integer lexemes include 4 opaque oversized tokens across 1 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-06.v1.json 3bc8a243f5dc40df0f458bb00dac35bedad9b2289fa1e1781203fab3164af92a config/skill-configuration/literal-opaque.inventory-06.v1.json.gz
```

Carrier: 96286 bytes, SHA-256 `8817782698910fcb64b9e2347c578f1ddef9a7374a8e25925af50716cbce6a32`. Canonical payload: 2097076 bytes, SHA-256 `73c7e21b2cb7d98a401ae570f572d5a13ec7cf311199447085f6c233f4d85066`.

Computed-level SHA-256 `f22a528f1ab47894453f65fda4552daaf41a4dde7ec620104a53e22c77633a89` is unchanged: 93 available rows, 92 fully parsed rows / 671 levels, 1 rows / 1 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Inventory 07

83 original scripts; 83 preserved syntax trees; 0 explicitly unsupported syntax scripts. 4224 exact integer lexemes include 6 opaque oversized tokens across 2 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-07.v1.json c7782f637a3b94ffc3d597bf3c1c3a9814a342b8722fc72a6d86826f1a3943e7 config/skill-configuration/literal-opaque.inventory-07.v1.json.gz
```

Carrier: 104049 bytes, SHA-256 `7df86581bd76f9097b4a9d0903b73ec9279b81d8cc6430b153968373cdfbe844`. Canonical payload: 2265661 bytes, SHA-256 `8207ee9a45b7185ed64e127de875455265fa4bbd74092e0a4080701f1ca1434f`.

Computed-level SHA-256 `63a3925fb082d7fffece8f371260ccd6165414980135a0248cc8a0bfd6b5b848` is unchanged: 85 available rows, 82 fully parsed rows / 435 levels, 3 rows / 10 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Inventory 08

87 original scripts; 87 preserved syntax trees; 0 explicitly unsupported syntax scripts. 3286 exact integer lexemes include 10 opaque oversized tokens across 5 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-08.v1.json 43779be1576d7ea8f98fced27e6556e2a8c64eed1e6f91a02dc6dc5bb16395dc config/skill-configuration/literal-opaque.inventory-08.v1.json.gz
```

Carrier: 81866 bytes, SHA-256 `1b03d074e25a6464e122df436310c3078e73abd75300273bd02610c0e223f75c`. Canonical payload: 1837998 bytes, SHA-256 `2833e0c9517091c1939f4b3cc6945db5d9362fab6dcadd2e5236386549e6d721`.

Computed-level SHA-256 `9bfe579881cd185d884ef5dfe25c7325c5c7c82d72d704c70bda92fbd2059d62` is unchanged: 96 available rows, 91 fully parsed rows / 673 levels, 5 rows / 17 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Validation and restrictions

All 362 original bodies match the fixed GS index and commit `5988037fa7f800370581c30c23d3b12a37655a9c`; all 15322 integer-token original-byte slices roundtrip exactly, including 30 oversized tokens. Raw bodies remain in their pinned source inventories, including unsupported syntax. Repeated gzip identity, strict canonical verification, unchanged computed-level hashes/counts and trailing-carrier rejection passed for every output.

Use `--write-opaque-inventory` with a new destination to regenerate. Exact compressed-byte reproduction uses .NET SDK 8.0.415 / runtime 8.0.21 on Linux x64. Cross-platform/runtime deflate bit identity is not claimed; canonical payload hashes remain the semantic identity. Verification regenerates bounded bytes without decompressing supplied artifacts. All outputs fit the unchanged 12 MiB script-record, 16 MiB canonical and 8 MiB carrier limits. No limit was widened.

These are non-cumulative syntax inventories, not global computed-level or runtime coverage. No packed interpretation, oversized interpolation, unknown function, effect or target is inferred. The unchanged trust gate still computes existing bounded levels; only the opaque-token layer performs no numeric evaluation. Runtime admission, costs and primary profiles remain unchanged. No Lua/GS executable, gameplay test, listener or default launch ran. See `OPAQUE-LITERAL-SYNTAX.md` and `OPAQUE-GZIP-CARRIER.md` for contracts.
