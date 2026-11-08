# NEW read-only same-slot source attribute comparison

The existing backpack comparison now shows each item's verified original-table
base attributes, reusing `CombatTestSourceEquipmentStats.Describe` rather than
adding a second catalog or computing stat deltas. This is a NEW presentation
extension, not restoration of original comparison behavior. Unknown provenance
says `未核验，不推算`; a verified source row without base stats remains explicitly
absent. Actor totals, upgrades, equip authorization and server state are unchanged.

The standalone .NET 8 project links the production comparison, source verifier
and send gate, and references the real Shared project. Its 19 synthetic checks
cover both verified items, independent unknown sides, missing slot, stale and
invalid inventories, source provenance mismatches, absent source values, unchanged
name summarization and snapshot immutability. Run with:

    dotnet run --project tests/CombatTestEquipmentComparison/CombatTestEquipmentComparison.csproj

## Validation status on 2026-11-08

`git diff --check` passed. Restore/build was attempted using the installed
.NET 8.0.427 MSBuild entry point, but stopped in NuGet RestoreTask with MSB4018:
`System.IO.IOException ... 'NuGet-Migrations'` during named mutex creation.
A private TMPDIR did not resolve the same environment failure. Therefore the
initial build did not execute the assertions. The environment owner subsequently
restored the normal runtime-directory configuration (`XDG_RUNTIME_DIR`). With
that supported configuration, the documented `dotnet run` command compiled the
real Shared project and linked production helpers and **passed all 19 checks**.
No compiler warnings or errors were emitted. The initial failed attempts are
not counted as passes.
No Godot scene, Main, server, save mutation, Windows or pixel validation ran.
The previously blocked broad scene suite was not retried or replaced with a
smaller scene run. The complete Client build and UI validation are still required
before being described as release-ready.
