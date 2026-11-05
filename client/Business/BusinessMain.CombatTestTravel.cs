using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private void InitializeCombatTestTravel()=>_ui.CombatTestReturnRequested+=ReturnCombatTestToTown;
    private bool CanReturnCombatTest(out string reason)
    {
        if(!CombatTestSnapshotCurrent(out reason))return false;
        if(_combatTestState is not{Map:105}){reason="当前不在测试野外";return false;}
        if(CombatTestMutationPending||CombatTestForeignMutation||_adventureMovement is not{Moving:false,Saved:true})
        {reason="请等待当前位置和操作确认保存";return false;}
        reason="";return true;
    }
    private void ProcessCombatTestTravel()
    {
        bool can=CanReturnCombatTest(out string reason);
        _ui.UpdateCombatTestReturn(CombatTestOwner?_combatTestState:null,can,CombatTestMutationPending,reason);
        _ui.UpdateCombatTestRules(_combatTestState,CombatTestSnapshotCurrent(out _));
    }
    private void ReturnCombatTestToTown()
    {
        if(!CanReturnCombatTest(out string reason)){_ui.SetAdventureNotice(reason,true);return;}
        // A new, explicit return intent may retire an outstanding read. An
        // already transmitted command keeps its nonce and never gets replaced.
        CancelCombatTestRead();CancelCombatTestNpc();CancelNpcApproach();
        if(!SendCombatTestAction(new CombatTestActionRequest{Action="travel-return",TargetMap=100}))
            _ui.SetAdventureNotice("返城尚未发出，请等待服务器状态同步",true);
    }
}
