using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private void InitializeCombatTestItems()
    {
        _ui.CombatTestItemActionRequested+=CombatTestItemAction;
        _ui.CombatTestBagOrderRequested+=CombatTestBagOrderAction;
        _ui.CombatTestUnequipAllRequested+=CombatTestUnequipAllAction;
        _ui.CombatTestFillEmptyRequested+=CombatTestFillEmptyAction;
        _ui.CombatTestBagMoveRequested+=CombatTestBagMoveAction;
        _ui.CombatTestEquipmentBagDropRequested+=CombatTestEquipmentBagDropAction;
    }
    private void CombatTestBagOrderAction(CombatTestState shown)
    {
        if(!CombatTestUiAlive)return;
        bool sent=_ui.CombatTestItemsOpen&&ReferenceEquals(shown,_combatTestState)&&CombatTestSnapshotCurrent(out _)&&
            CombatTestBagOrderGate.TryIntent(shown,out var request)&&SendCombatTestAction(request);
        if(!sent)_ui.SetAdventureNotice("整理尚未发出，请等待当前背包状态确认后重试",true);
        _ui.SetCombatTestItemsBusy(sent);if(!sent)ProcessCombatTestItems();
    }
    private void CombatTestUnequipAllAction(CombatTestState shown)
    {
        if(!CombatTestUiAlive)return;
        bool sent=_ui.CombatTestItemsOpen&&ReferenceEquals(shown,_combatTestState)&&CombatTestSnapshotCurrent(out _)&&
            CombatTestUnequipAllGate.TryIntent(shown,out var request)&&SendCombatTestAction(request);
        if(!sent)_ui.SetAdventureNotice("卸装尚未发出，请等待当前背包状态确认后重试",true);
        _ui.SetCombatTestItemsBusy(sent);if(!sent)ProcessCombatTestItems();
    }
    private void CombatTestFillEmptyAction(CombatTestState shown)
    {
        if(!CombatTestUiAlive)return;
        bool sent=_ui.CombatTestItemsOpen&&ReferenceEquals(shown,_combatTestState)&&CombatTestSnapshotCurrent(out _)&&
            CombatTestFillEmptyGate.TryIntent(shown,out var request)&&SendCombatTestAction(request);
        if(!sent)_ui.SetAdventureNotice("补齐尚未发出，请等待背包状态确认后重试",true);
        _ui.SetCombatTestItemsBusy(sent);if(!sent)ProcessCombatTestItems();
    }
    private void CombatTestBagMoveAction(CombatTestState shown,long instance,int generation,int source,int target)
    {
        if(!CombatTestUiAlive)return;
        bool sent=_ui.CombatTestItemsOpen&&ReferenceEquals(shown,_combatTestState)&&CombatTestSnapshotCurrent(out _)&&
            CombatTestBagMoveGate.TryIntent(shown,instance,generation,source,target,out var request)&&SendCombatTestAction(request);
        if(!sent)_ui.SetAdventureNotice("背包换位尚未发出，请等待状态确认后重试",true);
        _ui.SetCombatTestItemsBusy(sent);if(!sent)ProcessCombatTestItems();
    }
    private void CombatTestEquipmentBagDropAction(CombatTestState shown,long id,int generation,int slot,int target)
    {
        if(!CombatTestUiAlive)return;
        bool sent=_ui.CombatTestItemsOpen&&ReferenceEquals(shown,_combatTestState)&&CombatTestSnapshotCurrent(out _)&&
            CombatTestEquipmentBagDropGate.TryIntent(shown,id,generation,slot,target,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),out var request)&&SendCombatTestAction(request);
        _ui.SetCombatTestItemsBusy(sent);if(!sent)ProcessCombatTestItems();
    }
    private void OpenCombatTestItems(bool keyboardEntry=false)
    {
        if(!CombatTestOwner||!CombatTestUiAlive)return;
        if(_ui.CombatTestItemsOpen){_ui.ResetCombatTestItems();return;}
        if(CombatTestMutationPending){_ui.SetAdventureNotice("请等待服务器确认当前操作",true);return;}
        CancelCombatTestNpc();CancelCombatTestRead();CancelFactionTravelNavigation();CloseStarterStory();CloseActiveSkills();CloseCombatSkills();
        if(!CombatTestSnapshotCurrent(out string reason)||_combatTestState is not{} state||!CombatTestItemGate.ValidInventory(state))
        {_ui.SetAdventureNotice(reason.Length>0?reason:"背包状态正在同步",true);RequestCombatTestState();return;}
        _ui.ShowCombatTestItems(state);ProcessCombatTestItems();
        if(keyboardEntry)_ui.FocusCombatTestItemsForKeyboard(state);
    }
    private void ObserveCombatTestItems(CombatTestState state,bool saved)
    {
        if(saved&&CombatTestItemGate.ValidInventory(state))_ui.ObserveCombatTestItems(state);
        else _ui.SetCombatTestItemsBusy(true);
    }
    private void ProcessCombatTestItems()
    {
        if(!_ui.CombatTestItemsOpen)return;
        bool can=CombatTestSnapshotCurrent(out _)&&_pendingCombatTest is null&&!CombatTestForeignMutation&&AdventureGameplayReady&&
            _adventureMovement is{Saved:true,Moving:false}&&_combatTestState is{Hp:>0};
        _ui.SetCombatTestItemsBusy(!can);
    }
    private void CombatTestItemAction(CombatTestState shown,CombatTestItemSnapshot item,string action)
    {
        if(!CombatTestUiAlive)return;
        bool sent=false;
        if(_ui.CombatTestItemsOpen&&ReferenceEquals(shown,_combatTestState)&&CombatTestSnapshotCurrent(out string reason)&&
            CombatTestItemGate.TryIntent(shown,item.InstanceId,item.Generation,action,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),out var request,out reason))
            sent=SendCombatTestAction(request);
        if(!sent)_ui.SetAdventureNotice("物品操作尚未发出，请等待服务器状态同步后重新选择",true);
        // A synchronous final-gate refusal is known-unsent. An actual outbound
        // command stays busy until its matching terminal reply or cold recovery.
        _ui.SetCombatTestItemsBusy(sent);if(!sent)ProcessCombatTestItems();
    }
    private bool CombatTestItemsInput(InputEvent input)
    {
        if(input is not InputEventKey{Pressed:true,Echo:false} key||_ui.TextFocused)return false;
        if(key.Keycode==Key.Escape&&_ui.CombatTestItemsOpen)
        {_ui.CloseCombatTestItemsTop();GetViewport().SetInputAsHandled();return true;}
        if(key.Keycode is Key.I or Key.F3 or Key.F4)
        {OpenCombatTestItems(keyboardEntry:!key.CtrlPressed&&!key.AltPressed&&!key.MetaPressed&&!key.ShiftPressed);GetViewport().SetInputAsHandled();return true;}
        return false;
    }
}
