using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Read-only navigation eligibility, never equipment authority. Callers must first
// obtain this snapshot through the current InventoryState.Display(owner) fence.
// Opening the destination performs a fresh server Read; Prepare/Confirm retain
// their own exact owner/root capability checks. Raw keys are not decoded.
public static class NewTrainingEquipmentInventoryEntry
{
 public static bool CanOpen(string status,NewInventoryReadSnapshot? snapshot,string key=NewTrainingEquipmentProtocol.RawKey)
 {
  if(status!="Confirmed"||snapshot is null||snapshot.Entries.IsDefault||key!=NewTrainingEquipmentProtocol.RawKey)return false;
  var matches=snapshot.Entries.Where(x=>x.RawKey==NewTrainingEquipmentProtocol.RawKey).ToArray();
  return matches.Length==1&&matches[0].Quantity==1;
 }
}
