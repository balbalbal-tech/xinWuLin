using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action<StarterStoryMenu>? OrdinaryStorageOpenRequested;
    public event Action<OrdinaryStorageState,OrdinaryStorageItem,bool>? OrdinaryStorageTransferRequested;
    public event Action? OrdinaryStorageCloseRequested;
    private SourcePrefabView? _storagePanel;
    private OrdinaryStorageState? _storageUiState;
    private bool _storageUiBusy,_storageUiFresh,_storageRendering;
    private int _storageBagPage,_storageRenderedPage=-1;
    private long _storageRenderEpoch;
    private string _storageUiNotice="";
    private readonly List<StorageCell> _storageCells=[];
    private Label? _storageStatusLabel,_storageBagPageLabel;
    private Button? _storageBagNext,_storageBagPrevious;
    private sealed record StorageCell(Control Root,Button Button,Label Text,bool Warehouse,int Index,bool Expansion)
    {public Action? Callback;public long GestureEpoch;}
    public bool OrdinaryStorageOpen=>_section=="ordinary-storage"&&(WantedEnvelopeProbeOnly||_modal?.Visible==true);
    public string OrdinaryStorageText{get;private set;}="";
    public int OrdinaryStorageBagPage=>_storageBagPage;
    public void OpenOrdinaryStorage()
    {
        if(Page!="adventure")return;
        _storageRendering=true;
        try
        {
            ResetStorageSortPreview();
            _storageBagPage=0;_storageCells.Clear();ClearStorageSelection();ResetStorageSearch();_storageSearchInput=null;_storageSearchNext=null;
            if(WantedEnvelopeProbeOnly){CloseModal();_section="ordinary-storage";return;}
            var p=OpenRetainedPanel("LegacyWarehouseForm","ordinary-storage");_storagePanel=p;p.SetLegacyLayerOffset(1500);
            // All unsupported source actions remain inert, including original currency in/out.
            foreach(var (_,button)in p.Buttons()){button.Disabled=true;button.TooltipText="原版入口尚未恢复；本次只开放NEW物品存取";if(button.GetParent() is Control c)c.Modulate=new Color(.45f,.45f,.45f);}
            foreach(var numeric in SourcePrefabView.Descendants(p).OfType<Label>().Where(l=>long.TryParse(l.Text,out _)))SourcePrefabView.SetSourceText(numeric,"—");
            // Preserve this source title's actual200x60 rectangle. The general
            // shrink adapter had captured Godot's expanded initial minimum, so
            // retire only its callback before applying the original one-line box.
            foreach(var title in SourcePrefabView.Descendants(p).OfType<Label>().Where(l=>l.GetParent().HasMeta("unity_file_id")&&l.GetParent().GetMeta("unity_file_id").AsString()=="1039389347791174"))
            {
                foreach(var binding in title.GetSignalConnectionList(Control.SignalName.MinimumSizeChanged))title.Disconnect(Control.SignalName.MinimumSizeChanged,binding["callable"].AsCallable());
                title.AutowrapMode=TextServer.AutowrapMode.Off;title.ClipText=true;title.Size=new Vector2(200,60);
            }
            foreach(var input in SourcePrefabView.Descendants(p).OfType<LineEdit>()){input.Editable=false;input.MouseFilter=MouseFilterEnum.Ignore;}
            foreach(string name in new[]{"$SettingPasswordForm?","$InputPasswordForm?","$ResetPasswordForm?","$bank"})p.SetVisible(name,false);
            foreach(string name in new[]{"$glodTxt","$silverTxt","$copperTxt","$dollarTxt","$pageText"})
                foreach(var field in p.Objects(name))if(FirstLabel(field)is {} label)SourcePrefabView.SetSourceText(label,"—");
            foreach(var close in p.Objects("$CloseBtn"))if(FirstButton(close)is {} button)
            {button.Disabled=false;button.Name="OrdinaryStorageClose";button.TooltipText="关闭储物箱";close.Modulate=Colors.White;}
            foreach(var grid in p.Objects("$bagGrid?"))
            {
                bool warehouse=HasSourceAncestor(grid,"$WarehouseBagForm?"),expansion=HasSourceAncestor(grid,"$SubBagForm?");
                var template=p.GridTemplate(grid)??throw new InvalidDataException("warehouse_source_template_missing");template.Visible=false;
                var cell=p.GridCell(grid);if(cell!=new Vector2(92,92))throw new InvalidDataException("warehouse_source_grid_geometry");
                int count=warehouse?35:30;
                for(int index=0;index<count;index++)
                {
                    var slot=p.CloneSubtree(template,grid);slot.Position=new(index%5*cell.X,index/5*cell.Y);
                    slot.Name=(warehouse?"OrdinaryWarehouseCell_":expansion?"OrdinaryExpansionCell_":"OrdinaryBagCell_")+index;
                    foreach(string hidden in new[]{"$lock","$don","$careerLimitObj","$attLimitObj","$bindObj","$flag","select","$quality","$icon","$num","Sprite"})VisibleIn(slot,hidden,false);
                    var button=FirstButton(slot)??throw new InvalidDataException("warehouse_source_item_collider_missing");
                    button.Name=(warehouse?"OrdinaryStorageWithdrawSlot_":expansion?"OrdinaryStorageSecondarySlot_":"OrdinaryStorageDepositSlot_")+index;
                    var label=StorageNewLabel(button,"OrdinaryStorageItemName",Vector2.Zero,button.Size,24);
                    label.HorizontalAlignment=HorizontalAlignment.Center;label.VerticalAlignment=VerticalAlignment.Center;
                    var bound=new StorageCell(slot,button,label,warehouse,index,expansion);_storageCells.Add(bound);
                    button.ButtonDown+=()=>bound.GestureEpoch=_storageRenderEpoch;
                    if(!warehouse||index<24){button.FocusMode=FocusModeEnum.All;BindStorageCellKeys(bound);}
                }
            }
            if(p.Object("$WarehouseBagForm?")is {} box)
                _storageStatusLabel=StorageNewLabel(box,"OrdinaryStorageNewPolicy",new(-250,449),new(510,77),22);
            if(p.Object("$MainBagForm?")is {} bag)
            {
                StorageNewLabel(bag,"OrdinaryStorageNewBagHint",new(-250,449),new(194,77),22).Text="NEW 行囊1–30格\n选中后另行确认";
                BindStorageSortPreview(p,bag);BindStoragePairSuggestion(p,bag);
            }
            if(p.Object("$SubBagForm?")is {} expansionRoot)
            {
                expansionRoot.TooltipText="显示已有64格行囊；不提供购买扩容或解锁功能";
                _storageBagPageLabel=StorageNewLabel(expansionRoot,"OrdinaryStorageExistingBagNotice",new(-250,345),new(500,68),21);
            }
            _storageBagNext=p.Bind("$pageNext",()=>ChangeOrdinaryStorageBagPage(1),"OrdinaryStorageBagNext");
            _storageBagPrevious=p.Bind("$pagePervious",()=>ChangeOrdinaryStorageBagPage(-1),"OrdinaryStorageBagPrevious");
            foreach(var button in new[]{_storageBagNext,_storageBagPrevious})if(button?.GetParent() is Control owner)owner.Modulate=Colors.White;
            BindStorageSelection(p);BindStorageSearch(p);BindStorageBagMove(p);
            ShowOrdinaryStorage(null,false,false,"");
        }
        finally{_storageRendering=false;}
    }
    private static bool HasSourceAncestor(Node node,string name)
    {for(Node? n=node;n is not null;n=n.GetParent())if(n.HasMeta("unity_name")&&n.GetMeta("unity_name").AsString()==name)return true;return false;}
    private static Label StorageNewLabel(Control parent,string name,Vector2 position,Vector2 size,int fontSize)
    {
        int depth=new[]{parent}.Concat(SourcePrefabView.Descendants(parent)).OfType<CanvasItem>().Select(c=>c.ZIndex).DefaultIfEmpty(1500).Max();
        var label=new Label{Name=name,Position=position,Size=size,MouseFilter=MouseFilterEnum.Ignore,AutowrapMode=TextServer.AutowrapMode.Arbitrary,ZAsRelative=false,ZIndex=Math.Min(4000,depth+1)};
        label.AddThemeFontSizeOverride("font_size",fontSize);label.AddThemeColorOverride("font_color",Ui.Gold);label.AddThemeColorOverride("font_outline_color",Colors.Black);label.AddThemeConstantOverride("outline_size",4);parent.AddChild(label);return label;
    }
    public void ChangeOrdinaryStorageBagPage(int delta)
    {
        if(!OrdinaryStorageOpen||_storageUiBusy)return;
        _storageBagPage=Math.Clamp(_storageBagPage+Math.Sign(delta),0,1);
        ShowOrdinaryStorage(_storageUiState,_storageUiBusy,_storageUiFresh,_storageUiNotice);
    }
    private void StorageItemPressed(StorageCell cell,OrdinaryStorageState? context,OrdinaryStorageItem? item,long epoch)
    {
        if(_storageArrange){StorageBagMoveCellPressed(cell,context,item,epoch);return;}
        long gesture=cell.GestureEpoch;cell.GestureEpoch=0;
        if(!OrdinaryStorageOpen||_storageUiBusy||!_storageUiFresh||epoch!=_storageRenderEpoch||gesture!=0&&gesture!=epoch||
            context is null||!ReferenceEquals(context,_storageUiState)||item is null||item.Quantity!=1||
            !(cell.Warehouse?context.Stored:context.Depositable).Contains(item))return;
        if(!StorageSelectionPanelCurrent(_storagePanel)||!_storageCells.Contains(cell)||
            !GodotObject.IsInstanceValid(cell.Button)||cell.Button.IsQueuedForDeletion()||cell.Button.Disabled)return;
        _storageArrangeGesture++;_bandageDiscardArmed=null;
        _storageSelection=OrdinaryStorageSelection.Capture(context,item,!cell.Warehouse,_storageBagPage,epoch);
        ShowOrdinaryStorage(_storageUiState,_storageUiBusy,_storageUiFresh,_storageUiNotice);
    }
    public void ShowOrdinaryStorage(OrdinaryStorageState? state,bool busy,bool fresh,string notice)
    {
        if(!ReferenceEquals(_storageUiState,state)||busy||!fresh)ClearStorageBagMoveCells();
        ObserveStorageSearchOwner(state);
        if(!ReferenceEquals(_storageUiState,state)||busy||!fresh)_storageSearchIndex=0;
        bool rebind=!ReferenceEquals(_storageUiState,state)||_storageRenderedPage!=_storageBagPage;
        if(rebind){_storageRenderEpoch++;_storageRenderedPage=_storageBagPage;}
        if(rebind||busy||!fresh)ClearStorageSelection();
        _storageUiState=state;_storageUiBusy=busy;_storageUiFresh=fresh;_storageUiNotice=notice;
        string status=busy?"等待服务器确认…":notice=="点击行囊物品存入，点击箱中物品取出"?"选择物品，再确认存入 / 取出":notice.Length>0?notice:!fresh?"正在同步…":"选择物品，再确认存入 / 取出";
        OrdinaryStorageText=OrdinaryStorageCapacityText.Header(state,busy,fresh)+$"\n{status}";
        if(!OrdinaryStorageOpen||_storagePanel is not {} p||!GodotObject.IsInstanceValid(p))return;
        if(_storageStatusLabel is not null){_storageStatusLabel.Text=OrdinaryStorageText;_storageStatusLabel.TooltipText=OrdinaryStorageText+"\n原版布局35格，NEW仅开放24格。数量来自上次服务器回包；负重与最终存取仍由服务器核对。";}
        if(_storageBagPageLabel is not null)_storageBagPageLabel.Text=$"已有行囊第{(_storageBagPage==0?"31–60":"61–64")}格 · 选择物品，再确认存入\n扩容/解锁功能尚未开放";
        p.SetText("$pageLbl",($"{_storageBagPage+1} / 2"));
        if(_storageBagNext is not null)_storageBagNext.Disabled=busy||_storageBagPage==1;
        if(_storageBagPrevious is not null)_storageBagPrevious.Disabled=busy||_storageBagPage==0;
        foreach(var cell in _storageCells)
        {
            if(cell.Warehouse&&cell.Index==24){RenderStorageArrangeButton(cell);continue;}
            int slot=cell.Warehouse||!cell.Expansion?cell.Index:30+_storageBagPage*30+cell.Index;
            bool unavailable=slot>=(cell.Warehouse?24:64);
            var item=unavailable||state is null?null:(cell.Warehouse?state.Stored:state.BagItems).SingleOrDefault(i=>i.Slot==slot);
            VisibleIn(cell.Root,"$itemObj",item is not null);VisibleIn(cell.Root,"$icon",false);
            VisibleIn(cell.Root,"select",item is not null&&_storageSelection is {} selected&&
                selected.Matches(state,_storageBagPage,_storageRenderEpoch)&&selected.Deposit!=cell.Warehouse&&ReferenceEquals(selected.Item,item));
            cell.Root.Modulate=Colors.White;
            foreach(var background in cell.Root.GetChildren().OfType<SourcePrefabImage>())background.Modulate=unavailable?new Color(.35f,.35f,.35f):Colors.White;
            if(rebind||cell.Callback is null)
            {
                if(cell.Callback is not null)cell.Button.Pressed-=cell.Callback;
                long epoch=_storageRenderEpoch;var context=state;var boundItem=item;
                cell.Callback=()=>StorageItemPressed(cell,context,boundItem,epoch);cell.Button.Pressed+=cell.Callback;
            }
            bool eligible=_storageArrange?!cell.Warehouse&&state is not null&&(item is not null?state.BagMoveEligibleInstances.Contains(item.InstanceId):state.BagEmptyMoveEligibleCells.Contains(slot)&&state.BagEmptyMoveRevision<OrdinaryBagEmptyMoveRules.MaximumReceipts):item is not null&&(cell.Warehouse||state!.Depositable.Contains(item));
            cell.Button.Disabled=busy||!fresh||unavailable||!eligible;
            cell.Text.Text=unavailable?"未开放":item is null?(_storageArrange&&eligible?"见证空格":""):item.Name+(item.Quantity>1?$"\n×{item.Quantity}":"");cell.Text.Visible=true;
            cell.Button.TooltipText=unavailable?(cell.Warehouse?"NEW临时规则仅开放前24格；此原版格子暂不可用":"当前不可用"):item is null?(_storageArrange&&eligible?"NEW 仅此刚腾空格有紧接上次已保存操作的证据，可确认移入":"空格暂无完整见证，不可移入；可使用已有两件交换") :
                item.Name+"\n"+(_storageArrange&&!eligible?"需先从仓库取回且来源可追溯；原starter武器缺装备位置历史，不支持整理":!eligible?"此物品/堆叠暂不支持存取":cell.Warehouse?"选择后确认取回行囊":"选择后确认存入储物箱")+$" · 数量{item.Quantity}\n焦点格可按方向键定位；Enter/Space仅选择，仍需另行确认\nNEW物品控制器 · 服务端确认后生效";
            if(item is not null&&StorageVerifiedIcon(item)is {} icon)
            {VisibleIn(cell.Root,"$icon",true);SpriteIn(cell.Root,"$icon",SourceIcons.Get(icon));cell.Text.Visible=false;
                TextIn(cell.Root,"$num",item.Quantity.ToString());VisibleIn(cell.Root,"$num",item.Quantity>1);}
        }
        RefreshStorageSelection();RefreshStorageSearch();RefreshBandageDiscard();RefreshStorageSortPreview();RefreshStoragePairSuggestion();
    }
    private static string? StorageVerifiedIcon(OrdinaryStorageItem item)=>(item.Genre,item.Detail,item.Particular,item.SourceCatalogSha256) switch
    {
        (1,1,1,"fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812")=>"UI_Item:food_001a0",
        (2,1,2,"3862333bd45c21529acbd49ae43374566fee5c05f1d4409010484708798decc3")=>"UI_Item:coll_002a0",
        // Display-only reuse of already verified icons; admission is server owned.
        (0,103,2,"d9269305cd623071ce0852f6140d8c703a05f1a49e1c582278a80dfbec8de439")=>"UI_Item:man1_cap_002a0",
        (0,103,38,"d9269305cd623071ce0852f6140d8c703a05f1a49e1c582278a80dfbec8de439")=>"UI_Item:fm1_cap_002a0",
        _=>null
    };
    private void OrdinaryStorageModalClosing()
    {
        if(_storageRendering||_section!="ordinary-storage")return;
        ResetStorageSortPreview();
        _storageRendering=true;
        try{_section="";OrdinaryStorageCloseRequested?.Invoke();}
        finally{_storageRendering=false;}
    }
    public void ResetOrdinaryStorage()
    {
        bool previous=_storageRendering;_storageRendering=true;
        try{ResetStorageSortPreview();_storageEmptyMoveUnknown=_storageEmptyMoveCanCheck=false;_bandageDiscardButton=null;_bandageDiscardArmed=null;_bandageDiscardUnknown=false;_storageArrange=false;ClearStorageBagMoveCells();ClearStorageSelection();ResetStorageSearch();_storageSearchInput=null;_storageSearchNext=null;_storageSelectionPanel=null;_storageSelectionLabel=null;_storageSelectionConfirm=_storageSelectionCancel=null;_storageRenderEpoch++;_storageRenderedPage=-1;if(OrdinaryStorageOpen)CloseModal();if(_section=="ordinary-storage")_section="";_storagePanel=null;_storageUiState=null;_storageCells.Clear();_storageStatusLabel=_storageBagPageLabel=null;_storageBagNext=_storageBagPrevious=null;_storageUiBusy=_storageUiFresh=false;OrdinaryStorageText="";}
        finally{_storageRendering=previous;}
    }
}
