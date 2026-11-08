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

## Phase 8: bound command adapter to existing single-weapon writes

TrainingEquipmentBoundCommand accepts a real existing AggregateLease plus the
verified Store fence. It obtains the exact captured snapshot only after checking
that fence against the same Store, then invokes the existing EquipTrainingWeapon
or UnequipTrainingWeapon. The actual Store rechecks lease/CAS under its own gate,
so a race after the fence check cannot bypass version validation. No lease is
manufactured, no permission is inferred from a source row, no retry occurs, and
no post-commit validation exception is introduced by the adapter. It adds neither
a network command nor any production call site or multi-part save schema.

Updated real Store test passes16 checks including retired real lease rejection
without file change, stale fence, persisted operation-ID replay rejection without
file change, actual Equip→Unequip→Equip with unchanged owned instance/inventory,
and disk reopen. Existing single-weapon persistence is used, not a simulated
writer. This does not establish account authentication, UI or multi-part adoption.
Original coordinated guard120s/group1024/process768MiB: exit0/bounded_failure=null,
4.77s,peak group409628/process240960KiB. No Host/Client rebuild or engine launch.
Parent3c429a0b11d2838ebbaea1d74b1027b022af2ff0; frozen candidates unchanged.

## Bound-adapter fault recovery gate

Test-only follow-up to bbb04a029167043b37db968702c4962be6baf4cf; no new gameplay
or production writer. The new adapter is exercised through all seven existing
QuestStoreFaultPoint values in fresh independent directories. Each actual Equip
fails outward, the actual Store latches unknown, its old fence cannot read and a
second command is rejected. After disposal/reopen, pre-publication points recover
whole old equipment state; AfterCommitPublish/AfterCommitDirectorySync recover the
whole new state, with exactly one extra operation/revision and identical owned
instance, inventory and claim receipt. No automatic recovery retry is performed.
Fault injection uses the Store's existing public test hook, not edited save bytes.

58 total checks passed (16 existing +42 fault checks). Original guard120s/group1024/
process768MiB: exit0,bounded_failure=null,5.27s; peak387236/220072KiB. Actual current
Store DLL and newly compiled adapter used; no full Host rebuild/start, UI or TCP.
This validates the existing single-weapon durable boundary only. Structured next
step remains a separately versioned multi-slot aggregate plus owned-source binding,
then Store transaction API/receipt closure, then authenticated protocol and client.
Do not retrofit extra slots into current training weapon keys or migrate live saves
based on the candidate in-memory model. All current frozen candidates untouched.

## Real-Store anchored candidate preview

TrainingEquipmentCandidateAnchor joins the actual equipped training instance to
the independent opaque-ID model and operation receipts. Capture requires a current
verified Store fence and an actually equipped source; no bag cell is guessed for
an unequipped ordinary inventory item. The initial candidate uses the actual
character, Store revision, complete instance identity/generation and native slot2.
The actual aggregate SHA remains separately anchored, not confused with the
candidate-only snapshot digest. Candidate staging capacity/cells are explicitly
NEW coordinates, not ordinary backpack coordinates.

PreviewUnequip and ValidatePreview require the same unchanged real Store root.
They generate/replay the independent receipt and never call a Store mutation.
A real subsequent commit invalidates the preview. The adapter deliberately has
no Commit API: mapping candidate cells into the old single-weapon save would be
an incorrect implicit migration. This is only the one verified real instance,
not arbitrary multi-part ownership, issuance, admission or gameplay integration.

65 checks pass (58 previous regression +7 anchor-specific checks): real owner/
revision/root and source identity linkage, candidate replay conservation, no
persistent-byte/equipped-state change during preview, rejection of un-equipped
capture, forged digest, out-of-bounds staging cell and stale anchor after a real
Store commit. Guard120s/group1024/process768MiB unchanged; exit0,
bounded_failure=null,6.52s; peak389504/220768KiB. No Host/Client build or engine.
Parent78dd0ced041572d34f7e341ef7e2a92e71296fb0. Existing saves remain unchanged
except fresh isolated test fixtures; frozen candidates untouched.
