# Generic computed-level gzip carrier

The generic `--write-inventory` and `--verify-inventory` authoring commands optionally use a gzip carrier when the destination ends exactly in `.json.gz`. Plain JSON destinations preserve their original bytes. Legacy batch01–03 commands and all runtime policies remain unchanged.

Only the generic command's Run method changes. Generate and its original-index, source, master, helper, row, level and numeric validation code remain byte-identical. The canonical computed JSON and its coverage are unchanged; the receipt separately reports carrier format/bytes/SHA-256 and uncompressed bytes/SHA-256. Gzip does not turn unsupported levels into supported records.

## Verify

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --verify-inventory . config/skill-configuration/literal-sources.inventory-14.v1.json a9706d65700f6311469aaea8c030eeced4682895205c5768e58f4c224225e39c config/skill-configuration/literal-levels.inventory-14.v1.json.gz
```

Use `--write-inventory` with a new output path to generate. The writer uses .NET GZipStream / CompressionLevel.SmallestSize and checks MTIME=0. Both canonical output and persisted carrier are bounded to 8 MiB; the carrier cap is checked before creation. The pre-existing internal source, record and level budgets remain unchanged. Split inventories that exceed a bound.

Verification regenerates canonical source-pinned JSON and its expected compressed carrier, then compares exact bounded file bytes. It never decompresses the supplied artifact, and rejects modified headers, trailing garbage and corrupted compressed bodies. The uncompressed SHA-256 is the semantic output identity; the compressed SHA identifies the specific carrier.

Exact compressed-byte reproduction was verified using .NET SDK 8.0.415 / runtime 8.0.21 on Debian 13 Linux x64. Different runtime/compression-library/platform versions may emit different deflate bytes; cross-platform compressed bit identity is not claimed. Use the matching toolchain for exact carrier verification. Another toolchain may regenerate a distinct carrier only while retaining the same canonical payload hash and documenting its carrier identity.

## Validation

The actual production authoring project compiled with zero warnings/errors. Legacy batch01–03 and published generic inventory13 still verify unchanged. Inventories14 and23 produce plain JSON byte-identical to their existing outputs, and repeated compressed generation is identical with zero MTIME. Both compressed outputs verify; six mutations covering headers, bodies and trailing garbage reject.

Inventory14: unchanged canonical SHA-256 `8ceb93c3ba19520051b979f12f26ad4291378263fe8c4655e5a5b05c4602ac20`, 1146599 bytes; carrier SHA-256 `b1b64333b93ce832df9f843aa03e099c91ea39aee9ffec02c7eba3713878239d`, 64183 bytes.

Inventory23: unchanged canonical SHA-256 `87915a10aa560b551c3b94622b15082242c7391dcb87848182eb123e841e8df0`, 1692063 bytes; carrier SHA-256 `5d504622b2f18c6f8c7c3591d703119f9c9d814e8047bd9317df235f5602b231`, 63539 bytes.

These are authoring source/schema/integrity checks. No Lua or GS executable, gameplay test, listener, default launch or full Host/client build was run. No admission, cost, target, effect or primary-profile policy changes.
