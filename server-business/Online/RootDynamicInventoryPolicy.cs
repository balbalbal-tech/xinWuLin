using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;
// Root is one adapter to the shared historical allocator, not a second counter.
// Current retains its existing 4/8 legacy phases. Dynamic issuance alone starts at NEW reserved boundary 10.
internal static class RootDynamicInventoryPolicy
{
 internal static long Expected(StoredTumoWeaponOwner owner,ConfiguredMedicineGrantV3? medicine)
 {
  if(owner is null||owner.Character==0||owner.Generation<1)throw new InvalidDataException("dynamic_inventory_owner");
  var scope=new DynamicInventoryOwner(owner.Character,owner.Generation);
  var producers=new List<ValidatedDynamicInventoryProducer>();
  if(owner.ConfiguredEquipmentV2 is{} ledger)
  {
   if(!ConfiguredWeaponPolicy.SupportedOwner(owner)||ledger.Version!=2||ledger.Receipts is not{Count:>0 and<=64})
    throw new InvalidDataException("dynamic_equipment_ledger_identity");
   var stamps=new List<DynamicInventoryGrantStamp>();
   foreach(var r in ledger.Receipts)
   {
    if(r is null||r.Instance is null||r.Character!=owner.Character||r.Generation!=owner.Generation||
     r.GrantPolicy!=ConfiguredWeaponPolicy.GrantPolicy||!MobileRootWeaponSupplyContract.Hash(r.OperationId)||
     !MobileRootWeaponSupplyContract.Hash(r.RequestHash)||r.PlayerRevisionBefore<1||r.PlayerRevisionBefore==long.MaxValue||
     r.PlayerRevisionAfter!=r.PlayerRevisionBefore+1)throw new InvalidDataException("dynamic_equipment_grant_identity");
    // Preserve registered owner5 source binding. Never resolve by template/name alone or silently use shipping GS.
    var catalog=ConfiguredWeaponSourceRegistry.Catalog(r);var definition=catalog.Require(r.TemplateKey);
    if(r.DefinitionSha256!=catalog.DefinitionHash(r.TemplateKey)||r.Instance.SourceSha256!=catalog.SourceSha256||
     r.Instance.Type!=definition.ClientType||r.Instance.SourceGeneration!=1)
     throw new InvalidDataException("dynamic_equipment_source_identity");
    stamps.Add(new(r.Instance.SourceInstanceId,r.AcceptedMs,r.PlayerRevisionAfter,r.OperationId,ReceiptHash(r)));
   }
   producers.Add(new(scope,"root-configured-equipment",Array.AsReadOnly(stamps.ToArray())));
  }
  if(medicine is not null)
  {
   if(!MobileRootMedicineV3Contract.GrantValid(medicine)||medicine.CharacterId!=owner.Character||medicine.Generation!=owner.Generation||!MobileRootWeaponExtensionPolicy.HasExtension(owner))
    throw new InvalidDataException("dynamic_medicine_grant_identity");
   // Include this immutable grant even after the dose is exhausted; validate its registered source before projection.
   var definition=ConfiguredMedicineCatalog.Archived(medicine.PolicySha256);
   if(medicine.Execution!=definition.Execution||medicine.Name!=definition.Source.Name||medicine.Weight!=definition.Source.Weight||
    medicine.MaximumStack!=definition.Source.MaximumStack||medicine.SourceGrade!=definition.Source.SourceGrade||
    medicine.SourceCooldown!=definition.Source.SourceCooldown||medicine.SourceEffect!=definition.Source.SourceEffect||medicine.Item.DisplayTypeId!=definition.ClientType)
    throw new InvalidDataException("dynamic_medicine_source_identity");
   producers.Add(new(scope,"root-configured-medicine",new[]{new DynamicInventoryGrantStamp(medicine.Item.SourceInstanceId,medicine.AcceptedMs,
    medicine.PlayerRevision,medicine.OperationId,ReceiptHash(medicine))}));
  }
  // Existing full domain validators still verify live inventory, rebuild inputs, revisions and source activation.
  // These checks are leaf projections: no ValidatePlayer call and no allocator/domain recursion.
  return SharedDynamicInventoryAllocator.ExpectedNext(scope,producers);
 }
 private static string ReceiptHash<T>(T receipt)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(receipt,BusinessStore.Json))).ToLowerInvariant();
 internal static long Current(StoredTumoWeaponOwner owner,bool medicineGranted,ConfiguredMedicineGrantV3? medicine=null)=>owner.ConfiguredEquipmentV2 is not null||medicine is not null||MobileRootWeaponExtensionPolicy.HasExtension(owner)?Expected(owner,medicine):medicineGranted?8:4;
 internal static void Validate(OnlineState s,uint id)
 {
  var owner=MobileTumoEquipmentPolicy.Find(s,id)??throw new InvalidDataException("dynamic_inventory_owner");
  if(s.AdventurePlayers[id].Inventory.NextInstanceId!=Current(owner,MobileRootMedicinePolicy.HasMedicine(s,id),MobileRootMedicinePolicy.ConfiguredGrant(s,id)))throw new InvalidDataException("dynamic_inventory_next");
 }
 internal static long Next(OnlineState s,uint id){Validate(s,id);return Expected(MobileTumoEquipmentPolicy.Find(s,id)!,MobileRootMedicinePolicy.ConfiguredGrant(s,id));}
}
