namespace Jianxia2.Shared;
// Pure negotiation. Caller commits this decision only after all authentication checks succeed.
public static class ConfiguredWeaponAuthentication
{
 public static bool TryEvaluate(string? requested,bool rootMode,out string? accepted)
 {
  accepted=null;if(requested is null)return true;
  if(!rootMode||requested!=ConfiguredEquipmentManifest.Sha256)return false;
  accepted=ConfiguredEquipmentManifest.Sha256;return true;
 }
}
