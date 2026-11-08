using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public static class CombatTestBagMoveGate
{
 public static bool TryIntent(CombatTestState? state,long instance,int generation,int source,int target,out CombatTestActionRequest request)
 {
  request=new();if(!CombatTestItemGate.ValidInventory(state)||state!.Hp<=0||!CombatTestBagMove.Cells(source,target))return false;
  var item=state.Items.SingleOrDefault(i=>i.InstanceId==instance&&i.Generation==generation&&i.BagCell==source&&i.EquipmentSlot==0);
  if(item is null||item.Genre!=0)return false;
  var other=state.Items.SingleOrDefault(i=>i.BagCell==target&&i.EquipmentSlot==0);
  if(other is not null&&other.Genre is not(0 or 1))return false;
  request=new(){Action=CombatTestBagMove.Action,ItemInstanceId=instance,ItemGeneration=generation,BagMove=new(source,target,other?.InstanceId??0,other?.Generation??0)};return true;
 }
}
