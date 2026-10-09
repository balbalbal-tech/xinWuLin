using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using NavigationMesh=Jianxia2.Shared.NavigationMesh;
namespace Jianxia2.Client.Business;
// Explicit controller boundary injection; not the actual Host/Main live probe.
public partial class BusinessMain
{
 internal async Task RunNpcPathOwnershipBoundary()
 {
  int checks=0;void Check(bool value,string label){if(!value)throw new Exception(label);checks++;GD.Print("PASS NPC_PATH_BOUNDARY "+label);}
  using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var accept=listener.AcceptTcpClientAsync();
  Check(await _connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"loopback_connected");using var peer=await accept;
  async Task<Packet> Read(){using var ct=new CancellationTokenSource(3000);return await FrameCodec.ReadAsync(peer.GetStream(),ct.Token)??throw new Exception("closed");}
  using var doc=JsonDocument.Parse("""{"kind":"unity-native-navmesh-v16","vertices":[120,45,140,45,140,65,120,65],"polygons":[{"vertices":[0,1,2,3]}],"portals":[]} """);
  var mesh=NavigationMesh.FromJson(doc.RootElement);string semantics=NavigationSemantics.Describe(doc.RootElement),token=new('b',32);
  var output=new List<PathWireMessage>();PathMovementClientSession path=null!;PathIntent command=null!;PathAccepted accepted=null!;
  var origin=new Vec3(125.55599975585938f,0,52.40060043334961f);Vec3 target=origin;
  PathAuthorityCursor Cursor(long seq,long rev,Vec3 point,bool moving)=>new(){ServerSequence=seq,ServerTimeMilliseconds=seq*100,PositionRevision=rev,
   XQ16=1607L*65536+(long)Math.Round((point.X-125.55599975585938)/.32*65536),YQ16=2970L*65536+(long)Math.Round((point.Z-52.40060043334961)/-.16*65536),
   Position=new(){X=point.X,Z=point.Z},PathIndex=moving?0:1,SegmentDistance=0,SpeedEpoch=1,Speed=4,Moving=moving,Saved=true};
  void Reset(bool acknowledge=true)
  {
   CancelNpcApproach();CloseStarterStory(false);_pending.Clear();_pendingAdventureMovement=null;_pendingAdventureWorld=null;
   _pendingOrdinaryGrowth=null;_pendingOrdinaryStorage=null;_pendingOrdinaryCrafting=null;_pendingActiveSkill=null;_pendingCombatSkill=null;_pendingStarterTraining=null;_pendingNoviceHunting=null;
   _selected=7;_authenticated=true;_inAdventure=true;_leaving=false;_adventureSequence=50;_pathFaultedConnection=null;output.Clear();
   _cachedBusinessState=new(){CharacterId=7,Generation=1,Revision=9,Level=1,Adventure=new(){CharacterId=7,CharacterGeneration=1,Revision=9,AppearanceId=1011,Gender="male",Hp=10,MaxHp=10,PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=new('a',64)}};
   _ui.ShowAdventureWorld(_cachedBusinessState);
   _adventureMovement=new(){CharacterId=7,CharacterGeneration=1,Session=token,PositionRevision=8,LastSequence=50,Moving=false,Saved=true,GsMap=100,ClientMap=10025,
    PolicyId=AdventureEnvelope.MovementPolicy,PolicyVersion=1,NavigationSha256=AdventureEnvelope.NavigationHash,Speed=4,XQ16=1607L*65536,YQ16=2970L*65536,Position=origin,Destination=origin};
   _travelState=new FactionTravelState{CharacterId=7,Generation=1,PlayerRevision=9,ActorRevision=9,Enabled=false,Saved=true,Phase="disabled",GsMap=100,ClientMap=10025,ProfileId=AdventureEnvelope.MovementPolicy,ProfileRevision=1,ProfileSemanticSha256=FactionTravelContract.QuanzhouSemanticSha256,NavigationSha256=AdventureEnvelope.NavigationHash,MovementSession=token,MapEpoch="initial"};
   path=new(mesh,semantics,output.Add,()=>0,true);_pathClient=path;Check(path.Begin(_adventureMovement),"fixture_begin");var negotiation=(PathNegotiate)output[^1];
   Check(path.Receive(PathMovementCodec.Encode(new PathNegotiated{Version=1,RequestId=negotiation.RequestId,Binding=negotiation.Binding with{WorldEpoch=Guid.NewGuid().ToString("N")},Enabled=true,SelectedMode=PathMovementLimits.Mode,Code=""})),"fixture_negotiated");
   Check(path.Click(new(){X=origin.X+4,Z=origin.Z}),"fixture_click");command=(PathIntent)output[^1];target=new((float)command.Destination.X,0,(float)command.Destination.Z);
   accepted=new(){Version=1,RequestId=command.RequestId,Binding=path.Binding!,InputSequence=command.InputSequence,RouteId=Guid.NewGuid().ToString("N"),RouteGeneration=1,
    Origin=new(){X=origin.X,Z=origin.Z},Points=[command.Destination],Destination=command.Destination,Cursor=Cursor(1,8,origin,true)};
   _adventureWorld=new(){Sequence=10,Saved=true,Movement=_adventureMovement,Npcs=[new("yesou","野叟","",target,0,false,true)]};
   _npcApproach=new("yesou",7,1,_adventureEpoch,_connectionGeneration,_authenticationGeneration,token,100,10025,50,target,new(path,path.Binding!,command.InputSequence,10,50));
   if(acknowledge)Check(path.Receive(PathMovementCodec.Encode(accepted)),"fixture_accepted");
  }
  AdventureWorldState World(string request,long service=99,bool moving=true,long revision=8)=>new(){RequestId=request,Sequence=11,Saved=true,
   Movement=_adventureMovement! with{LastSequence=service,PositionRevision=revision,Moving=moving,Destination=target,Position=moving?origin:target},
   Npcs=[new("yesou","野叟","",target,0,!moving,true)]};
  async Task<string> Confirm()
  {ProcessNpcApproach();if(_pendingAdventureWorld is null)RequestAdventureWorld();var q=await Read();Check(q.Opcode==AdventureOp.WorldRequest,"confirmation_only_world_query");string id=q.Json<Versioned>().RequestId;Check(_npcApproach?.Path?.ConfirmationRequest==id,"query_guid_owned_after_acceptance");return id;}
  Reset(false);NpcApproachWorldRequested("before_ack");Check(_npcApproach!.Path!.ConfirmationRequest=="","pre_accept_query_not_borrowed");
  Check(path.Receive(PathMovementCodec.Encode(accepted)),"accept_after_old_query");NpcApproachWorldObserved(World("before_ack"));Check(_npcApproach!.Path!.ServiceSequence==0,"old_query_cannot_map_service");
  string nonce=await Confirm();NpcApproachWorldObserved(World(""));NpcApproachWorldObserved(World("wrong"));Check(_npcApproach!.Path!.ServiceSequence==0,"unsolicited_and_wrong_nonce_ignored");
  NpcApproachWorldObserved(World(nonce) with{Sequence=10});Check(_npcApproach!.Path!.ServiceSequence==0,"pre_submit_world_sequence_not_mapped");
  _pendingAdventureWorld=null;nonce=await Confirm();NpcApproachWorldObserved(World(nonce,revision:7));Check(_npcApproach!.Path!.ServiceSequence==0,"pre_accept_cursor_revision_not_mapped");
  _pendingAdventureWorld=null;nonce=await Confirm();NpcApproachWorldObserved(World(nonce));Check(_npcApproach!.Path!.ServiceSequence==99&&path.LastInputSequence==1,"actual_service_99_is_not_input_1");
  _pendingAdventureWorld=null;_pending.Clear();var stopped=Cursor(2,9,target,false);
  Check(path.Receive(PathMovementCodec.Encode(new PathCorrection{Version=1,RequestId=accepted.RequestId,Binding=accepted.Binding,InputSequence=1,RouteId=accepted.RouteId,RouteGeneration=1,Cursor=stopped})),"matching_saved_terminal_cursor");
  var arrived=World("",99,false,9);_adventureMovement=arrived.Movement! with{XQ16=stopped.XQ16,YQ16=stopped.YQ16};_adventureWorld=arrived with{Movement=_adventureMovement};
  ProcessNpcApproach();Check((await Read()).Opcode==StarterStoryOp.StateRequest&&_npcApproach is null,"current_saved_contact_opens_only_fresh_state");
  var owner=_pendingStarterStory;ProcessNpcApproach();Check(ReferenceEquals(owner,_pendingStarterStory),"arrival_one_shot");
  Reset();nonce=await Confirm();CancelNpcApproach();NpcApproachWorldObserved(World(nonce));ProcessNpcApproach();Check(_npcApproach is null&&_pendingStarterStory is null,"late_world_after_cancel_no_ghost");
  Reset();nonce=await Confirm();var old=nonce;Reset();nonce=await Confirm();NpcApproachWorldObserved(World(old));Check(_npcApproach!.Path!.ServiceSequence==0,"new_intent_never_borrows_prior_nonce");
  NpcApproachWorldObserved(World(nonce) with{Movement=World(nonce).Movement! with{Destination=origin}});Check(_npcApproach is null,"different_route_destination_cancels");
  Reset(false);Check(path.Click(new(){X=origin.X+5,Z=origin.Z}),"newer_input_before_old_ack");
  var newer=(PathIntent)output[^1];_npcApproach=_npcApproach! with{Path=_npcApproach!.Path! with{Input=newer.InputSequence}};
  Check(path.Receive(PathMovementCodec.Encode(accepted)),"older_ack_valid_authority_only");ProcessNpcApproach();Check(_npcApproach?.Path?.ConfirmationRequest==""&&_pendingStarterStory is null,"noncurrent_input_ack_cannot_confirm");
  Reset(false);var denied=accepted.Cursor with{Moving=false,PathIndex=0};Check(path.Receive(PathMovementCodec.Encode(new PathRejected{Version=1,RequestId=command.RequestId,Binding=command.Binding,InputSequence=1,Cursor=denied,Code="movement_rate_limited"})),"current_intent_rejected");ProcessNpcApproach();Check(_npcApproach is null,"rejection_cancels_auto_talk");
  Reset();Check(path.Stop(),"stop_input_registered");Check(!path.Receive(PathMovementCodec.Encode(accepted)),"late_accepted_after_stop_ignored");ProcessNpcApproach();Check(_npcApproach is null,"stop_cancels_old_approach");
  var stopCommand=(PathStop)output[^1];var stopReply=new PathStopped{Version=1,RequestId=stopCommand.RequestId,Binding=stopCommand.Binding,InputSequence=stopCommand.InputSequence,
   CancelThroughInputSequence=stopCommand.InputSequence,RouteId=accepted.RouteId,RouteGeneration=2,Code="",Cursor=Cursor(2,8,origin,false) with{PathIndex=0}};
  Check(path.Receive(PathMovementCodec.Encode(stopReply)),"actual_correlated_stop_applied");
  Check(path.Click(new(){X=target.X,Z=target.Z}),"new_approach_after_stop");
  _npcApproach=new("yesou",7,1,_adventureEpoch,_connectionGeneration,_authenticationGeneration,token,100,10025,50,target,new(path,path.Binding!,path.LastInputSequence,10,50));
  var afterStopIntent=_npcApproach;Check(!path.Receive(PathMovementCodec.Encode(stopReply)),"duplicate_old_stop_reply_ignored");ProcessNpcApproach();
  Check(ReferenceEquals(afterStopIntent,_npcApproach)&&_pendingStarterStory is null,"stop_replay_neither_opens_nor_cancels_new_intent");
  Reset();nonce=await Confirm();NpcApproachWorldFailed(nonce);Check(_npcApproach is null,"correlated_world_failure_cancels");
  Reset();nonce=await Confirm();NpcApproachWorldFailed("old");Check(_npcApproach is not null,"old_world_failure_ignored");
  _npcApproach=_npcApproach! with{Path=_npcApproach!.Path! with{ConfirmationSent=unchecked(Time.GetTicksMsec()-5001)}};ProcessNpcApproach();Check(_npcApproach is null,"bounded_confirmation_timeout_cancels");
  foreach(var recovery in new[]{PathClientRecovery.FreshAuthority,PathClientRecovery.ConnectionRequired})
  {Reset();path.Invalidate("qa_recovery",recovery);ProcessNpcApproach();Check(_npcApproach is null,"recovery_cancels_"+recovery);}
  Reset();nonce=await Confirm();NpcApproachWorldObserved(World(nonce));_adventureMovement=World(nonce,100).Movement;ProcessNpcApproach();Check(_npcApproach is null,"service_sequence_change_cancels");
  foreach(var identity in new[]{"character","generation","map","session","adventure_epoch","auth_generation","connection_generation"})
  {
   Reset();nonce=await Confirm();
   switch(identity){case "character":_selected++;break;case "generation":_cachedBusinessState=_cachedBusinessState! with{Generation=2};break;
    case "map":_adventureMovement=_adventureMovement! with{ClientMap=999};break;case "session":_adventureMovement=_adventureMovement! with{Session=new('c',32)};break;
    case "adventure_epoch":_adventureEpoch++;break;case "auth_generation":_authenticationGeneration++;break;case "connection_generation":_connectionGeneration++;break;}
   ProcessNpcApproach();NpcApproachWorldObserved(World(nonce));Check(_npcApproach is null&&_pendingStarterStory is null,"identity_change_cancels_"+identity);
  }
  Reset();nonce=await Confirm();_npcApproach=_npcApproach! with{Path=_npcApproach!.Path! with{Binding=path.Binding! with{WorldEpoch=Guid.NewGuid().ToString("N")}}};
  NpcApproachWorldObserved(World(nonce));Check(_npcApproach is null,"late_world_wrong_epoch_binding_cancels");
  Reset();nonce=await Confirm();_npcApproach=_npcApproach! with{Path=_npcApproach!.Path! with{RouteGeneration=999}};
  NpcApproachWorldObserved(World(nonce));Check(_npcApproach is null,"late_world_wrong_route_generation_cancels");
  await Task.Delay(30);Check(peer.Available==0,"no_automatic_mutation_or_unowned_resend");
  _connection.Disconnect(false);GD.Print("NPC_PATH_BOUNDARY_PASS checks="+checks);
 }
}
