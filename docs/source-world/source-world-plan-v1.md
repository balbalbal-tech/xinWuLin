# Source-bound full-map plan v1

This slice is pure planning. It does not activate a profile, allocate a native root, attach a region member, send a packet, or prove client visibility. Existing source catalogs, source descriptors and visual catalog remain non-activatable. Original GS was not executed.

## Contracts and integration

- Shared: `Jianxia2.Shared.SourceWorld.SourceBoundTemplate` and `SourceWorldPlan` in `shared/SourceWorld/`.
- Pure server compiler: `Jianxia2.BusinessHost.SourceWorldPlanner.Compile(catalog, map, visualCatalog, options, placementPolicy, displayAdmission)` in `server-business/Online/SourceWorldPlanning.cs`.
- `SourceWorldPlannerOptions(maximumDynamicAttempts, maximumFixedRecords, maximumAnchors, retainedOrdinaryCount, playerCount, poolAdmissionBudgetBytes)` requires explicit bounds. The compiler invokes the existing checked `NewMobilePopulationBudget.CreateExplicit` before expanding attempts. Fixed records remain reserved even when unsupported. Retained ordinary fixtures are counted separately and included in the allocation ceiling.
- The Host project adds only a `ProjectReference` to the existing `New.GsSourceSpawnCatalog.csproj`. The underlying GS libraries do not gain a Shared/application dependency.
- No entry point calls the compiler automatically. No default profile, legacy population, combat allowlist or existing initializer is altered.

`SourceBoundTemplate` holds the exact table/row/map pins, key string, independent uint lookup hash, all 54 raw cells and headers, field provenance, immutable visual binding and planning capabilities. `SourceIdentitySha256` covers only source identity; `IdentitySha256` additionally covers the visual configuration and field contract. Prototype/model IDs are never native template identity or recovery fields.

Proven scalar fields:

| API | 1-based column | Rule/evidence |
|---|---:|---|
| `SourceKind` / `KindBinding` | 2 | `5f710c/5f711c`: col2 -> BYTE template+44; `5ad57d/5ad588` -> DWORD NPC+15c. Col4 is attack element, not kind. |
| `NativeTemplateInitialLevel` / `InitialLevelBinding` | 40 | `5f789e`, `5ad5e7/5ad5f0`; checked 1..65535. INI Level operands are retained, not applied. |
| `InitialHp` / `InitialHpBinding` | 5 | `5ad727/5ad77f`, `5ad74e/5ad774`; positive source HP, original nonpositive fallback1. Values above1,000,000 remain metadata but are unsupported by this NEW stationary closure. |
| `HpRecoveryGate` / `HpRecoveryGateBinding` | 46 | Empty cell uses source getter default1; int32 zero/nonzero semantics, not a multiplier or prototype. `5f7a53..5f7a68`, `5ad592/5ad59c`, `5b0789/5b0791`. |
| `SourceRespawnFrames` / `RespawnFramesBinding` | 10 | `5f7301/5f7310`, `5adb1b/5adb22`; metadata only. Respawn stays false. |

Raw fields are `BoundSource`, `ObservedRaw` or `Unknown`; explicit adaptation fields are `NewPolicy`. An empty observed field is not invented zero. The only positive capabilities are stationary-display *planning* and display eligibility for kind0 with the exact visual binding and supported HP. Basic damage, skill damage, AI, drops and respawn are false. Kind3 herbs remain kind3 and carry both missing-visual and unsupported-kind results. There is no creature-name or prototype-specific branch.

Downstream source stationary factory can consume the validated scalars via its own GS-local immutable seed. Keep map/template/attempt/visual provenance in the upper-layer actual admission receipt, not in guessed native fields. The planner issues no runtime UID, pool index, root handle, allocation receipt, membership receipt or visible receipt. The consuming explicit profile must additionally bind its stationary-facing policy and all actual world/ownership/snapshot gates; spatial planning alone does not authorize them.

## Placement and display are separate

Explicit `SourceAnchorCyclePreviewV1(mapIdentitySha256, maximumAttemptsPerSort)` has policy ID `NEW-source-anchor-cycle-display-v1`. It selects exactly `attemptOrdinal % anchorCount`, with no offset, jitter, clamp, spacing, duplicate-point removal, 5m cells, path requirement or backfill. Its identity includes the map, finite per-sort limit and exact policy semantics.

Each `SourceWorldAttempt` preserves:

- Source sort/attempt identity independent of selected anchor, policy and display mapping.
- Exact raw anchor, source descriptor, native int32 candidate, native grid and original region index.
- `OriginalSelectionStatus=NotReplayed`, `OriginalSelectedPoint=null` for this temporary policy.
- Independent NEW projection/point-navigation diagnostic. Lossy display reverse classification never changes native coordinates.

`ISourceWorldPlacementPolicy` is an interface boundary, not an original selector implementation. A future source replay adapter must own complete ordered DAT/INI, raw name bytes, cross-attempt reference counters and RNG/query state. It must not reset the original selector for every attempt, invent a seed, or substitute NEW nav for original terrain queries. Unknown/unsupported replay must be reported, not guessed. The current planner accepts finite explicit candidate decisions, not a guarantee of original spawn success. Policy output validation is map/anchor/attempt-bound; the source inventory identity is unchanged when only policy changes.

`SourceWorldDisplayAdmission` is a read-only diagnostic around the existing explicit affine projection plus a caller-supplied exact point containment predicate and declared navigation digest. It never claims navigation bytes were independently authenticated beyond the caller's pin, nor that coverage means actual allocation/membership/rendering. Missing predicate is NotEvaluated. Unsupported projection preserves the source plan.

## Actual GS105 result

Pinned revision: `5988037fa7f800370581c30c23d3b12a37655a9c`.
Source-map identity: `3b2f7785a5bc0128106f7131504ebae17786645d3c7b52634e03f6645eced4bd`.
The real PAK, map list, INI/WOR/DAT, table, name tables and all available region files are read and cross-checked against the independently frozen source-file manifest.

| Sort | Source key | Attempts | Anchors | Initial level | HP | Respawn metadata |
|---:|---|---:|---:|---:|---:|---:|
|0|小白兔|85|29|2|50|540|
|1|小灰兔|100|44|5|104|540|
|2|小黑兔|1|4|10|2415|3600|
|3|无赖|85|31|9|144|540|
|4|小野猪|80|30|14|385|540|

All351 dynamic attempts and138 source anchors are retained. All10 fixed 藏红花 records over9 original regions remain explicit unsupported results: kind3, HP5, level1, respawn720, no visual mapping. The plan retains255 region entries with source pins/directory/header metadata and explicit missing-source status where applicable.

The existing NEW map8 point-navigation bridge misses18 source anchors. Cycling produces48 attempt-level coverage misses and303 covered candidates. Neither303 nor351 is a live NPC count. No allocation or membership was attempted.

The test declares four retained ordinary fixtures only as a budget input, not as instantiated fixtures:351+10+4=365 ordinary,2 avatars=367 NPC slots plus sentinel0 gives array length368. The existing conservative admission formula requires389,028,808 bytes under an explicit512MiB ceiling. This is not measured RSS or allocated memory.

## Focused verification and limits

`tests/SourceWorldPlan/SourceWorldPlan.csproj` is a package-free focused executable linking the exact existing production source files and only this slice. Pass `FoundationSourceRoot` when the new files are tested as an overlay instead of an integrated checkout. It does not build the full Host or Client.

Tests use real GS105 bytes, then byte-level INI/DAT and visual configuration variants. They verify all54 cells, source/visual separation, retained unselected anchors, zero-attempt sorts, deterministic identities, immutable snapshots, duplicate/conflicting origins, missing pins, wrong source digests, cross-map mismatch, no anchors, source coordinate bounds, explicit unsupported binding, native widths/defaults, overflow and pre-expansion budget denial. All test variants are explicitly NEW test data, never claimed as original files.

A separate small shared/planner assembly probe additionally compiles the planner against the actual frozen GS catalog and WalkStep DLLs, so a same-assembly source-linked test cannot hide public/internal dependency errors. Full Host/Client build, TCP entry, source root creation, client display, combat, original selector replay and GUI acceptance were intentionally not run in this slice.
