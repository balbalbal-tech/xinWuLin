using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public static class CombatTestFillEmptyGate
{
 public static bool TryIntent(CombatTestState? state,out CombatTestActionRequest request)
 {
  request=new();if(!CombatTestItemGate.ValidInventory(state)||state!.Hp<=0)return false;
  // Match the ordinary equip gate before offering the NEW bulk action. A
  // server flag cannot override contradictory genre/level facts in this snapshot.
  // The Host still chooses and validates every candidate at execution time.
  var ids=CombatTestFillEmpty.Select(state.Items.Where(i=>i.EquipmentSlot>0).Select(i=>i.EquipmentSlot),state.Items.Select(i=>(i.InstanceId,i.BagCell,i.AllowedEquipmentSlot,
      i.CanEquip&&i.Genre==0&&i.EquipmentSlot==0&&state.Level>=i.RequiredLevel)));
  if(ids.Count==0)return false;request=new(){Action=CombatTestFillEmpty.Action};return true;
 }
}
