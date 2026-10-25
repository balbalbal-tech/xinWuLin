# Source literal-level batch 03: additional Shaolin Chan scripts

Batch03 adds35 exact original GS files referenced by35 master rows from `script/skill/少林禅僧`, including the original Fuhu child195/196 scripts. Fixed-commit directory discovery was joined to exact case-sensitive LvlSetScript paths. All35 source files were checked against original Git blobs and byte lengths, then retained losslessly as GB18030 byte payloads in a base64 source bundle with per-file SHA256 pins.

Cumulative configuration coverage now separates92 available script files,95 available master rows,89 fully parsed rows with517 source levels, six available but unsupported rows with30 levels, and2,800 of the2,895 master rows not yet materialized. Rows34,43,176,2378 remain unsupported as in batch02; new rows2368 and2371 also exceed the unchanged reader's integer-literal bound. No records are substituted for those unsupported levels; original bytes and exact failure status remain present.

This data is not runtime admission. The existing26 runtime cost records,18 MP consumers, eight table-backed cost owners, six primary profiles, cast/target/ownership rules and default modes are unchanged. Child scripts being available as configuration does not admit child execution. Native table-default/script precedence still is not merged, and empty scripted costs are not interpreted as free. Production parser bounds and semantics are unchanged.

## Reproduce and verify

Build the existing `tools/skill-literal-levels/SkillLiteralLevels.csproj`. `--write-batch03 <repository-root> <new-output.json>` creates the cumulative artifact and refuses an existing destination. `--verify-batch03 <repository-root> <batch.json>` regenerates all data from exact pinned sources and requires canonical byte equality. Existing batch01 and batch02 commands retain identical output.

The batch03 source bundle is pinned to SHA256 `14cdb23b77a989bd15c2b8e3a6bacfdef06c668631ad7f4e756c3a2a18b22f1b`; its files cannot override earlier inventory paths. Bundle schema, fixed original GS commit, directory, count, exact decoded-byte length/Git blob/SHA256 and path bounds are validated before parsing. There is no Lua execution or include loading.

Validation: isolated authoring build zero warnings/errors; strict source-backed batch03 import; byte-identical repeated generation; batch01/02 strict compatibility; all prior row objects unchanged; source-bundle corruption and same-size output-cost alteration rejected. Batch03 artifact SHA256 is `cff288c3174f617f0cd489c3cae87097075a47767603606e795f234d09c7e172` (387,009 bytes). These checks establish source/configuration integrity, not gameplay behavior or native execution. Full Host/client builds, gameplay, native Lua/GS and listeners were not run.
