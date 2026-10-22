using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
 public bool EnableConfiguredWeaponCombat{get;init;}
 private bool _configuredCombatAccepted;
 private ConfiguredWeaponSourceOfferV3? _configuredSourceOffer;
 private sealed record ConfiguredCombatDecision(bool Accepted,ConfiguredWeaponSourceOfferV3? Sources);
 private void CommitConfiguredCombatAuthentication(ConfiguredCombatDecision d){_configuredCombatAccepted=d.Accepted;_configuredSourceOffer=d.Sources;}
 private void ClearConfiguredCombatAuthentication(){_configuredCombatAccepted=false;_configuredSourceOffer=null;}
 private Versioned PrepareConfiguredCombatAuthentication(ushort op,Versioned value)
 {
  string? hash=EnableConfiguredWeaponCombat&&BladeRootMode?ConfiguredWeaponCombatContract.Sha256:null;
  if(op is Op.AuthLogin or Op.AuthRegister&&value is AuthRequest a)return a with{ConfiguredCombatSha256=hash};
  if(op==Op.AuthResume&&value is ResumeRequest r)return r with{ConfiguredCombatSha256=hash};
  return value;
 }
 private ConfiguredCombatDecision PreflightConfiguredCombatAuthentication(AuthResult reply)
 {
  if(!ConfiguredWeaponCombatContract.TryEvaluate(reply.ConfiguredCombatSha256,reply.ConfiguredEquipmentSha256,reply.PlayerRootCatalogVersion,EnableConfiguredWeaponCombat&&BladeRootMode,out var decision)||
   EnableConfiguredWeaponCombat&&BladeRootMode&&decision is null)throw new InvalidDataException("configured_combat_auth_reply");
  if(decision is null&&reply.ConfiguredSourceOffer is not null)throw new InvalidDataException("configured_source_offer_unnegotiated");
  return new(decision is not null,decision is null?null:ConfiguredWeaponSourceOffers.Validate(reply.ConfiguredSourceOffer));
 }
 private bool ConfiguredCombatMatches(MobileBladeActionDefinition definition,MobileTumoWeaponState weapon)=>
  _configuredCombatAccepted&&_configuredEquipmentAccepted&&_configuredEquipmentView is{} view&&
  MobileBladeBladeBasicAttackContract.IsDefinitionShapeValid(definition)&&weapon is{Known:true,Approved:true,BagSlot:-1}&&
  view.Items.Any(i=>i.Type==weapon.Type&&i.Guid==weapon.WireGuid&&i.Serial==weapon.Serial&&i.Instance==weapon.SourceInstanceId&&i.Generation==weapon.SourceGeneration);
 private bool ConfiguredCombatType(uint type)=>_configuredCombatAccepted&&_configuredEquipmentView?.Items.Any(i=>i.Type==type)==true;
}
