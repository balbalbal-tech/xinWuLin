using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private OrdinaryStorageSelection? _storageSelection;
    private Control? _storageSelectionPanel;
    private Label? _storageSelectionLabel;
    private Button? _storageSelectionConfirm,_storageSelectionCancel;
    private bool StorageSelectionPanelCurrent(SourcePrefabView? panel)=>OrdinaryStorageOpen&&panel is not null&&
        ReferenceEquals(panel,_storagePanel)&&ReferenceEquals(panel,_sourcePanel)&&GodotObject.IsInstanceValid(panel)&&
        !panel.IsQueuedForDeletion()&&panel.IsInsideTree()&&panel.IsVisibleInTree();
    private void ClearStorageSelection(){_storageSelection=null;_bandageDiscardArmed=null;}
    private void BindStorageSelection(SourcePrefabView panel)
    {
        // NEW inline controls occupy only source warehouse slots25..34, which are
        // unavailable under the unchanged24-cell contract. No popup or extra slot.
        var first=_storageCells.Single(c=>c.Warehouse&&c.Index==25);
        var last=_storageCells.Single(c=>c.Warehouse&&c.Index==34);
        var grid=(Control)first.Root.GetParent();
        var bounds=SourcePrefabView.BoundsIn(first.Button,grid).Merge(SourcePrefabView.BoundsIn(last.Button,grid));
        foreach(var cell in _storageCells.Where(c=>c.Warehouse&&c.Index>=25))cell.Root.Visible=false;
        var inline=new Control{Name="OrdinaryStorageSelection",Position=bounds.Position,Size=bounds.Size,
            MouseFilter=MouseFilterEnum.Ignore,ZIndex=3500,ZAsRelative=false};grid.AddChild(inline);_storageSelectionPanel=inline;
        _storageSelectionLabel=StorageNewLabel(inline,"OrdinaryStorageSelectionPreview",new(8,4),new(bounds.Size.X-16,76),21);
        _storageSelectionLabel.ClipText=true;
        var confirm=new Button{Name="OrdinaryStorageSelectionConfirm",Text="确认存取1件",Position=new(8,88),Size=new(140,58),Disabled=true,FocusMode=FocusModeEnum.All};
        var cancel=new Button{Name="OrdinaryStorageSelectionCancel",Text="取消选择",Position=new(bounds.Size.X-108,88),Size=new(100,58),Disabled=true,FocusMode=FocusModeEnum.All};
        inline.AddChild(confirm);inline.AddChild(cancel);_storageSelectionConfirm=confirm;_storageSelectionCancel=cancel;
        BindBandageDiscard(panel,inline);
        confirm.Pressed+=()=>
        {
            if(_storageEmptyMoveUnknown){if(StorageSelectionPanelCurrent(panel)&&_storageEmptyMoveCanCheck&&!confirm.Disabled)OrdinaryBagEmptyMoveCheckRequested?.Invoke();return;}
            if(_storageArrange){ConfirmStorageBagMove(panel);return;}
            if(!StorageSelectionPanelCurrent(panel)||confirm.Disabled||_storageUiBusy||!_storageUiFresh||
                _storageSelection is not {} selected||!selected.Matches(_storageUiState,_storageBagPage,_storageRenderEpoch))return;
            ClearStorageSelection(); // Consume only this explicit confirmation before synchronous rendering.
            long gesture=_storageArrangeGesture,epoch=_storageRenderEpoch;int page=_storageBagPage;
            var selectionPanel=_storageSelectionPanel;
            ShowOrdinaryStorage(_storageUiState,_storageUiBusy,_storageUiFresh,_storageUiNotice);
            // A new selection (even selected then cancelled), page, or owner retires this confirmation.
            // The normal same-state refresh does not advance either captured generation.
            if(!StorageSelectionPanelCurrent(panel)||!ReferenceEquals(selectionPanel,_storageSelectionPanel)||
                !ReferenceEquals(confirm,_storageSelectionConfirm)||!ReferenceEquals(cancel,_storageSelectionCancel)||
                !ReferenceEquals(selected.Context,_storageUiState)||_storageUiBusy||!_storageUiFresh||
                epoch!=_storageRenderEpoch||gesture!=_storageArrangeGesture||page!=_storageBagPage||
                _storageArrange||_storageSelection is not null||_bandageDiscardArmed is not null||
                !selected.Matches(_storageUiState,_storageBagPage,_storageRenderEpoch))return;
            OrdinaryStorageTransferRequested?.Invoke(selected.Context,selected.Item,selected.Deposit);
        };
        cancel.Pressed+=()=>{if(!StorageSelectionPanelCurrent(panel)||cancel.Disabled)return;_storageArrange=false;ClearStorageBagMoveCells();ClearStorageSelection();ShowOrdinaryStorage(_storageUiState,_storageUiBusy,_storageUiFresh,_storageUiNotice);};
    }
    private void RefreshStorageSelection()
    {
        if(_storageSelectionLabel is null||_storageSelectionConfirm is null||_storageSelectionCancel is null)return;
        if(_storageEmptyMoveUnknown)
        {
            var label=_storageSelectionLabel;var confirm=_storageSelectionConfirm;var panel=_storagePanel;long epoch=_storageRenderEpoch;
            bool Current()=>ReferenceEquals(label,_storageSelectionLabel)&&ReferenceEquals(confirm,_storageSelectionConfirm)&&ReferenceEquals(panel,_storagePanel)&&epoch==_storageRenderEpoch&&_storageEmptyMoveUnknown;
            label.Text="移位结果未知；只能核实原来的物品与目标\n不会根据新行囊重建或自动重发移动";
            if(!Current())return;confirm.Text="核实原移位";
            if(!Current())return;confirm.Disabled=!StorageSelectionPanelCurrent(panel)||!_storageEmptyMoveCanCheck;
            return;
        }
        if(_storageArrange){RefreshStorageBagMoveSelection();return;}
        bool valid=StorageSelectionPanelCurrent(_storagePanel)&&!_storageUiBusy&&_storageUiFresh&&
            _storageSelection is {} s&&s.Matches(_storageUiState,_storageBagPage,_storageRenderEpoch);
        if(!valid)ClearStorageSelection();
        var selected=_storageSelection;
        _storageSelectionLabel.Text=selected is null?"NEW 先选择物品，再确认存入或取回\n本区域是确认控件，不增加储物格":
            $"NEW 待{(selected.Deposit?"存入":"取回")}：{selected.Item.Name} ×1\n{(selected.Deposit?"行囊":"储物箱")}第{selected.Item.Slot+1}格 · 实例{selected.Item.InstanceId}";
        _storageSelectionLabel.TooltipText=_storageSelectionLabel.Text;
        _storageSelectionConfirm.Text=selected is null?"确认存取1件":selected.Deposit?"确认存入1件":"确认取回1件";
        _storageSelectionCancel.Text="取消选择";
        _storageSelectionConfirm.Disabled=!valid;_storageSelectionCancel.Disabled=selected is null;
    }
}
