using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
// NEW client identity and explicitly reused original Unity resource; not an original Unity item ID.
internal static class ConfiguredWeaponAppearance
{
 internal static CombatTestWeaponAppearance? FindByUnity(uint type)
 {
  var d=ConfiguredWeaponDefinitions.FindType(type);if(d is null)return null;
  var alias=CombatTestEquipmentAppearance.FindByUnity(d.VisualAlias)??throw new InvalidDataException("configured_visual_alias_missing");
  return alias with{Genre=d.Genre,Detail=d.Detail,Particular=d.Particular,Name=d.Name,UnityItem=d.Type};
 }
 internal static bool Registered(CombatTestWeaponAppearance value)=>value is not null&&FindByUnity(value.UnityItem)==value;
 internal static CombatTestWeaponAppearance? FindSource(int genre,int detail,int particular)=>ConfiguredWeaponDefinitions.FindSource(genre,detail,particular) is{} d?FindByUnity(d.Type):null;
}
