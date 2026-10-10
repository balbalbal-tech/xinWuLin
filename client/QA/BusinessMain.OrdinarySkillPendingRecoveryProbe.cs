using Godot;
using Jianxia2.Shared;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;

// Explicit isolated wire fixtures pass through real FrameCodec, GameConnection,
// BusinessMain.Handle and production ownership checks. This is not a game server,
// authentication test, original GS execution, mouse test, or visual screenshot.
public partial class BusinessMain
{
    internal async Task RunOrdinarySkillPendingRecoveryProbe()
    {
        const bool native=true;
        SetProcess(false);_ui.PrepareOrdinaryCombatLifeProbeUi();
        int checks=0; long worldSequence=0;bool rebuildHud=true;ulong now=100000;
        OrdinarySkillClockForQa=()=>now;
        void Check(bool ok,string name)
        {if(!ok)throw new InvalidOperationException(name);checks++;GD.Print("PASS SKILL_PENDING_RECOVERY "+name);}
        async Task Until(Func<bool> ready,string name)
        {
            var deadline=DateTime.UtcNow.AddSeconds(120);
            while(!ready())
            {if(DateTime.UtcNow>deadline)throw new TimeoutException(name);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
        }
        using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
        TcpClient? peer=null;
        async Task Connect()
        {
            var accept=listener.AcceptTcpClientAsync();
            Check(await _connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"isolated_real_tcp_connected");
            peer?.Dispose();peer=await accept;peer.NoDelay=true;
        }
        async Task Ingress(ushort opcode,Versioned value)
        {
            await FrameCodec.WriteJsonAsync(peer!.GetStream(),opcode,(object)value);
            await Until(()=>!_connection.Incoming.IsEmpty,"fixture_arrives_through_real_reader");
            while(_connection.Incoming.TryDequeue(out var packet))Handle(packet);
        }
        ActiveSkillState Snapshot(long revision=1,int hp=100,int generation=1,string? session=null)=>new()
        {
            CharacterId=7,Generation=generation,Revision=1,PlayerRevision=revision,Enabled=true,Saved=true,
            CompatibilityPolicy=OrdinaryCombatContract.Policy,Provenance="isolated ordinary combat lifecycle fixture",
            Hp=hp,MaxHp=100,Gas=10,MaxGas=10,SkillId=35,SkillLevel=1,NextCastSequence=1,
            MovementSession=session??new('a',32),PositionRevision=revision,CasterPosition=new(125.556f,0,52.4006f),
            LearnedSkills=[new(35,1,1),new(36,1,1)],
            Target=new(3500000001,1,1,10001,120,120,"alive",new(126.1f,0,52.4006f),0,0,0)
        };
        OrdinaryCombatState Ownership(ActiveSkillState skill)=>new()
        {
            CharacterId=skill.CharacterId,Generation=skill.Generation,ActorRevision=2,PlayerRevision=skill.PlayerRevision,
            Enabled=true,Saved=true,PolicyId=OrdinaryCombatContract.Policy,CombatNamespace=OrdinaryCombatContract.Namespace,
            MovementSession=skill.MovementSession,PositionRevision=skill.PositionRevision,Learned=[new(35,1,1),new(36,1,1)],Combat=skill
        };
        AdventureWorldState World(long revision,int hp,long? position=null)=>new()
        {
            CharacterId=7,CharacterGeneration=_cachedBusinessState!.Generation,Sequence=++worldSequence,
            PolicyId=AdventureEnvelope.MovementPolicy,PolicyVersion=1,NavigationSha256=AdventureEnvelope.NavigationHash,
            GsMap=100,ClientMap=10025,MapName="泉州",Saved=true,
            Self=_cachedBusinessState.Adventure! with{Revision=revision,Hp=hp},
            Movement=_adventureMovement! with{PositionRevision=position??revision},Npcs=[]
        };
        async Task Setup(int generation=1,string? session=null)
        {
            now+=30000;CloseActiveSkills();RetireOrdinaryCombat();RetireAdventureWorld();RetireOrdinaryGrowth();
            _pending.Clear();_pendingAdventureMovement=null;_pendingStarterStory=null;_pendingStarterTraining=null;_pendingNoviceHunting=null;
            _selected=7;_authenticated=true;_leaving=false;_inAdventure=true;
            var skill=Snapshot(generation:generation,session:session);
            var player=new AdventurePlayerSummary{CharacterId=7,CharacterGeneration=generation,Revision=1,AppearanceId=1011,Gender="male",Hp=100,MaxHp=100,
                PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=new('b',64)};
            _cachedBusinessState=new(){CharacterId=7,Generation=generation,GsMap=100,Revision=2,Level=1,Name="战斗生命周期隔离验证",Saved=true,Adventure=player};
            _adventureMovement=new(){CharacterId=7,CharacterGeneration=generation,PositionRevision=1,Session=skill.MovementSession,
                PolicyId=AdventureEnvelope.MovementPolicy,PolicyVersion=1,NavigationSha256=AdventureEnvelope.NavigationHash,GsMap=100,ClientMap=10025,
                XQ16=1607L*65536,YQ16=2970L*65536,Position=skill.CasterPosition,Destination=skill.CasterPosition,Saved=true,Speed=4};
            _travelState=new(){CharacterId=7,Generation=generation,PlayerRevision=1,ActorRevision=2,Enabled=false,Saved=true,Phase="disabled",GsMap=100,ClientMap=10025,
                ProfileId=AdventureEnvelope.MovementPolicy,ProfileRevision=1,ProfileSemanticSha256=FactionTravelContract.QuanzhouSemanticSha256,
                NavigationSha256=AdventureEnvelope.NavigationHash,MovementSession=skill.MovementSession,MapEpoch="initial"};
            if(rebuildHud||_ui.Page!="adventure"){_ui.ShowAdventureWorld(_cachedBusinessState);rebuildHud=false;}
            OrdinaryGrowthActorObserved(_cachedBusinessState);
            _ordinaryCombatState=Ownership(skill);_ordinaryCombatFresh=true;_ordinaryCombatNeedsRefresh=false;_ordinaryCombatNextRead=ulong.MaxValue;
            _ui.ObserveOrdinaryCombat(_ordinaryCombatState);
            if(native)
            {
                _adventure.Apply(_cachedBusinessState,_adventureMovement,_authenticationGeneration,"initial");
                await Until(()=>_adventure.Phase!="loading","native_source_scene_ready");
                Check(_adventure.IsReady&&_adventure.Player?.SourceMeshCount>0,"actual_original_player_and_quanzhou_loaded");
            }
            await Ingress(AdventureOp.World,World(1,100) with{RequestId=WorldRequest()});
            _activeSkillOpen=_ordinaryActiveSkill=true;
            string id=Arm(ActiveSkillOp.StateRequest);
            await Ingress(ActiveSkillOp.State,skill with{RequestId=id});
            Check(_activeSkillState is {Hp:100}&&_pendingActiveSkill is null,"live_baseline_ingress_admitted");
            if(native)Check(_adventure.ActiveSkillReady&&_adventure.ActiveSkillVisual!.ChantCount==0,"native_baseline_no_historical_chant");
            _ordinaryTargetSelected=true;RefreshOrdinaryCombatCast();
        }
        string WorldRequest()
        {
            string id=Guid.NewGuid().ToString("N");
            _pending[id]=new(AdventureOp.WorldRequest,_connectionGeneration,_authenticationGeneration,_selected);
            TrackAdventureWorldRequest(id,AdventureOp.WorldRequest);return id;
        }
        string Arm(ushort opcode,int skill=35)
        {
            string id=Guid.NewGuid().ToString("N");_activeRequestedSkill=skill;
            _pending[id]=new(opcode,_connectionGeneration,_authenticationGeneration,_selected);TrackActiveSkillRequest(id,opcode);return id;
        }
        async Task<Packet> Outgoing()
        {using var stop=new CancellationTokenSource(5000);return await FrameCodec.ReadAsync(peer!.GetStream(),stop.Token)??throw new Exception("loopback_closed");}
        async Task<ActiveSkillCastRequest> SendCast(int skill=35)
        {
            Check(CanSendActiveSkill(ActiveSkillOp.Cast),"explicit_cast_gate_ready_"+skill);
            CastActiveSkill(skill);var packet=await Outgoing();var request=packet.Json<ActiveSkillCastRequest>();
            Check(packet.Opcode==ActiveSkillOp.Cast&&request.SkillId==skill,"one_explicit_cast_sent_"+skill);
            return request;
        }
        ActiveSkillState Finished(int skill=35)
        {
            var seed=new ActiveSkillEvent(1,$"{skill}-7-1-1","Cast",skill,skill,1,skill==35?11069:11070,
                7,1,3500000001,1,2,"casting",100,0,120,120,10,9,0,0,0,OrdinaryCombatContract.Policy);
            var miss=seed with{EventId=2,Kind="Miss",Lifecycle="alive",Revision=3,ServerTimeMs=200,GasBefore=9,
                StageSlot=1,ImpactId=seed.CastId+":1"};
            var end=seed with{EventId=3,Kind="Completed",Lifecycle="completed",Revision=4,ServerTimeMs=300,
                GasBefore=9,TerminalReason="resolved"};
            return Snapshot(5) with{Revision=4,Gas=9,NextCastSequence=2,ServerTimeMs=2000,LastEventId=3,Events=[seed,miss,end]};
        }
        ActiveSkillReply Late(ActiveSkillCastRequest request,ActiveSkillState after)=>new()
        {RequestId=request.RequestId,RequestOpcode=ActiveSkillOp.Cast,Accepted=true,WasReplay=true,Saved=true,State=after};
        async Task<EmptyRequest> Expire(bool throughPacket=false,ActiveSkillCastRequest? request=null)
        {
            now+=10000;
            if(throughPacket)
                await Ingress(ActiveSkillOp.Reply,new ActiveSkillReply{RequestId=request!.RequestId,RequestOpcode=ActiveSkillOp.Cast,
                    Accepted=false,Code="active_cooldown",Saved=true,State=_activeSkillState! with{RequestId=""}});
            else ProcessActiveSkillCooldown();
            var packet=await Outgoing();Check(packet.Opcode==AdventureOp.WorldRequest,"timeout_sends_only_correlated_world_read");
            Check(_pendingActiveSkill is null&&_activeSkillState is null&&!_ordinaryTargetSelected&&_ordinarySkillRecovery is not null,
                "timeout_retires_pending_and_selection_without_fabricating_result");
            Check(!CanSendActiveSkill(ActiveSkillOp.Cast)&&!CanSendOrdinaryCombat(OrdinaryCombatOp.Learn),"recovery_blocks_cast_and_learning");
            Check(OrdinarySkillRecoveryNotice.Contains("结果未确认")||_ordinarySkillRecovery!.Retired.Opcode==ActiveSkillOp.StateRequest,
                "uncertain_cast_notice_is_not_success_or_failure");
            return packet.Json<EmptyRequest>();
        }
        async Task RepeatWorld(long revision,string phase)
        {
            var checkpoint=_ordinarySkillRecovery;string? ordinary=_pendingOrdinaryCombat?.Id,active=_pendingActiveSkill?.Id;
            Check(checkpoint is not null,"repeat_world_has_recovery_"+phase);
            await Ingress(AdventureOp.World,World(revision,100));
            ProcessActiveSkillCooldown();ProcessOrdinaryCombat();ProcessAdventureWorld(1);
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Check(ReferenceEquals(checkpoint,_ordinarySkillRecovery)&&checkpoint!.Started==_ordinarySkillRecovery!.Started&&
                ordinary==_pendingOrdinaryCombat?.Id&&active==_pendingActiveSkill?.Id&&!peer!.GetStream().DataAvailable,
                "repeat_world_preserves_original_budget_and_read_ids_"+phase);
        }
        async Task Recover(EmptyRequest worldRequest,ActiveSkillState after)
        {
            Check(ActiveSkillEnvelope.Valid(after)&&OrdinaryCombatEnvelope.Valid(Ownership(after)),"recovery_synthetic_authority_valid");
            await RepeatWorld(_adventureMovement!.PositionRevision,"world");
            await Ingress(AdventureOp.World,World(after.PlayerRevision,after.Hp) with{RequestId=worldRequest.RequestId});
            var ordinaryPacket=await Outgoing();Check(ordinaryPacket.Opcode==OrdinaryCombatOp.StateRequest,"world_authority_releases_one_ordinary_read");
            Check(_adventureMovement!.PositionRevision==after.PositionRevision,"world_consumes_successor_position_revision");
            var ordinaryRequest=ordinaryPacket.Json<EmptyRequest>();
            await RepeatWorld(after.PositionRevision,"ordinary");
            await Ingress(ActiveSkillOp.Changed,after);
            Check(_ordinarySkillRecovery?.Stage==OrdinarySkillRecoveryStage.Ordinary&&_activeSkillState is null&&_pendingOrdinaryCombat?.Id==ordinaryRequest.RequestId,
                "interleaved_active_changed_cannot_bypass_ordinary_barrier");
            await Ingress(OrdinaryCombatOp.State,Ownership(after) with{RequestId=ordinaryRequest.RequestId});
            var activePacket=await Outgoing();Check(activePacket.Opcode==ActiveSkillOp.StateRequest,"ordinary_authority_releases_one_active_read");
            var activeRequest=activePacket.Json<EmptyRequest>();
            await RepeatWorld(after.PositionRevision,"active");
            await Ingress(ActiveSkillOp.Changed,after);
            if(_ordinarySkillRecovery!.Retired.Opcode==ActiveSkillOp.Cast)
                await Ingress(ActiveSkillOp.Reply,new ActiveSkillReply{RequestId=_ordinarySkillRecovery.Retired.Id,RequestOpcode=ActiveSkillOp.Cast,Accepted=true,WasReplay=true,Saved=true,State=after});
            Check(_ordinarySkillRecovery?.Stage==OrdinarySkillRecoveryStage.Active&&_activeSkillState is null&&_pendingActiveSkill?.Id==activeRequest.RequestId,
                "interleaved_changed_and_retired_success_cannot_consume_active_barrier");
            await Ingress(ActiveSkillOp.State,after with{RequestId=activeRequest.RequestId});
            Check(_ordinarySkillRecovery is null&&_pendingActiveSkill is null&&_activeSkillState is {} recovered&&recovered.Gas==after.Gas&&
                recovered.NextCastSequence==after.NextCastSequence,"fresh_authority_completes_without_double_gas_debit");
            Check(!_ordinaryTargetSelected&&!CanSendActiveSkill(ActiveSkillOp.Cast),"recovered_context_requires_new_selection");
            Check(_adventure.ActiveSkillVisual!.ChantCount==0,"retained_history_does_not_replay_cast_presentation");
            ProcessActiveSkillCooldown();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Check(!peer!.GetStream().DataAvailable,"recovery_does_not_queue_another_cast_or_poll");
        }
        try
        {
            await Connect();
            Check(!OrdinarySkillWaitExpired(999,1000,10000)&&!OrdinarySkillWaitExpired(10999,1000,10000)&&OrdinarySkillWaitExpired(11000,1000,10000),
                "monotonic_boundary_and_regression_are_conservative");
            foreach(int skill in new[]{35,36})
            {
                await Setup();var request=await SendCast(skill);var before=_ordinaryCombatState;
                now+=9999;ProcessActiveSkillCooldown();
                Check(_pendingActiveSkill?.Id==request.RequestId&&_ordinarySkillRecovery is null,"before_deadline_still_pending_"+skill);
                now-=9999;var world=await Expire();
                Check(!_pending.ContainsKey(request.RequestId)&&ReferenceEquals(before,_ordinaryCombatState)&&before!.Combat!.Gas==10,
                    "expired_request_unmatchable_and_no_local_resource_rewrite_"+skill);
                var after=Finished(skill);
                await Ingress(ActiveSkillOp.Reply,Late(request,after));
                await Ingress(ActiveSkillOp.Changed,after);
                Check(_ordinarySkillRecovery?.Stage==OrdinarySkillRecoveryStage.World&&_activeSkillState is null,
                    "late_success_and_changed_cannot_claim_commit_or_unlock_"+skill);
                for(int i=0;i<5;i++){CastActiveSkill(35);CastActiveSkill(36);ProcessActiveSkillCooldown();ProcessOrdinaryCombat();ProcessAdventureWorld(1);}
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                Check(!peer!.GetStream().DataAvailable,"repeated_input_and_frames_emit_no_retry_or_extra_read_"+skill);
                await Recover(world,after);
                var recovered=_activeSkillState;
                await Ingress(ActiveSkillOp.Reply,Late(request,after));
                Check(ReferenceEquals(recovered,_activeSkillState),"duplicate_retired_success_cannot_replay_"+skill);
                _ordinaryTargetSelected=true;RefreshOrdinaryCombatCast();
                var next=await SendCast(skill);
                Check(next.CastSequence==2&&next.ExpectedRevision==4,"only_new_explicit_input_uses_fresh_sequence_"+skill);
            }
            // Receiving at the exact deadline must retire before normal dispatch,
            // including a refusal that otherwise validly consumes the request.
            await Setup();var deadlineCast=await SendCast();var atDeadline=await Expire(true,deadlineCast);
            Check(_ordinarySkillRecovery?.Retired.Id==deadlineCast.RequestId,"packet_at_deadline_cannot_win_before_process");
            await Recover(atDeadline,Snapshot());
            await Setup();var timely=await SendCast();now+=9999;
            await Ingress(ActiveSkillOp.Reply,new ActiveSkillReply{RequestId=timely.RequestId,RequestOpcode=ActiveSkillOp.Cast,
                Accepted=false,Code="active_cooldown",Saved=true,State=_activeSkillState! with{RequestId=""}});
            Check(_pendingActiveSkill is null&&_ordinarySkillRecovery is null&&_activeSkillState?.Gas==10,"predeadline_valid_refusal_uses_existing_path");
            // A response delivered exactly at the recovery deadline cannot
            // revive the expired connection before a frame timer runs.
            await Setup();await SendCast();var timedWorld=await Expire();
            await Ingress(AdventureOp.World,World(5,100) with{RequestId=timedWorld.RequestId});
            var timedOrdinary=(await Outgoing()).Json<EmptyRequest>();
            await Ingress(OrdinaryCombatOp.State,Ownership(Finished()) with{RequestId=timedOrdinary.RequestId});
            var timedActive=(await Outgoing()).Json<EmptyRequest>();now+=10000;
            await Ingress(ActiveSkillOp.State,Finished() with{RequestId=timedActive.RequestId});
            Check(!_authenticated&&_activeSkillState is null,"active_reply_at_recovery_deadline_loses_to_timer");rebuildHud=true;await Connect();
            // An ordinary active-state read is also bounded, with no cast intent.
            await Setup();string stateId=Arm(ActiveSkillOp.StateRequest);var stateWorld=await Expire();
            await Ingress(ActiveSkillOp.State,Snapshot() with{RequestId=stateId});
            Check(_activeSkillState is null,"expired_state_reply_cannot_consume_recovery");await Recover(stateWorld,Snapshot());
            // Preexisting world reads cannot satisfy a post-timeout barrier.
            await Setup();string oldWorld=WorldRequest();var waiting=await SendCast();now+=10000;ProcessActiveSkillCooldown();
            Check(_ordinarySkillRecovery is{WorldId:null}&&!peer!.GetStream().DataAvailable,"existing_world_read_is_not_reused_or_duplicated");
            await Ingress(AdventureOp.World,World(1,100) with{RequestId=oldWorld});
            Check(_ordinarySkillRecovery is{Stage:OrdinarySkillRecoveryStage.World,WorldId:null},"older_world_completion_does_not_release_combat");
            ProcessActiveSkillCooldown();var newWorldPacket=await Outgoing();
            Check(newWorldPacket.Opcode==AdventureOp.WorldRequest&&newWorldPacket.Json<EmptyRequest>().RequestId!=oldWorld,
                "one_new_world_barrier_after_old_read");
            await Recover(newWorldPacket.Json<EmptyRequest>(),Finished());
            // Total recovery window is bounded across all three stages; a late
            // response cannot move the deadline or resurrect retired auth.
            foreach(string stage in new[]{"world","ordinary","active"})
            {
                await Setup();await SendCast();var world=await Expire();
                if(stage!="world")
                {
                    await Ingress(AdventureOp.World,World(5,100) with{RequestId=world.RequestId});var ordinary=(await Outgoing()).Json<EmptyRequest>();
                    if(stage=="active"){await Ingress(OrdinaryCombatOp.State,Ownership(Finished()) with{RequestId=ordinary.RequestId});await Outgoing();}
                }
                long connection=_connectionGeneration;now+=9999;ProcessActiveSkillCooldown();
                Check(_authenticated&&_connectionGeneration==connection,"recovery_stays_open_before_total_deadline_"+stage);
                now++;ProcessActiveSkillCooldown();rebuildHud=true;
                Check(!_authenticated&&_selected==0&&_connectionGeneration>connection&&_ordinarySkillRecovery is null&&_pending.Count==0,
                    "unconfirmed_recovery_ends_in_normal_login_"+stage);
                await Connect();
            }
            // Same-owner authoritative movement is not a new recovery budget.
            // It cannot use a repeated-world bypass to relax stopped/revision
            // checks or silently replace any of the already issued reads.
            foreach(string phase in new[]{"world","ordinary","active"})
            {
                await Setup();await SendCast();var movementWorld=await Expire();
                if(phase!="world")
                {
                    await Ingress(AdventureOp.World,World(5,100) with{RequestId=movementWorld.RequestId});
                    var movementOrdinary=(await Outgoing()).Json<EmptyRequest>();
                    if(phase=="active")
                    {await Ingress(OrdinaryCombatOp.State,Ownership(Finished()) with{RequestId=movementOrdinary.RequestId});await Outgoing();}
                }
                var checkpoint=_ordinarySkillRecovery;string? ordinary=_pendingOrdinaryCombat?.Id,active=_pendingActiveSkill?.Id;
                var moving=World(6,100) with{Movement=_adventureMovement! with{PositionRevision=6,LastSequence=1,Moving=true,
                    XQ16=1608L*65536,Position=new(125.876f,0,52.4006f),Destination=new(126,0,52.4006f)}};
                Check(AdventureEnvelope.TryWorld(new(AdventureOp.World,WireJson.Encode(moving)),out _),"moving_authority_fixture_valid_"+phase);
                await Ingress(AdventureOp.World,moving);
                ProcessActiveSkillCooldown();ProcessOrdinaryCombat();ProcessAdventureWorld(1);
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                Check(_adventureMovement is{Moving:true,PositionRevision:6}&&ReferenceEquals(checkpoint,_ordinarySkillRecovery)&&
                    ordinary==_pendingOrdinaryCombat?.Id&&active==_pendingActiveSkill?.Id&&!peer!.GetStream().DataAvailable&&
                    !CanSendActiveSkill(ActiveSkillOp.Cast),"real_authority_movement_cannot_reset_budget_or_replace_read_"+phase);
                if(active is not null)
                {await Ingress(ActiveSkillOp.State,Finished() with{RequestId=active});Check(_pendingActiveSkill?.Id==active,"moving_owner_rejects_pre_movement_active_reply");}
                now=checkpoint!.Started+10000;ProcessActiveSkillCooldown();
                Check(!_authenticated&&_ordinarySkillRecovery is null,"moving_authority_still_ends_at_original_deadline_"+phase);
                rebuildHud=true;await Connect();
            }
            // Exercise the production movement-packet handler itself, then a
            // real stopped successor. Returning to stopped does not make the
            // pre-movement active read's old position revision current again.
            await Setup();await SendCast();var directWorld=await Expire();
            await Ingress(AdventureOp.World,World(5,100) with{RequestId=directWorld.RequestId});
            var directOrdinary=(await Outgoing()).Json<EmptyRequest>();
            await Ingress(OrdinaryCombatOp.State,Ownership(Finished()) with{RequestId=directOrdinary.RequestId});
            var directActive=(await Outgoing()).Json<EmptyRequest>();var directCheckpoint=_ordinarySkillRecovery;
            var movingState=_adventureMovement! with{PositionRevision=6,LastSequence=1,Moving=true,XQ16=1608L*65536,
                Position=new(125.876f,0,52.4006f),Destination=new(126.196f,0,52.4006f)};
            var stoppedState=movingState with{PositionRevision=7,LastSequence=2,Moving=false,XQ16=1609L*65536,
                Position=new(126.196f,0,52.4006f),Destination=new(126.196f,0,52.4006f)};
            foreach(var state in new[]{movingState,stoppedState})
            {
                var movementReply=new AdventureMovementReply{RequestId="",RequestOpcode=AdventureMovementOp.Changed,Accepted=true,State=state};
                Check(AdventureEnvelope.TryMovement(new(AdventureMovementOp.Changed,WireJson.Encode(movementReply)),out _),
                    "direct_movement_fixture_valid_revision_"+state.PositionRevision);
                await Ingress(AdventureMovementOp.Changed,movementReply);
                Check(_adventureMovement==state&&ReferenceEquals(directCheckpoint,_ordinarySkillRecovery)&&
                    _pendingActiveSkill?.Id==directActive.RequestId,"direct_movement_preserves_original_recovery_revision_"+state.PositionRevision);
            }
            await Ingress(ActiveSkillOp.State,Finished() with{RequestId=directActive.RequestId});
            Check(_adventureMovement is{Moving:false,PositionRevision:7}&&_activeSkillState is null&&
                _pendingActiveSkill?.Id==directActive.RequestId&&ReferenceEquals(directCheckpoint,_ordinarySkillRecovery),
                "stopped_successor_does_not_admit_old_active_reply");
            ProcessOrdinaryCombat();ProcessAdventureWorld(1);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Check(!peer!.GetStream().DataAvailable,"direct_movement_and_stop_do_not_replace_reads_or_reset_budget");
            now=directCheckpoint!.Started+10000;ProcessActiveSkillCooldown();
            Check(!_authenticated&&_ordinarySkillRecovery is null,"direct_movement_stopped_chain_expires_at_original_deadline");
            rebuildHud=true;await Connect();
            // A deliberate new movement action is an explicit lifecycle change,
            // unlike a repeated authoritative world observation. Its old skill
            // timeout must not later disconnect this new action context.
            await Setup();var preMove=await SendCast();await Expire();
            MoveAdventure(new(126,0,52.4006f));var movePacket=await Outgoing();
            Check(movePacket.Opcode==AdventureMovementOp.Move&&_ordinarySkillRecovery is null&&_ordinarySkillRetired is null,
                "explicit_new_movement_retires_old_recovery_context");
            now+=20000;ProcessActiveSkillCooldown();
            await Ingress(Op.Result,new ActionResult{RequestId=preMove.RequestId,RequestOpcode=ActiveSkillOp.Cast,Success=false,Error="authentication_required"});
            Check(_authenticated&&_pendingAdventureMovement is not null,"old_skill_deadline_and_fatal_cannot_disconnect_explicit_new_movement");
            // Fatal ownership failures are processed before the wait clock,
            // and remain fatal for the narrowly retained expired request.
            foreach(string fatal in new[]{"authentication_required","session_expired_or_revoked","cold_reload_required","business_cold_reload_required"})
            {
                await Setup();var request=await SendCast();now+=10000;
                await Ingress(Op.Result,new ActionResult{RequestId=request.RequestId,RequestOpcode=ActiveSkillOp.Cast,Success=false,Error=fatal});
                Check(!_authenticated&&_ordinarySkillRecovery is null,"fatal_at_initial_deadline_wins_"+fatal);rebuildHud=true;await Connect();
                await Setup();request=await SendCast();await Expire();now+=10000;
                await Ingress(Op.Result,new ActionResult{RequestId=request.RequestId,RequestOpcode=ActiveSkillOp.Cast,Success=false,Error=fatal});
                Check(!_authenticated&&_ordinarySkillRecovery is null,"retired_fatal_at_recovery_deadline_wins_"+fatal);rebuildHud=true;await Connect();
            }
            await Setup();var fatalAfterRecovery=await SendCast();var fatalWorld=await Expire();await Recover(fatalWorld,Finished());
            await Ingress(Op.Result,new ActionResult{RequestId=fatalAfterRecovery.RequestId,RequestOpcode=ActiveSkillOp.Cast,Success=false,Error="authentication_required"});
            Check(!_authenticated,"same_owner_retired_fatal_remains_fatal_after_refresh");rebuildHud=true;await Connect();
            await Setup();await SendCast();await Expire();
            await Ingress(Op.Result,new ActionResult{RequestId="",RequestOpcode=ActiveSkillOp.Cast,Success=false,Error="session_replaced"});
            Check(!_authenticated,"connection_session_replaced_wins_with_retired_skill_owner");rebuildHud=true;await Connect();
            // Ordinary death fence persists. Neither retired state nor same-
            // revision alive world is authority to resurrect this owner.
            foreach(string phase in new[]{"world","ordinary","active"})
            {
                await Setup();var dying=await SendCast();var deathWorld=await Expire();
                if(phase!="world")
                {
                    await Ingress(AdventureOp.World,World(5,100) with{RequestId=deathWorld.RequestId});
                    var deathOrdinary=(await Outgoing()).Json<EmptyRequest>();
                    if(phase=="active")
                    {await Ingress(OrdinaryCombatOp.State,Ownership(Finished()) with{RequestId=deathOrdinary.RequestId});await Outgoing();}
                }
                await Ingress(AdventureOp.World,World(6,0));
                Check(OrdinaryCombatDeathBlocked&&_ordinarySkillRecovery is null&&_activeSkillState is null,
                    "death_retires_recovery_but_preserves_life_lock_"+phase);
                await Ingress(ActiveSkillOp.Reply,Late(dying,Finished()));
                await Ingress(AdventureOp.World,World(6,100));ProcessActiveSkillCooldown();
                Check(OrdinaryCombatDeathBlocked&&!CanSendActiveSkill(ActiveSkillOp.Cast),"late_reply_and_same_revision_alive_cannot_revive_"+phase);
            }
            foreach(string change in new[]{"auth","connection","character","generation","session","map","map-epoch","close"})
            {
                await Setup();var old=await SendCast();await Expire();
                if(change=="auth")_authenticationGeneration++;
                else if(change=="connection")_connectionGeneration++;
                else if(change=="character")_selected=8;
                else if(change=="generation")_cachedBusinessState=_cachedBusinessState! with{Generation=2};
                else if(change=="session")_adventureMovement=_adventureMovement! with{Session=new('c',32)};
                else if(change=="map")_adventureMovement=_adventureMovement! with{GsMap=200,ClientMap=20025};
                else if(change=="map-epoch")_travelState=_travelState! with{MapEpoch="replacement"};
                else CloseActiveSkills();
                await Ingress(ActiveSkillOp.Reply,Late(old,Finished()));
                await Ingress(Op.Result,new ActionResult{RequestId=old.RequestId,RequestOpcode=ActiveSkillOp.Cast,Success=false,Error="authentication_required"});
                Check(_ordinarySkillRecovery is null&&_activeSkillState is null&&_authenticated,"retired_owner_cannot_mutate_or_disconnect_new_context_"+change);
            }
            await Setup();var oldConnectionCast=await SendCast();await Expire();
            RetireConnection();await Connect();rebuildHud=true;await Setup(2,new('b',32));var newOwner=_activeSkillState;
            await Ingress(Op.Result,new ActionResult{RequestId=oldConnectionCast.RequestId,RequestOpcode=ActiveSkillOp.Cast,Success=false,Error="authentication_required"});
            Check(_authenticated&&ReferenceEquals(newOwner,_activeSkillState)&&_ordinarySkillRetired is null,
                "new_physical_connection_cannot_inherit_old_fatal_tombstone");
            GD.Print($"SKILL_PENDING_RECOVERY_PASS checks={checks} native=true realTcp=true gameServer=false syntheticAuthority=true rendered=false");
        }
        finally{OrdinarySkillClockForQa=null;peer?.Dispose();_connection.Disconnect(false);}
    }
}
