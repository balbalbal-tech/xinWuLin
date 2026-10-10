using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW presentation/send gate, not an item catalog or authority. Item ownership,
// source stats, replacement slots, costs and persistence remain on the Host.
internal static class CombatTestItemGate
{
    internal static bool ValidInventory(CombatTestState? state)
    {
        if(state is not{Enabled:true,PolicyId:CombatTestContract.Policy} s||s.CharacterId==0||s.Generation<=0||s.Items is null||
            s.InventoryFreeCells is <0 or >64||s.Items.Count>69||s.Items.Any(i=>i is null||i.InstanceId<=0||i.Generation<=0||
            i.Quantity<=0||i.MaximumStack<i.Quantity||i.Name is null||i.Name.Length==0||i.BagCell is <-1 or >63||
            i.EquipmentSlot is <0 or >5||i.AllowedEquipmentSlot is <0 or >5||
            (i.BagCell>=0)==(i.EquipmentSlot>0)||i.EquipmentSlot>0&&i.EquipmentSlot!=i.AllowedEquipmentSlot))return false;
        return s.Items.Select(i=>i.InstanceId).Distinct().Count()==s.Items.Count&&
            s.Items.Where(i=>i.BagCell>=0).Select(i=>i.BagCell).Distinct().Count()==s.Items.Count(i=>i.BagCell>=0)&&
            s.Items.Where(i=>i.EquipmentSlot>0).Select(i=>i.EquipmentSlot).Distinct().Count()==s.Items.Count(i=>i.EquipmentSlot>0)&&
            s.InventoryFreeCells+s.Items.Count(i=>i.BagCell>=0)==64;
    }
    internal static string Action(CombatTestItemSnapshot i)=>i.EquipmentSlot>0?"unequip":i.Genre==0?"equip":i.Genre==1?"use-potion":"";
    internal static bool TryIntent(CombatTestState? state,long instanceId,int generation,string action,long nowUnixMs,
        out CombatTestActionRequest request,out string reason)
    {
        request=null!;reason="背包状态尚未同步";
        if(!ValidInventory(state))return false;
        var s=state!;var item=s.Items.SingleOrDefault(i=>i.InstanceId==instanceId&&i.Generation==generation);
        if(item is null){reason="物品实例已变化，请重新选择";return false;}
        if(s.Hp<=0){reason="角色已倒下，请使用测试返城恢复";return false;}
        if(nowUnixMs<0||action!=Action(item)){reason="物品操作不匹配";return false;}
        bool allowed=action switch
        {
            "equip"=>item.CanEquip&&item.Genre==0&&item.BagCell>=0&&item.EquipmentSlot==0&&item.AllowedEquipmentSlot is >=1 and <=5&&s.Level>=item.RequiredLevel,
            "unequip"=>item.CanUnequip&&item.EquipmentSlot is >=1 and <=5&&s.InventoryFreeCells>0,
            "use-potion"=>item.CanUse&&item.Genre==1&&item.BagCell>=0&&item.EquipmentSlot==0&&item.CooldownUntilUnixMs<=nowUnixMs&&
                (item.HpRestorePercent>0&&s.Hp<s.MaxHp||item.ManaRestorePercent>0&&s.Mana<s.MaxMana),
            _=>false
        };
        if(!allowed){reason=string.IsNullOrEmpty(item.UnavailableCode)?"服务器尚未允许这项物品操作":item.UnavailableCode;return false;}
        request=new CombatTestActionRequest{Action=action,ItemInstanceId=item.InstanceId,ItemGeneration=item.Generation,
            EquipmentSlot=action=="equip"?item.AllowedEquipmentSlot:action=="unequip"?item.EquipmentSlot:0};
        reason="";return true;
    }
}
