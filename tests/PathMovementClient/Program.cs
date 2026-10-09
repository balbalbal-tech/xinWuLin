using System.Numerics;
using System.Reflection;
using System.Text.Json;
using Jianxia2.MovementPrototype;
using Jianxia2.Client.World;
using Jianxia2.Shared;
int checks=0;void Check(bool value,string label){checks++;if(!value)throw new Exception(label);}
void Near(double a,double b,string label)=>Check(Math.Abs(a-b)<3e-6,label+": "+a+" != "+b);
UnityEngine.Vector3 U(Vector3 value)=>new(value.X,value.Y,value.Z);
var timeField=typeof(SmoothMoveComponent).GetField("m_adjustTime",BindingFlags.Instance|BindingFlags.NonPublic)!;
var scaleField=typeof(SmoothMoveComponent).GetField("m_scaleValue",BindingFlags.Instance|BindingFlags.NonPublic)!;
var branchCounts=new Dictionary<string,int>();
void AgainstSource(Vector3 self,Vector3 server,Vector3[] points,int index,float speed,int offset=0)
{
 var source=new SmoothMoveComponent(new Unit(U(self),speed));uint cursor=(uint)(index+offset);
 source.SyncMove4Net(U(server),default,points.Select(U).ToList(),(uint)offset,ref cursor);
 var port=SourcePathCorrection.Evaluate(self,server,points,index,speed);
 Check(port.PathIndex==cursor-offset,"source_path_index");
 Near(port.Seconds,(float)timeField.GetValue(source)!,"source_adjust_seconds");Near(port.Scale,(float)scaleField.GetValue(source)!,"source_scale");
 branchCounts[port.Branch]=branchCounts.GetValueOrDefault(port.Branch)+1;
}
Vector3[] rightAngle=[new(1,0,0),new(1,0,1)];
foreach(var self in new[]{new Vector3(0,0,0),new(1,0,0),new(1,0,.5f),new(1,0,-.5f),new(1.2f,0,.2f)})
 foreach(var server in new[]{new Vector3(0,0,0),new(.91f,0,0),new(1,0,0)})AgainstSource(self,server,rightAngle,0,4,7);
AgainstSource(new(2,0,0),new(0,0,0),[new(1,0,0)],0,4);
AgainstSource(new(0,0,0),new(1,0,0),[new(1,0,0),new(1.05f,0,0)],0,4);
var random=new Random(2832600);
for(int iteration=0;iteration<3000;iteration++)
{
 Vector3 Random()=>new((float)(random.NextDouble()*4-2),0,(float)(random.NextDouble()*4-2));
 var points=Enumerable.Range(0,random.Next(1,8)).Select(_=>Random()).ToArray();
 AgainstSource(Random(),Random(),points,random.Next(points.Length),.1f+(float)random.NextDouble()*20,iteration%17);
}
Check(new[]{"last_segment","same_side","advance_corner","retain_corner"}.All(branchCounts.ContainsKey),"all_four_source_branches");
var corner=SourcePathCorrection.Evaluate(new(1,0,.5f),new(.95f,0,0),rightAngle,0,4);
Check(corner.PathIndex==1&&corner.Branch=="advance_corner","corner_index_advances");
var sourceLast=SourcePathCorrection.Evaluate(new(2,0,0),new(0,0,0),[new(1,0,0)],0,4);
Near(sourceLast.Seconds,.3,"last_segment_min_time");
// Frame ownership, cap, dense path time consumption, last-segment direction.
var stepper=new SourcePathStepper(Vector3.Zero,4);stepper.Start([new(.1f,0,0),new(.1f,0,.1f),new(1,0,.1f)]);
stepper.Step(.1,1);Near(stepper.Position.X,.3,"dense_path_budget");Near(stepper.Position.Z,.1,"no_corner_chord");
Check(stepper.Direction==Vector3.UnitX,"heading_uses_last_segment");
Vector3 once=stepper.Position;stepper.Step(.1,1);Check(stepper.Position==once,"same_frame_only_once");
stepper.Start([new(20,0,.1f)]);stepper.Step(.5,2);Near(stepper.Position.X,.8,"hero_125ms_cap");
stepper.StopFromServer(new(2,0,.1f));stepper.Step(.3,3);Check(!stepper.CorrectingStop,"stop_converges_300ms");
// Isolated client path: source ordering and owned route copy, no store exists here.
using var doc=JsonDocument.Parse("""{"kind":"unity-native-navmesh-v16","vertices":[120,45,140,45,140,65,120,65],"polygons":[{"vertices":[0,1,2,3]}],"portals":[]} """);
var mesh=NavigationMesh.FromJson(doc.RootElement);
var binding=new PathBinding{CharacterId=1,Generation=1,Session=new('a',32),WorldEpoch="",GsMap=100,ClientMap=10025,Coordinates=PathMovementLimits.Coordinates,NavigationSemantics=NavigationSemantics.Describe(doc.RootElement)};
var negotiate=new PathNegotiate{Version=1,RequestId=new('b',32),Binding=binding,RequestedMode=PathMovementLimits.Mode};
var fence=new PathMovementSessionFence(negotiate);
var origin=new PathPoint{X=125.55599975585938,Z=52.40060043334961};
var adapter=new PredictedPathAdapter(mesh,fence,new((float)origin.X,0,(float)origin.Z),4);
var target=origin with{X=origin.X+4};
Check(!adapter.Click(target,_=>throw new Exception("disabled sent")),"default_not_negotiated");
Check(fence.ApplyNegotiation(new PathNegotiated{Version=1,RequestId=negotiate.RequestId,Binding=binding with{WorldEpoch=new('c',32)},Enabled=true,SelectedMode=PathMovementLimits.Mode,Code=""}),"negotiated");
PathIntent? intent=null;Check(adapter.Click(target,i=>{Check(adapter.Motion.HasPath,"starts_before_send");intent=i;}),"click");
adapter.Step(1/60d,1);Check(adapter.Motion.Position.X>origin.X,"local_moves_before_ack");
PathAuthorityCursor cursor=new(){ServerSequence=1,ServerTimeMilliseconds=100,PositionRevision=1,XQ16=1607L*65536,YQ16=2970L*65536,Position=origin,PathIndex=0,SegmentDistance=0,SpeedEpoch=1,Speed=4,Moving=true,Saved=true};
var accepted=new PathAccepted{Version=1,RequestId=intent!.RequestId,Binding=fence.Binding!,InputSequence=1,RouteId=new('d',32),RouteGeneration=1,Origin=origin,Points=[intent.Destination],Destination=intent.Destination,Cursor=cursor};
Check(adapter.Apply(accepted),"accept");Check(adapter.LastCorrectionPolicy=="source_vector_last_segment","vector_not_polyline_correction");
var lateAccepted=accepted with{Points=accepted.Points.ToArray()};
accepted.Points[0]=origin;Check(fence.AuthorityRoute!.Points[0]!=origin,"incoming_array_copied");
var before=adapter.Motion.Position;adapter.Step(.1,1);Check(adapter.Motion.Position==before,"authority_does_not_mint_frame");
PathStop? stop=null;Check(adapter.Stop(s=>{stop=s;Check(!adapter.Motion.HasPath,"stop_before_send");}),"stop");
Check(!adapter.Apply(lateAccepted),"late_accept_no_restart");
adapter.Invalidate();Check(!adapter.Click(target,_=>{}),"invalidated_cannot_click");
// Main-thread session lifecycle with fake monotonic clock and real codec.
long now=0;var sent=new List<PathWireMessage>();
var seed=new AdventureMovementState{CharacterId=1,CharacterGeneration=1,Session=binding.Session,GsMap=100,ClientMap=10025,
 Position=new((float)origin.X,0,(float)origin.Z),XQ16=cursor.XQ16,YQ16=cursor.YQ16,PositionRevision=1,Speed=4,Saved=true};
var disabled=new PathMovementClientSession(mesh,binding.NavigationSemantics,sent.Add,()=>now);
Check(!disabled.Begin(seed)&&sent.Count==0,"session_default_off");
var session=new PathMovementClientSession(mesh,binding.NavigationSemantics,sent.Add,()=>now,true);
Check(session.Begin(seed),"session_begin");var negotiate2=(PathNegotiate)sent[^1];
PathNegotiated ack2=new(){Version=1,RequestId=negotiate2.RequestId,Binding=negotiate2.Binding with{WorldEpoch=new('e',32)},Enabled=true,SelectedMode=PathMovementLimits.Mode,Code=""};
Check(session.Receive(PathMovementCodec.Encode(ack2)),"session_negotiated");
Check(session.Click(target),"session_click");var intent2=(PathIntent)sent[^1];
session.Step(.1,10);Check(session.Position.X>origin.X,"session_predicts");
var accepted2=accepted with{RequestId=intent2.RequestId,Binding=ack2.Binding,Points=[intent2.Destination],Destination=intent2.Destination};
now=100;Check(session.Receive(PathMovementCodec.Encode(accepted2)),"session_accept");
now=600;var frozen=session.Position;session.Step(.1,11);Check(session.PredictionFrozen&&session.Position==frozen,"500ms_authority_gap_freezes");
Check(!session.Click(target),"retarget_does_not_extend_stale_prediction");
now=1000;session.Poll();var heartbeat=(PathHeartbeat)sent[^1];
var heartbeatAck=new PathHeartbeatAck{Version=1,RequestId=heartbeat.RequestId,Binding=ack2.Binding,ServerSequence=2,LastInputSequence=1,LeaseMilliseconds=5000};
Check(!session.Receive(PathMovementCodec.Encode(heartbeatAck with{RequestId=new('f',32)})),"unsolicited_heartbeat_rejected");
Check(session.Receive(PathMovementCodec.Encode(heartbeatAck)),"heartbeat_liveness");
session.Step(.1,12);Check(session.Position==frozen&&session.PredictionFrozen,"heartbeat_does_not_grant_travel");
Check(!session.Receive(PathMovementCodec.Encode(heartbeatAck)),"duplicate_heartbeat_rejected");
var correction2=new PathCorrection{Version=1,RequestId=accepted2.RequestId,Binding=ack2.Binding,InputSequence=1,RouteId=accepted2.RouteId,RouteGeneration=1,Cursor=cursor with{ServerSequence=3,ServerTimeMilliseconds=1100}};
now=1100;Check(session.Receive(PathMovementCodec.Encode(correction2)),"fresh_cursor_resumes");session.Step(.1,13);Check(!session.PredictionFrozen&&session.Position!=frozen,"fresh_cursor_moves");
var reset=new PathReset{Version=1,RequestId=new('f',32),Binding=ack2.Binding,ServerSequence=4,CancelThroughInputSequence=1,Code="teleport",Cursor=cursor with{ServerSequence=4,ServerTimeMilliseconds=1200,Moving=false}};
Check(session.Receive(PathMovementCodec.Encode(reset)),"reset_received");Check(session.Phase==PathClientPhase.NeedsAuthority&&!session.WantsLocomotion,"reset_retires_presentation");
Check(session.Position==new Vector3((float)origin.X,0,(float)origin.Z),"reset_authority_position");
Check(!session.Receive(PathMovementCodec.Encode(correction2 with{Cursor=correction2.Cursor with{ServerSequence=5}})),"late_old_epoch_ignored");
Check(session.Begin(seed),"fresh_world_can_renegotiate");var nextNegotiation=(PathNegotiate)sent[^1];
Check(session.Receive(PathMovementCodec.Encode(ack2 with{RequestId=nextNegotiation.RequestId,Binding=nextNegotiation.Binding with{WorldEpoch=new('a',32)}})),"new_epoch_active");
Check(!session.Receive(PathMovementCodec.Encode(reset with{ServerSequence=20,Cursor=reset.Cursor! with{ServerSequence=20}})),"old_reset_cannot_kill_new_epoch");
now+=5000;session.Poll();Check(session.Phase==PathClientPhase.NeedsAuthority,"lease_expiry");
Check(session.Begin(seed),"timeout_probe_begin");now+=2000;session.Poll();Check(session.Phase==PathClientPhase.NeedsAuthority,"negotiation_timeout");
// Successful negotiation + first Intent loses every server reply: this must
// retain a resync barrier even though LastServerSequence is still zero.
var lost=new PathMovementClientSession(mesh,binding.NavigationSemantics,sent.Add,()=>now,true);
Check(lost.Begin(seed),"lost_reply_begin");var lostNegotiate=(PathNegotiate)sent[^1];
Check(lost.Receive(PathMovementCodec.Encode(ack2 with{RequestId=lostNegotiate.RequestId,Binding=lostNegotiate.Binding with{WorldEpoch=new('c',32)}})),"lost_reply_negotiated");
Check(lost.Click(target),"lost_first_intent");now+=5000;lost.Poll();
Check(lost.LastServerSequence==0&&lost.Binding is null&&lost.NegotiatedOnce,"zero_seq_active_history");
Check(lost.Recovery==PathClientRecovery.FreshAuthority,"zero_seq_must_not_fall_back_to_legacy");
var unsupported=new PathMovementClientSession(mesh,binding.NavigationSemantics,sent.Add,()=>now,true);
Check(unsupported.Begin(seed),"unsupported_begin");now+=2000;unsupported.Poll();
Check(!unsupported.NegotiatedOnce&&unsupported.Recovery==PathClientRecovery.FreshAuthority,"initial_timeout_preserves_possible_server_capability");
var rejectedFeature=new PathMovementClientSession(mesh,binding.NavigationSemantics,sent.Add,()=>now,true);
Check(rejectedFeature.Begin(seed),"old_server_begin");var oldServerNegotiate=(PathNegotiate)sent[^1];
Check(!rejectedFeature.ReceiveFailure(new(){RequestId=lostNegotiate.RequestId,RequestOpcode=PathMovementOp.Negotiate,Error="operation_unavailable_in_business_profile"}),"old_negotiation_failure_ignored");
Check(rejectedFeature.ReceiveFailure(new(){RequestId=oldServerNegotiate.RequestId,RequestOpcode=PathMovementOp.Negotiate,Error="operation_unavailable_in_business_profile"}),"correlated_explicit_old_server_decline");
Check(rejectedFeature.Recovery==PathClientRecovery.Legacy,"explicit_decline_allows_legacy");
// Durable publication failures cannot be unlocked by another old World read.
var fatal=new PathMovementClientSession(mesh,binding.NavigationSemantics,sent.Add,()=>now,true);
Check(fatal.Begin(seed),"fatal_begin");var fatalNegotiate=(PathNegotiate)sent[^1];var fatalBinding=fatalNegotiate.Binding with{WorldEpoch=new('b',32)};
Check(fatal.Receive(PathMovementCodec.Encode(ack2 with{RequestId=fatalNegotiate.RequestId,Binding=fatalBinding})),"fatal_ack");
Check(fatal.Receive(PathMovementCodec.Encode(new PathReset{Version=1,RequestId=new('f',32),Binding=fatalBinding,ServerSequence=1,CancelThroughInputSequence=0,Code="path_authority_unpublished",Cursor=null})),"fatal_barrier");
Check(fatal.Recovery==PathClientRecovery.ConnectionRequired&&!fatal.Begin(seed),"fatal_old_world_cannot_unlock");
fatal.Invalidate("view_retired");Check(fatal.Recovery==PathClientRecovery.ConnectionRequired&&!fatal.Begin(seed),"fatal_survives_view_invalidation");
// A generic command-failure fatal barrier also discards a previously known cursor.
var fatalCommand=new PathMovementClientSession(mesh,binding.NavigationSemantics,sent.Add,()=>now,true);
Check(fatalCommand.Begin(seed),"fatal_command_begin");var fatalCommandNegotiate=(PathNegotiate)sent[^1];
var fatalCommandBinding=fatalCommandNegotiate.Binding with{WorldEpoch=new('d',32)};
Check(fatalCommand.Receive(PathMovementCodec.Encode(ack2 with{RequestId=fatalCommandNegotiate.RequestId,Binding=fatalCommandBinding})),"fatal_command_ack");
Check(fatalCommand.Click(target),"fatal_command_first_intent");var fatalFirst=(PathIntent)sent[^1];
Check(fatalCommand.Receive(PathMovementCodec.Encode(accepted2 with{RequestId=fatalFirst.RequestId,Binding=fatalCommandBinding})),"fatal_command_has_cursor");
Check(fatalCommand.Authority is not null&&fatalCommand.Click(target),"fatal_command_second_intent");var fatalSecond=(PathIntent)sent[^1];
Check(fatalCommand.ReceiveFailure(new(){RequestId=fatalSecond.RequestId,RequestOpcode=PathMovementOp.Intent,Error="path_authority_unpublished"}),"fatal_command_failure");
Check(fatalCommand.Authority is null&&fatalCommand.ResetCursor is null&&fatalCommand.Recovery==PathClientRecovery.ConnectionRequired,"fatal_command_discards_old_authority");
// Real loopback GameConnection checks exact codec bytes and explicit FIFO.
using(var listener=new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback,0))
using(var connection=new Jianxia2.Client.Networking.GameConnection())
{
 listener.Start();int port=((System.Net.IPEndPoint)listener.LocalEndpoint).Port;
 var accepting=listener.AcceptTcpClientAsync();Check(await connection.ConnectAsync("127.0.0.1",port),"transport_connect");
 using var peer=await accepting;using var stream=peer.GetStream();var writes=new List<Task>();
 for(int number=1;number<=32;number++)
 {
  writes.Add(connection.SendPathAsync(intent2 with{InputSequence=number}));
  writes.Add(connection.SendPathAsync(new PathHeartbeat{Version=1,RequestId=Guid.NewGuid().ToString("N"),Binding=ack2.Binding,LastAcknowledgedServerSequence=0,LastInputSequence=number}));
 }
 await Task.WhenAll(writes);
 for(int number=1;number<=32;number++)
 {
  var first=PathMovementCodec.DecodeClientCommand((await FrameCodec.ReadAsync(stream))!);
  var second=PathMovementCodec.DecodeClientCommand((await FrameCodec.ReadAsync(stream))!);
  Check(first is PathIntent{InputSequence:var input}&&input==number,"fifo_intent");
  Check(second is PathHeartbeat{LastInputSequence:var inputAck}&&inputAck==number,"fifo_heartbeat_after_intent");
 }
 connection.Disconnect(false);Check(!connection.Connected,"transport_disconnect");
}
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,branchCounts,sourcePin="28a9d045635b830e32b03ef55364de13c1c4f6d8",scope="syntax-normalized original vector oracle, client prediction/lifecycle and GameConnection loopback FIFO; no Host or Godot claim"},new JsonSerializerOptions{WriteIndented=true}));
