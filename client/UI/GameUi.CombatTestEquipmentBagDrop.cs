using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action<CombatTestState,long,int,int,int>? CombatTestEquipmentBagDropRequested;
    private bool EquipmentBagCurrent(SourcePrefabView panel,long epoch)=>CombatItemUiCurrent(panel,epoch)&&!_combatItemsBusy&&panel.IsVisibleInTree()&&
        !(_sourceItemTip is{} tip&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion());
    private Variant EquipmentBagDrag(SourcePrefabView panel,Control slot,int equipment,long epoch,Control control)
    {
        if(!EquipmentBagCurrent(panel,epoch)||_combatItemsState is not{} state||state.Items.SingleOrDefault(i=>i.EquipmentSlot==equipment) is not{} item||
            !CombatTestItemGate.TryIntent(state,item.InstanceId,item.Generation,"unequip",DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),out _,out _))return default;
        control.SetDragPreview(new Label{Text=CombatTestEquipmentAppearance.DisplayName(item),MouseFilter=MouseFilterEnum.Ignore});
        return new Godot.Collections.Dictionary{{"panel",(long)panel.GetInstanceId()},{"epoch",epoch},{"id",item.InstanceId},{"generation",item.Generation},{"equipment",equipment}};
    }
    private bool EquipmentBagDrop(SourcePrefabView panel,int cell,long epoch,Variant data,bool dispatch)
    {
        if(!EquipmentBagCurrent(panel,epoch)||data.VariantType!=Variant.Type.Dictionary)return false;
        var d=data.AsGodotDictionary();
        if(d.Count!=5||new[]{"panel","epoch","id","generation","equipment"}.Any(k=>!d.ContainsKey(k)||d[k].VariantType!=Variant.Type.Int)||
            d["panel"].AsInt64()!=(long)panel.GetInstanceId()||d["epoch"].AsInt64()!=epoch)return false;
        long id=d["id"].AsInt64(),generation=d["generation"].AsInt64(),equipment=d["equipment"].AsInt64();
        if(generation is <1 or >int.MaxValue||equipment is <1 or >5||!CombatTestEquipmentBagDropGate.TryIntent(_combatItemsState,id,(int)generation,(int)equipment,cell,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),out _))return false;
        if(dispatch&&_combatItemsState is{} state){SetCombatTestItemsBusy(true);CombatTestEquipmentBagDropRequested?.Invoke(state,id,(int)generation,(int)equipment,cell);}
        return true;
    }
}
