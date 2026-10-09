using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Shared;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using NavigationMesh = Jianxia2.Shared.NavigationMesh;
namespace Jianxia2.Client.Business;

// Native source models/map with explicitly injected controller envelopes and
// real outgoing loopback TCP. This is NOT a live authoritative Host acceptance.
public partial class BusinessMain
{
    internal async Task RunNpcFacingAcceptance()
    {
        var labels = new List<string>();
        string output = OS.GetEnvironment("NPC_FACING_OUTPUT"); Directory.CreateDirectory(output);
        bool rendered = OS.GetEnvironment("NPC_FACING_RENDERED") == "1";
        void Check(bool ok, string label) { if (!ok) throw new InvalidOperationException(label); labels.Add(label); GD.Print("PASS NPC_FACING " + label); }
        bool Angle(ActorView actor, float wanted) => Math.Abs(Mathf.AngleDifference(actor.NpcHeadingForQa, wanted)) < .0001;
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Capture(string name)
        {
            if (!rendered) return;
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var image = GetViewport().GetTexture().GetImage();
            var colors = new HashSet<uint>();
            for (int y=0;y<image.GetHeight();y+=6) for (int x=0;x<image.GetWidth();x+=6) colors.Add(image.GetPixel(x,y).ToRgba32());
            Check(colors.Count > 64 && image.SavePng(Path.Combine(output,name+".png")) == Error.Ok, name+"_actual_rendered_pixels_saved");
        }
        using var listener = new TcpListener(IPAddress.Loopback,0); listener.Start(); var accept=listener.AcceptTcpClientAsync();
        Check(await _connection.ConnectAsync("127.0.0.1", ((IPEndPoint)listener.LocalEndpoint).Port), "loopback_connected"); using var peer=await accept;
        async Task<Packet> Read() { using var stop=new CancellationTokenSource(5000); return await FrameCodec.ReadAsync(peer.GetStream(),stop.Token) ?? throw new Exception("loopback_closed"); }
        var origin=new Vec3(125.556f,0,52.4006f); string session=new('a',32), token=new('b',64);
        var player=new AdventurePlayerSummary { CharacterId=7,CharacterGeneration=1,Revision=9,AppearanceId=1011,Gender="male",Hp=100,MaxHp=100,PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=token };
        var actor=new BusinessActorState { CharacterId=7,Generation=1,Revision=9,GsMap=100,Name="朝向边界测试",Level=1,Adventure=player };
        var movement=new AdventureMovementState { CharacterId=7,CharacterGeneration=1,Session=session,PositionRevision=8,LastSequence=4,Saved=true,Speed=4,GsMap=100,ClientMap=10025,
            PolicyId=AdventureEnvelope.MovementPolicy,PolicyVersion=1,NavigationSha256=AdventureEnvelope.NavigationHash,XQ16=1607L*65536,YQ16=2970L*65536,Position=origin,Destination=origin };
        var yesou=new AdventureVisibleNpc("yesou","野叟","npc_10045",origin with { X=origin.X+.8f },180,true,true);
        var weapons=new AdventureVisibleNpc("weapons","武器店老板","npc_10069",origin with { Z=origin.Z+.8f },180,true,true);
        var guide=new AdventureVisibleNpc(FactionTravelAssets.GuideKey,"门派接引人","npc_10041",new(77.800003f,0,53.099998f),180,true,true);
        var world=new AdventureWorldState { CharacterId=7,CharacterGeneration=1,Sequence=10,Saved=true,Self=player,Movement=movement,Npcs=[yesou,weapons,guide],
            GsMap=100,ClientMap=10025,PolicyId=movement.PolicyId,PolicyVersion=1,NavigationSha256=movement.NavigationSha256,MapName="泉州" };
        var travel=new FactionTravelState { CharacterId=7,Generation=1,PlayerRevision=9,ActorRevision=9,Saved=true,Enabled=false,Phase="disabled",GsMap=100,ClientMap=10025,
            ProfileId=movement.PolicyId,ProfileRevision=1,ProfileSemanticSha256=FactionTravelContract.QuanzhouSemanticSha256,NavigationSha256=movement.NavigationSha256,MovementSession=session,MapEpoch="initial" };
        var tasks = new[] {
            new StarterStoryTaskState(261,"问候","yesou","yesou",false,false,false,true,false,"","",[],[]),
            new StarterStoryTaskState(262,"拜访","yesou","weapons",false,false,false,false,false,"","",[],[]),
            new StarterStoryTaskState(263,"装备","weapons","weapons",false,false,false,false,false,"","",[],[]) };
        var story=new StarterStoryState(7,1,9,1,0,0,64,0,1000,0,0,tasks,[],0,StarterStoryEnvelope.Catalog,"new-original-starter261-263-atomic-v1");
        StarterStoryReply Reply(ushort op,string id,bool accepted=true) => new() { RequestId=id,RequestOpcode=op,Enabled=true,Accepted=accepted,Saved=true,SwitchPolicy="new-explicit-starter261-263-enable-v1",State=story,Code=accepted?"":"denied" };
        string lastHudBinding="";
        void Reset()
        {
            CloseStarterStory(false); CancelNpcApproach(); _pending.Clear(); _pendingAdventureMovement=null; _pendingAdventureWorld=null; _pendingTravel=null;
            _pendingStarterTraining=null; _pendingNoviceHunting=null; _pendingOrdinaryGrowth=null; _pendingOrdinaryStorage=null; _pendingOrdinaryCrafting=null; _pendingOrdinaryCombat=null; _pendingActiveSkill=null; _pendingCombatSkill=null;
            _pathClient=null; _pathFaultedConnection=null; _pathAwaitingWorld=false; _selected=7; _authenticated=true; _inAdventure=true; _leaving=false; _cachedBusinessState=actor;
            _adventureMovement=movement; _adventureWorld=world; _travelState=travel;
            string hudBinding=$"{actor.CharacterId}:{actor.Generation}:{actor.GsMap}:{player.AppearanceId}:{player.Gender}";
            if(lastHudBinding!=hudBinding) { _ui.ShowAdventureWorld(actor); lastHudBinding=hudBinding; }
            else { _ui.UpdateAdventureWorld(actor,movement); _ui.UpdateAdventurePlayer(player); }
            _adventure.Apply(actor,movement,_authenticationGeneration,"initial"); _adventure.ApplyWorld(world);
            if (_adventure.Player is { } fresh && _adventure.Map is { } freshMap)
            {
                fresh.ClearPredictedMotion(); fresh.ConfigureSnapshotMotion(4);
                fresh.UpdateState(freshMap.RenderActorPosition(movement.Position),false,false,true);
                fresh.SetSourceHeading(180);
            }
        }
        Reset(); var deadline=DateTime.UtcNow.AddSeconds(120);
        while (_adventure.Phase=="loading") { if(DateTime.UtcNow>deadline) throw new TimeoutException("native_view_load"); await Frame(); }
        _adventure.ApplyWorld(world); Check(_adventure.ReadyFor(movement,_authenticationGeneration,"initial"),"real_native_view_ready");
        var shown=_adventure.Player!; shown.SetProcess(false);
        Check(shown.NativePresentation && shown.SourceMeshCount>0,"real_native_male_mesh");
        Reset(); float before=shown.NpcHeadingForQa;
        ApproachStarterNpc("yesou"); var stateRequest=await Read(); Check(stateRequest.Opcode==StarterStoryOp.StateRequest && shown.NpcHeadingForQa==before,"nearby_click_state_read_does_not_face_yet");
        HandleStarterStoryPacket(new(StarterStoryOp.Reply,WireJson.Encode(Reply(StarterStoryOp.StateRequest,stateRequest.Json<Versioned>().RequestId))));
        var open=await Read(); Check(open.Opcode==StarterStoryOp.Open && Angle(shown,-Mathf.Pi/2),"new_open_dispatch_faces_immediately_before_open_reply");
        shown._Process(1d/60); Check(Angle(shown,-Mathf.Pi/2),"legacy_idle_does_not_undo_interaction");
        await Capture("male-immediate-npc-facing");
        shown.SetSourceHeading(45); before=shown.NpcHeadingForQa;
        HandleStarterStoryPacket(new(StarterStoryOp.Reply,WireJson.Encode(Reply(StarterStoryOp.StateRequest,stateRequest.Json<Versioned>().RequestId))));
        Check(shown.NpcHeadingForQa==before,"duplicate_state_reply_never_refaces");
        var rejected=Reply(StarterStoryOp.Open,open.Json<Versioned>().RequestId,false);
        HandleStarterStoryPacket(new(StarterStoryOp.Reply,WireJson.Encode(rejected)));
        Check(shown.NpcHeadingForQa==before,"rejected_open_reply_never_refaces_or_undoes_prior_click");
        HandleStarterStoryPacket(new(StarterStoryOp.Reply,WireJson.Encode(rejected))); Check(shown.NpcHeadingForQa==before,"duplicate_open_reply_never_refaces");
        Reset(); ApproachStarterNpc("yesou"); stateRequest=await Read(); CloseStarterStory(false); before=shown.NpcHeadingForQa;
        HandleStarterStoryPacket(new(StarterStoryOp.Reply,WireJson.Encode(Reply(StarterStoryOp.StateRequest,stateRequest.Json<Versioned>().RequestId))));
        await Task.Delay(30); Check(peer.Available==0 && shown.NpcHeadingForQa==before,"cancelled_state_has_no_open_and_no_facing");
        Reset(); _npcApproach=new("weapons",7,1,_adventureEpoch,_connectionGeneration,_authenticationGeneration,session,100,10025,4,weapons.Position);
        ProcessNpcApproach(); stateRequest=await Read(); Check(stateRequest.Opcode==StarterStoryOp.StateRequest,"arrival_requests_fresh_state_only");
        HandleStarterStoryPacket(new(StarterStoryOp.Reply,WireJson.Encode(Reply(StarterStoryOp.StateRequest,stateRequest.Json<Versioned>().RequestId))));
        open=await Read(); Check(open.Opcode==StarterStoryOp.Open && Angle(shown,0),"arrival_open_faces_current_target_once");
        ProcessNpcApproach(); await Task.Delay(30); Check(peer.Available==0,"arrival_does_not_repeat_dispatch");
        foreach (var (name,change) in new (string,Action)[] {
            ("not_implemented",()=>_adventureWorld=world with { Npcs=[yesou with { InteractionImplemented=false },weapons,guide] }),
            ("no_contact",()=>_adventureWorld=world with { Npcs=[yesou with { CanContact=false },weapons,guide] }),
            ("dead_authority",()=>_cachedBusinessState=actor with { Adventure=player with { Hp=0 } }),
            ("dead_world",()=>_adventureWorld=world with { Self=player with { Hp=0 } }),
            ("stale_world_revision",()=>_adventureWorld=world with { Movement=movement with { PositionRevision=7 } }),
            ("wrong_character",()=>_selected=8),("wrong_generation",()=>_cachedBusinessState=actor with { Generation=2 }),
            ("wrong_map",()=>_adventureMovement=movement with { GsMap=204,ClientMap=10007 }),
            ("moving",()=>_adventureMovement=movement with { Moving=true }),("unsaved",()=>_adventureMovement=movement with { Saved=false }),
            ("pending_move",()=>_pendingAdventureMovement=new("move",AdventureMovementOp.Move,_adventureEpoch,7,1,session)),
            ("pending_skill",()=>_pendingActiveSkill=new("skill",ActiveSkillOp.Cast,0,7,1,session,0,0,0,0,0,35)),
            ("wrong_map_epoch",()=>_travelState=travel with { MapEpoch=new('c',64) }),
            ("wrong_authentication",()=>_authenticationGeneration++),
            ("fatal_connection",()=>_pathFaultedConnection=_connection) })
        {
            Reset(); long auth=_authenticationGeneration; before=shown.NpcHeadingForQa; change(); FaceDispatchedNpc("yesou");
            Check(shown.NpcHeadingForQa==before,"guard_"+name); _authenticationGeneration=auth;
        }
        // The server may admit an NPC menu before the old presentation buffer
        // completely drains. A menu mutation is not a new movement intent.
        foreach(bool draining in OS.GetEnvironment("NPC_FACING_RED_GROUP") switch { "idle-horizon"=>Array.Empty<bool>(), "menu-draining"=>new[] { true }, _=>new[] { false,true } })
        foreach(ushort opcode in new[] { StarterStoryOp.Accept,StarterStoryOp.Finish,StarterStoryOp.Equip })
        {
            Reset(); shown.ClearPredictedMotion(); shown.ConfigureSnapshotMotion(4); shown.UpdateState(_adventure.Map!.RenderActorPosition(movement.Position),false,false,true);
            shown.ConfigurePredictedMotion((_,_)=>new(shown.Position+(draining?Vector3.Forward*.001f:Vector3.Zero),Vector3.Forward,draining));
            FaceDispatchedNpc("yesou"); Check(Angle(shown,-Mathf.Pi/2),"mutation_fixture_initial_facing_"+opcode+"_"+draining);
            _pendingStarterStory=new("menu-mutation",opcode,_starterStoryEpoch,7,1,session,movement.PositionRevision,9,"","yesou",Time.GetTicksMsec());
            shown._Process(.01); Check(Angle(shown,-Mathf.Pi/2),"menu_mutation_preserves_facing_"+opcode+"_draining_"+draining);
            before=shown.NpcHeadingForQa; FaceDispatchedNpc("weapons"); Check(shown.NpcHeadingForQa==before,"mutation_still_blocks_new_facing_dispatch_"+opcode+"_"+draining);
            _pendingStarterStory=null; shown._Process(.01); Check(shown.NpcHeadingForQa==before,"mutation_completion_does_not_restore_old_tangent_"+opcode+"_"+draining);
        }
        shown.ClearPredictedMotion(); shown.ConfigureSnapshotMotion(4); shown.UpdateState(_adventure.Map!.RenderActorPosition(movement.Position),false,false,true);
        Reset(); _travelState=travel with { Enabled=true,Phase="ready" }; SendFactionTravel(FactionTravelOp.Open,new FactionTravelOpenRequest { NpcKey=guide.Key,Generation=1,ExpectedPlayerRevision=9,MovementSession=session });
        var travelOpen=await Read(); var delta=_adventure.Map!.RenderActorPosition(guide.Position)-shown.Position;
        Check(travelOpen.Opcode==FactionTravelOp.Open && Angle(shown,Mathf.Atan2(-delta.X,-delta.Z)),"travel_new_open_uses_same_immediate_facing");
        shown.SetSourceHeading(45); before=shown.NpcHeadingForQa; _pendingTravel=_pendingTravel! with { Sent=unchecked(Time.GetTicksMsec()-5000) };
        ProcessFactionTravel(); var retry=await Read(); Check(retry.Json<Versioned>().RequestId==travelOpen.Json<Versioned>().RequestId && shown.NpcHeadingForQa==before,"travel_same_id_retry_does_not_face_again");
        Reset(); FaceDispatchedNpc("yesou"); Check(Angle(shown,-Mathf.Pi/2),"valid_view_dispatch_faces");
        await RunNpcFacingLifeIngress(peer,Check); Reset();
        using (var nav=JsonDocument.Parse("""{"kind":"unity-native-navmesh-v16","vertices":[120,45,140,45,140,65,120,65],"polygons":[{"vertices":[0,1,2,3]}],"portals":[]} """))
        {
            long pathNow=0; var commands=new List<PathWireMessage>(); var pathOwner=new PathMovementClientSession(NavigationMesh.FromJson(nav.RootElement),NavigationSemantics.Describe(nav.RootElement),commands.Add,()=>pathNow,true);
            Check(pathOwner.Begin(movement),"predicted_view_begin"); var negotiate=(PathNegotiate)commands[^1];
            Check(pathOwner.Receive(PathMovementCodec.Encode(new PathNegotiated { Version=1,RequestId=negotiate.RequestId,Binding=negotiate.Binding with { WorldEpoch=Guid.NewGuid().ToString("N") },Enabled=true,SelectedMode=PathMovementLimits.Mode,Code="" })),"predicted_view_negotiated");
            _pathClient=pathOwner; Check(_adventure.AttachPathMovement(pathOwner),"predicted_real_view_attached");
            FaceDispatchedNpc("yesou"); shown._Process(.01);
            Check(Angle(shown,-Mathf.Pi/2) && shown.ResyncMotionOwnersForQa()==1,"predicted_dispatch_faces_without_detaching_owner");
            pathNow=600; pathOwner.Poll(); Check(pathOwner.PredictionFrozen && pathOwner.Phase==PathClientPhase.Active,"idle_clock_really_crosses_prediction_horizon_without_expiring_lease");
            shown.SetSourceHeading(45); FaceDispatchedNpc("yesou"); shown._Process(.01);
            Check(Angle(shown,-Mathf.Pi/2) && shown.NpcFacingHeldForQa,"confirmed_initial_idle_faces_after_prediction_horizon");
            Check(pathOwner.Click(new() { X=origin.X,Z=origin.Z+2 }),"predicted_new_input"); var newIntent=(PathIntent)commands[^1];
            shown._Process(.1); Check(!shown.NpcFacingHeldForQa,"new_path_input_retires_old_interaction_owner");
            _adventure._Process(.1); var camera=shown.GetParent().GetChildren().OfType<Camera3D>().Single();
            Check(camera.Position.X==shown.Position.X && camera.Position.Z==shown.Position.Z,"same_frame_camera_still_follows_rendered_actor");
            before=shown.NpcHeadingForQa; FaceDispatchedNpc("yesou"); Check(shown.NpcHeadingForQa==before,"unacknowledged_new_input_blocks_stale_contact_facing");
            pathNow=1200; pathOwner.Poll(); Check(pathOwner.PredictionFrozen,"unacknowledged_movement_clock_crosses_prediction_horizon");
            FaceDispatchedNpc("yesou"); Check(shown.NpcHeadingForQa==before && !shown.NpcFacingHeldForQa,"frozen_unacknowledged_movement_still_cannot_face");
            var idleCursor=new PathAuthorityCursor { ServerSequence=1,ServerTimeMilliseconds=1200,PositionRevision=movement.PositionRevision,
                XQ16=movement.XQ16,YQ16=movement.YQ16,Position=new() { X=origin.X,Z=origin.Z },PathIndex=0,SegmentDistance=0,SpeedEpoch=1,Speed=4,Moving=false,Saved=true };
            Check(pathOwner.Receive(PathMovementCodec.Encode(new PathRejected { Version=1,RequestId=newIntent.RequestId,Binding=pathOwner.Binding!,InputSequence=newIntent.InputSequence,Cursor=idleCursor,Code="movement_rate_limited" })),"correlated_saved_idle_authority_after_rejected_route");
            await Frame(); shown._Process(.2); pathNow=1800; pathOwner.Poll();
            Check(pathOwner.PredictionFrozen && pathOwner.AuthorityInputSequence==pathOwner.LastInputSequence,"confirmed_terminal_idle_clock_crosses_prediction_horizon");
            var priorIdle=pathOwner.Authority; var heartbeat=commands.OfType<PathHeartbeat>().Last();
            Check(pathOwner.Receive(PathMovementCodec.Encode(new PathHeartbeatAck { Version=1,RequestId=heartbeat.RequestId,Binding=pathOwner.Binding!,ServerSequence=2,LastInputSequence=pathOwner.LastInputSequence,LeaseMilliseconds=5000 })),"real_correlated_heartbeat_ack_fixture");
            Check(pathOwner.PredictionFrozen && ReferenceEquals(pathOwner.Authority,priorIdle) && pathOwner.Authority==idleCursor,"heartbeat_renews_lease_without_fabricating_motion_authority");
            shown.SetSourceHeading(45); var toward=_adventure.Map!.RenderActorPosition(yesou.Position)-shown.Position;
            FaceDispatchedNpc("yesou"); shown._Process(.01);
            Check(Angle(shown,Mathf.Atan2(-toward.X,-toward.Z)) && shown.NpcFacingHeldForQa,"confirmed_terminal_idle_faces_and_holds_after_horizon_and_heartbeat");
            // Main handles incoming replies before its per-frame path Poll.
            // Advance the real fixture clock between State request and reply;
            // do not manually Poll before the actual reply -> Open dispatch.
            CloseStarterStory(false); shown.SetSourceHeading(45);
            ApproachStarterNpc("yesou"); stateRequest=await Read();
            Check(stateRequest.Opcode==StarterStoryOp.StateRequest,"lease_boundary_owns_real_state_read_before_expiry");
            pathNow+=5000; before=shown.NpcHeadingForQa;
            Check(pathOwner.Phase==PathClientPhase.Active,"lease_boundary_cached_phase_is_active_before_incoming_reply");
            Handle(new(StarterStoryOp.Reply,WireJson.Encode(Reply(StarterStoryOp.StateRequest,stateRequest.Json<Versioned>().RequestId))));
            open=await Read(); Check(open.Opcode==StarterStoryOp.Open,"lease_boundary_real_handle_dispatches_new_open");
            Check(shown.NpcHeadingForQa==before,"lease_expired_before_dispatch_does_not_face_without_prior_poll");
            Check(pathOwner.Phase==PathClientPhase.NeedsAuthority,"idle_lease_expiry_still_retires_path");
            before=shown.NpcHeadingForQa; FaceDispatchedNpc("weapons"); Check(shown.NpcHeadingForQa==before,"expired_lease_cannot_acquire_npc_facing");
            pathOwner.Invalidate("qa_resync",PathClientRecovery.FreshAuthority); _adventure.HoldPathAuthorityRecovery(pathOwner); var heldPosition=shown.Position;
            before=shown.NpcHeadingForQa; FaceDispatchedNpc("yesou"); shown._Process(.1);
            Check(shown.Position==heldPosition && shown.NpcHeadingForQa==before && shown.ResyncMotionOwnersForQa()==1,"ordinary_resync_held_pose_rejects_facing");
        }
        _adventure.HoldPathConnectionRecovery(); before=shown.NpcHeadingForQa; FaceDispatchedNpc("weapons");
        shown._Process(.1); Check(shown.NpcHeadingForQa==before,"fatal_held_pose_rejects_new_facing");
        _adventure.Clear(false);
        player=player with { AppearanceId=10212,Gender="female" }; actor=actor with { Adventure=player }; world=world with { Self=player };
        Reset(); deadline=DateTime.UtcNow.AddSeconds(120);
        while (_adventure.Phase=="loading") { if(DateTime.UtcNow>deadline) throw new TimeoutException("female_native_view_load"); await Frame(); }
        _adventure.ApplyWorld(world); shown=_adventure.Player!; shown.SetProcess(false);
        Check(_adventure.ReadyFor(movement,_authenticationGeneration,"initial") && shown.ModelPath==AdventureAvatarAssets.FemaleModel,"female_real_native_view_ready");
        FaceDispatchedNpc("yesou"); Check(Angle(shown,-Mathf.Pi/2),"female_real_view_immediate_facing"); await Capture("female-immediate-npc-facing");
        _adventure.Clear(false);
        if (OS.GetEnvironment("NPC_FACING_SHAOLIN")=="1")
        {
            var shaolin=AdventureMapProfiles.Shaolin; var returnPosition=new Vec3(73.7742996f,0,52.2098999f);
            movement=movement with { GsMap=204,ClientMap=10007,PolicyId=shaolin.Policy,PolicyVersion=shaolin.Version,NavigationSha256=shaolin.NavigationHash,
                Position=returnPosition with { X=returnPosition.X+1 },Destination=returnPosition with { X=returnPosition.X+1 } };
            actor=actor with { GsMap=204 };
            var returnNpc=new AdventureVisibleNpc(FactionTravelAssets.ReturnKey,"净圆","npc_10048",returnPosition,180,true,true);
            var xuanci=new AdventureVisibleNpc(FactionTravelAssets.XuanciKey,"玄慈","npc_10018",new(102.8880005f,0,70.8946991f),180,false,false);
            world=world with { Movement=movement,GsMap=204,ClientMap=10007,PolicyId=shaolin.Policy,PolicyVersion=shaolin.Version,NavigationSha256=shaolin.NavigationHash,Npcs=[returnNpc,xuanci],MapName="少林" };
            travel=travel with { GsMap=204,ClientMap=10007,ProfileId=shaolin.Policy,ProfileRevision=shaolin.Version,NavigationSha256=shaolin.NavigationHash,ProfileSemanticSha256=FactionTravelContract.ShaolinSemanticSha256,Enabled=true,Phase="ready" };
            Reset(); deadline=DateTime.UtcNow.AddSeconds(120);
            while (_adventure.Phase=="loading") { if(DateTime.UtcNow>deadline) throw new TimeoutException("shaolin_native_view_load"); await Frame(); }
            _adventure.ApplyWorld(world); shown=_adventure.Player!; shown.SetProcess(false);
            Check(_adventure.ReadyFor(movement,_authenticationGeneration,"initial"),"shaolin_real_native_view_ready_user_texture_fixture");
            SendFactionTravel(FactionTravelOp.Open,new FactionTravelOpenRequest { NpcKey=returnNpc.Key,Generation=1,ExpectedPlayerRevision=9,MovementSession=session });
            travelOpen=await Read(); Check(travelOpen.Opcode==FactionTravelOp.Open && Angle(shown,Mathf.Pi/2),"shaolin_return_dispatch_immediate_facing");
            before=shown.NpcHeadingForQa; FaceDispatchedNpc(xuanci.Key); Check(shown.NpcHeadingForQa==before,"base_xuanci_disabled_remains_noninteractive");
            await Capture("female-shaolin-return-facing"); _adventure.Clear(false);
        }
        await RunActorNpcFacingCases(Check,Capture);
        _connection.Disconnect(false);
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new { passed=true,checks=labels.Count,labels,rendered,
            scope="Native models and map; injected controller envelopes; real outgoing TCP; no live Host or authoritative quest claims." },new JsonSerializerOptions { WriteIndented=true })+"\n");
        GD.Print("NPC_FACING_PASS checks="+labels.Count+" rendered="+rendered+" liveHost=false");
    }
    private async Task RunActorNpcFacingCases(Action<bool,string> Check, Func<string,Task> Capture)
    {
        bool Angle(ActorView actor,float wanted)=>Math.Abs(Mathf.AngleDifference(actor.NpcHeadingForQa,wanted))<.0001;
        foreach (var (name,path) in new[] { ("male","res://assets/characters/player_unity_1011.gltf"),("female","res://assets/characters/player_unity_10212.gltf") })
        {
            var actor=new ActorView(); AddChild(actor); actor.Initialize(9,name,path,Colors.White,true); actor.SetProcess(false); actor.ConfigureSnapshotMotion(4); actor.UpdateState(Vector3.Zero,false,false,true);
            Check(actor.SourceMeshCount>0,name+"_native_model"); bool owner=true;
            Check(actor.TryFaceNpcInteraction(new(1,99,0),()=>owner) && Angle(actor,-Mathf.Pi/2),name+"_immediate_planar_facing");
            float before=actor.NpcHeadingForQa;
            foreach(var target in new[] { Vector3.Zero,new Vector3(0,99,0),new Vector3(.009f,0,0),new Vector3(float.NaN,0,0),new Vector3(float.PositiveInfinity,0,0) })
                Check(!actor.TryFaceNpcInteraction(target,()=>true) && actor.NpcHeadingForQa==before,name+"_zero_short_or_nonfinite_rejected_"+target);
            Check(actor.TryFaceNpcInteraction(new(.01f,0,0),()=>true),name+"_original_point01_boundary");
            actor.UpdateState(new(.2f,0,0),false,false); Check(actor.TryFaceNpcInteraction(new(0,0,-1),()=>owner),name+"_buffered_arrival_faces");
            actor._Process(.15); Check(Angle(actor,0) && actor.Position.X>0,name+"_old_buffer_moves_without_reclaiming_heading");
            owner=false; actor.UpdateState(new(.4f,0,0),true,false); actor._Process(.1);
            Check(Angle(actor,-Mathf.Pi/2) && actor.CurrentClip=="run",name+"_new_legacy_movement_reclaims_heading_and701run");
            int input=1; bool moving=false; actor.ConfigurePredictedMotion((_,_)=>new(actor.Position,new(0,0,-1),moving));
            Check(actor.TryFaceNpcInteraction(actor.Position+Vector3.Right,()=>input==1),name+"_predicted_idle_faces");
            for(int i=0;i<60;i++)actor._Process(1d/60);
            Check(Angle(actor,-Mathf.Pi/2) && actor.CurrentClip=="idle" && actor.ResyncMotionOwnersForQa()==1,name+"_stale_prediction_tangent_cannot_undo_idle_and701");
            input=2; moving=true; actor._Process(.01); Check(Angle(actor,0)&&actor.CurrentClip=="run",name+"_new_predicted_input_reclaims_heading");
            actor.ConfigurePredictedMotion((_,_)=>new(actor.Position+Vector3.Left*.1f,Vector3.Left,false)); actor._Process(.01);
            Check(Angle(actor,Mathf.Pi/2),name+"_final_movement_frame_still_owns_heading_when_moving_flag_ends");
            actor.ConfigurePredictedMotion((_,_)=>new(actor.Position,Vector3.Forward,false));
            moving=false; actor.Action("attack",.5); before=actor.NpcHeadingForQa;
            Check(!actor.TryFaceNpcInteraction(actor.Position+Vector3.Left,()=>true)&&actor.NpcHeadingForQa==before,name+"_action_lock_rejects_npc");
            actor.FacePoint(actor.Position+Vector3.Right); actor._Process(.25); Check(Angle(actor,-Mathf.Pi/2),name+"_action_direction_not_overwritten_by_idle_prediction");
            actor._Process(.3); actor._Process(.01); Check(Angle(actor,-Mathf.Pi/2),name+"_finished_action_idle_keeps_last_facing"); actor.PlayTrainingClip("idle","npc-facing-qa");
            Check(!actor.TryFaceNpcInteraction(actor.Position+Vector3.Left,()=>true),name+"_training_owner_rejects_npc"); actor.EndTrainingPlayback("npc-facing-qa");
            actor.FacePoint(actor.Position+Vector3.Left); actor.UpdateState(actor.Position,false,true); before=actor.NpcHeadingForQa;
            Check(!actor.TryFaceNpcInteraction(actor.Position+Vector3.Left,()=>true),name+"_dead_rejects_npc"); actor._Process(.1); Check(actor.NpcHeadingForQa==before,name+"_dead_direction_not_overwritten_by_prediction");
            actor.UpdateState(actor.Position,false,false); actor.ClearPredictedMotion(); actor.ConfigureSnapshotMotion(4); actor.UpdateState(Vector3.Zero,false,false,true); actor._Process(.01);
            if(name=="male")
            {
                actor.ConfigurePredictedMotion((_,_)=>new(actor.Position,Vector3.Forward,false));
                var skill=new LuohanSourceAnimation { AutomaticAdvance=false }; actor.AddChild(skill); Check(skill.Initialize(actor,LuohanSourceData.Load()),"real_source_luohan_animation_owner");
                actor.FacePoint(actor.Position+Vector3.Right); actor._Process(.1); before=actor.NpcHeadingForQa;
                Check(!actor.TryFaceNpcInteraction(actor.Position+Vector3.Left,()=>true)&&actor.NpcHeadingForQa==before,"source_skill_direction_lock_rejects_npc"); skill.Stop(); actor._Process(.01);
                Check(Angle(actor,-Mathf.Pi/2),"finished_source_skill_idle_keeps_last_facing");
            }
            RemoveChild(actor); actor.QueueFree();
        }
        await Task.CompletedTask;
    }
}
