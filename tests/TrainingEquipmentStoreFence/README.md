# Phase 7: actual Store snapshot fence

TrainingEquipmentStoreFence captures an actual FreshCombatQuestStore.Read result,
requires its owned training instance/claim reservation, verifies the original row,
and binds the exact Store object, immutable snapshot, revision, aggregate and
inventory hashes. RequireCurrent fails after any changed root or a different Store
open. The fence exposes no write/lease/adoption API. It does not replace the Store's
own authoritative RequireLease, CheckExpected, map-owner and life checks, nor does
it prove an outside caller is authenticated. No multi-part save schema is installed.

The test invokes actual existing CreateTrainingEquipmentGeneric, authenticated-owner
binding/map entry, ClaimTrainingWeapon, EquipTrainingWeapon, ReadCommittedBytes and
OpenTrainingEquipmentGeneric against one fresh isolated test directory. It verifies
capture does not write; actual equip invalidates the old fence while preserving
instance/inventory; the Store itself refuses the old expected snapshot; reopening
preserves exact equipment/identity/bytes but rejects the prior Store fence. Map
entry uses its required test geometry callback; no hit or attack is requested.
No fake Store or manually fabricated persisted player is used.

10 checks pass. The whole new component compiles against the existing real Release
Host dependencies (no Host rebuild/launch). Original conservative Store guard:
120s/group1024/process768 MiB; exit0,bounded_failure=null,5.02s;
peak group388604/process215924KiB. Two preliminary compile failures (missing existing
friend assembly name, obsolete LoadGuide1206 API from historical test documentation)
were corrected to Jianxia2.BusinessHost.Tests and current LoadGuides1206And1209.
They occurred before any Store directory creation, not resource/permission failures.
No guard change or protected execution retry occurred.

Run with repository, component repository and nonexistent fresh directory arguments;
set HostAssemblyDirectory to the actual validated Release output. This covers existing
single-weapon durable API plus new read fence, not new multi-part persistence,
network/UI integration, fault injection or full Host/Client/Godot acceptance.
Parent3192fcbb479ca057bd6051a7eb01b662f556c8a6. Frozen candidates untouched.
