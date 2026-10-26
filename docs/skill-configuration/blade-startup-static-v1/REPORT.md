# Blade startup source binding v1

## Result and scope

Exactly two production files and ten L1 source reads now call the original-only static literal capability. Existing original-byte identity checks remain mandatory. Reversing only the ten substitutions restores both entire preimages byte-for-byte; static initialization order, definition recipes, typed guards, full-record checks, admissions, and gameplay logic are unchanged.

The focused component build compiled both production candidate files with **0 warnings and 0 errors**. The original **93 checks** passed (`focused-results.json`). The final portable project was then actually built and run against a thin source-only root: the two candidate callers plus the candidate core reader, with other source files linked read-only from the existing repository. No dependency DLLs were copied. It passed the same 93 checks, four exact source/output/inverse-preimage hash checks, and two frozen managed-baseline identity checks (`portable-results.json`). All ten complete configuration results match the original frozen results.

The baseline BusinessScripts native-import fence observed **zero attempts**. Aggregate runtime configuration remained uninitialized. These are component/source checks, **not a complete Host build, service start, or end-to-end gameplay acceptance**. Those remain the integrator's responsibility.

## Exact changed calls

| Owner | Group / original skill ID | Level |
|---|---|---:|
| `BladeActionDefinitions.ValidateOriginalSources` | tumo/2359, wubu/2360 | 1 |
| `BladeRootCombatDefinitions.ValidateOriginalSources` | dacheng/30, zhanmo/24, ranmu/27, fengmo/25, wuchang/28, wuchang/1910, damo/31, damo/172 | 1 |

Every call retains the same original `native/skillfunctions.lua` bytes and group/ID script path. No generated configuration substitutes for an original script. The action validator retains its existing ID/level/mana-only check; no stronger guard was silently introduced. The root validator retains `DachengPassiveSource.Parse`, five root-factor `Parse` calls, two next-configuration validators, and the existing definition ID/level/mana checks. The eight root-source configurations pass unchanged source-linked and frozen-baseline pure validators; 32 malformed record/level/cost cases have matching exception type and message.

## Callgraph and initializer boundary

The existing entry is `BusinessServer.InitializeMobileTumoDemo`, selecting action, root combat, or root endurance validation; root endurance delegates to root combat.

Old source-read path:

`TumoSourceConfig.Read*` → `ReadGroup` → `PrepareGroup` → `OriginalManaBatch.ReadLevel` → nested `Reader` → `LuaVm`.

New path:

`TumoSourceConfig.ReadOriginalLiteral(group,id,1,originalHelper,originalScript)` → unchanged `PrepareGroup` → `SourceSkillLiteralReader.ReadLevel` → per-category sentinel budget check → unchanged pure `OriginalManaBatch.ReadManaPointCost`.

The core capability is separately owned and preserves all legacy entry points. Group/level/catalog/byte identity checks and original mana domains remain in force.

Action static initialization constructs two immutable rows from constants, ASCII recipes, and SHA256, then a read-only list. `MobileBladeActionDefinition` defaults are scalar/string/null values. The test safely executes this action-only initializer and new action source validator. It accesses only old action rows, **not** the old source validator. Complete serialized action definitions equal the frozen baseline.

Root initialization eagerly builds Catalog9 through Catalog46/All in declaration order. Its final `MobileSkillCostDomains.Upgrade` chain reaches file/resource-backed `MobileSkillRuntimeConfiguration.Current`. Its full validator also visits generated cost guards, extension-source checks, Lieyang/Jingang and six Type1 source validators. These reach `ConfiguredRootStageScalars` and `SourceType1PrimaryParameters.Current.Require` → `RuntimeSkillCostSource.ReadConfiguredLevel`. Although the inspected current source reader there is literal, this task does not certify the entire aggregate closure.

Therefore the test **never invokes the aggregate root initializer or validator, Host startup, factor `Evaluate`, `Resolve`, original Lua/GS, cast/RNG, world mutation, deployment, or save code**. Compiling the root file does not establish startup execution. The old pure parsers allocate scalar records only; their lazy original-source properties are not dereferenced.

## Evidence

- `scope-proof.json`: exact preimage/output SHA256 and Git-blob identities, all ten substitutions, frozen baseline assembly hashes. The portable test rechecks candidate bytes and reverse-call preimages.
- `call-change.patch`: complete production diff; no other production edits.
- `focused-results.json`: frozen 93-check result and all ordered source configurations.
- `portable-results.json`: actual final portable run, matching 93 checks plus scope/baseline checks and the native-import fence.
- `source-authority.json`: exact original source pins, configuration hashes, and independent agreement with the core reader's final 13-source cohort for these ten inputs.
- `tools/blade-startup-static-integrity`: portable source-linked project and test source. No binaries or generated build directories are part of this deliverable.

No old Lua VM was executed to create a new equivalence claim. Evidence is the original byte identity, established literal-reader semantics, existing exact record witnesses, and independent complete-record agreement. New static-parser errors and removal of native-load/runtime failures are **not blanket old-error parity**. Only the stated pure-validator negatives have measured exception parity. Source data does not grant new skill, level, target, effect, or gameplay authority.

## Reproduce

Use an existing immutable managed baseline matching the two hashes in `scope-proof.json`, together with its managed dependencies. Do not regenerate it by running old source readers. Set both paths explicitly; the project rejects omitted build parameters. Runtime path arguments are also mandatory.

```sh
REPO=/path/to/integrated/source-root
BASELINE=/path/to/immutable/managed-baseline

dotnet build "$REPO/tools/blade-startup-static-integrity/BladeStartupStaticIntegrity.csproj" \
  -c Release --nologo \
  -p:RepositoryRoot="$REPO" \
  -p:BaselineHostDirectory="$BASELINE"

dotnet "$REPO/tools/blade-startup-static-integrity/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll" \
  "$REPO" "$BASELINE"
```

The project source-links the two changed callers, core reader, literal parser, catalog loader, pure legacy mana classifier, and existing factor guards. Existing managed references use `Private=false`; only the required catalog/coverage resources and small source manifest are embedded/copied. There is no service-start command. Do not replace this focused check with aggregate root initialization.
