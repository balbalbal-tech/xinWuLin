using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private bool _equipmentDirectoryWanted;
    private CombatTestState? _equipmentDirectoryOwner;
    private CombatTestEquipmentDirectoryRequest? _equipmentDirectoryQueued;
    private void CancelEquipmentDirectory()
    {
        _equipmentDirectoryWanted=false;_equipmentDirectoryQueued=null;_equipmentDirectoryOwner=null;
        // Retire only this read correlation, never a mutation or the session.
        // Its in-flight transport reply may arrive, but cannot match a reopened directory.
        if(_combatTestRequest?.Request is CombatTestStateRequest{EquipmentDirectory:not null})CancelCombatTestRead();
        if(CombatTestUiAlive)_ui.ResetEquipmentDirectory();
    }
    private void RequestEquipmentDirectory(int page,string identity)
    {
        if(!_combatTestNpcWanted||!CombatTestUiAlive||!_ui.CombatTestNpcOpen||!CombatTestContactCurrent||!CombatTestSnapshotCurrent(out _)||_combatTestState is not{} state)return;
        var query=new CombatTestEquipmentDirectoryRequest(page,identity,state.MenuToken);
        if(!CombatTestEquipmentDirectoryContract.ValidRequest(query))return;
        _equipmentDirectoryWanted=true;_equipmentDirectoryQueued=query;_ui.SetEquipmentDirectoryBusy(true);ProcessEquipmentDirectory();
    }
    private void ProcessEquipmentDirectory()
    {
        if(!_equipmentDirectoryWanted||!_combatTestNpcWanted||!CombatTestUiAlive||!_ui.CombatTestNpcOpen||!CombatTestContactCurrent)
        {CancelEquipmentDirectory();return;}
        if(_equipmentDirectoryQueued is not{} query)return;
        if(_combatTestState is not{} state||state.Map!=100||state.MenuToken!=query.MenuToken||state.MenuExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())
        {_equipmentDirectoryQueued=null;_ui.ResetEquipmentDirectory();return;}
        if(CombatTestForeignMutation||!CombatTestSnapshotCurrent(out _)||_pendingCombatTest is not null||Time.GetTicksMsec()<_combatTestNextStateRead)return;
        DispatchCombatTest(CombatTestOp.StateRequest,new CombatTestStateRequest{EquipmentDirectory=query,WorldSync=WorldSyncEnabled?_combatTestWorldSync.Request(CurrentWorldSyncOwner()):null});
        if(_combatTestRequest?.Request is CombatTestStateRequest{EquipmentDirectory:not null})_equipmentDirectoryQueued=null;
    }
    private static bool DirectoryReplyMatches(CombatTestPending pending,CombatTestReply reply)
    {
        var query=(pending.Request as CombatTestStateRequest)?.EquipmentDirectory;
        if(reply.State?.EquipmentDirectory is{} page)return query is not null&&reply.Accepted&&reply.Saved&&CombatTestEquipmentDirectoryView.Accept(reply.State,query,page,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        return query is null||!reply.Accepted||!reply.Saved;
    }
    private void ObserveEquipmentDirectoryState(CombatTestState state,bool saved)
    {
        if(!saved||!CombatTestContactCurrent||!_combatTestNpcWanted||state.MenuToken.Length==0||state.MenuExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()||_equipmentDirectoryOwner is{} old&&(old.CharacterId!=state.CharacterId||old.Generation!=state.Generation||old.MenuToken!=state.MenuToken||old.ActorRevision!=state.ActorRevision||old.PlayerRevision!=state.PlayerRevision))
        {_equipmentDirectoryOwner=null;_ui.ResetEquipmentDirectory();return;}
        if(_equipmentDirectoryWanted&&state.EquipmentDirectory is not null){_equipmentDirectoryOwner=state;_ui.ShowEquipmentDirectory(state);}
    }
}
