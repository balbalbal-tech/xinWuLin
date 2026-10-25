# Opaque literal materialization: inventories 00-02-03

Data-only source syntax preservation, not numeric execution or added playable skills. No compiler or runtime code changes. Generic inventory-only output hashes differ from legacy cumulative files because carrier metadata and selection scope differ; no legacy file is rewritten. Source inventory00 packages the original26 runtime source files for the generic authoring CLI; source inventories02/03 reuse their existing bundles. The29 original baseline rows/145 levels match legacy batch01 exactly after removal of localPath/sourceBundle-only carrier metadata. Existing legacy artifacts are not modified.

## Inventory 00

26 original scripts; 26 preserved syntax trees; 0 explicitly unsupported syntax scripts. 1286 exact integer lexemes include 0 opaque oversized tokens across 0 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-00.v1.json be33eaefcb7ebbaddb1cb1403f04d06a8cafe8d9afdd672f6c70139a7cb18332 config/skill-configuration/literal-opaque.inventory-00.v1.json.gz
```

Carrier: 29282 bytes, SHA-256 `6a87dd266c3bb1915fd47967b326ae2e1550213b5baf7329c7d49583ac4c15d7`. Canonical payload: 685426 bytes, SHA-256 `fd15543daf7536f0da2cf1cf08d75386a9bd0037897368902119ef2f2a5e5004`.

Inventory-only computed-level SHA-256 `ad411aae0922badedd92e3239793c7ef3148b7137ff801aecc039c9b1b010088` is recorded with all source rows/level records exactly equal to legacy rows after removing legacy-only localPath/sourceBundle carrier metadata: 29 available rows, 29 fully parsed rows / 145 levels, 0 rows / 0 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Inventory 02

31 original scripts; 31 preserved syntax trees; 0 explicitly unsupported syntax scripts. 1164 exact integer lexemes include 8 opaque oversized tokens across 4 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.batch-02.v1.json 364f36f81bad8cacbe55042f1c92a8333233cbc1f02e7a18c3114830c646748f config/skill-configuration/literal-opaque.inventory-02.v1.json.gz
```

Carrier: 30281 bytes, SHA-256 `30efe1ee2978f997252bcd6416216e4573e3e5a523840b1f3290f9e24cbd06e0`. Canonical payload: 644943 bytes, SHA-256 `af62fe5ca367300954fc6db9d953fde36826f488cd7644e017375a29cf0f8a1d`.

Inventory-only computed-level SHA-256 `2bae4bd578feb9ccf5eecb729f723e9d49c0f1fe9ec1be7f9c1d9e6972cb58ab` is recorded with all source rows/level records exactly equal to legacy rows after removing legacy-only localPath/sourceBundle carrier metadata: 31 available rows, 27 fully parsed rows / 170 levels, 4 rows / 28 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Inventory 03

35 original scripts; 35 preserved syntax trees; 0 explicitly unsupported syntax scripts. 1366 exact integer lexemes include 4 opaque oversized tokens across 2 scripts.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.batch-03.v1.json 14cdb23b77a989bd15c2b8e3a6bacfdef06c668631ad7f4e756c3a2a18b22f1b config/skill-configuration/literal-opaque.inventory-03.v1.json.gz
```

Carrier: 35698 bytes, SHA-256 `0c3f4c0bbf9157269ae2c67bd4a6db2cf54f3c4dbdc41368e1a52bff779d0811`. Canonical payload: 757589 bytes, SHA-256 `7b1a03255712d3fec70c94479d110e26e6efa43d852bcf110af4b601c84001f4`.

Inventory-only computed-level SHA-256 `fb3a721492105ff493d0ed9e2b6916a1bc91524e58468f5cc546ec6883302c61` is recorded with all source rows/level records exactly equal to legacy rows after removing legacy-only localPath/sourceBundle carrier metadata: 35 available rows, 33 fully parsed rows / 202 levels, 2 rows / 2 unsupported levels. These classifications are NOT promoted by syntax preservation.

Unsupported syntax references: `[]`.

## Validation and restrictions

All 92 original bodies match the fixed GS index and commit `5988037fa7f800370581c30c23d3b12a37655a9c`; all 3816 integer-token original-byte slices roundtrip exactly, including 12 oversized tokens. Raw bodies remain in their pinned source inventories, including unsupported syntax. Repeated gzip identity, strict canonical verification, exact equivalent legacy source/level records and generic regenerated hashes and trailing-carrier rejection passed for every output.

Use `--write-opaque-inventory` with a new destination to regenerate. Exact compressed-byte reproduction uses .NET SDK 8.0.415 / runtime 8.0.21 on Linux x64. Cross-platform/runtime deflate bit identity is not claimed; canonical payload hashes remain the semantic identity. Verification regenerates bounded bytes without decompressing supplied artifacts. All outputs fit the unchanged 12 MiB script-record, 16 MiB canonical and 8 MiB carrier limits. No limit was widened.

These are non-cumulative syntax inventories, not global computed-level or runtime coverage. No packed interpretation, oversized interpolation, unknown function, effect or target is inferred. The unchanged trust gate still computes existing bounded levels; only the opaque-token layer performs no numeric evaluation. Runtime admission, costs and primary profiles remain unchanged. No Lua/GS executable, gameplay test, listener or default launch ran. See `OPAQUE-LITERAL-SYNTAX.md` and `OPAQUE-GZIP-CARRIER.md` for contracts.
