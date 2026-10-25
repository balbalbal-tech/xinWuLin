# Opaque literal materialization: inventories 09 and 14

These data-only carriers preserve exact pinned source syntax, not numeric execution or additional playable skills. No production code changes are needed.

## Inventory 09

74 original scripts, 2822 exact integer lexemes, including 21 opaque oversized tokens across 8 scripts. All selected syntax trees are preserved; unsupported syntax count is 0. Syntax preservation does not validate curve/effect semantics.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-09.v1.json 572d015a6fb3e8162dd40ab4993ebc5af6871638b8ac2c2366d0410d4844cc63 config/skill-configuration/literal-opaque.inventory-09.v1.json.gz
```

Carrier: 67028 bytes, SHA-256 `e7deda122d554ee9524c0d6cdb011318f7ba98029a5837ab24a990fe1c2eab15`. Canonical payload: 1550517 bytes, SHA-256 `73a8a0a47a6ffe142e31ebd4f6d75fccc729a19bc21825cd6fb71771a2c64d7c`.

Existing computed-level SHA-256 `dc1815bb75a42f2eda01731f110411f11ad0e52118a23aee175db5b08c91b290` is unchanged: 90 available rows, 75 fully parsed rows / 554 levels, 15 rows / 121 unsupported levels. None are reclassified by this syntax artifact.

## Inventory 14

192 original scripts, 6198 exact integer lexemes, including 190 opaque oversized tokens across 45 scripts. All selected syntax trees are preserved; unsupported syntax count is 0. Syntax preservation does not validate curve/effect semantics.

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-14.v1.json a9706d65700f6311469aaea8c030eeced4682895205c5768e58f4c224225e39c config/skill-configuration/literal-opaque.inventory-14.v1.json.gz
```

Carrier: 161385 bytes, SHA-256 `a381035e0139ce483cb8e6bdf81f7da3c736867b191f34355a9230ba884621be`. Canonical payload: 3516560 bytes, SHA-256 `1bb613661781a697b32702b9248aee42b5c82bb6bac612a44cc737a0efa7a32a`.

Existing computed-level SHA-256 `8ceb93c3ba19520051b979f12f26ad4291378263fe8c4655e5a5b05c4602ac20` is unchanged: 219 available rows, 164 fully parsed rows / 1640 levels, 55 rows / 523 unsupported levels. None are reclassified by this syntax artifact.

## Verification and bounds

Use `--write-opaque-inventory` and a new destination to regenerate. Exact compressed-byte verification uses .NET SDK 8.0.415 / runtime 8.0.21 on Linux x64. Cross-platform/runtime deflate bit identity is not claimed. Payload hashes remain the semantic output identity; carrier hashes identify this compression. The CLI regenerates and compares bounded carrier bytes without decompressing untrusted input.

The original GS commit remains `5988037fa7f800370581c30c23d3b12a37655a9c`. All 266 bodies were independently checked against the original index, and all 9020 integer-token original-byte slices roundtrip exactly, including 211 opaque tokens. Repeated gzip generation, strict verification, unchanged computed-level hashes/counts and rejection of trailing carrier bytes passed. Unknown syntax remains unsupported by the strict grammar; no expressions or packed meanings are guessed.

Both artifacts stay within unchanged limits: 12 MiB script-record budget, 16 MiB canonical output, and 8 MiB persisted carrier. No bound was widened. This is non-cumulative syntax coverage, not a change to global computed-level counts or runtime admission. Existing cost, target, effect and primary profile policies remain unchanged. The trust gate still performs the existing bounded level calculation; only the new opaque-token layer does not numerically evaluate its lexemes. No Lua/GS executable, gameplay test, listener or default launch ran. See `OPAQUE-LITERAL-SYNTAX.md` and `OPAQUE-GZIP-CARRIER.md` for the authoring contracts.
