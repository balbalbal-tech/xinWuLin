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
            i.Genre==0&&i.Quantity!=1||
            i.EquipmentSlot is <0 or >5||i.AllowedEquipmentSlot is <0 or >5||
            (i.BagCell>=0)==(i.EquipmentSlot>0)||i.EquipmentSlot>0&&
            (i.EquipmentSlot!=i.AllowedEquipmentSlot||i.Genre!=0||i.Quantity!=1)))return false;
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
        if(!allowed)
        {
            // Local explanations only after the unchanged gate has rejected.
            // An explicit server reason always retains priority.
            reason=UnavailableText(s,item,nowUnixMs);
            if(string.IsNullOrEmpty(reason))
            {
                reason="服务器尚未允许这项物品操作";
                if(action=="equip"&&item.CanEquip&&item.Genre==0&&item.BagCell>=0&&item.EquipmentSlot==0&&item.AllowedEquipmentSlot is >=1 and <=5&&s.Level<item.RequiredLevel)
                    reason=$"需要等级 {item.RequiredLevel}，当前等级 {s.Level}。";
                else if(action=="unequip"&&item.CanUnequip&&item.EquipmentSlot is >=1 and <=5&&s.InventoryFreeCells==0)
                    reason="背包已满，腾出一格后再卸下。";
                else if(action=="use-potion"&&item.CanUse&&item.Genre==1&&item.BagCell>=0&&item.EquipmentSlot==0)
                {
                    if(item.CooldownUntilUnixMs>nowUnixMs)reason="药品仍在冷却中，请稍后再试。";
                    else if(item.HpRestorePercent>0&&item.ManaRestorePercent>0&&s.Hp>=s.MaxHp&&s.Mana>=s.MaxMana)reason="气血与内力已满，无需使用这份药。";
                    else if(item.HpRestorePercent>0&&item.ManaRestorePercent<=0&&s.Hp>=s.MaxHp)reason="气血已满，无需使用这份药。";
                    else if(item.ManaRestorePercent>0&&item.HpRestorePercent<=0&&s.Mana>=s.MaxMana)reason="内力已满，无需使用这份药。";
                }
            }
            return false;
        }
        request=new CombatTestActionRequest{Action=action,ItemInstanceId=item.InstanceId,ItemGeneration=item.Generation,
            EquipmentSlot=action=="equip"?item.AllowedEquipmentSlot:action=="unequip"?item.EquipmentSlot:0};
        reason="";return true;
    }
    // Translate only known server refusals. This never enables an action and
    // preserves unknown server codes exactly for diagnosis and future policy.
    private static string UnavailableText(CombatTestState state,CombatTestItemSnapshot item,long nowUnixMs)
    {
        switch(item.UnavailableCode)
        {
            case "combat_test_item_alias_body_unsupported":
                return "这件装备的 NEW 外观适配尚不支持当前角色，暂不可操作；不代表原版性别或门派限制。";
            case "combat_test_item_actor_dead":
                return "角色生命状态仍待服务端确认，请重新核验。";
            case "combat_test_item_bag_full":
                return state.InventoryFreeCells==0?"背包已满，腾出一格后再卸下。":"背包空间仍待服务端确认，请重新核验。";
            case "combat_test_item_level_required":
                return state.Level<item.RequiredLevel?$"需要等级 {item.RequiredLevel}，当前等级 {state.Level}。":"装备等级条件仍待服务端确认，请重新核验。";
            case "combat_test_potion_cooldown":
                if(item.CooldownUntilUnixMs>nowUnixMs)
                {
                    // nowUnixMs was already validated nonnegative. Avoid adding
                    // 999 to the deadline or duration, including at long.MaxValue.
                    long remaining=item.CooldownUntilUnixMs-nowUnixMs;
                    long seconds=remaining/1000+(remaining%1000==0?0:1);
                    return $"药品仍在冷却中，本次核验还需约 {seconds} 秒。";
                }
                return "药品冷却仍待服务端确认，请重新核验。";
            case "combat_test_potion_resources_full":
                if(item.HpRestorePercent>0&&item.ManaRestorePercent>0&&state.Hp>=state.MaxHp&&state.Mana>=state.MaxMana)
                    return "气血与内力已满，无需使用这份药。";
                if(item.HpRestorePercent>0&&item.ManaRestorePercent<=0&&state.Hp>=state.MaxHp)
                    return "气血已满，无需使用这份药。";
                if(item.ManaRestorePercent>0&&item.HpRestorePercent<=0&&state.Mana>=state.MaxMana)
                    return "内力已满，无需使用这份药。";
                return "药品恢复状态仍待服务端确认，请重新核验。";
            default:return item.UnavailableCode;
        }
    }

}
