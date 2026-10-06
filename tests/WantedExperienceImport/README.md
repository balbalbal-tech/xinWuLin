# Ordinary experience authority import checks

From the repository root with .NET 8:

```
dotnet build tests/WantedExperienceImport/WantedExperienceImport.Tests.csproj --disable-build-servers -m:1
dotnet tests/WantedExperienceImport/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll .
```

This suite tests the stopped-store import through the actual `BusinessStore` and
its exclusive filesystem lease. Test account salts and unusable random password
hashes are private, fresh fixtures and are never reported. All fixture saves are
deleted after the run. No native GS program or Lua source is executed.

The policy and each player's selector/predicates must be explicit JSON-required
facts. Checks cover absent zero/false fields, unknown members, unsupported
selectors, provenance, catalog binding, actual ownership and generation, combat
revision fences, duplicate rows, existing facts and immutable global policy.

Import preserves all existing identity, HP, EXP, task, inventory, event and RNG
state. Only the global policy, selected facts, catalog-derived next threshold and
selected combat revision may change. Already-ready and saturated EXP survives
reload; unselected players retain legacy mode. Downed HP never supplies predicate
facts. Interrupted source/recovery and unfinished death receipts block import.

The suite also checks shared source-capacity reservations, an otherwise valid
store 64 bytes below the 3 MiB world section cap, one-store locking, failed atomic
replacement, temporary-file cleanup, and a successful retry of the same batch.
Malformed interruption and reservation cases are deliberate guard fixtures;
`WantedExperienceHost` separately exercises actual source acceptance and death.

No claim is made about manual LevelUp, original combat-stat initialization,
native bookkeeping effects or original GS runtime equivalence.

Verified 2026-10-06: 249 assertions passed, build with zero warnings/errors.
`results/` contains the build/run logs, report and focused source/assembly hashes.
