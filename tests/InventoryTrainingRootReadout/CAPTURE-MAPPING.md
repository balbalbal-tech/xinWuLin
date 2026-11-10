# 真实落盘 root 派生的夹具帧
This test does not execute NewTrainingEquipmentSession.Capture or a server reply producer. It constructs fixture DTOs from the retained real schema14 commit/aggregate artifacts, then executes production codecs, client states and the candidate readout.

Read-only mapping audit against Online/TrainingEquipment/NewTrainingEquipmentSession.cs Capture, store/TrainingEquipment.cs and store/TrainingDamage.cs:
- Owner: persisted characterId/connectionGeneration plus position mapId/mapEpoch/revision and playerLife.lifeSequence. Live Capture uses session character/connection and live save.Position/Life; those live session identities are NOT independently exercised here.
- Schema/profile, raw key and display type: protocol schema14/profile/1009 constants.
- Equipment policy: fixture claimReceipt.policySha256; production uses FreshCombatQuestStore.TrainingEquipmentPolicySha256. Protocol SnapshotShape and client Authenticate check the fixed expected policy.
- StoreRevision: commit sequence, read-only verified equal to persisted storeRevision for all three samples. Aggregate SHA is computed from actual bytes; inventory SHA from commit is checked against actual rows through production inventory hash.
- Quantity: actual inventory1009 quantity. Claimed: fixtures all contain non-null claimReceipt; production tests non-null receipt.
- Equipped: weaponItemKey string/non-null, matching production TrainingEquipmentState.Equipped for these schema-valid fixtures (root2 null, roots3/4 canonical1009).
- ClaimReceiptSha: persisted receipt. LastOperationReceiptSha: last Operations element, matching Operations[^1]; samples have one Claim or two Claim/Equip operations, never empty. This fixture mapper is scoped to these claimed roots, not unclaimed/empty operation roots.
- Damage policy: protocol damage-policy constant, checked by SnapshotShape.
- BaseDamage/min/max: unequipped25/25/25 per TrainingBaseDamage and CurrentTrainingAttackRange; equipped BaseDamage and minimum are NewOwnedTrainingWeaponPolicy.Attack(instance).Minimum, maximum is that production policy's Maximum. Actual persisted instance is validated before calling policy; no packed-field formula is reimplemented.

No mismatched expected fields found for sequences2/3/4. This is not a live Store reopen, server Capture execution, network, or full Main proof. Original producer31 remains separate evidence.
