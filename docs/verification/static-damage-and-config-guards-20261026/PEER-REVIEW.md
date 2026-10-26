# Static damage providers and configuration guards: bounded peer review

Reviewed on 2026-10-26. **No remaining source-review blocker was found in the exact snapshots below.** One V18 reviewed-source closure omission was found and corrected before this conclusion. This is an independent read-only review of code, retained preimages, source authority and recorded component evidence, not an independent execution of those checks.

## Exact scope

This cohort has **five unique production paths**, not six: the two task packets update the same service in sequence. The separately reviewed deployment-reader package is outside this publication scope.

| Frozen input manifest | SHA-256 |
|---|---|
| `skill-pinned-damage-static-20261026/manifest.json` | `0c1429e5fd38b4e5724ce3ab904f73ac1294541ad80e32a4425fc34efd67703e` |
| `pinned-damage-preflight-v18-revised-20261026/manifest.json` | `8aff2ee827f98ce8f93791ede6ec38a4950c1e45fca3b5d329e2a361ee3589ba` |
| `medicine-index-snapshot-20261026/manifest.json` | `439ea41f91717b44ea505924bf82903913c7c025c6fd71727433faaeafe338cd` |
| `task-ordinary-chain-gate-20261026/manifest.json` | `dba800d3629841725efe8ffe7408dd0aa615739da1ca50a7b2f453e2b85f4c8a` |
| `task-ordinary-cash-precheck-20261026/manifest.json` | `770300215732016faa36e44c47469088e09c5fc054547e8d7c19f3614c3d9e48` |

Production output SHA-256 values, relative to repository root:

| Path | Reviewed output |
|---|---|
| `server-business/Online/ActiveSkills/MeihuaSource.cs` | `daa622dac9718738c0584bfae304003f296a79823f9905962ba9a7b894740a38` |
| `server-business/Online/ActiveSkills/IndraRootCombatArithmetic.cs` | `2114f1a17a75bae8865e9c058c2db4996883a478736306c0dbfadd56956cd779` |
| `server-business/Online/ActiveSkills/WuyingThreeImpactSource.cs` | `e06d2d6bb9dde1c8e39d426645239f09b5784f9020ce7c4c18f3a5dce1c67f81` |
| `server-business/Online/ConfiguredMedicineCatalog.cs` | `459d8d3f78791d39a38c762d039b427d71f8b74a233761d7309a1196c0afb20d` |
| `server-business/Online/StarterStory/StarterStoryService.cs` | `9a666deecfd1f32085d735b55560ee550b8a7cd6083a11e7f79a5919e6807d78` |

All manifest output byte counts and SHA-256 values were checked. Supplied Git blob identities and retained production preimage hashes were checked as applicable. The staged shared tree was not used as the old baseline.

## Three existing skill parameter providers and revised V18

Each production diff replaces exactly one `OriginalManaBatch.ReadLevel` call with `SourceSkillLiteralReader.ReadLevel`. Reversing that substitution restores every byte of the retained original file. Original null/ID checks, helper and script identity checks, master-catalog maximum lookup, typed compiler restrictions, private immutable caches, and all combat/replay arithmetic remain unchanged.

The complete original configurations—not isolated guessed operands—have recorded static parse and unchanged typed-compiler results:

| Source / existing consumer | L1 records | Parameter witness |
|---|---:|---|
| 2374 / Meihua | 6 | Monster damage A–E 200 |
| 51 / Indra | 4 | X 180, Z 100 |
| 42 / first Wuying impact | 4 | X 30 |
| 188 / second Wuying impact | 3 | X 30 |
| 189 / third Wuying impact | 5 | X 85 |

All retain PA 0 / PB 20 / PC 0 / PD 100 / PX 100. The eight script identities, original helper and master bytes, and physical master rows were independently compared with `docs/skill-configuration/pinned-damage-static-v1/source-authority.json`. Family members 2377, 190 and 191 are byte seals only, not added parameter observations or newly admitted effects. Live consumers remain the existing Meihua, Indra and Wuying paths in `BusinessStore.MobileBladeRootCombat.cs`.

The new parameter path is static parsing and typed compilation, with no native Lua call on that path. Private original-source caches do not obtain their vectors from the NEW runtime cost configuration. The recorded invalid-NEW-cost fixture demonstrates this independence, not acceptance of invalid runtime cost profiles. Native availability/load/query failures intentionally disappear for these reads; parser failures are not claimed to reproduce every former native error. Unrelated aggregate validation and legacy readers may still execute Lua.

The initial V18 candidate omitted the unchanged `SourceSingleXzDamageParameters.cs`, which enforces category, companion-effect, count and coefficient-domain rejection for Indra and Wuying. Positive parameter hashes alone do not lock those guards. The revised manifest now adds its exact reviewed pin (`da2638580e78eb0ea05fbd92191cdd4f079f12af07d2eb626ce2d797c3cf0083`, Git blob `278429f2c37d2bb5aa8d9fe72e72f645fc6fd555`) and lists its raw-byte protection requirement. Relative to the first V18 candidate, expected data changes only by that one pin; runner code changes only by the expected-manifest hash.

Final expected V18 SHA-256 is `f5ebadacdeaaca43fe2de981d1f0a858137867455562afb50240d784223b42ae`: **101 reviewed sources, 43 resources, 29 runtime sources**, with 26 cost rows unchanged. Relative to frozen V17, it adds 12 reviewed pins, eight deployment seals and five parameter observations; all prior 89 source pins remain identical. The intended output has 96 lines, preserving 90 prior non-checkpoint lines. The earlier 100-pin candidate run is historical only and cannot establish acceptance of this revised lock. The separately captured revised integration result is recorded below; checkout-byte protection remains a parent publication check.

## Medicine index ownership

`Active()` captures one parsed index for both the active policy hash and archive lookup. `ArchivedDefinitions()` captures one index when called and retains lazy policy/source loading during enumeration. Explicit `Archived(hash)` still reads the current index once; no global cache is added. The complete policy-validation and descriptor-construction body, starting with archive lookup, is byte-identical to the preimage.

Policy bytes are still hashed before duplicate-field, typed schema, source and descriptor validation. The component evidence reproduces the old A-index/B-index mismatch, then checks captured A enumeration, next-call B visibility, unchanged default descriptor/archive JSON and tamper rejection. Removing a second index read intentionally removes errors from a different index replacement inside that call. It does not provide a filesystem-wide snapshot, same-length rewrite protection, immediate disable revocation or permission to delete archives needed by old saves. UI, Stage, the request-definition guard, ownership and persisted schemas are untouched.

## Ordinary task preflight ordering

Apply the chain packet after the published Item gate, then the cash packet. The chain preimage SHA is `eb447382e4027ff3ac365d9520c81b5ed9d754131f2af290a05e6557a98220ba`; its output / cash preimage is `bfc5e6b35eef1ca444e01f1b09adcad036c6a20260bf9ca166e493162fd43f7e`. Each exact inverse edit restores its entire predecessor file.

The chain guard no longer exempts a non-null Conditions list from ordinary predecessor completion. It remains after source-condition evaluation, outside the existing gender-aware CityTour branch, and after the MobileV2 early return. This aligns ordinary preflight with the unchanged contiguous-sequence persistence validator. It does not redefine original task semantics or constrain MobileV2's separate ordering. Original condition ID 1 is the physical row 3 `ExTask` entry; the later comment mentioning Lv is not its executable type.

The cash guard projects only Cash actions into a local Int64 in their original list order using the same checked addition as `ApplySourceActions`. Existing compilation restricts Money amounts to positive Int32 values. The guard runs after contact, prerequisite and counter checks, before Item capacity, and before `Execute` clones or stages any effects; the existing precommit `canApply` recheck also includes it. Cash overflow therefore now takes precedence over Item capacity, while the earlier guards keep their priority. This is an intentional early rejection, not a claim that all failure timing is unchanged. Default no-Cash accepts, reward execution, Finish, MobileV2, admission and save schema are unchanged.

## Evidence limits and integration requirements

- The 67 skill checks, medicine catalog checks and task read-only prechecks are recorded component evidence. This reviewer did not rerun them or execute changed production code.
- No Cast, Tick, Resolve, RNG, task acceptance, reward, grant, save, original Lua/GS, network or engine execution was performed during this review. No broad gameplay or original behavior restoration is claimed.
- Medicine and task paths do not intersect active V18 reviewed source pins. No new byte protections are needed for those files. The revised skill lock does require its explicitly listed raw-byte protections.
- Whole-Host compilation, PDB/source correspondence, the revised V18 run and final checkout-byte preservation are separate parent integration evidence. No component or earlier 100-pin result substitutes for them.

## Separately captured parent integration result

The recorded full Host is `1a0955d302d3b14e05deb281c5915b0b907ec1ab1180ce7e646db98978364b4b`, with PDB `3c96df8dad7073263d0b206c83b20fb4b9efa04789bb700b94f24a0e1632d382`. The retained `resumed-v18-proof.json` records 689 source documents and zero mismatches; this review additionally matched the five production paths above to their exact recorded PDB hashes. The parent reports compilation with zero warnings/errors.

The revised preflight artifact contains 96 lines and checkpoint 101 / 43 / 29, SHA-256 `490270f04a8be47ea0b741027e276859b11b2347bb4462d237c0f27b57678150`; its bytes and line count were independently checked. The parent reports all 90 prior non-checkpoint lines unchanged. These are captured integration results, not tests rerun by this reviewer.
