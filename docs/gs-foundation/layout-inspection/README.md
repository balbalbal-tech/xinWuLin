# Optional actual region-array layout inspection

This opt-in CLI/library composition calls the existing `Recovered_RegionArrayLayout` from the descriptor parsed by this same MapInspection invocation. It does not reconstruct descriptors from public reports or import JSON. The held objects are real independent managed RegionConstruction objects, summarized then released to managed ownership; none are registered with a world. No original GS/native/Lua execution, worlddb-derived input, host path resolution, filesystem mutation, CWD change, NPC creation, member loading, script execution or heartbeat occurs.

## Explicit caller observations and API

`Recovered_ConfigBootstrap.Inspect(..., layoutRequest: new RegionLayoutInspectionRequest(rootBytes, prefixBytes, budget))` adds a final optional parameter. The request owns both complete observations. Existing public call sites remain source compatible. `BootstrapReport.RegionLayoutInspection` is omitted from serialized output when not requested, preserving default valid CLI output exactly.

`--region-layout` requires existing `--map-id 100 --server-count N --effective-server-indices ...` plus both:

- `--layout-root-observation FILE`: explicit caller observation of root storage
- `--layout-prefix-observation FILE`: explicit caller observation of prefix storage

Each named file must contain 1..4096 explicitly observed bytes and at least one NUL. Trailing bytes are meaningful observed storage, never synthesized capacity. These are caller-supplied observations, **not evidence of the original process's warm globals**. No default root or prefix exists. A NUL-only prefix is valid input but usually insufficient for the real prefix setter and yields an honest partial-layout result.

Files use the existing CLI ordinary-file, sequential symlink/reparse, credential-basename and pre-allocation size checks; their byte counts participate in the existing combined512MiB input limit. Every option group, duplicate, budget and explicit host filename is validated before content reads. No virtual/configuration path is used as a host filename. As before, this is not an atomic hostile-filesystem sandbox; concurrent replacement and special files are unsupported. The CLI does not write an observation file or change CWD.

Optional budgets `--layout-max-regions N` (default1024, hard4096) and `--layout-max-accounted-bytes N` (default67108864, hard268435456) preserve the module's NEW admission bounds. Accounted bytes cover region bytes/evidence arrays and reference slots, not total CLR heap, summary dictionaries, headers or a native allocation. The independent existing MapInspection descriptor cap remains2048 even when a larger layout budget is requested. No argument changes the original source semantics.

Example with caller-selected observation files already available:

```sh
GsConfigInspect --package-config "$GS_PACKAGE_INI" \
  --pak 5c646174615c73657474696e67735f732e70616b "$GS_SETTINGS_PAK" \
  --pak 5c646174615c6d6170735f732e70616b "$GS_MAPS_PAK" \
  --map-id 100 --server-count 1 --effective-server-indices 1 \
  --region-layout --layout-root-observation "$EXPLICIT_ROOT_OBSERVATION" \
  --layout-prefix-observation "$EXPLICIT_PREFIX_OBSERVATION"
```

## Gates and partial state

An assignment mismatch produces a complete classification with no descriptor/construction and unsuccessful layout. Missing/rejected metadata and the2048-candidate gate prevent descriptor publication. Layout count/payload refusal has no constructed state. An accepted descriptor survives an unrelated full-map member scan failure, as already established by the point integration; layout may complete, while its report explicitly retains upstream success/completeness/status and CLI exit remains2. A completed layout never masks any requested configuration/map/NPC/script/point failure.

The actual layout runs only the normal segment6da8f8..6dac3f. A too-short prefix observation retains all source-earlier constructors, the array-publication checkpoint and formatted argument, then reports `NewUnsupportedPrefixObservation`, zero placement and an actual constructor-only state digest. No rollback, completed map or original whole-function return is fabricated. The final `LastCompletedSourceCheckpoint` for normal layout is0x6dac01; `Phase=LayoutBoundaryAt6dac3f` identifies the stop boundary.

`LayoutInspectionSucceeded` and `Complete` concern this bounded layout only. Upstream fields concern the separate map scan. CLI exits0 only if every requested inspection succeeds,2 for incomplete/unsupported inspection,64 for invalid arguments or explicit input files. `MemberLoadingPerformed`, `MembersRegistered`, `NpcCreated`, `NpcRegistered`, `ScriptRegistered`, `ScriptExecuted`, `HeartbeatRegistered`, `WorldRegistered` and `ServerReady` remain false.

## Compact actual-held-state summary

Only bounded counts, phase/checkpoint, budget accounting, source metadata hashes, observation byte lengths/hashes and one deterministic held-state digest are added. Existing map reports retain their prior output shape. No new region arrays or raw root/prefix bytes are serialized. The original map stem and rect bytes are separately hashed by the existing layout module. Held path-context fingerprints distinguish caller inputs from state after actual prefix operations; all full-storage hashes include trailing observed bytes.

`GS-LAYOUT-HELD-v1` SHA256 is computed from actual terminal objects:

1. ASCII domain `GS-LAYOUT-HELD-v1` followed by NUL, then little-endian int32 constructed count
2. Each constructed region in array order: all8072 offsets, each encoded as little-endian int32 evidence enum, one presence byte, one value byte (canonical0 when unobserved)
3. That region's six actual lists in08/38/68/98/c8/f8 order: LE32 member count, one empty flag, four flags for head.prev-null/head.next-tail/tail.prev-head/tail.next-null, then LE32 list/head/tail encounter IDs

Encounter IDs start at0 within separate list and node identity spaces; actual reference equality determines reuse. Native addresses or process-specific object hashes never enter the digest. Unknown or typed-pointer bytes are explicitly distinguished from known0. Summary counts separately identify known/unknown/typed bytes, actual distinct held lists/sentinels, eight-per-placed-region neighbor stores, known-zero MapTrap cells and unknown Barrier cells. Source member absence never initializes a grid.

## Validation and reproduction

Use the installed official SDK and named original input variables from the point-inspection README, including GS_ELF for the separate old bootstrap entrypoint. Set `GS_BASE_REPO` to the checked-out baseline when validating this staging tree; after integration it defaults to the current repo for module dependencies/regressions.

```sh
bash tests/GsConfig.LayoutInspection/run-tests.sh
bash tests/GsFoundation.Bootstrap/run-tests.sh
bash tests/GsConfig.MapInspection/run-tests.sh
bash tests/GsConfig.NpcInspection/run-tests.sh
bash tests/GsConfig.ScriptInspection/run-tests.sh
bash tests/GsConfig.PointInspection/run-tests.sh
```

All generated dependency copies, build artifacts, observation/edit fixtures and reports stay under ignored runtime. Test observations are explicitly labelled NEW synthetic fixtures, never recovered original globals. The source .wor edit is made only to a runtime copy extracted through the real package reader. No earlier frozen manifest is overwritten. The five old runner changes only extend dependency-copy lists; all ten old C#/CLI assertion files retain their original hashes.

The exact-old-output check builds a copied historical Bootstrap/CLI in runtime only when every file matches `baseline-cli.sha256.json`. It compares byte-identical stdout/stderr and exits for missing inputs, default configuration and all old optional modes. After integration, a current-tree comparison cannot prove historical compatibility; without the exact historical baseline this check reports an explicit skip. Other tests still run.

The independent Python held-summary oracle reproduces all byte evidence and list encounter identities from the frozen constructor/placement/neighbor contract for actual540-region state, actual4-region edited state and partial constructor-only540-region state. Production never consumes the oracle or test JSON. Baseline/source hashes, exact whitelist and compact acceptance evidence accompany this document.

Final new-mode validation passed6 C# scenarios/52 assertions,47 CLI checks,3 independent full-held-state digest checks and3 exact historical CLI output comparisons. The actual original map produces540 held regions/4320 neighbor stores; a single original .wor rect edit produces4/32. Their independently reproduced state hashes are respectively `20a70e4ee3eb700ba0df4666165266cb59389a18a60f75cf8d229660941c8c27` and `2373c418d8de1a4eb3ef4044262b547a0cbc56168103fca0cc37c9e0f48fdfa0`.

The final dependency snapshot includes the concurrently accepted additive RegionConstruction member-loading version SHA256 `113c23d79a294835301ebbe74759ba34a6b438f49b665eea7e559a5b3e8ead29`. This feature does not invoke its member-loading operations. The earlier Bootstrap/CLI baseline remains609ba8e84c283ce8564dc7f2399f748d6dc900c9, with before/after hashes for every modified existing file recorded separately.

All five old entrypoints were also executed independently against the final composition: Bootstrap54 assertions/17 CLI checks/23 ELF checks; Map97/17; NPC52/32; Script48/31; Point46/25. All builds reported0 warnings and0 errors. Ten prior C#/CLI assertion sources remain byte-identical. `evidence/regression-summary.json` records each distinct entrypoint execution; this is separate from the same regressions exercised by the new combined runner.
