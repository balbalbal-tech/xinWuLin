using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    // Explicit release compatibility setting, never a capability probe. Changing
    // the mode with an active owner requires reconnecting, retiring pending data.
    private bool _combatTestLegacyWorldSync;
    internal bool CombatTestLegacyWorldSync
    {
        get=>_combatTestLegacyWorldSync;
        set
        {
            if(value==_combatTestLegacyWorldSync)return;
            _combatTestLegacyWorldSync=value;
            _combatTestWorldSync.Clear();
            if(_combatTestMode)ConnectionLost("世界同步兼容模式已改变，请重新连接");
        }
    }
    private bool WorldSyncEnabled=>!CombatTestLegacyWorldSync&&!CombatTestLegacySkillSync;
    private readonly CombatTestWorldSyncBuffer _combatTestWorldSync=new();
    private long _worldSyncSnapshots,_worldSyncUnchanged,_worldSyncRecoveries;
    private CombatTestWorldSyncBuffer.Owner CurrentWorldSyncOwner()=>new(_connectionGeneration,
        new(_authenticationGeneration,_adventure.LoadEpoch,_selected,_adventureMovement!.CharacterGeneration,
            _adventureMovement.Session,_travelState!.MapEpoch,_adventureMovement.GsMap,_adventureMovement.GsMap==100?10025:10008));
    private static CombatTestWorldSyncBuffer.Owner WorldSyncOwner(CombatTestPending p)=>new(p.Connection,
        new(p.Authentication,p.ViewEpoch,p.Character,p.Generation,p.Session,p.MapEpoch,p.Map,p.Map==100?10025:10008));
    private void RecoverCombatTestWorld(string code)
    {
        if(_combatTestRequest is{} p)_pending.Remove(p.Id);
        _combatTestRequest=null;_pendingCombatTest=null;_combatTestSaved=false;
        ClearCombatTestTargetInput();CancelCombatTestClickAttack(code);
        if(!_combatTestWorldSync.Recover()){ConnectionLost("世界同步完整恢复失败，请使用配套客户端与服务端重新登录："+code);return;}
        _worldSyncRecoveries++;
        _combatTestNextRead=Time.GetTicksMsec()+500;
        _combatTestNextStateRead=_combatTestNextRead;
        if(CombatTestUiAlive){_ui.SetCombatTestNpcBusy(true);_ui.SetAdventureNotice("世界状态校验失败，正在请求一次完整同步",true);}
    }
}
