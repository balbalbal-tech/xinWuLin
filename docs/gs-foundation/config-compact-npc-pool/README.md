# Explicit compact config → actual cold NPC pool

This optional library composition connects the existing fixed-path source configuration reader to the published compact actual-root owner. It reads the full deployment override `server/config/gs-npc-capacity-2000/settings/game_setting.ini` through an explicitly supplied loose observation and constructs the actual first 199 roots for source maximum 2000, stride 200. Subsequent reservations lazily construct all ten blocks, retaining 1990 real roots and ten reserved local-zero slots.

The original package remains unchanged. Its actual maximum 60000, and source default 30000, still flow unchanged to the cold factory and are rejected by the compact capacity/domain guard. No maximum is clamped to 2000. The whole source parser/error-selection body and the live cold reserve/release/bookkeeping/disposal body remain identical to the prior implementation.

## Explicit APIs

- `New_CompactRuntimeConfigNpcPool.New_InitializeFromFileSource(source, newLimits=null)` requests the same fixed `\settings\game_setting.ini` and executes the same seven integer getters
- `New_CompactRuntimeConfigNpcPool.New_InitializeAfterExplicitLoaderNull(cause, callerObservationSourceId, newLimits=null)` retains the separately labeled caller-observed null branch, source default 30000 and loader return 0; compact admission rejects this capacity
- `New_CompactRuntimeColdNpcPool.New_InitializeCompactRuntimeConfiguredAt4b08c7(configuredMaximum, newLimits=null)` passes that exact maximum and signed `maximum/10` to the existing private cold initializer
- `New_CompactRuntimeColdNpcPool.New_CompactRuntimeDefaultLimits()` returns cold metadata budgets with the actual block module's `New_CompactRuntimeDefaultLimits()` selected

The new config result is a readonly value wrapper. `Result` is the existing configuration/pool result; `SelectedLimits` is the resolved resource budget actually passed to initialization; `SelectedStorageProfile` identifies the explicitly selected NEW compact policy. Profile selection does not claim construction succeeded. `OwnedPool` is the same actual cold owner or null. The source maximum exists only in the existing actual read observation, without a parallel replacement authority.

A null block-limits field within an explicitly selected compact request resolves to the compact block defaults. Supplying tighter limits remains supported. Compact limits do not permit a larger registry than 2000 or more than 1990 actual roots. The ordinary audit entry, its public method set, old result shape, default eight-root limit and hard 32-root limit remain unchanged. Default CLI/server/Godot behavior is unchanged; no new CLI switch is introduced here.

The private mode selects exactly `New_OwnedNpcBlockPool.New_CreateCompactRuntimeOwner(n,s,blockLimits)` or the pre-existing audit constructor. There is no caller callback, materialization boolean, fake root factory, or reconstruction from JSON. Both modes hold the same owner type with its actual private registry/dense map. The cold wrapper continues to be the single authority for source word +14.

## Source behavior and NEW boundaries

See the pinned source evidence in the existing [config composition](../config-npc-pool/README.md), [cold initialization](../npc-pool-initialization/README.md), and [compact storage](../npc-compact-runtime/README.md). This change adds a managed storage-policy choice to that already proved source-normal chain. It adds no claim of native allocator intermediate ordering or unwind equivalence.

The complete 140-byte deployment profile has SHA256 `1eca4abab64e1807227cb9affee0115f5ea140b5075deab78d6cdd3667069fa8`. The original 141-byte member has SHA256 `d23ccd853b3b1f3372d82257155a7208414f827c5b438f5a9087824b6589d264`, and the unchanged original settings package has SHA256 `3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0`. Full profile preservation is independently checked by the unchanged override suite. The source package is never included in this delivery.

The explicit loose binding preserves the original `Recovered_FileOrigin`, raw requested-path bytes, selected bytes' length and hash. Catalog misses remain unobserved. A selected loose parse error or selected package decode error remains final, with no fallback or fabricated native open failure. Earlier and later getter failures still stop composition even if the NPC field was already read.

All resource domains stay separate: source-array logical bytes, actual root count, held/cumulative/peak child logical bytes, metadata, and measured managed heap/RSS. They are not interchangeable estimates. New guards reject whole first blocks before construction, without shortening the source stride. Later lazy-block admission failure leaves the old roots, reservations and current +14 unchanged.

The source +14 arithmetic is deliberately not described as an empty-block count. At 2000 capacity, initialization produces 1; first reservation of the existing empty block reduces it to 0; each of nine lazy new blocks increments it without the existing-block decrement, ending at 9. Releasing every local index increments once per newly empty block, ending at 19. Reusing the ten existing blocks decrements once each, returning to 9. Actual held roots remain 1990 through release/reuse.

Returned owner lifetime is exclusive. Borrowed root reads and independently supported source operations must be externally serialized with pool disposal. Borrowers must not independently Dispose roots. This composition invokes no source index, identity allocation, identity registry, heartbeat body, template application, scripts, DB/login, AI, world registration, or original startup publication. `ServerReady` remains false.

## Verification

The new boundary suite covers original 60000/default 30000 rejection, signed and invalid dimensions, nine independent first-block budget boundaries, unchanged audit admission, unobserved/loose/decode/getter errors, explicit compact policy resolution, a small edited configuration, and lazy second-block refusal with actual 199-root cleanup.

The capacity suite uses the actual full 2000 profile, constructs 199 roots initially and 1990 across all ten blocks, fills every usable slot, reaches Full, checks raw/reserved-zero bounds, releases/reuses first/middle/last and every local index, verifies same-root references and handle generations, checks the exact +14 sequence, performs real reverse owner Dispose, and observes zero weak root survivors after the owner scope ends. Each run has an explicit 512 MiB managed-heap hard limit. Measurements are environment-specific acceptance data, not a production performance guarantee; managed heap caps do not cap total process RSS.

Debug and Release execute the new suites and eleven unchanged old suites independently. A separate no-override default-relative project graph is built. Old ConfigNpcPool and ColdNpcPool JSON are compared byte-for-byte to an isolated snapshot of the pinned old implementation with the same compact dependencies. The original 72 config and 74 cold static ELF checks are rerun; additional checks compare unchanged parser and live bookkeeping bodies and verify every dependency/regression hash.

Reproduction requires existing local tools and explicitly named local evidence inputs:

```sh
export DOTNET=/path/to/existing/dotnet
export GS_ELF=/explicit/path/SO2GameSvrD.decoder-verified.elf
export GS_SETTINGS_PAK=/explicit/path/settings_s.pak
export GS_PACKAGE_DIRECTORY=/explicit/path/gs-packages
# Required old baseline, before applying these two shared-source changes
export GS_FOUNDATION_REPO=/path/to/pinned/pre-integration/snapshot
bash tests/GsFoundation.ConfigCompactNpcPool/run-tests.sh
```

The runner requires an explicit pre-integration baseline and verifies the two old source hashes before copying anything. After publication, use an archive of the pinned baseline commit rather than treating the already-modified checkout as its own old implementation. The candidate default-relative build remains a separate tested graph.

Only `files.txt` is the publication whitelist. The two existing source files have explicit before/after hashes in `baseline-changes.json`; all other payloads are new. Dependency copies, baseline/default graphs, executables, package bytes and temporary outputs stay under excluded runtime paths. Evidence records exact final counts and observed memory. No original executable is run.
