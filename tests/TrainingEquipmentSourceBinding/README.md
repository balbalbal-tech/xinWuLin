# Phase 5: real training instance to original row binding

The new read-only adapter calls the existing NewOwnedTrainingWeaponPolicy.Validate
on a real OwnedTrainingWeapon, with expected character and claim receipt. It then
checks the complete pinned weapon.txt, exact line68 tuple0/5/29, original raw row
hash excluding CRLF (165 bytes, ba3a42206e39e71b9a50a011695b880ff07ba00c934bc6d824f14916364bc624),
and source-query position2. All 64 hex characters of the real instance ID are
preserved. No hash truncation or conversion into the earlier candidate long ID.
A binding result cannot be publicly constructed or modified.

Evidence: All31Combat/core/OwnedTrainingWeapon.cs derives ID from character/claim
and reconstructs generation1, seed/time-dependent packed stats, durability and
construction fields. All31ManualLevelAggregate/store/TrainingEquipment.cs verifies
claim receipts, ownership reservation and operation history. Its real write APIs
require an AggregateLease, expected CombatQuestSnapshot and unique operation ID;
MutateTrainingEquipment holds its gate, RequireLease/CheckExpected/map-owner/life
checks and then Commit. This adapter does NOT expose or call those write APIs.
A structurally valid instance is not proof of a current authenticated lease.

162 checks passed: actual production policy Create/Validate for16 seed/time pairs,
full identity and source join, wrong owner/claim, altered instance ID/generation/
row/packed stats/durability/construction count, corrupt/truncated source. Entire
new adapter and its readers compile against real existing All31Combat dependencies.
No fake policy or host, no stored player injection or authoritative save mutation.
Guard unchanged:180s/group2048/process1536 MiB,exit0,bounded_failure=null,3.76s,
peak342208/189096KiB. No native UI, full Host or durable transaction test.

Parent 7ae74a7bba1051c3a0cb619f9698ca1d20fe5a10. Before connecting the multi-slot
candidate, its ID model must support the real opaque identity without lossy mapping.
Only a future trusted Store adapter may attest current ownership and CAS, bind
source metadata for every owned instance, and atomically adopt a verified plan.
This phase proves one existing real instance definition, not arbitrary armor
issuance, source permissions, migration or production gameplay integration.
