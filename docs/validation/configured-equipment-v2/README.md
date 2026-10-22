# Configured equipment v2: source-proven finite capability

Parent baseline: b761e6f320a68d0e44b9b3f3cc6c5291931d9bec.

The ten production leaves in this checkpoint are byte-identical to the independently reviewed v2 and the isolated actual Host validation. No Client/sourcebinding changes are included. Source tables and existing presentation assets are referenced from the parent repository, not copied into this checkpoint. The five test C# files are also unchanged from the actual run. Three project files have repository-relative defaults for `OnlineRoot`, `OverlayRoot` and `HostProject`; these properties may still be passed explicitly for an isolated layout. This path-only project adaptation does not change the tested logic or automatically transfer execution results from one layout to another.

## What this enables

One configured selection, 水火棍 `(0,5,29)`, is admitted by the generic `static-base-weapon-v1` capability profile. Future additions to the same implemented profile are data changes, not tuple-specific C# branches. The selection is an immutable embedded JSON snapshot: changing configuration requires rebuilding. Grant, equipment statistics/view, unequip, persistence and replay share that identity. Source definition fields are derived from the pinned original GS row and compared against the selection; a self-rehashed selection cannot authorize arbitrary stats or effects. Repeated tuple ambiguity, unknown profile and unsupported fields are refused.

Six full source tables contain 15,710 rows and 15,643 numeric tuples. Reading them does NOT make all those items grantable, wearable or usable. Only one new configured item is active. Existing finite item capabilities are retained. This is not a complete item system or a new UI entry.

Source weapon row 68 supplies weight 50, level 1 and physical damage 18–36, with no magical damage. Presentation uses the existing exact bridge to Unity item 1009, model 4226, hand type 2 and `wea_stick_4`. Durability 70 and source swing-speed 84 are recorded but do not gain new runtime semantics here. Original GS repair, trade/economy, sharpness and all unsupported equipment attributes are not claimed. No new original-GS executable is used.

## Original isolated Host validation, 2026-10-22 UTC

The clean 70-project Host dependency graph plus exactly ten production leaves was compiled in an isolated cloud GUI run. Host, Catalog, Policy and Service builds all report zero warnings and zero errors, analyzers enabled. Eight runner steps and the runner itself returned zero.

- Host MSBuild time: 135.72 seconds; wrapper time: 136.450 seconds.
- Catalog: 36 checks, including complete source evidence and immutable deployment/configuration rejection.
- Actual Policy: 30 checks, covering grant/equip/stats/view/unequip/serialization/revalidation, conservation and rejection.
- Actual Service, Store and CombatService/Ledger: 72 checks, including persistence, duplicate-request behavior, request shape, configured weapon cast and historical source validation.
- All 2,886 frozen inputs matched before and after execution, and were independently rehashed again while preparing this checkpoint.
- Sampled maximum process-tree RSS: 1,770,824 KiB, about 1.69 GiB.

The independent review's 331 static assertions are a separate result, not extra runtime gameplay tests. Earlier model-source checks and earlier Catalog counts likewise are not added here. VALIDATION.json records exact source evidence fingerprints, runtime counts and limitations without embedding private runtime logs, snapshots or saves.

## Boundary of the claim

Service auth, role and contact gates use injected boolean fixtures. Player and actor positions are manually placed at an approved spawn. Passing therefore does not prove real network authentication/session plumbing, NPC distance geometry, movement, client rendering, keyboard controls or a GUI equip workflow. HistoricalEquipment checks source issuance before a cast; it does not reconstruct every historical equip intention. Existing baseline permissiveness for unused fields on older actions is not broadened or claimed repaired. Old-save compatibility is not a goal and no existing save was read, deleted or migrated.

## Reproduce in a fresh isolated checkout

Use the pinned parent source tree plus this checkpoint, .NET SDK 8.0.426, and a private output root. Do not run these tests against a normal save or deployment Resources directory. The Catalog test deliberately writes changed and oversized JSON to its second argument before restoring the original bytes.

Set REPO to the isolated checkout and RUN to a new private output directory. Put HOME, DOTNET_CLI_HOME, XDG_DATA_HOME, XDG_CONFIG_HOME, XDG_CACHE_HOME, XDG_STATE_HOME, TMPDIR, NUGET_PACKAGES, NUGET_SCRATCH and NUGET_HTTP_CACHE_PATH in distinct writable directories inside RUN. REPO must itself be a disposable working copy inside RUN, not the original frozen input checkout. The original module projects retain 82 explicitly declared bin/module and obj/module directories across 41 pinned projects; --artifacts-path alone does not move these. Verify every frozen input byte before and after, permit only those predeclared output directories and reject every other new path. This is not a claim that the working source directory has no new files. Use the existing official SDK and local empty-source NuGet.Config. If the native bridge is required, use the separately built verified `libbusiness_lua.so` through a private LD_LIBRARY_PATH, never a substituted original GS binary.

For each build, use Debug, `--artifacts-path "$RUN/artifacts"`, the test NuGet.Config, `--disable-build-servers -m:1 -nodeReuse:false -p:UseSharedCompilation=false -p:NuGetAudit=false -p:EnableNETAnalyzers=true -p:RunAnalyzersDuringBuild=true -p:TreatWarningsAsErrors=true`, and, only when overriding the documented repository-relative defaults, these global properties:

- `HostProject=$REPO/server-business/Online/Jianxia2.BusinessHost.csproj`
- `OnlineRoot=$REPO/server-business/Online`
- `OverlayRoot=$REPO/server-business/Online/CombatTestItems`

Build Host first, then each `tests/ConfiguredEquipment/{Catalog,Policy,Service}/ConfiguredEquipment.{Catalog,Policy,Service}.Tests.csproj` and run its corresponding executable before continuing. SDK artifacts use the project name as directory; Catalog assembly is `ConfiguredEquipment.Catalog.Tests.dll`, while Policy and Service each use `Jianxia2.BusinessHost.Tests.dll` in their separate project artifact directories.

Copy the entire `$REPO/server-business/Online/CombatTestItems/Resources` directory to `$RUN/private-item-resources`; never symlink the writable deployment selection to Source. Arguments are:

- Catalog: read-only original Resources path, then private-item-resources path.
- Policy: private-item-resources path.
- Service: new private-save root, REPO, private-item-resources path.

For example, from the isolated repository root (with the private environment and Resources copy prepared as above):

```sh
dotnet build server-business/Online/Jianxia2.BusinessHost.csproj --artifacts-path "$RUN/artifacts" --configfile tests/ConfiguredEquipment/NuGet.Config --disable-build-servers -m:1 -p:UseSharedCompilation=false -p:NuGetAudit=false -p:EnableNETAnalyzers=true -p:RunAnalyzersDuringBuild=true -p:TreatWarningsAsErrors=true
dotnet build tests/ConfiguredEquipment/Catalog/ConfiguredEquipment.Catalog.Tests.csproj --artifacts-path "$RUN/artifacts" --configfile tests/ConfiguredEquipment/NuGet.Config --disable-build-servers -m:1 -p:UseSharedCompilation=false -p:NuGetAudit=false -p:TreatWarningsAsErrors=true
dotnet "$RUN/artifacts/bin/ConfiguredEquipment.Catalog.Tests/debug/ConfiguredEquipment.Catalog.Tests.dll" "$REPO/server-business/Online/CombatTestItems/Resources" "$RUN/private-item-resources"
```

Build Policy and Service with the same options and use their assembly paths and arguments specified above. No absolute validation-workspace path is required. Retain the first failure and its evidence. The original frozen runner and full evidence remain outside this minimal checkpoint. VALIDATION.json separates the original isolated run, the first relocated run's output-inventory failure, and the successful fresh second run. Future relocated checkouts still require their own verification. Publishing this checkpoint does not itself establish a production rollout or normal game-session success.

## Repository-relative validation, second fresh run

The unchanged ten production files, five C# test files and three adapted project files were executed again with their repository-relative defaults. Host plus Catalog/Policy/Service rebuilt with zero warnings and errors; 36/30/72 checks passed, and all nine steps returned zero. All 1,465 frozen input pins remained unchanged. The isolated working copy generated files only in the 82 predeclared output directories; no arbitrary new source path was ignored. Actual compiler command lines covered 73 invocations and 73 projects, with 1,173 unique authored source files matched to frozen inputs and 219 exact SDK-generated source names recorded with hashes. This compiler-input audit is not inferred from PDB document counts. Peak sampled process-tree RSS was 1,761,984 KiB.

The first relocated run passed the same builds and tests but correctly failed its overall source-inventory guard (exit 81): original module output properties created 1,105 files in the working source tree. That failure and its unchanged input pins were retained. The second run used a new copy and predeclared, pinned project output paths rather than deleting evidence or broadly ignoring bin/obj. These two documentation files were updated after validation; compiled inputs and configuration bytes remain exactly those of the second run.
