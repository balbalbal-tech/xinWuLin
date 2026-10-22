using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
 private bool TryDecodeConfiguredEquipmentSelection(Packet packet,out ActionResult result,out bool stale)
 {
  stale=false;if(!ConfiguredWeaponSelectionResult.TryDecode(packet,out result,_configuredCombatAccepted))return false;
  stale=!_configuredEquipmentAccepted||Phase!=MobileBootstrapPhase.Selecting||!_pending.TryGetValue(result.RequestId,out var op)||op!=Op.CharacterSelect;
  if(!stale){ConfiguredWeaponViewValidation.Validate(result.ConfiguredEquipment!,_selectingCharacter,_configuredCombatAccepted);ConfiguredWeaponSourceOffers.ValidateView(_configuredSourceOffer,result.ConfiguredEquipment!);}
  return true;
 }
 private bool _configuredEquipmentAccepted;
 private ConfiguredWeaponViewV2? _configuredEquipmentView;
 private void AcceptConfiguredEquipmentSelection(ConfiguredWeaponViewV2? view)
 {
  if(view is not null){if(!_configuredEquipmentAccepted)throw new InvalidDataException("configured_view_capability");ConfiguredWeaponViewValidation.Validate(view,_selectingCharacter,_configuredCombatAccepted);ConfiguredWeaponSourceOffers.ValidateView(_configuredSourceOffer,view);}
  _configuredEquipmentView=view is null?null:view with{Items=Array.AsReadOnly(view.Items.ToArray())};
 }
 private Versioned PrepareConfiguredEquipmentAuthentication(ushort op,Versioned value)
 {
  if(op is Op.AuthLogin or Op.AuthRegister&&value is AuthRequest a)
  {
   if(!ConfiguredWeaponAuthentication.TryEvaluate(a.ConfiguredEquipmentSha256,BladeRootMode,out _))throw new InvalidOperationException("configured_equipment_auth_request");
   return a with{ConfiguredEquipmentSha256=BladeRootMode?ConfiguredEquipmentManifest.Sha256:null};
  }
  if(op==Op.AuthResume&&value is ResumeRequest r)
  {
   if(!ConfiguredWeaponAuthentication.TryEvaluate(r.ConfiguredEquipmentSha256,BladeRootMode,out _))throw new InvalidOperationException("configured_equipment_auth_request");
   return r with{ConfiguredEquipmentSha256=BladeRootMode?ConfiguredEquipmentManifest.Sha256:null};
  }
  return value;
 }
 private void CommitConfiguredEquipmentAuthentication(bool decision)=>_configuredEquipmentAccepted=decision;
 private bool PreflightConfiguredEquipmentAuthentication(AuthResult reply)
 {
  if(!ConfiguredWeaponAuthentication.TryEvaluate(reply.ConfiguredEquipmentSha256,BladeRootMode,out var accepted))throw new InvalidDataException("configured_equipment_auth_reply");
  return accepted is not null;
 }
}
