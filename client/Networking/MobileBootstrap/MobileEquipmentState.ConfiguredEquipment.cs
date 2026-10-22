using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileEquipmentState
{
 private readonly ConfiguredWeaponViewV2? configuredView;
 private bool IsConfiguredItem(MobileEquipmentItem item)=>configuredView?.Items.Any(x=>x.Type==item.TypeId&&x.Guid==item.Guid&&x.Serial==item.SerialNumber)==true;
 private void ValidateConfiguredMembership(IEnumerable<MobileEquipmentItem> values){if(configuredView is not null&&values.Count(IsConfiguredItem)!=configuredView.Items.Count)throw new InvalidDataException("configured_membership_set");}
 private IEnumerable<uint> LegacyTypes(IEnumerable<MobileEquipmentItem> values)=>values.Where(i=>!IsConfiguredItem(i)).Select(i=>i.TypeId);
 public IEnumerable<uint> LegacyItemTypes=>LegacyTypes(items);
 // A delayed legacy state/reply cannot replace a newer actual v2 equipment view.
 public bool MatchesConfiguredWeaponState(MobileTumoWeaponState? weapon)
 {
  var equipped=items.SingleOrDefault(i=>i.Storage==0&&i.Slot==10);
  bool currentNew=equipped is not null&&IsConfiguredItem(equipped);
  if(weapon is null)return !currentNew;
  bool stateNew=ConfiguredWeaponDefinitions.FindType(weapon.Type) is not null;
  if(!currentNew&&!stateNew)return true;
  return currentNew&&stateNew&&weapon.Known&&weapon.Approved&&weapon.BagSlot==-1&&equipped!.Guid==weapon.WireGuid&&equipped.SerialNumber==weapon.Serial&&equipped.TypeId==weapon.Type;
 }
}
