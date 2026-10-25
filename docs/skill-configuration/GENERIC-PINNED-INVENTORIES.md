# Data-only skill source inventories

New source batches no longer need a per-skill, per-family or per-batch code branch. The existing authoring executable now accepts a lossless original-source bundle plus its explicit reviewed SHA256. Generation emits only that inventory's referenced rows, rather than repeatedly copying all prior configuration data. Existing batch01/02/03 commands and bytes remain compatible.

## Commands

Build `tools/skill-literal-levels/SkillLiteralLevels.csproj` and invoke its DLL with:

- `--write-inventory <repository-root> <relative-source-bundle.json> <trusted-bundle-sha256> <new-output.json>`
- `--verify-inventory <repository-root> <relative-source-bundle.json> <trusted-bundle-sha256> <output.json>`

Write refuses an existing file. Verify regenerates canonical source-derived bytes and requires exact equality. An explicit lowercase64-digit inventory SHA256 is mandatory. The bundle uses the already established source-only schema: schemaVersion1, original repository/commit, directory, encoding gb18030, and scripts with upstreamPath/gitBlob/sha256/bytes/base64. Both reviewed bundle02 and bundle03 are accepted without any new code or embedded per-bundle digest. Future bounded original-source bundles use the same interface.

## Independent original-source authority

The supplied inventory digest selects data; it does not prove that arbitrary bytes are original GS. That independent authority is `config/skills/source-script-index-v1.json`, SHA256 `0a3d2228f6fdf29436847073a1d729f634d3c92ab3e56b38ec551aad2254bd0c`, from GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`. It indexes2,420 exact source paths and2,895 master references. Every selected script must match the index's original path, Git blob and byte length; its decoded bytes must reproduce those identities and the recorded SHA256. Recomputing all hashes for an invented source body still fails the independently pinned original index.

The original master table and helper also have fixed SHA256 pins. Each selected master row must match the index's exact sourcePath, sourceSkillIds relation and maximum level. Path spelling and case are never normalized or guessed. Duplicate script paths/properties, wrong directory components, non-original bodies and missing master-reference coverage reject. Declared inventory directory must be the exact `script/skill` component or a descendant. Inputs are local, bounded and protected against symlink traversal; no network discovery or Lua execution occurs in the compiler.

## Bounded semantics and coverage

One inventory may contain1..256 scripts, with at most10,000 source levels and a bounded estimated record budget. Larger selections must be split. The input bundle is limited to2MiB, each script262,144 bytes, and output8MiB. The unchanged production literal reader controls numeric/curve syntax; unsupported source expressions, large packed values and functions remain unsupported with raw source references, never guessed values.

Output explicitly says `selectionScope=this-inventory-only-not-cumulative`. Its outsideThisInventoryRows count is not the project's global remaining-work count. Aggregating multiple outputs must deduplicate original source IDs and preserve unsupported states. Available scripts, materialized rows, fully parsed rows, unsupported rows/levels and parsed levels are separate counts. This mode changes neither runtime admission nor any skill/cost profile. Native table/script precedence remains unmerged; an empty cost category is not a free-cost claim.

Validation used the existing35-script bundle03:35 inventory rows,33 parsed rows/202 levels and two unsupported rows/two levels. Its raw rows and all per-level records match the corresponding cumulative batch03 records. Repeated bytes are identical; old batch01/02/03 verifiers pass unchanged. Nine negative identity/schema checks reject forged source with recomputed hashes, altered body with original blob metadata, duplicate scripts, case-changed paths, wrong commit/digest, path traversal, output tampering and wrong directory-component boundary. Isolated authoring compilation passed with zero warnings/errors. No production parser, Host launch, game, native Lua or original GS execution was changed or run.
