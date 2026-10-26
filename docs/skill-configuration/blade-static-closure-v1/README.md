# Blade L1 static-source closure

This is an independent byte, provenance, record and consumer-closure audit for
19 existing source-read calls in ten files. It adds no gameplay feature or
execution admission. Base: `a09d50d3fa5269a6555d15861471a16699a0139f`.
Original authority: `balbalbal-tech/gs` at
`5988037fa7f800370581c30c23d3b12a37655a9c`.

## Exact source and budget matrix

`source-closure.json` contains the full SHA-256, Git blob, byte length, original
path, physical master line/row SHA, source maximum, and complete-configuration
hash for every row. IDs are not physical row numbers. All selected reads remain
L1. Counts and budgets below follow BASE, COST, MISSLE, DAMAGE, STATE, IMME order.

| Group / ID | Physical master line | Source maximum | Record counts | Query budgets |
|---|---:|---:|---|---|
| tumo / 2359 | 2054 | 1 | 2,1,1,1,0,0 | 3,3,3,3,3,3 |
| wubu / 2360 | 2055 | 1 | 2,1,1,1,0,0 | 3,3,3,3,3,3 |
| zhanmo / 24 | 25 | 5 | 2,1,0,2,0,0 | 3,3,3,3,3,3 |
| ranmu / 27 | 28 | 7 | 2,1,0,2,0,0 | 3,3,3,3,3,3 |
| fengmo / 25 | 26 | 5 | 2,1,2,2,0,0 | 3,3,3,3,3,3 |
| wuchang / 28 | 29 | 7 | 2,1,2,2,0,0 | 3,3,3,3,3,3 |
| wuchang / 1910 | 1769 | 7 | 0,0,0,2,0,0 | 3,3,3,3,3,3 |
| damo / 31 | 32 | 7 | 0,1,0,1,0,0 | 3,3,3,3,3,3 |
| damo / 172 | 161 | 7 | 5,0,0,1,1,0 | 6,3,3,3,3,3 |
| dacheng / 30 | 31 | 10 | 0,0,0,0,3,0 | 3,3,3,3,4,3 |

The legacy budget includes the terminating query: **recordCount < budget**.
Empty categories still need one sentinel slot. Manifest companions 2362, 2363,
2364 retain their old membership and exact identities, but no rebound caller or
proposed preflight observation reads them. Their evidence is not new admission.

## V20 → V21 closure

- 25 new reviewed-source pins: ten changed caller files, six unchanged typed
  factor compilers, nine unchanged original scripts. Refresh the existing
  `TumoSourceConfig.cs` pin: 113 → 138.
- Nine new **fixed** `CombatSkills/Resources` deployed seals: seven roots plus
  1910 and 172. The seven `config/runtime-skill-sources` seals are different
  deployed files and cannot substitute for these. Independent seals: 29 → 38.
- Reuse the fixed helper/master, Dacheng30 and group-manifest seals; reuse the
  master/coverage embedded resources and all already reviewed provenance and
  shared typed dependencies. Resources43 and runtime-profile sources29 stay fixed.
- `v21-pin-suggestions.json` is the exact machine-readable delta plus ten
  configuration/physical-row witnesses. `source-closure.json` also gives exact
  base/candidate bytes and inverse-replacement proofs for all ten callers.

The six newly pinned typed compilers are `BladeRootFactor`, `ZhanmoRootFactor`,
`RanmuRootFactor`, `FengmoRootFactor`, `WuchangRootFactor`, and `DamoRootFactor`.
The existing coverage import also constructs `SkillConfigurationRelations` and
`SkillConfigurationParameters`; both are reused pinned dependencies.
`SourceDamageLifeParameters`, `SourceMagicVectorParameters`,
`DachengPassiveSource`, and `TrainingArithmetic` (including the
`FactorCoefficients` data type) were already pinned.

**Guard precision:** 2359/2360's `BladeRootFactor.Parse` fixes the damage row/vector,
ID/L1/MP, not the entire Records list. The action validator checks ID/L1/MP only.
Other root/Next/Dacheng guards enforce complete ordered sequences. The proposed
preflight independently hashes every complete configuration and invokes only
those existing pure typed guards; it does not strengthen or weaken production
admission. Never use serialization of internal-only typed properties as a
substitute for full configuration evidence.

## What was verified

Thirteen manifest source files were rehashed against the original pinned index
and GB18030 raw master rows. All full L1 records agree with the preexisting
batch-01/inventory-04 static artifacts and the new focused core result. These
are **static data evidence**, not newly executed original Lua results.
The ten configuration hashes also match the startup-binding packet. Nineteen
inverse call replacements exactly restore all ten preimages; the shared reader
is a 1383-byte insertion with legacy code unchanged.

Source inspection finds only supported literal tables, default-Line integer
curves and ordinary comments. Repeated X values have equal Y, matching the
pinned helper's early constant return. Factor ordering includes separate M;
PD/PX default to100, other absent factors to0. Exact parser and manifest bounds
remain enforced. No unsupported source or over-budget category was found.

The candidate V21 lock and runner were inspected read-only, with exact snapshot
identities in the matrix. This audit performed no parser recompilation, original
Lua/GS execution, aggregate Host startup, private arithmetic initialization,
cast, RNG or save. Final integrated build/preflight receipts remain separate;
source facts do not establish original timing, relation dispatch or live actors.
