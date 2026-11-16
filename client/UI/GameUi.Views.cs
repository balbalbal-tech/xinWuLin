using Godot;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private string _section="",_viewSignature="",_inventoryFilter="all",_mapFilter="";
    private VBoxContainer? _view;
    private Label? _wallet;
    private uint _selectedItem;
    private List<MapSummary> _maps=[];
    private readonly Dictionary<uint,string> _mapNames=[];
    private bool _mapRequested,_travelPending;
    private readonly Dictionary<string,Button> _tabs=[];
    private void ResetCatalogs(){_sourceQuestRequests.Clear();_maps.Clear();_mapRequested=false;_travelPending=false;ResetEconomy();ResetSocial();}
    private string MapName(uint id)
    {
        if(_snapshot?.MapId==id&&!string.IsNullOrWhiteSpace(_snapshot.MapName))return _snapshot.MapName;
        if(_mapNames.Count==0)
        {
            try
            {
                using var doc=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://assets/maps/catalog.json"));
                foreach(var m in doc.RootElement.GetProperty("maps").EnumerateArray())
                    if(m.GetProperty("status").GetString()=="converted")_mapNames[m.GetProperty("id").GetUInt32()]=m.GetProperty("displayName").GetString()??"江湖";
            }
            catch(Exception e) when(e is JsonException or InvalidOperationException){GD.PushWarning("UI map names unavailable: "+e.GetType().Name);}
        }
        return _mapNames.GetValueOrDefault(id,"江湖 · "+id);
    }
    private void MapChanged()
    {
        if(_travelPending){_travelPending=false;CloseModal();SetStatus("已抵达 "+MapName(_knownMap));}
        _mapRequested=true;Request?.Invoke(Op.MapList,new EmptyRequest());Request?.Invoke(SocialOp.StateRequest,new EmptyRequest());ResetEconomy();
    }
    public bool HandlePacket(Packet packet)
    {
        switch(packet.Opcode)
        {
            case Op.AuthResult:var authentication=packet.Json<AuthResult>();UnityRuntimeEnabled=authentication.RuntimeMode=="unity-source";SetSourceConfiguration(authentication.Configuration,true);return false;
            case Op.MapListResult:
                var maps=packet.Json<MapListResult>();_maps=maps.Maps.Where(m=>m.Available).ToList();_mapRequested=false;
                foreach(var m in _maps)_mapNames[m.MapId]=m.Name;
                if(_section=="maps")RenderSection();return true;
            case Op.NpcDialogue:ShowDialogue(packet.Json<NpcDialogue>());return true;
            case Op.Result:
                var result=packet.Json<ActionResult>();
                if(HandleCharacterLifecycleResult(result)||HandleSourceQuestResult(result))return true;
                if(result.RequestOpcode==Op.Travel&&!result.Success){_travelPending=false;if(_section=="maps")RenderSection();}
                HandleEconomyResult(result);HandleSocialResult(result);return false;
            default:return HandleEconomyPacket(packet)||HandleSocialPacket(packet);
        }
    }
    public void ToggleInventory()
    {if(Page!="world")return;if(_modal.Visible&&_section=="source-inventory"){CloseModal();return;}OpenSourceInventory();}
    public void OpenTravel(){if(Page!="world")return;OpenNotebook("maps");RequestMaps();}
    public void OpenJournal(){if(Page=="world")OpenSourceQuests();}
    public void OpenSkills(){if(Page=="world")OpenNotebook("skills");}
    public void OpenCrafting(){if(Page=="world"){OpenNotebook("craft");RequestShop();}}
    public void OpenShop(){if(Page=="world"){OpenNotebook("shop");RequestShop();}}
    private void RequestMaps(){if(_mapRequested)return;_mapRequested=true;Request?.Invoke(Op.MapList,new EmptyRequest());}
    private void OpenNotebook(string section)
    {
        if(Page!="world")return;
        if(section=="inventory"){OpenSourceInventory();return;}
        if(section=="quests"){OpenSourceQuests();return;}
        if(_section!=""&&_view is not null&&_modal.Visible){_section=section;RenderSection();return;}
        CloseModal();_section=section;_modal.Visible=true;
        var veil=new ColorRect{Color=new Color(.015f,.025f,.027f,.76f),MouseFilter=MouseFilterEnum.Stop};_modal.AddChild(veil);Ui.Fill(veil);
        var frame=Ui.Panel(_modal,Vector2.Zero,new Vector2(1140,740));frame.Name="JianghuNotebook";Ui.Anchor(frame,LayoutPreset.Center,new Vector2(-570,-370),new Vector2(1140,740));
        var outer=Ui.Column(frame,8);var header=Ui.Row(outer);header.AddChild(Ui.Label("江 湖 手 记",29,Ui.Gold));Ui.Spacer(header);_wallet=Ui.Label("",18,Ui.Gold);header.AddChild(_wallet);var close=Ui.Button("关闭  Esc",CloseModal,new Vector2(112,40));close.Name="CloseNotebook";header.AddChild(close);Ui.Divider(outer);
        var body=Ui.Row(outer);body.SizeFlagsVertical=SizeFlags.ExpandFill;var nav=new VBoxContainer{CustomMinimumSize=new Vector2(164,0)};body.AddChild(nav);_tabs.Clear();
        foreach(var item in new[]{("inventory","行囊装备","icon_ChuWuXiang_a-001"),("maps","山河驿路","icon_chuansong"),("quests","江湖任务","icon_renWu"),("skills","门派武学","icon_jiNeng"),("craft","锻造强化","icon_xiuLi"),("shop","商铺买卖","icon_maiRu"),("social","侠友往来","icon_haoYou")})
        {
            var id=item.Item1;var b=Ui.IconButton(item.Item2,item.Item3,()=>{if(id=="inventory"){OpenSourceInventory();return;}if(id=="quests"){OpenSourceQuests();return;}_section=id;RenderSection();if(id=="maps")RequestMaps();if(id is "shop" or "craft")RequestShop();},new Vector2(164,52));b.Name="Tab_"+id;nav.AddChild(b);_tabs[id]=b;
        }
        Ui.Spacer(nav);nav.AddChild(Ui.Wrap("仗剑行千里\n且记此间事",17,Ui.Muted));
        var scroll=new ScrollContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill,SizeFlagsVertical=SizeFlags.ExpandFill,HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};scroll.Name="NotebookScroll";body.AddChild(scroll);
        _view=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};_view.AddThemeConstantOverride("separation",13);scroll.AddChild(_view);
        Ui.Divider(outer);_modalStatus=Ui.Wrap("",16,Ui.Gold);_modalStatus.CustomMinimumSize=new Vector2(0,26);outer.AddChild(_modalStatus);RenderSection();
    }
    private void RenderSection()
    {
        if(_view is null)return;Ui.Clear(_view);_viewSignature="";
        foreach(var (id,b) in _tabs){b.Modulate=id==_section?Ui.Gold:Colors.White;b.AddThemeStyleboxOverride("normal",Ui.Box(id==_section?new Color("33473a"):new Color("192e36"),id==_section?Ui.Gold:new Color("405951"),1,4));}
        if(_wallet is not null)_wallet.Text=$"银两 {_self?.Gold??0:N0}";
        switch(_section){case "inventory":OpenSourceInventory();break;case "maps":RenderMaps();break;case "quests":OpenSourceQuests();break;case "skills":RenderSkills();break;case "shop":RenderShop();break;case "craft":RenderCrafting();break;case "social":RenderSocial();break;}
        _viewSignature=ViewSignature();
    }
    private void Heading(string title,string description)
    {if(_view is null)return;_view.AddChild(Ui.Label(title,25,Ui.Gold));_view.AddChild(Ui.Wrap(description,16,Ui.Muted));}
    private void RefreshOpenView()
    {
        RefreshSourcePanel();
        if(_view is null||!_modal.Visible||_self is null||TextFocused)return;
        if(_wallet is not null)_wallet.Text=$"银两 {_self.Gold:N0}";
        var signature=ViewSignature();
        if(signature!=_viewSignature){RenderSection();_viewSignature=signature;}
    }
    private string ViewSignature()=>_self is null?"":$"{_self.MapId}:{_self.Gold}:{_self.Level}:{_self.Attack}:{_self.NativeExperience}:{_self.ProgressionStatus}:{(_section is "inventory" or "source-inventory"?_self.Hp:0)}:{_socialRevision}:"+string.Join('|',_self.Inventory.Select(i=>$"{i.InstanceId}:{i.Quantity}:{i.Equipped}:"+ItemSignature(i)))+QuestSignature()+SkillSignature();
    public void CloseModal()
    {
        RetireOrdinaryReadonlyMap();
        CombatTestNavigationRevision++;
        if(_modal is null)return;ClearRoleBagPreview();BusinessModalClosing();FactionTravelModalClosing();WantedModalClosing();StarterStoryModalClosing();OrdinaryStorageModalClosing();ResetSourceQuestPanel();_sourcePanel=null;_sourceItemTip=null;_sourcePanelSignature="";_modal.Visible=false;_view=null;_modalStatus=null;_wallet=null;_lifecycleConfirm=null;_lifecycleName=null;_lifecycleExpectedName="";_section="";_viewSignature="";_tabs.Clear();Ui.Clear(_modal);
    }
    private void RenderInventory()
    {
        if(_view is null||_self is null)return;
        Heading("行囊与装备",$"{ClassName(_self.Archetype)} · 等级 {_self.Level} · 攻击 {_self.Attack} · {EquipmentSummary()}");
        var gear=Ui.Row(_view);
        foreach(var kind in new[]{"weapon","armor","accessory"})
        {
            var p=Ui.Card(gear);var col=Ui.Column(p,0);col.AddChild(Ui.Label(KindName(kind),15,Ui.Muted));
            var item=_self.Inventory.FirstOrDefault(x=>x.Equipped&&x.Kind==kind);col.AddChild(Ui.Label(item?.Name??"未装备",18,item is null?Ui.Muted:Ui.Gold));
        }
        var filters=Ui.Row(_view);foreach(var pair in new[]{("all","全部"),("equipment","装备"),("consumable","药品"),("material","材料")})
        {var f=pair.Item1;var b=Ui.Button(pair.Item2,()=>{_inventoryFilter=f;RenderSection();},new Vector2(96,36));b.Modulate=f==_inventoryFilter?Ui.Gold:Colors.White;filters.AddChild(b);}
        var items=_self.Inventory.Where(i=>_inventoryFilter switch{"equipment"=>IsEquipment(i),"consumable"=>i.HealHp>0,"material"=>!IsEquipment(i)&&i.HealHp<=0,_=>true}).ToList();
        if(items.Count==0){_view.AddChild(Ui.Wrap("这一栏暂时没有物品。历练、商店与锻造都能带来新收获",18,Ui.Muted));return;}
        if(items.All(i=>i.InstanceId!=_selectedItem))_selectedItem=items[0].InstanceId;
        var body=Ui.Row(_view);var grid=new GridContainer{Columns=5,SizeFlagsHorizontal=SizeFlags.ExpandFill};grid.AddThemeConstantOverride("h_separation",8);grid.AddThemeConstantOverride("v_separation",8);body.AddChild(grid);
        foreach(var item in items)
        {
            var selected=item.InstanceId==_selectedItem;var b=Ui.IconButton($"{item.Name}\n×{item.Quantity}"+(item.Equipped?" · 装备中":""),ItemIcon(item),()=>{_selectedItem=item.InstanceId;RenderSection();},new Vector2(104,92));
            b.Name="InventoryItem_"+item.InstanceId;b.AddThemeFontSizeOverride("font_size",14);b.IconAlignment=HorizontalAlignment.Center;b.VerticalIconAlignment=VerticalAlignment.Top;b.AddThemeConstantOverride("icon_max_width",28);b.TooltipText=item.Name+"\n"+ItemStats(item);
            b.AddThemeStyleboxOverride("normal",Ui.Box(selected?new Color("344238"):new Color("14272b"),selected?Ui.Gold:item.Equipped?Ui.Jade:new Color("405951"),selected?2:1,4));grid.AddChild(b);
        }
        var detail=Ui.Card(body,Ui.Gold);detail.CustomMinimumSize=new Vector2(230,300);detail.SizeFlagsHorizontal=SizeFlags.Fill;var dc=Ui.Column(detail,2);
        var chosen=items.First(i=>i.InstanceId==_selectedItem);dc.AddChild(SourceIcons.View(ItemIcon(chosen),64));dc.AddChild(Ui.Wrap(chosen.Name,23,Ui.Gold));dc.AddChild(Ui.Label(KindName(chosen.Kind),16,Ui.Muted));Ui.Divider(dc);dc.AddChild(Ui.Wrap(ItemStats(chosen),17));
        if(IsEquipment(chosen)){var equip=Ui.Button(chosen.Equipped?"卸下装备":"穿戴装备",()=>Request?.Invoke(Op.Equip,new EquipRequest{InstanceId=chosen.InstanceId,Equip=!chosen.Equipped}));equip.Name="EquipItem_"+chosen.InstanceId;equip.Disabled=_self.Dead||!chosen.Equipped&&_self.Level<chosen.RequiredLevel;dc.AddChild(equip);}
        else if(chosen.HealHp>0){var use=Ui.Button("使用药品",()=>Request?.Invoke(Op.UseItem,new UseItemRequest{InstanceId=chosen.InstanceId}));use.Name="UseItem_"+chosen.InstanceId;use.Disabled=_self.Dead||_self.Hp>=_self.MaxHp;dc.AddChild(use);}
        dc.AddChild(Ui.Wrap(chosen.Equipped?"已装备 · 属性已经生效":"物品可前往商铺出售",15,Ui.Muted));
    }
    private static bool IsEquipment(InventoryItem i)=>i.Kind is "weapon" or "armor" or "accessory";
    private static string KindName(string kind)=>kind switch{"weapon"=>"兵器","armor"=>"衣甲","accessory"=>"饰品","material"=>"锻造材料","consumable" or "potion"=>"药品",_=>"物品"};
    private static string ItemIcon(InventoryItem item)=>item.NativeItemId>0?item.IconAtlas+":"+item.IconSprite:item.Kind switch{"weapon"=>"icon_gongJiGuaiWu","armor"=>"icon_zhuangBeiSuoDingAnNiu","accessory"=>"icon_jianDingTuBiao","material"=>"icon_xiuLi",_=>"icon_sit"};
    private void RenderMaps()
    {
        if(_view is null||_self is null)return;Heading("山河驿路","回到营地安全区后可使用驿路；只开放原始资源完整迁移的地图");
        var filters=Ui.Row(_view);var search=Ui.Input("搜索地名");search.Text=_mapFilter;search.CustomMinimumSize=new Vector2(280,40);filters.AddChild(search);filters.AddChild(Ui.Button("查找",()=>{_mapFilter=search.Text.Trim();RenderSection();},new Vector2(84,40)));search.TextSubmitted+=_=>{_mapFilter=search.Text.Trim();RenderSection();};
        filters.AddChild(Ui.Button("刷新驿路",()=>{_mapRequested=false;RequestMaps();},new Vector2(112,40)));
        _view.AddChild(Ui.Label($"当前：{MapName(_self.MapId)}  ·  已开放 {_maps.Count} 处",17,Ui.Jade));
        if(_maps.Count==0){_view.AddChild(Ui.Wrap(_mapRequested?"驿使正在送来山河图…":"尚未收到地图列表，点击刷新驿路重试",18,Ui.Muted));return;}
        var grid=new GridContainer{Columns=2,SizeFlagsHorizontal=SizeFlags.ExpandFill};grid.AddThemeConstantOverride("h_separation",12);grid.AddThemeConstantOverride("v_separation",12);_view.AddChild(grid);
        var visible=_maps.Where(m=>_mapFilter==""||m.Name.Contains(_mapFilter,StringComparison.OrdinalIgnoreCase)).ToList();
        foreach(var map in visible)
        {
            var card=Ui.Card(grid,map.MapId==_self.MapId?Ui.Gold:null);var c=Ui.Column(card,0);var h=Ui.Row(c);h.AddChild(SourceIcons.View("icon_chuansong",30));h.AddChild(Ui.Label(map.Name,21,map.MapId==_self.MapId?Ui.Gold:Ui.TextColor));
            c.AddChild(Ui.Label($"建议等级 {map.RecommendedLevel}  ·  同图 {map.OnlinePlayers} 人",15,Ui.Muted));
            var current=map.MapId==_self.MapId;var locked=_self.Level<map.MinimumLevel;
            var b=Ui.Button(current?"当前所在":locked?$"需等级 {map.MinimumLevel}":_travelPending?"赶路中…":"启程前往",()=>{_travelPending=true;Request?.Invoke(Op.Travel,new TravelRequest{MapId=map.MapId});RenderSection();},new Vector2(0,38));
            b.Name="Travel_"+map.MapId;b.Disabled=current||locked||_travelPending||_self.Dead;c.AddChild(b);
        }
        if(visible.Count==0)_view.AddChild(Ui.Wrap("没有找到这个地名",18,Ui.Muted));
    }
}
