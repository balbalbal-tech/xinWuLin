using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
 private sealed partial class Peer { internal string? ConfiguredEquipmentSha256; }
 private ConfiguredWeaponViewV2? ConfiguredEquipmentSelectionView(Peer p)=>p.ConfiguredEquipmentSha256==ConfiguredEquipmentManifest.Sha256&&p.Character is uint id&&_store.State.MobileTumoWeapons?.GetValueOrDefault(id)?.ConfiguredEquipmentV2 is not null?ConfiguredWeaponProjection.View(_store.State,id):null;
 private bool ConfiguredEquipmentSelectionCompatible(Peer incoming,uint character)
 {
  bool v2=_store.State.MobileTumoWeapons?.GetValueOrDefault(character)?.ConfiguredEquipmentV2 is not null;
  bool accepted=incoming.ConfiguredEquipmentSha256==ConfiguredEquipmentManifest.Sha256;
  bool HasV3(uint id)=>_store.State.MobileTumoWeapons?.GetValueOrDefault(id)?.ConfiguredEquipmentV2?.Receipts.Any(r=>r.SourceBinding is not null)==true;
  bool acceptedV3=incoming.ConfiguredCombatSha256==ConfiguredWeaponCombatContract.Sha256;
  if(HasV3(character)&&(!acceptedV3||_peers.Values.Any(p=>!ReferenceEquals(p,incoming)&&p.Character is not null&&p.ConfiguredCombatSha256!=ConfiguredWeaponCombatContract.Sha256)))return false;
  if(!acceptedV3&&_peers.Values.Any(p=>!ReferenceEquals(p,incoming)&&p.Character is uint selected&&HasV3(selected)))return false;
  if(v2&&(!accepted||_peers.Values.Any(p=>!ReferenceEquals(p,incoming)&&p.Character is not null&&p.ConfiguredEquipmentSha256!=ConfiguredEquipmentManifest.Sha256)))return false;
  return accepted||!_peers.Values.Any(p=>!ReferenceEquals(p,incoming)&&p.Character is uint selected&&_store.State.MobileTumoWeapons?.GetValueOrDefault(selected)?.ConfiguredEquipmentV2 is not null);
 }
}
