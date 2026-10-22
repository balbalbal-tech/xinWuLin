using Jianxia2.Shared;
using Source=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;
namespace Jianxia2.BusinessHost;
internal static class ConfiguredWeaponProjection
{
 internal static ConfiguredWeaponViewV2 View(OnlineState s,uint id)
 {
  MobileTumoEquipmentPolicy.ValidatePlayer(s,id);var o=s.MobileTumoWeapons![id];var inv=s.AdventurePlayers[id].Inventory;
  var values=(o.ConfiguredEquipmentV2?.Receipts??[]).Select(r=>
  {
   var cat=ConfiguredWeaponSourceRegistry.Catalog(r);var d=cat.Require(r.TemplateKey);var fields=cat.Source(r.TemplateKey);var item=r.Instance;
   int slot=inv.Equipment.GetValueOrDefault(2)==item.SourceInstanceId?-1:inv.BagSlots.IndexOf(item.SourceInstanceId);
   if(slot<0&&inv.Equipment.GetValueOrDefault(2)!=item.SourceInstanceId)throw new InvalidDataException("configured_projection_location");
   return new ConfiguredWeaponItemV2(r.TemplateKey,r.DefinitionSha256,item.Type,item.Guid,item.Serial,item.SourceInstanceId,item.SourceGeneration,slot,fields.Name,
    fields.Detail,fields.Particular,fields.Weight,fields.RequiredLevel,item.CurrentDurability,item.PhysicalPacked,item.MagicPacked,item.Series,d.VisualAlias,false){SourceBinding=r.SourceBinding};
  }).ToArray();
  bool v3=values.Any(v=>v.SourceBinding is not null);
  return new(v3?3:2,v3?ConfiguredWeaponCombatContract.Sha256:ConfiguredEquipmentManifest.Sha256,id,o.Generation,o.Revision,Array.AsReadOnly(values));
 }
 // Derived base weapon contribution only; never dispatches a skill or writes HP.
 internal static (int PhysicalPacked,int MagicPacked) EquippedBaseContribution(OnlineState s,uint id)
 {
  var view=View(s,id);var item=view.Items.SingleOrDefault(i=>i.BagSlot==-1);
  if(item is null)return(0,0);
  var contribution=Source.ProjectWeaponContribution(new(true,checked((int)item.Instance),true,item.Detail,checked((ushort)item.Durability),1,item.PhysicalPacked,item.MagicPacked),default);
  return(Source.PackPair(contribution.Physical),Source.PackPair(contribution.Magic));
 }
}
internal sealed partial class BusinessStore
{
 internal ConfiguredWeaponReceiptV2 CommitConfiguredWeaponGrant(ConfiguredWeaponGrantApproval approval,string operation,string hash,long now,Action validateOwner)=>
  CommitMobileTumoEquipment(approval.Character,approval.Generation,next=>ConfiguredWeaponPolicy.StageGrant(next,approval,operation,hash,now),validateOwner);
}
