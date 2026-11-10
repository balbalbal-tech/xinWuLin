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

## Follow-up: reject malformed worn-item snapshots (2026-11-09)

The NEW client gate now requires each occupied equipment slot to contain genre
0 equipment with quantity 1. Previously its location checks alone accepted a
potion or a multi-unit stack placed outside the bag with a matching slot; a
`CanUnequip` flag could then produce an unequip intent. The whole malformed
snapshot now fails closed, including attempts to act on another, valid bag row.
No snapshot is repaired or mutated locally and no new server permission exists.

This mirrors existing Host invariants, not newly reconstructed original GS
behavior: `CombatTestItemPolicy.Equip` rejects potions and
`ValidatePlayer` requires worn quantity 1 before checking catalog binding.
Original item provenance remains the pinned catalog's source commit and table
hashes; this client validation does not execute original code or prove full
original inventory semantics.

`EquipmentShapeChecks` covers all five occupied slots, four invalid genres and
two invalid stack sizes per slot, valid one-unit unequip, rejection of equip,
unequip and potion-use intents on malformed snapshots, and no local mutation.

The first focused run compiled with zero warnings/errors and passed the 36
baseline checks, then failed the historical catalog SHA assertion before the new
checks ran. Investigation traced the difference to commit `6915b8f2e`: it appended
`newDefaultLoadout` metadata without changing the source item rows. The test now
pins the current complete catalog SHA `63492b902dad38ff09a3b216af76b70b7a5c08e60554e15bdebf2469276f355d`,
matching production `CombatTestItemPins`; the old SHA remains in historical
acceptance evidence. No source-catalog assertion has been removed. The initial
failure is retained separately; it was not a memory, timeout or disk-limit stop.

The corrected focused run passed **317 assertions** (36 baseline, 121 source
boundaries, 160 worn-shape assertions), with zero warnings/errors. It completed
in 3.26 seconds, peak group RSS 320632 KiB, peak process RSS 173524 KiB, and no
bounded failure. Minimum disk free was 2425204736 bytes. The unchanged original
guard and runtime lock were used with tighter 60s / 768MiB group / 512MiB process
and 10MiB total-output limits; original disk preflight/stop thresholds were kept.

Safe run logs, initial failure, input hashes and the focused wrapper are retained
in `evidence/equipment-shape-20261109/`; `first-01.log.txt` and
`corrected-02.log.txt` are byte-identical tracked copies of the retained original
`.log` files (the repository ignores `.log`). The wrapper compiled the current gate and
three test sources against a previously built Shared DLL. Both relevant Shared
protocol source files match the current checkout byte-for-byte, but Shared was
not rebuilt, and this is not a full repository-layout project rebuild. The staged
wrapper uses explicit local paths and is evidence, not a portable clean-checkout
launcher. No Host, Godot, transport, save, native UI, rendering or original binary
was executed. Earlier acceptance files retain their historical revision scope.


## Follow-up candidate: bag equipment cannot be a stack

Status: combined focused source revision PASS, 3551 main + 121 FillEmpty assertions.
The earlier 317-assertion run applies to its recorded worn-shape-only gate, not
this additional rule. Historical 861536df7 contained a missing bag-side invariant:
genre-0 equipment quantity must be one even while still in a bag cell. The current
minimal integration adds just that invariant while retaining the newer worn-item
checks and refusal text. No whole historical file or commit was applied.

BagEquipmentQuantityChecks links actual ItemGate and the current FillEmpty gate.
It passed 3234 additional assertions: 64 cells × 5 allowed slots × quantities
2/int.MaxValue, verifying whole-snapshot rejection, no equip / bulk fill / unrelated
potion action, exact resync refusal and immutability. Positive controls preserve
single equipment even with declared MaximumStack=99, level/server restrictions,
and valid potion stack quantities 1/2/99. The combined main counter is 3551,
plus the unchanged separate 121 FillEmpty assertions; all 3672 passed in the new
run, without relabeling the earlier worn-only or FillEmpty-only evidence. No Host, save, original binary or native drag is involved.


The combined first run completed in 5.80 seconds with both compilations reporting
zero warnings/errors, peak group RSS 312800 KiB and peak process RSS 163224 KiB.
Exit was 0 with no bounded failure; final artifacts were 8925184 bytes. The
original guard, runtime lock and disk thresholds were unchanged, with 90s /
768MiB group / 512MiB process / 10MiB total-output limits. Minimum disk free was
10519859200 bytes. Current Gate SHA256 is
18650ed2d16b0c7a83e258c751e9653dd9c6079c6cd1f9e7e843e63ff3eb8871.

`evidence/bag-quantity-20261109/` contains the new transcript, reports, two focused
wrappers and exact input/assembly hashes. All prepared inputs were checked before
execution and remained unchanged afterward. Both projects reused the same pinned
existing Shared DLL; no full Shared/Client/Host rebuild occurred. Explicit local
paths document the actual run and are not a portable clean-checkout launcher.
The old 317-assertion and old 121-assertion evidence remains byte-for-byte intact.
