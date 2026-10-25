# Bounded source literal-level batch 01

`config/skill-configuration/literal-levels.batch-01.v1.json` materializes the safe literal reader's outputs for every declared source level of master rows whose exact LvlSetScript path matches the 26 already available, pinned original script files. This is a source configuration artifact, not a runtime allowlist.

Coverage: 29 of 2,895 master rows, 145 source levels, 26 distinct script files. The other 2,866 rows are explicitly outside this materialized source batch, not presumed unsupported or playable. IDs 183, 2334 and 2365 share an exactly matching path with one of those 26 files, so their separate master row identity and declared level domain are retained without adding them to the runtime cost/execution catalogs.

Every row includes source ID, source line, original GB18030 row hash, maximum level, unmodified LvlSetScript string, original script Git blob/SHA256/byte count and per-level records. Path matching is ordinal and case-sensitive against the exact GS spelling with its leading backslash; no fuzzy or case-folded resolution is used. The master table, helper and inventory source manifest are pinned. Parsing uses the original helper's Line/floor semantics, not a copy of the level-one results. For example, source24's MP amount changes from2 at L1 to4 at L5, with damage X180→300; source35's missile count changes from1 at L1 to2 at L7.

These records preserve helper outputs only. Native precedence between table defaults and script attributes has not been established here, so the batch does not merge them. An empty script cost category is not a free-cost declaration; existing table-backed gas costs remain owned by their unchanged runtime verifier. Target/effect execution, ownership, learning, cast admission and visual capability remain unchanged. In particular, all29 rows/145 levels being materialized does not mean they can be cast, and the three shared-path IDs are not newly granted skills.

## Deterministic generation and strict source-backed import

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj`. It links the same production `SourceSkillLiteralReader.cs` used by current cost/primary consumers.

- Generate: `dotnet SkillLiteralLevels.dll --write <repository-root> <new-output.json>`.
- Verify/import: `dotnet SkillLiteralLevels.dll --verify <repository-root> <batch.json>`.

Write refuses existing files. Verification regenerates the canonical data from the pinned source inventory and requires exact bytes: altered values, omitted records, changed paths, unsupported statuses or stale data fail closed. The inventory is the exact original-gs `config/runtime-skill-costs.json` with SHA256 `9b14a89bf32ca3cf7c43813ce9be7de9de5d2fb61b4a6c5ca578ae5765777aed`; future source batches require a reviewed, versioned inventory rather than silently using NEW-test-variant pricing. Existing inventory membership does not limit future configuration batches to executable skills.

Source files are read with bounded sizes and no symlink traversal, with exact byte length/Git blob/SHA256 verification before parsing. The exporter never evaluates Lua. Unsupported literal syntax retains an explicit per-level unsupported status and the original source reference, never fabricated parameters. Unmaterialized rows remain listed by source ID in the artifact, and their original raw fields remain in the full master catalog.

Validation: isolated tool build zero warnings/errors; all29/145 generated and strictly re-imported; repeated generation byte-identical; a same-size altered MP record rejected; higher-level values verified to differ from L1 where the source says so. Artifact SHA256 is `097ab94b0e1ffc5da25221e91831d7d297b826fc49f232ad427ba919287267fc` (117,085 bytes). No full Host build, gameplay tests, native Lua/GS execution, listener or default-mode switch was performed. Runtime cost/profile policies are unchanged.
