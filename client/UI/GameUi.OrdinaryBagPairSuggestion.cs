using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private Button? _storagePairSuggestionButton;
    private SourcePrefabView? _storagePairSuggestionPanel;
    // Select only: the existing manual confirmation remains the sole send path.
    private static (int Source,int Target)? StorageSuggestedPair(OrdinaryBagSortPreview plan)
    {
        var row=plan.Rows.Where(r=>r.Eligible&&r.From!=r.To).OrderBy(r=>r.To).FirstOrDefault();
        if(row is null)return null;
        var other=plan.Rows.SingleOrDefault(r=>r.From==row.To);
        return other is{Eligible:true}&&other.Instance!=row.Instance?(row.From,row.To):null;
    }
    private void BindStoragePairSuggestion(SourcePrefabView panel,Control bag)
    {
        var button=new Button{Name="OrdinaryBagPairSuggestion",Text="选择建议一对",Position=new(-48,457),Size=new(150,58),FocusMode=FocusModeEnum.All,Disabled=true,
            TooltipText="NEW 仅选择当前快照中建议交换的两件，不发送请求；仍需按原‘确认两件交换’。不自动下一对，不增加空格。"};
        _storagePairSuggestionPanel=panel;_storagePairSuggestionButton=button;
        bool Bound()=>ReferenceEquals(button,_storagePairSuggestionButton)&&ReferenceEquals(panel,_storagePairSuggestionPanel)&&
            StorageSelectionPanelCurrent(panel)&&GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion();
        button.Pressed+=()=>
        {
            if(!Bound()||button.Disabled||_storageUiBusy||!_storageUiFresh||_storageEmptyMoveUnknown)return;
            var state=_storageUiState;long render=_storageRenderEpoch,gesture=_storageArrangeGesture;
            var plan=OrdinaryBagSortPreview.Create(state);
            if(plan is null||StorageSuggestedPair(plan) is not{} pair||state is null)return;
            bool Current()=>Bound()&&!_storageUiBusy&&_storageUiFresh&&!_storageEmptyMoveUnknown&&
                render==_storageRenderEpoch&&gesture==_storageArrangeGesture&&plan.Matches(_storageUiState)&&state.BagMoveEnabled&&
                state.BagMoveRevision<OrdinaryBagMoveRules.MaximumReceipts;
            if(!Current())return;
            // These are plain local fields, with no rendering/signal between the two cells.
            ClearStorageSelection();ClearStorageBagMoveCells();
            _storageArrange=true;_storageArrangeContext=state;
            _storageArrangeSource=pair.Source;_storageArrangeTarget=pair.Target;
            ShowOrdinaryStorage(state,_storageUiBusy,_storageUiFresh,_storageUiNotice);
            // No writes after rendering: a callback may retire or replace this selection.
        };
        panel.TreeExiting+=()=>{if(ReferenceEquals(panel,_storagePairSuggestionPanel))
            {_storagePairSuggestionButton=null;_storagePairSuggestionPanel=null;}};
        bag.AddChild(button);
        if(!Bound()&&GodotObject.IsInstanceValid(button))button.QueueFree();
    }
    private void RefreshStoragePairSuggestion()
    {
        var button=_storagePairSuggestionButton;var panel=_storagePairSuggestionPanel;
        if(button is null||!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion())return;
        var plan=OrdinaryBagSortPreview.Create(_storageUiState);
        bool allowed=StorageSelectionPanelCurrent(panel)&&!_storageUiBusy&&_storageUiFresh&&!_storageEmptyMoveUnknown&&
            plan is not null&&StorageSuggestedPair(plan) is not null;
        button.Disabled=!allowed;
    }
}
