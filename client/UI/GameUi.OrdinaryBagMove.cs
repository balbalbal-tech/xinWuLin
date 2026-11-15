using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action<OrdinaryStorageState,int,int>? OrdinaryBagMoveRequested;
    public event Action<OrdinaryStorageState,int,int>? OrdinaryBagEmptyMoveRequested;
    public event Action? OrdinaryBagEmptyMoveCheckRequested;
    private bool _storageEmptyMoveUnknown,_storageEmptyMoveCanCheck;
    public void ShowStorageEmptyMoveCheck(bool unknown,bool canCheck)
    {_storageEmptyMoveUnknown=unknown;_storageEmptyMoveCanCheck=canCheck;RefreshStorageSelection();}
    private bool _storageArrange;
    private long _storageArrangeGesture;
    private int _storageArrangeSource=-1,_storageArrangeTarget=-1;
    private OrdinaryStorageState? _storageArrangeContext;
    private void ClearStorageBagMoveCells(){_storageArrangeGesture++;_storageArrangeSource=_storageArrangeTarget=-1;_storageArrangeContext=null;}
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
        cell.Text.Text=_storageArrange?"结束整理":"整理位置";cell.Text.Visible=true;
        VisibleIn(cell.Root,"$itemObj",false);VisibleIn(cell.Root,"$icon",false);
        cell.Button.Disabled=_storageUiBusy||!_storageUiFresh||_storageUiState?.BagMoveEnabled!=true||(_storageUiState.BagMoveRevision>=OrdinaryBagMoveRules.MaximumReceipts&&(_storageUiState.BagEmptyMoveRevision>=OrdinaryBagEmptyMoveRules.MaximumReceipts||_storageUiState.BagEmptyMoveEligibleCells.Count==0));
        cell.Button.TooltipText="NEW 先选已取回且可追溯的单件，再选另一件交换；或移入刚由存入/丢弃/移位腾出的见证空格。只认紧接上次已保存操作的空格，其余空格不可用。不拆堆、不合并、不移动装备或箱内物品。";
    }
    private void StorageBagMoveCellPressed(StorageCell cell,OrdinaryStorageState? state,OrdinaryStorageItem? item,long epoch)
    {
        long gesture=cell.GestureEpoch;cell.GestureEpoch=0;
        if(!StorageSelectionPanelCurrent(_storagePanel)||_storageUiBusy||!_storageUiFresh||cell.Warehouse||epoch!=_storageRenderEpoch||
            gesture!=0&&gesture!=epoch||state is null||!ReferenceEquals(state,_storageUiState)||
            !GodotObject.IsInstanceValid(cell.Button)||cell.Button.Disabled)return;
        int slot=cell.Expansion?30+_storageBagPage*30+cell.Index:cell.Index;
        if(slot is <0 or >=64||!(item is null?state.BagEmptyMoveEligibleCells.Contains(slot)&&state.BagEmptyMoveRevision<OrdinaryBagEmptyMoveRules.MaximumReceipts:state.BagMoveEligibleInstances.Contains(item.InstanceId)))return;
        _storageArrangeGesture++;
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
        var label=_storageSelectionLabel;var confirm=_storageSelectionConfirm;var cancel=_storageSelectionCancel;var panel=_storagePanel;long epoch=_storageRenderEpoch;
        int source=_storageArrangeSource,target=_storageArrangeTarget;
        bool Current()=>ReferenceEquals(label,_storageSelectionLabel)&&ReferenceEquals(confirm,_storageSelectionConfirm)&&ReferenceEquals(cancel,_storageSelectionCancel)&&ReferenceEquals(panel,_storagePanel)&&ReferenceEquals(s,_storageUiState)&&epoch==_storageRenderEpoch&&source==_storageArrangeSource&&target==_storageArrangeTarget;
        label.Text=first is null?"NEW 先选已取回且可追溯的单件\n再选另一件交换，或刚腾出的见证空格":
            _storageArrangeTarget<0?$"已选第{_storageArrangeSource+1}格：{first.Name}\n请选择另一件或见证空格（可翻页）":$"{first.Name}：第{_storageArrangeSource+1}格 → 第{_storageArrangeTarget+1}格\n{(second is null?(s!.BagEmptyMoveEligibleCells.Contains(_storageArrangeTarget)?"移入刚腾出的见证空格":"目标不可用"):"与 "+second.Name+" 交换位置")}";
        if(!Current())return;label.TooltipText=label.Text;
        if(!Current())return;
        bool empty=second is null&&s is not null&&s.BagEmptyMoveEligibleCells.Contains(_storageArrangeTarget)&&s.BagEmptyMoveRevision<OrdinaryBagEmptyMoveRules.MaximumReceipts;
        bool swap=second is not null&&s is not null&&s.BagMoveRevision<OrdinaryBagMoveRules.MaximumReceipts;
        confirm.Text=empty?"移入见证空格":"确认两件交换";
        if(!Current())return;confirm.Disabled=!current||_storageUiBusy||!_storageUiFresh||first is null||!swap&&!empty||target<0;
        if(!Current())return;cancel.Text="取消整理";
        if(!Current())return;cancel.Disabled=false;
    }
    private void ConfirmStorageBagMove(SourcePrefabView panel)
    {
        if(!StorageSelectionPanelCurrent(panel)||_storageUiBusy||!_storageUiFresh||_storageSelectionConfirm?.Disabled!=false||
            _storageArrangeContext is not{} context||!ReferenceEquals(context,_storageUiState)||_storageArrangeSource<0||_storageArrangeTarget<0)return;
        int source=_storageArrangeSource,target=_storageArrangeTarget;
        bool empty=!context.BagItems.Any(i=>i.Slot==target);
        if(empty&&(!context.BagEmptyMoveEligibleCells.Contains(target)||context.BagEmptyMoveRevision>=OrdinaryBagEmptyMoveRules.MaximumReceipts))return;
        if(!empty&&context.BagMoveRevision>=OrdinaryBagMoveRules.MaximumReceipts)return;
        _storageArrange=false;ClearStorageBagMoveCells();
        long gesture=_storageArrangeGesture,epoch=_storageRenderEpoch;int page=_storageBagPage;
        ShowOrdinaryStorage(_storageUiState,_storageUiBusy,_storageUiFresh,_storageUiNotice);
        if(StorageSelectionPanelCurrent(panel)&&ReferenceEquals(context,_storageUiState)&&!_storageUiBusy&&_storageUiFresh&&
            gesture==_storageArrangeGesture&&epoch==_storageRenderEpoch&&page==_storageBagPage&&!_storageArrange&&
            _storageArrangeSource==-1&&_storageArrangeTarget==-1&&_storageArrangeContext is null&&_storageSelection is null)
        {
            if(empty)OrdinaryBagEmptyMoveRequested?.Invoke(context,source,target);
            else OrdinaryBagMoveRequested?.Invoke(context,source,target);
        }
    }
}
