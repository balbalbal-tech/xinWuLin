# Inventory 10: exact opaque literal materialization

This data-only artifact preserves literal syntax from the existing 76 pinned 五毒 source scripts. All 76 syntax trees are retained, containing 3610 exact decimal integer lexemes; 136 tokens across 32 scripts lie outside the runtime literal bound and remain opaque, not numerically evaluated or decoded as packed fields. No syntax-unsupported script occurs in this selected inventory; that does not imply complete Lua or effect support.

## Verify

With the opaque authoring CLI built from `tools/skill-literal-levels/SkillLiteralLevels.csproj`:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-10.v1.json 19145815bb0cc64870e50c8016619d9e359c52c46e1ccd7246fc47d2a704ae36 config/skill-configuration/literal-opaque.inventory-10.v1.json.gz
```

Use `--write-opaque-inventory` and a new destination to regenerate. Gzip carrier: 92101 bytes, SHA-256 `50efd7953f71502e3c7ecd0ff070c250e92be32fb869e1bd7da460a5c8624389`. Canonical uncompressed payload: 1958222 bytes, SHA-256 `9d37fffd0226b81544a364983629d7ac46f05a0d9585e58a930927bd9e6a32b4`. Exact carrier reproduction uses .NET SDK 8.0.415 / runtime 8.0.21 on Linux x64; cross-platform deflate bit identity is not claimed. The CLI verifies by bounded regeneration and exact carrier comparison, not by decompressing untrusted artifacts. See `OPAQUE-GZIP-CARRIER.md`.

Every token span is a zero-based offset and length into the original GS bytes, not decoded GB18030 character positions. All 76 body identities were independently matched to the fixed original source index; all 3610 slices roundtrip exact lexemes. Deterministic regeneration and strict canonical verification passed. Original source commit remains `5988037fa7f800370581c30c23d3b12a37655a9c`.

The authoring CLI reuses the unchanged bounded level calculations as part of its trust gate; only the new opaque-token layer performs no numeric evaluation. Existing computed inventory 10 SHA-256 remains `6fc6e73c8cc091fbac33d41833425dd0508facd7fcba37fc34244bae0a657f41`: 85 available rows, 44 fully parsed rows / 192 levels, and 41 rows / 222 unsupported levels. These unsupported classifications are NOT promoted to computed support by syntax preservation. This non-cumulative syntax artifact does not alter global level coverage, runtime admission, existing costs or primary profile policy.

No production code changes are needed for this increment. Unknown target, action, effect and packed-number meanings stay unsupported. No Lua or GS executable, gameplay test, listener or default launch was run. See `OPAQUE-LITERAL-SYNTAX.md` for the syntax contract and bounds.
