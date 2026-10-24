# Source-bound configured dagger selection: 19 to 28

Base: `4dbdf2ad896e541ba160f5eaa50505efa72922d1` (the verified nineteen-item selection).
GS commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

## Configuration delta

Only `server-business/Online/CombatTestItems/Resources/configured-equipment.v1.json` changes production behavior. Revision 5 becomes 6. All nineteen existing entries remain identical. Nine dagger tuples are appended: `0/14/10001` and `0/14/10003` through `0/14/10010`; the previously admitted `0/14/10002` is not duplicated.

All nine are level 1 in the pinned GS table. They occupy physical line 1069 and lines 1071–1078 of weapon.txt; all retain the original thirty columns and raw-row SHA256. Their combined weight is 735; the complete selection weighs 2745. The source file remains 671894 bytes with SHA256 `6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e`.

The deployed production `ParseSelection`, `Derive`, and `VerifySources` are reused. There is no copied stat-derivation algorithm and no production C# change. The selection bound remains 32, bag capacity 64 cells, and CombatTest weight capacity 100000.

## Honest presentation and skill scope

The nine entries use `static-base-weapon-unmapped-v1`. Their source appearance and historical model remain null. The existing NEW type-14 dagger display fallback is reused without adding a source-item/model mapping. No new icon, original animation or world.bin mapping is claimed.

Skill 2307 is exercised only through the existing NEW CombatTest weapon-admission and resource-consumption path. Its generic proxy resolution is not proof of the original Huifeng combat, multi-hit, missile, poison, hit rate, native costs or native formula. No skill implementation changes are made.

## Test scope

- Catalog validates all six pinned GS tables and 15710 rows, exact twenty-eight-entry selection, nine dagger levels, source-only null appearance, numerical integrity, uniqueness, source identity and tamper rejection.
- Policy retains the previous source-stat, conservation and synthetic level-100 boundary probes. The level-100 fixture is not a claim about Service progression.
- Each new dagger uses real `CombatTestService` and `BusinessStore` grants, equips and un-equips at actual initial level 1 before any level-up, swaps dagger to stick and back while preserving instances, verifies 2307 refuses a stick and 116 refuses a dagger without mutation, then checks existing NEW 2307 admission and configured resource costs. It cold-reopens the equipped item, verifies exact source stats, un-equips through Service and cold-reopens again.
- Existing nine new-stick level-60 cast tests and five high-level stick refusals remain intact.
- Combined grant families can require 84 cells while the bag remains 64. After old equipment, 990-stock potions and appearance weapons leave 13 cells, the twenty-eight-item batch must fail without partial insertion. Valid individual grants fill the remaining cells, further grants and a new consumable fail atomically, and the full bag cold-reopens successfully.
- Actor placement on a legal source-spawn cell is fixture setup, not a movement or navigation test.

## Limitations

No deployment, live server, original GS executable or user save is used. No rendered client GUI validation is claimed. The embedded selection identity changes; compatibility or migration of preexisting configured-item stores is not established. Full GS tables, generated test stores and binary artifacts are excluded from publication. The old lost generator CLI is not part of this change.

## Reproduction

Build the existing Catalog, Policy and Service projects under `tests/ConfiguredEquipment` with .NET SDK 8.0.415. Catalog takes source-item and independent deployment-item resource directories; Policy takes the item resource directory; Service takes a fresh test-save parent, repository root and item resource directory. Resources reside under `server-business/Online/CombatTestItems/Resources`. Service creates a GUID child directory. Check current source checksums and DLL/PDB linkage using `tools/jiaye-visual/verify_pdb_sources.py`.

## Verified result (2026-10-24 UTC)

- Catalog: PASS 93 checks, six source tables / 15710 rows / 28 selected items.
- Policy: PASS 1334 checks.
- Actual Service and Store: PASS 1161 checks. This includes all nine new daggers equipping and un-equipping at actual initial level 1, actual swaps and wrong-weapon refusals, NEW 2307 admission/resource consumption, cold reads and capacity refusal.
- Final builds: zero warnings and zero errors.
- Current-source portable-PDB verification: Catalog 10 documents, Policy 4, Service 6 and production Host 584; all matched, with no unmaterialized documents. PE CodeView and deterministic PDB SHA256 linkage passed.
- Selection SHA256: `23b8eefcc3eb7164549fbb817cb465a26c5a1b35c4d48bdc54e7edea8ef83d61`.

These results do not upgrade the NEW 2307 proxy into a proven original Huifeng implementation.
