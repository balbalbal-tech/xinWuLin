using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW reconstruction. Every command keeps one immutable nonce and exact owner.
// Server CAS, persistence, contact and travel authority remain unchanged.
public partial class BusinessMain
{
    private CombatTestState? _combatTestState;
    private string? _pendingCombatTest;
    private CombatTestPending? _combatTestRequest;
    private string _combatTestStateSession="",_combatTestStateMapEpoch="";
    private long _combatTestStateViewEpoch;
    private bool _combatTestMode,_combatTestSaved,_combatTestNpcWanted,_combatTestIntentResolved;
    private long _combatTestNpcNavigation;
    private ulong _combatTestNextRead,_combatTestNextStateRead;
    private const ulong CombatTestStateReadIntervalMs=50;
    private sealed record CombatTestPending(string Id,ushort Opcode,Versioned Request,long Connection,long Authentication,
        uint Character,int Generation,string Session,int Map,string MapEpoch,AdventureMovementState Movement,long ViewEpoch,long Navigation,ulong Sent);
    private static bool IsCombatTestRequest(ushort opcode)=>opcode is CombatTestOp.StateRequest or CombatTestOp.Open or CombatTestOp.Command;
    private bool CombatTestUiAlive=>_ui is{} ui&&GodotObject.IsInstanceValid(ui)&&!ui.IsQueuedForDeletion();
    private bool CombatTestMutationPending=>_combatTestRequest?.Opcode==CombatTestOp.Command;
    private bool CombatTestOwner=>_combatTestMode&&_authenticated&&!_leaving&&_selected!=0&&_inAdventure&&!PathConnectionFaulted&&
        _cachedBusinessState is{Adventure:{} player} actor&&actor.CharacterId==_selected&&player.CharacterId==_selected&&player.CharacterGeneration==actor.Generation&&
        _adventureMovement is{} movement&&movement.CharacterId==_selected&&movement.CharacterGeneration==actor.Generation&&movement.GsMap==actor.GsMap;
    private bool CombatTestMapScopeCurrent=>CombatTestOwner&&_travelState is{} travel&&TravelStateCurrent(travel);
    private bool CombatTestPendingCurrent(CombatTestPending p)=>CombatTestMapScopeCurrent&&p.Connection==_connectionGeneration&&p.Authentication==_authenticationGeneration&&
        p.Character==_selected&&p.Generation==_cachedBusinessState!.Generation&&p.Session==_adventureMovement!.Session&&p.Map==_adventureMovement.GsMap&&p.MapEpoch==_travelState!.MapEpoch&&p.ViewEpoch==_adventure.LoadEpoch;
    partial void InitializeCombatTestAdditionalUi();
    partial void ObserveCombatTestAdditionalState(CombatTestState state,bool saved,bool intentResolved);
    partial void RetireCombatTestAdditionalUi(bool preserveSkills);
    partial void ProcessCombatTestAdditionalUi();
    partial void OpenCombatTestSkills(ref bool handled);
    partial void CombatTestAdditionalInput(InputEvent input,ref bool handled);
    private void InitializeCombatTest()
    {
        CombatTestLegacyWorldSync=OS.GetCmdlineUserArgs().Contains("--combat-test-legacy-world-sync",StringComparer.Ordinal);
        _ui.CombatTestNpcActionRequested+=CombatTestNpcAction;
        _ui.CombatTestNpcCloseRequested+=CancelCombatTestNpc;
        _ui.EquipmentDirectoryPageRequested+=RequestEquipmentDirectory;
        _ui.EquipmentDirectoryClosed+=CancelEquipmentDirectory;
        InitializeCombatTestAdditionalUi();InitializeCombatTestTravel();
    }
    private void RetireCombatTest(bool preserveSkills = false)
    {
        if(_pendingCombatTest is{} id)_pending.Remove(id);
        _pendingCombatTest=null;_combatTestRequest=null;_combatTestState=null;_combatTestStateSession=_combatTestStateMapEpoch="";_combatTestStateViewEpoch=0;
        _combatTestWorldSync.Clear();_equipmentDirectoryWanted=false;_equipmentDirectoryOwner=null;_equipmentDirectoryQueued=null;
        _combatTestMode=_combatTestSaved=_combatTestNpcWanted=_combatTestIntentResolved=false;_combatTestNextRead=_combatTestNextStateRead=0;
        if(CombatTestUiAlive){_ui.ResetCombatTestNpcMenu();_ui.ResetCombatTestReturn();_ui.ResetCombatTestStatus();}
        ClearCombatTestTargetInput();CancelCombatTestClickAttack("combat_session_retired");_adventure?.ClearCombatTestEquipment();_adventure?.ClearCombatTestVisual();_adventure?.ClearCombatTestActors();RetireCombatTestAdditionalUi(preserveSkills);
    }
    // Called only after the full World decoder and current owner/session/map/
    // sequence/revision controller gates accept this World.
    private void ObserveCombatTestWorld(AdventureWorldState world)
    {
        bool enabled=CombatTestWorldContract.Enabled(world.CombatTestPolicy);
        if(!enabled){if(_combatTestMode)RetireCombatTest();return;}
        if(!_combatTestMode){_combatTestMode=true;_combatTestNextRead=0;InvalidateOrdinaryCombat();RetireOrdinaryGrowth();}
    }
    private void CancelCombatTestNpc()
    {
        CancelEquipmentDirectory();
        _combatTestNpcWanted=false;
        if(CombatTestUiAlive)_ui.ResetCombatTestNpcMenu();
    }
    private void CancelCombatTestRead()
    {
        if(_combatTestRequest is{Opcode:CombatTestOp.StateRequest or CombatTestOp.Open} pending)
        {_pending.Remove(pending.Id);_pendingCombatTest=null;_combatTestRequest=null;}
    }
    private bool CombatTestContactCurrent=>CombatTestOwner&&_adventureMovement is{Saved:true,Moving:false} movement&&
        _adventureWorld is{Saved:true,Movement:{} worldMove} world&&world.CharacterId==_selected&&world.CharacterGeneration==movement.CharacterGeneration&&
        worldMove.Session==movement.Session&&worldMove.PositionRevision==movement.PositionRevision&&worldMove.LastSequence==movement.LastSequence&&
        world.Npcs.Any(n=>n.Key==CombatTestContract.NpcKey&&n.CanContact&&n.InteractionImplemented);
    private bool CombatTestForeignMutation=>NpcApproachMutationBusy||_pendingAdventureMovement is not null||_pendingTravel is{Opcode:FactionTravelOp.Commit}||
        _pathClient is{} path&&PathOwnsInput&&(path.Phase!=PathClientPhase.Active||path.LastInputSequence!=path.AuthorityInputSequence);
    private void OpenCombatTestNpc()
    {
        if(_combatTestWorldSync.Recovering||_combatTestWorldSync.Failed||!CombatTestContactCurrent||!AdventureGameplayReady||CombatTestForeignMutation||CombatTestMutationPending)return;
        CancelCombatTestRead();if(_pendingCombatTest is not null)return;
        CancelFactionTravelNavigation();CloseStarterStory();CloseActiveSkills();CloseCombatSkills();
        _ui.CloseModal();_combatTestNpcWanted=true;_combatTestNpcNavigation=_ui.CombatTestNavigationRevision;
        DispatchCombatTest(CombatTestOp.Open,new CombatTestOpenRequest{MovementSession=_adventureMovement!.Session});
        if(_combatTestRequest?.Opcode==CombatTestOp.Open)FaceDispatchedNpc(CombatTestContract.NpcKey);
    }
    private void RequestCombatTestState(int page=0)
    {
        // Read-only state remains available before native Ready, so a failed
        // resource load can still expose the server's field-return operation.
        // The dense field needs 78 pages. Fast clients previously requested a
        // missing page each frame and exhausted the Host's 60-request/s limit.
        // Share one monotonic read gate across page assembly and normal polls:
        // at most 20 reads/s leaves room for movement, heartbeats and commands.
        if(!CombatTestLegacySkillSync && (!_skillSyncNegotiated || page != 0))return;
        if(_combatTestWorldSync.Failed||!CombatTestMapScopeCurrent||_pendingCombatTest is not null||page<0||page>255||Time.GetTicksMsec()<_combatTestNextStateRead)return;
        DispatchCombatTest(CombatTestOp.StateRequest,new CombatTestStateRequest{SkillPage=page,WorldSync=WorldSyncEnabled?_combatTestWorldSync.Request(CurrentWorldSyncOwner()):null});
    }
    private void DispatchCombatTest(ushort opcode,Versioned request)
    {
        if (!LegacyGameplayEnabled) return;
        if(!CombatTestLegacySkillSync&&!_skillSyncNegotiated)return;
        if(!CombatTestMapScopeCurrent||_pendingCombatTest is not null||_pending.Count>=32||!_connection.Connected)return;
        if(request is CombatTestStateRequest {SkillPage:>0})_skillSyncNonzeroPages++;
        request=request with{RequestId=Guid.NewGuid().ToString("N")};var movement=_adventureMovement!;
        _combatTestRequest=new(request.RequestId,opcode,request,_connectionGeneration,_authenticationGeneration,_selected,
            movement.CharacterGeneration,movement.Session,movement.GsMap,_travelState!.MapEpoch,movement,_adventure.LoadEpoch,_ui.CombatTestNavigationRevision,Time.GetTicksMsec());
        _pendingCombatTest=request.RequestId;
        if(opcode==CombatTestOp.StateRequest)_combatTestNextStateRead=Time.GetTicksMsec()+(CombatTestLegacySkillSync?CombatTestStateReadIntervalMs:500);
        _pending.Add(request.RequestId,new(opcode,_connectionGeneration,_authenticationGeneration,_selected));
        // A read-only poll must not cancel Godot's held button. Mutations and
        // genuinely stale snapshots still lock the menu until authority returns.
        _ui.SetCombatTestNpcBusy(opcode!=CombatTestOp.StateRequest||!CombatTestSnapshotCurrent(out _));
        _=_connection.SendAsync(opcode,request);
    }
    private void CombatTestNpcAction(CombatTestState shown,string action)
    {
        if(!ReferenceEquals(shown,_combatTestState)||!_combatTestNpcWanted||!_ui.CombatTestNpcOpen||
            _ui.CombatTestNavigationRevision!=_combatTestNpcNavigation||!CombatTestEnvelope.IsTownAction(action)||
            shown.Menu.SingleOrDefault(x=>x.Action==action) is not{Enabled:true}||!CombatTestContactCurrent)return;
        if(action=="travel-out"&&AdventureMapProfiles.Find(105,10008) is null){_ui.SetAdventureNotice("野外地图客户端接线尚未就绪");return;}
        // The explicit user command takes priority over an outstanding read.
        // Retire only its client owner; its late reply cannot match the command.
        // Existing snapshot/CAS/menu-token checks remain mandatory below.
        if(_combatTestRequest?.Opcode==CombatTestOp.StateRequest)CancelCombatTestRead();
        if(!SendCombatTestAction(new CombatTestActionRequest{Action=action,TargetMap=action=="travel-out"?105:0}))
        {
            _ui.SetCombatTestNpcBusy(!CombatTestSnapshotCurrent(out _));
            _ui.SetCombatTestNpcNotice("状态正在同步，操作尚未提交，请稍后重试。");_combatTestNextRead=0;
        }
    }
    private bool SendCombatTestAction(CombatTestActionRequest intent)
    {
        bool returning=intent.Action=="travel-return";
        if(!CombatTestSnapshotCurrent(out _)||_pendingCombatTest is not null||CombatTestForeignMutation||
            _adventureMovement is not{Moving:false,Saved:true} movement||!returning&&!AdventureGameplayReady||
            !returning&&_combatTestState!.Hp<=0)return false;
        var state=_combatTestState!;
        if(CombatTestEnvelope.IsTownAction(intent.Action)&&
            (!CombatTestContactCurrent||state.MenuToken.Length==0||state.MenuExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()||
             state.Menu.SingleOrDefault(m=>m.Action==intent.Action) is not{Enabled:true}))return false;
        var request=intent with{OperationId=Guid.NewGuid().ToString("N"),Generation=state.Generation,ExpectedActorRevision=state.ActorRevision,
            ExpectedPlayerRevision=state.PlayerRevision,ExpectedTestRevision=state.Revision,MovementSession=movement.Session,
            MenuToken=CombatTestEnvelope.IsTownAction(intent.Action)?state.MenuToken:""};
        DispatchCombatTest(CombatTestOp.Command,request);return _combatTestRequest?.Request==request||_combatTestRequest?.Request is CombatTestActionRequest sent&&sent.OperationId==request.OperationId;
    }
    private void HandleCombatTestPacket(Packet packet)
    {
        if(!CombatTestEnvelope.TryTransportReply(packet,out var reply))
        {
            if(WorldSyncEnabled&&_combatTestRequest is{} malformed&&CombatTestPendingCurrent(malformed)&&
                CombatTestEnvelope.MatchesIdentity(packet,malformed.Id,malformed.Opcode))RecoverCombatTestWorld("world_sync_transport_invalid");
            return;
        }
        if(_combatTestRequest is not{} pending||!CombatTestPendingCurrent(pending)||
            pending.Id!=reply.RequestId||pending.Opcode!=reply.RequestOpcode||!Match(reply.RequestId,reply.RequestOpcode,out var owner)||owner.Character!=_selected)return;
        if(reply.Code=="combat_test_world_sync_request_invalid")
        {ConnectionLost("世界同步请求或协议版本不匹配，请使用配套客户端与服务端，或显式启用兼容模式后重新连接");return;}
        var state=reply.State;
        if(_combatTestWorldSync.Recovering&&(!reply.Accepted||!reply.Saved||state is null))
        {ConnectionLost("世界同步完整恢复未成功，请重新登录");return;}
        if(reply.SkillsDetached != !CombatTestLegacySkillSync) { if(!CombatTestLegacySkillSync)FailIndependentSkills("skill_sync_negotiation_required"); return; }
        if(state is not null&&(state.CharacterId!=pending.Character||state.Generation!=pending.Generation))return;
        if(state is not null&&state.SkillPage!=(pending.Request is CombatTestStateRequest pageRequest?pageRequest.SkillPage:0))return;
        if(reply.Code is "business_cold_reload_required" or "combat_test_recovery_required"||reply.Accepted&&(state is null||pending.Opcode==CombatTestOp.Command&&!reply.Saved))
        {ConnectionLost("测试操作结果需要重新登录核对存档，当前会话已停止");return;}
        if(reply.Accepted&&pending.Request is CombatTestActionRequest{Action:"travel-out" or "travel-return"} destination&&state!.Map!=destination.TargetMap)return;
        if(state is not null&&state.Map!=pending.Map&&(!reply.Accepted||!reply.Saved||
            pending.Request is not CombatTestActionRequest{Action:"travel-out" or "travel-return"} travel||state.Map!=travel.TargetMap))return;
        if(reply.Accepted&&!reply.WasReplay&&pending.Request is CombatTestActionRequest command&&state is{} saved&&
            (saved.ActorRevision<=command.ExpectedActorRevision||saved.PlayerRevision<=command.ExpectedPlayerRevision||saved.Revision<=command.ExpectedTestRevision))return;
        if(state is not null&&_combatTestState is{} previous&&(state.Revision<previous.Revision||state.ActorRevision<previous.ActorRevision||state.PlayerRevision<previous.PlayerRevision)){if(WorldSyncEnabled)RecoverCombatTestWorld("world_sync_revision_regression");return;}
        CombatTestWorldSyncBuffer.Candidate? worldCandidate=null;
        bool traveling=state is not null&&state.Map!=pending.Map;
        if(!WorldSyncEnabled && reply.WorldSync is not null){ConnectionLost("世界同步版本不匹配，请重新连接配套服务端");return;}
        if(WorldSyncEnabled&&reply.Saved&&state is not null&&!traveling)
        {
            var transport=reply;
            // A normal business refusal remains a full legacy-shaped reply.
            // Validate it as a snapshot, but do not advertise a negotiated cursor.
            if(!reply.Accepted&&reply.WorldSync is null&&CombatTestEnvelope.Valid(state,reply.SkillsDetached)&&CombatTestItemGate.ValidInventory(state))
                transport=reply with{WorldSync=CombatTestWorldSyncCodec.Snapshot(state)};
            if(!_combatTestWorldSync.TryPrepare(WorldSyncOwner(pending),transport,out var prepared))
            {RecoverCombatTestWorld("world_sync_candidate_invalid");return;}
            worldCandidate=prepared;state=prepared.State;reply=reply with{State=state};
        }
        else if(reply.WorldSync is{} metadata&&(!reply.Saved||state is null||
            !CombatTestWorldSyncCodec.ValidMetadata(metadata)||metadata.Inventory.Mode!="snapshot"||metadata.Monsters.Mode!="snapshot"||
            !CombatTestEnvelope.Valid(state,reply.SkillsDetached)||metadata.Inventory.Hash!=CombatTestWorldSyncCodec.InventoryHash(state)||
            metadata.Monsters.Hash!=CombatTestWorldSyncCodec.MonsterHash(state)||metadata.Inventory.Count!=state.Items.Count||metadata.Monsters.Count!=(state.Combat?.Monsters.Count??0)))
        {RecoverCombatTestWorld("world_sync_full_metadata_invalid");return;}
        else if(state is not null&&(!CombatTestEnvelope.Valid(state,reply.SkillsDetached)||WorldSyncEnabled&&!CombatTestItemGate.ValidInventory(state)))
        {if(WorldSyncEnabled)RecoverCombatTestWorld("world_sync_full_invalid");return;}
        if(!DirectoryReplyMatches(pending,reply))return;
        _pending.Remove(pending.Id);_pendingCombatTest=null;_combatTestRequest=null;_ui.SetCombatTestNpcBusy(false);_ui.SetEquipmentDirectoryBusy(false);
        if(pending.Request is CombatTestStateRequest{EquipmentDirectory:not null}&&!reply.Accepted){_equipmentDirectoryOwner=null;_ui.ResetEquipmentDirectory();}
        if(pending.Opcode==CombatTestOp.Command)_combatTestIntentResolved=true;
        _combatTestNextRead=Time.GetTicksMsec()+500;
        if(state is not null&&state.Map!=pending.Map)
        {
            if(!reply.Accepted||!reply.Saved||pending.Request is not CombatTestActionRequest{Action:"travel-out" or "travel-return"})return;
            // Server committed the map. Discard old geometry and request the new
            // canonical actor/movement/World/Ready sequence; never assign a map.
            RetireAdventureMovement(preserveCombatSkills: true);Send(BusinessOp.StateRequest,new EmptyRequest());return;
        }
        if(state is not null)
        {
            // Capture the prior complete Saved skill book before replacing its state.
            var visualLearned=CaptureCombatTestVisualExecution(pending.Request as CombatTestActionRequest,pending.Movement);
            if(worldCandidate is not null)
            {
                _combatTestWorldSync.Commit(worldCandidate,reply.WorldSync is not null);
                if(reply.WorldSync is {Inventory.Mode:"unchanged",Monsters.Mode:"unchanged"})_worldSyncUnchanged++;
                else _worldSyncSnapshots++;
            }
            _combatTestState=state;_combatTestStateSession=pending.Session;_combatTestStateMapEpoch=pending.MapEpoch;_combatTestStateViewEpoch=pending.ViewEpoch;_combatTestSaved=reply.Saved;
            if(reply.Saved&&!WantedEnvelopeProbeOnly)
            {
                _adventure.ObserveCombatTestVisualReply(reply,pending.Request as CombatTestActionRequest,
                    pending.Movement,pending.Authentication,pending.MapEpoch,pending.ViewEpoch,visualLearned);
                _adventure.ApplyCombatTest(state,pending.Movement,pending.Authentication,pending.MapEpoch,pending.ViewEpoch);
                _adventure.ObserveCombatTestEquipment(state,pending.Movement,pending.Authentication,pending.MapEpoch,pending.ViewEpoch);
            }
            _ui.ObserveCombatTestStatus(state,reply.Saved);
            ObserveCombatTestAdditionalState(state,reply.Saved,_combatTestIntentResolved);
            ObserveEquipmentDirectoryState(state,reply.Saved);
            if(reply.Saved)_combatTestIntentResolved=false;
        }
        else _combatTestSaved=false;
        if(_combatTestNpcWanted&&_ui.CombatTestNavigationRevision==_combatTestNpcNavigation&&state is{Map:100}&&
            reply.Saved&&CombatTestContactCurrent&&state.MenuToken.Length>0&&state.MenuExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())
        {
            string notice=!reply.Accepted?"操作未完成："+ExplainCombatTestRejection(reply.Code,state):
                pending.Request is CombatTestActionRequest completed?"已确认并保存：“"+(state.Menu.SingleOrDefault(m=>m.Action==completed.Action)?.Label??completed.Action)+"”。":"";
            _ui.ShowCombatTestNpcMenu(state,_cachedBusinessState!.Name,false,notice,AdventureMapProfiles.Find(105,10008) is not null);
            _combatTestNpcNavigation=_ui.CombatTestNavigationRevision;
        }
        ConfirmCombatTestSkillRecord(pending,reply);
        if(!reply.Accepted)_ui.SetAdventureNotice("测试操作未完成："+ExplainCombatTestRejection(reply.Code,state),true);
        else if(pending.Opcode==CombatTestOp.Command)_ui.SetAdventureNotice("测试操作已确认 · 已保存");
    }
    private bool CombatTestActionMatches(ActionResult result)=>_combatTestRequest is{} p&&CombatTestPendingCurrent(p)&&p.Id==result.RequestId&&p.Opcode==result.RequestOpcode;
    private bool CombatTestActionFailure(ActionResult result)
    {
        if(!IsCombatTestRequest(result.RequestOpcode)||!CombatTestActionMatches(result))return false;
        if(_combatTestRequest?.Request is CombatTestStateRequest {WorldSync:not null})
        {ConnectionLost("世界同步请求被服务端拒绝，请使用配套客户端与服务端，或显式启用兼容模式后重新连接："+result.Error);return true;}
        if(_combatTestWorldSync.Recovering)
        {ConnectionLost("世界同步完整恢复被服务端拒绝，请重新登录："+result.Error);return true;}
        if(result.Success||result.Error is "business_cold_reload_required" or "combat_test_recovery_required")
        {ConnectionLost("测试操作结果需要重新登录核对存档");return true;}
        if(_combatTestRequest!.Opcode==CombatTestOp.Command)_combatTestIntentResolved=true;
        RejectCombatTestSkillRecord(_combatTestRequest!,result.Error);
        _pendingCombatTest=null;_combatTestRequest=null;_combatTestSaved=false;_combatTestNextRead=0;
        _ui.SetCombatTestNpcBusy(true);_ui.SetCombatTestNpcNotice("操作未完成："+ExplainCombatTestRejection(result.Error,null));_ui.SetAdventureNotice("测试操作未完成："+ExplainCombatTestRejection(result.Error,null),true);return true;
    }
    private void ProcessCombatTest()
    {
        ProcessCombatTestTravel();
        if(!CombatTestOwner)return;
        ProcessIndependentSkills();
        if(_combatTestNpcWanted&&_ui.CombatTestNavigationRevision!=_combatTestNpcNavigation){_combatTestNpcWanted=false;_ui.ResetCombatTestNpcMenu();}
        if(_combatTestRequest is{} pending&&Time.GetTicksMsec()-pending.Sent>=5000)
        {
            if(_combatTestWorldSync.Recovering){ConnectionLost("世界同步完整恢复超时，请重新登录");return;}
            if(pending.Opcode==CombatTestOp.Command){UnknownCombatTestSkillRecord(pending.Id);ConnectionLost("未收到测试操作确认，请重新登录核对服务器存档");return;}
            _pending.Remove(pending.Id);_pendingCombatTest=null;_combatTestRequest=null;_combatTestSaved=false;
            if(pending.Request is CombatTestStateRequest{EquipmentDirectory:not null}){_equipmentDirectoryOwner=null;_ui.ResetEquipmentDirectory();}
            if(pending.Opcode==CombatTestOp.Open)CancelCombatTestNpc();
        }
        ProcessCombatTestAdditionalUi();
        ProcessCombatTestClickAttack();
        ProcessEquipmentDirectory();
        if(_pendingCombatTest is null&&Time.GetTicksMsec()>=_combatTestNextRead)RequestCombatTestState();
        if(_ui.CombatTestNpcOpen)_ui.SetCombatTestNpcBusy(_combatTestRequest is {Opcode:not CombatTestOp.StateRequest}||!CombatTestSnapshotCurrent(out _));
    }
    private bool CombatTestInput(InputEvent input)
    {
        if(!CombatTestOwner)return false;
        if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}&&(_combatTestNpcWanted||_ui.CombatTestNpcOpen))
        {CancelCombatTestNpc();GetViewport().SetInputAsHandled();return true;}
        bool handled=false;CombatTestAdditionalInput(input,ref handled);
        if(handled){_combatTestNpcWanted=false;GetViewport().SetInputAsHandled();return true;}
        if (CancelPendingCombatTestAttackInput(input)) return true;
        return CombatTestTargetInput(input);
    }
    // A saved test view can predate a completed movement tick. Cover every
    // already admitted canonical watermark before issuing any new mutation.
    // A command reply may legitimately lead the next actor/world/movement packet.
    private bool CombatTestSnapshotCurrent(out string reason)
    {
        reason="测试状态正在同步，请稍候";
        if(_combatTestWorldSync.Recovering||_combatTestWorldSync.Failed||!CombatTestMapScopeCurrent||_combatTestStateMapEpoch!=_travelState!.MapEpoch||!_combatTestSaved||_combatTestState is not{Enabled:true} s||
            _cachedBusinessState is not{Adventure:{} player} actor||_adventureMovement is not{} movement||
            s.CharacterId!=_selected||s.Generation!=actor.Generation||s.Map!=actor.GsMap||
            movement.CharacterId!=_selected||movement.CharacterGeneration!=actor.Generation||movement.GsMap!=s.Map||
            player.CharacterId!=_selected||player.CharacterGeneration!=actor.Generation||
            string.IsNullOrEmpty(movement.Session)||_combatTestStateSession!=movement.Session||
            actor.Revision<1||player.Revision<1||movement.PositionRevision<1)return false;
        long playerWatermark=Math.Max(player.Revision,movement.PositionRevision);
        // The resource-failure return route may have no World yet. If present,
        // only the currently admitted same-owner/map/session World is usable.
        if(_adventureWorld is{} world)
        {
            if(world.CharacterId!=_selected||world.CharacterGeneration!=actor.Generation||world.GsMap!=s.Map||
                world.Self is not{} worldPlayer||worldPlayer.CharacterId!=_selected||worldPlayer.CharacterGeneration!=actor.Generation||worldPlayer.Revision<1||
                world.Movement is not{} worldMovement||worldMovement.CharacterId!=_selected||worldMovement.CharacterGeneration!=actor.Generation||
                worldMovement.GsMap!=s.Map||worldMovement.Session!=movement.Session||worldMovement.PositionRevision<1)return false;
            playerWatermark=Math.Max(playerWatermark,Math.Max(worldPlayer.Revision,worldMovement.PositionRevision));
        }
        if(s.ActorRevision<actor.Revision||s.PlayerRevision<playerWatermark)return false;
        reason="";return true;
    }

}
