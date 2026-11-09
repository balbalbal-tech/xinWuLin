# Narrow equipment cache lifecycle regression: verified pure fixture

This test-only candidate is based on the published861536df712becab7486a788634b4a2105a81690.
It has no required-level evidence/316047623 ancestor and contains none of that
frozen payload. Production code and existing WorldSync assertions are unchanged. The fixture now links three previously omitted real production dependencies.

The added block tests the real linked WorldSyncBuffer and ItemGate through a
synthetic protocol fixture: confirmed worn gear, character-generation rollover,
rejection of old full/unchanged replies, required new full snapshot despite an
identical item hash, no cursor mutation on rejection, new-generation cache reuse,
saved death disabling unequip/potion use, saved revival restoring ordinary
eligibility, and cache retirement requiring another full snapshot.

This is not a test of actual connection loss, authoritative server death/revival,
a saved receipt, pending mutation resolution, UI input or a Godot scene. Those
require their actual integration paths. In particular the fixture's explicit
full snapshot does not authorize resending any unknown-outcome operation.

Read-only production inspection found current gates: BusinessMain.CombatTest
checks pending connection/authentication/character generation/session/map epoch/
view epoch; command timeout invokes ConnectionLost; RetireAdventureMovement calls
RetireCombatTest to clear pending state and retire additional UI. No new bug was
confirmed by that inspection, and no runtime rule was changed.

Verification status: PASS 60 WorldSync client contracts (44 existing and 16 new).
No optional real-Host fixture input was supplied; those conditional assertions
were not exercised. This is synthetic protocol/production-component coverage,
not actual network, scene, saved receipt or authoritative server lifecycle QA.

Validation used an explicitly NEW independent budget: 180 seconds, group 2048 MiB,
process 1536 MiB, original run_bounded.py and shared runtime lock. It is not a
historical guard or substitute for blocked full Client/scene validation. Offline
restore used the existing empty-source NuGet.Config; no dependencies downloaded.

Two ordinary compile failures were retained before the successful run: first
missing CombatTestMapSnapshot, then EquipmentDirectoryView/ConfiguredWeaponAppearance.
The project now links those three actual production files (8452 bytes total).
No stubs, production changes, removed assertions or relaxed limits were used.
Final run: exit 0, bounded_failure null, 4.27 seconds; group peak 334728 KiB,
process peak 199588 KiB. Free disk before 2417631232 bytes, minimum 2412834816,
after 2412830720 bytes. Preflight was >=2.25 GiB, stop threshold 2.125 GiB,
output budget 128 MiB. No threshold was triggered.

Complete logs and disk measurements remain in the cloud workspace directory
equipment-worldsync-validation-20261108: complete (first failure), corrected
(second failure), and closure-fixed (success), each with result/disk JSON.
All publication remains frozen; this local validation does not authorize push.
