using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    internal void RunFactionTravelGateProbe()
    {
        int count=0;
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);count++;GD.Print("PASS FACTION_TRAVEL_GATE "+name);}
        string session=new('a',32),token=new('b',64);
        var player=new AdventurePlayerSummary{CharacterId=1,CharacterGeneration=1,Revision=1,AppearanceId=1011,Gender="male",Hp=100,MaxHp=100,PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=token};
        var actor=new BusinessActorState{CharacterId=1,Generation=1,Revision=1,GsMap=100,Name="隔离测试",Level=1,Adventure=player};
        var movement=new AdventureMovementState{CharacterId=1,CharacterGeneration=1,PositionRevision=1,Session=session,PolicyId=AdventureEnvelope.MovementPolicy,PolicyVersion=1,NavigationSha256=AdventureEnvelope.NavigationHash,GsMap=100,ClientMap=10025,XQ16=1607*65536L,YQ16=2970*65536L,Position=new(125.556f,0,52.4006f),Destination=new(125.556f,0,52.4006f),Saved=true,Speed=4};
        _authenticated=true;_selected=1;_inAdventure=true;_cachedBusinessState=actor;_adventureMovement=movement;_ui.ShowAdventureWorld(actor);
        _ordinaryGrowthCharacter=1;_ordinaryGrowthGeneration=1;_ordinaryGrowthConnection=_connectionGeneration;_ordinaryGrowthAuthentication=_authenticationGeneration;
        var state=new FactionTravelState{CharacterId=1,Generation=1,PlayerRevision=1,ActorRevision=1,Enabled=true,Saved=true,Phase="loading",GsMap=100,ClientMap=10025,ProfileId=movement.PolicyId,ProfileRevision=1,ProfileSemanticSha256=FactionTravelContract.QuanzhouSemanticSha256,NavigationSha256=movement.NavigationSha256,MovementSession=session,MapLoadToken=token};
        void Blocked(string tag)
        {
            Check(!AdventureGameplayReady,tag+"_gameplay");Check(!CanSendAdventureMovement(AdventureMovementOp.Move),tag+"_move");Check(!CanSendAdventureMovement(AdventureMovementOp.Stop),tag+"_stop");
            Check(!CanSendStarterStory(StarterStoryOp.Open),tag+"_story");Check(!CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest),tag+"_combat");
            Check(!OrdinaryGrowthOwnerCurrent&&!CraftingOwner&&!StorageOwner,tag+"_direct_dispatch_and_retry_owners");
            Check(!FactionTravelAllowsOpcode(StarterStoryOp.Accept),tag+"_central_mutation_dispatch");
        }
        Blocked("descriptor_missing");_travelState=state;Blocked("loading");
        Check(FactionTravelAllowsOpcode(AdventureMovementOp.StateRequest)&&FactionTravelAllowsOpcode(AdventureOp.WorldRequest),"loading_keeps_geometry_reads");
        Check(_pendingTravel is null,"no_pending_before_ready");MaybeReadyFactionTravel();Check(_pendingTravel is null,"no_scene_no_ready_sent");
        _travelState=state with{Phase="ready"};Blocked("ready_without_actual_scene");
        _travelState=state with{Enabled=false,Phase="disabled",MapLoadToken=""};
        Check(AdventureGameplayReady&&CanSendAdventureMovement(AdventureMovementOp.Move),"feature_disabled_preserves_legacy");
        _travelState=_travelState with{MovementSession=new('c',32)};Blocked("wrong_movement_session");
        _travelState=state with{Enabled=false,Phase="disabled",MapLoadToken=""};
        var prior=_travelState;var wrong=prior with{Generation=2};
        HandleFactionTravel(new(FactionTravelOp.Changed,WireJson.Encode(new FactionTravelChanged{State=wrong})));
        Check(ReferenceEquals(prior,_travelState),"late_changed_generation_cannot_replace_state");
        _pathFaultedConnection=_connection;var oldConnection=_connection;RetireAdventureMovement();
        Check(PathConnectionFaulted&&ReferenceEquals(oldConnection,_connection),"view_retirement_preserves_physical_fatal");
        RetireConnection();Check(!ReferenceEquals(oldConnection,_connection)&&!PathConnectionFaulted&&!AdventureGameplayReady,"fresh_transport_still_needs_new_authority");
        _travelResumeTicket="isolated-memory-only-ticket";CancelFactionTravelRecovery(true);Check(_travelResumeTicket.Length==0&&_travelIntent is null,"explicit_cancel_clears_memory_ticket_and_intent");
        // Synthetic packet/controller ownership cases use no real credentials or live server.
        // This compact UI has no modal tree; keyboard events exercise the real controller shortcut chain, not rendered modal callbacks.
        foreach (ushort op in new ushort[]{Op.AuthResume,FactionTravelOp.Commit,FactionTravelOp.StateRequest,FactionTravelOp.Ready})
        {
            string id=Guid.NewGuid().ToString("N");_authPending=op==Op.AuthResume;_travelReconnectRunning=op==Op.AuthResume;
            _travelResumeTicket="isolated-memory-only-ticket";_travelIntent=new("isolated",1,1,Guid.NewGuid().ToString("N"),FactionTravelContract.Depart,true);
            _pending[id]=new(op,_connectionGeneration,_authenticationGeneration,0);var physical=_connection;
            var fatal=new ActionResult{RequestId=id,RequestOpcode=op,Success=false,Error="business_cold_reload_required"};
            Handle(new(Op.Result,WireJson.Encode(fatal with{RequestId=Guid.NewGuid().ToString("N")})));
            Check(ReferenceEquals(physical,_connection),"fatal_wrong_id_ignored_"+op);
            Handle(new(Op.Result,WireJson.Encode(fatal with{RequestOpcode=Op.Ping})));
            Check(ReferenceEquals(physical,_connection),"fatal_wrong_opcode_ignored_"+op);
            Handle(new(Op.Result,WireJson.Encode(fatal)));
            Check(!ReferenceEquals(physical,_connection)&&!_authPending&&!_authenticated&&!_travelReconnectRunning&&_travelIntent is null&&_travelResumeTicket.Length==0,"fatal_current_owner_ends_recovery_"+op);
        }
        _pathFaultedConnection=_connection;var latchedConnection=_connection;string latchRequest=Guid.NewGuid().ToString("N");
        _pending[latchRequest]=new(Op.CharacterSelect,_connectionGeneration,_authenticationGeneration,1);
        Handle(new(Op.Result,WireJson.Encode(new ActionResult{RequestId=latchRequest,RequestOpcode=Op.CharacterSelect,Success=false,Error="business_cold_reload_required"})));
        Check(ReferenceEquals(latchedConnection,_connection)&&PathConnectionFaulted,"travel_fatal_handler_cannot_retire_existing_path_latch");
        RetireConnection();
        foreach(string rejection in new[]{"session_expired_or_revoked","invalid_session","authentication_required"})
        {
            string id=Guid.NewGuid().ToString("N");_authPending=true;_travelReconnectRunning=true;_travelResumeTicket="isolated-memory-only-ticket";
            _travelIntent=new("isolated",1,1,Guid.NewGuid().ToString("N"),FactionTravelContract.Depart,true);
            _pending[id]=new(Op.AuthResume,_connectionGeneration,_authenticationGeneration,0);var physical=_connection;
            Handle(new(Op.AuthResult,WireJson.Encode(new AuthResult{RequestId=id,RuntimeMode="gs-business-lua55-online-v1",Success=false,Error=rejection})));
            Check(!ReferenceEquals(physical,_connection)&&!_authPending&&!_authenticated&&_travelIntent is null&&_travelResumeTicket.Length==0&&_ui.Page=="login","resume_denied_ends_recovery_"+rejection);
        }
        _travelIntent=new("isolated",1,1,Guid.NewGuid().ToString("N"),FactionTravelContract.Depart,true);_travelReconnectRunning=true;_authPending=true;_travelResumeTicket="isolated-memory-only-ticket";
        _travelRecoveryDeadline=1;var timedConnection=_connection;ProcessFactionTravel();
        Check(!ReferenceEquals(timedConnection,_connection)&&!_authPending&&_travelIntent is null&&_travelResumeTicket.Length==0,"silent_recovery_deadline_returns_to_login_without_second_attempt");
        string selectionId=Guid.NewGuid().ToString("N");_authenticated=true;_authPending=false;_travelResumeTicket="isolated-memory-only-ticket";
        _travelIntent=new("isolated",1,1,Guid.NewGuid().ToString("N"),FactionTravelContract.Depart,true);_pendingSelection=selectionId;
        _pending[selectionId]=new(Op.CharacterSelect,_connectionGeneration,_authenticationGeneration,1);var deniedConnection=_connection;
        Handle(new(Op.Result,WireJson.Encode(new ActionResult{RequestId=selectionId,RequestOpcode=Op.CharacterSelect,Success=false,Error="whole_proposal_save_pending"})));
        Check(!ReferenceEquals(deniedConnection,_connection)&&!_authenticated&&_travelIntent is null&&_travelResumeTicket.Length==0&&_ui.Page=="login","denied_auto_selection_returns_to_usable_login");
        foreach(bool selected in new[]{false,true})
        {
            _authPending=false;_authenticated=true;_travelReconnectRunning=false;_travelResumeTicket="isolated-memory-only-ticket";
            _travelIntent=new("isolated",1,1,Guid.NewGuid().ToString("N"),FactionTravelContract.Depart,true);
            string id=Guid.NewGuid().ToString("N");_pendingSelection=id;_pending[id]=new(Op.CharacterSelect,_connectionGeneration,_authenticationGeneration,1);
            _selected=selected?1u:0u;var physical=_connection;long authGeneration=_authenticationGeneration;
            CancelPendingAuthentication();
            Handle(new(Op.Result,WireJson.Encode(new ActionResult{RequestId=id,RequestOpcode=Op.CharacterSelect,Success=true})));
            Check(!ReferenceEquals(physical,_connection)&&_authenticationGeneration>authGeneration&&_selected==0&&!_authenticated&&_travelIntent is null&&_travelResumeTicket.Length==0,"cancel_after_resume_rejects_late_select_"+selected);
        }
        foreach(ushort op in new ushort[]{FactionTravelOp.StateRequest,FactionTravelOp.Open})
        {
            _authenticated=true;_selected=1;_inAdventure=true;_cachedBusinessState=actor;_adventureMovement=movement;_ui.ShowAdventureWorld(actor);
            string id=Guid.NewGuid().ToString("N");Versioned request=op==FactionTravelOp.Open?new FactionTravelOpenRequest{RequestId=id}:new FactionTravelStateRequest{RequestId=id};
            _travelNpcIntent=FactionTravelContract.Guide;_pendingTravel=new(op,request,_connectionGeneration,_authenticationGeneration,_travelEpoch,1,1,session,0);_pending[id]=new(op,_connectionGeneration,_authenticationGeneration,1);
            long epoch=_travelEpoch;Key shortcut=op==FactionTravelOp.StateRequest?Key.F4:Key.F6;
            StarterStoryInput(new InputEventKey{Pressed=true,Echo=false,Keycode=shortcut});
            StarterStoryInput(new InputEventKey{Pressed=true,Echo=false,Keycode=shortcut});
            Check(_travelEpoch>epoch&&_travelNpcIntent==""&&_pendingTravel is null&&!_pending.ContainsKey(id),"keyboard_navigation_retires_unseen_read_"+op);
            Handle(new(FactionTravelOp.Reply,WireJson.Encode(new FactionTravelReply{RequestId=id,RequestOpcode=op,Accepted=true,Saved=true,Code="state",State=state with{MapEpoch="initial",Phase="ready",Menu=new FactionTravelMenu(token,FactionTravelContract.Guide,FactionTravelContract.Depart,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+10000)}})));
            Check(!_ui.FactionTravelOpen&&_pendingTravel is null,"late_read_reply_after_keyboard_cannot_reopen_"+op);
        }
        _travelNpcIntent=FactionTravelContract.Guide;_travelPreflight=true;long preflightEpoch=_travelEpoch;StarterStoryInput(new InputEventKey{Pressed=true,Echo=false,Keycode=Key.F4});
        Check(_travelEpoch>preflightEpoch&&!_travelPreflight&&_travelNpcIntent=="","new_navigation_retires_preflight");
        _ui.ShowFactionTravelLoadFailure(false,"binding-a");Check(!_ui.FactionTravelText.Contains("NEW临时恢复规则",StringComparison.Ordinal),"failure_return_initially_disabled");
        _ui.ShowFactionTravelLoadFailure(true,"binding-a");Check(_ui.FactionTravelText.Contains("NEW临时恢复规则",StringComparison.Ordinal),"failure_return_flag_refreshes_enabled");
        _ui.ShowFactionTravelLoadFailure(false,"binding-b");Check(!_ui.FactionTravelText.Contains("NEW临时恢复规则",StringComparison.Ordinal),"failure_return_flag_refreshes_disabled");
        // v3 may finish the durable write then lose selection ownership: this
        // actor-free rejection does not prove an uncommitted transaction.
        _ui.CloseFactionTravelLocally();_travelState=state;_authenticated=true;_selected=1;_inAdventure=true;_cachedBusinessState=actor;_adventureMovement=movement;
        string lostId=Guid.NewGuid().ToString("N");var lostRequest=new FactionTravelCommitRequest{RequestId=lostId};
        _pendingTravel=new(FactionTravelOp.Commit,lostRequest,_connectionGeneration,_authenticationGeneration,_travelEpoch,1,1,session,0);_pending[lostId]=new(FactionTravelOp.Commit,_connectionGeneration,_authenticationGeneration,1);
        _travelIntent=new("isolated",1,1,Guid.NewGuid().ToString("N"),FactionTravelContract.Depart);_travelResumeTicket="isolated-memory-only-ticket";var lostConnection=_connection;
        Handle(new(FactionTravelOp.Reply,WireJson.Encode(new FactionTravelReply{RequestId=lostId,RequestOpcode=FactionTravelOp.Commit,Accepted=false,Saved=false,Code="not_selected",State=null})));
        Check(!ReferenceEquals(lostConnection,_connection)&&_travelResumeTicket.Length==0&&_travelIntent is null&&!_authenticated,"actor_free_owner_loss_returns_to_login_without_assuming_uncommitted");
        _authenticated=true;_selected=1;_inAdventure=true;_cachedBusinessState=actor;_adventureMovement=movement;_ui.ShowAdventureWorld(actor);
        var menu=new FactionTravelMenu(token,FactionTravelContract.Guide,FactionTravelContract.Depart,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+10000);
        _travelState=state with{Phase="ready",Menu=menu};_ui.ShowFactionTravelMenu(menu,actor.Name);long menuEpoch=_travelEpoch;
        CancelFactionTravelNavigation();Check(!_ui.FactionTravelOpen&&_travelState?.Menu is null&&_travelEpoch>menuEpoch,"new_navigation_immediately_retires_displayed_menu");
        string readyId=Guid.NewGuid().ToString("N");var readyRequest=new FactionTravelReadyRequest{RequestId=readyId};
        _pendingTravel=new(FactionTravelOp.Ready,readyRequest,_connectionGeneration,_authenticationGeneration,_travelEpoch,1,1,session,0);_pending[readyId]=new(FactionTravelOp.Ready,_connectionGeneration,_authenticationGeneration,1);
        _travelState=state;CancelFactionTravelNavigation();Check(_pendingTravel?.Request.RequestId==readyId&&_pending.ContainsKey(readyId),"incidental_modal_close_does_not_cancel_map_ready");
        CancelFactionTravelRecovery(true);RetireConnection();
        GD.Print($"FACTION_TRAVEL_GATE_PASS checks={count} visual=false server=false");
    }
}
