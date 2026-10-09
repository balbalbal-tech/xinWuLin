using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    internal async Task RunQuest283GateProbe()
    {
        SetProcess(false); // Isolated fixture has no TCP peer; drive only explicit controller cases.
        int checks=0; void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);checks++;GD.Print("PASS QUEST283_GATE "+label);}
        string session=new('4',32),token=new('a',64),operation=new('2',32);
        var player=new AdventurePlayerSummary{CharacterId=1,CharacterGeneration=1,Revision=10,AppearanceId=1011,Gender="male",Hp=100,MaxHp=100,PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=token};
        var actor=new BusinessActorState{CharacterId=1,Generation=1,Revision=10,GsMap=100,Name="隔离283测试",Level=1,Adventure=player};
        var point=new Vec3(74.41600036621094f,0,79.4822998046875f);
        var movement=new AdventureMovementState{CharacterId=1,CharacterGeneration=1,PositionRevision=3,Session=session,PolicyId=AdventureMapProfiles.Quanzhou.Policy,PolicyVersion=1,NavigationSha256=AdventureMapProfiles.Quanzhou.NavigationHash,GsMap=100,ClientMap=10025,Position=point with{X=point.X-.5f},Destination=point with{X=point.X-.5f},Saved=true,Speed=4};
        var npc=new AdventureVisibleNpc("yesou","野叟","npc_10045",point,270,true,true);
        var guide=new AdventureVisibleNpc("sect-guide","门派接引人","npc_10041",new(77.80000305175781f,0,53.099998474121094f),180,false,true);
        var world=new AdventureWorldState{CharacterId=1,CharacterGeneration=1,Sequence=1,PolicyId=movement.PolicyId,PolicyVersion=1,NavigationSha256=movement.NavigationSha256,GsMap=100,ClientMap=10025,Saved=true,Self=player,Movement=movement,Npcs=[npc,guide]};
        var travel=new FactionTravelState{CharacterId=1,Generation=1,PlayerRevision=10,ActorRevision=10,Enabled=false,Saved=true,Phase="disabled",GsMap=100,ClientMap=10025,ProfileId=movement.PolicyId,ProfileRevision=1,ProfileSemanticSha256=FactionTravelContract.QuanzhouSemanticSha256,NavigationSha256=movement.NavigationSha256,MovementSession=session};
        var task=new StarterStoryTaskState(283,Quest283Contract.TaskName,"yesou","xuan-ci",false,false,false,true,false,"","",Quest283Envelope.AcceptDialogue,[]);
        var state=new Quest283State{Enabled=true,Saved=true,CharacterId=1,Generation=1,ActorRevision=10,PlayerRevision=10,PositionRevision=3,GsMap=100,ClientMap=10025,MovementSession=session,MapEpoch="initial",Task=task};
        var menu=new Quest283Menu(token,"yesou","野叟",24849,1116,"accept",10,10,3,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+30000);
        long fixtureConnection = _connectionGeneration, fixtureAuthentication = _authenticationGeneration, fixtureAdventure = _adventureEpoch;
        void Setup()
        {
            _connectionGeneration=fixtureConnection;_authenticationGeneration=fixtureAuthentication;_adventureEpoch=fixtureAdventure;
            CloseQuest283(); _ordinaryCombatLife.Reset(); _quest283SentCommits.Clear(); _quest283Unavailable=false; _quest283ProbeAttempted=true; _quest283RefreshWanted=false;
            _authenticated=true;_selected=1;_inAdventure=true;_leaving=false;_cachedBusinessState=actor;_adventureMovement=movement;_adventureWorld=world;_travelState=travel;
            _ui.ShowAdventureWorld(actor);_quest283State=state;_pendingAdventureMovement=null;_pendingStarterStory=null;_pendingTravel=null;
        }
        Quest283Reply Pending(ushort opcode=Quest283Op.Open)
        {
            string id=Guid.NewGuid().ToString("N");Versioned request=opcode==Quest283Op.Commit?new Quest283CommitRequest{RequestId=id,OperationId=operation,Action="accept",ExpectedActorRevision=10,ExpectedPlayerRevision=10}:new Quest283OpenRequest{RequestId=id,NpcKey="yesou"};
            _quest283View="npc";_quest283NpcIntent="yesou";
            _pendingQuest283=new(opcode,request,_connectionGeneration,_authenticationGeneration,_adventureEpoch,_quest283Epoch,1,1,session,"initial",3,10,10,"yesou",Time.GetTicksMsec());
            _pending[id]=new(opcode,_connectionGeneration,_authenticationGeneration,1);
            if(opcode==Quest283Op.Commit)_quest283SentCommits[id]=_pendingQuest283;
            return new Quest283Reply{RequestId=id,RequestOpcode=opcode,Accepted=true,Saved=true,State=state with{Menu=menu}};
        }
        Packet Wire(Quest283Reply reply)=>new(Quest283Op.Reply,WireJson.Encode(reply));
        Setup();Check(!CanSendQuest283(),"no_native_scene_cannot_interact_even_when_travel_disabled");
        _adventure.Apply(actor,movement,_authenticationGeneration,"initial"); _adventure.ApplyWorld(world);
        ulong readyDeadline=Time.GetTicksMsec()+120000;
        while(!_adventure.ReadyFor(movement,_authenticationGeneration,"initial"))
        { if(_adventure.Phase=="failed"||Time.GetTicksMsec()>readyDeadline)throw new InvalidOperationException("real_source_scene_ready_required");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame); }
        menu=menu with{ExpiresUnixMs=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+30000};
        Check(_adventure.Player?.NativePresentation==true&&_adventure.ReadyFor(movement,_authenticationGeneration,"initial"),"actual_native_scene_and_npcs_ready");
        Check(CanSendQuest283(),"stopped_ready_gate");_travelState=null;Check(!CanSendQuest283(),"descriptor_missing");
        _travelState=travel with{Enabled=true,Phase="loading",MapLoadToken=token};Check(!CanSendQuest283(),"map_loading");
        _travelState=travel with{Enabled=true,Phase="ready",MapEpoch=token};Check(!CanSendQuest283(),"ready_wrong_actual_scene_binding");
        Setup();_adventureMovement=movement with{Moving=true};Check(!CanSendQuest283(),"still_moving");
        Setup();_adventureMovement=movement with{Saved=false};Check(!CanSendQuest283(),"unsaved_position");
        Setup();_pendingAdventureMovement=new("stop",AdventureMovementOp.Stop,_adventureEpoch,1,1,session);Check(!CanSendQuest283(),"stop_waiting_ack");
        Setup();_adventureMovement=movement with{CharacterId=2};_travelState=travel with{CharacterId=2};Check(!CanSendQuest283(readOnly:true),"read_owner_requires_selected_movement_character");
        Setup();_adventureWorld=world with{Saved=false};Check(!CanSendQuest283(),"unsaved_world");
        Setup();_adventureWorld=world with{Self=player with{Hp=0}};Check(!CanSendQuest283(),"death_world");
        Setup();_cachedBusinessState=actor with{Adventure=player with{Hp=0}};Check(!CanSendQuest283(),"death_actor");
        Setup();_ordinaryCombatLife.ObserveDeath(OrdinaryCombatLifeOwner,11);
        Check(!CanSendQuest283()&&!CanSendQuest283(readOnly:true),"life23_newer_skill_death_blocks_quest_with_older_alive_world");
        _ordinaryCombatLife.ObserveWorld(OrdinaryCombatLifeOwner,11,100);Check(!CanSendQuest283(),"same_revision_alive_cannot_reenable_quest");
        _ordinaryCombatLife.ObserveWorld(OrdinaryCombatLifeOwner,12,100);Check(CanSendQuest283(),"strictly_newer_world_revival_reenables_quest_gate");
        Setup();_leaving=true;Check(!CanSendQuest283(),"leaving_character");
        Setup();_quest283Unavailable=true;Check(!CanSendQuest283(),"unsupported_no_retry");
        Setup();var valid=Pending();Handle(Wire(valid));Check(_pendingQuest283 is null&&_quest283PresentedMenu is not null&&_quest283State?.Menu?.NpcKey=="yesou","matched_open_only_creates_menu");
        if (OS.GetEnvironment("QUEST283_RED_CASE") != "cached-story")
        {
            Setup();var expiredIntent=Pending();_quest283IntentDeadline=Time.GetTicksMsec()-1;
            Handle(Wire(expiredIntent));Check(_pendingQuest283 is null&&_quest283PresentedMenu is null&&_quest283View=="","earlier_total_intent_expires_before_fresh_open_rpc");
            Setup();var freshIntent=Pending();_quest283IntentDeadline=Time.GetTicksMsec()+5000;
            Handle(Wire(freshIntent));Check(_pendingQuest283 is null&&_quest283PresentedMenu is not null,"new_owner_after_intent_expiry_can_open_normally");
        }
        Setup();var lateOpen=Pending();_pendingQuest283=_pendingQuest283! with{Sent=unchecked(Time.GetTicksMsec()-5000UL)};
        Handle(Wire(lateOpen));Check(_pendingQuest283 is null&&_quest283PresentedMenu is null&&_quest283View=="","expired_open_handle_before_process_cannot_reopen");
        Setup();var lateCommit=Pending(Quest283Op.Commit);_pendingQuest283=_pendingQuest283! with{Sent=unchecked(Time.GetTicksMsec()-5001UL)};
        var committed=state with{Phase="accepted",ActorRevision=11,PlayerRevision=11,AcceptanceOperationId=operation,AcceptanceReceiptSha256=token,Task=task with{Accepted=true,CanAccept=false,ObjectiveMet=true}};
        Handle(Wire(lateCommit with{OperationId=operation,State=committed}));Check(_pendingQuest283 is null&&_quest283State?.Phase=="unaccepted"&&_quest283PresentedMenu is null&&_quest283View==""&&_ui.AdventureNotice.Contains("尚未收到任务操作结果")&&!_ui.AdventureNotice.Contains("任务已接受"),"expired_commit_handle_before_process_stays_unknown_without_gain");
        Setup();var lateFailure=Pending();_pendingQuest283=_pendingQuest283! with{Sent=unchecked(Time.GetTicksMsec()-5000UL)};
        Handle(new(Op.Result,WireJson.Encode(new ActionResult{RequestId=lateFailure.RequestId,RequestOpcode=Quest283Op.Open,Success=false,Error="operation_unavailable_in_business_profile"})));
        Check(_pendingQuest283 is null&&!_quest283Unavailable&&_quest283View=="","expired_action_result_cannot_disable_current_capability");
        Check(!Quest283DeadlineExpired(10000,14999)&&Quest283DeadlineExpired(10000,15000)&&Quest283DeadlineExpired(10000,15001),"monotonic_exact_5000ms_boundary");
        Setup();var closed=Pending();CloseQuest283();Handle(Wire(closed));Check(_quest283PresentedMenu is null&&_quest283View==""&&_quest283State?.Menu is null,"close_rejects_late_open");
        Setup();var escaped=Pending();bool handled=StarterStoryInput(new InputEventKey{Pressed=true,Keycode=Key.Escape});Handle(Wire(escaped));Check(handled&&_selected==1&&_quest283View==""&&_quest283PresentedMenu is null,"escape_pending_closes_without_leaving_character_or_reopening");
        Setup();var old=Pending();CloseQuest283();var newer=Pending();Handle(Wire(old));Check(_pendingQuest283?.Request.RequestId==newer.RequestId&&_quest283PresentedMenu is null,"old_open_cannot_steal_new_pending");
        Handle(Wire(newer));Check(_pendingQuest283 is null&&_quest283PresentedMenu is not null,"newer_open_survives");
        foreach(string reason in new[]{"connection","authentication","adventure","ui","character","generation","session","epoch","position","contact","death"})
        {
            Setup();var stale=Pending();
            switch(reason){case"connection":_connectionGeneration++;break;case"authentication":_authenticationGeneration++;break;case"adventure":_adventureEpoch++;break;
            case"ui":_quest283Epoch++;break;case"character":_selected=2;break;case"generation":_cachedBusinessState=actor with{Generation=2};break;
            case"session":_adventureMovement=movement with{Session=operation};break;case"epoch":_travelState=travel with{MapEpoch=token};break;
            case"position":_adventureMovement=movement with{PositionRevision=4};break;case"contact":_adventureWorld=world with{Npcs=[npc with{CanContact=false}]};break;
            case"death":_adventureWorld=world with{Self=player with{Hp=0}};break;}
            Handle(Wire(stale));Check(_quest283PresentedMenu is null,"reject_stale_"+reason);
        }
        Setup();var shaolinMovement=movement with{GsMap=204,ClientMap=10007,PolicyId=AdventureMapProfiles.Shaolin.Policy,NavigationSha256=AdventureMapProfiles.Shaolin.NavigationHash};
        var xuanci=new AdventureVisibleNpc("xuan-ci","玄慈","npc_10018",new(102.88800048828125f,0,70.89469909667969f),180,true,true);
        var offeredWorld=world with{GsMap=204,ClientMap=10007,Movement=shaolinMovement,Npcs=[xuanci]};
        _quest283State=null;Check(!Quest283WorldObserved(offeredWorld).Npcs[0].InteractionImplemented,"world_flag_alone_cannot_enable_xuanci");
        Check(!Quest283Monotonic(state,state with{Experience=500}),"same_revision_experience_conflict_rejected");
        Check(!Quest283Monotonic(state,state with{Phase="accepted",AcceptanceOperationId=operation,AcceptanceReceiptSha256=token}),"new_receipt_requires_revision_advance");
        Setup();var duplicate=Pending();Check(!CanSendQuest283(),"double_click_blocked_by_pending");Handle(Wire(duplicate with{RequestId=Guid.NewGuid().ToString("N")}));Check(_pendingQuest283 is not null,"wrong_request_id_ignored");
        Setup();var unavailable=Pending(Quest283Op.StateRequest);Handle(new(Op.Result,WireJson.Encode(new ActionResult{RequestId=unavailable.RequestId,RequestOpcode=Quest283Op.StateRequest,Success=false,Error="operation_unavailable_in_business_profile"})));
        Check(_quest283Unavailable&&_pendingQuest283 is null&&_quest283View==""&&!CanSendQuest283(),"unsupported_wire_retires_once_without_retry");
        for(int i=0;i<5;i++)ProcessQuest283();Check(_pendingQuest283 is null,"unsupported_process_stays_idle");
        Setup();_quest283State=null;Handle(new(Quest283Op.Changed,WireJson.Encode(new Quest283Changed{State=state})));Check(_quest283State is null&&_quest283PresentedMenu is null,"unsolicited_changed_cannot_create_state_or_window");
        Setup();var inflight=Pending();Handle(new(Quest283Op.Changed,WireJson.Encode(new Quest283Changed{State=state})));Check(_pendingQuest283?.Request.RequestId==inflight.RequestId,"changed_cannot_ack_pending");
        Setup();var commit=Pending(Quest283Op.Commit);Check(!CanSendAdventureMovement(AdventureMovementOp.Move),"pending_commit_blocks_new_move");CloseQuest283();
        var finished=state with{Phase="accepted",ActorRevision=11,PlayerRevision=11,AcceptanceOperationId=operation,AcceptanceReceiptSha256=token,Task=task with{Accepted=true,CanAccept=false,ObjectiveMet=true}};
        Handle(Wire(commit with{OperationId=operation,State=finished}));Check(_quest283State?.Phase=="unaccepted"&&_quest283PresentedMenu is null,"closed_commit_does_not_award_or_reopen");
        Setup();var observed=Pending();Handle(Wire(observed));_adventureWorld=world with{Npcs=[npc with{CanContact=false}]};Quest283MovementObserved();Check(_quest283PresentedMenu is null&&_quest283View=="","contact_loss_retires_menu");
        menu=menu with{ExpiresUnixMs=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+30000};
        RunQuest283ChangedProbe(Check,Setup,state,actor,movement,world);
        await RunQuest283CommitBarrierProbe(Check,Setup,state,actor,movement,world);
        menu=menu with{ExpiresUnixMs=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+30000}; // New isolated sender fixture, not a renewed RPC.
        await RunQuest283SenderProbe(Check, Setup, state, menu, actor, movement, world, travel);
        Setup();Pending();RetireAdventureMovement();Check(_pendingQuest283 is null&&_quest283State is null&&_quest283View=="","map_retirement_clears_owner");
        Setup();Pending();var before=_connection;RetireConnection();Check(!ReferenceEquals(before,_connection)&&_pendingQuest283 is null&&_quest283State is null,"new_connection_clears_quest_state");
        for(int i=0;i<4;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        foreach(bool timeout in new[]{false,true})
        {
            Setup();var issued=Pending(Quest283Op.Commit);var connection=_connection;
            if(timeout){_pendingQuest283=_pendingQuest283! with{Sent=unchecked(Time.GetTicksMsec()-5000UL)};ProcessQuest283();}else CloseQuest283();
            Check(_pendingQuest283 is null&&_quest283SentCommits.ContainsKey(issued.RequestId),"closed_or_expired_commit_keeps_safety_identity_"+timeout);
            var fatal=new ActionResult{RequestId=issued.RequestId,RequestOpcode=Quest283Op.Commit,Success=false,Error="business_cold_reload_required"};
            Handle(new(Op.Result,WireJson.Encode(fatal with{RequestId=Guid.NewGuid().ToString("N")})));Check(ReferenceEquals(connection,_connection),"unknown_fatal_cannot_lock_"+timeout);
            Handle(new(Op.Result,WireJson.Encode(fatal with{Success=true})));Check(ReferenceEquals(connection,_connection),"success_true_pseudo_fatal_rejected_"+timeout);
            Handle(new(Op.Result,WireJson.Encode(fatal)));Check(!ReferenceEquals(connection,_connection)&&!_authenticated&&_quest283SentCommits.Count==0,"matching_retired_commit_fatal_requires_cold_login_"+timeout);
            var fresh=_connection;Handle(new(Op.Result,WireJson.Encode(fatal)));Check(ReferenceEquals(fresh,_connection),"fatal_replay_cannot_lock_new_connection_"+timeout);
        }
        foreach(string identity in new[]{"connection","authentication","selection","generation"})
        {
            Setup();var issued=Pending(Quest283Op.Commit);CloseQuest283();var connection=_connection;
            if(identity=="connection")_connectionGeneration++;else if(identity=="authentication")_authenticationGeneration++;else if(identity=="selection")_adventureEpoch++;else _cachedBusinessState=actor with{Generation=2};
            Handle(new(Op.Result,WireJson.Encode(new ActionResult{RequestId=issued.RequestId,RequestOpcode=Quest283Op.Commit,Success=false,Error="business_cold_reload_required"})));
            Check(ReferenceEquals(connection,_connection),"retired_identity_fatal_cannot_lock_new_owner_"+identity);
        }
        Setup();var replyFatal=Pending(Quest283Op.Commit);CloseQuest283();var heldConnection=_connection;
        var fatalReply=replyFatal with{Accepted=false,Saved=false,State=null,Code="quest283_cold_reload_required",OperationId=operation};
        Handle(Wire(fatalReply with{OperationId=Guid.NewGuid().ToString("N")}));Check(ReferenceEquals(heldConnection,_connection),"quest_reply_fatal_operation_mismatch_rejected");
        Handle(Wire(fatalReply));Check(!ReferenceEquals(heldConnection,_connection),"quest_reply_fatal_after_close_requires_cold_login");
        foreach(ushort opcode in new[]{Quest283Op.StateRequest,Quest283Op.Open})
        {
            Setup();var issued=Pending(opcode);var connection=_connection;
            _pendingQuest283=_pendingQuest283! with{Sent=unchecked(Time.GetTicksMsec()-5000UL)};
            _adventureWorld=world with{Self=player with{Hp=0}};
            Handle(new(Op.Result,WireJson.Encode(new ActionResult{RequestId=issued.RequestId,RequestOpcode=opcode,Success=false,Error="business_cold_reload_required"})));
            Check(!ReferenceEquals(connection,_connection)&&!_authenticated,"current_read_fatal_survives_display_deadline_retirement_and_ready_loss_"+opcode);
        }
        foreach(string code in new[]{"authentication_required","character_required","session_expired_or_revoked","not_selected"})
        foreach(bool savedAggregate in new[]{false,true})
        foreach(bool expired in new[]{false,true})
        {
            Setup();var sent=Pending(Quest283Op.Commit);var oldConnection=_connection;
            if(expired){_pendingQuest283=_pendingQuest283! with{Sent=unchecked(Time.GetTicksMsec()-5000UL)};ProcessQuest283();}else CloseQuest283();
            var lost=sent with{Accepted=false,Saved=savedAggregate,State=null,Code=code,OperationId=operation};
            Handle(Wire(lost with{RequestId=Guid.NewGuid().ToString("N")}));Check(ReferenceEquals(oldConnection,_connection),"owner_lost_unknown_id_cannot_retire_connection_"+code+"_"+savedAggregate+"_"+expired);
            Handle(Wire(lost with{OperationId=Guid.NewGuid().ToString("N")}));Check(ReferenceEquals(oldConnection,_connection),"owner_lost_wrong_operation_cannot_retire_connection_"+code+"_"+savedAggregate+"_"+expired);
            Handle(Wire(lost));Check(!ReferenceEquals(oldConnection,_connection)&&!_authenticated&&_selected==0,"owner_lost_after_closed_sent_commit_requires_normal_login_"+code+"_"+savedAggregate+"_"+expired);
            var fresh=_connection;Handle(Wire(lost));Check(ReferenceEquals(fresh,_connection),"owner_lost_old_reply_never_retires_new_connection_"+code+"_"+savedAggregate+"_"+expired);
        }
        Setup();var pathFatal=Pending(Quest283Op.Commit);CloseQuest283();_pathFaultedConnection=_connection;var physical=_connection;
        Handle(new(Op.Result,WireJson.Encode(new ActionResult{RequestId=pathFatal.RequestId,RequestOpcode=Quest283Op.Commit,Success=false,Error="business_cold_reload_required"})));
        Check(ReferenceEquals(physical,_connection)&&PathConnectionFaulted,"quest_fatal_never_clears_existing_physical_path_latch");RetireConnection();
        GD.Print($"QUEST283_GATE_PASS checks={checks}; isolated synthetic controller boundaries, no Host task283 registration or mutation");
    }
}
