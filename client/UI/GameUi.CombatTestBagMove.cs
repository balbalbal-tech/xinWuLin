using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
 public event Action<CombatTestState,long,int,int,int>? CombatTestBagMoveRequested;
 private void BindCombatTestBagMove(SourcePrefabView panel,Control slot,int cell,long epoch)
 {
  bool Current()=>CombatItemUiCurrent(panel,epoch)&&!_combatItemsBusy&&panel.IsVisibleInTree()&&
   !(_sourceItemTip is{} tip&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion());
  bool Intent(Variant data,out CombatTestActionRequest request)
  {
   request=new();if(!Current()||data.VariantType!=Variant.Type.Dictionary)return false;
   var d=data.AsGodotDictionary();
   if(d.Count!=5||new[]{"panel","epoch","id","generation","cell"}.Any(k=>!d.ContainsKey(k)||d[k].VariantType!=Variant.Type.Int)||
    d["panel"].AsInt64()!=(long)panel.GetInstanceId()||d["epoch"].AsInt64()!=epoch)return false;
   long generation=d["generation"].AsInt64(),source=d["cell"].AsInt64();
   if(generation is <1 or >int.MaxValue||source is <0 or >=64)return false;
   return CombatTestBagMoveGate.TryIntent(_combatItemsState,d["id"].AsInt64(),(int)generation,(int)source,cell,out request);
  }
  // Use the authored cells and their existing controls. Empty cells receive drops,
  // but no extra button, capacity, item, keyboard action or equipment slot is created.
  slot.MouseFilter=MouseFilterEnum.Pass;
  if(_combatItemsState?.Items.All(i=>i.BagCell!=cell)==true&&slot.GetChildren().OfType<Button>().FirstOrDefault(b=>b.Size.X>0&&b.Size.Y>0) is{} empty)
  {empty.Disabled=false;empty.MouseFilter=MouseFilterEnum.Stop;empty.FocusMode=FocusModeEnum.None;empty.TooltipText="拖放装备到此空格；容量仍为64格。";}
  foreach(var control in Tree(slot).OfType<Control>().Prepend(slot).Distinct())
  {
   control.SetDragForwarding(Callable.From<Vector2,Variant>(_=>
   {
    if(!Current()||_combatItemsState?.Items.SingleOrDefault(i=>i.BagCell==cell&&i.EquipmentSlot==0) is not{} item||item.Genre!=0)return default;
    control.SetDragPreview(new Label{Text=CombatTestEquipmentAppearance.DisplayName(item),MouseFilter=MouseFilterEnum.Ignore});
    return new Godot.Collections.Dictionary{{"panel",(long)panel.GetInstanceId()},{"epoch",epoch},{"id",item.InstanceId},{"generation",item.Generation},{"cell",cell}};
   }),Callable.From<Vector2,Variant,bool>((position,data)=>Intent(data,out _)||EquipmentBagDrop(panel,cell,epoch,data,false)),Callable.From<Vector2,Variant>((_,data)=>
   {
    if(EquipmentBagDrop(panel,cell,epoch,data,true))return;
    if(!Intent(data,out var request)||_combatItemsState is not{} current||request.BagMove is not{} move)return;
    SetCombatTestItemsBusy(true);CombatTestBagMoveRequested?.Invoke(current,request.ItemInstanceId,request.ItemGeneration,move.SourceCell,move.TargetCell);
   }));
  }
 }
}
