using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;
internal sealed record StoredConfiguredMedicineV3([property:JsonRequired]int LegacyVersion,[property:JsonRequired]long LegacyRevision,
 [property:JsonRequired]string LegacySha256,[property:JsonRequired]ConfiguredMedicineGrantV3 Grant,
 [property:JsonRequired]IReadOnlyList<MobileRootMedicineUseReceipt> Uses);
internal static partial class MobileRootMedicinePolicy
{
 private static StoredMobileRootMedicine LegacyV3(StoredMobileRootMedicine o)=>o with{Version=o.ConfiguredV3!.LegacyVersion,Revision=o.ConfiguredV3.LegacyRevision,ConfiguredV3=null};
 private static string BoundaryV3(StoredMobileRootMedicine o)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(o,BusinessStore.Json))).ToLowerInvariant();
 private static bool Version3Shape(StoredMobileRootMedicine o)
 {
  if(o.Version!=3||o.ConfiguredV3 is not{} v||v.LegacyVersion is not(1 or 2)||v.Uses is not{Count:<=201}||v.Uses.Any(u=>u is null||u.PolicyVersion!=3)||
   !MobileRootMedicineV3Contract.GrantValid(v.Grant)||v.Grant.RevisionBefore!=v.LegacyRevision||v.LegacySha256!=BoundaryV3(LegacyV3(o)))return false;
  return VersionShape(LegacyV3(o));
 }
 internal static ConfiguredMedicineGrantV3? ConfiguredGrant(OnlineState s,uint id)=>Find(s,id)?.ConfiguredV3?.Grant;
 internal static int ConfiguredUsed(StoredMobileRootMedicine o)=>o.ConfiguredV3 is{} v?v.Uses.Count(u=>u.ItemBefore.SourceInstanceId==v.Grant.Item.SourceInstanceId):0;
 internal static bool ConfiguredItemShape(StoredAdventureItem? item)
 {
  if(item is null||item.InstanceId<10||item.Generation!=1||item.Quantity!=1||item.RequiredLevel!=0||item.EquipmentSlot!=0)return false;
  return ConfiguredMedicineCatalog.ArchivedDefinitions().Any(d=>item.Genre==d.Source.Genre&&item.Detail==d.Source.Detail&&item.Particular==d.Source.Particular&&
   item.Name==d.Source.Name&&item.Weight==d.Source.Weight&&item.SourceCatalogSha256==d.Source.SourceSha256);
 }
 internal static MobileMedicineExecution Execution3(OnlineState s,uint id,MobileRootMedicineItem item)
 {
  var g=ConfiguredGrant(s,id)??throw new InvalidOperationException("configured_medicine_not_granted");
  return item.SourceInstanceId==g.Item.SourceInstanceId?g.Execution:ConfiguredMedicineCatalog.Legacy(MobileMedicineDefinitionRegistry.For(item.SourceInstanceId),g.PolicySha256);
 }
 internal static MobileMedicineExecution[] Definitions3(OnlineState s,uint id)
 {
  var g=ConfiguredGrant(s,id);string policy=g?.PolicySha256??ConfiguredMedicineCatalog.Active().Execution.AuthorizationSha256!;
  return MobileMedicineDefinitionRegistry.Active().Select(d=>ConfiguredMedicineCatalog.Legacy(d,policy)).Append(g?.Execution??ConfiguredMedicineCatalog.Active().Execution).ToArray();
 }
 private static void ValidateConfiguredGrant(OnlineState s,uint id,StoredMobileRootMedicine owner)
 {
  if(owner.ConfiguredV3 is not{} v)return;var g=v.Grant;var p=s.AdventurePlayers[id];var actor=s.Gameplay.Actors[id];var m=s.MobileMetricRecords[id];
  var d=ConfiguredMedicineCatalog.Archived(g.PolicySha256);var last=owner.ExecutionV2?.Uses.LastOrDefault()??owner.Uses.LastOrDefault();
  if(g.CharacterId!=id||g.Generation!=owner.Generation||g.Execution!=d.Execution||g.Name!=d.Source.Name||g.Weight!=d.Source.Weight||g.MaximumStack!=d.Source.MaximumStack||
   g.SourceGrade!=d.Source.SourceGrade||g.SourceCooldown!=d.Source.SourceCooldown||g.SourceEffect!=d.Source.SourceEffect||g.Item.DisplayTypeId!=d.ClientType||
   g.AcceptedMs<Math.Max(owner.Grant.AcceptedMs,last?.AcceptedMs??0)||g.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()||
   g.PlayerRevision<=Math.Max(owner.Grant.PlayerRevision,last?.PlayerRevision??0)||g.ActorRevision<=Math.Max(owner.Grant.ActorRevision,last?.ActorRevision??0)||
   g.MetricRevision<=Math.Max(owner.Grant.MetricRevision,last?.MetricRevision??0)||AllUses(owner).Any(u=>u.OperationId==g.OperationId)||owner.Grant.OperationId==g.OperationId)
   throw new InvalidDataException("configured_medicine_grant_archive_or_boundary");
  CheckRevisions(g.PlayerRevision,g.ActorRevision,g.MetricRevision,p.Revision,actor.Revision,m.Revision);
  int used=ConfiguredUsed(owner);if(used is<0 or>1)throw new InvalidDataException("configured_medicine_lifetime_quantity");
  var inv=p.Inventory;long instance=g.Item.SourceInstanceId;
  if(used==0)
  {
   if(!inv.Items.TryGetValue(instance,out var item)||!ConfiguredItemShape(item)||item.Genre!=d.Source.Genre||item.Detail!=d.Source.Detail||item.Particular!=d.Source.Particular||
    item.Name!=d.Source.Name||item.Weight!=d.Source.Weight||item.SourceCatalogSha256!=d.Source.SourceSha256||inv.BagSlots[(int)g.Item.Slot]!=instance||inv.BagSlots.Count(x=>x==instance)!=1||inv.Equipment.Values.Contains(instance))
    throw new InvalidDataException("configured_medicine_actual_instance");
  }
  else if(inv.Items.ContainsKey(instance)||inv.BagSlots.Contains(instance)||inv.Equipment.Values.Contains(instance))throw new InvalidDataException("configured_medicine_consumed_instance");
 }
 internal static ConfiguredMedicineGrantV3 StageConfiguredSupply(OnlineState next,uint id,int generation,string operation,string requestHash,long now,
  long expectedPlayerRevision,long expectedMedicineRevision,string session,int map,string? expectedDefinitionSha256)
 {
  var m=Require(next,id,generation,operation,requestHash,now,session,map);var o=m.RootMedicine??throw new InvalidOperationException("configured_medicine_legacy_supply_required");
  if(o.ConfiguredV3 is{} prior)
  {if(prior.Grant.OperationId==operation&&prior.Grant.RequestHash==requestHash)return prior.Grant;throw new InvalidOperationException("configured_medicine_lifetime_supply_used");}
  if(!ConfiguredMedicineCatalog.Enabled)throw new InvalidOperationException("configured_medicine_disabled");
  if(o.Grant.OperationId==operation||AllUses(o).Any(u=>u.OperationId==operation))throw new InvalidOperationException("configured_medicine_operation_conflict");
  RequireAvailable(next,id,m,now);var p=next.AdventurePlayers[id];var weapons=MobileTumoEquipmentPolicy.Find(next,id)!;
  if(!MobileRootWeaponExtensionPolicy.HasExtension(weapons)||p.Revision!=expectedPlayerRevision||o.Revision!=expectedMedicineRevision)throw new InvalidOperationException("configured_medicine_supply_precondition");
  if(now<MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(next,id))throw new InvalidOperationException("configured_medicine_clock_rollback");
  int slot=p.Inventory.BagSlots.IndexOf(0);if(slot<0)throw new InvalidOperationException("configured_medicine_bag_full");
  var d=ConfiguredMedicineCatalog.Active();
  ConfiguredMedicineSupplyProfile.RequireRequestedDefinition(d,expectedDefinitionSha256);
  if(!ConfiguredMedicineSupplyCapacity.HasCapacity(p.Inventory.FreeCells,p.Inventory.CurrentWeight,p.Inventory.MaximumWeight,d.Source.Weight))
   throw new InvalidOperationException("configured_medicine_weight_capacity");
  var r=NextRevisions(next,id,m);long instance=RootDynamicInventoryPolicy.Next(next,id);
  var wire=new MobileRootMedicineItem(instance,1,MobileRootMedicineV3Contract.Wire(id),MobileRootMedicineV3Contract.Wire(id),1,checked((uint)slot),1,d.ClientType);
  if(MobileRootWeaponExtensionPolicy.CompleteIdentifiers(MobileWeaponSupplyPolicy.AllIdentifiers(next),MobileRootWeaponExtensionPolicy.AllMedicineGrantIdentities(next)).Any(i=>i.Guid==wire.WireGuid||i.Serial==wire.SerialNumber))throw new InvalidOperationException("configured_medicine_wire_collision");
  var grant=new ConfiguredMedicineGrantV3(operation,requestHash,id,generation,session,map,now,o.Revision,o.Revision+1,r.Player,r.Actor,r.Metric,d.Execution.AuthorizationSha256!,wire,d.Execution,
   d.Source.Name,d.Source.Weight,d.Source.MaximumStack,d.Source.SourceGrade,d.Source.SourceCooldown,d.Source.SourceEffect);
  var v=new StoredConfiguredMedicineV3(o.Version,o.Revision,BoundaryV3(o),grant,[]);
  p.Inventory.Items.Add(instance,new(){InstanceId=instance,Generation=1,Genre=d.Source.Genre,Detail=d.Source.Detail,Particular=d.Source.Particular,Name=d.Source.Name,
   Quantity=1,Weight=d.Source.Weight,RequiredLevel=0,EquipmentSlot=0,SourceCatalogSha256=d.Source.SourceSha256});
  p.Inventory.BagSlots[slot]=instance;p.Inventory.NextInstanceId=checked(instance+1);
  Publish(next,id,m,o with{Version=3,Revision=grant.RevisionAfter,ConfiguredV3=v},r,m.Resources);return grant;
 }
 internal static MobileRootMedicineUseReceipt StageUseV3(OnlineState next,uint id,int generation,string operation,string requestHash,long now,
  long expectedRevision,MobileRootMedicineItem item,int hp,int maxHp,int mp,int maxMp,string session,int map,MobileMedicineExecution d)
 {
  var m=Require(next,id,generation,operation,requestHash,now,session,map);var o=m.RootMedicine??throw new InvalidOperationException("configured_medicine_owner");
  if(AllUses(o).FirstOrDefault(u=>u.OperationId==operation) is{} prior){if(prior.RequestHash!=requestHash)throw new InvalidOperationException("root_medicine_replay_conflict");return prior;}
  if(o.Version!=3||o.ConfiguredV3 is not{} v||o.Grant.OperationId==operation||v.Grant.OperationId==operation)throw new InvalidOperationException("configured_medicine_version_or_operation");
  RequireAvailable(next,id,m,now);
  if(now<MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(next,id)||o.Revision!=expectedRevision||Items(next,id).SingleOrDefault(x=>x.SourceInstanceId==item.SourceInstanceId)!=item||
   m.Resources.Hp!=hp||m.Resources.Mp!=mp||maxHp!=105||maxMp!=110||Execution3(next,id,item)!=d||!MobileRootMedicineV3Contract.Matches(d,item,id,v.Grant))throw new InvalidOperationException("configured_medicine_stale_or_execution");
  if(AllUses(o).Count()>=201)throw new InvalidOperationException("root_medicine_exhausted");var after=MobileRootMedicineV3Contract.Apply(d,hp,mp);var r=NextRevisions(next,id,m);
  var use=new MobileRootMedicineUseReceipt(MobileRootMedicineV3Contract.PolicyId,3,o.Revision,operation,requestHash,id,generation,session,map,now,o.Revision,o.Revision+1,item,
   item.Count==1?null:item with{Count=item.Count-1},hp,after.Hp,105,mp,after.Mp,110,r.Player,r.Actor,r.Metric){Execution=d};
  var inv=next.AdventurePlayers[id].Inventory;var actual=inv.Items[item.SourceInstanceId];actual.Quantity--;if(actual.Quantity==0){inv.Items.Remove(actual.InstanceId);inv.BagSlots[(int)item.Slot]=0;}
  Publish(next,id,m,o with{Revision=use.RevisionAfter,ConfiguredV3=v with{Uses=[..v.Uses,use]}},r,m.Resources with{Hp=after.Hp,Mp=after.Mp});return use;
 }
}
