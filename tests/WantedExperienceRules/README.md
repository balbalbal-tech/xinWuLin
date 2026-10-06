# Source-backed ordinary EXP rules

Run from the candidate root under the lead's serial build/test lease:

```sh
dotnet build tests/WantedExperienceRules/WantedExperienceRules.Tests.csproj -m:1 --disable-build-servers /p:UseSharedCompilation=false
dotnet tests/WantedExperienceRules/bin/Debug/net8.0/WantedExperienceRules.Tests.dll "$PWD"
```

The harness links only the production catalog and projection. It needs no native
bridge, Lua VM, original GS, credentials, store or network. Temporary altered
catalogs exist only in a private test directory and are deleted afterward.

Coverage includes the exact100-row source and provenance, row immutability,
target-row indexing, source identity rejection (including UTF-8 and CRLF rewrites),
static `ModifyExp` golden vectors, wanted L86 threshold crossing and already-ready
balances, storage saturation, unchanged actual levels, known gate returns and
precedence, signed global caps, fractional truncation, huge finite award clamping,
and explicit rejection of unsupported projection inputs.

`Fixtures/native-static-golden-vectors.json` is an unchanged copy of the existing
finite static evidence. It also describes explicit `LevelUp` transitions for
context. The test harness does not execute or implement those transitions; it
reads their stated expected state only to seed subsequent `ModifyExp` fixtures.
This is arithmetic/catalog validation, not native equivalence, host integration,
persistence or manual-level-up acceptance.

Verified on2026-10-06 under the serial lease: build succeeded with zero warnings
and errors; the direct DLL run passed845 assertions, including20 static
`ModifyExp` vectors and100 source rows. No native library, original GS or Godot
was executed for this check.
