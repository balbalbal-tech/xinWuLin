using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
using Source=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;
namespace Jianxia2.BusinessHost;
internal static class ConfiguredWeaponPolicy
{
 internal static bool SupportedOwner(StoredTumoWeaponOwner o)=>o.ConfiguredEquipmentV2 is null?o.Version==MobileFuhuWeaponCatalog.StorageVersion&&o.ConfiguredCombatSha256 is null:ConfiguredWeaponCombatPolicy.ValidMarker(o);
 internal const uint FirstWire=0x90000001u,LastWire=0x9fffffffu;
 internal const string GrantPolicy="NEW-explicit-server-configured-equipment-v2";
 internal static void ValidateWorld(OnlineState s)
 {
  var owners=(s.MobileTumoWeapons?.Values??Enumerable.Empty<StoredTumoWeaponOwner>()).Where(o=>o.ConfiguredEquipmentV2 is not null||o.Version is 4 or 5).ToArray();
  if(owners.Length==0){if(s.ConfiguredWeaponNextWireV2 is not null)throw new InvalidDataException("configured_orphan_counter");return;}
  if(s.ConfiguredWeaponNextWireV2 is not uint counter||counter<=FirstWire||counter>LastWire)throw new InvalidDataException("configured_global_counter");
  var wires=new HashSet<uint>();uint maximum=0;
  foreach(var owner in owners)
  {
   if(!ConfiguredWeaponCombatPolicy.ValidMarker(owner)||owner.ConfiguredEquipmentV2 is not{Version:2,Receipts.Count:>0 and<=64} ledger)throw new InvalidDataException("configured_owner_marker");
   foreach(var receipt in ledger.Receipts)
   {
    if(receipt?.Instance is not{} item||item.Guid<FirstWire||item.Guid>=counter||item.Serial!=item.Guid||!wires.Add(item.Guid))throw new InvalidDataException("configured_global_wire");
    maximum=Math.Max(maximum,item.Guid);
   }
  }
  if(counter!=maximum+1)throw new InvalidDataException("configured_counter_highwater");
 }
 internal static IEnumerable<StoredTumoWeaponInstance> Instances(StoredTumoWeaponOwner owner)=>owner.ConfiguredEquipmentV2?.Receipts.Select(x=>x.Instance)??[];

 internal static long[] UnionInstances(StoredTumoWeaponOwner owner,IEnumerable<long> legacy)=>legacy.Concat(Instances(owner).Select(i=>i.SourceInstanceId)).ToArray();
 internal static bool IsEquipped(OnlineState s,uint id)
 {
  if(s.MobileTumoWeapons?.GetValueOrDefault(id) is not{} o||!s.AdventurePlayers.TryGetValue(id,out var p))return false;
  long current=p.Inventory.Equipment.GetValueOrDefault(2);return current>0&&Instances(o).Any(i=>i.SourceInstanceId==current);
 }
 internal static void RequireLegacyCombat(OnlineState s,uint id)
 {if(IsEquipped(s,id))throw new InvalidOperationException("configured_equipment_combat_unsupported");}
 internal static void Validate(OnlineState s,uint id)
 {
  var o=s.MobileTumoWeapons![id];if(o.ConfiguredEquipmentV2 is not{} ledger)return;
  var p=s.AdventurePlayers[id];var inventory=p.Inventory;
  if(!ConfiguredWeaponCombatPolicy.ValidMarker(o)||ledger.Version!=2||ledger.Receipts is not{Count:>0 and<=64}||ledger.Receipts.Any(r=>r is null||r.Instance is null)||ledger.NextInstanceId is<11 or>int.MaxValue||
     s.ConfiguredWeaponNextWireV2 is not uint wireNext||wireNext<=FirstWire||wireNext>LastWire||
     ledger.Receipts.Select(r=>r.OperationId).Distinct().Count()!=ledger.Receipts.Count||
     ledger.Receipts.Select(r=>r.Instance.SourceInstanceId).Distinct().Count()!=ledger.Receipts.Count)
   throw new InvalidDataException("configured_ledger_shape");
  ConfiguredWeaponCombatPolicy.ValidateMarker(s,id);
  long priorOwner=0,priorPlayer=0,priorTime=0;long previousInstance=9;
  foreach(var r in ledger.Receipts)
  {
   var cat=ConfiguredWeaponSourceRegistry.Catalog(r);var d=cat.Require(r.TemplateKey);var fields=cat.Source(r.TemplateKey);var item=r.Instance;
   if(r.GrantPolicy!=GrantPolicy||!MobileRootWeaponSupplyContract.Hash(r.OperationId)||!MobileRootWeaponSupplyContract.Hash(r.RequestHash)||
      r.Character!=id||r.Generation!=p.CharacterGeneration||r.DefinitionSha256!=cat.DefinitionHash(r.TemplateKey)||r.ClaimLimit is<1 or>16||
      r.AcceptedMs<p.CreatedUtc.ToUnixTimeMilliseconds()||r.AcceptedMs<priorTime||r.OwnerRevisionBefore<1||r.OwnerRevisionBefore<priorOwner||r.OwnerRevisionAfter!=r.OwnerRevisionBefore+1||r.OwnerRevisionAfter>o.Revision||
      r.PlayerRevisionBefore<1||r.PlayerRevisionBefore<priorPlayer||r.PlayerRevisionAfter!=r.PlayerRevisionBefore+1||r.PlayerRevisionAfter>p.Revision||r.ActorRevision<1||r.ActorRevision>s.Gameplay.Actors[id].Revision||r.InitialBagSlot is<0 or>=64||
      item.Type!=d.ClientType||item.SourceInstanceId<=previousInstance||item.SourceGeneration!=1||item.Guid<FirstWire||item.Guid>=wireNext||item.Serial!=item.Guid||
      item.CreationTime!=MobileWeaponInstancePolicy.TimeSeconds(r.AcceptedMs)||item.SourceSha256!=cat.SourceSha256||item.RebuildSha256!=MobileWeaponInstancePolicy.RebuildSha256||
      item.Grant is not{} g||g.Kind!=GrantPolicy||g.AcceptedMs!=r.AcceptedMs||g.PlayerRevision!=r.PlayerRevisionBefore||g.ActorRevision!=r.ActorRevision)
    throw new InvalidDataException("configured_receipt_identity");
   var built=Source.RebuildOrdinaryWeapon(fields.Template,item.ItemSeed,item.CreationTime);
   if(item.MaximumDurability!=built.MaximumDurability||item.CurrentDurability!=built.MaximumDurability||item.PhysicalPacked!=built.PhysicalPacked||item.MagicPacked!=built.MagicPacked||item.Series!=built.Series||
      !inventory.Items.TryGetValue(item.SourceInstanceId,out var original)||original.InstanceId!=item.SourceInstanceId||original.Generation!=1||original.Genre!=fields.Genre||original.Detail!=fields.Detail||original.Particular!=fields.Particular||
      original.Name!=fields.Name||original.Weight!=fields.Weight||original.RequiredLevel!=fields.RequiredLevel||original.Quantity!=1||original.EquipmentSlot!=2||original.SourceCatalogSha256!=cat.SourceSha256)
    throw new InvalidDataException("configured_actual_source_instance");
   if(ledger.Receipts.Count(x=>x.TemplateKey==r.TemplateKey)>r.ClaimLimit)throw new InvalidDataException("configured_claim_quota");
   priorOwner=r.OwnerRevisionAfter;priorPlayer=r.PlayerRevisionAfter;priorTime=r.AcceptedMs;previousInstance=item.SourceInstanceId;
  }
  if(ledger.NextInstanceId!=previousInstance+1)throw new InvalidDataException("configured_next_instance");
  RootDynamicInventoryPolicy.Validate(s,id);
 }
 internal static ConfiguredWeaponReceiptV2 StageGrant(OnlineState next,ConfiguredWeaponGrantApproval approval,string operation,string requestHash,long now)
 {
  uint id=approval.Character;MobileTumoEquipmentPolicy.ValidatePlayer(next,id);
  var o=next.MobileTumoWeapons![id];var p=next.AdventurePlayers[id];
  if(!SupportedOwner(o)||o.Generation!=approval.Generation||p.CharacterGeneration!=approval.Generation||
     !MobileRootWeaponSupplyContract.Hash(operation)||!MobileRootWeaponSupplyContract.Hash(requestHash))throw new InvalidOperationException("configured_grant_owner");
  var receipts=o.ConfiguredEquipmentV2?.Receipts??[];
  if(receipts.FirstOrDefault(r=>r.OperationId==operation) is{} old)
  {if(old.RequestHash!=requestHash||old.TemplateKey!=approval.TemplateKey||old.ClaimLimit!=approval.ClaimLimit||old.SourceBinding!=approval.SourceBinding)throw new InvalidOperationException("configured_grant_replay_conflict");return old;}
  if(receipts.Count>=64||receipts.Count(r=>r.TemplateKey==approval.TemplateKey)>=approval.ClaimLimit||now<Math.Max(MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(next,id),receipts.Count==0?0:receipts.Max(r=>r.AcceptedMs)))throw new InvalidOperationException("configured_grant_quota_or_clock");
  int slot=p.Inventory.BagSlots.IndexOf(0);if(slot<0)throw new InvalidOperationException("configured_grant_bag_full");
  ConfiguredWeaponSourceRegistry.Shipping.RequireGrant(approval.SourceBinding,approval.TemplateKey);
  var cat=ConfiguredWeaponSourceRegistry.Shipping.Resolve(approval.SourceBinding,approval.TemplateKey);var d=cat.Require(approval.TemplateKey);var fields=cat.Source(approval.TemplateKey);
  var all=MobileRootWeaponExtensionPolicy.CompleteIdentifiers(MobileWeaponSupplyPolicy.AllIdentifiers(next),MobileRootWeaponExtensionPolicy.AllMedicineGrantIdentities(next));
  var used=all.SelectMany(x=>new[]{x.Guid,x.Serial}).ToHashSet();uint wire=next.ConfiguredWeaponNextWireV2??FirstWire;
  while(wire<LastWire&&used.Contains(wire))wire=checked(wire+1);
  if(wire<FirstWire||wire>=LastWire)throw new InvalidOperationException("configured_wire_exhausted");
  long instance=RootDynamicInventoryPolicy.Next(next,id); if(instance>int.MaxValue-1||p.Inventory.Items.ContainsKey(instance))throw new InvalidDataException("configured_instance_collision");
  var inputs=MobileWeaponInstancePolicy.NewInputs(now);var built=Source.RebuildOrdinaryWeapon(fields.Template,inputs.Seed,inputs.CreationTime);
  var item=new StoredTumoWeaponInstance{Type=d.ClientType,Guid=wire,Serial=wire,SourceInstanceId=instance,SourceGeneration=1,ItemSeed=inputs.Seed,CreationTime=inputs.CreationTime,
   MaximumDurability=built.MaximumDurability,CurrentDurability=built.MaximumDurability,PhysicalPacked=built.PhysicalPacked,MagicPacked=built.MagicPacked,Series=built.Series,
   SourceSha256=cat.SourceSha256,RebuildSha256=MobileWeaponInstancePolicy.RebuildSha256,Grant=new(){Kind=GrantPolicy,AcceptedMs=now,PlayerRevision=p.Revision,ActorRevision=next.Gameplay.Actors[id].Revision}};
  var receipt=new ConfiguredWeaponReceiptV2(operation,requestHash,GrantPolicy,id,approval.Generation,now,o.Revision,checked(o.Revision+1),p.Revision,checked(p.Revision+1),next.Gameplay.Actors[id].Revision,approval.TemplateKey,cat.DefinitionHash(approval.TemplateKey),approval.ClaimLimit,slot,item){SourceBinding=approval.SourceBinding};
  next.ConfiguredWeaponNextWireV2=checked(wire+1);
  next.MobileTumoWeapons[id]=o with{Version=o.Version==5||approval.SourceBinding is not null?5:4,ConfiguredCombatSha256=o.Version==5||approval.SourceBinding is not null?ConfiguredWeaponCombatContract.Sha256:null,Revision=receipt.OwnerRevisionAfter,ConfiguredEquipmentV2=new(2,instance+1,Array.AsReadOnly(receipts.Append(receipt).ToArray()))};
  p.Inventory.Items.Add(instance,new(){InstanceId=instance,Generation=1,Genre=fields.Genre,Detail=fields.Detail,Particular=fields.Particular,Name=fields.Name,Quantity=1,Weight=fields.Weight,RequiredLevel=fields.RequiredLevel,EquipmentSlot=2,SourceCatalogSha256=cat.SourceSha256});
  p.Inventory.BagSlots[slot]=instance;p.Inventory.NextInstanceId=instance+1;p.Revision=receipt.PlayerRevisionAfter;
  MobileTumoEquipmentPolicy.ValidatePlayer(next,id);return receipt;
 }
}
