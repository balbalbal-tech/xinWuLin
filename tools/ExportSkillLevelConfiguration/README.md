# Offline GS skill level record exporter

This tool is implemented but has NOT been built or run in the cloud. No level-output dataset is included. Run it in a user environment with the existing ModernLua native dependency available. It does not start the game, issue grants, register skills, apply damage, or convert cooldown/range units.

## Inputs and invocation

Use a complete original GS checkout matching `source-pin.json`. Its `settings/skill/skills.txt`, helper, and each requested script are byte-verified. Symlink/reparse-point paths are rejected, including parents. Output must be separate from the source root. No network or automatic download is used.

From the rebuilt project root:

    dotnet run --project tools/ExportSkillLevelConfiguration/ExportSkillLevelConfiguration.csproj -- --gs-root /path/to/gs --catalog server-business/Online/ActiveSkills/Resources/source-skill-catalog-v1.json --index config/skills/source-script-index-v1.json --pin tools/ExportSkillLevelConfiguration/source-pin.json --output /path/to/export-output --max-jobs 100

Optional `--skill 116 --level 1` selects a single legal source level. `--start-skill 200` selects the remaining IDs at or above that ID, useful to advance past unresolved failures without representing them as successes. Source catalogue levels, not a hardcoded skill whitelist, determine legal levels. An absent maximum level or absent script is blocked, not fabricated.

The catalogue and script-index SHA256 values are pinned in the input manifest; their GS repository/commit must agree. The original source table and helper require byte length, Git blob and SHA256 agreement. Script bodies require indexed byte length and Git blob agreement. The 19 known missing exact paths are retained as blocked records.

## Bounded evaluation and schema

Each skill/level loads exactly one VM via the shared `OriginalManaBatch.ReadLevel`; six categories are queried in original order. Each category permits 64 calls including its terminator, 384 calls total. Existing per-call 100,000 instructions, 2 MiB VM memory, 319-byte record and restricted host-API limits remain in the linked reader. This tool does not change the MP L1 consumer.

Each fragment contains `schemaVersion`, `authority`, `runIdentity`, `sourceCommit`, `sourceSkillId`, `level`, `status`, `reason`, `recordsSha256` and `records`. On success, records are ordered `{category,index,value}` objects containing unchanged original result strings. Empty categories have no rows; they are not assigned zero/default attributes. On failure, status is `blocked`, the reason records the failure and no attribute values are fabricated. Host-API rejection, missing source file, source mismatch and unknown/missing index paths remain per-source failures, never cast permissions. Missing native libraries, missing native entry points and incompatible binaries are global environment/setup failures: the batch stops with exit 1 rather than generating misleading per-skill blocked fragments.

## Recovery and non-overwrite

Successful fragments use `<skill>/<level>.json`. Before skipping them, the tool verifies source/input/build/budget identity, schema, authority, skill, level, status and serialized record checksum. It does not overwrite a conflicting file. Changes to the exporter assembly build identity require a separate output directory.

Failures use immutable `<skill>/<level>.blocked.<random>.json` attempts and are retried on the next run; they are never treated as successful checkpoints. Each new file is flushed to a unique temporary file and atomically renamed with overwrite disabled. Existing user files are not replaced. A crash may leave a `.tmp` file, which the tool ignores rather than deletes. Stop/restart can repeat an in-flight evaluation but cannot silently replace an existing final fragment.

`--max-jobs` defaults to 100 new attempts and accepts 1..10000. Successful verified skips do not consume the attempt budget. Repeated unresolved failures can consume the batch again; select `--start-skill` to continue later IDs and retain those blocked attempts for separate resolution. Exit 0 means the requested bounded batch completed without newly blocked attempts, not that the whole catalogue was exported; exit 2 means some attempts were blocked; exit 1 is a setup/output failure.

## Build isolation

The CLI has its own `Jianxia2.SkillLevelConfigurationExporter` assembly name. ModernLua explicitly grants that assembly internal access; it does not impersonate an old test/exporter assembly. It links the shared reader source and references ModernLua only, not the entire Host. Native runtime availability is not asserted by static project checks. Future game consumption of this output requires a separate reviewed change.

Resume compatibility is limited to the same managed exporter build and the same original native Lua bridge dependency. The run identity includes the managed module MVID but does not independently fingerprint the native bridge binary/version. Replacing or upgrading that bridge requires a separate output directory; no cross-bridge equivalence is asserted.
