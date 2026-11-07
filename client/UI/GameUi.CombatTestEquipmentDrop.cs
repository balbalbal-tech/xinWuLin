using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private void BindCombatTestEquipmentDrop(SourcePrefabView panel,Control slot,int equipmentSlot,long epoch)
    {
        slot.SetMeta("combat_equipment_slot",equipmentSlot);
        bool Current()=>CombatItemUiCurrent(panel,epoch)&&!_combatItemsBusy&&panel.IsVisibleInTree()&&
            !(_sourceItemTip is{} tip&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion());
        bool Intent(Variant data,out CombatTestItemSnapshot? item)
        {
            item=null;
            if(!Current()||data.VariantType!=Variant.Type.Dictionary)return false;
            var values=data.AsGodotDictionary();
            if(values.Count!=5||new[]{"panel","epoch","id","generation","cell"}.Any(k=>!values.ContainsKey(k)||values[k].VariantType!=Variant.Type.Int)||
                values["panel"].AsInt64()!=(long)panel.GetInstanceId()||values["epoch"].AsInt64()!=epoch)return false;
            long generation=values["generation"].AsInt64(),cell=values["cell"].AsInt64(),id=values["id"].AsInt64();
            if(generation is <1 or >int.MaxValue||cell is <0 or >=64||
                !CombatTestEquipmentDropGate.TryIntent(_combatItemsState,id,(int)generation,(int)cell,equipmentSlot,
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),out _))return false;
            item=_combatItemsState!.Items.Single(i=>i.InstanceId==id&&i.Generation==(int)generation);return true;
        }
        slot.MouseFilter=MouseFilterEnum.Pass;
        // Reuse the authored equipment collider. Empty targets accept only a
        // matching current bag drag; clicking them still creates no command.
        if(_combatItemsState?.Items.All(i=>i.EquipmentSlot!=equipmentSlot)==true&&
            slot.GetChildren().OfType<Button>().FirstOrDefault(b=>b.Size.X>0&&b.Size.Y>0) is{} empty)
        {empty.Disabled=false;empty.MouseFilter=MouseFilterEnum.Stop;empty.FocusMode=FocusModeEnum.None;empty.TooltipText="拖入符合此装备位要求的背包装备；替换时原装备返回来源袋格。";}
        foreach(var control in Tree(slot).OfType<Control>().Prepend(slot).Distinct())
            control.SetDragForwarding(Callable.From<Vector2,Variant>(_=>EquipmentBagDrag(panel,slot,equipmentSlot,epoch,control)),
                Callable.From<Vector2,Variant,bool>((position,data)=>Intent(data,out _)),
                Callable.From<Vector2,Variant>((_,data)=>
                {
                    if(!Intent(data,out var item)||item is null||_combatItemsState is not{} state)return;
                    SetCombatTestItemsBusy(true);CombatTestItemActionRequested?.Invoke(state,item,"equip");
                }));
    }
}
