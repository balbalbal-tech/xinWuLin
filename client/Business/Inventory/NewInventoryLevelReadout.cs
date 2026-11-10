using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.Inventory;
// Informational comparison captured when details open. Never an item permission.
public static class NewInventoryLevelReadout
{
 public static string Describe(NewInventoryClientOwner? owner,NewConfiguredCharacterReadSnapshot? character,string? key)
 {
  if(owner is null||owner.Transport is null||owner.LocalGeneration<=0||owner.ReceiveGeneration<=0||!NewConfiguredInventoryRead.OwnerShape(owner.Source)||character is null||!character.Valid)return "";
  var who=character.Owner;
  if(!ReferenceEquals(owner.Transport,who.Transport)||owner.LocalGeneration!=who.LocalGeneration||owner.ReceiveGeneration!=who.ReceiveGeneration||owner.Source.CharacterId!=who.CharacterId||owner.Source.ConnectionGeneration!=who.ServerGeneration||owner.Source.MapId!=who.MapId||owner.Source.MapEpoch!=who.MapEpoch)return "";
  var requirement=NewInventoryOriginalRequirementsProjection.Resolve(key);if(requirement is null)return "";
  string relation=requirement.Level==0?"原版等级字段未设，不作等级门槛判断":character.Level>=requirement.Level?"数值不低于原型等级字段":"数值低于原型等级字段";
  return $"打开详情时角色已确认等级：{character.Level}；{relation}。角色与库存来自分别确认的快照，不保证同一存档版本或实时值；这不是使用或装备资格。";
 }
}
