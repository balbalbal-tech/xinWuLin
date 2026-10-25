# Existing Luohan177/178 child parameters: explicit deployment closure

The already-supported Luohan child177 and replacement178 levels1–7 now consume their source-derived level records through a sealed canonical snapshot. `ChildX`, `SubP`, `SubF`, persist and damage/state vector parameters no longer come only from duplicated arrays. The existing arrays/row fields remain mandatory equivalence guards before source values are returned.

## New deployment dependency — explicit and atomic

New file: `server-business/Online/ActiveSkills/Resources/luohan-child-levels.v1.json` (7290 bytes).

Embedded resource: `ConfiguredChildLevels.Luohan177178`.

SHA-256: `ed95bd51e6ebe1a29f9aa2d4176d52b367dac334624122bd3b9874b984030a33`.

The Host project needs exactly one additive EmbeddedResource entry. Publish the resource, reader, binding and project entry atomically. Missing/wrong resource fails closed; there is no silent literal fallback. No new external Lua file, source bundle, runtime-cost row or startup file path is deployed. The existing table/catalog and source cache remain unchanged.

This is an explicit parameter-data closure, not an inferred extension of the runtime-cost allowlist. The source bundle and canonical inventory used to generate/check it remain development evidence only.

## Original provenance

GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`.

- 177: `script/skill/少林武僧/罗汉拳(子).lua`, Git blob `7110747eeff492ee95bee1f97f88152a2911b892`, SHA-256 `3246497cb994822365ec6268956c9d7584f5085f778fa80d029c30be75fc652e`, 1343 bytes.
- 178: `script/skill/少林武僧/罗汉拳(招).lua`, Git blob `49393adf726a7234863749ed19af367a9f80894c`, SHA-256 `950318e396f5f1b0f7d77db7859cecfebeecf1d534c2422f191869e26d55e881`, 1026 bytes.
- Pinned helper SHA-256 `1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818`.

The snapshot includes exact table/helper/script pins and each source row's identity. Its 56 records equal both existing canonical batch02 records and independent constrained-literal evaluations of the original source bytes. Production verifies the complete snapshot byte seal, bounded size/depth, exactly two sources/seven levels each, strict child scalar shapes and the existing damage/state-vector compiler. It cross-checks source line/hash/path/max-level against the existing sealed master catalog.

## Preserved values and boundaries

177 damage X by level: 95,100,105,110,135,145,155. Replacement178 is +50. Child177 P:0,0,8,9,10,12,15; F:0,0,10,12,15,17,20. Replacement178 has no source sub-skill probability/factor records; the explicitly recognized replacement shape retains its existing zero values. Persist remains2. Every complete damage/state string and selected field must match the original row.

The existing provider's invalid skill/level guards still run first. Supported child levels, ownership/admission, subskill selection algorithm, RNG order, clocks, target fences, costs, learning requirements, saved row values and receipt/policy identities do not change. No new skill/stage or evaluator expression is admitted. The reader performs no reflection dispatch or Lua execution.

## Verification

Standalone production-reader build: zero warnings/errors. Original script size/SHA-256/Git blob and helper identities verified; all14 existing rows and56 original records match; eleven tampered snapshot or outside-domain cases rejected; private snapshot isolation checked. Catalog identity and the single additive Host project line were inspected separately. Parent-coordinated cumulative Host integration compilation remains required.

```sh
dotnet run --project tools/child-level-parameter-integrity/ChildLevelParameterIntegrity.csproj -c Release -- <repository-root> [canonical-batch02-source-bundle]
```

No gameplay, RNG, cast, listener, Host entry point or original GS/Lua runtime was executed.
