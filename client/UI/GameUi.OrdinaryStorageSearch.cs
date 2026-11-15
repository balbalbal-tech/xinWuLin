using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private LineEdit? _storageSearchInput;
    private Button? _storageSearchNext;
    private int _storageSearchIndex;
    private bool _storageSearchResetting;
    private (uint Character,int Generation)? _storageSearchOwner;
    private void BindStorageSearch(SourcePrefabView panel)
    {
        if(_storageSelectionPanel is not{} inline)return;
        var input=new LineEdit{Name="OrdinaryStorageSearch",PlaceholderText="名称或#实例ID（仅可存取物品）",Position=new(8,150),Size=new(inline.Size.X-130,30),MaxLength=80,FocusMode=FocusModeEnum.All};
        var next=new Button{Name="OrdinaryStorageSearchNext",Text="定位",Position=new(inline.Size.X-114,150),Size=new(106,30),FocusMode=FocusModeEnum.All,Disabled=true};
        inline.AddChild(input);inline.AddChild(next);_storageSearchInput=input;_storageSearchNext=next;
        input.TextChanged+=_=>{if(_storageSearchResetting||!StorageSelectionPanelCurrent(panel)||!ReferenceEquals(input,_storageSearchInput))return;_storageSearchIndex=0;ClearStorageSelection();ShowOrdinaryStorage(_storageUiState,_storageUiBusy,_storageUiFresh,_storageUiNotice);};
        void Locate()
        {
            if(!StorageSelectionPanelCurrent(panel)||!ReferenceEquals(input,_storageSearchInput)||next.Disabled||_storageUiBusy||!_storageUiFresh||_storageUiState is not{} state)return;
            var matches=OrdinaryStorageSearch.Find(state,input.Text);if(matches.Count==0)return;
            var chosen=matches[_storageSearchIndex%matches.Count];_storageSearchIndex=(_storageSearchIndex+1)%matches.Count;
            _storageBagPage=OrdinaryStorageSearch.Page(chosen);
            ShowOrdinaryStorage(state,false,true,_storageUiNotice);
            if(!ReferenceEquals(state,_storageUiState)||!StorageSelectionPanelCurrent(panel)||_storageUiBusy||!_storageUiFresh)return;
            _storageSelection=OrdinaryStorageSelection.Capture(state,chosen.Item,chosen.Deposit,_storageBagPage,_storageRenderEpoch);
            ShowOrdinaryStorage(state,false,true,_storageUiNotice);
            // Local selection only. Enter in this input never invokes transfer.
            if(StorageSelectionPanelCurrent(panel)&&ReferenceEquals(input,_storageSearchInput)&&
                GodotObject.IsInstanceValid(input)&&!input.IsQueuedForDeletion()&&
                ReferenceEquals(state,_storageUiState)&&!_storageUiBusy&&_storageUiFresh)input.GrabFocus();
        }
        next.Pressed+=Locate;input.TextSubmitted+=_=>Locate();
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
        _storageSearchOwner=null;_storageSearchIndex=0;_storageSearchResetting=true;
        try{if(_storageSearchInput is{} input&&GodotObject.IsInstanceValid(input)&&!input.IsQueuedForDeletion())input.Text="";}
        finally{_storageSearchResetting=false;}
    }
    private void RefreshStorageSearch()
    {
        if(_storageSearchInput is not{} input||_storageSearchNext is not{} next||!GodotObject.IsInstanceValid(input)||!GodotObject.IsInstanceValid(next))return;
        bool active=StorageSelectionPanelCurrent(_storagePanel)&&!_storageUiBusy&&_storageUiFresh;
        int count=active?OrdinaryStorageSearch.Find(_storageUiState,input.Text).Count:0;
        input.Editable=active;next.Disabled=!active||count==0;
        next.Text=count==0?"无匹配":$"定位{_storageSearchIndex%count+1}/{count}";
        next.TooltipText="仅定位当前可存取实例；存入或取回仍需点击原确认按钮";
    }
}
