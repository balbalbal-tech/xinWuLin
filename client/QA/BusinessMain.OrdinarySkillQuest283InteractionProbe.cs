using Godot;
using Jianxia2.Shared;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;

// Combined-only QA. Real FrameCodec/GameConnection and actual Main Handle/_Process;
// isolated synthetic authority, no Host, real save/reward, mouse, audible or wall-clock timeout claim.
public partial class BusinessMain
{
    internal async Task RunOrdinarySkillQuest283InteractionProbe()
    {
        SetProcess(false);_ui.PrepareOrdinaryCombatLifeProbeUi();
        int checks=0,clockReads=0;long worldSequence=0;ulong now=100000;
        OrdinarySkillClockForQa=()=>{clockReads++;return now;};
        var flow=new List<Quest283FlowObservation>();
        var consumed=new List<(string Id,OrdinarySkillRecovery? Recovery,string? ActiveId,int ClockReads)>();
        _quest283FlowForQa=e=>{flow.Add(e);if(e.Kind=="consumed")consumed.Add((e.RequestId,_ordinarySkillRecovery,_pendingActiveSkill?.Id,clockReads));};
        var point=new Vec3(73.91600036621094f,0,79.4822998046875f);
        var yesou=new AdventureVisibleNpc("yesou","野叟","npc_10045",new(74.41600036621094f,0,79.4822998046875f),270,true,true);
        var guide=new AdventureVisibleNpc("sect-guide","门派接引人","npc_10041",new(77.80000305175781f,0,53.099998474121094f),180,false,true);
        void Check(bool ok,string name)
        {if(!ok)throw new InvalidOperationException(name);checks++;GD.Print("PASS SKILL_QUEST283_INTERACTION "+name);}
        async Task Until(Func<bool> ready,string name)
        {
            var deadline=DateTime.UtcNow.AddSeconds(120);
            while(!ready()){if(DateTime.UtcNow>deadline)throw new TimeoutException(name);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
        }
        using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();TcpClient? peer=null;
        async Task Connect()
        {
            var accept=listener.AcceptTcpClientAsync();
            Check(await _connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"real_loopback_connected");
            peer?.Dispose();peer=await accept;peer.NoDelay=true;
        }
        async Task Ingress(ushort opcode,Versioned value,bool fullFrame=false)
        {
            await FrameCodec.WriteJsonAsync(peer!.GetStream(),opcode,(object)value);
            await Until(()=>!_connection.Incoming.IsEmpty,"real_reader_ingress");
            if(fullFrame)_Process(0);
            else while(_connection.Incoming.TryDequeue(out var packet))Handle(packet);
        }
        async Task<Packet> Read(ushort opcode)
        {
            using var stop=new CancellationTokenSource(5000);
            var p=await FrameCodec.ReadAsync(peer!.GetStream(),stop.Token)??throw new IOException("loopback_closed");
            Check(p.Opcode==opcode,"actual_outbound_"+opcode);return p;
        }
        async Task Quiet(string label)
        {await Task.Delay(30);Check(!peer!.GetStream().DataAvailable,label);}
        ActiveSkillState Skill(long revision=1)=>new()
        {
            CharacterId=7,Generation=1,Revision=1,PlayerRevision=revision,Enabled=true,Saved=true,
            CompatibilityPolicy=OrdinaryCombatContract.Policy,Provenance="isolated combined pending/283 fixture",
            Hp=100,MaxHp=100,Gas=10,MaxGas=10,SkillId=35,SkillLevel=1,NextCastSequence=1,
            MovementSession=new('a',32),PositionRevision=revision,CasterPosition=point,LearnedSkills=[new(35,1,1),new(36,1,1)],
            Target=new(3500000001,1,1,10001,120,120,"alive",point with{X=point.X+.55f},0,0,0)
        };
        OrdinaryCombatState Combat(ActiveSkillState s,long actor=2)=>new()
        {
            CharacterId=7,Generation=1,ActorRevision=actor,PlayerRevision=s.PlayerRevision,Enabled=true,Saved=true,
            PolicyId=OrdinaryCombatContract.Policy,CombatNamespace=OrdinaryCombatContract.Namespace,MovementSession=s.MovementSession,
            PositionRevision=s.PositionRevision,Learned=[new(35,1,1),new(36,1,1)],Combat=s
        };
        Quest283State Quest(long revision=1,long actor=2)=>new()
        {
            Enabled=true,Saved=true,CharacterId=7,Generation=1,ActorRevision=actor,PlayerRevision=revision,PositionRevision=revision,
            GsMap=100,ClientMap=10025,MovementSession=new('a',32),MapEpoch="initial",
            Task=new(283,Quest283Contract.TaskName,"yesou","xuan-ci",false,false,false,true,false,"","",Quest283Envelope.AcceptDialogue,[])
        };
        AdventureWorldState World(long revision,int hp=100)=>new()
        {
            CharacterId=7,CharacterGeneration=1,Sequence=++worldSequence,PolicyId=AdventureEnvelope.MovementPolicy,PolicyVersion=1,
            NavigationSha256=AdventureEnvelope.NavigationHash,GsMap=100,ClientMap=10025,MapName="泉州",Saved=true,
            Self=_cachedBusinessState!.Adventure! with{Revision=revision,Hp=hp},Movement=_adventureMovement! with{PositionRevision=revision},Npcs=[yesou,guide]
        };
        string ArmWorld()
        {
            string id=Guid.NewGuid().ToString("N");_pending[id]=new(AdventureOp.WorldRequest,_connectionGeneration,_authenticationGeneration,7);
            TrackAdventureWorldRequest(id,AdventureOp.WorldRequest);return id;
        }
        async Task Setup()
        {
            if(PathConnectionFaulted)RetireConnection(); // Reset a fixture only across a real transport retirement.
            if(!_connection.Connected)await Connect();
            now+=30000;CloseStarterStory();CloseActiveSkills();RetireOrdinaryCombat();RetireAdventureWorld();RetireOrdinaryGrowth();RetireQuest283();
            CancelFactionTravelRecovery(true);_pending.Clear();_pendingAdventureMovement=null;_pendingStarterStory=null;_pendingStarterTraining=null;_pendingNoviceHunting=null;
            _pendingCombatSkill=null;_pendingEvents=null;_starterTrainingState=null;_rabbitTrainingState=null;
            _starterTrainingNeedsRefresh=_rabbitTrainingNeedsRefresh=false;PathMovementEnabledForQa=false;_pathFaultedConnection=null;
            _selected=7;_authenticated=true;_leaving=false;_inAdventure=true;_quest283ProbeAttempted=true;
            var s=Skill();var map=AdventureMapProfiles.Quanzhou;
            long x=(long)Math.Round((map.AnchorGsX+(point.X-map.AnchorX)/.32)*65536);
            long y=(long)Math.Round((map.AnchorGsY-(point.Z-map.AnchorZ)/.16)*65536);
            var player=new AdventurePlayerSummary{CharacterId=7,CharacterGeneration=1,Revision=1,AppearanceId=1011,Gender="male",Hp=100,MaxHp=100,
                PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=new('b',64)};
            _cachedBusinessState=new(){CharacterId=7,Generation=1,GsMap=100,X=(int)(x/65536),Y=(int)(y/65536),Revision=2,Level=1,Name="技能与任务组合隔离验证",Saved=true,Adventure=player};
            _adventureMovement=new(){CharacterId=7,CharacterGeneration=1,PositionRevision=1,Session=s.MovementSession,
                PolicyId=map.Policy,PolicyVersion=1,NavigationSha256=map.NavigationHash,GsMap=100,ClientMap=10025,
                XQ16=x,YQ16=y,Position=point,Destination=point,Saved=true,Speed=4};
            _travelState=new(){CharacterId=7,Generation=1,PlayerRevision=1,ActorRevision=2,Enabled=false,Saved=true,Phase="disabled",GsMap=100,ClientMap=10025,
                ProfileId=map.Policy,ProfileRevision=1,ProfileSemanticSha256=FactionTravelContract.QuanzhouSemanticSha256,
                NavigationSha256=map.NavigationHash,MovementSession=s.MovementSession,MapEpoch="initial"};
            if(_ui.Page!="adventure")_ui.ShowAdventureWorld(_cachedBusinessState);
            OrdinaryGrowthActorObserved(_cachedBusinessState);_ordinaryGrowthNextRefreshMs=ulong.MaxValue;
            _ordinaryCombatState=Combat(s);_ordinaryCombatFresh=true;_ordinaryCombatNeedsRefresh=false;_ordinaryCombatNextRead=ulong.MaxValue;
            _ui.ObserveOrdinaryCombat(_ordinaryCombatState);
            _adventure.Apply(_cachedBusinessState,_adventureMovement,_authenticationGeneration,"initial");
            await Until(()=>_adventure.Phase!="loading","native_scene_ready");
            Check(_adventure.IsReady&&_adventure.Player?.SourceMeshCount>0&&AdventureEnvelope.StateValid(_adventureMovement),"native_and_projected_position_valid");
            _quest283State=Quest();Check(Quest283Envelope.StateValid(_quest283State),"quest_fixture_valid");
            await Ingress(AdventureOp.World,World(1) with{RequestId=ArmWorld()});
            _activeSkillOpen=_ordinaryActiveSkill=true;
            string id=Guid.NewGuid().ToString("N");_pending[id]=new(ActiveSkillOp.StateRequest,_connectionGeneration,_authenticationGeneration,7);
            TrackActiveSkillRequest(id,ActiveSkillOp.StateRequest);
            await Ingress(ActiveSkillOp.State,s with{RequestId=id});
            _ordinaryTargetSelected=true;RefreshOrdinaryCombatCast();_ordinaryGrowthNeedsRefresh=false;
            Check(_activeSkillState?.Gas==10&&_adventure.ActiveSkillReady&&Quest283Owner,"combined_native_baseline_ready");
            // Execute, observe and answer the real entry bootstrap. Known growth /
            // combat snapshots retain their existing future read thresholds; do not
            // set _travelGameplayStarted or suppress production _Process branches.
            _Process(0);
            var startupStory=(await Read(StarterStoryOp.StateRequest)).Json<EmptyRequest>();
            var startupEvents=(await Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
            var tasks=new[]{new StarterStoryTaskState(261,"问候","yesou","yesou",false,false,false,true,false,"","",[],[]),
                new StarterStoryTaskState(262,"拜访","yesou","weapons",false,false,false,false,false,"","",[],[]),
                new StarterStoryTaskState(263,"装备","weapons","weapons",false,false,false,false,false,"","",[],[])};
            var story=new StarterStoryState(7,1,1,1,0,0,64,0,1000,0,0,tasks,[],0,StarterStoryEnvelope.Catalog,"new-original-starter261-263-atomic-v1");
            var startupReply=new StarterStoryReply{RequestId=startupStory.RequestId,RequestOpcode=StarterStoryOp.StateRequest,
                Enabled=true,Accepted=true,Saved=true,SwitchPolicy="new-explicit-starter261-263-enable-v1",State=story};
            Check(StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply,WireJson.Encode(startupReply)),out _),"startup_story_wire_fixture_valid");
            await Ingress(StarterStoryOp.Reply,startupReply);
            await Ingress(BusinessOp.EventsPage,new BusinessEventsPage{RequestId=startupEvents.RequestId,CharacterId=7,Cursor=0,More=false});
            Check(_travelGameplayStarted&&_pendingStarterStory is null&&_pendingEvents is null&&_starterStoryReply?.Accepted==true,
                "production_bootstrap_reads_fully_consumed_before_interaction_case");
            _Process(0);await Quiet("fresh_ready_fixture_has_no_residual_tcp_packets");flow.Clear();consumed.Clear();
        }
        async Task<string> StartSkill(ushort opcode=ActiveSkillOp.Cast)
        {
            Check(CanSendActiveSkill(opcode),"skill_send_gate_"+opcode);
            if(opcode==ActiveSkillOp.Cast)CastActiveSkill(35);else Send(opcode,new EmptyRequest());
            var wire=await Read(opcode);string id=wire.Json<EmptyRequest>().RequestId;
            Check(_pendingActiveSkill?.Id==id,"actual_skill_request_owned");return id;
        }
        async Task<string> Expire()
        {
            now=_pendingActiveSkill!.Sent+10000;ProcessActiveSkillCooldown();
            var id=(await Read(AdventureOp.WorldRequest)).Json<EmptyRequest>().RequestId;
            Check(_ordinarySkillRecovery is{WorldId:not null} r&&r.WorldId==id&&r.Started==now,"one_recovery_world_original_budget");return id;
        }
        async Task<Quest283Reply> StartQuest(bool commit=false,bool close=false)
        {
            if(commit)
            {
                var s=_quest283State!;
                var command=new Quest283CommitRequest{OperationId=Guid.NewGuid().ToString("N"),Action=Quest283Contract.Accept,
                    Generation=1,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision,ExpectedPositionRevision=s.PositionRevision,
                    MovementSession=s.MovementSession,MapEpoch="initial",MenuToken=new('c',64)};
                Check(SendQuest283(Quest283Op.Commit,command,Quest283Contract.Yesou),"quest_commit_really_sent_not_fabricated_ledger");
                var q=(await Read(Quest283Op.Commit)).Json<Quest283CommitRequest>();
                var fatal=new Quest283Reply{RequestId=q.RequestId,RequestOpcode=Quest283Op.Commit,OperationId=q.OperationId,Accepted=false,Code="quest283_cold_reload_required"};
                Check(_quest283SentCommits.ContainsKey(q.RequestId),"actual_commit_ledger_owner");if(close)CloseQuest283();return fatal;
            }
            Check(RequestQuest283State(),"quest_background_read_really_sent");
            var read=(await Read(Quest283Op.StateRequest)).Json<Quest283StateRequest>();
            return new(){RequestId=read.RequestId,RequestOpcode=Quest283Op.StateRequest,Accepted=false,Code="quest283_cold_reload_required"};
        }
        async Task Fatal(Quest283Reply reply,bool result=false)
        {
            if(result)await Ingress(Op.Result,new ActionResult{RequestId=reply.RequestId,RequestOpcode=reply.RequestOpcode,Success=false,Error=reply.Code});
            else await Ingress(Quest283Op.Reply,reply);
        }
        void SameRecovery(OrdinarySkillRecovery expected,string label)
        {
            Check(ReferenceEquals(expected,_ordinarySkillRecovery)&&_ordinarySkillRecovery!.Started==expected.Started&&
                _ordinarySkillRecovery.WorldId==expected.WorldId&&_ordinarySkillRecovery.OrdinaryId==expected.OrdinaryId&&_ordinarySkillRecovery.ActiveId==expected.ActiveId,label);
        }
        try
        {
            // Both initial ActiveSkill waits and the total recovery deadline collide
            // with current Quest283 read/retired actual-write fatal replies.
            foreach(bool recovery in new[]{false,true})
            foreach(bool commit in new[]{false,true})
            foreach(bool result in new[]{false,true})
            {
                await Setup();var fatal=await StartQuest(commit,close:commit);await StartSkill();
                if(recovery){await Expire();now=_ordinarySkillRecovery!.Started+10000;}else now=_pendingActiveSkill!.Sent+10000;
                var physical=_connection;int reads=clockReads;
                await Fatal(fatal,result);
                Check(!_authenticated&&!ReferenceEquals(physical,_connection)&&_ordinarySkillRecovery is null&&clockReads==reads&&
                    flow.Any(e=>e.Kind=="connection_quest283_cold_reload_required"),"quest_fatal_precedes_skill_clock_"+recovery+"_"+commit+"_"+result);
                Check(_ui.BusinessStatus.Contains("任务保存")&&!_travelReconnectRunning&&_travelIntent is null,"quest_fatal_normal_login_no_resume");
            }
            foreach(ushort opcode in new[]{ActiveSkillOp.StateRequest,ActiveSkillOp.Cast})
            foreach(bool recovery in new[]{false,true})
            {
                await Setup();await StartQuest();string skill=await StartSkill(opcode);
                if(recovery){await Expire();now=_ordinarySkillRecovery!.Started+10000;}else now=_pendingActiveSkill!.Sent+10000;
                int reads=clockReads;await Ingress(Op.Result,new ActionResult{RequestId=skill,RequestOpcode=opcode,Success=false,Error="business_cold_reload_required"});
                Check(!_authenticated&&clockReads==reads&&_ui.BusinessStatus.Contains("施放结果未确认")&&!flow.Any(e=>e.Kind.StartsWith("connection_")),
                    "ordinary_fatal_not_swallowed_by_quest_hook_"+opcode+"_"+recovery);
            }
            foreach(ushort opcode in new[]{ActiveSkillOp.StateRequest,ActiveSkillOp.Cast})
            foreach(bool recovery in new[]{false,true})
            {
                await Setup();var issued=await StartQuest();string skill=await StartSkill(opcode);
                if(recovery){await Expire();now=_ordinarySkillRecovery!.Started+10000;}else now=_pendingActiveSkill!.Sent+10000;
                var normal=issued with{Accepted=true,Saved=true,Code="",State=Quest()};
                Check(Quest283Envelope.TryReply(new(Quest283Op.Reply,WireJson.Encode(normal)),out _),"nonfatal_quest_deadline_wire_fixture_valid");
                int beforeReceiveClock=clockReads;await Ingress(Quest283Op.Reply,normal);
                if(recovery)
                    Check(!_authenticated&&!flow.Any(e=>e.Kind=="consumed")&&_ui.BusinessStatus.Contains("战斗状态仍未确认"),
                        "total_deadline_precedes_nonfatal_quest_reply_"+opcode);
                else
                {
                    var atConsume=consumed.Where(e=>e.Id==issued.RequestId).ToArray();
                    Check(atConsume.Length==1&&atConsume[0].Recovery is{} prior&&prior.Retired.Id==skill&&prior.Started==now&&
                        atConsume[0].ActiveId is null&&atConsume[0].ClockReads>beforeReceiveClock&&ReferenceEquals(prior,_ordinarySkillRecovery)&&
                        _pendingQuest283 is null&&_quest283State?.Phase=="unaccepted"&&_ordinaryCombatState?.Combat?.Gas==10,
                        "initial_deadline_checked_before_nonfatal_quest_admission_"+opcode);
                    await Read(AdventureOp.WorldRequest);
                }
            }
            // Unowned Quest283 fatal never steals priority: the ordinary timer still
            // fires at its boundary; no Quest283 success/gain is manufactured.
            foreach(string mismatch in new[]{"request","operation","old-connection"})
            foreach(bool recovery in new[]{false,true})
            {
                await Setup();var fatal=await StartQuest(true,true);
                if(mismatch=="request")fatal=fatal with{RequestId=Guid.NewGuid().ToString("N")};
                else if(mismatch=="operation")fatal=fatal with{OperationId=Guid.NewGuid().ToString("N")};
                else {RetireConnection();await Setup();}
                await StartSkill();if(recovery){await Expire();now=_ordinarySkillRecovery!.Started+10000;}else now=_pendingActiveSkill!.Sent+10000;
                await Fatal(fatal);
                if(recovery)Check(!_authenticated&&_ui.BusinessStatus.Contains("战斗状态仍未确认"),"unowned_quest_fatal_loses_to_total_skill_deadline_"+mismatch);
                else
                {
                    await Read(AdventureOp.WorldRequest);
                    Check(_authenticated&&_ordinarySkillRecovery is not null&&!flow.Any(e=>e.Kind.StartsWith("connection_")),"unowned_quest_fatal_allows_only_initial_skill_recovery_"+mismatch);
                }
            }
            // Full production frame, not selected poll helpers. Only the independent
            // Quest283 State read is allowed in World phase; it is not a recovery retry.
            await Setup();await StartSkill();string worldId=await Expire();var owner=_ordinarySkillRecovery!;
            _quest283ProbeAttempted=false;_Process(0);
            var background=(await Read(Quest283Op.StateRequest)).Json<Quest283StateRequest>();
            SameRecovery(owner,"full_process_background_read_keeps_exact_skill_owner");
            for(int i=0;i<3;i++){now+=1;_Process(.6);}
            SameRecovery(owner,"full_process_repeated_frames_keep_original_ids_and_started");await Quiet("one_background_quest_read_no_world_retry_or_mutation");
            await Ingress(Quest283Op.Reply,new Quest283Reply{RequestId=background.RequestId,RequestOpcode=Quest283Op.StateRequest,Accepted=true,Saved=true,State=Quest()},true);
            SameRecovery(owner,"background_quest_reply_does_not_close_skill_recovery");
            Check(_pendingQuest283 is null&&_quest283View==""&&_quest283State?.Phase=="unaccepted","background_reply_observes_without_window_or_reward");
            await Quiet("background_reply_no_open_commit_cast_learn_or_extra_read");
            await Ingress(AdventureOp.World,World(5) with{RequestId=worldId},true);
            string ordinaryId=(await Read(OrdinaryCombatOp.StateRequest)).Json<EmptyRequest>().RequestId;var ordinaryOwner=_ordinarySkillRecovery!;
            _quest283RefreshWanted=true;_Process(0);SameRecovery(ordinaryOwner,"ordinary_stage_background_refresh_cannot_reset_budget");
            await Ingress(AdventureOp.World,World(5),true);SameRecovery(ordinaryOwner,"double_world_observers_keep_ordinary_read_id");
            await Quiet("ordinary_pending_blocks_new_quest_read_and_recovery_retry");
            await Ingress(OrdinaryCombatOp.State,Combat(Skill(5)) with{RequestId=ordinaryId},true);
            string activeId=(await Read(ActiveSkillOp.StateRequest)).Json<EmptyRequest>().RequestId;var activeOwner=_ordinarySkillRecovery!;
            _Process(0);SameRecovery(activeOwner,"active_stage_background_refresh_cannot_reset_budget");await Quiet("active_pending_no_extra_quest_or_skill_read");
            _quest283RefreshWanted=false;
            await Ingress(ActiveSkillOp.State,Skill(5) with{RequestId=activeId},true);
            Check(_ordinarySkillRecovery is null&&_activeSkillState?.Gas==10&&!_ordinaryTargetSelected,"full_process_recovery_completes_only_authoritative_reads");
            await Read(AdventureOp.WorldRequest); // Accumulated normal poll resumes only after recovery completed.

            // Explicit new UI context is intentionally different from a background read.
            await Setup();await StartSkill();worldId=await Expire();var retired=_ordinarySkillRecovery!;
            Check(CanSendQuest283(readOnly:true),"explicit_journal_gate_available_in_world_recovery");
            OpenQuest283Journal();var journal=(await Read(Quest283Op.StateRequest)).Json<Quest283StateRequest>();
            Check(_ordinarySkillRecovery is null&&_ordinarySkillRetired is null&&!_activeSkillOpen&&_quest283View=="journal"&&
                _pendingQuest283?.Request.RequestId==journal.RequestId,"explicit_journal_retires_skill_context_but_owns_new_quest_read");
            now=retired.Started+10000;
            await Ingress(Op.Result,new ActionResult{RequestId=retired.Retired.Id,RequestOpcode=retired.Retired.Opcode,Success=false,Error="business_cold_reload_required"});
            Check(_authenticated&&_pendingQuest283?.Request.RequestId==journal.RequestId,"retired_skill_fatal_deadline_cannot_steal_explicit_journal");
            await Ingress(Quest283Op.Reply,new Quest283Reply{RequestId=journal.RequestId,RequestOpcode=Quest283Op.StateRequest,Accepted=true,Saved=true,State=Quest()});
            Check(_quest283View=="journal"&&_pendingQuest283 is null,"explicit_journal_can_consume_own_state_after_retirement");

            foreach(string stage in new[]{"world","ordinary","active"})
            {
                await Setup();await StartSkill();worldId=await Expire();await StartQuest();
                if(stage!="world")
                {
                    await Ingress(AdventureOp.World,World(1) with{RequestId=worldId});ordinaryId=(await Read(OrdinaryCombatOp.StateRequest)).Json<EmptyRequest>().RequestId;
                    if(stage=="active")
                    {await Ingress(OrdinaryCombatOp.State,Combat(Skill(1)) with{RequestId=ordinaryId});await Read(ActiveSkillOp.StateRequest);}
                }
                Check(_pendingQuest283 is not null&&_ordinarySkillRecovery is not null,"both_owners_live_before_death_"+stage);
                await Ingress(AdventureOp.World,World(6,0),true);
                Check(OrdinaryCombatDeathBlocked&&_ordinarySkillRecovery is null&&_pendingActiveSkill is null&&_pendingOrdinaryCombat is null&&
                    _pendingQuest283 is null&&!CanSendQuest283(readOnly:true),"double_world_death_retires_both_owners_"+stage);
                await Ingress(AdventureOp.World,World(6),true);
                Check(OrdinaryCombatDeathBlocked&&!CanSendActiveSkill(ActiveSkillOp.Cast)&&!CanSendQuest283(readOnly:true),"double_world_same_revision_alive_cannot_unlock_"+stage);
            }
            // Successor movement via actual Changed entry, then a World push through
            // both observer chains, cannot renew a recovery or admit an old reply.
            await Setup();await StartSkill();worldId=await Expire();await StartQuest();
            await Ingress(AdventureOp.World,World(5) with{RequestId=worldId});ordinaryId=(await Read(OrdinaryCombatOp.StateRequest)).Json<EmptyRequest>().RequestId;
            await Ingress(OrdinaryCombatOp.State,Combat(Skill(5)) with{RequestId=ordinaryId});activeId=(await Read(ActiveSkillOp.StateRequest)).Json<EmptyRequest>().RequestId;
            owner=_ordinarySkillRecovery!;
            var advanced=_adventureMovement! with{PositionRevision=6,LastSequence=1,XQ16=_adventureMovement.XQ16+65536,
                Position=point with{X=point.X+.32f},Destination=point with{X=point.X+.32f},Moving=false};
            Check(AdventureEnvelope.StateValid(advanced),"successor_movement_fixture_valid");
            await Ingress(AdventureMovementOp.Changed,new AdventureMovementReply{RequestOpcode=AdventureMovementOp.Changed,Accepted=true,State=advanced});
            await Ingress(AdventureOp.World,World(6),true);SameRecovery(owner,"new_position_double_observers_preserve_total_budget");
            await Ingress(ActiveSkillOp.State,Skill(5) with{RequestId=activeId});
            Check(_activeSkillState is null&&_pendingActiveSkill?.Id==activeId,"successor_position_rejects_old_active_reply");
            now=owner.Started+10000;_Process(0);
            Check(!_authenticated&&_ui.BusinessStatus.Contains("战斗状态仍未确认"),"successor_position_ends_at_original_total_deadline");

            // Existing physical path latch must never be opened on the same
            // connection. Pending policy may retire the connection to normal login.
            foreach(bool recovery in new[]{false,true})
            {
                await Setup();var fatal=await StartQuest(true,true);await StartSkill();if(recovery)await Expire();
                var physical=_connection;_pathFaultedConnection=physical;
                now=recovery?_ordinarySkillRecovery!.Started+9999:_pendingActiveSkill!.Sent+9999;
                await Fatal(fatal);
                Check(ReferenceEquals(physical,_connection)&&PathConnectionFaulted&&!_travelReconnectRunning&&!CanSendQuest283(readOnly:true),"path_latch_stays_on_same_connection_before_deadline_"+recovery);
                now+=1;await Fatal(fatal);
                if(recovery)
                    Check(!ReferenceEquals(physical,_connection)&&!_authenticated&&!_travelReconnectRunning&&_travelIntent is null&&_ui.BusinessStatus.Contains("战斗状态仍未确认"),"total_deadline_retires_physical_connection_without_resume");
                else
                {
                    await Read(AdventureOp.WorldRequest);
                    Check(ReferenceEquals(physical,_connection)&&PathConnectionFaulted&&_ordinarySkillRecovery is not null&&!_travelReconnectRunning,"initial_deadline_does_not_clear_existing_path_latch");
                }
            }
            foreach(bool recovery in new[]{false,true})
            {
                await Setup();await StartQuest();string skill=await StartSkill();if(recovery)await Expire();
                var physical=_connection;_pathFaultedConnection=physical;
                now=recovery?_ordinarySkillRecovery!.Started+10000:_pendingActiveSkill!.Sent+10000;
                await Ingress(Op.Result,new ActionResult{RequestId=skill,RequestOpcode=ActiveSkillOp.Cast,Success=false,Error="business_cold_reload_required"});
                Check(!ReferenceEquals(physical,_connection)&&!_authenticated&&!_travelReconnectRunning&&_travelIntent is null&&
                    _ui.BusinessStatus.Contains("施放结果未确认"),"ordinary_fatal_retires_latched_transport_never_unlocks_it_"+recovery);
            }
            // A real sent accept Commit can coexist with the World recovery phase.
            // The synthetic accepted reply is held until independent Business AND
            // World facts arrive. The normal skill recovery still owns its one read.
            foreach(bool worldFirst in new[]{true,false})
            {
                await Setup();
                var shown=_adventure.Player!;shown.SetSourceHeading(45);float beforeHeading=shown.NpcHeadingForQa;
                int beforePlays=_adventure.NpcAudioForQa?.NpcInteractionPlayCount??0;
                _quest283View="npc";
                Check(SendQuest283(Quest283Op.Open,new Quest283OpenRequest{NpcKey=Quest283Contract.Yesou,Generation=1,
                    ExpectedActorRevision=2,ExpectedPlayerRevision=1,ExpectedPositionRevision=1,MovementSession=new('a',32),MapEpoch="initial"},Quest283Contract.Yesou),
                    "positive_real_quest_open_sent");
                var opened=(await Read(Quest283Op.Open)).Json<Quest283OpenRequest>();
                Check(_adventure.NpcAudioForQa is{} audio&&audio.NpcInteractionPlayCount==beforePlays+1&&shown.NpcFacingHeldForQa&&shown.NpcHeadingForQa!=beforeHeading,
                    "positive_open_dispatch_has_one_actual_audio_and_facing");
                var menu=new Quest283Menu(new('c',64),"yesou","野叟",24849,1116,Quest283Contract.Accept,2,1,1,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+30000);
                var openReply=new Quest283Reply{RequestId=opened.RequestId,RequestOpcode=Quest283Op.Open,Accepted=true,Saved=true,State=Quest() with{Menu=menu}};
                Check(Quest283Envelope.TryReply(new(Quest283Op.Reply,WireJson.Encode(openReply)),out _),"positive_open_reply_fixture_valid");
                await Ingress(Quest283Op.Reply,openReply);
                Check(_quest283PresentedMenu is not null&&_pendingQuest283 is null,"positive_open_reply_creates_owned_menu");
                int plays=_adventure.NpcAudioForQa!.NpcInteractionPlayCount;float heading=shown.NpcHeadingForQa;
                await Ingress(Quest283Op.Reply,openReply);
                Check(_adventure.NpcAudioForQa.NpcInteractionPlayCount==plays&&shown.NpcHeadingForQa==heading,"duplicate_positive_open_reply_does_not_replay");
                await StartSkill(ActiveSkillOp.StateRequest);worldId=await Expire();
                var beforeRecovery=_ordinarySkillRecovery!;var beforeActor=_cachedBusinessState!;var beforeQuest=_quest283State!;
                CommitQuest283(_quest283PresentedMenu!,beforeQuest.Task,false);
                var command=(await Read(Quest283Op.Commit)).Json<Quest283CommitRequest>();
                var issued=new Quest283Reply{RequestId=command.RequestId,RequestOpcode=Quest283Op.Commit,OperationId=command.OperationId};var pendingCommit=_pendingQuest283!;
                Check(_quest283SentCommits.ContainsKey(command.RequestId),"owned_menu_dispatch_tracks_actual_sent_commit");
                Check(_quest283CommitFlight is not null,"held_commit_exact_authority_tracking_established");
                var committed=beforeQuest with{ActorRevision=3,PlayerRevision=2,PositionRevision=2,Phase="accepted",Menu=null,
                    AcceptanceOperationId=issued.OperationId,AcceptanceReceiptSha256=new('d',64),Task=beforeQuest.Task with{Accepted=true,CanAccept=false,ObjectiveMet=true}};
                var success=issued with{Accepted=true,Saved=true,Code="",State=committed};
                await Ingress(Quest283Op.Reply,success);await Ingress(Quest283Op.Reply,success);
                SameRecovery(beforeRecovery,"held_commit_and_duplicate_reply_keep_skill_world_budget_"+worldFirst);
                Check(_quest283CommitFlight?.Reply is not null&&ReferenceEquals(pendingCommit,_pendingQuest283)&&
                    _quest283State?.Phase=="unaccepted"&&_cachedBusinessState!.Adventure!.Experience==0&&_ordinaryCombatState!.Combat!.Gas==10&&
                    !flow.Any(e=>e.Kind=="ui_success"),"held_reply_does_not_invent_gain_or_skill_result_"+worldFirst);
                var afterActor=beforeActor with{Revision=3,Adventure=beforeActor.Adventure! with{Revision=2}};
                if(worldFirst)
                {
                    await Ingress(AdventureOp.World,World(2) with{RequestId=worldId},true);
                    ordinaryId=(await Read(OrdinaryCombatOp.StateRequest)).Json<EmptyRequest>().RequestId;
                    Check(_pendingQuest283 is not null&&!flow.Any(e=>e.Kind=="ui_success"),"world_alone_does_not_release_held_commit");
                    owner=_ordinarySkillRecovery!;
                    await Ingress(BusinessOp.State,afterActor,true);await Read(BusinessOp.EventsRequest);await Read(BusinessOp.StateRequest);
                    SameRecovery(owner,"business_then_quest_success_preserves_existing_ordinary_read");
                }
                else
                {
                    await Ingress(BusinessOp.State,afterActor,true);await Read(BusinessOp.EventsRequest);
                    SameRecovery(beforeRecovery,"actor_alone_preserves_world_barrier_and_budget");
                    Check(_pendingQuest283 is not null&&!flow.Any(e=>e.Kind=="ui_success"),"actor_alone_does_not_release_held_commit");
                    await Ingress(AdventureOp.World,World(2) with{RequestId=worldId},true);
                    await Read(BusinessOp.StateRequest);ordinaryId=(await Read(OrdinaryCombatOp.StateRequest)).Json<EmptyRequest>().RequestId;
                }
                Check(_quest283State?.Phase=="accepted"&&_pendingQuest283 is null&&_ordinarySkillRecovery?.Started==beforeRecovery.Started&&
                    _ordinarySkillRecovery.WorldId==worldId&&_ordinarySkillRecovery.OrdinaryId==ordinaryId&&
                    flow.Count(e=>e.Kind=="ui_success")==1&&flow.Count(e=>e.Kind=="consumed"&&e.Opcode==Quest283Op.Commit)==1,
                    "both_authorities_commit_once_without_stealing_skill_read_"+worldFirst);
                await Quiet("quest_post_success_world_refresh_cannot_duplicate_recovery_read_"+worldFirst);
                await Ingress(OrdinaryCombatOp.State,Combat(Skill(2),3) with{RequestId=ordinaryId});
                activeId=(await Read(ActiveSkillOp.StateRequest)).Json<EmptyRequest>().RequestId;
                await Ingress(ActiveSkillOp.State,Skill(2) with{RequestId=activeId});
                await Ingress(Quest283Op.Reply,success);await Ingress(AdventureOp.World,World(2));
                Check(_ordinarySkillRecovery is null&&_activeSkillState?.Gas==10&&_activeSkillState.NextCastSequence==1&&
                    _cachedBusinessState!.Adventure!.Experience==0&&_adventureWorld!.Self.Experience==0&&flow.Count(e=>e.Kind=="ui_success")==1,
                    "duplicate_after_both_recoveries_never_repeats_success_gas_or_exp_"+worldFirst);
                // The old facing lease legitimately retires at the successor revision,
                // while its applied idle heading remains. A replay would acquire a new lease.
                Check((_adventure.NpcAudioForQa?.NpcInteractionPlayCount??0)==plays&&shown.NpcHeadingForQa==heading&&!shown.NpcFacingHeldForQa,
                    "held_reply_world_reconcile_never_replays_npc_audio_or_facing_"+worldFirst);
                await Quiet("held_commit_and_skill_finish_have_no_unsolicited_mutation_"+worldFirst);
            }
            GD.Print($"SKILL_QUEST283_INTERACTION_PASS checks={checks} native=true realTcp=true gameServer=false syntheticAuthority=true rendered=false wallClockDeadline=false");
        }
        finally{OrdinarySkillClockForQa=null;_quest283FlowForQa=null;peer?.Dispose();_connection.Disconnect(false);}
    }
}
