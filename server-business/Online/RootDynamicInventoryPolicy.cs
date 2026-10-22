using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;
// One character-local sequence. Historical consumed medicine grants reserve their IDs forever.
// Each feature keeps its own immutable receipts; equipment's local NextInstanceId is last weapon + 1.
internal static class RootDynamicInventoryPolicy
{
 internal static long Expected(StoredTumoWeaponOwner owner,ConfiguredMedicineGrantV3? medicine)
 {
  var grants=(owner.ConfiguredEquipmentV2?.Receipts??[]).Select(r=>(Id:r.Instance.SourceInstanceId,Time:r.AcceptedMs,Revision:r.PlayerRevisionAfter)).ToList();
  if(medicine is not null)
  {
   if(!MobileRootMedicineV3Contract.GrantValid(medicine)||medicine.CharacterId!=owner.Character||medicine.Generation!=owner.Generation||!MobileRootWeaponExtensionPolicy.HasExtension(owner))throw new InvalidDataException("dynamic_medicine_grant_identity");
   grants.Add((medicine.Item.SourceInstanceId,medicine.AcceptedMs,medicine.PlayerRevision));
  }
  long expected=10,priorTime=0,priorRevision=0;
  foreach(var g in grants.OrderBy(x=>x.Id))
  {
   if(g.Id!=expected++||g.Id>=int.MaxValue||g.Time<priorTime||g.Revision<=priorRevision)throw new InvalidDataException("dynamic_inventory_union_gap_duplicate_or_order");
   priorTime=g.Time;priorRevision=g.Revision;
  }
  return expected;
 }
 internal static long Current(StoredTumoWeaponOwner owner,bool medicineGranted,ConfiguredMedicineGrantV3? medicine=null)=>owner.ConfiguredEquipmentV2 is not null||medicine is not null||MobileRootWeaponExtensionPolicy.HasExtension(owner)?Expected(owner,medicine):medicineGranted?8:4;
 internal static void Validate(OnlineState s,uint id)
 {
  var owner=MobileTumoEquipmentPolicy.Find(s,id)??throw new InvalidDataException("dynamic_inventory_owner");
  if(s.AdventurePlayers[id].Inventory.NextInstanceId!=Current(owner,MobileRootMedicinePolicy.HasMedicine(s,id),MobileRootMedicinePolicy.ConfiguredGrant(s,id)))throw new InvalidDataException("dynamic_inventory_next");
 }
 internal static long Next(OnlineState s,uint id){Validate(s,id);return Expected(MobileTumoEquipmentPolicy.Find(s,id)!,MobileRootMedicinePolicy.ConfiguredGrant(s,id));}
}
