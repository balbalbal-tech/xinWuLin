# Existing Fuhu46 L1 row consumes original sealed configuration

The remaining literal-built row in the Luohan/Jiaye/Weituo/Wenshu/Fuhu source-row provider family now consumes a **1,876-byte original-source-sealed snapshot**. Only `FuhuSource.Row(1)` construction changes. Its complete fields and serialized bytes remain identical; the original `fuhu_l1_only` guard/error is retained verbatim. This is not a new skill, level, cost, effect or gameplay admission.

## Exact source, complete record shape, narrow projection

Original GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`; script `script/skill/少林禅僧/伏虎气功.lua`, Git blob `da4b945f8b1d3cbef087310e492ed12add2dcbd7`, SHA-256 `a76284541b281f77dc1cfafa738cca6cce1bf583ed484d9bd47088e2e6a34381`, 1,559 bytes. The original master is line45 with row SHA-256 `70d3f723b881592e5dea94761ce719d5c34045f537133cab51f9d9d596c7aca7`. Original maximum remains **7**, but the snapshot contains **L1 only**.

All nine original records are retained and reproduced by the existing bounded literal reader (no Lua/GS execution): four base records, one cost record, three missile records, and one complete `damage_life` vector. The new closed compiler rejects missing/additional/reordered/misnamed records instead of silently stripping unknown effects.

Projected row values are source subskill P/F=0/0, burst raw19, missile count1, X70/PB20/PX100 and the entire original vector including separate Z90. Range600, UseAR0 and missile-wait raw18 continue through the existing sealed master-table binding. The unchanged row type has no separate damage-Z member; Z remains in `DamageVector`, without changing the serialized shape.

Four records remain evidence only: burst-speed100, mana8, vanish-after-collide1, and signed damage-interval -1. This tranche does not activate timing, missile, cost or effect semantics from them. Existing next-wait0, state/persist zeros and empty state vector remain explicit legacy row values, not generalized native blank/default rules.

## Why the snapshot is independent of the cost source

Fuhu46 is a `lua-level-cost` entry, unlike the already configured gas roots. The existing `NEW-test-variant` cost manifest may legitimately contain a different script pin. Using that cost-source reader to construct this previously fixed row would newly couple row parameters to a cost test variant.

The new binder therefore uses only its separate exact original snapshot and existing sealed master identity. It has **no `RuntimeSkillCostSource` or `MobileSkillRuntimeConfiguration` dependency**. The snapshot hash is checked before parsing; input is capped at8 KiB and retained values are detached/immutable. The binding independently accepts only L1 and checks ID46, original line/hash, literal script path and maximum against the existing catalog. No new external source file or runtime-cost row is deployed.

A separate-process, configuration-only witness initializes a schema-valid `NEW-test-variant` manifest with mana12 and a deliberately changed source script whose L1 burst is20 and X is71. The static reader confirms those changed fixture records, while the actual existing `FuhuSource.Row(1)` still returns original burst19/X70 and the identical original row hash. This is **not** a gameplay/admission test; no startup cost transaction, Type1 gate, cast, RNG or original script runs. Existing downstream variant/admission checks are not relaxed.

## Execution boundaries retained

The complete `FuhuSource.Select` and `FuhuSource.Resolve` tail remains byte-identical, including its existing literals and RNG order. `FuhuRootCombatArithmetic` and its exact witness/Type1 source path, ownership, targets, NEW clocks, resource costs, save/receipt identities and all other providers are untouched. This tranche closes the row-construction configuration gap, not every Fuhu execution mechanism. Child195/196 and source levels2–7 remain outside the existing admission.

## Necessary configuration checks and v5 lock

```sh
dotnet run --project tools/fuhu-l1-row-configuration-integrity/FuhuL1RowConfigurationIntegrity.csproj -c Release -- <repository-root>
dotnet build tools/configuration-startup-preflight/ConfigurationStartupPreflight.csproj -c Release --disable-build-servers -m:1
dotnet tools/configuration-startup-preflight/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll --source-root <repository-root>
```

The focused checker references the actual Host, without reader/signature stubs. It verifies original table/helper/script byte size, SHA-256 and Git blob, full master-cell equality, all nine records, every old row field, exact JSON serialization, 73 bounded rejection cases and the old provider error. Original row SHA-256: `1fdde080f3574fdeff5d9bcf186811206c20d16766accc72f38a58683a61aabe`.

Actual Host+checker and Host+preflight builds pass with zero warnings/errors. V5 changes the existing Host-project source pin, adds the three Fuhu source files and the new resource: **36 source pins, 41 resources, unchanged29 runtime sources and26 cost rows**. One new Fuhu row observation and one new resource observation are added; every59 prior v4 non-checkpoint observation remains identical. Four altered source/project pins plus an altered v5 manifest reject before consumer output. The v1–v4 locks and their historical results are untouched.

The existing completeness lock and unified/literal/default-diagnostic query inputs do not declare these new provider files or resource. Their data, readability counts, missing-path/unsupported classifications, unknown maxima and pins remain unchanged. The new resource and newly reviewed code/expected.v5 paths need exact `-text` checkout protection; the parent owns final shared integration and Git publication.
