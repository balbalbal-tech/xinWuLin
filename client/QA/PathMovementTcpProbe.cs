using Godot;
using NavigationMesh = Jianxia2.Shared.NavigationMesh;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
namespace Jianxia2.Client.QA;

// Explicit QA scene only. No production scene constructs a path session.
public partial class PathMovementTcpProbe:Node
{
    private readonly GameConnection _connection=new();
    private readonly Stopwatch _clock=Stopwatch.StartNew();
    private readonly List<Packet> _replies=[],_held=[];
    private readonly List<object> _frames=[];
    private PathMovementClientSession? _session;
    private AdventureView? _view;
    private BusinessActorState? _actorState;
    private Packet? _accepted,_discardedNegotiated;
    private bool _discardFirstNegotiated=true;
    private double _releaseAt;
    private bool _dropAuthority,_record,_preAckMoved;
    private int _checks,_cameraMismatches,_idleDuringPrediction;
    private Vector3 _initial;
    private string _out="";
    private void Check(bool value,string label){_checks++;if(!value)throw new Exception(label);}
    public override async void _Ready()
    {
        try
        {
            ProcessPriority=200;_out=OS.GetEnvironment("PATH_TCP_OUTPUT");Directory.CreateDirectory(_out);
            AddChild(new MovementTcpPump{Drain=Drain,ProcessPriority=-100});
            Check(await _connection.ConnectAsync("127.0.0.1",int.Parse(OS.GetEnvironment("PATH_TCP_PORT"))),"connected");
            string user="path"+Guid.NewGuid().ToString("N")[..12];
            var auth=(await Request(Op.AuthRegister,new AuthRequest{Username=user,Password=Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24))},Op.AuthResult)).Json<AuthResult>();Check(auth.Success,"registered");
            var catalogue=(await Request(AdventureOp.CreationCatalogRequest,new EmptyRequest(),AdventureOp.CreationCatalog)).Json<AdventureCreationCatalog>();
            var created=(await Request(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="路径"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=catalogue.PolicyId,PolicyVersion=catalogue.PolicyVersion},AdventureOp.CreateResult)).Json<AdventureCreateResult>();Check(created.Accepted,"created");
            var selected=(await Request(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId},Op.Result)).Json<ActionResult>();Check(selected.Success,"selected");
            _actorState=(await Request(BusinessOp.StateRequest,new EmptyRequest(),BusinessOp.State)).Json<BusinessActorState>();
            var world=(await Request(AdventureOp.WorldRequest,new EmptyRequest(),AdventureOp.World)).Json<AdventureWorldState>();
            var initial=(await Request(AdventureMovementOp.StateRequest,new EmptyRequest(),AdventureMovementOp.Reply)).Json<AdventureMovementReply>().State!;
            _view=new();AddChild(_view);_view.Apply(_actorState,initial,1);_view.ApplyWorld(world);
            await Until(()=>_view.IsReady,"adventure_view_ready",120);
            using var document=JsonDocument.Parse(NavigationMesh.DecodePayload(Godot.FileAccess.GetFileAsBytes("res://assets/maps/10025_quanzhou/navigation.json.gz"),true));
            _session=new(NavigationMesh.FromJson(document.RootElement.GetProperty("navigation")),NavigationSemantics.Describe(document.RootElement),
                message=>{_=_connection.SendPathAsync(message);},()=>_clock.ElapsedMilliseconds,true);
            Check(_session.Begin(initial),"begin_reply_loss_case");
            await Until(()=>_session.Phase==PathClientPhase.NeedsAuthority,"lost_first_negotiated_times_out");
            Check(_discardedNegotiated is not null&&_session.Recovery==PathClientRecovery.FreshAuthority,"timeout_does_not_fall_back_to_legacy");
            Check(!_session.Click(new(){X=initial.Position.X+1,Z=initial.Position.Z}),"lost_negotiation_blocks_local_input");
            var resync=(await Request(AdventureOp.WorldRequest,new EmptyRequest(),AdventureOp.World)).Json<AdventureWorldState>();
            var resyncState=(await Request(AdventureMovementOp.StateRequest,new EmptyRequest(),AdventureMovementOp.Reply)).Json<AdventureMovementReply>().State!;
            Check(resync.Movement is {Saved:true,Moving:false}&&resyncState.Saved&&!resyncState.Moving,"fresh_idle_authority_after_lost_negotiation");
            Check(_session.Begin(resyncState),"begin_after_fresh_authority");await Until(()=>_session.Phase==PathClientPhase.Active,"negotiated");
            Check(!_session.Receive(_discardedNegotiated!),"late_first_negotiated_ignored");
            var retiredBinding=((PathNegotiated)PathMovementCodec.DecodeServerUpdate(_discardedNegotiated!)).Binding;
            Check(_session.Binding is {} liveBinding&&liveBinding.WorldEpoch!=retiredBinding.WorldEpoch,"renegotiation_changes_epoch");
            Check(_view.AttachPathMovement(_session),"attach_single_pose_owner");
            _initial=_view.Player!.Position;_releaseAt=_clock.Elapsed.TotalSeconds+.3;_record=true;
            var target=world.Npcs.First(n=>n.Key=="weapons").Position;
            Check(_session.Click(new(){X=target.X,Z=target.Z}),"local_click");
            await Seconds(.6);Check(_preAckMoved,"moved_before_delayed_acceptance");Check(_session.LastServerSequence>0,"accepted_real_route");
            await Seconds(.6);Check(_session.WantsLocomotion,"stable_path_still_running");
            _dropAuthority=true;await Seconds(.7);Check(_session.PredictionFrozen,"authority_gap_freezes");
            var frozen=_view.Player.Position;await Seconds(.25);Check(_view.Player.Position.DistanceTo(frozen)<1e-6,"heartbeat_cannot_move_frozen_actor");
            Check(!_session.Click(new(){X=target.X,Z=target.Z}),"frozen_retarget_blocked");
            _dropAuthority=false;await Until(()=>!_session.PredictionFrozen,"cursor_resumes");await Seconds(.2);
            Check(_session.Stop(),"stop_sent");Check(!_session.WantsLocomotion,"stop_immediate");
            await Until(()=>_session.Authority is{Moving:false},"stop_authority");await Seconds(.4);
            Check(_view.Player.CurrentClip=="idle","source_idle_after_stop");
            Check(_accepted is not null&&!_session.Receive(_accepted),"late_accepted_cannot_restart");
            Check(_cameraMismatches==0,"camera_same_frame");Check(_idleDuringPrediction==0,"run_not_restarted_by_100ms_packets");
            _record=false;_session.Invalidate("probe_disconnect");_view.DetachPathMovement();
            // Explicit client-only fault injection for the engine lifecycle seam.
            // These packets never enter TCP or mutate the real Host/store.
            var fresh=(await Request(AdventureMovementOp.StateRequest,new EmptyRequest(),AdventureMovementOp.Reply)).Json<AdventureMovementReply>().State!;
            // A different fixture is a new owner: retire/rebuild the view rather
            // than bypassing the recovery fence retained for the real session.
            _view.Clear(false);_view.Apply(_actorState,fresh,1);_view.ApplyWorld(world);
            await Until(()=>_view.IsReady,"new_view_for_separate_injected_owner",120);
            var fakeOut=new List<PathWireMessage>();
            var fake=new PathMovementClientSession(NavigationMesh.FromJson(document.RootElement.GetProperty("navigation")),NavigationSemantics.Describe(document.RootElement),fakeOut.Add,()=>_clock.ElapsedMilliseconds,true);
            Check(fake.Begin(fresh),"injected_session_begin");var fakeNegotiate=(PathNegotiate)fakeOut[^1];
            var fakeBinding=fakeNegotiate.Binding with{WorldEpoch=Guid.NewGuid().ToString("N")};
            Check(fake.Receive(PathMovementCodec.Encode(new PathNegotiated{Version=1,RequestId=fakeNegotiate.RequestId,Binding=fakeBinding,Enabled=true,SelectedMode=PathMovementLimits.Mode,Code=""})),"injected_session_ack");
            Check(_view.AttachPathMovement(fake)&&fake.Click(new(){X=target.X,Z=target.Z}),"injected_route_started");await Seconds(.05);
            var resetCursor=new PathAuthorityCursor{ServerSequence=1,ServerTimeMilliseconds=0,PositionRevision=fresh.PositionRevision+1,
                XQ16=initial.XQ16,YQ16=initial.YQ16,Position=new(){X=initial.Position.X,Z=initial.Position.Z},PathIndex=0,SegmentDistance=0,SpeedEpoch=1,Speed=fresh.Speed,Moving=false,Saved=true};
            var reset=new PathReset{Version=1,RequestId=Guid.NewGuid().ToString("N"),Binding=fakeBinding,ServerSequence=1,CancelThroughInputSequence=fake.LastInputSequence,Code="qa_teleport",Cursor=resetCursor};
            Vector3 recoveryHeld=_view.Player!.Position;
            Check(fake.Receive(PathMovementCodec.Encode(reset)),"injected_reset");_view.DetachPathMovement();
            Vector3 relocated=recoveryHeld; // NEW recovery holds the last rendered pose until a new active epoch.
            Check(_view.Player.Position.DistanceTo(relocated)<.001f,"ordinary_reset_holds_pose_before_world");
            var resetCamera=_view.Player.GetParent().GetChildren().OfType<Camera3D>().Single();
            Check(resetCamera.Position.X==relocated.X&&resetCamera.Position.Z==relocated.Z,"held_reset_camera_same_frame");
            _view.Apply(_actorState,fresh,1);Check(_view.Player.Position.DistanceTo(relocated)<.001f,"stale_snapshot_cannot_release_recovery");
            var resetWorld=fresh with{PositionRevision=resetCursor.PositionRevision,Position=initial.Position,XQ16=initial.XQ16,YQ16=initial.YQ16,Moving=false};
            _view.Apply(_actorState,resetWorld,1);
            Check(_view.Player.Position.DistanceTo(recoveryHeld)<.001f,"fresh_world_alone_does_not_release_hold");
            var retiredEpoch=fakeBinding.WorldEpoch;
            void InjectAck(PathMovementClientSession candidate,string epoch)
            {
                var request=(PathNegotiate)fakeOut[^1];
                Check(candidate.Receive(PathMovementCodec.Encode(new PathNegotiated{Version=1,RequestId=request.RequestId,Binding=request.Binding with{WorldEpoch=epoch},Enabled=true,SelectedMode=PathMovementLimits.Mode,Code=""})),"boundary_negotiated_ack");
            }
            Check(fake.Begin(resetWorld),"same_epoch_fixture_begin");InjectAck(fake,retiredEpoch);
            Check(!_view.AttachPathMovement(fake),"same_retired_epoch_cannot_release_hold");fake.Invalidate("qa_epoch_rejected");
            Check(fake.Begin(resetWorld with{PositionRevision=fresh.PositionRevision}),"stale_revision_fixture_begin");InjectAck(fake,Guid.NewGuid().ToString("N"));
            Check(!_view.AttachPathMovement(fake),"stale_saved_revision_cannot_release_hold");fake.Invalidate("qa_revision_rejected");
            var foreign=new PathMovementClientSession(NavigationMesh.FromJson(document.RootElement.GetProperty("navigation")),NavigationSemantics.Describe(document.RootElement),fakeOut.Add,()=>_clock.ElapsedMilliseconds,true);
            Check(foreign.Begin(resetWorld),"foreign_owner_fixture_begin");InjectAck(foreign,Guid.NewGuid().ToString("N"));
            Check(!_view.AttachPathMovement(foreign),"foreign_session_cannot_release_hold");
            Check(_view.Player.Position.DistanceTo(recoveryHeld)<.001f&&_view.Player.ResyncMotionOwnersForQa()==1,"rejected_owners_keep_single_pose");
            Check(fake.Begin(resetWorld),"injected_rebind");fakeNegotiate=(PathNegotiate)fakeOut[^1];fakeBinding=fakeNegotiate.Binding with{WorldEpoch=Guid.NewGuid().ToString("N")};
            Check(fake.Receive(PathMovementCodec.Encode(new PathNegotiated{Version=1,RequestId=fakeNegotiate.RequestId,Binding=fakeBinding,Enabled=true,SelectedMode=PathMovementLimits.Mode,Code=""})),"injected_rebind_ack");
            Check(_view.AttachPathMovement(fake)&&fake.Click(new(){X=target.X,Z=target.Z}),"active_before_view_exit");
            // Explicit server handoff may resume the saved legacy owner. This is
            // labeled client-only protocol injection, not the actual Main test.
            var handoff=reset with{RequestId=Guid.NewGuid().ToString("N"),Binding=fakeBinding,Code="path_legacy_handoff",CancelThroughInputSequence=fake.LastInputSequence};
            Check(fake.Receive(PathMovementCodec.Encode(handoff))&&fake.Recovery==PathClientRecovery.Legacy,"explicit_saved_legacy_handoff_received");
            Check(_view.ReleasePathAuthorityToLegacy(fake),"explicit_legacy_handoff_releases");
            Check(_view.Player.ResyncMotionOwnersForQa()==1,"legacy_handoff_one_owner");
            Check(fake.Begin(resetWorld),"after_handoff_begin");fakeNegotiate=(PathNegotiate)fakeOut[^1];fakeBinding=fakeNegotiate.Binding with{WorldEpoch=Guid.NewGuid().ToString("N")};
            InjectAck(fake,fakeBinding.WorldEpoch);Check(_view.AttachPathMovement(fake),"after_handoff_attach");
            _view.Clear(false);Check(fake.Phase==PathClientPhase.NeedsAuthority&&!fake.WantsLocomotion&&_view.Player is null,"view_exit_retires_owner");
            // Rebuild a real rendered actor owner for the connection-fault seam.
            _view.Apply(_actorState,resetWorld,1);_view.ApplyWorld(world);
            await Until(()=>_view.IsReady,"view_recreated_after_exit",120);
            long firstClock=0;
            var firstTimeout=new PathMovementClientSession(NavigationMesh.FromJson(document.RootElement.GetProperty("navigation")),NavigationSemantics.Describe(document.RootElement),fakeOut.Add,()=>firstClock,true);
            Check(firstTimeout.Begin(resetWorld),"never_attached_negotiation_begin");firstClock=2001;firstTimeout.Poll();
            _view.HoldPathAuthorityRecovery(firstTimeout);var firstHeld=_view.Player!.Position;
            _view.Apply(_actorState,resetWorld with{Position=fresh.Position,Moving=true},1);await Seconds(.05);
            Check(_view.Player.Position.DistanceTo(firstHeld)<1e-6,"never_attached_timeout_holds_legacy_snapshot");
            _view.Apply(_actorState,resetWorld,1);Check(firstTimeout.Begin(resetWorld),"never_attached_retry_begin");InjectAck(firstTimeout,Guid.NewGuid().ToString("N"));
            Check(_view.AttachPathMovement(firstTimeout),"first_valid_epoch_releases_initial_timeout");
            _view.Clear(false);_view.Apply(_actorState,resetWorld,1);_view.ApplyWorld(world);await Until(()=>_view.IsReady,"view_after_initial_timeout_ready",120);
            Check(fake.Begin(resetWorld),"fatal_fixture_begin");fakeNegotiate=(PathNegotiate)fakeOut[^1];fakeBinding=fakeNegotiate.Binding with{WorldEpoch=Guid.NewGuid().ToString("N")};
            Check(fake.Receive(PathMovementCodec.Encode(new PathNegotiated{Version=1,RequestId=fakeNegotiate.RequestId,Binding=fakeBinding,Enabled=true,SelectedMode=PathMovementLimits.Mode,Code=""})),"fatal_fixture_ack");
            Check(_view.AttachPathMovement(fake)&&fake.Click(new(){X=target.X,Z=target.Z}),"fatal_fixture_predicting");await Seconds(.05);
            // Actual BusinessMain lifecycle methods, client-only fault injection:
            // throwing away the character session must retain a connection fence.
            var controller=new BusinessMain();
            var fields=BindingFlags.Instance|BindingFlags.NonPublic;
            var clientField=typeof(BusinessMain).GetField("_pathClient",fields)!;
            var viewField=typeof(BusinessMain).GetField("_adventure",fields)!;
            var connectionField=typeof(BusinessMain).GetField("_connection",fields)!;
            ((GameConnection)connectionField.GetValue(controller)!).Dispose();
            connectionField.SetValue(controller,_connection);
            Check(_connection.Connected,"fatal_fence_uses_actual_live_socket");
            clientField.SetValue(controller,fake);viewField.SetValue(controller,_view);
            controller.PathMovementEnabledForQa=true;
            typeof(BusinessMain).GetField("_authenticated",fields)!.SetValue(controller,true);
            typeof(BusinessMain).GetField("_inAdventure",fields)!.SetValue(controller,true);
            var fatalPacket=PathMovementCodec.Encode(new PathReset{Version=1,RequestId=Guid.NewGuid().ToString("N"),Binding=fakeBinding,ServerSequence=1,CancelThroughInputSequence=fake.LastInputSequence,Code="path_authority_unpublished",Cursor=null});
            int commandsBeforeFatal=fakeOut.Count;
            Check((bool)typeof(BusinessMain).GetMethod("HandlePathMovement",fields)!.Invoke(controller,[fatalPacket])!,"fatal_handled_by_real_controller");
            Check((bool)typeof(BusinessMain).GetProperty("PathConnectionFaulted",fields)!.GetValue(controller)!,"fatal_latched_immediately_in_packet_handler");
            var fatalPose=_view.Player!.Position;
            _view.Apply(_actorState,fresh,1);await Seconds(.1);
            Check(_view.Player.Position.DistanceTo(fatalPose)<1e-6&&!fake.WantsLocomotion&&fakeOut.Count==commandsBeforeFatal,"fatal_holds_pose_and_stops_resend");
            typeof(BusinessMain).GetMethod("RetirePathMovement",fields)!.Invoke(controller,null);
            Check((bool)typeof(BusinessMain).GetProperty("PathConnectionFaulted",fields)!.GetValue(controller)!,"fatal_survives_character_retirement");
            Check((bool)typeof(BusinessMain).GetProperty("PathOwnsInput",fields)!.GetValue(controller)!&&clientField.GetValue(controller) is null,"retired_fatal_still_blocks_legacy_input");
            var retiredConnection=(GameConnection)connectionField.GetValue(controller)!;
            // Same socket, changed UI/auth/generation counters: none are a
            // physical connection boundary and none can release the barrier.
            typeof(BusinessMain).GetField("_authenticated",fields)!.SetValue(controller,false);
            typeof(BusinessMain).GetField("_authenticationGeneration",fields)!.SetValue(controller,10L);
            typeof(BusinessMain).GetField("_connectionGeneration",fields)!.SetValue(controller,10L);
            typeof(BusinessMain).GetMethod("RetirePathMovement",fields)!.Invoke(controller,null);
            typeof(BusinessMain).GetField("_authenticated",fields)!.SetValue(controller,true);
            typeof(BusinessMain).GetField("_selected",fields)!.SetValue(controller,created.CharacterId);
            typeof(BusinessMain).GetField("_cachedBusinessState",fields)!.SetValue(controller,_actorState);
            typeof(BusinessMain).GetField("_adventureMovement",fields)!.SetValue(controller,resetWorld);
            typeof(BusinessMain).GetField("_inAdventure",fields)!.SetValue(controller,true);
            Check(ReferenceEquals(retiredConnection,connectionField.GetValue(controller))&&(bool)typeof(BusinessMain).GetProperty("PathConnectionFaulted",fields)!.GetValue(controller)!,"same_socket_auth_reset_cannot_unlock");
            Check(!(bool)typeof(BusinessMain).GetMethod("CanSendAdventureMovement",fields)!.Invoke(controller,[AdventureMovementOp.Move])!,"fatal_cannot_send_legacy_move");
            _view.Clear(false);_view.Apply(_actorState,resetWorld,1);_view.ApplyWorld(world);
            await Until(()=>_view.IsReady,"fatal_new_view_ready",120);
            typeof(BusinessMain).GetField("_pathRecoveryShown",fields)!.SetValue(controller,true);
            typeof(BusinessMain).GetMethod("ProcessPathMovement",fields)!.Invoke(controller,null);
            var newViewHeld=_view.Player!.Position;
            _view.Apply(_actorState,resetWorld with{Position=fresh.Position,Moving=true},1);await Seconds(.1);
            Check(_view.Player.Position.DistanceTo(newViewHeld)<1e-6&&_view.Player.CurrentClip=="idle","same_connection_new_view_freezes_snapshot_motion");
            using(var recoveredConnection=new GameConnection())
            {
                Check(await recoveredConnection.ConnectAsync("127.0.0.1",int.Parse(OS.GetEnvironment("PATH_TCP_PORT"))),"physical_recovery_connection_opened");
                connectionField.SetValue(controller,recoveredConnection);
                Check(!(bool)typeof(BusinessMain).GetProperty("PathConnectionFaulted",fields)!.GetValue(controller)!,"new_connection_is_fresh_recovery_boundary");
                Check((bool)typeof(BusinessMain).GetMethod("CanSendAdventureMovement",fields)!.Invoke(controller,[AdventureMovementOp.Move])!,"legacy_gate_other_preconditions_were_valid");
            }
            retiredConnection.Dispose();controller.Free();
            _connection.Dispose();
            File.WriteAllText(Path.Combine(_out,"result.json"),JsonSerializer.Serialize(new{passed=true,checks=_checks,preAcknowledgementMovement=_preAckMoved,cameraMismatches=_cameraMismatches,idleDuringPrediction=_idleDuringPrediction,
                scope="headless Godot AdventureView/ActorView/camera + real GameConnection/Host TCP, plus labeled client-only reset/stale-world/view-exit and BusinessMain connection-fence fault injection over real connection identities; no rendered visual or all-gameplay acceptance",frames=_frames},new JsonSerializerOptions{WriteIndented=true}));
            GD.Print("PATH_TCP_PASS checks="+_checks);GetTree().Quit();
        }
        catch(Exception error)
        {GD.PushError(error.ToString());if(_out.Length>0)File.WriteAllText(Path.Combine(_out,"failure.txt"),error.ToString());_connection.Dispose();GetTree().Quit(1);}
    }
    private void Drain()
    {
        if(_clock.Elapsed.TotalSeconds>=_releaseAt&&_held.Count>0){foreach(var packet in _held)_session?.Receive(packet);_held.Clear();}
        while(_connection.Incoming.TryDequeue(out var packet))
        {
            if(packet.Opcode is >=PathMovementOp.Negotiate and <=PathMovementOp.HeartbeatAck)
            {
                if(packet.Opcode==PathMovementOp.Negotiated&&_discardFirstNegotiated)
                {_discardFirstNegotiated=false;_discardedNegotiated=packet;continue;}
                if(packet.Opcode==PathMovementOp.Accepted)_accepted=packet;
                bool authority=packet.Opcode is PathMovementOp.Accepted or PathMovementOp.Correction;
                if(authority&&_dropAuthority)continue;
                if(authority&&_clock.Elapsed.TotalSeconds<_releaseAt){_held.Add(packet);continue;}
                _session?.Receive(packet);continue;
            }
            _replies.Add(packet);
            if(packet.Opcode is AdventureMovementOp.Reply or AdventureMovementOp.Changed&&_view is not null&&_actorState is not null)
            {var reply=packet.Json<AdventureMovementReply>();if(reply.State is {} state){_view.Apply(_actorState,state,1);}}
        }
        _session?.Poll();
    }
    public override void _Process(double delta)
    {
        if(!_record||_session is null||_view?.Player is not {} actor)return;
        var camera=actor.GetParent().GetChildren().OfType<Camera3D>().Single();
        if(camera.Position.X!=actor.Position.X||camera.Position.Z!=actor.Position.Z)_cameraMismatches++;
        if(_session.LastServerSequence==0&&actor.Position.DistanceTo(_initial)>.001)_preAckMoved=true;
        if(_session.WantsLocomotion&&_session.LastServerSequence>0&&actor.CurrentClip=="idle")_idleDuringPrediction++;
        _frames.Add(new{time=_clock.Elapsed.TotalSeconds,delta,x=actor.Position.X,z=actor.Position.Z,clip=actor.CurrentClip,serverSequence=_session.LastServerSequence,
            frozen=_session.PredictionFrozen,moving=_session.WantsLocomotion,policy=_session.CorrectionPolicy,cameraX=camera.Position.X,cameraZ=camera.Position.Z});
    }
    private async Task Until(Func<bool> condition,string label,double seconds=20)
    {double end=_clock.Elapsed.TotalSeconds+seconds;while(!condition()&&_clock.Elapsed.TotalSeconds<end)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Check(condition(),label);}
    private async Task Seconds(double seconds)
    {double end=_clock.Elapsed.TotalSeconds+seconds;while(_clock.Elapsed.TotalSeconds<end)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task<Packet> Request<T>(ushort opcode,T value,ushort response)where T:Versioned
    {
        string id=Guid.NewGuid().ToString("N");await _connection.SendAsync(opcode,value with{RequestId=id});Packet? found=null;
        await Until(()=>{found=_replies.Find(p=>p.Opcode==response&&p.Json<Versioned>().RequestId==id);return found is not null;},"response_"+opcode);
        _replies.Remove(found!);return found!;
    }
}
