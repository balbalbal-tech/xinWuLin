using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private LineEdit? _storageSearchInput;
    private Button? _storageSearchNext;
    private int _storageSearchIndex;
    private long _storageSearchGesture;
    private bool _storageSearchResetting;
    private (uint Character,int Generation)? _storageSearchOwner;
    private void BindStorageSearch(SourcePrefabView panel)
    {
        if(_storageSelectionPanel is not{} inline)return;
        var input=new LineEdit{Name="OrdinaryStorageSearch",PlaceholderText="bag:/box: 名称或#实例ID",Position=new(8,150),Size=new(inline.Size.X-130,30),MaxLength=80,FocusMode=FocusModeEnum.All};
        var next=new Button{Name="OrdinaryStorageSearchNext",Text="定位",Position=new(inline.Size.X-114,150),Size=new(106,30),FocusMode=FocusModeEnum.All,Disabled=true};
        long binding=++_storageSearchGesture,epoch=_storageRenderEpoch;
        bool BindCurrent()=>binding==_storageSearchGesture&&epoch==_storageRenderEpoch&&ReferenceEquals(panel,_storagePanel)&&ReferenceEquals(panel,_sourcePanel)&&GodotObject.IsInstanceValid(inline)&&!inline.IsQueuedForDeletion();
        input.TextChanged+=_=>{if(_storageSearchResetting||!StorageSelectionPanelCurrent(panel)||!ReferenceEquals(input,_storageSearchInput))return;_storageSearchGesture++;_storageSearchIndex=0;_storageArrange=false;ClearStorageBagMoveCells();ClearStorageSelection();ShowOrdinaryStorage(_storageUiState,_storageUiBusy,_storageUiFresh,_storageUiNotice);};
        void Locate()
        {
            if(!StorageSelectionPanelCurrent(panel)||!ReferenceEquals(input,_storageSearchInput)||next.Disabled||_storageUiBusy||!_storageUiFresh||_storageUiState is not{} state)return;
            var matches=OrdinaryStorageSearch.Find(state,input.Text);if(matches.Count==0)return;
            var chosen=matches[_storageSearchIndex%matches.Count];_storageSearchIndex=(_storageSearchIndex+1)%matches.Count;
            long gesture=++_storageSearchGesture;int page=OrdinaryStorageSearch.Page(chosen);
            // A search selection is a transfer preview, never an old arrangement target.
            _storageArrange=false;ClearStorageBagMoveCells();ClearStorageSelection();
            long arrangeGesture=_storageArrangeGesture;
            _storageBagPage=page;
            long expectedEpoch=_storageRenderEpoch+(_storageRenderedPage!=page?1:0);
            bool Current()=>gesture==_storageSearchGesture&&arrangeGesture==_storageArrangeGesture&&ReferenceEquals(input,_storageSearchInput)&&ReferenceEquals(next,_storageSearchNext)&&
                ReferenceEquals(state,_storageUiState)&&StorageSelectionPanelCurrent(panel)&&!_storageUiBusy&&_storageUiFresh&&
                _storageBagPage==page&&_storageRenderEpoch==expectedEpoch&&!_storageArrange;
            ShowOrdinaryStorage(state,false,true,_storageUiNotice);
            if(!Current()||_storageSelection is not null)return;
            var selection=OrdinaryStorageSelection.Capture(state,chosen.Item,chosen.Deposit,page,expectedEpoch);
            _storageSelection=selection;
            ShowOrdinaryStorage(state,false,true,_storageUiNotice);
            // Enter only previews. A newly selected item or retired view cannot lose focus to this callback.
            if(Current()&&ReferenceEquals(selection,_storageSelection)&&GodotObject.IsInstanceValid(input)&&!input.IsQueuedForDeletion())input.GrabFocus();
        }
        next.Pressed+=Locate;input.TextSubmitted+=_=>Locate();
        void RetireLocal()
        {
            if(ReferenceEquals(input,_storageSearchInput))_storageSearchInput=null;
            if(ReferenceEquals(next,_storageSearchNext))_storageSearchNext=null;
            if(GodotObject.IsInstanceValid(input)&&!input.IsQueuedForDeletion())input.QueueFree();
            if(GodotObject.IsInstanceValid(next)&&!next.IsQueuedForDeletion())next.QueueFree();
        }
        if(!BindCurrent()){RetireLocal();return;}
        _storageSearchInput=input;_storageSearchNext=next;
        inline.AddChild(input);
        if(!BindCurrent()||!ReferenceEquals(input,_storageSearchInput)||!ReferenceEquals(next,_storageSearchNext)){RetireLocal();return;}
        inline.AddChild(next);
        if(!BindCurrent()||!ReferenceEquals(input,_storageSearchInput)||!ReferenceEquals(next,_storageSearchNext)){RetireLocal();return;}
        RefreshStorageSearch();
    }
    // Null/temporarily stale replies do not establish a different owner. Locate stays gated.
    private void ObserveStorageSearchOwner(OrdinaryStorageState? state)
    {
        if(state is not {CharacterId:>0,Generation:>0})return;
        var owner=(state.CharacterId,state.Generation);
        if(_storageSearchOwner is {} prior&&prior!=owner)ResetStorageSearch();
        _storageSearchOwner=owner;
    }
    private void ResetStorageSearch()
    {
        _storageSearchGesture++;_storageSearchOwner=null;_storageSearchIndex=0;_storageSearchResetting=true;
        try{if(_storageSearchInput is{} input&&GodotObject.IsInstanceValid(input)&&!input.IsQueuedForDeletion())input.Text="";}
        finally{_storageSearchResetting=false;}
    }
    private void RefreshStorageSearch()
    {
        if(_storageSearchInput is not{} input||_storageSearchNext is not{} next||!GodotObject.IsInstanceValid(input)||!GodotObject.IsInstanceValid(next))return;
        var panel=_storagePanel;var state=_storageUiState;long epoch=_storageRenderEpoch,gesture=_storageSearchGesture;
        bool Current()=>ReferenceEquals(input,_storageSearchInput)&&ReferenceEquals(next,_storageSearchNext)&&ReferenceEquals(panel,_storagePanel)&&ReferenceEquals(state,_storageUiState)&&epoch==_storageRenderEpoch&&gesture==_storageSearchGesture&&GodotObject.IsInstanceValid(input)&&!input.IsQueuedForDeletion()&&GodotObject.IsInstanceValid(next)&&!next.IsQueuedForDeletion();
        bool active=StorageSelectionPanelCurrent(panel)&&!_storageUiBusy&&_storageUiFresh;
        int count=active?OrdinaryStorageSearch.Find(state,input.Text).Count:0;
        input.Editable=active;
        if(!Current())return;next.Disabled=!active||count==0;
        if(!Current())return;next.Text=count==0?"无匹配":$"定位{_storageSearchIndex%count+1}/{count}";
        if(!Current())return;
        next.TooltipText="bag: 或 行囊: 仅查待存入，box: 或 仓库: 仅查待取回；可接名称或#实例ID，单独前缀列出该处可存取物品。定位只显示存取预览并退出旧整理模式，仍需点击确认按钮。";
    }
}
