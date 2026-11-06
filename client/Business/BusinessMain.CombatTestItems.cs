using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private void InitializeCombatTestItems()=>_ui.CombatTestItemActionRequested+=CombatTestItemAction;
    private void OpenCombatTestItems()
    {
        if(!CombatTestOwner||!CombatTestUiAlive)return;
        if(_ui.CombatTestItemsOpen){_ui.ResetCombatTestItems();return;}
        if(CombatTestMutationPending){_ui.SetAdventureNotice("请等待服务器确认当前操作",true);return;}
        CancelCombatTestNpc();CancelCombatTestRead();CancelFactionTravelNavigation();CloseStarterStory();CloseActiveSkills();CloseCombatSkills();
        if(!CombatTestSnapshotCurrent(out string reason)||_combatTestState is not{} state||!CombatTestItemGate.ValidInventory(state))
        {_ui.SetAdventureNotice(reason.Length>0?reason:"背包状态正在同步",true);RequestCombatTestState();return;}
        _ui.ShowCombatTestItems(state);ProcessCombatTestItems();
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
        {OpenCombatTestItems();GetViewport().SetInputAsHandled();return true;}
        return false;
    }
}
