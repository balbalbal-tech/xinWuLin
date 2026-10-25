# Existing Luohan35 level parameters from its deployed source

Luohan35 levels 1–7 were already supported by the provider. Its level-dependent MainX, burst/next-skill wait/missile count and constant persist/damage/state fields now come from the same deployed pinned root script rather than only literal arrays/expressions. The old values remain a full equivalence guard. The consumer domain remains exactly the old 1–7 range, with original invalid skill/level guards unchanged.

`ConfiguredRootStageScalars` now indexes root+level: Luohan35 levels1–7 plus the unchanged Jiaye36, Weituo38 and Wenshu39 L1 roots. Its existing vector/scalar compiler and old-row guards are reused. Table-field binding, costs, ownership, RNG, clocks, saved row values, receipt identities and child-stage behavior do not change.

## Source-data API versus runtime admission

`ReadConfiguredLevel` keeps its exact existing configured-level lookup/rejection. A separate internal `ReadConfiguredSourceLevel` data query can evaluate a source-declared level using an already-configured unambiguous source pin. Configured levels reuse the existing lazy record cache. Other source levels have a bounded lazy cache after checking configured source presence, identical anchor pins, master max-level <=1000, requested level and immutable configuration identity. All actual reads go through the same original pin/path/catalog checks and unchanged literal evaluator. The only new production consumer is the already-supported Luohan35 higher-level provider.

No runtime-cost row, new skill handler, source profile, script expression subset or gameplay admission is added. This source-data API cannot register casts. No source bytes or canonical inventory are newly deployed.

## Verified provenance and values

- GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`.
- Existing `gas/35.lua` source blob `89b36bfea8d85595879d0c98f68e0df9b5d726eb`, SHA-256 `43cf934188f3603fe8d9838f789fdb1d48466772c3b33ac7d168eda96c1ed734`, 1319 bytes.
- Canonical existing batch01 SHA-256 `097ab94b0e1ffc5da25221e91831d7d297b826fc49f232ad427ba919287267fc` is a test oracle only, not a runtime input.
- MainX by level: 95,100,105,110,115,120,125.
- Levels1–4 burst/next-wait/count: 12/9/1; levels5–7: 19/14/2; persist remains2.
- Damage PB/PX remain20/100; state Z/PX remain1/25.

The standalone tool verifies actual source pins, evaluates seven levels, compares all42 records to the canonical snapshot and rejects five invalid levels. Production reader compile passed with zero warnings/errors. Cumulative Host/cache integration compile is coordinated separately.

```sh
dotnet run --project tools/luohan-level-parameter-integrity/LuohanLevelParameterIntegrity.csproj -c Release -- <repository-root> [canonical-batch01-path]
```

## Remaining child-source boundary

Canonical batch02 contains verified original bytes for child177 (blob `7110747eeff492ee95bee1f97f88152a2911b892`, SHA-256 `3246497cb994822365ec6268956c9d7584f5085f778fa80d029c30be75fc652e`) and replacement178 (blob `49393adf726a7234863749ed19af367a9f80894c`, SHA-256 `950318e396f5f1b0f7d77db7859cecfebeecf1d534c2422f191869e26d55e881`). Their original curves account for current ChildX, SubP and SubF: childX95/100/105/110/135/145/155, replacement+50; P0/0/8/9/10/12/15, F0/0/10/12/15/17/20. However, these child scripts and their bundle are not inputs to the existing deployed Host source closure. This patch does not silently introduce that deployment dependency or substitute root35's script for them. Child values and learning requirements remain unchanged.

No cast, RNG, Host entry point, listener or Lua/GS runtime was executed.
