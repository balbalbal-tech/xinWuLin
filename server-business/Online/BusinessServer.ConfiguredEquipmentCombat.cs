using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
 private readonly ConfiguredWeaponCombatAdmission? _configuredCombatAdmission;
 private sealed partial class Peer{internal string? ConfiguredCombatSha256;}
 private ConfiguredWeaponCombatApproval? ConfiguredCombatApproval(Peer peer,uint id)
 {
  if(_configuredCombatAdmission is not{} admission||peer.ConfiguredCombatSha256!=ConfiguredWeaponCombatContract.Sha256||peer.ConfiguredEquipmentSha256!=ConfiguredEquipmentManifest.Sha256||peer.Character!=id||peer.Account is not{} account||
    !_store.State.Characters.TryGetValue(id,out var character)||character.Account!=account||!ConfiguredWeaponCombatContract.CompatibleCatalog(MobileBladeRootCombatPolicy.CatalogVersion(_store.State))||!ConfiguredWeaponPolicy.IsEquipped(_store.State,id))return null;
  var player=_store.State.AdventurePlayers[id];var owner=_store.State.MobileTumoWeapons![id];
  var receipt=owner.ConfiguredEquipmentV2!.Receipts.Single(r=>r.Instance.SourceInstanceId==player.Inventory.Equipment.GetValueOrDefault(2));
  return ConfiguredWeaponCombatApproval.Authorize(id,player.CharacterGeneration,account,admission.Accounts,admission.Characters,admission.Sha256,receipt.TemplateKey,admission.Templates,receipt.Instance.SourceSha256,admission.Sources);
 }
 private bool ConfiguredCombatReady(MobileSelection scope)
 {
  var peer=_peers.Values.SingleOrDefault(p=>ReferenceEquals(p.MobileWorld,scope)&&p.Character==scope.Character);
  if(peer is null)return false;
  try{return ConfiguredWeaponCombatPolicy.Prepare(_store.State,scope.Character,OrdinaryRootDefinitions.ForBlade(_store.State),ConfiguredCombatApproval(peer,scope.Character)) is not null;}
  catch(InvalidOperationException){return false;}catch(InvalidDataException){return false;}catch(NotSupportedException){return false;}
 }
}
