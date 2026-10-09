using Godot;
using Jianxia2.Shared;
using System.Net;
using System.Net.Sockets;
namespace Jianxia2.Client.Business;

// Explicit isolated wire fixtures pass through real FrameCodec, GameConnection,
// BusinessMain.Handle and production ownership checks. This is not a game server,
// authentication test, original GS execution, mouse test, or visual screenshot.
public partial class BusinessMain
{
    internal async Task RunOrdinaryCombatLifeProbe(bool native)
    {
        SetProcess(false);_ui.PrepareOrdinaryCombatLifeProbeUi();
        int checks=0; long worldSequence=0;
        void Check(bool ok,string name)
        {if(!ok)throw new InvalidOperationException(name);checks++;GD.Print("PASS COMBAT_LIFE_MAIN "+name);}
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
            CloseActiveSkills();RetireOrdinaryCombat();RetireAdventureWorld();RetireOrdinaryGrowth();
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
            _ui.ShowAdventureWorld(_cachedBusinessState);OrdinaryGrowthActorObserved(_cachedBusinessState);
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
        async Task<ActiveSkillState> AcceptCast(int root)
        {
            var old=_activeSkillState!;string id=Arm(ActiveSkillOp.Cast,root);
            string castId=$"{root}-7-{old.Generation}-{old.NextCastSequence}";
            var cast=new ActiveSkillEvent(1,castId,"Cast",root,root,1,root==35?11069:11070,7,old.Generation,old.Target!.EntityId,1,old.Revision+1,
                "casting",100,0,120,120,10,9,0,0,0,OrdinaryCombatContract.Policy);
            var state=old with{RequestId="",Revision=old.Revision+1,PlayerRevision=old.PlayerRevision+1,PositionRevision=old.PositionRevision+1,
                Gas=9,ServerTimeMs=100,NextCastSequence=old.NextCastSequence+1,PendingCastId=castId,PendingImpactAtMs=500,LastEventId=1,Events=[cast]};
            Check(ActiveSkillEnvelope.Valid(state),"cast_fixture_valid_"+root);
            await Ingress(ActiveSkillOp.Reply,new ActiveSkillReply{RequestId=id,RequestOpcode=ActiveSkillOp.Cast,Accepted=true,Saved=true,State=state,Events=[cast]});
            Check(_activeSkillState?.PendingCastId==castId&&_pendingActiveSkill is null,"live_cast_ingress_"+root);
            await Ingress(AdventureOp.World,World(state.PlayerRevision,100));
            if(native)Check(_adventure.ActiveSkillVisual?.ChantCount==1,"original_live_chant_once_"+root);
            return state;
        }
        try
        {
            await Connect();await Setup();
            var lateState=_activeSkillState! with{RequestId=""};
            string lateId=Arm(ActiveSkillOp.StateRequest);long epoch=_activeSkillEpoch;
            _ordinaryTargetPressed=true;
            Check(CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest),"live_owner_can_read_before_death");
            await Ingress(AdventureOp.World,World(2,0));
            Check(_adventureWorld?.Self is{Hp:0,Revision:2}&&_adventureMovement?.PositionRevision==2,"canonical_death_world_accepted");
            Check(!_activeSkillOpen&&!_ordinaryActiveSkill&&_activeSkillState is null&&_pendingActiveSkill is null&&!_pending.ContainsKey(lateId),"death_retires_active_pending_and_owner");
            Check(!CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest),"dead_owner_cannot_reopen_ordinary_state_read");
            Check(_activeSkillEpoch>epoch&&!_ordinaryTargetSelected&&!_ordinaryTargetPressed&&_ordinaryRabbitSelection is null,"death_retires_epoch_selection_and_gesture");
            await Ingress(ActiveSkillOp.State,lateState with{RequestId=lateId});
            await Ingress(ActiveSkillOp.Changed,lateState);
            await Ingress(OrdinaryCombatOp.Changed,Ownership(lateState with{PlayerRevision=2,PositionRevision=2}));
            await Ingress(Op.Result,new ActionResult{RequestId=lateId,RequestOpcode=ActiveSkillOp.StateRequest,Success=false,Error="business_cold_reload_required"});
            for(int i=0;i<8;i++){EnsureOrdinaryActiveSkill();ProcessOrdinaryCombat();}
            Check(_connection.Connected&&_authenticated&&!_activeSkillOpen&&_activeSkillState is null&&_pendingActiveSkill is null&&_pendingOrdinaryCombat is null,"late_state_changed_error_and_periodic_ensure_cannot_reopen");
            if(native)Check(!_adventure.ActiveSkillReady&&_adventure.Player?.Dead==true,"death_releases_skill_adapter_and_keeps_real_player_death");
            await Ingress(AdventureOp.World,World(2,100));
            Check(!CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest),"same_revision_alive_world_does_not_revive");
            await Ingress(AdventureOp.World,World(3,1));
            Check(CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest),"newer_positive_world_releases_death_fence");
            _ordinaryCombatNextRead=0;RequestOrdinaryCombatState();string resumeId=_pendingOrdinaryCombat!.Id;
            var resumed=Snapshot(3,hp:1);
            await Ingress(OrdinaryCombatOp.State,Ownership(resumed) with{RequestId=resumeId});
            Check(_ordinaryCombatFresh&&!_ordinaryTargetSelected,"revival_requires_fresh_owner_and_new_selection");
            if(native)
            {
                Check(_pendingActiveSkill is not null&&_pendingActiveSkill.Id!=lateId,"revival_ensure_allocates_new_request_epoch");
                string freshId=_pendingActiveSkill!.Id;
                await Ingress(ActiveSkillOp.State,lateState with{RequestId=lateId});
                Check(_pendingActiveSkill?.Id==freshId&&_activeSkillState is null,"old_reply_cannot_consume_new_request");
                await Ingress(ActiveSkillOp.State,resumed with{RequestId=freshId});
                Check(_adventure.ActiveSkillReady&&_adventure.Player?.Dead==false&&_adventure.ActiveSkillVisual!.ChantCount==0,"new_living_state_restores_native_view_without_replay");
            }
            // A contract-valid same-position death is defensive coverage only;
            // current server canonical movement revisions advance with player revision.
            await Setup();lateState=_activeSkillState! with{RequestId=""};lateId=Arm(ActiveSkillOp.StateRequest);
            await Ingress(AdventureOp.World,World(2,0,1));
            Check(_activeSkillState is null&&_pendingActiveSkill is null&&!_pending.ContainsKey(lateId),"same_position_death_also_retires_pending");
            await Ingress(ActiveSkillOp.State,lateState with{RequestId=lateId});
            Check(_activeSkillState is null,"same_position_late_alive_projection_cannot_restore");
            // Skill stream can carry owner death before the world poll. Stale
            // live World cannot undo it; only a newer live revision may unblock.
            await Setup();var deadSkill=_activeSkillState! with{RequestId="",Hp=0,Revision=2};
            Check(ActiveSkillEnvelope.Valid(deadSkill),"skill_death_fixture_valid");
            await Ingress(ActiveSkillOp.Changed,deadSkill);
            Check(!CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest)&&!_activeSkillOpen,"validated_skill_owner_death_retires_context");
            ProcessOrdinaryCombat();Check(!CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest),"older_live_world_does_not_undo_skill_death");
            await Ingress(AdventureOp.World,World(2,100));
            Check(CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest),"newer_world_after_skill_death_unblocks");
            // Ordinary ownership also embeds the validated combat projection.
            // It must not start an active-state read for an already-dead owner.
            await Setup();CloseActiveSkills();
            string deadOwnedId=Guid.NewGuid().ToString("N");
            _pending[deadOwnedId]=new(OrdinaryCombatOp.StateRequest,_connectionGeneration,_authenticationGeneration,_selected);
            TrackOrdinaryCombatRequest(deadOwnedId,OrdinaryCombatOp.StateRequest);
            await Ingress(OrdinaryCombatOp.State,Ownership(Snapshot(hp:0)) with{RequestId=deadOwnedId});
            Check(!CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest)&&!_activeSkillOpen&&_pendingActiveSkill is null,"embedded_ordinary_death_never_opens_active_request");
            // Target death keeps its original Hurt/Death/completion sequence.
            // It is not confused with death of the player owning the cast.
            foreach(int root in new[]{35,36})
            {
                await Setup();var cast=await AcceptCast(root);var start=cast.Events[0];
                var damage=start with{EventId=2,Revision=3,Kind="Damage",Lifecycle="hp-zero",ServerTimeMs=500,Damage=120,HpBefore=120,HpAfter=0,StageSlot=1,ImpactId=start.CastId+":1"};
                var hurt=damage with{EventId=3,Kind="Hurt"};
                var death=damage with{EventId=4,Kind="Death",Lifecycle="dead",Damage=0,HpBefore=0};
                var complete=start with{EventId=5,Revision=3,Kind="Completed",Lifecycle="completed",ServerTimeMs=600,HpBefore=0,HpAfter=0,TerminalReason="target_dead"};
                var terminal=cast with{Revision=3,ServerTimeMs=600,PendingCastId="",PendingImpactAtMs=0,LastEventId=5,Target=cast.Target! with{Hp=0,Lifecycle="dead",Revision=2},Events=[start,damage,hurt,death,complete]};
                Check(ActiveSkillEnvelope.Valid(terminal),"target_death_fixture_valid_"+root);
                await Ingress(ActiveSkillOp.Changed,terminal);
                Check(CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest)&&_activeSkillOpen&&_activeSkillState?.Target?.Hp==0&&!_ordinaryTargetSelected,"target_death_clears_selection_without_owner_retirement_"+root);
                if(native)Check(_adventure.ActiveSkillVisual is{ChantCount:1,HurtCount:1,DeathCount:1,CompletedCount:1}&&_adventure.ActiveSkillMonster?.CurrentClip=="death","original_target_hurt_death_tail_preserved_"+root);
            }
            await Setup();var pendingCast=await AcceptCast(35);var visual=_adventure.ActiveSkillVisual;
            await Ingress(AdventureOp.World,World(pendingCast.PlayerRevision+1,0));
            Check(_activeSkillState is null&&!_activeSkillOpen,"owner_death_during_chant_retires_live_cast");
            if(native)Check(visual?.Diagnostic=="retired_context"&&visual.ActiveVisualCount==0&&_adventure.Player?.Dead==true,"live_chant_cancel_does_not_overwrite_owner_death_pose");
            // The ordinary lifecycle continues to inherit existing scene,
            // character generation, request and physical-connection fences.
            await Setup(generation:2,session:new('c',32));var current=_activeSkillState;
            await Ingress(ActiveSkillOp.Changed,pendingCast);
            await Ingress(ActiveSkillOp.State,pendingCast with{RequestId=lateId});
            Check(ReferenceEquals(current,_activeSkillState)&&CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest),"new_character_generation_rejects_old_skill_packets");
            var oldMapWorld=World(9,0) with{Movement=_adventureMovement! with{Session=new('a',32)}};
            await Ingress(AdventureOp.World,oldMapWorld);
            Check(CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest)&&_adventureWorld?.Self.Hp==100,"old_scene_movement_session_cannot_kill_new_owner");
            var oldConnection=_connection;RetireConnection();await Connect();await Setup(session:new('d',32));current=_activeSkillState;
            await Ingress(ActiveSkillOp.State,pendingCast with{RequestId=lateId});
            await Ingress(Op.Result,new ActionResult{RequestId=lateId,RequestOpcode=ActiveSkillOp.StateRequest,Success=false,Error="business_cold_reload_required"});
            Check(!ReferenceEquals(oldConnection,_connection)&&_connection.Connected&&ReferenceEquals(current,_activeSkillState),"new_connection_accepts_new_owner_and_ignores_old_state_error");
            GD.Print($"COMBAT_LIFE_MAIN_PASS checks={checks} native={native} realTcp=true gameServer=false syntheticAuthority=true visual=false");
        }
        finally{peer?.Dispose();_connection.Disconnect(false);}
    }
}
