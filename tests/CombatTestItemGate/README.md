# Combat-test item send gate: 36 + 121 checks

This small batch adds the pure `CombatTestItemGate` helper and tests. It does not
connect the inventory UI, equipment controls, potion hotkeys, or any Host route.
No Godot/backpack UI, authenticated Host, or in-game acceptance is claimed.

## What is authoritative

The helper reads `CombatTestState` and `CombatTestItemSnapshot` from the existing
real Shared project. An eligible intent contains the exact server item instance,
generation and equipment slot. It never grants an item, calculates an inventory
replacement, consumes a dose, applies stats, or restores HP/MP. It leaves nonce,
CAS, session and owner binding to the business controller. The Host still owns
all final validation, mutation and persistence.

Inventory validation requires one location per owned instance, distinct bag
cells and equipment slots, and the server's 64-cell accounting. Equip requires
the received `CanEquip` and level/slot conditions. Replacement equip does not
require a free bag cell; unequip does. Potion use requires received `CanUse`,
the deadline, and an applicable missing resource. Expired local time cannot
override a server denial.

## Actual evidence and limits

The first isolated .NET execution passed the existing 36 tests plus 121 added
boundary assertions, 157 total, with zero compiler warnings/errors. It used the
exact production helper and all 41 real Shared source files. PE/portable-PDB
checks linked both assemblies and all 44 handwritten source files. The data
catalog was byte-identical to the existing pinned GS catalog, not a client-made
item definition table.

The 121 additions use actual catalog scalar fields with explicitly synthetic
owner, location and resource DTO fixtures. They check all 15 weapon types and
four armor slots, three potion kinds, resource eligibility, cooldown boundaries,
missing/consumed instances, generation replacement, zero-free-cell replacement
equip versus unequip, and that constructing an intent cannot mutate local state.
The synthetic full-bag capacity case does not claim the fresh closed test kit
organically fills 64 bag cells.

The server catalog's closed subset is 15 weapon types, four armor pieces and
three potion definitions. Its fresh level-60 full-stock policy yields 49 owned
instances: five equipped and 44 in the bag, leaving 20 free cells. Each potion
kind is restocked to 990, with 99 per stack. These are source-verified server
policy expectations; the pure helper tests do not execute grant, loadout, save,
replay, transport or field combat.

The candidate relocates three project input references for normal repository
layout: Shared, the production helper, and the existing server catalog. The
production helper, baseline assertions and added assertions remain byte-exact.
The initial 157 results apply to the original isolated wrapper. The normal
repository-layout wrapper was then independently built and executed: another
36 + 121 = 157 assertions passed, with zero warnings/errors and exact PE/PDB
closure over all 44 handwritten sources. Its three terminal counters and the
two assertion groups were checked independently for the exact expected counts.
No result was inherited across the project relocation. See
`evidence/ACCEPTANCE.json` and `evidence/DEPENDENCIES.json` for exact hashes.

The repository-layout build took 19.895 seconds and its observed owned-process
RSS peaked at 357,515,264 bytes. After kernel-confirmed build-process release,
the runner waited at least 30 seconds before the test. Final process release was
confirmed at 2026-10-10T17:14:37.605718Z with no live owned processes. The test
finished between memory samples; a zero sampled test RSS is not a zero-memory
claim. Resource sampling targets 250 ms and is not asserted to be hard real-time.

## Reproduce from the repository root

Requires the existing .NET 8 SDK. No additional package source or Godot is needed.
Use the project's offline NuGet configuration:

    dotnet build tests/CombatTestItemGate/CombatTestItemGateReview.csproj --configfile tests/CombatTestItemGate/NuGet.Config --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:NuGetAudit=false
    dotnet tests/CombatTestItemGate/bin/Debug/net8.0/CombatTestItemGateReview.dll

Expected terminal counters are `COMBAT_TEST_ITEM_GATE PASS 36`,
`COMBAT_TEST_ITEM_BOUNDARIES PASS 121`, and `COMBAT_TEST_ITEM_REVIEW PASS 157`.
Resource admission, process ownership, cooldown between SDK stages and exclusive
execution-slot requirements must still be honored in constrained environments.

## Still outside this batch

Actual original-control retirement; Saved=false or late-reply reconciliation;
same-nonce replay and persistence failures; consumption reflected into the UI;
weapon changes affecting the final skill cast gate; authenticated NPC grant,
field combat, potion use and return; visual/pixel acceptance and restart recovery.
