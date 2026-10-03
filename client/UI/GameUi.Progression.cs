using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private ShopCatalogResult? _shop;
    private bool _shopRequested;
    private string _shopMode="buy";
    private readonly Dictionary<string,ushort> _pendingEconomy=[];
    private void ResetEconomy(){_shop=null;_shopRequested=false;_pendingEconomy.Clear();}
    private static string RequestToken()=>Guid.NewGuid().ToString("N");
    private void SendEconomy(ushort op,Versioned request)
    {
        if(_pendingEconomy.Count>0)return;
        _pendingEconomy[request.RequestId]=op;Request?.Invoke(op,request);RenderSection();
    }
    private NpcState? ServiceNpc(string role)=>_snapshot?.Npcs.Where(n=>n.Role==role).OrderBy(n=>_self is null?0:Vec3.Distance(n.Position,_self.Position)).FirstOrDefault();
    private bool NearNpc(NpcState? npc)=>npc is not null&&_self is not null&&!_self.Dead&&Vec3.Distance(npc.Position,_self.Position)<=6;
    private void RequestShop()
    {
        if(_shopRequested)return;
        var npc=ServiceNpc(_section=="craft"?"forge":"shop");
        if(npc is null){if(_modalStatus is not null)_modalStatus.Text="本地图暂未找到对应的商人或铁匠";return;}
        _shopRequested=true;Request?.Invoke(Op.ShopCatalog,new ShopRequest{NpcId=npc.Id});
    }
    private bool HandleEconomyPacket(Packet packet)
    {
        if(packet.Opcode!=Op.ShopCatalogResult)return false;
        _shop=packet.Json<ShopCatalogResult>();_shopRequested=false;
        if(_section is "shop" or "craft")RenderSection();return true;
    }
    private void HandleEconomyResult(ActionResult result)
    {
        _pendingEconomy.Remove(result.RequestId);
        if(result.RequestOpcode==Op.ShopCatalog){_shopRequested=false;if(_section is "shop" or "craft")RenderSection();}
        if(result.RequestOpcode is Op.ShopBuy or Op.ShopSell or Op.Forge or Op.SkillUpgrade or Op.DungeonEnter or Op.DungeonLeave or Op.DungeonClaim)
        {
            if(!string.IsNullOrEmpty(result.RequestId))_pendingEconomy.Remove(result.RequestId);else _pendingEconomy.Clear();
            if(result.Success&&result.RequestOpcode is Op.ShopBuy or Op.ShopSell or Op.Forge){_shopRequested=false;RequestShop();}
            if(_modal.Visible)RenderSection();
        }
    }
    private string EquipmentSummary()=>_self is null?"":$"防御 {_self.Defense} · 行囊 {_self.Inventory.Count}/{_self.InventoryCapacity}";
    private static string ItemSignature(InventoryItem item)=>$"{item.UpgradeLevel}:{item.AttackBonus}:{item.DefenseBonus}:{item.MaxHpBonus}:{item.NativeItemId}:{item.IconId}:{item.IconAtlas}:{item.IconSprite}:{item.Description}";
    private static string ItemStats(InventoryItem item)
    {
        var lines=new List<string>();
        if(item.NativeItemId>0){lines.Add($"原物品 ID {item.NativeItemId}");if(item.Description.Length>0)lines.Add(item.Description);}
        if(item.UpgradeLevel>0)lines.Add($"强化 +{item.UpgradeLevel}");
        if(item.AttackBonus>0)lines.Add($"攻击 +{item.AttackBonus}");if(item.DefenseBonus>0)lines.Add($"防御 +{item.DefenseBonus}");if(item.MaxHpBonus>0)lines.Add($"气血上限 +{item.MaxHpBonus}");
        if(item.HealHp>0)lines.Add($"恢复气血 {item.HealHp}");if(IsEquipment(item))lines.Add($"需要等级 {item.RequiredLevel}");
        if(item.Kind=="material")lines.Add("可用于铁匠铺强化装备");if(item.SellPrice>0)lines.Add($"出售单价 {item.SellPrice} 银两");return string.Join("\n",lines);
    }
    private string SkillSignature()=>_self is null?"":string.Join('|',_self.Skills.Select(s=>$"{s.Id}:{s.Rank}:{s.CanUpgrade}:{s.UpgradeGoldCost}"));
    private string QuestSignature()=>_self is null?"":string.Join('|',PlayerQuests().Select(q=>$"{q.Id}:{q.Accepted}:{q.Progress}:{q.Claimed}"))+(_snapshot?.Dungeon is { } d?$"{d.InstanceId}:{d.Wave}:{d.Completed}:{d.RewardClaimed}":"");
    private IEnumerable<QuestState> PlayerQuests()=>_self is null?[]:_self.Quests.Count>0?_self.Quests:[_self.Quest];
    private void UpdateQuestTracker()
    {
        if(_self is null)return;
        if(_snapshot?.Dungeon is { } d){_quest.Text=$"{d.Name}\n第 {d.Wave}/{d.TotalWaves} 波"+(d.Completed?" · 已通关":"\n消灭所有敌人继续试炼");_questButton.Text=d.Completed&&!d.RewardClaimed?"领取试炼奖励":"查看试炼";_questButton.Disabled=false;return;}
        var q=PlayerQuests().FirstOrDefault(x=>x.Accepted&&!x.Claimed&&x.MapId==_self.MapId)??PlayerQuests().FirstOrDefault(x=>x.Accepted&&!x.Claimed)??PlayerQuests().FirstOrDefault(x=>!x.Claimed&&x.RequiredLevel<=_self.Level);
        _quest.Text=q is null?"此地历练已成\n去山河图探索新的天地":$"{q.Name}\n"+(q.Accepted?$"击败敌人 {q.Progress}/{q.Required}":"可接受历练")+$"\n报酬 {q.RewardGold} 银两";
        _questButton.Text=q is null?"查看任务录":q.Accepted&&q.Progress>=q.Required?"有奖励可领取":"查看任务录";_questButton.Disabled=false;
    }
    private void RenderQuests()
    {
        if(_view is null||_self is null)return;Heading("江湖任务","历练随角色保存。可接受的任务、进度与奖励由服务器确认");
        RenderDungeonCard();
        var quests=PlayerQuests().OrderBy(q=>q.Claimed).ThenBy(q=>!q.Accepted).ThenBy(q=>q.RequiredLevel).ToList();
        foreach(var q in quests)
        {
            var card=Ui.Card(_view,q.Accepted&&!q.Claimed?Ui.Gold:null);var c=Ui.Column(card,0);var head=Ui.Row(c);head.AddChild(SourceIcons.View("icon_renWu",32));head.AddChild(Ui.Label(q.Name,22,q.Claimed?Ui.Muted:Ui.Gold));Ui.Spacer(head);head.AddChild(Ui.Label(q.Claimed?"已完成":q.Accepted?"进行中":"待接取",16,q.Claimed?Ui.Muted:Ui.Jade));
            c.AddChild(Ui.Wrap(string.IsNullOrEmpty(q.Description)?"前往营地四周，击败山野敌人，完成侠客的初次历练":q.Description,17));
            if(q.MapId!=0)c.AddChild(Ui.Label($"地点：{MapName(q.MapId)} · 需要等级 {q.RequiredLevel}",15,Ui.Muted));
            if(q.Accepted&&!q.Claimed){var p=Ui.Bar(Ui.Jade,8);p.MaxValue=q.Required;p.Value=q.Progress;c.AddChild(p);}
            var foot=Ui.Row(c);foot.AddChild(Ui.Label($"{q.Progress}/{q.Required}  ·  银两 {q.RewardGold}  ·  经验 {q.RewardExperience}",17,Ui.Gold));Ui.Spacer(foot);
            var action=Ui.Button(q.Claimed?"已完成":q.Accepted?"领取奖励":"接受任务",()=>Request?.Invoke(Op.Quest,new QuestRequest{QuestId=q.Id,Action=q.Accepted?"claim":"accept",RequestId=RequestToken()}),new Vector2(112,38));
            action.Name="Quest_"+q.Id.Replace(':','_');action.Disabled=q.Claimed||_self.Level<q.RequiredLevel||q.Accepted&&q.Progress<q.Required;foot.AddChild(action);
        }
    }
    private void RenderDungeonCard()
    {
        if(_view is null||_self is null)return;var card=Ui.Card(_view,Ui.Jade);var c=Ui.Column(card,0);var d=_snapshot?.Dungeon;
        c.AddChild(Ui.Label(d?.Name??"府南剿匪 · 试炼副本",22,Ui.Jade));
        c.AddChild(Ui.Wrap(d is null?"进入独立试炼，依次击败三波匪徒与首领。挑战完成后可领取一次通关奖励":$"第 {d.Wave}/{d.TotalWaves} 波 · "+(d.Completed?"试炼已通关":"击败敌人推进波次"),17));
        var row=Ui.Row(c);
        if(d is null)
        {
            var b=Ui.Button("进入试炼",()=>SendEconomy(Op.DungeonEnter,new DungeonEnterRequest{DungeonId="bandit_trial",RequestId=RequestToken()}),new Vector2(144,40));b.Name="DungeonEnter";b.Disabled=_self.Dead||_pendingEconomy.Count>0;row.AddChild(b);row.AddChild(Ui.Wrap("请在营地开启挑战",15,Ui.Muted));
        }
        else
        {
            row.AddChild(Ui.Label($"奖励 {d.RewardGold} 银两 / {d.RewardExperience} 经验",16,Ui.Gold));
            var claim=Ui.Button(d.RewardClaimed?"已领奖":"领取通关奖励",()=>SendEconomy(Op.DungeonClaim,new EmptyRequest{RequestId=RequestToken()}),new Vector2(150,40));claim.Name="DungeonClaim";claim.Disabled=!d.Completed||d.RewardClaimed||_pendingEconomy.Count>0;row.AddChild(claim);
            var leave=Ui.Button("离开试炼",()=>SendEconomy(Op.DungeonLeave,new EmptyRequest{RequestId=RequestToken()}),new Vector2(116,40));leave.Name="DungeonLeave";leave.Disabled=_pendingEconomy.Count>0;row.AddChild(leave);
        }
    }
    private void RenderSkills()
    {
        if(_view is null||_self is null)return;Heading(ClassName(_self.Archetype)+" · 武学修习","提升角色等级后可花费银两研习武学；实际等级、耗费和成长均由服务端计算");
        foreach(var s in _self.Skills)
        {
            var card=Ui.Card(_view);var c=Ui.Column(card,0);var row=Ui.Row(c);row.AddChild(SourceIcons.View(s.Id=="heal"?"icon_sit":"icon_jiNeng",56));var info=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};row.AddChild(info);
            info.AddChild(Ui.Label($"{s.Name}  ·  第 {s.Rank} 重",23,Ui.Gold));info.AddChild(Ui.Label($"内力 {s.MpCost} · 施展距离 {s.Range:0.#}",17,Ui.Muted));
            c.AddChild(Ui.Wrap(s.Id switch{"power"=>"以强力招式破开敌人的守势；提高重数可增强威力","heal"=>"运息调元，恢复自身气血；提高重数可增强疗愈效果",_=>"近身基础招式，无内力消耗；是江湖战斗的立身之本"},17));
            var foot=Ui.Row(c);foot.AddChild(Ui.Label(s.UpgradeGoldCost>0?$"研习花费 {s.UpgradeGoldCost} 银两 · 需要等级 {s.RequiredLevelForNextRank}":"已臻化境",16,Ui.Muted));Ui.Spacer(foot);
            var b=Ui.Button(s.UpgradeGoldCost<=0?"已达上限":"研习一重",()=>SendEconomy(Op.SkillUpgrade,new SkillUpgradeRequest{SkillId=s.Id,RequestId=RequestToken()}),new Vector2(132,40));b.Name="UpgradeSkill_"+s.Id;b.Disabled=!s.CanUpgrade||_pendingEconomy.Count>0||_self.Dead;foot.AddChild(b);
        }
    }
    private void ServiceHint(string role)
    {
        if(_view is null)return;var npc=ServiceNpc(role);var near=NearNpc(npc);
        _view.AddChild(Ui.Wrap(npc is null?"此地暂无对应人物":$"{npc.Name} · 坐标 {npc.Position.X:0.#}, {npc.Position.Z:0.#}"+(near?" · 可以交易":" · 请先走到人物身边再操作"),16,near?Ui.Jade:Ui.Gold));
    }
    private void RenderShop()
    {
        if(_view is null||_self is null)return;Heading("江湖商铺","按需购置药品与装备，行囊中的闲置物品也可出售换取银两");ServiceHint("shop");
        var tabs=Ui.Row(_view);tabs.AddChild(Ui.Button("购 买",()=>{_shopMode="buy";RenderSection();},new Vector2(110,38)));tabs.AddChild(Ui.Button("出 售",()=>{_shopMode="sell";RenderSection();},new Vector2(110,38)));tabs.AddChild(Ui.Button("刷新货品",()=>{_shopRequested=false;RequestShop();},new Vector2(116,38)));
        var npc=ServiceNpc("shop");var can=NearNpc(npc)&&_pendingEconomy.Count==0;
        if(_shopMode=="sell")
        {
            foreach(var item in _self.Inventory.Where(i=>!i.Equipped&&i.SellPrice>0))
            {
                var c=Ui.Column(Ui.Card(_view),0);var row=Ui.Row(c);row.AddChild(SourceIcons.View(ItemIcon(item),40));var text=Ui.Wrap($"{item.Name} ×{item.Quantity}\n单价 {item.SellPrice} 银两",18);row.AddChild(text);
                var b=Ui.Button("出售 1 件",()=>SendEconomy(Op.ShopSell,new ShopSellRequest{NpcId=npc!.Id,InstanceId=item.InstanceId,Quantity=1,RequestId=RequestToken()}),new Vector2(120,40));b.Name="Sell_"+item.InstanceId;b.Disabled=!can;row.AddChild(b);
                if(item.Quantity>1){var all=Ui.Button("全部出售",()=>SendEconomy(Op.ShopSell,new ShopSellRequest{NpcId=npc!.Id,InstanceId=item.InstanceId,Quantity=item.Quantity,RequestId=RequestToken()}),new Vector2(112,40));all.Disabled=!can;row.AddChild(all);}
            }
            if(!_self.Inventory.Any(i=>!i.Equipped&&i.SellPrice>0))_view.AddChild(Ui.Wrap("暂无可出售物品。已穿戴的装备需先卸下",18,Ui.Muted));return;
        }
        if(_shop is null){_view.AddChild(Ui.Wrap(_shopRequested?"正在查看商人的货单…":"走近商人后点击刷新货品",18,Ui.Muted));return;}
        foreach(var offer in _shop.Offers)
        {
            var c=Ui.Column(Ui.Card(_view),0);var row=Ui.Row(c);var item=new InventoryItem{Name=offer.Name,Kind=offer.Kind,AttackBonus=offer.AttackBonus,DefenseBonus=offer.DefenseBonus,MaxHpBonus=offer.MaxHpBonus,HealHp=offer.HealHp,RequiredLevel=offer.RequiredLevel};
            row.AddChild(SourceIcons.View(ItemIcon(item),46));var details=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};row.AddChild(details);details.AddChild(Ui.Label(offer.Name,21,Ui.Gold));details.AddChild(Ui.Wrap(ItemStats(item).Replace('\n',' '),15,Ui.Muted));
            var button=Ui.Button($"{offer.Price} 银两 · 购买",()=>SendEconomy(Op.ShopBuy,new ShopBuyRequest{NpcId=npc!.Id,DefinitionId=offer.DefinitionId,Quantity=1,RequestId=RequestToken()}),new Vector2(184,44));button.Name="Buy_"+offer.DefinitionId;button.Disabled=!can||_self.Gold<offer.Price||_self.Level<offer.RequiredLevel;row.AddChild(button);
        }
    }
    private void RenderCrafting()
    {
        if(_view is null||_self is null)return;Heading("锻造强化","在铁匠身边使用银两与矿石锻炼已有装备。强化材料和结果由服务端核验");ServiceHint("forge");
        var ore=_self.Inventory.Where(i=>i.DefinitionId=="iron_ore").Sum(i=>i.Quantity);var h=Ui.Row(_view);h.AddChild(Ui.Label($"随身铁矿石：{ore}",18,Ui.Gold));Ui.Spacer(h);h.AddChild(Ui.Button("刷新锻造单",()=>{_shopRequested=false;RequestShop();},new Vector2(136,38)));
        if(_shop is null){_view.AddChild(Ui.Wrap(_shopRequested?"正在查看铁匠的锻造单…":"走近铁匠后点击刷新锻造单",18,Ui.Muted));return;}
        var npc=ServiceNpc("forge");foreach(var option in _shop.ForgeOptions)
        {
            var item=_self.Inventory.FirstOrDefault(i=>i.InstanceId==option.InstanceId);if(item is null)continue;
            var c=Ui.Column(Ui.Card(_view),0);var row=Ui.Row(c);row.AddChild(SourceIcons.View(ItemIcon(item),46));var details=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};row.AddChild(details);details.AddChild(Ui.Label($"{item.Name}  +{item.UpgradeLevel} → +{option.NextUpgradeLevel}",21,Ui.Gold));details.AddChild(Ui.Label($"需要 {option.GoldCost} 银两 · 铁矿石 {option.MaterialCount}",16,Ui.Muted));
            var b=Ui.Button("锻 造",()=>SendEconomy(Op.Forge,new ForgeRequest{NpcId=npc!.Id,InstanceId=item.InstanceId,RequestId=RequestToken()}),new Vector2(112,44));b.Name="Forge_"+item.InstanceId;b.Disabled=!option.Allowed||!NearNpc(npc)||_pendingEconomy.Count>0;row.AddChild(b);
            if(!option.Allowed&&!string.IsNullOrEmpty(option.Reason))c.AddChild(Ui.Wrap(Reason(option.Reason),15,Ui.Muted));
        }
        if(_shop.ForgeOptions.Count==0)_view.AddChild(Ui.Wrap("行囊中暂时没有可强化的装备",18,Ui.Muted));
    }
    private static string Reason(string value)=>value switch{"insufficient_gold"=>"银两不足","insufficient_material" or "insufficient_materials"=>"矿石不足","max_upgrade" or "upgrade_max"=>"已经达到强化上限","level_required"=>"角色等级不足",_=>value};
    private void ShowDialogue(NpcDialogue dialogue)
    {
        if(Page!="world")return;CloseModal();_modal.Visible=true;
        var veil=new ColorRect{Color=new Color(0,0,0,.48f),MouseFilter=MouseFilterEnum.Stop};_modal.AddChild(veil);Ui.Fill(veil);
        var p=Ui.Panel(_modal,Vector2.Zero,new Vector2(720,420));p.Name="NpcDialogue";Ui.Anchor(p,LayoutPreset.Center,new Vector2(-360,-210),new Vector2(720,420));var c=Ui.Column(p,14);
        var top=Ui.Row(c);top.AddChild(SourceIcons.View("icon_npcChat",52));top.AddChild(Ui.Label(dialogue.Title,28,Ui.Gold));Ui.Spacer(top);var close=Ui.Button("告 辞",CloseModal,new Vector2(96,40));close.Name="CloseDialogue";top.AddChild(close);Ui.Divider(c);
        c.AddChild(Ui.Wrap(dialogue.Text,21));Ui.Spacer(c);var actions=Ui.Row(c);var npc=_snapshot?.Npcs.FirstOrDefault(n=>n.Id==dialogue.NpcId);
        if(npc?.Role=="shop"){var b=Ui.Button("看看货品",OpenShop,new Vector2(168,46));b.Name="DialogueShop";actions.AddChild(b);}
        else if(npc?.Role=="forge"){var b=Ui.Button("锻造兵刃",OpenCrafting,new Vector2(168,46));b.Name="DialogueForge";actions.AddChild(b);}
        else {var b=Ui.Button("查看江湖任务",OpenJournal,new Vector2(184,46));b.Name="DialogueQuests";actions.AddChild(b);}
        actions.AddChild(Ui.Button("查看山河驿路",OpenTravel,new Vector2(184,46)));_modalStatus=Ui.Wrap("",16,Ui.Gold);c.AddChild(_modalStatus);
    }
}
