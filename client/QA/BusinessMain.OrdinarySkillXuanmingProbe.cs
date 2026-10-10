using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Net;
using System.Net.Sockets;
namespace Jianxia2.Client.Business;

// QA only: real GameConnection/FrameCodec, complete _Process, normal native Apply.
// The peer is synthetic authority. Separate cases visit at most two distinct maps in a
// process; no real Host persistence, real old-reader race, or wall-clock timeout claim.
public partial class BusinessMain
{
    internal async Task RunOrdinarySkillXuanmingProbe()
    {
        SetProcess(false);
        string mode=OS.GetEnvironment("SKILL_XUANMING_CASE");
        string[] modes=["cast-busy","retire-state","retire-world","retire-ordinary","retire-active","foreign-world","depart","return","death","fatal","path-fatal","preflight-missing","held-world-first","held-actor-first"];
        if(!modes.Contains(mode))throw new InvalidOperationException("explicit_supported_case_required");
        bool heldMode=mode.StartsWith("held-",StringComparison.Ordinal);
        Quest283State? questOverride=null;
        int checks=0;ulong now=100000;long sequence=0;
        OrdinarySkillClockForQa=()=>now;
        var sent=new List<(ushort Opcode,string Id)>();
        using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
        _port=((IPEndPoint)listener.LocalEndpoint).Port;TcpClient? peer=null;
        BusinessActorState actor=null!;AdventureMovementState movement=null!;FactionTravelState travel=null!;
        string receipt="",lastOperation="",journey="";int map=100;
        var qpoint=new Vec3(78.55000305175781f,0,53.099998474121094f);
        var spoint=heldMode?new Vec3(103.63800048828125f,0,70.89469909667969f):new Vec3(74.52429962158203f,0,52.20989990234375f);
        void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);checks++;GD.Print("PASS SKILL_XUANMING "+label);}
        async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        async Task Until(Func<bool> condition,string label,int seconds=120)
        {
            ulong deadline=Time.GetTicksMsec()+(ulong)seconds*1000;
            while(!condition()){if(Time.GetTicksMsec()>=deadline)throw new TimeoutException(label);await Frame();}
        }
        async Task Receive(ushort opcode,Versioned value)
        {
            await FrameCodec.WriteJsonAsync(peer!.GetStream(),opcode,(object)value);
            await Until(()=>!_connection.Incoming.IsEmpty,"actual_reader_receive",5);
            Check(_connection.Incoming.TryPeek(out var p)&&p.Opcode==opcode,"actual_receive_"+opcode);
            _Process(0);
            Check(_connection.Incoming.IsEmpty,"complete_process_drained_receive_queue");
        }
        async Task<Packet> ReadRaw()
        {
            using var stop=new CancellationTokenSource(10000);
            var p=await FrameCodec.ReadAsync(peer!.GetStream(),stop.Token)??throw new IOException("peer_closed");
            string id=p.Json<EmptyRequest>().RequestId;sent.Add((p.Opcode,id));
            Check(id.Length==32,"actual_request_id_"+p.Opcode);return p;
        }
        async Task<Packet> Read(ushort opcode,bool allowReadOnly=false)
        {
            for(int budget=0;budget<16;budget++)
            {
                var p=await ReadRaw();if(p.Opcode==opcode){Check(true,"actual_send_"+opcode);return p;}
                if(!allowReadOnly)throw new InvalidOperationException("unexpected_opcode_"+p.Opcode+"_wanted_"+opcode);
                await AnswerReadOnly(p);
            }
            throw new InvalidOperationException("bounded_read_dispatch_exhausted");
        }
        async Task Quiet(string label)
        {await Task.Delay(40);Check(!peer!.GetStream().DataAvailable,label);}
        async Task DrainReadOnly(string label)
        {
            for(int budget=0;budget<16;budget++)
            {
                await Task.Delay(30);
                if(!peer!.GetStream().DataAvailable){Check(true,label);return;}
                await AnswerReadOnly(await ReadRaw());
            }
            throw new InvalidOperationException("bounded_idle_dispatch_exhausted");
        }
        void Describe(int gs,long revision,string session)
        {
            map=gs;var profile=gs==100?AdventureMapProfiles.Quanzhou:AdventureMapProfiles.Shaolin;var point=gs==100?qpoint:spoint;
            long x=(long)Math.Round((profile.AnchorGsX+(point.X-profile.AnchorX)/.32)*65536);
            long y=(long)Math.Round((profile.AnchorGsY-(point.Z-profile.AnchorZ)/.16)*65536);
            var player=new AdventurePlayerSummary{CharacterId=7,CharacterGeneration=1,Revision=revision,AppearanceId=1011,Gender="male",Hp=100,MaxHp=100,
                PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=new('b',64)};
            actor=new(){CharacterId=7,Generation=1,Revision=revision,GsMap=gs,X=(int)(x/65536),Y=(int)(y/65536),Name="技能与玄明隔离验证",Level=1,Saved=true,Adventure=player};
            movement=new(){CharacterId=7,CharacterGeneration=1,PositionRevision=revision,Session=session,PolicyId=profile.Policy,PolicyVersion=1,
                NavigationSha256=profile.NavigationHash,GsMap=gs,ClientMap=profile.ClientMap,XQ16=x,YQ16=y,Position=point,Destination=point,Saved=true,Speed=4};
            travel=new(){CharacterId=7,Generation=1,ActorRevision=revision,PlayerRevision=revision,Enabled=true,Saved=true,Phase="loading",Away=gs==204,
                GsMap=gs,ClientMap=profile.ClientMap,ProfileId=profile.Policy,ProfileRevision=1,NavigationSha256=profile.NavigationHash,
                ProfileSemanticSha256=gs==100?FactionTravelContract.QuanzhouSemanticSha256:FactionTravelContract.ShaolinSemanticSha256,
                MovementSession=session,MapEpoch=receipt.Length==0?"initial":receipt,MapLoadToken=new('c',64),JourneyId=journey,LastOperationId=lastOperation,LastReceiptSha256=receipt};
            Check(AdventureEnvelope.StateValid(movement)&&FactionTravelEnvelope.StateValid(travel),"projected_native_owner_and_travel_envelopes_valid");
        }
        AdventureWorldState World(string id="",int? hp=null)=>new()
        {
            RequestId=id,CharacterId=7,CharacterGeneration=1,Sequence=++sequence,PolicyId=movement.PolicyId,PolicyVersion=1,
            NavigationSha256=movement.NavigationSha256,GsMap=map,ClientMap=movement.ClientMap,MapName=map==100?"泉州":"少林",Saved=true,
            Self=actor.Adventure! with{Hp=hp??actor.Adventure!.Hp},Movement=movement,
            Npcs=map==100?[new("yesou","野叟","npc_10045",new(74.41600036621094f,0,79.4822998046875f),270,false,true),
                new("sect-guide","门派接引人","npc_10041",new(77.80000305175781f,0,53.099998474121094f),180,true,true)]:
                [new("jing-yuan","净圆","npc_10048",new(73.77429962158203f,0,52.20989990234375f),180,!heldMode,true),
                 new("xuan-ci","玄慈","npc_10018",new(102.88800048828125f,0,70.89469909667969f),180,heldMode,true),
                 new("xuan-ming","玄明","npc_10052",new(84.71839904785156f,0,75.4999008178711f),180,false,false)]
        };
        ActiveSkillState Skill()=>new()
        {
            CharacterId=7,Generation=1,Revision=1,PlayerRevision=movement.PositionRevision,Enabled=true,Saved=true,
            CompatibilityPolicy=OrdinaryCombatContract.Policy,Provenance="synthetic pending xuanming authority",
            Hp=100,MaxHp=100,Gas=10,MaxGas=10,SkillId=35,SkillLevel=1,NextCastSequence=1,LearnedSkills=[new(35,1,1),new(36,1,1)],
            MovementSession=movement.Session,PositionRevision=movement.PositionRevision,CasterPosition=movement.Position,
            Target=new(3500000001,1,1,10001,120,120,"alive",movement.Position with{X=movement.Position.X+.55f},0,0,0)
        };
        OrdinaryCombatState Combat(string id)=>new()
        {
            RequestId=id,CharacterId=7,Generation=1,ActorRevision=actor.Revision,PlayerRevision=movement.PositionRevision,
            Enabled=true,Saved=true,PolicyId=OrdinaryCombatContract.Policy,CombatNamespace=OrdinaryCombatContract.Namespace,
            MovementSession=movement.Session,PositionRevision=movement.PositionRevision,Learned=[new(35,1,1),new(36,1,1)],Combat=Skill()
        };
        Quest283State Quest()=>questOverride??new()
        {
            Enabled=true,Saved=true,CharacterId=7,Generation=1,ActorRevision=actor.Revision,PlayerRevision=movement.PositionRevision,PositionRevision=movement.PositionRevision,
            GsMap=map,ClientMap=movement.ClientMap,MovementSession=movement.Session,MapEpoch=travel.MapEpoch,
            Phase=heldMode?"accepted":"unaccepted",AcceptanceOperationId=heldMode?new('5',32):"",AcceptanceReceiptSha256=heldMode?new('6',64):"",
            Task=new StarterStoryTaskState(283,Quest283Contract.TaskName,"yesou","xuan-ci",false,false,false,true,false,"","",Quest283Envelope.AcceptDialogue,[])
                with{Accepted=heldMode,CanAccept=!heldMode,ObjectiveMet=heldMode,CanFinish=heldMode}
        };
        StarterStoryReply Story(string id)
        {
            var tasks=new[]{new StarterStoryTaskState(261,"问候","yesou","yesou",false,false,false,true,false,"","",[],[]),
                new StarterStoryTaskState(262,"拜访","yesou","weapons",false,false,false,false,false,"","",[],[]),
                new StarterStoryTaskState(263,"装备","weapons","weapons",false,false,false,false,false,"","",[],[])};
            var state=new StarterStoryState(7,1,movement.PositionRevision,1,0,0,64,0,1000,0,0,tasks,[],0,StarterStoryEnvelope.Catalog,"new-original-starter261-263-atomic-v1");
            return new(){RequestId=id,RequestOpcode=StarterStoryOp.StateRequest,Enabled=true,Accepted=true,Saved=true,SwitchPolicy="new-explicit-starter261-263-enable-v1",State=state};
        }
        async Task AnswerReadOnly(Packet p)
        {
            string id=p.Json<EmptyRequest>().RequestId;
            switch(p.Opcode)
            {
                case StarterStoryOp.StateRequest:
                    var story=Story(id);Check(StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply,WireJson.Encode(story)),out _),"story_wire_valid");
                    await Receive(StarterStoryOp.Reply,story);break;
                case OrdinaryGrowthOp.StateRequest:
                    var growth=new OrdinaryGrowthReply{RequestId=id,RequestOpcode=p.Opcode,Accepted=true,Saved=true,
                        State=new(7,1,actor.Revision,movement.PositionRevision,1,0,0,10,false,"experience_insufficient",false,0)};
                    Check(OrdinaryGrowthEnvelope.TryReply(new(OrdinaryGrowthOp.Reply,WireJson.Encode(growth)),out _),"growth_wire_valid");
                    await Receive(OrdinaryGrowthOp.Reply,growth);break;
                case OrdinaryCombatOp.StateRequest:
                    var combat=Combat(id);Check(OrdinaryCombatEnvelope.TryRead(new(OrdinaryCombatOp.State,WireJson.Encode(combat)),out _,out _),"combat_wire_valid");
                    await Receive(OrdinaryCombatOp.State,combat);break;
                case ActiveSkillOp.StateRequest:
                    var skill=Skill() with{RequestId=id};Check(ActiveSkillEnvelope.TryRead(new(ActiveSkillOp.State,WireJson.Encode(skill)),out _,out _),"active_wire_valid");
                    await Receive(ActiveSkillOp.State,skill);break;
                case Quest283Op.StateRequest:
                    var quest=new Quest283Reply{RequestId=id,RequestOpcode=p.Opcode,Accepted=true,Saved=true,State=Quest()};
                    Check(Quest283Envelope.TryReply(new(Quest283Op.Reply,WireJson.Encode(quest)),out _),"quest283_wire_valid");
                    await Receive(Quest283Op.Reply,quest);break;
                case BusinessOp.StateRequest:await Receive(BusinessOp.State,actor with{RequestId=id});break;
                case AdventureOp.WorldRequest:await Receive(AdventureOp.World,World(id));break;
                case BusinessOp.EventsRequest:await Receive(BusinessOp.EventsPage,new BusinessEventsPage{RequestId=id,CharacterId=7,Cursor=0,More=false});break;
                default:throw new InvalidOperationException("unexpected_non_background_read_"+p.Opcode);
            }
        }
        async Task Bootstrap()
        {
            if(map==100)
            {
                // Actual production startup. Do not inject fresh state, startup
                // completion flags, or future polling thresholds to skip a branch.
                var story=await Read(StarterStoryOp.StateRequest);var growth=await Read(OrdinaryGrowthOp.StateRequest);
                var combat=await Read(OrdinaryCombatOp.StateRequest);var events=await Read(BusinessOp.EventsRequest);
                await AnswerReadOnly(story);
                Check(_pendingOrdinaryGrowth?.Id==growth.Json<EmptyRequest>().RequestId&&_pendingOrdinaryCombat?.Id==combat.Json<EmptyRequest>().RequestId&&_pendingQuest283 is null,"startup_read_backpressure_real");
                await AnswerReadOnly(growth);await AnswerReadOnly(combat);
                var active=await Read(ActiveSkillOp.StateRequest);await AnswerReadOnly(active);await AnswerReadOnly(events);
                Check(_ordinaryCombatFresh&&_activeSkillState?.Gas==10&&_pendingOrdinaryGrowth is null&&_pendingOrdinaryCombat is null,"freshness_acquired_only_from_wire");
            }
            await AnswerReadOnly(await Read(Quest283Op.StateRequest));
            Check(_travelGameplayStarted&&_pendingStarterStory is null&&_pendingOrdinaryGrowth is null&&_pendingOrdinaryCombat is null&&_pendingEvents is null&&_pendingQuest283 is null,"all_actual_startup_reads_consumed");
            _Process(0);await Quiet("startup_no_residual_wire_packet");
            if(map==204)
            {
                // Initial World arrived before Quest283 capability and therefore
                // legitimately lost its Xuanci affordance. Refresh through the
                // real poll after capability; never fabricate the flag locally.
                _Process(.6);await AnswerReadOnly(await Read(AdventureOp.WorldRequest));
                Check(_adventureWorld!.Npcs.Single(n=>n.Key==Quest283Contract.XuanCi).InteractionImplemented,"post_capability_world_restores_server_xuanci_flag");
                await Quiet("shaolin_post_capability_poll_consumed");
            }
        }
        async Task NativeReadyAndAck()
        {
            await Until(()=>_adventure.Phase=="failed"||_adventure.ReadyFor(movement,_authenticationGeneration,travel.MapEpoch),"normal_native_owner_ready");
            Check(_adventure.ReadyFor(movement,_authenticationGeneration,travel.MapEpoch),"actual_native_loader_and_all_world_actors_ready");
            Check(!WantedEnvelopeProbeOnly&&_adventure.Player?.NativePresentation==true,"normal_native_apply_not_probe_bypass");
            Check(_pendingTravel is null or {Opcode:FactionTravelOp.Ready},"no_unowned_ready_substitute");
            _Process(0);var ready=(await Read(FactionTravelOp.Ready)).Json<FactionTravelReadyRequest>();
            Check(ready.MapEpoch==travel.MapEpoch&&ready.MovementSession==movement.Session,"ready_exact_current_map_owner");
            travel=travel with{Phase="ready"};
            await Receive(FactionTravelOp.Reply,new FactionTravelReply{RequestId=ready.RequestId,RequestOpcode=FactionTravelOp.Ready,Accepted=true,Saved=true,State=travel});
            await Bootstrap();
        }
        async Task Setup(int gs)
        {
            CancelFactionTravelRecovery(true);RetireConnection();peer?.Dispose();var accepting=listener.AcceptTcpClientAsync();
            Check(await _connection.ConnectAsync("127.0.0.1",_port),"real_loopback_connected");peer=await accepting.WaitAsync(TimeSpan.FromSeconds(10));peer.NoDelay=true;
            receipt=gs==204?new('d',64):"";lastOperation=gs==204?new('e',32):"";journey=gs==204?new('f',32):"";
            Describe(gs,10,Guid.NewGuid().ToString("N"));
            // Seed an isolated authenticated selection only. Thereafter World,
            // Ready, all startup reads and map travel go through real transport.
            _authenticated=true;_selected=7;_inAdventure=true;_adventureAccount="probe";_travelAccount="probe";_travelResumeTicket="isolated-memory-only-ticket";
            _cachedBusinessState=actor;_adventureMovement=movement;_travelState=travel;_ui.ShowAdventureWorld(actor);OrdinaryGrowthActorObserved(actor);
            _adventure.Apply(actor,movement,_authenticationGeneration,travel.MapEpoch);
            RequestAdventureWorld();var request=(await Read(AdventureOp.WorldRequest)).Json<EmptyRequest>();
            var world=World(request.RequestId);Check(AdventureEnvelope.TryWorld(new(AdventureOp.World,WireJson.Encode(world)),out _),"initial_world_envelope_valid");
            await Receive(AdventureOp.World,world);await NativeReadyAndAck();
        }
        async Task<string> Start(ushort opcode)
        {
            if(opcode==ActiveSkillOp.Cast)
            {
                await Until(()=>_adventure.ActiveSkillReady,"actual_native_skill_adapter_ready");
                _ordinaryTargetSelected=true;RefreshOrdinaryCombatCast();Check(CanSendActiveSkill(opcode),"real_cast_gate_ready_after_explicit_selection");CastActiveSkill(35);
            }
            else {Check(CanSendActiveSkill(opcode),"real_active_read_gate_ready");Send(opcode,new EmptyRequest());}
            string id=(await Read(opcode)).Json<EmptyRequest>().RequestId;
            Check(_pendingActiveSkill?.Id==id,"actual_pending_active_owner");return id;
        }
        async Task<OrdinarySkillRecovery> Recover(string stage)
        {
            now=_pendingActiveSkill!.Sent+10000;_Process(0);
            var world=await Read(AdventureOp.WorldRequest);var r=_ordinarySkillRecovery!;
            Check(r.WorldId==world.Json<EmptyRequest>().RequestId&&r.Started==now,"initial_timeout_one_world_budget");
            if(stage=="world")return r;
            await Receive(AdventureOp.World,World(r.WorldId!));
            var ordinary=await Read(OrdinaryCombatOp.StateRequest);r=_ordinarySkillRecovery!;
            Check(r.OrdinaryId==ordinary.Json<EmptyRequest>().RequestId&&r.Started==now,"ordinary_phase_same_total_budget");
            if(stage=="ordinary")return r;
            await AnswerReadOnly(ordinary);var active=await Read(ActiveSkillOp.StateRequest);r=_ordinarySkillRecovery!;
            Check(r.ActiveId==active.Json<EmptyRequest>().RequestId&&r.Started==now,"active_phase_same_total_budget");return r;
        }
        async Task OpenTravel(OrdinarySkillRecovery? retired=null,bool expectMissing=false)
        {
            string key=map==100?FactionTravelAssets.GuideKey:FactionTravelAssets.ReturnKey;
            OpenFactionTravelNpc(key);
            Check(_ordinarySkillRecovery is null&&_ordinarySkillRetired is null&&_pendingActiveSkill is null,"explicit_travel_retires_active_wait_synchronously");
            var state=(await Read(FactionTravelOp.StateRequest,true)).Json<FactionTravelStateRequest>();
            // An old Ordinary read may still belong to the existing normal
            // teaching/read path. CloseActiveSkills does not retire that owner.
            if(retired?.OrdinaryId is{} ordinary&&_pendingOrdinaryCombat?.Id==ordinary)
                await Receive(OrdinaryCombatOp.State,Combat(ordinary));
            await Receive(FactionTravelOp.Reply,new FactionTravelReply{RequestId=state.RequestId,RequestOpcode=FactionTravelOp.StateRequest,Accepted=true,Saved=true,State=travel with{Menu=null}});
            if(expectMissing)
            {
                await Until(()=>!_travelPreflight,"failed_preflight_finished",15);await DrainReadOnly("failed_preflight_only_normal_reads");
                Check(_pendingTravel is null&&!_ui.FactionTravelOpen&&_ordinarySkillRecovery is null,"missing_model_no_open_or_revived_recovery");return;
            }
            var open=(await Read(FactionTravelOp.Open,true)).Json<FactionTravelOpenRequest>();
            Check(open.NpcKey==key,"actual_travel_open_identity");
            travel=travel with{Menu=new FactionTravelMenu(new('a',64),key,map==100?FactionTravelContract.Depart:FactionTravelContract.Return,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+30000)};
            await Receive(FactionTravelOp.Reply,new FactionTravelReply{RequestId=open.RequestId,RequestOpcode=FactionTravelOp.Open,Accepted=true,Saved=true,State=travel});
            await DrainReadOnly("open_menu_no_unconsumed_normal_reads");
            Check(_ui.FactionTravelOpen&&_ordinarySkillRecovery is null,"real_menu_with_old_recovery_retired");
        }
        async Task TravelTo(int destination)
        {
            var before=_connection;var oldMovement=movement;string action=destination==204?FactionTravelContract.Depart:FactionTravelContract.Return;
            Check(_travelState?.Menu is{} menu&&menu.Action==action,"owned_current_menu_before_commit");
            CommitFactionTravel(_travelState!.Menu!);var command=(await Read(FactionTravelOp.Commit,true)).Json<FactionTravelCommitRequest>();
            var accepting=listener.AcceptTcpClientAsync();lastOperation=command.OperationId;receipt=destination==204?new('1',64):new('2',64);if(destination==204)journey=command.OperationId;
            Describe(destination,actor.Revision+1,Guid.NewGuid().ToString("N"));
            var committed=travel with{Phase="reconnect"};
            Check(FactionTravelEnvelope.StateValid(committed),"synthetic_committed_descriptor_valid");
            await Receive(FactionTravelOp.Reply,new FactionTravelReply{RequestId=command.RequestId,RequestOpcode=FactionTravelOp.Commit,Accepted=true,Saved=true,State=committed});
            var oldPeer=peer;peer=await accepting.WaitAsync(TimeSpan.FromSeconds(10));peer.NoDelay=true;oldPeer?.Dispose();
            var resume=(await Read(Op.AuthResume)).Json<ResumeRequest>();
            await Receive(Op.AuthResult,new AuthResult{RequestId=resume.RequestId,RuntimeMode="gs-business-lua55-online-v1",Success=true,Username="probe",Token="isolated-memory-only-ticket",Characters=[new(){Id=7,Name=actor.Name}]});
            var select=(await Read(Op.CharacterSelect)).Json<CharacterSelectRequest>();
            await Receive(Op.Result,new ActionResult{RequestId=select.RequestId,RequestOpcode=Op.CharacterSelect,Success=true});
            await Receive(BusinessOp.State,actor);
            var move=(await Read(AdventureMovementOp.StateRequest)).Json<EmptyRequest>();
            await Receive(AdventureMovementOp.Reply,new AdventureMovementReply{RequestId=move.RequestId,RequestOpcode=AdventureMovementOp.StateRequest,Accepted=true,State=movement});
            var world=(await Read(AdventureOp.WorldRequest)).Json<EmptyRequest>();var read=(await Read(FactionTravelOp.StateRequest)).Json<FactionTravelStateRequest>();
            Check(read.OperationId==command.OperationId,"actual_reconnect_receipt_query");
            await Receive(AdventureOp.World,World(world.RequestId));
            travel=travel with{QueriedOperationId=command.OperationId,QueriedOperationCommitted=true,QueriedOperationAction=action,QueriedReceiptSha256=receipt};
            await Receive(FactionTravelOp.Reply,new FactionTravelReply{RequestId=read.RequestId,RequestOpcode=FactionTravelOp.StateRequest,Accepted=true,Saved=true,State=travel});
            // The loading descriptor changes MapEpoch and production Apply clears
            // the former view World. Let the real poll refill that new binding;
            // never repair Ready by assigning a view World or skipping Apply.
            _Process(.6);var boundWorld=(await Read(AdventureOp.WorldRequest)).Json<EmptyRequest>();
            await Receive(AdventureOp.World,World(boundWorld.RequestId));
            await NativeReadyAndAck();
            Check(!ReferenceEquals(before,_connection)&&movement.Session!=oldMovement.Session&&_travelIntent is null&&!_travelReconnectRunning,"real_new_transport_map_owner_and_receipt_reconciled");
        }
        IEnumerable<Node> Nodes(Node parent)
        {foreach(Node child in parent.GetChildren()){yield return child;foreach(var n in Nodes(child))yield return n;}}
        void ThreeNpcs(string label)
        {
            Check(_adventureWorld is{GsMap:204,Npcs.Count:3}&&_adventure.ReadyFor(movement,_authenticationGeneration,travel.MapEpoch),label+"_three_advertised_npcs_native_ready");
            var nativeWorld=_adventureWorld!;
            foreach(var npc in nativeWorld.Npcs)
            {
                var native=Nodes(_adventure).OfType<ActorView>().Single(n=>n.EntityId==FactionTravelAssets.SourceSpawnId(npc));
                Check(FactionTravelAssets.NpcValid(npc,204)&&native.NativePresentation&&native.SourceMeshCount>0&&native.ModelPath=="res://assets/characters/"+npc.ModelResource+".gltf"&&
                    native.Position.DistanceTo(_adventure.Map!.RenderActorPosition(npc.Position))<.0001f&&native.SourceHeadingDegrees==npc.HeadingDegrees,
                    label+"_native_mesh_exact_placement_heading_"+npc.Key);
            }
            var x=nativeWorld.Npcs.Single(n=>n.Key==FactionTravelAssets.XuanmingKey);
            Check(!x.CanContact&&!x.InteractionImplemented&&!FactionTravelAssets.IsTravelNpc(x.Key),label+"_display_only_no_task_authority");
            Check(!CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest)&&!CanSendActiveSkill(ActiveSkillOp.StateRequest)&&!CanSendActiveSkill(ActiveSkillOp.Cast),label+"_ordinary_skills_still_quanzhou_only");
        }
        ActiveSkillReply CastSuccess(string id,ActiveSkillState before)
        {
            var target=before.Target!;int gas=before.Gas!.Value;string castId=$"35-7-1-{before.NextCastSequence}";
            var cast=new ActiveSkillEvent(before.LastEventId+1,castId,"Cast",35,35,1,11069,
                7,1,target.EntityId,target.Generation,before.Revision+1,"casting",before.ServerTimeMs+100,
                0,target.Hp,target.Hp,gas,gas-1,0,0,0,OrdinaryCombatContract.Policy);
            var after=before with{RequestId="",Gas=gas-1,Revision=before.Revision+1,
                PlayerRevision=before.PlayerRevision+1,PositionRevision=before.PositionRevision+1,
                NextCastSequence=before.NextCastSequence+1,ServerTimeMs=cast.ServerTimeMs,LastEventId=cast.EventId,
                PendingCastId=castId,PendingImpactAtMs=cast.ServerTimeMs+400,Events=[cast]};
            return new(){RequestId=id,RequestOpcode=ActiveSkillOp.Cast,Accepted=true,Saved=true,State=after,Events=[cast]};
        }
        async Task HeldFinish(bool worldFirst)
        {
            ThreeNpcs("held_start");var flow=new List<Quest283FlowObservation>();_quest283FlowForQa=flow.Add;
            Check(Quest283Envelope.NpcContact(_adventureWorld,_adventureMovement,Quest283Contract.XuanCi),"actual_three_npc_world_xuanci_contact");
            int beforePlays=_adventure.NpcAudioForQa?.NpcInteractionPlayCount??0;
            OpenQuest283Npc(Quest283Contract.XuanCi);await AnswerReadOnly(await Read(Quest283Op.StateRequest));
            var opened=(await Read(Quest283Op.Open)).Json<Quest283OpenRequest>();
            var menu=new Quest283Menu(new('7',64),Quest283Contract.XuanCi,"玄慈",15280,1252,Quest283Contract.Finish,
                actor.Revision,movement.PositionRevision,movement.PositionRevision,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+30000);
            var open=new Quest283Reply{RequestId=opened.RequestId,RequestOpcode=Quest283Op.Open,Accepted=true,Saved=true,State=Quest() with{Menu=menu}};
            Check(Quest283Envelope.TryReply(new(Quest283Op.Reply,WireJson.Encode(open)),out _),"real_finish_open_reply_valid");
            await Receive(Quest283Op.Reply,open);
            Check(_quest283PresentedMenu is not null&&_adventure.NpcAudioForQa is{} audio&&audio.NpcInteractionPlayCount==beforePlays+1&&
                _adventure.Player!.NpcFacingHeldForQa,"actual_open_menu_one_audio_and_facing");
            int plays=_adventure.NpcAudioForQa!.NpcInteractionPlayCount;var shownPlayer=_adventure.Player!;float heading=shownPlayer.NpcHeadingForQa;
            var before=_quest283State!;CommitQuest283(_quest283PresentedMenu!,before.Task,true);
            var command=(await Read(Quest283Op.Commit)).Json<Quest283CommitRequest>();var owner=_pendingQuest283!;
            Check(_quest283CommitFlight is not null&&_quest283SentCommits.ContainsKey(command.RequestId)&&command.Action==Quest283Contract.Finish,"actual_sent_finish_has_exact_commit_owner");
            var completed=before with{Menu=null,ActorRevision=before.ActorRevision+1,PlayerRevision=before.PlayerRevision+1,PositionRevision=before.PositionRevision+1,
                Phase="completed",Sect=1,Experience=500,CompletionExperience=500,CompletionOperationId=command.OperationId,CompletionReceiptSha256=new('8',64),
                Task=before.Task with{Accepted=false,Completed=true,ObjectiveMet=true,CanFinish=false,CanAccept=false}};
            var ack=new Quest283Reply{RequestId=command.RequestId,RequestOpcode=Quest283Op.Commit,OperationId=command.OperationId,Accepted=true,Saved=true,State=completed};
            Check(Quest283Envelope.TryReply(new(Quest283Op.Reply,WireJson.Encode(ack)),out _),"finish_ack_valid_exact_increment");
            await Receive(Quest283Op.Reply,ack);await Receive(Quest283Op.Reply,ack);
            void StillHeld(string name)
            {
                Check(_pendingQuest283 is{} pending&&ReferenceEquals(owner,pending)&&pending.Sent==owner.Sent&&_quest283CommitFlight?.Reply is not null&&
                    _quest283State?.Phase=="accepted"&&!flow.Any(x=>x.Kind=="ui_success"),name);
            }
            StillHeld("finish_ack_and_duplicate_held_for_authority");
            await Receive(AdventureOp.World,World());StillHeld("same_owner_legal_world_keeps_original_commit_wait");
            // Protocol permits <=3. Test legal synthetic presence refresh of only
            // the display-only third NPC, never change its immutable identity.
            var without=World();without=without with{Npcs=without.Npcs.Where(n=>n.Key!=FactionTravelAssets.XuanmingKey).ToArray()};
            Check(AdventureEnvelope.TryWorld(new(AdventureOp.World,WireJson.Encode(without)),out _),"third_npc_absence_is_legal_world_fixture");
            await Receive(AdventureOp.World,without);StillHeld("third_npc_removal_does_not_consume_finish");
            await Receive(AdventureOp.World,World());StillHeld("third_npc_readd_does_not_replace_deadline_or_consume_finish");ThreeNpcs("held_third_restored");
            Check(_cachedBusinessState!.Adventure!.Experience==0&&_adventureWorld!.Self.Experience==0&&
                (_adventure.NpcAudioForQa?.NpcInteractionPlayCount??0)==plays,"held_old_authorities_no_local_reward_or_audio_replay");
            var beforePlayer=actor.Adventure!;
            var afterActor=actor with{Revision=actor.Revision+1,Adventure=beforePlayer with{Revision=beforePlayer.Revision+1,Experience=500,Sect=1}};
            actor=afterActor;movement=movement with{PositionRevision=movement.PositionRevision+1};
            if(worldFirst)
            {
                await Receive(AdventureOp.World,World());StillHeld("world_alone_does_not_complete_finish");
                await Receive(BusinessOp.State,actor);
            }
            else
            {
                await Receive(BusinessOp.State,actor);StillHeld("business_alone_does_not_complete_finish");
                await Receive(AdventureOp.World,World());
            }
            // A complete production frame may already own a new read-only State
            // after consuming the held Commit. Diagnose each original conjunct,
            // then prove both retired Commit and exact new refresh ownership.
            var afterPending=_pendingQuest283;
            int successes=flow.Count(x=>x.Kind=="ui_success");
            int commitConsumptions=flow.Count(x=>x.Kind=="consumed"&&x.Opcode==Quest283Op.Commit&&x.RequestId==command.RequestId);
            GD.Print("SKILL_XUANMING_HELD_DIAGNOSTIC "+System.Text.Json.JsonSerializer.Serialize(new
            {
                mode,CommitRequestId=command.RequestId,PendingNull=afterPending is null,
                PendingOpcode=afterPending?.Opcode,PendingRequestId=afterPending?.Request.RequestId,
                OriginalPendingRetained=ReferenceEquals(owner,afterPending),OriginalGenericPending=_pending.ContainsKey(command.RequestId),
                HeldFlightPresent=_quest283CommitFlight is not null,Phase=_quest283State?.Phase,
                UiSuccesses=successes,CommitConsumptions=commitConsumptions,Flow=flow.ToArray()
            }));
            Check(!ReferenceEquals(owner,afterPending)&&!_pending.ContainsKey(command.RequestId),"finish_original_commit_rpc_retired");
            Check(_quest283CommitFlight is null,"finish_held_commit_slot_cleared");
            Check(_quest283State?.Phase=="completed","finish_completed_projection_observed");
            Check(successes==1&&commitConsumptions==1,"finish_exact_single_success_and_consumed_commit");
            var refresh=afterPending??throw new InvalidOperationException("finish_same_frame_refresh_missing");
            Check(refresh.Opcode==Quest283Op.StateRequest&&refresh.Request.RequestId!=command.RequestId&&
                Quest283PendingCurrent(refresh)&&_pending.ContainsKey(refresh.Request.RequestId),
                "finish_same_frame_current_readonly_refresh_has_new_request_id");
            questOverride=completed;await DrainReadOnly("all_post_finish_actual_reads_consumed");
            Check(sent.Count(x=>x.Opcode==Quest283Op.StateRequest&&x.Id==refresh.Request.RequestId)==1&&
                flow.Count(x=>x.Kind=="consumed"&&x.Opcode==Quest283Op.StateRequest&&x.RequestId==refresh.Request.RequestId)==1,
                "finish_exact_new_refresh_sent_and_consumed_once");
            Check(_pendingQuest283 is null&&_quest283CommitFlight is null&&_quest283State?.Phase=="completed"&&
                flow.Count(x=>x.Kind=="ui_success")==1&&flow.Count(x=>x.Kind=="consumed"&&x.Opcode==Quest283Op.Commit)==1,
                "exact_business_and_world_release_one_finish_success");
            await Receive(Quest283Op.Reply,ack);await Receive(AdventureOp.World,World());
            Check(flow.Count(x=>x.Kind=="ui_success")==1&&_cachedBusinessState!.Adventure!.Experience==500&&_adventureWorld!.Self.Experience==500&&
                _adventure.NpcAudioForQa!.NpcInteractionPlayCount==plays&&shownPlayer.NpcHeadingForQa==heading&&!shownPlayer.NpcFacingHeldForQa,
                "completed_duplicates_no_reward_audio_or_facing_replay");
            ThreeNpcs("finish_complete");Check(sent.Count(x=>x.Opcode==Quest283Op.Commit)==1&&sent.All(x=>x.Opcode!=ActiveSkillOp.Cast&&x.Opcode!=OrdinaryCombatOp.Learn),"finish_one_explicit_commit_no_skill_or_learning_write");
            await Quiet("held_finish_no_residual_wire");
        }
        async Task Late(string id,ushort opcode,ActiveSkillState old)
        {
            long exp=_adventureWorld!.Self.Experience;var physical=_connection;var current=_activeSkillState;
            if(opcode==ActiveSkillOp.Cast)
            {
                var success=CastSuccess(id,old);
                Check(ActiveSkillEnvelope.TryRead(new(ActiveSkillOp.Reply,WireJson.Encode(success)),out _,out _),"late_success_envelope_valid_with_observable_gas_change");
                await Receive(ActiveSkillOp.Reply,success);
                var rejection=new ActiveSkillReply{RequestId=id,RequestOpcode=opcode,Accepted=false,Saved=true,Code="insufficient_gas",State=old};
                Check(ActiveSkillEnvelope.TryRead(new(ActiveSkillOp.Reply,WireJson.Encode(rejection)),out _,out _),"late_rejection_envelope_valid");
                await Receive(ActiveSkillOp.Reply,rejection);
                var changed=success.State! with{RequestId=""};
                Check(ActiveSkillEnvelope.TryRead(new(ActiveSkillOp.Changed,WireJson.Encode(changed)),out _,out _),"late_changed_envelope_valid");
                await Receive(ActiveSkillOp.Changed,changed);
            }
            else
            {
                var state=old with{RequestId=id};Check(ActiveSkillEnvelope.TryRead(new(ActiveSkillOp.State,WireJson.Encode(state)),out _,out _),"late_state_envelope_valid");
                await Receive(ActiveSkillOp.State,state);
            }
            await Receive(Op.Result,new ActionResult{RequestId=id,RequestOpcode=opcode,Success=false,Error="business_cold_reload_required"});
            Check(ReferenceEquals(physical,_connection)&&_authenticated&&_adventureWorld!.Self.Experience==exp&&ReferenceEquals(current,_activeSkillState),"new_peer_old_skill_id_cannot_replay_or_disconnect_new_owner");
        }
        try
        {
            if(mode=="preflight-missing")
                Check(!File.Exists(ProjectSettings.GlobalizePath("res://assets/characters/npc_10052.gltf")),"owned_runtime_missing_gltf_fixture_required");
            await Setup(heldMode||mode is "return" or "fatal" or "path-fatal"?204:100);
            if(heldMode)await HeldFinish(mode=="held-world-first");
            else if(mode=="return")
            {
                ThreeNpcs("cold_shaolin");var oldWorld=World();var oldPhysical=_connection;
                await OpenTravel();await TravelTo(100);
                Check(_activeSkillState is{Gas:10}&&!_ordinaryTargetSelected&&!ReferenceEquals(oldPhysical,_connection)&&!CanSendActiveSkill(ActiveSkillOp.Cast),"return_new_reads_no_old_target_authority");
                _ordinaryTargetSelected=true;RefreshOrdinaryCombatCast();
                Check(CanSendActiveSkill(ActiveSkillOp.Cast),"return_fresh_server_reads_allow_cast_only_after_explicit_qa_selection");
                _ordinaryTargetSelected=false;RefreshOrdinaryCombatCast();
                await Start(ActiveSkillOp.StateRequest);var r=await Recover("world");
                await Receive(AdventureOp.World,oldWorld);
                Check(ReferenceEquals(r,_ordinarySkillRecovery)&&_adventureMovement!.GsMap==100,"late_shaolin_world_cannot_reset_new_quanzhou_recovery");
                now=r.Started+10000;_Process(0);
                Check(!_authenticated&&_ui.BusinessStatus.Contains("战斗状态仍未确认")&&!_travelReconnectRunning&&_travelResumeTicket.Length==0,"new_return_timeout_normal_login_no_travel_resume");
            }
            else if(mode is "fatal" or "path-fatal")
            {
                ThreeNpcs("fatal_ready");Check(RequestQuest283State(),"actual_current_quest_read");
                var request=(await Read(Quest283Op.StateRequest)).Json<Quest283StateRequest>();var physical=_connection;
                // Seeded existing latch only; fault acquisition through Path packets is
                // outside this case. This tests its interaction with current fatal.
                if(mode=="path-fatal")_pathFaultedConnection=_connection;
                await Receive(Quest283Op.Reply,new Quest283Reply{RequestId=request.RequestId,RequestOpcode=Quest283Op.StateRequest,Accepted=false,Code="quest283_cold_reload_required"});
                if(mode=="path-fatal")Check(ReferenceEquals(physical,_connection)&&PathConnectionFaulted&&!_travelReconnectRunning,"same_physical_path_latch_not_released_by_quest_fatal");
                else Check(!ReferenceEquals(physical,_connection)&&!_authenticated&&!_travelReconnectRunning,"current_shaolin_quest_fatal_normal_login");
            }
            else
            {
                ushort opcode=mode is "cast-busy" or "depart"?ActiveSkillOp.Cast:ActiveSkillOp.StateRequest;
                var oldSkill=Skill();var oldCombat=_ordinaryCombatState!;string oldId=await Start(opcode);OrdinarySkillRecovery? r=null;
                if(mode=="cast-busy")
                {
                    OpenFactionTravelNpc(FactionTravelAssets.GuideKey);
                    Check(_pendingActiveSkill?.Id==oldId&&_pendingTravel is null,"live_cast_blocks_travel_without_retiring_mutation");await Quiet("live_cast_no_travel_or_duplicate_cast");
                    r=await Recover("world");
                }
                else if(mode is "retire-world" or "retire-ordinary" or "retire-active" or "foreign-world" or "death" or "depart")
                    r=await Recover(mode=="retire-ordinary"?"ordinary":mode=="retire-active"?"active":"world");
                if(mode=="foreign-world")
                {
                    var recovery=r??throw new InvalidOperationException("expected_world_recovery");
                    var oldActor=actor;var oldMovement=movement;var oldTravel=travel;
                    receipt=new('d',64);lastOperation=new('e',32);journey=new('f',32);Describe(204,10,Guid.NewGuid().ToString("N"));var foreign=World(recovery.WorldId!);
                    Check(AdventureEnvelope.TryWorld(new(AdventureOp.World,WireJson.Encode(foreign)),out _),"individually_valid_three_npc_foreign_map_world");
                    actor=oldActor;movement=oldMovement;travel=oldTravel;map=100;
                    await Receive(AdventureOp.World,foreign);
                    Check(ReferenceEquals(recovery,_ordinarySkillRecovery)&&_pendingAdventureWorld==recovery.WorldId&&_adventureMovement!.GsMap==100,"wrong_map_world_does_not_consume_or_reset_recovery");
                    await Receive(AdventureOp.World,World(recovery.WorldId!));var read=await Read(OrdinaryCombatOp.StateRequest);var ordinary=_ordinarySkillRecovery!;
                    await Receive(AdventureOp.World,World());
                    Check(ReferenceEquals(ordinary,_ordinarySkillRecovery)&&ordinary.Started==recovery.Started&&ordinary.OrdinaryId==read.Json<EmptyRequest>().RequestId,"same_owner_repeat_world_preserves_original_read_budget");
                    now=recovery.Started+10000;_Process(0);Check(!_authenticated&&!_travelReconnectRunning,"one_total_window_no_auto_retry");
                }
                else if(mode=="death")
                {
                    var recovery=r??throw new InvalidOperationException("expected_death_recovery");
                    await Receive(AdventureOp.World,World(recovery.WorldId!,0));
                    Check(OrdinaryCombatDeathBlocked&&_ordinarySkillRecovery is null&&!CanSendActiveSkill(ActiveSkillOp.Cast),"death_before_recovery_progress");
                    await Receive(AdventureOp.World,World());
                    Check(OrdinaryCombatDeathBlocked&&!CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest),"same_revision_alive_cannot_unlock_death");
                }
                else
                {
                    // A background travel read does not close the old wait.
                    var oldRecovery=_ordinarySkillRecovery;var oldPending=_pendingActiveSkill;
                    RequestFactionTravelState();var background=(await Read(FactionTravelOp.StateRequest)).Json<FactionTravelStateRequest>();
                    await Receive(FactionTravelOp.Reply,new FactionTravelReply{RequestId=background.RequestId,RequestOpcode=FactionTravelOp.StateRequest,Accepted=true,Saved=true,State=travel});
                    Check(ReferenceEquals(oldRecovery,_ordinarySkillRecovery)&&ReferenceEquals(oldPending,_pendingActiveSkill),"background_travel_read_preserves_skill_owner");
                    int castCount=sent.Count(x=>x.Opcode==ActiveSkillOp.Cast);
                    await OpenTravel(r,mode=="preflight-missing");
                    if(mode=="depart")
                    {
                        var oldWorld=World();await TravelTo(204);ThreeNpcs("arrival");
                        int plays=_adventure.NpcAudioForQa?.NpcInteractionPlayCount??0;await Late(oldId,opcode,oldSkill);await Receive(AdventureOp.World,oldWorld);
                        Check(OrdinaryCombatEnvelope.TryRead(new(OrdinaryCombatOp.State,WireJson.Encode(oldCombat)),out _,out _),"old_ordinary_wire_valid");
                        await Receive(OrdinaryCombatOp.State,oldCombat);
                        await Receive(OrdinaryCombatOp.Changed,oldCombat with{RequestId=""});
                        Check(_ordinaryCombatState is null&&_pendingOrdinaryCombat is null&&_activeSkillState is null,"old_normal_ordinary_read_and_changed_rejected_after_map_retirement");
                        await Receive(AdventureOp.World,World());ThreeNpcs("after_old_and_repeated_world");
                        Check((_adventure.NpcAudioForQa?.NpcInteractionPlayCount??0)==plays,"world_and_old_skill_no_npc_audio_replay");
                    }
                    else await Late(oldId,opcode,oldSkill);
                    Check(sent.Count(x=>x.Opcode==ActiveSkillOp.Cast)==castCount&&sent.All(x=>x.Opcode!=OrdinaryCombatOp.Learn),"no_cast_replay_or_learning_write");
                    if(mode=="preflight-missing")Check(sent.All(x=>x.Opcode!=FactionTravelOp.Open&&x.Opcode!=FactionTravelOp.Commit),"missing_original_model_blocks_preflight_write");
                    if(mode=="cast-busy")
                    {
                        // Positive admission control for the SAME complete success
                        // constructor used above. This is a new explicit cast,
                        // after the no-replay assertion, not a timeout retry.
                        CloseFactionTravel();var before=_activeSkillState!;
                        string admitted=await Start(ActiveSkillOp.Cast);var success=CastSuccess(admitted,before);
                        Check(ActiveSkillEnvelope.TryRead(new(ActiveSkillOp.Reply,WireJson.Encode(success)),out _,out _)&&
                            ActiveSkillEnvelope.Follows(success.State!,before,7,1),"positive_current_owner_success_is_valid");
                        await Receive(ActiveSkillOp.Reply,success);
                        Check(_pendingActiveSkill is null&&_activeSkillState is{} consumed&&consumed.Gas==before.Gas-1&&
                            consumed.PendingCastId==success.State!.PendingCastId&&_activeSkillCursor==success.State!.LastEventId,
                            "same_complete_success_consumed_for_current_real_cast_owner");
                    }
                }
            }
            GD.Print($"SKILL_XUANMING_PASS case={mode} checks={checks} actualTcp=true fullProcess=true native=true host=false oldReaderRace=false wallClockTimeout=false");
        }
        finally
        {
            OrdinarySkillClockForQa=null;_quest283FlowForQa=null;CancelFactionTravelRecovery(true);RetireConnection();peer?.Dispose();listener.Stop();
            for(int i=0;i<4;i++)await Frame();
        }
    }
}
