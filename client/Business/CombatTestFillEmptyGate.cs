using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public static class CombatTestFillEmptyGate
{
 public static bool TryIntent(CombatTestState? state,out CombatTestActionRequest request)
 {
  request=new();if(!CombatTestItemGate.ValidInventory(state)||state!.Hp<=0)return false;
  var ids=CombatTestFillEmpty.Select(state.Items.Where(i=>i.EquipmentSlot>0).Select(i=>i.EquipmentSlot),state.Items.Select(i=>(i.InstanceId,i.BagCell,i.AllowedEquipmentSlot,i.CanEquip)));
  if(ids.Count==0)return false;request=new(){Action=CombatTestFillEmpty.Action};return true;
 }
}
