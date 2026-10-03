using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Server;
public sealed record EconomyRulesDocument
{
    public int Version {get;init;}=1;public int MaxUpgradeLevel {get;init;}=5;public int ForgeGoldPerRank {get;init;}=15;public int SkillGoldPerRank {get;init;}=20;public int MaxSkillRank {get;init;}=5;public List<ShopOffer> Items {get;init;}=[];
}
public sealed partial class GameServer
{
    private EconomyRulesDocument _economy=new();
    private Dictionary<string,ShopOffer> _items=[];
    private void LoadEconomyRules()
    {
        string? path=_options.EconomyRulesPath;
        if(path==null){var bundled=Path.Combine(AppContext.BaseDirectory,"data","economy_rules.json");if(File.Exists(bundled))path=bundled;}
        _economy=path!=null?WireJson.Decode<EconomyRulesDocument>(File.ReadAllBytes(path)):new(){Items=DefaultItems()};
        if(_economy.Version!=1||_economy.MaxUpgradeLevel is <1 or >20||_economy.ForgeGoldPerRank<1||_economy.SkillGoldPerRank<1||_economy.MaxSkillRank is <1 or >10)throw new InvalidDataException("invalid_economy_rules");
        _items=_economy.Items.ToDictionary(x=>x.DefinitionId,StringComparer.Ordinal);
        foreach(var item in _items.Values)if(item.DefinitionId.Length is <1 or >64||item.Name.Length>20||item.ModelPath.Length>120||item.Price<0||item.SellPrice<0||item.SellPrice>item.Price||item.RequiredLevel<1||item.AttackBonus<0||item.DefenseBonus<0||item.MaxHpBonus<0||item.HealHp<0||item.Kind is not ("weapon" or "armor" or "accessory" or "consumable" or "material"))throw new InvalidDataException("invalid_item_definition");
        foreach(string id in new[]{"starter_sword","iron_blade","healing_potion","iron_ore"})if(!_items.ContainsKey(id))throw new InvalidDataException("missing_required_item:"+id);
    }
    private static List<ShopOffer> DefaultItems()
    {
        var items=new List<ShopOffer>{new(){DefinitionId="starter_sword",Name="青锋剑",Kind="weapon",Slot="weapon",Price=20,SellPrice=5,AttackBonus=5},new(){DefinitionId="iron_blade",Name="精铁刀",Kind="weapon",Slot="weapon",Price=40,SellPrice=10,AttackBonus=9},new(){DefinitionId="healing_potion",Name="金创药",Kind="consumable",Price=8,SellPrice=2,HealHp=40},new(){DefinitionId="iron_ore",Name="精铁矿",Kind="material",Price=12,SellPrice=3}};
        int[] levels=[1,5,10,15,20,25,30];for(int i=0;i<levels.Length;i++){int tier=i+1,level=levels[i];items.Add(new(){DefinitionId="weapon_t"+tier,Name=level+"级·游侠剑",Kind="weapon",Slot="weapon",RequiredLevel=level,Price=35*tier*tier,SellPrice=8*tier*tier,AttackBonus=7+10*i});items.Add(new(){DefinitionId="armor_t"+tier,Name=level+"级·护身甲",Kind="armor",Slot="armor",RequiredLevel=level,Price=25*tier*tier,SellPrice=6*tier*tier,DefenseBonus=3+4*i,MaxHpBonus=10*tier});items.Add(new(){DefinitionId="charm_t"+tier,Name=level+"级·侠义佩",Kind="accessory",Slot="accessory",RequiredLevel=level,Price=20*tier*tier,SellPrice=5*tier*tier,AttackBonus=2*tier,DefenseBonus=tier,MaxHpBonus=5*tier});}return items;
    }
    private InventoryItem MakeItem(string definition,uint id,int quantity=1)
    {
        var d=_items[definition];return new(){InstanceId=id,DefinitionId=d.DefinitionId,Name=d.Name,Kind=d.Kind,Slot=d.Slot,Quantity=quantity,RequiredLevel=d.RequiredLevel,AttackBonus=d.AttackBonus,DefenseBonus=d.DefenseBonus,MaxHpBonus=d.MaxHpBonus,HealHp=d.HealHp,SellPrice=d.SellPrice,ModelPath=d.ModelPath};
    }
    private static bool IsEquipment(InventoryItem item)=>item.Kind is "weapon" or "armor" or "accessory";
    private static string EquipmentSlot(InventoryItem item)=>item.Slot.Length>0?item.Slot:item.Kind;
    private int Defense(CharacterRecord c)=>_options.UnityRuntime?(_options.UnityCombat?_nativeCombatRules.PlayerDefense:0):c.Inventory.Where(i=>i.Equipped).Sum(i=>i.DefenseBonus);
    private Vec3 NpcPositionFor(uint id)=>SafeSpawn(ZoneRules.Spawn with{X=ZoneRules.Spawn.X+(id==900001?-2.5f:id==900002?0:2.5f),Z=ZoneRules.Spawn.Z+(id==900002?2.5f:0)});
    private bool NearNpc(CharacterRecord c,uint npcId)=>npcId is 900000 or 900001 or 900002&&Vec3.Distance(c.Position,NpcPositionFor(npcId))<=6;
    private List<NpcState> ZoneNpcs()=>_options.UnityRuntime?UnityZoneNpcs():[new(){Id=900000,Name="委托使",Role="quest",Position=NpcPositionFor(900000)},new(){Id=900001,Name="行脚商人",Role="shop",Position=NpcPositionFor(900001)},new(){Id=900002,Name="锻造师",Role="forge",Position=NpcPositionFor(900002)}];
    private ForgeOption ForgeInfo(CharacterRecord c,InventoryItem item)
    {
        int next=item.UpgradeLevel+1;int gold=checked(_economy.ForgeGoldPerRank*next*Math.Max(1,item.RequiredLevel/5));
        string reason=!IsEquipment(item)?"item_not_equipment":next>_economy.MaxUpgradeLevel?"max_upgrade":c.Gold<gold?"insufficient_gold":c.Inventory.Where(i=>i.DefinitionId=="iron_ore").Sum(i=>i.Quantity)<next?"insufficient_material":"";
        return new(){InstanceId=item.InstanceId,NextUpgradeLevel=next,GoldCost=gold,MaterialCount=next,Allowed=reason.Length==0,Reason=reason};
    }
    private void ShopCatalog(Peer peer,RuntimePlayer player,ShopRequest request)
    {
        if(request.NpcId is not (900001 or 900002)||!NearNpc(player.Record,request.NpcId)){Reply(peer,Op.ShopCatalog,false,"out_of_range",request.RequestId);return;}
        Send(peer,Op.ShopCatalogResult,new ShopCatalogResult{RequestId=request.RequestId,NpcId=request.NpcId,Gold=player.Record.Gold,Offers=_items.Values.OrderBy(i=>i.RequiredLevel).ThenBy(i=>i.Price).ToList(),ForgeOptions=player.Record.Inventory.Where(IsEquipment).Select(i=>ForgeInfo(player.Record,i)).ToList()});
    }
    private bool BeginEconomy(Peer peer,CharacterRecord c,ushort op,Versioned request,out string hash)
    {
        hash="";if(string.IsNullOrEmpty(request.RequestId)){Reply(peer,op,false,"request_id_required","");return false;}
        hash=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(request,request.GetType(),WireJson.Options)));
        if(c.EconomyReceipts.TryGetValue(request.RequestId,out var receipt))
        {
            if(receipt.Opcode!=op||receipt.PayloadHash!=hash)Reply(peer,op,false,"transaction_id_reused",request.RequestId);else{Send(peer,Op.Result,receipt.Result);SendSnapshot(peer);}return false;
        }
        if(c.EconomyReceipts.Count>=10000){Reply(peer,op,false,"transaction_history_limit",request.RequestId);return false;}
        if(c.Hp<=0){Reply(peer,op,false,"dead",request.RequestId);return false;}return true;
    }
    private void CommitEconomy(Peer peer,CharacterRecord c,ushort op,Versioned request,string hash,Action mutation,Action? rollback=null)
    {
        int oldGold=c.Gold,oldHp=c.Hp,oldMp=c.Mp,oldLevel=c.Level,oldExperience=c.Experience;uint oldNext=_store.State.NextItemId;
        var oldInventory=c.Inventory;var oldRanks=new Dictionary<string,int>(c.SkillRanks);var oldReceipts=new Dictionary<string,EconomyReceipt>(c.EconomyReceipts);
        var result=new ActionResult{RequestOpcode=op,Success=true,RequestId=request.RequestId};
        try
        {
            mutation();c.EconomyReceipts.Add(request.RequestId,new(){Opcode=op,PayloadHash=hash,Result=result});SavePersistentState();
        }
        catch(Exception ex)when(ex is IOException or UnauthorizedAccessException or OverflowException)
        {
            c.Gold=oldGold;c.Hp=oldHp;c.Mp=oldMp;c.Level=oldLevel;c.Experience=oldExperience;c.Inventory=oldInventory;c.SkillRanks=oldRanks;c.EconomyReceipts=oldReceipts;_store.State.NextItemId=oldNext;rollback?.Invoke();
            foreach(var connection in _peers.Values)connection.Close();_stop.Cancel();throw;
        }
        Send(peer,Op.Result,result);SendSnapshot(peer);
    }
    private bool AddItems(List<InventoryItem> source,IEnumerable<ItemStack> additions,out List<InventoryItem> result,out uint nextId)
    {
        result=source.ToList();nextId=_store.State.NextItemId;
        foreach(var stack in additions)
        {
            if(!_items.TryGetValue(stack.DefinitionId,out var def)||stack.Quantity<1||stack.Quantity>9999)return false;
            if(def.Kind is "consumable" or "material")
            {
                int existing=result.FindIndex(i=>i.DefinitionId==stack.DefinitionId&&i.UpgradeLevel==0);
                if(existing>=0){int quantity=checked(result[existing].Quantity+stack.Quantity);if(quantity>9999)return false;result[existing]=result[existing] with{Quantity=quantity};}
                else{if(result.Count>=InventoryCapacity)return false;result.Add(MakeItem(stack.DefinitionId,nextId++,stack.Quantity));}
            }
            else
            {
                if(result.Count+stack.Quantity>InventoryCapacity)return false;
                for(int i=0;i<stack.Quantity;i++)result.Add(MakeItem(stack.DefinitionId,nextId++));
            }
        }
        return true;
    }
    private void ShopBuy(Peer peer,RuntimePlayer player,ShopBuyRequest request)
    {
        var c=player.Record;if(!BeginEconomy(peer,c,Op.ShopBuy,request,out string hash))return;
        if(request.NpcId!=900001||!NearNpc(c,request.NpcId)){Reply(peer,Op.ShopBuy,false,"out_of_range",request.RequestId);return;}
        if(request.Quantity is <1 or >99||!_items.TryGetValue(request.DefinitionId??"",out var item)){Reply(peer,Op.ShopBuy,false,"invalid_item",request.RequestId);return;}
        int cost=checked(item.Price*request.Quantity);if(c.Level<item.RequiredLevel){Reply(peer,Op.ShopBuy,false,"level_required",request.RequestId);return;}
        if(c.Gold<cost){Reply(peer,Op.ShopBuy,false,"insufficient_gold",request.RequestId);return;}
        if(!AddItems(c.Inventory,[new(){DefinitionId=item.DefinitionId,Quantity=request.Quantity}],out var inventory,out uint next)){Reply(peer,Op.ShopBuy,false,"inventory_full",request.RequestId);return;}
        CommitEconomy(peer,c,Op.ShopBuy,request,hash,()=>{c.Gold-=cost;c.Inventory=inventory;_store.State.NextItemId=next;});
    }
    private void ShopSell(Peer peer,RuntimePlayer player,ShopSellRequest request)
    {
        var c=player.Record;if(!BeginEconomy(peer,c,Op.ShopSell,request,out string hash))return;
        if(request.NpcId!=900001||!NearNpc(c,request.NpcId)){Reply(peer,Op.ShopSell,false,"out_of_range",request.RequestId);return;}
        int index=c.Inventory.FindIndex(i=>i.InstanceId==request.InstanceId);
        if(index<0||request.Quantity<1||request.Quantity>c.Inventory[index].Quantity){Reply(peer,Op.ShopSell,false,"item_not_owned",request.RequestId);return;}
        var item=c.Inventory[index];if(item.Equipped){Reply(peer,Op.ShopSell,false,"item_equipped",request.RequestId);return;}
        int price=item.SellPrice>0?item.SellPrice:_items.GetValueOrDefault(item.DefinitionId)?.SellPrice??0;
        if(price<=0){Reply(peer,Op.ShopSell,false,"item_not_sellable",request.RequestId);return;}
        int gold=checked(c.Gold+price*request.Quantity);var inventory=c.Inventory.ToList();if(request.Quantity==item.Quantity)inventory.RemoveAt(index);else inventory[index]=item with{Quantity=item.Quantity-request.Quantity};
        CommitEconomy(peer,c,Op.ShopSell,request,hash,()=>{c.Gold=gold;c.Inventory=inventory;});
    }
    private void Forge(Peer peer,RuntimePlayer player,ForgeRequest request)
    {
        var c=player.Record;if(!BeginEconomy(peer,c,Op.Forge,request,out string hash))return;
        if(request.NpcId!=900002||!NearNpc(c,request.NpcId)){Reply(peer,Op.Forge,false,"out_of_range",request.RequestId);return;}
        int index=c.Inventory.FindIndex(i=>i.InstanceId==request.InstanceId);if(index<0){Reply(peer,Op.Forge,false,"item_not_owned",request.RequestId);return;}
        var item=c.Inventory[index];var option=ForgeInfo(c,item);if(!option.Allowed){Reply(peer,Op.Forge,false,option.Reason,request.RequestId);return;}
        var inventory=c.Inventory.ToList();inventory[index]=item with{UpgradeLevel=item.UpgradeLevel+1,AttackBonus=item.AttackBonus+(item.Kind=="weapon"?2:item.Kind=="accessory"?1:0),DefenseBonus=item.DefenseBonus+(item.Kind=="armor"?2:item.Kind=="accessory"?1:0),MaxHpBonus=item.MaxHpBonus+(item.Kind=="armor"?5:item.Kind=="accessory"?3:0),SellPrice=item.SellPrice+5};
        int remaining=option.MaterialCount;for(int i=inventory.Count-1;i>=0&&remaining>0;i--)if(inventory[i].DefinitionId==option.MaterialDefinitionId){int take=Math.Min(remaining,inventory[i].Quantity);remaining-=take;if(take==inventory[i].Quantity)inventory.RemoveAt(i);else inventory[i]=inventory[i] with{Quantity=inventory[i].Quantity-take};}
        CommitEconomy(peer,c,Op.Forge,request,hash,()=>{c.Gold-=option.GoldCost;c.Inventory=inventory;});
    }
    private int SkillRank(CharacterRecord c,string id)=>Math.Clamp(c.SkillRanks.GetValueOrDefault(id,1),1,_economy.MaxSkillRank);
    private void SkillUpgrade(Peer peer,RuntimePlayer player,SkillUpgradeRequest request)
    {
        var c=player.Record;if(!BeginEconomy(peer,c,Op.SkillUpgrade,request,out string hash))return;
        if(!Rules.Skills.Any(s=>s.Id==request.SkillId)){Reply(peer,Op.SkillUpgrade,false,"unknown_skill",request.RequestId);return;}
        int rank=SkillRank(c,request.SkillId);if(rank>=_economy.MaxSkillRank){Reply(peer,Op.SkillUpgrade,false,"max_skill_rank",request.RequestId);return;}
        int required=2*(rank+1)-1,cost=_economy.SkillGoldPerRank*(rank+1);
        if(c.Level<required){Reply(peer,Op.SkillUpgrade,false,"level_required",request.RequestId);return;}if(c.Gold<cost){Reply(peer,Op.SkillUpgrade,false,"insufficient_gold",request.RequestId);return;}
        CommitEconomy(peer,c,Op.SkillUpgrade,request,hash,()=>{c.Gold-=cost;c.SkillRanks[request.SkillId]=rank+1;});
    }
    private List<ItemStack> MonsterDrops(RuntimeMonster monster)
    {
        if(!ExpandedWorld)return [];int tier=Math.Clamp(1+(monster.Level-1)/5,1,7);
        var drops=new List<ItemStack>{new(){DefinitionId="iron_ore",Quantity=monster.Boss?4:monster.Elite?2:1}};
        if(monster.Boss)drops.Add(new(){DefinitionId="weapon_t"+tier});else if(monster.Elite)drops.Add(new(){DefinitionId="armor_t"+tier});return drops;
    }
}
