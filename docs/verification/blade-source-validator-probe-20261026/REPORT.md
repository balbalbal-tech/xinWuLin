# Blade source-validator isolation audit

## Executed result: PASS

The bounded second launch completed normally (exit0) in1.326 seconds. It invoked exactly `BladeActionDefinitions.ValidateOriginalSources(string)` and `BladeRootCombatDefinitions.ValidateOriginalSources(string)` in one fresh process against the actual pinned Release deployment. All six checkpoints were recorded in order:

1.110 audited source files,71 deployment assembly files and82 deployment data files matched pins.
2.The fail-closed native DllImport resolver was installed on the exact BusinessScripts assembly before target-type inspection.
3.All43 embedded-resource pins matched.
4.Action validator passed; runtime configuration remained uninitialized.
5.Root validator passed; runtime configuration became initialized with identity `9B14A89BF32CA3CF7C43813CE9BE7DE9DE5D2FB61B4A6C5CA578AE5765777AED`.
6.All pinned source/assembly/data files still matched after validation.

`nativeImportAttempts=0`. Product assemblies observed loaded were only `Jianxia2.BusinessScripts`, `Jianxia2.Shared`, `Jianxia2.BusinessHost` and `GsFoundation.WalkStep`. The process produced838 bytes of combined stdout/stderr. It was supervised with a110-second deadline,5-second kill grace,1MiB combined persisted-output cap and256KiB result cap, with core dumps disabled. No timeout or output-budget termination occurred. No JIT, W^X, GC, product validation, BaseDirectory or native-guard behavior was changed.

The authoritative execution files are `run2-process.json`, `run2.log` and `run2-result.json`. Source audit and the executed method scope are intentionally separate: only the two exact validators plus configuration-state inspection ran, not every method described by the source audit.

### Preserved initial startup failure

The first guarded launcher process ended immediately with exit153/SIGXFSZ (`File size limit exceeded`) under a broad2MiB process file-size limit. Its capture was empty and no in-process result was produced. It is preserved as an incomplete startup, not counted as a validation or native-guard pass. Original `process.json`, `run.log` and derived `attempt1-result.json` remain intact.

A BCL-free `timeout /bin/true` probe passed under that file-size limit. A separate `dotnet --info` probe, containing no project assemblies, reproduced immediate SIGXFSZ and empty output. Syscall tracing was unavailable because ptrace was denied; no escalation or tracing bypass was attempted. A runtime-startup interaction with the broad file-size limit is established, but the precise failing syscall is not. A memory-backed-file interaction remains an inference, not a traced fact.

The one technical startup retry retained the same launcher bytes, all input pins and fail-closed native guard, but replaced the process-wide file-size limit with parent-supervised limits on persistent output/results. There were exactly two target-launch attempts in total; no further target execution occurred after success.

## Source-audit conclusion

The inspected reachable callgraph supports a fresh-process, externally read-only configuration check of the two exact methods. It has no reached original Lua/LuaVm invocation, gameplay resolution, RNG draw, network/listener, store/save, or aggregate Host startup edge. This is not a claim that all code in the containing assemblies is safe to execute.

It is **not** a no-global-state operation: root validation installs an immutable runtime-configuration singleton, builds immutable catalogs/cost capabilities, fills lazy caches and registers the code-page provider. A fresh process and fixed deployment/data identity are mandatory. Failed Lazy or type initialization must not be repaired or reset to continue a test.

## Initializer and callgraph

### Action validator

`BladeActionDefinitions.ValidateOriginalSources` reads helper/2359/2360 files, calls `TumoSourceConfig.ReadOriginalLiteral`, then checks source ID, level and MP against its two definition records. Its initializer creates only records and ASCII SHA256 recipes.

`ReadOriginalLiteral -> PrepareGroup -> Sources.Value/LoadManifest + SourceSkillConfiguration.Current.Require -> SourceSkillLiteralReader.ReadLevel -> OriginalManaBatch.ReadManaPointCost`.

The master-table loader reads bounded embedded JSON plus sealed coverage gzip. Coverage construction builds data-only relation/parameter indexes. The literal reader parses bounded tables and curves; it does not execute Lua. `ReadManaPointCost` only classifies strings. Action validation does not reach `MobileSkillRuntimeConfiguration.Current`.

### Root initializer

All declaration-ordered Catalog9–46 fields initialize. Selecting a historical catalog is not an isolation mechanism.

The first runtime-configuration read occurs at `Catalog12Tumo=WithCooldown(...)` (BladeRootCombatDefinitions.cs:38):

`WithCooldown -> MobileBladeCooldownContract.ForDefinitionId -> MobileBladeRootAdmissionShapes.CooldownFor -> MobileSkillCostDomains.LegacyDefinitionId/Find -> MobileSkillRuntimeConfiguration.Current -> Load/Parse`.

This precedes Catalog46. Requirement lookup also enters the same configuration. Runtime configuration parses a bounded local JSON file and pinned embedded execution templates, then assigns its singleton. Template/definition constructors are data records, not executable handlers.

Catalog19–44 extension factories allocate records, calculate hashes and consult generated `PlayerSkillCatalog` identities. Bawang/Liuhe recipes initialize the field-directory digest through `MobileBladeRootFieldContract.TargetCatalog -> MobileOrdinaryDefinitions.ForMap`; those are literal spawn-definition records, not live NPC creation. Catalog45 applies the closed mana-v2 shape wrapper. Catalog46 applies `MobileSkillCostDomains.Upgrade` using runtime rows/templates. No Host or execution-owner constructor is used.

### Root validator body

1. Generated `ConfiguredSkillManaDebit.Require/RequireDomain` and `ConfiguredSkillResourceCost.Require` validate code-owned cost tokens. Static entries allocate immutable capabilities and check source-table identity; they do not debit resources.
2. `PlayerRootExtensionDefinitions.ValidateOriginalSources`:
   - Wuying original hashes/mapping/constants and pure GasCost checks.
   - Indra pinned originals -> literal reader -> single-XZ parameter compiler.
   - Wuying three-impact identities and five original hashes; damage-parameter lazy remains dormant.
   - Yangyan and Meihua original byte validation; their damage-parameter lazies remain dormant.
   - Root weapons116/722 -> original-literal readers -> exact-record checks and pure damage parser.
   - Qiongtu/Gunsao table pins -> original-literal readers -> exact-record guards.
   - Mingjing `OriginalParameters` -> original-literal parsing -> exact nine-record guard -> monster parameter compiler.
   - Bawang/Liuhe original table/hash/GB936 row checks -> original-literal readers -> full-record compilation. Their `Encoding.RegisterProvider` calls mutate only the process-wide managed provider registry.
3. Lieyang/Jingang original hash validation. `MobileJingangRootPolicy.ValidateSourceContract` enters only source/hash checks, not store operations. Jingang's parameter/child-descriptor lazies remain dormant.
4. Action validator.
5. Six Type1 validators:
   -35/36/38/39 rows -> `ConfiguredRootStageScalars.Create -> RuntimeSkillCostSource.ReadConfiguredSourceLevel/ReadConfiguredLevel -> ReadPinnedSourceLevel -> SourceSkillLiteralReader`, then pure scalar/magic/table compilers and row construction.
   -41 legacy row -> sealed embedded Daxumi snapshot + master-table cells.
   -46 legacy row -> sealed embedded Fuhu snapshot + master-table cells.
   -All six -> `SourceType1PrimaryParameters.Current.Require -> embedded registry Parse -> RuntimeSkillCostSource.ReadConfiguredLevel -> pinned bytes/literal reader -> exact damage-record comparison`. Source41's companion is parsed, not applied.
6. Explicit original-literal reads for Dacheng30, roots24/27/25/28/31 and next1910/172, followed by existing pure parsers/guards. Dacheng calls `Parse`, not `Original`; its original-source lazy is not evaluated here.
7. Catalog-shape checks use managed normalization, immutable upgrade recipes and comparisons.

No `Evaluate`, `Resolve`, attack sampling, passive application, child dispatch, engine, listener or persistence operation is reached.

## Dormant VM APIs

Legacy Tumo `Read*`, RootWeapon `Read`, and Qiongtu/Gunsao/Bawang/Liuhe/Mingjing `Read` implementations retain VM constructors. Shipping-call search found no calls to those legacy entrypoints in the current production tree; remaining `OriginalManaBatch.ReadLevel` references in shipping source are inside the dormant Tumo/RootWeapon implementations. Their nested Reader/PrivateReader types must not be instantiated. The enclosing literal-reader and pure-cost calls do not instantiate them.

## Dependency roots and coverage limits

`resourceRoot` is not the complete dependency root. Tumo/RootWeapon manifests and many extension source readers use `AppContext.BaseDirectory/CombatSkills/Resources`; Type1 parameter readers use `AppContext.BaseDirectory/config/runtime-skill-sources`. This harness uses the actual canonical deployment directory for AppContext.BaseDirectory, without changing it or using symlinked data paths. `RuntimeSkillCostSource.ReadPinned` forbids symlinks on the entire ancestor chain, and this guard remains intact.

The root validator does not call `RuntimeSkillCostSource.ValidateStartup/Validate`. Passing these two validators would not independently establish full26-row cost-source validation, every dormant Lazy getter, gameplay restoration, original VM equivalence, or runtime admission.

## Harness boundary

`ReadOnlyBladeAudit.cs` is BCL-only; it has no compile-time product assembly references. It verifies input pins, permits only hash-verified deployment assemblies, loads the exact BusinessScripts assembly and installs a throwing/counting DllImport resolver before loading or inspecting product target types. Reflection and NoInlining separate the target methods. The resolver never falls back. It then verifies embedded-resource pins and, if all gates pass, invokes exactly:

1. `BladeActionDefinitions.ValidateOriginalSources(string)`; configuration must remain uninitialized.
2. `BladeRootCombatDefinitions.ValidateOriginalSources(string)`; configuration must become initialized with the pinned identity.

Configuration-state inspection is reflection-only. Any exception/import attempt stops the test. Post-checks rehash every pinned audited source, deployment assembly and data file. Output reports attempted rather than assumed completed methods.

No BusinessEntry, Host constructor, InitializeMobileTumoDemo, Endurance, Resolve, Evaluate or RuntimeSkillCostSource.ValidateStartup is invoked. No APIs or product guards were modified or stubbed.

The unique added tool is `server-business/Online/bin/Release/net8.0/ReadOnlyBladeAudit20261026.dll`,31744 bytes. It did not replace any existing file. No DLL dependency tree was copied. Compiler source, response file, logs and manifests remain in this independent evidence directory.

Both launches used the existing Host runtimeconfig/deps files and the same unique launcher. The first broad process file-size limit caused the documented incomplete startup. The successful supervised second launch used the bounded persistent-output policy described above. All retained tool sources/logs/evidence plus the small launcher are below2MiB.

## Identities

- Host.dll: `4454662de4971a03082bbce6bf3b9c0df6a953aaa569daad6521680ff9402150`
- Shared.dll: `a20377f24af6425b9001384339c4531e4fc1aafe223ff06c84d89d88b9ac6ae8`
- BusinessScripts.dll: `e3c8c318ab21d85947d08de0a9ff1b790af38c624732f2b488ff590acfcbc1b1`
- Added launcher: `e87d6870d211094ddc6695978406b7e15a0565e3d1cd6adfc664938ee42b70a0`
- Launcher source: `f7e1bcc639d52f9acc88f34378f114a9ad33b0d48f458aedb16812a4cc871f6f`
- Input manifest: `303724e0cdfe725e9b5fb909ed5a506de043e4d9ba3c9c97110c80792ab8d819`
- Existing V21 manifest: `f1bb24743fc3221a6f982f9be2f71f08759c36ca3b1b34f54fdf014a64e18ac5`
- Expected runtime configuration identity: `9B14A89BF32CA3CF7C43813CE9BE7DE9DE5D2FB61B4A6C5CA578AE5765777AED`

Exact per-source, assembly and deployment-data SHA256 and byte sizes are in `input-manifest.json`. These pins identify the reviewed snapshot, not a claim that every method in every pinned file was executed.
