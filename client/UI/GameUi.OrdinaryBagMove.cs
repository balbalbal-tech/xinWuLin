using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action<OrdinaryStorageState,int,int>? OrdinaryBagMoveRequested;
    private bool _storageArrange;
    private int _storageArrangeSource=-1,_storageArrangeTarget=-1;
    private OrdinaryStorageState? _storageArrangeContext;
    private void ClearStorageBagMoveCells(){_storageArrangeSource=_storageArrangeTarget=-1;_storageArrangeContext=null;}
    private void BindStorageBagMove(SourcePrefabView panel)
    {
        _storageArrange=false;ClearStorageBagMoveCells();
        var cell=_storageCells.Single(c=>c.Warehouse&&c.Index==24);
        cell.Button.Pressed+=()=>
        {
            if(!StorageSelectionPanelCurrent(panel)||cell.Button.Disabled||_storageUiBusy||!_storageUiFresh)return;
            _storageArrange=!_storageArrange;ClearStorageBagMoveCells();ClearStorageSelection();
            ShowOrdinaryStorage(_storageUiState,_storageUiBusy,_storageUiFresh,_storageUiNotice);
        };
    }
    private void RenderStorageArrangeButton(StorageCell cell)
    {
        cell.Text.Text=_storageArrange?"结束交换":"交换两件";cell.Text.Visible=true;
        VisibleIn(cell.Root,"$itemObj",false);VisibleIn(cell.Root,"$icon",false);
        cell.Button.Disabled=_storageUiBusy||!_storageUiFresh||_storageUiState?.BagMoveEnabled!=true||_storageUiState.BagMoveRevision>=OrdinaryBagMoveRules.MaximumReceipts;
        cell.Button.TooltipText="NEW 仓管会话内交换两件的位置；先选物品，再选另一件并确认，不支持移到空格。仅支持已取回且可追溯的单件；原starter武器缺装备历史，不支持，不拆堆、不合并、不移动装备或箱内物品。";
    }
    private void StorageBagMoveCellPressed(StorageCell cell,OrdinaryStorageState? state,OrdinaryStorageItem? item,long epoch)
    {
        long gesture=cell.GestureEpoch;cell.GestureEpoch=0;
        if(!StorageSelectionPanelCurrent(_storagePanel)||_storageUiBusy||!_storageUiFresh||cell.Warehouse||epoch!=_storageRenderEpoch||
            gesture!=0&&gesture!=epoch||state is null||!ReferenceEquals(state,_storageUiState)||
            !GodotObject.IsInstanceValid(cell.Button)||cell.Button.Disabled||(item is null||!state.BagMoveEligibleInstances.Contains(item.InstanceId)))return;
        int slot=cell.Expansion?30+_storageBagPage*30+cell.Index:cell.Index;
        if(slot is <0 or >=64)return;
        if(_storageArrangeSource<0)
        {
            if(item is null)return;
            _storageArrangeContext=state;_storageArrangeSource=slot;
        }
        else if(ReferenceEquals(_storageArrangeContext,state)&&slot!=_storageArrangeSource)_storageArrangeTarget=slot;
        RefreshStorageSelection();
    }
    private void RefreshStorageBagMoveSelection()
    {
        if(_storageSelectionLabel is null||_storageSelectionConfirm is null||_storageSelectionCancel is null)return;
        bool current=StorageSelectionPanelCurrent(_storagePanel)&&!_storageUiBusy&&_storageUiFresh&&ReferenceEquals(_storageArrangeContext,_storageUiState);
        if(!current)ClearStorageBagMoveCells();
        var s=_storageUiState;var first=s?.BagItems.SingleOrDefault(i=>i.Slot==_storageArrangeSource);var second=s?.BagItems.SingleOrDefault(i=>i.Slot==_storageArrangeTarget);
        _storageSelectionLabel.Text=first is null?"NEW 行囊整理：先选已取回且可追溯的单件\n再选另一件可追溯物品，最后确认；不支持空格":
            _storageArrangeTarget<0?$"已选第{_storageArrangeSource+1}格：{first.Name}\n请选择另一件物品（可翻页）":$"{first.Name}：第{_storageArrangeSource+1}格 → 第{_storageArrangeTarget+1}格\n{(second is null?"目标不可用":"与 "+second.Name+" 交换位置")}";
        _storageSelectionLabel.TooltipText=_storageSelectionLabel.Text;
        _storageSelectionConfirm.Text="确认两件交换";_storageSelectionConfirm.Disabled=!current||first is null||second is null||_storageArrangeTarget<0;
        _storageSelectionCancel.Text="取消整理";_storageSelectionCancel.Disabled=false;
    }
    private void ConfirmStorageBagMove(SourcePrefabView panel)
    {
        if(!StorageSelectionPanelCurrent(panel)||_storageUiBusy||!_storageUiFresh||_storageSelectionConfirm?.Disabled!=false||
            _storageArrangeContext is not{} context||!ReferenceEquals(context,_storageUiState)||_storageArrangeSource<0||_storageArrangeTarget<0)return;
        int source=_storageArrangeSource,target=_storageArrangeTarget;
        _storageArrange=false;ClearStorageBagMoveCells();
        ShowOrdinaryStorage(_storageUiState,_storageUiBusy,_storageUiFresh,_storageUiNotice);
        if(StorageSelectionPanelCurrent(panel)&&ReferenceEquals(context,_storageUiState)&&!_storageUiBusy&&_storageUiFresh)
            OrdinaryBagMoveRequested?.Invoke(context,source,target);
    }
}
