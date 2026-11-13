using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action<CombatTestState,CombatTestItemSnapshot,string>? CombatTestItemActionRequested;
    private CombatTestState? _combatItemsState;
    private SourcePrefabView? _combatItemsPanel;
    private readonly List<Button> _combatItemsButtons=[];
    private readonly List<Button> _combatItemsKeyboardButtons=[];
    private readonly List<Button> _combatItemsKeyboardEntryButtons=[];
    private readonly List<Button> _combatItemsTipButtons=[];
    private CombatTestItemSnapshot? _combatItemsTipItem;
    private Button? _combatItemsReturnFocus;
    private SourcePrefabView? _combatItemsReturnPanel;
    private CombatTestItemSnapshot? _combatItemsReturnItem;
    private long _combatItemsReturnEpoch;
    private long _combatItemsEpoch;
    private int _combatItemsPage;
    private bool _combatItemsBusy;
    private Button? _combatItemsNext,_combatItemsPrevious;
    public bool CombatTestItemsOpen=>GodotObject.IsInstanceValid(this)&&!IsQueuedForDeletion()&&Page=="adventure"&&_section=="combat-test-items"&&
        _modal is{} modal&&GodotObject.IsInstanceValid(modal)&&!modal.IsQueuedForDeletion()&&ModalOpen&&
        _combatItemsPanel is{} panel&&GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&ReferenceEquals(panel,_sourcePanel);
    public void CloseCombatTestItemsTop()
    {
        if(!CombatTestItemsOpen)return;
        if(_sourceItemTip is{} tip&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion())
        {CloseCombatTestItemDetails(tip,restoreFocus:true);return;}
        ResetCombatTestItems();
    }
    private void RetireCombatItemReturnFocus()
    {_combatItemsReturnFocus=null;_combatItemsReturnPanel=null;_combatItemsReturnItem=null;_combatItemsReturnEpoch=0;}
    private void CloseCombatTestItemDetails(SourcePrefabView tip,bool restoreFocus=false)
    {
        if(!ReferenceEquals(tip,_sourceItemTip)||!GodotObject.IsInstanceValid(tip)||tip.IsQueuedForDeletion())return;
        Button? target=null;
        if(restoreFocus&&!_combatItemsBusy&&_combatItemsReturnFocus is{} candidate&&GodotObject.IsInstanceValid(candidate)&&!candidate.IsQueuedForDeletion()&&candidate.IsInsideTree()&&!candidate.Disabled&&
            _combatItemsReturnPanel is{} panel&&CombatItemUiCurrent(panel,_combatItemsReturnEpoch)&&panel.IsAncestorOf(candidate)&&_combatItemsKeyboardButtons.Contains(candidate)&&
            _combatItemsState is{} state&&_combatItemsReturnItem is{} item&&state.Items.Contains(item))target=candidate;
        var focus=GetViewport().GuiGetFocusOwner();
        if(focus is not null)
        {
            if(ReferenceEquals(focus,tip)||tip.IsAncestorOf(focus))focus.ReleaseFocus();
            else target=null; // An unrelated current focus owner must not be displaced.
        }
        ResetCombatTestItemSelection();_sourceItemTip=null;_combatItemsTipButtons.Clear();RetireCombatItemReturnFocus();_combatItemsTipItem=null;tip.QueueFree();
        foreach(var button in _combatItemsKeyboardButtons)if(GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion())button.FocusMode=FocusModeEnum.All;
        foreach(var button in new[]{_combatItemsNext,_combatItemsPrevious})if(button is not null&&GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion())button.FocusMode=button.Disabled?FocusModeEnum.None:FocusModeEnum.All;
        if(target is not null&&GodotObject.IsInstanceValid(target)&&!target.IsQueuedForDeletion()&&target.IsVisibleInTree()&&!target.Disabled&&target.FocusMode==FocusModeEnum.All&&GetViewport().GuiGetFocusOwner() is null)target.GrabFocus();
    }
    public void ResetCombatTestItems()
    {
        bool close=CombatTestItemsOpen;
        ResetCombatTestRoleModel();ResetCombatTestItemSelection();
        _combatItemsEpoch++;_combatItemsState=null;_combatItemsPanel=null;_combatItemsButtons.Clear();_combatItemsKeyboardButtons.Clear();_combatItemsKeyboardEntryButtons.Clear();_combatItemsTipButtons.Clear();RetireCombatItemReturnFocus();_combatItemsTipItem=null;_combatItemsBusy=false;_combatItemsNext=null;_combatItemsPrevious=null;
        if(close)CloseModal();
    }
    public void ShowCombatTestItems(CombatTestState state)
    {
        if(Page!="adventure"||!CombatTestItemGate.ValidInventory(state))return;
        if(_combatItemsState?.CharacterId!=state.CharacterId||_combatItemsState?.Generation!=state.Generation)_combatItemsPage=0;
        _combatItemsState=state;RenderCombatTestItems();
    }
    // NEW synchronous focus entry for the existing inventory hotkeys. Never
    // defer this request: a later State reply must not steal newer user focus.
    public bool FocusCombatTestItemsForKeyboard(CombatTestState shown)
    {
        if(_combatItemsBusy||TextFocused||!ReferenceEquals(shown,_combatItemsState)||
            _combatItemsPanel is not{} panel||!CombatItemUiCurrent(panel,_combatItemsEpoch)||
            _sourceItemTip is{} tip&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion())return false;
        var target=_combatItemsKeyboardEntryButtons.FirstOrDefault(b=>GodotObject.IsInstanceValid(b)&&!b.IsQueuedForDeletion()&&
            b.IsInsideTree()&&panel.IsAncestorOf(b)&&b.IsVisibleInTree()&&!b.Disabled&&b.FocusMode==FocusModeEnum.All);
        if(target is null)return false;
        target.GrabFocus();return target.HasFocus();
    }
    public void ObserveCombatTestItems(CombatTestState state)
    {
        if(!CombatTestItemsOpen||_combatItemsState is not{} old)return;
        if(state.CharacterId!=old.CharacterId||state.Generation!=old.Generation){ResetCombatTestItems();return;}
        if(!CombatTestItemGate.ValidInventory(state)||state.Revision<old.Revision||state.ActorRevision<old.ActorRevision||state.PlayerRevision<old.PlayerRevision)
        {SetCombatTestItemsBusy(true);return;}
        bool changed=!old.Items.SequenceEqual(state.Items)||old.InventoryFreeCells!=state.InventoryFreeCells||old.InventoryWeight!=state.InventoryWeight||old.InventoryMaximumWeight!=state.InventoryMaximumWeight;
        _combatItemsState=state;
        if(changed)RenderCombatTestItems();
    }
    public void SetCombatTestItemsBusy(bool busy)
    {
        _combatItemsBusy=busy;
        RefreshCombatTestRoleModel();
        bool detailOpen=_sourceItemTip is{} activeTip&&GodotObject.IsInstanceValid(activeTip)&&!activeTip.IsQueuedForDeletion();
        foreach(var button in _combatItemsKeyboardButtons)if(GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion())button.FocusMode=detailOpen?FocusModeEnum.None:FocusModeEnum.All;
        foreach(var button in _combatItemsButtons)if(GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion())button.Disabled=busy;
        string reason="物品详情已失效，请重新选择。";
        bool allowed=!busy&&CombatTestItemsOpen&&_sourceItemTip is{} tip&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion()&&
            _combatItemsState is{} state&&_combatItemsTipItem is{} item&&state.Items.Contains(item)&&
            CombatTestItemGate.TryIntent(state,item.InstanceId,item.Generation,CombatTestItemGate.Action(item),DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),out _,out reason);
        void PageButton(Button? button,bool edge,string ready,string boundary)
        {
            if(button is null||!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion())return;
            button.Disabled=busy||edge;
            button.FocusMode=!detailOpen&&!button.Disabled?FocusModeEnum.All:FocusModeEnum.None;
            RefreshMobileCombatLiveHudHint(button,busy?"当前背包暂不可翻页，请等待状态确认。":edge?boundary:ready);
        }
        PageButton(_combatItemsNext,_combatItemsPage>=1,"下一页：扩展格61–64","已是末页：扩展格61–64");
        PageButton(_combatItemsPrevious,_combatItemsPage<=0,"上一页：扩展格31–60","已是第一页：扩展格31–60");
        foreach(var button in _combatItemsTipButtons)if(GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion())
        {
            button.Disabled=!allowed;
            RefreshMobileCombatLiveHudHint(button,busy?"当前物品操作暂停，请等待服务端状态确认。":allowed?"":reason);
        }
    }
    private bool CombatItemUiCurrent(SourcePrefabView panel,long epoch)=>CombatTestItemsOpen&&ReferenceEquals(panel,_combatItemsPanel)&&epoch==_combatItemsEpoch;
    private static IEnumerable<Button> CombatItemButtons(Control root)=>Tree(root).OfType<Button>();
    private void RenderCombatTestItems()
    {
        if(_combatItemsState is not{} state)return;
        ResetCombatTestItemSelection();long epoch=++_combatItemsEpoch;_combatItemsButtons.Clear();_combatItemsKeyboardButtons.Clear();_combatItemsKeyboardEntryButtons.Clear();_combatItemsTipButtons.Clear();RetireCombatItemReturnFocus();_combatItemsTipItem=null;_combatItemsNext=null;_combatItemsPrevious=null;
        var panel=OpenRetainedPanel("LegacyRoleBagForm","combat-test-items",exclusiveTextureLifetime:true);_combatItemsPanel=panel;
        foreach(var (_,button) in panel.Buttons()){button.Disabled=true;button.TooltipText="此原入口未接测试服务";}
        foreach(string name in new[]{"$CloseBtn","$closeBtn"})foreach(var close in panel.Objects(name))foreach(var button in CombatItemButtons(close))
        {button.Disabled=false;button.Name="CombatTestBagClose";button.TooltipText="关闭测试背包";}
        foreach(string name in new[]{"$MaIntensify","$ma","$hideFashion?","$sfx","$moneyPageObj?","$moneyPageTgt","$ManuallevelupBtn"})panel.SetVisible(name,false);
        foreach(string name in new[]{"$dollarTxt","$glodTxt","$silverTxt","$copperTxt","$bindGoldTxt","$NeedExpLabel","$PresentExpLabel"})panel.SetText(name,"—");
        foreach(var grid in panel.Objects("$bagGrid?"))
        {
            var template=panel.GridTemplate(grid)??throw new InvalidDataException("combat_test_original_bag_template_missing");template.Visible=false;
            bool secondary=grid.GetParent()?.GetParent()==panel.Object("$SubBagForm?");int offset=secondary?30+_combatItemsPage*30:0,count=30;
            var cell=panel.GridCell(grid);
            for(int index=0;index<count;index++)
            {
                var slot=panel.CloneSubtree(template,grid);slot.Position=new(index%5*cell.X,index/5*cell.Y);slot.SetMeta("combat_bag_cell",offset+index);
                bool locked=offset+index>=64;
                var item=locked?null:state.Items.SingleOrDefault(i=>i.BagCell==offset+index);
                foreach(string name in new[]{"$lock","$don","$careerLimitObj","$attLimitObj","$bindObj","$flag","select","$quality","$icon"})VisibleIn(slot,name,false);
                // Keep the original 30-cell page shape. Locked presentation grants no new capacity.
                VisibleIn(slot,"$lock",locked);
                VisibleIn(slot,"$itemObj",item is not null);TextIn(slot,"$num",item?.Quantity.ToString()??"");VisibleIn(slot,"$num",item?.Quantity>1);
                foreach(var button in CombatItemButtons(slot))
                {button.Disabled=item is null;if(locked)button.TooltipText="此格未开放：测试背包容量为64格。";}
                if(item is not null)BindCombatTestItem(panel,slot,item,epoch,"CombatTestBagItem_");
                if(!locked)BindCombatTestBagMove(panel,slot,offset+index,epoch);
            }
        }
        panel.SetText("$pageLbl",(_combatItemsPage+1).ToString());
        void Page(int value)
        {
            if(!CombatItemUiCurrent(panel,epoch)||_combatItemsBusy||_sourceItemTip is{} activeTip&&GodotObject.IsInstanceValid(activeTip)&&!activeTip.IsQueuedForDeletion())return;
            var shown=_combatItemsState;
            var focus=GetViewport().GuiGetFocusOwner();
            bool restore=focus is not null&&(ReferenceEquals(focus,_combatItemsNext)||ReferenceEquals(focus,_combatItemsPrevious));
            bool forward=value>_combatItemsPage;
            _combatItemsPage=value;RenderCombatTestItems();
            // NEW Godot continuity for an already focused original page button,
            // including mouse focus. Never defer or displace a newer focus owner.
            if(!restore||shown is null||!ReferenceEquals(shown,_combatItemsState)||_combatItemsBusy||
                _combatItemsPanel is not{} currentPanel||!CombatItemUiCurrent(currentPanel,epoch+1)||
                _sourceItemTip is{} currentTip&&GodotObject.IsInstanceValid(currentTip)&&!currentTip.IsQueuedForDeletion()||
                GetViewport().GuiGetFocusOwner() is not null)return;
            bool Available(Button? b)=>b is not null&&GodotObject.IsInstanceValid(b)&&!b.IsQueuedForDeletion()&&
                b.IsInsideTree()&&currentPanel.IsAncestorOf(b)&&b.IsVisibleInTree()&&!b.Disabled&&b.FocusMode==FocusModeEnum.All;
            var preferred=forward?_combatItemsNext:_combatItemsPrevious;
            var reverse=forward?_combatItemsPrevious:_combatItemsNext;
            var target=Available(preferred)?preferred:Available(reverse)?reverse:null;
            target?.GrabFocus();
        }
        _combatItemsNext=panel.Bind("$pageNext",()=>Page(1),"CombatTestBagNext");
        _combatItemsPrevious=panel.Bind("$pagePervious",()=>Page(0),"CombatTestBagPrevious");
        foreach(var button in new[]{_combatItemsNext,_combatItemsPrevious})if(button is not null)
        {
            button.AddThemeStyleboxOverride("focus",new StyleBoxFlat{DrawCenter=false,BorderColor=Ui.Gold,BorderWidthLeft=4,BorderWidthRight=4,BorderWidthTop=4,BorderWidthBottom=4});
            RefreshMobileCombatLiveHudHint(button,"",presentationBlocked:()=>!CombatItemUiCurrent(panel,epoch),showWhenDisabled:true);
        }
        // NEW GS test slots are explicitly projected onto the original controls.
        // Slot3 shoes uses the authored trousers control. Verified original icon
        // presentation is separate from server item identity and actor models.
        if(panel.Object("$EquipGrid?") is{} equipment)foreach(var slot in equipment.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_name")))
        {
            int id=slot.GetMeta("unity_name").AsString() switch{"kuijia"=>1,"wuqi"=>2,"kuzi"=>3,"toukui"=>4,"jiezi"=>5,_=>0};
            VisibleIn(slot,"$icon",false);VisibleIn(slot,"$bgCover",false);
            foreach(var button in CombatItemButtons(slot))button.Disabled=true;
            if(id>0&&state.Items.SingleOrDefault(i=>i.EquipmentSlot==id) is{} item)BindCombatTestItem(panel,slot,item,epoch,"CombatTestEquippedItem_");
            if(id>0)BindCombatTestEquipmentDrop(panel,slot,id,epoch);
        }
        panel.AddChild(new CombatTestInventoryCapacityView(state,()=>CombatItemUiCurrent(panel,epoch),
            ()=>_sourceItemTip is{} activeTip&&GodotObject.IsInstanceValid(activeTip)&&!activeTip.IsQueuedForDeletion()));
        BindCombatTestBagOrder(panel,epoch);
        BindCombatTestUnequipAll(panel,epoch);
        BindCombatTestFillEmpty(panel,epoch);
        BindCombatTestRoleModel(panel,state,epoch);
        SetCombatTestItemsBusy(_combatItemsBusy);
    }
    private void BindCombatTestItem(SourcePrefabView panel,Control slot,CombatTestItemSnapshot item,long epoch,string prefix)
    {
        var icon=CombatTestItemIcons.Get(item,out var iconDiagnostic);
        SpriteIn(slot,"$icon",icon);VisibleIn(slot,"$icon",icon is not null);
        // NEW keyboard selection uses the authored direct collider, never the hidden lock child.
        var keyboardButton=slot.GetChildren().OfType<Button>().FirstOrDefault(b=>b.Size.X>0&&b.Size.Y>0);
        string comparison=CombatTestEquipmentComparisonText.Build(_combatItemsState,item,CombatTestEquipmentAppearance.DisplayName);
        bool keyboardSourceDetails=CombatTestSourceEquipmentStats.Describe(item).Length>0;
        int alias=0;
        foreach(var button in CombatItemButtons(slot))
        {
            button.Name=prefix+item.InstanceId+(alias++==0?"":"_Icon");button.Disabled=false;button.MouseFilter=MouseFilterEnum.Stop;button.FocusMode=ReferenceEquals(button,keyboardButton)?FocusModeEnum.All:FocusModeEnum.None;
            if(ReferenceEquals(button,keyboardButton))
            {
                _combatItemsKeyboardButtons.Add(button);
                if(keyboardSourceDetails)_combatItemsKeyboardEntryButtons.Add(button);
                button.AddThemeStyleboxOverride("focus",new StyleBoxFlat{DrawCenter=false,BorderColor=Ui.Gold,BorderWidthLeft=4,BorderWidthRight=4,BorderWidthTop=4,BorderWidthBottom=4});
            }
            button.TooltipText=$"{CombatTestEquipmentAppearance.DisplayName(item)}\nGS {item.Genre}/{item.Detail}/{item.Particular} · 实例 {item.InstanceId}/{item.Generation}"+
                (item.EquipmentSlot==3?"\nNEW 测试鞋位复用原裤位控件":"")+"\n"+iconDiagnostic;
            if(ReferenceEquals(button,keyboardButton)&&comparison.Length>0)
                RefreshMobileCombatLiveHudHint(button,comparison,presentationBlocked:()=>_combatItemsBusy||!CombatItemUiCurrent(panel,epoch)||
                    _combatItemsState is not{} current||!current.Items.Contains(item)||
                    _sourceItemTip is{} tip&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion());
            // A read-only keyboard selection opens on key-down, so a later
            // periodic State read cannot cancel it between down and up.
            // Retire the native Pressed path until a genuine mouse-down;
            // AcceptEvent alone is not relied on to prevent duplicate signals.
            bool keyboardPressRetired=false;
            button.GuiInput+=input=>
            {
                if(input is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:true})keyboardPressRetired=false;
                if(!keyboardSourceDetails||input is not InputEventKey{Pressed:true} key||!key.IsAction("ui_accept",exactMatch:true)||
                    !ReferenceEquals(button,keyboardButton)||!button.HasFocus())return;
                keyboardPressRetired=true;button.AcceptEvent();
                if(key.Echo||_combatItemsBusy||!CombatItemUiCurrent(panel,epoch)||
                    _combatItemsState is not{} current||!current.Items.Contains(item)||
                    _sourceItemTip is{} activeTip&&GodotObject.IsInstanceValid(activeTip)&&!activeTip.IsQueuedForDeletion())return;
                OpenCombatTestItem(panel,item,epoch,button,keyboardActivation:true,selectionCell:keyboardButton);
            };
            button.Pressed+=()=>
            {
                if(keyboardPressRetired)return;
                if(!_combatItemsBusy&&CombatItemUiCurrent(panel,epoch))
                    OpenCombatTestItem(panel,item,epoch,ReferenceEquals(button,keyboardButton)&&button.HasFocus()?button:null,selectionCell:keyboardButton);
            };
            _combatItemsButtons.Add(button);
        }
        if(icon is not null)return; // Keep the authored icon clear; name stays in tooltip and details.
        // Legacy slot parents intentionally have zero size. Bind to the actual
        // direct authored collider rectangle without moving or resizing it.
        var authored=slot.GetChildren().OfType<Button>().FirstOrDefault(b=>b.Size.X>0&&b.Size.Y>0)
            ??throw new InvalidDataException("combat_test_original_item_rectangle_missing");
        var label=new Label{Name="CombatTestOwnedItemName",Text=CombatTestEquipmentAppearance.DisplayName(item)+"\n缺图",MouseFilter=MouseFilterEnum.Ignore,
            HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,AutowrapMode=TextServer.AutowrapMode.Arbitrary,
            ClipText=true,MaxLinesVisible=3,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis,ZAsRelative=false,
            ZIndex=Math.Min(4000,Tree(slot).OfType<CanvasItem>().Select(c=>c.ZIndex).DefaultIfEmpty(0).Max()+1)};
        label.AddThemeFontSizeOverride("font_size",18);label.AddThemeColorOverride("font_color",Ui.Gold);label.AddThemeColorOverride("font_outline_color",Colors.Black);label.AddThemeConstantOverride("outline_size",3);
        slot.AddChild(label);label.Position=authored.Position;label.Size=authored.Size;
    }
    private void OpenCombatTestItem(SourcePrefabView panel,CombatTestItemSnapshot item,long epoch,Button? focusOrigin=null,bool keyboardActivation=false,Control? selectionCell=null)
    {
        if(_combatItemsState is not{} state||!state.Items.Contains(item))return;
        var returnFocus=focusOrigin is not null&&GodotObject.IsInstanceValid(focusOrigin)&&!focusOrigin.IsQueuedForDeletion()&&focusOrigin.HasFocus()&&_combatItemsKeyboardButtons.Contains(focusOrigin)?focusOrigin:null;
        // Detail navigation is modal; background item cells must not receive keyboard selection.
        foreach(var button in _combatItemsKeyboardButtons)if(GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion())button.FocusMode=FocusModeEnum.None;
        foreach(var button in new[]{_combatItemsNext,_combatItemsPrevious})if(button is not null&&GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion())button.FocusMode=FocusModeEnum.None;
        if(_sourceItemTip is{} old&&GodotObject.IsInstanceValid(old))old.QueueFree();
        _combatItemsTipButtons.Clear();RetireCombatItemReturnFocus();_combatItemsTipItem=item;
        if(returnFocus is not null){_combatItemsReturnFocus=returnFocus;_combatItemsReturnPanel=panel;_combatItemsReturnEpoch=epoch;_combatItemsReturnItem=item;}
        var tip=SourcePrefabView.Create(_modal,"LegacyItemTips",exclusiveTextureLifetime:true);_sourceItemTip=tip;
        tip.ShowRoot();tip.SetLegacyLayerOffset(1500);tip.MouseFilter=MouseFilterEnum.Stop;
        if(selectionCell is not null)SelectCombatTestItemCell(panel,selectionCell,item,epoch,tip);
        var back=tip.Bind("$closeBg",()=>
        {
            if(!CombatItemUiCurrent(panel,epoch)||!ReferenceEquals(tip,_sourceItemTip)||
                !GodotObject.IsInstanceValid(tip)||tip.IsQueuedForDeletion())return;
            CloseCombatTestItemDetails(tip,restoreFocus:true);
        },"CombatTestItemDetailsBack")??throw new InvalidDataException("combat_test_item_details_close_missing");
        back.Disabled=false;back.TooltipText="返回测试背包（不使用或变更物品）";
        tip.SetText("$itemName",CombatTestEquipmentAppearance.DisplayName(item));tip.SetText("$itemClass",item.Genre==0?"测试装备":"测试药品");
        tip.SetText("$itemDurable","—");tip.SetText("$itemCount_Bag",state.Items.Where(i=>i.BagCell>=0&&i.Genre==item.Genre&&i.Detail==item.Detail&&i.Particular==item.Particular).Sum(i=>(long)i.Quantity).ToString());tip.SetText("$itemCount_Bank","—");tip.SetText("$itemStack",$"{item.Quantity}/{item.MaximumStack}");
        tip.SetText("$itemFlagInfo",item.EquipmentSlot>0?$"NEW 服务器装备槽 {item.EquipmentSlot}":"服务器背包");
        string location=item.EquipmentSlot>0?$"NEW 装备槽 {item.EquipmentSlot}"+(item.EquipmentSlot==3?"（鞋位，复用原裤控件）":""):item.BagCell<30?$"主背包第 {item.BagCell+1} 格":$"扩展背包第 {(item.BagCell-30)/30+1} 页，第 {(item.BagCell-30)%30+1} 格（总第 {item.BagCell+1} 格）";
        string sourceStats=CombatTestSourceEquipmentStats.Describe(item);
        tip.SetText("$itemDes",sourceStats+CombatTestSourceItemDescription.Get(item)+$"当前快照位置：{location}\nGS {item.Genre}/{item.Detail}/{item.Particular}\n需要等级 {item.RequiredLevel} · 负重 {item.Weight}\n"+
            (item.Genre==1?$"恢复最大气血 {item.HpRestorePercent}% / 内力 {item.ManaRestorePercent}%\nNEW 测试药，服务器判定冷却与消耗":CombatTestEquipmentAppearance.Description(item)));
        foreach(string name in new[]{"$gold","$sliver","$coin"})tip.SetText(name,"—");
        foreach(string name in new[]{"$miJiAttr","$LinshiEquipInfo"})tip.SetVisible(name,false);
        var icon=CombatTestItemIcons.Get(item,out var iconDiagnostic);
        SpriteIn(tip,"$itemIcon",icon);tip.SetVisible("$itemIcon",icon is not null);
        if(SourcePrefabView.ChildComponent<SourcePrefabImage>(tip,"$itemIcon") is{} image)image.TooltipText=iconDiagnostic;
        if(icon is null)tip.SetText("$itemFlagInfo",(item.EquipmentSlot>0?$"NEW 服务器装备槽 {item.EquipmentSlot}":"服务器背包")+" · "+iconDiagnostic);
        var grid=tip.Object("$btnGrid?")??throw new InvalidDataException("combat_test_original_item_actions_missing");
        var template=tip.GridTemplate(grid)??grid.GetChildren().OfType<Control>().First(c=>c.HasMeta("unity_name"));template.Visible=false;
        string action=CombatTestItemGate.Action(item);if(action.Length==0)return;
        var row=tip.CloneSubtree(template,grid);TextIn(row,"$name",action=="equip"?"装备":action=="unequip"?"卸下":"使用");
        bool allowed=CombatTestItemGate.TryIntent(state,item.InstanceId,item.Generation,action,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),out _,out var reason);
        foreach(var button in CombatItemButtons(row))
        {
            button.Name="CombatTestItemAction_"+item.InstanceId;button.MouseFilter=MouseFilterEnum.Stop;button.FocusMode=FocusModeEnum.None;
            button.Disabled=_combatItemsBusy||!allowed;
            RefreshMobileCombatLiveHudHint(button,reason,presentationBlocked:()=>!CombatItemUiCurrent(panel,epoch)||
                !ReferenceEquals(tip,_sourceItemTip)||!GodotObject.IsInstanceValid(tip)||tip.IsQueuedForDeletion(),showWhenDisabled:true);
            button.Pressed+=()=>
            {
                if(_combatItemsBusy||!CombatItemUiCurrent(panel,epoch)||!ReferenceEquals(tip,_sourceItemTip)||_combatItemsState is not{} current||
                    !current.Items.Contains(item)||!CombatTestItemGate.TryIntent(current,item.InstanceId,item.Generation,action,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),out _,out _))return;
                SetCombatTestItemsBusy(true);ResetCombatTestItemSelection();tip.QueueFree();_sourceItemTip=null;_combatItemsTipButtons.Clear();RetireCombatItemReturnFocus();_combatItemsTipItem=null;
                CombatTestItemActionRequested?.Invoke(current,item,action);
            };
            _combatItemsTipButtons.Add(button);
            // Busy refresh also retains the current server/item availability;
            // the signal independently rechecks it immediately before dispatch.
        }
        SetCombatTestItemsBusy(_combatItemsBusy);
        if(sourceStats.Length>0)CombatTestItemDescriptionScroll.Attach(tip,keyboardOrigin:keyboardActivation&&returnFocus is not null);
    }
}

