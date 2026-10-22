using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using Equipment=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;
namespace Jianxia2.BusinessHost;
internal static class ConfiguredWeaponCombatPolicy
{
 internal static bool ValidMarker(StoredTumoWeaponOwner owner)=>owner.Version==4&&owner.ConfiguredCombatSha256 is null||owner.Version==5&&owner.ConfiguredCombatSha256==ConfiguredWeaponCombatContract.Sha256;
 internal static void ValidateMarker(OnlineState state,uint id)
 {
  var owner=state.MobileTumoWeapons![id];
  bool any=state.MobileTumoCasts?.GetValueOrDefault(id)?.Casts.Any(c=>c.ConfiguredAttack is not null)==true||owner.ConfiguredEquipmentV2?.Receipts.Any(r=>r.SourceBinding is not null)==true;
  if(owner.Version==5?(!ValidMarker(owner)||!any):owner.ConfiguredCombatSha256 is not null||any)
   throw new InvalidDataException("configured_combat_owner_marker");
 }
 private static ExplicitZeroAttackDomain Domain()=>ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(o=>o,_=>0),true);
 private static BladePhysicalAttackSnapshot Source(OnlineState state,uint id,ConfiguredWeaponReceiptV2 receipt,long inventoryRevision)
 {
  var item=receipt.Instance;var cat=ConfiguredWeaponSourceRegistry.Catalog(receipt);var fields=cat.Source(receipt.TemplateKey);
  var row=cat.FullSource.Require(fields.Genre,fields.Detail,fields.Particular);
  if(fields.Genre!=0||fields.Detail!=3||fields.RequiredLevel!=1||row.Cells[11]!="1"||row.Cells[12]!="100"||row.Cells[17]!="新手禁用")
   throw new NotSupportedException("configured_combat_full_row_qualification");
  var built=Equipment.RebuildOrdinaryWeapon(fields.Template,item.ItemSeed,item.CreationTime);
  if(item.CurrentDurability==0||item.CurrentDurability!=built.MaximumDurability||item.PhysicalPacked!=built.PhysicalPacked||item.MagicPacked!=built.MagicPacked||item.Series!=built.Series)
   throw new InvalidDataException("configured_combat_source_rebuild");
  int level=state.Gameplay.Actors[id].Level,route=state.AdventurePlayers[id].Route;
  var attributes=BladeRootCombatArithmetic.ProjectTestAttributes(level,route);
  var equipped=new GsFoundation.EquipmentAttackSource.EquippedWeapon(true,checked((int)item.SourceInstanceId),true,fields.Detail,item.CurrentDurability,1,item.PhysicalPacked,item.MagicPacked);
  var projected=PlayerZeroAttackSource.Project(new(5,route,attributes,equipped,item.Series),Domain());
  return new(2,inventoryRevision,item.Guid,item.Serial,item.SourceInstanceId,item.SourceGeneration,item.ItemSeed,item.CreationTime,fields.Detail,item.CurrentDurability,item.PhysicalPacked,item.MagicPacked,item.Series,level,route,attributes,projected.Physical,projected.Magic);
 }
 internal static ConfiguredBladeAttackSnapshotV2? Prepare(OnlineState state,uint id,MobileBladeActionDefinition definition,ConfiguredWeaponCombatApproval? approval)
 {
  if(!ConfiguredWeaponPolicy.IsEquipped(state,id))return null;
  MobileTumoEquipmentPolicy.ValidatePlayer(state,id);
  var owner=state.MobileTumoWeapons![id];var player=state.AdventurePlayers[id];int catalog=MobileBladeRootCombatPolicy.CatalogVersion(state);
  if(approval is null||approval.Character!=id||approval.Generation!=player.CharacterGeneration||approval.CapabilitySha256!=ConfiguredWeaponCombatContract.Sha256||
   !ConfiguredWeaponCombatContract.CompatibleCatalog(catalog)||!MobileBladeBladeBasicAttackContract.IsDefinitionShapeValid(definition)||definition.SourceSkillId!=3||definition.Level!=1||
   !MobileDachengPassiveContract.IsGrantValid(MobileDachengPassivePolicy.Snapshot(state,id))||player.Inventory.Equipment.Any(k=>k.Key!=2&&k.Value!=0))throw new InvalidOperationException("configured_combat_capability_domain");
  var receipt=owner.ConfiguredEquipmentV2!.Receipts.Single(r=>r.Instance.SourceInstanceId==player.Inventory.Equipment.GetValueOrDefault(2));
  if(receipt.TemplateKey!=approval.TemplateKey||receipt.Instance.SourceSha256!=approval.SourceSha256)throw new InvalidOperationException("configured_combat_template_not_authorized");
  var source=Source(state,id,receipt,owner.Revision);var cat=ConfiguredWeaponSourceRegistry.Catalog(receipt);var row=cat.Require(receipt.TemplateKey);
  return new(2,ConfiguredWeaponCombatContract.Sha256,approval.AdmissionSha256,id,player.CharacterGeneration,receipt.TemplateKey,cat.DefinitionHash(receipt.TemplateKey),cat.SourceSha256,row.RowSha256,receipt.OperationId,player.Revision,state.Gameplay.Actors[id].Revision,catalog,source);
 }
 internal static void Activate(OnlineState state,uint id,ConfiguredBladeAttackSnapshotV2? snapshot)
 {
  if(snapshot is null)return;
  var owner=state.MobileTumoWeapons![id];state.MobileTumoWeapons[id]=owner with{Version=5,ConfiguredCombatSha256=ConfiguredWeaponCombatContract.Sha256};
 }
 internal static void ValidateAccepted(OnlineState state,uint id,StoredMobileTumoCast cast)
 {
  if(cast.ConfiguredAttack is not{} s)return;
  var owner=state.MobileTumoWeapons![id];var player=state.AdventurePlayers[id];
  var receipt=owner.ConfiguredEquipmentV2?.Receipts.SingleOrDefault(r=>r.OperationId==s.GrantOperationId)??throw new InvalidDataException("configured_combat_grant_proof");
  var cat=ConfiguredWeaponSourceRegistry.Catalog(receipt);
  if(owner.Version!=5||!ValidMarker(owner)||s.Version!=2||s.CapabilitySha256!=ConfiguredWeaponCombatContract.Sha256||!MobileRootWeaponSupplyContract.Hash(s.AdmissionSha256)||
    s.Character!=id||s.Generation!=player.CharacterGeneration||s.TemplateKey!=receipt.TemplateKey||s.DefinitionSha256!=cat.DefinitionHash(s.TemplateKey)||s.SourceSha256!=cat.SourceSha256||s.RowSha256!=cat.Require(s.TemplateKey).RowSha256||
    !ConfiguredWeaponCombatContract.CompatibleCatalog(s.CatalogVersion)||cast.SourceSkillId!=3||cast.SkillLevel!=1||cast.PhysicalAttack is not null||cast.MagicAttack is not null||cast.OrdinaryAttack is not null||!MobileDachengPassiveContract.IsGrantValid(cast.DachengPassive)||cast.OrdinaryMissile is null||
    s.PlayerRevision<receipt.PlayerRevisionAfter||s.PlayerRevision>=player.Revision||s.ActorRevision<receipt.ActorRevision||s.ActorRevision>=state.Gameplay.Actors[id].Revision||s.Source.InventoryRevision<receipt.OwnerRevisionAfter||s.Source.InventoryRevision>owner.Revision||
    cast.WeaponGuid!=receipt.Instance.Guid||cast.WeaponSerial!=receipt.Instance.Serial||s.Source!=Source(state,id,receipt,s.Source.InventoryRevision))throw new InvalidDataException("configured_combat_snapshot_identity");
 }
 internal static void RequireCurrent(OnlineState state,uint id,StoredMobileTumoCast cast)
 {
  if(cast.ConfiguredAttack is not{} s)return;ValidateAccepted(state,id,cast);
  var player=state.AdventurePlayers[id];var owner=state.MobileTumoWeapons![id];
  if(player.Inventory.Equipment.GetValueOrDefault(2)!=s.Source.SourceInstanceId||owner.Revision!=s.Source.InventoryRevision||state.Gameplay.Actors[id].Revision!=s.ActorRevision+1)
   throw new InvalidOperationException("configured_combat_pending_source_changed");
 }
}
