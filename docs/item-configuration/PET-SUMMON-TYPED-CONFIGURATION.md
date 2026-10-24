# Typed pet summon configuration (lane 5)

`SourceItemConfiguration.PetSummon` is a lazy, immutable typed consumer of the recovered GS table. It is reachable through the existing `SourceItemCatalog.Shipping.FullConfiguration` binding and is also consumed by the item configuration CLI. The implementation lives beside the full configuration reader so existing projects that explicitly include that reader also compile the typed consumer without changing their file lists.

## Source authority

- Repository: `balbalbal-tech/gs`
- Commit: `5988037fa7f800370581c30c23d3b12a37655a9c`
- Path: `settings/item/pet_summon.txt`
- Exact bytes: 1,198; strict reversible GB18030, 14 columns, one header and 29 data rows.
- SHA-256: `9242ba5fce1245b7b0dfe32a96328bcf43aed9e9251e0fee562497c5cc2bc5e8`
- Git blob: `0592b5900113290a74d67b4ebd1177e622e98c78`

The existing embedded manifest/chunk/expanded-document pins remain unchanged. The typed reader consumes that authenticated document, checks the source commit and table identity/schema, and retains each raw JSON row and physical-line/raw-byte SHA-256 provenance. It does not reinterpret `Particular` as a complete Genre/Detail/Particular item key.

## Read-only API and fidelity

- `Rows`: all 29 data rows in physical source order.
- `FindAll(particular)`: all matching rows, never silently first/last wins.
- `RequireUnique(particular)`: explicit missing or ambiguous diagnostic.
- `DefaultTemplate`: exact source text, not a resolved NPC/template identifier.
- `Stages`: exactly four ordered slots, each exposing ordinal and nullable Level, Ability, Template. Entirely blank slots remain explicit; blank Ability in sword rows is null, not zero. For Particular 100, stage 1 is Level 40, Ability null, Template 灵剑2.
- Each row reports `UnsupportedRuntime = true` and `unsupported-pet-summon-runtime`.

This is configuration loading/querying, NOT automatic summoning or an inferred progression algorithm. Level/Ability metadata does not establish threshold comparison, AND/OR semantics, priority, player eligibility, pet stats, or a resolved template. No assumptions about these unproved behaviors are executed.

## Verification and non-changes

Run `dotnet run --project tools/item-pet-configuration/ItemPetConfiguration.csproj` for the pure embedded-reader schema checks. It covers all four slots, populated/empty stages, nullable Ability, terminal rows, provenance, missing keys, duplicate preservation and explicit ambiguous lookup, wrong authority/header, invalid/overflow numeric cells, and missing default template. Mutations are synthetic schema inputs with an explicitly supplied test digest; shipping still uses the unchanged embedded pins. No source scripts or gameplay handlers are run.

The ordinary item configuration CLI also forces typed loading and reports `typedPetSummonRows` and `petSummonRuntime` alongside existing integrity counters.

Unchanged: 195 exact source files, 180 decoded, 15 opaque, 94,425 physical rows, 38,339 numeric descriptor rows; existing duplicate item tuples; source item issuance policy, 87 equipment definitions and 28 default test grants. `item_use_add.ini` remains opaque retained bytes, with no lossy decoding or fabricated use rules. No gameplay regression, listener, GS binary, user desktop, full-host build, summons, grants, or other runtime effects are part of this change.
