# Narrow Root weapon inventory fixture (pending implementation)

Production candidate is ../../server-business/Online/BusinessStore.MobileRootWeaponExtension.cs.

No fixture has been generated or executed yet. The worker was recalled to release a parallel slot. This file is a concrete test plan, not evidence of passing results.

Use source slices rather than a project reference to the whole Host. A partial StoredTumoWeaponOwner cannot be extended in a different assembly that merely references a built Host DLL. Pull the exact owner/instance/grant and inventory/item models, Resolve/NewInputs/TimeSeconds, and generic inventory validator from the integration checkout. Link the real recovered EquipmentAttackSource.cs and shared weapon catalog source files. The fixture should record SHA256 pins for each extracted source and clearly mark any minimal collaborator fixtures.

Cases required:
1. Old 3/no medicine Next4, old3/medicine Next8, extended5/no medicine Next10, extended5/medicine Next10, including partial and all medicine exhaustion. Read/validate leaves nullable JSON absent and input bytes unchanged.
2. New grant creates two independent source constructions, real source8/9 items and 165 total weight, replacing same owner with revision+1 and player+1. Actor unchanged. Original owner/inventory unchanged until proposal is applied.
3. Same operation/hash replay after changed current revisions and lawful equipment swaps returns exact original receipt and no extra items/inputs. Different hash conflicts; different operation rejects second issuance.
4. Existing extension ledger with missing8/missing9, unauthorized8/9 without extension, wrong keys/Next, equipment medicine, absent core1/2/3, wrong generation/character, duplicate source/type, invalid source item metadata all reject.
5. Single-field tamper seed/time/template source hash/rebuild hash/profile hash/physical/magic/durability/series/weight/name/quantity/source generation/identity/grant revisions/highwater/initial slots rejects. If a test changes both item and receipt, distinguish coordinated forgery from single-field corruption.
6. New grant after clock rollback or revision overflow fails before any input mutation. uint time boundary, character0/0xffffff/0x1000000, same Guid==Serial allowed once, cross-item Guid/Serial conflict rejected.
7. Existing global universe includes all Root medicine grant identities even exhausted. Add high old-spear wire0x6b000001 negative case and cross-serial conflict. Do not claim disjoint prefix alone proves global uniqueness.
8. Generic inventory malformed location/duplicate location/weight/quantity/schema rejects; success swaps do not revalidate historical initial extension bag slots as current positions.
9. Persist/deserialize exact extension model and validate rebuilt values. Old JSON has no new field. These are only DTO/helper checks, NOT whole-state cold-load or durability proof.

Later integration (not narrow fixture): real NPC Open/Command scope, existing pending busy guards, whole-save BeforeReplace failure and uncertain publication recovery, runtime102 authorization, remote417, selection/retirement/replay and all legacy weapon/medicine receipt regressions.
