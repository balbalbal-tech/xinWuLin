# Optional compressed opaque authoring carrier

The existing opaque authoring commands support a destination ending exactly in `.json.gz`. This is an explicit authoring file format, not a runtime skill input or a change to skill admission. Other destinations retain canonical plain JSON bytes.

The writer first generates the same bounded source-pinned canonical JSON, then uses .NET `GZipStream` with `CompressionLevel.SmallestSize`. It checks that gzip MTIME is zero. The command receipt distinguishes the persisted carrier size/SHA-256 from `uncompressedBytes` and `uncompressedSha256`. Source pins and the canonical uncompressed SHA remain the semantic identity; gzip bytes are a carrier identity.

Verification never decompresses the supplied artifact. It regenerates canonical JSON from the independently pinned inventory/index/helper, recompresses with the same supported toolchain, checks the expected file size, and compares every carrier byte. Trailing bytes, modified headers and corrupted compressed bodies reject. This avoids decompression bombs and permissive gzip trailing-data behavior.

Canonical generation retains its 16 MiB final payload and 12 MiB script-record budgets. Before writing either format, the persisted carrier must fit 8 MiB, matching the existing strict file verifier. Therefore every newly written artifact fits that verifier. Split an inventory when either bound is exceeded. This tightens authoring capacity without widening any runtime numeric or execution policy.

## Reproduction scope

Repeat-byte identity was checked using .NET SDK 8.0.415 / runtime 8.0.21, Linux x64 (Debian 13). Deflate bytes can depend on runtime, compression library and platform; this is NOT a cross-platform or cross-runtime bit-identity claim. For exact carrier verification use that matching authoring toolchain. On another toolchain regenerate a new carrier and record its distinct carrier hash, while requiring the same canonical payload hash. Do not treat a carrier-only mismatch as altered source semantics or bypass canonical payload checks.

Example (inventory 10):

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-opaque-inventory . config/skill-configuration/literal-sources.inventory-10.v1.json 19145815bb0cc64870e50c8016619d9e359c52c46e1ccd7246fc47d2a704ae36 config/skill-configuration/literal-opaque.inventory-10.v1.json.gz
```

Use `--write-opaque-inventory` and a new destination to create the carrier. Existing plain JSON for inventory 10 remains byte-identical: 1958222 bytes, SHA-256 `9d37fffd0226b81544a364983629d7ac46f05a0d9585e58a930927bd9e6a32b4`. The verified gzip carrier is 92101 bytes, SHA-256 `50efd7953f71502e3c7ecd0ff070c250e92be32fb869e1bd7da460a5c8624389`.

The actual production authoring project compiled with zero warnings/errors. Plain compatibility, repeated gzip identity, strict verification, zero MTIME and three rejection cases (trailing garbage, changed header, corrupted body) passed. The opaque AST never evaluates its numeric lexemes; the unchanged bounded computation reused by the trust gate remains separately labeled. No runtime, generic compiler, existing computed-level output or gameplay behavior changed. No Lua/GS executable, listener or gameplay test was run.
