from pathlib import Path
r=Path("/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108")
s=(r/'client/Business/New_ConfiguredWorldMain.TrainingEquipment.cs').read_text()
assert 'trainingEquipment.CanReturnToInventory(c)' in s
assert 'TrainingEquipmentContext!=c' in s
assert 'CloseTrainingEquipment();OpenInventory();' in s
for field in ['CharacterId','ConnectionGeneration','MapId','MapEpoch','WorldRevision']: assert 'owner.Source.'+field in s
assert 'CanReturnTrainingEquipmentToInventory(c),()=>{if(Current())ReturnTrainingEquipmentToInventory();}' in s
assert 'if(!CanReturnTrainingEquipmentToInventory(TrainingEquipmentContext))return;' in s
inventory=(r/'client/Business/New_ConfiguredWorldMain.Inventory.cs').read_text()
assert 'inventoryState.Activate(owner,NewConfiguredInventoryRead.Mode);inventoryView!.Open();_ =RefreshInventoryRequest();' in inventory
assert 'inventoryView!.Close();OpenTrainingEquipment();' in s
print('MAIN_ROUTE_STATIC_ONLY 10 checks; full Main not built or executed')
