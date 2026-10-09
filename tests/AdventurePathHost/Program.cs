using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
if(args.Length!=2)throw new ArgumentException("repository-root maps-package required");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]);
string privateRoot=Path.Combine(Path.GetTempPath(),"path-host-tcp-"+Guid.NewGuid().ToString("N"));
int checks=0;void Check(bool value,string name){checks++;if(!value)throw new Exception(name);}
using var navdoc=JsonDocument.Parse(NavigationMesh.DecodePayload(File.ReadAllBytes(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz")),true));
string semantics=NavigationSemantics.Describe(navdoc.RootElement);
PathNegotiate Negotiate(AdventureMovementState state)=>new(){Version=1,RequestId=Guid.NewGuid().ToString("N"),RequestedMode=PathMovementLimits.Mode,
 Binding=new(){CharacterId=state.CharacterId,Generation=state.CharacterGeneration,Session=state.Session,WorldEpoch="",GsMap=100,ClientMap=10025,Coordinates=PathMovementLimits.Coordinates,NavigationSemantics=semantics}};
PathIntent Intent(PathBinding binding,long sequence,long ack=0)=>new(){Version=1,RequestId=Guid.NewGuid().ToString("N"),Binding=binding,InputSequence=sequence,
 LastAcknowledgedServerSequence=ack,Destination=new(){X=AdventureFixture.Target("li-feng-shou").X,Z=AdventureFixture.Target("li-feng-shou").Z}};
PathHeartbeat Heartbeat(PathBinding binding,long input,long ack=0)=>new(){Version=1,RequestId=Guid.NewGuid().ToString("N"),Binding=binding,LastInputSequence=input,LastAcknowledgedServerSequence=ack};
try
{
 foreach(bool enabled in new[]{false,true})
 {
  await using var fixture=new AdventureFixture(root,maps,Path.Combine(privateRoot,enabled?"enabled":"legacy"),pathEnabled:enabled);
  await fixture.Host.StartAsync();await using var wire=await fixture.Register(AdventureFixture.Credentials());
  var created=await AdventureFixture.Create(wire,AdventureFixture.Intent());Check(created.Accepted,"real_create");
  var state=await AdventureFixture.Select(wire,created.CharacterId);var request=Negotiate(state);
  var negotiated=(PathNegotiated)PathMovementCodec.DecodeServerUpdate(await wire.PathCall(request));Check(negotiated.Enabled==enabled,"opt_in_default_off");
  if(!enabled)
  {
   Check(negotiated.SelectedMode=="legacy","fallback_shape");var legacy=(await wire.Call(AdventureMovementOp.Move,AdventureFixture.Move(state,AdventureFixture.Target("li-feng-shou")))).Json<AdventureMovementReply>();
   Check(legacy.Accepted,"legacy_move_unchanged");Check((await wire.Call(AdventureMovementOp.Stop,AdventureFixture.Stop(legacy.State!))).Json<AdventureMovementReply>().Accepted,"legacy_stop_unchanged");continue;
  }
  var before=fixture.Host.Store.State.AdventurePlayers[created.CharacterId].Position;
  var accepted=(PathAccepted)PathMovementCodec.DecodeServerUpdate(await wire.PathCall(Intent(negotiated.Binding,1)));
  Check(accepted.Points.Length>0&&accepted.Cursor.Moving,"real_tcp_approved_route");Check(before==fixture.Host.Store.State.AdventurePlayers[created.CharacterId].Position,"intent_does_not_commit_position");
  fixture.Clock.Advance(TimeSpan.FromMilliseconds(100));var correction=await wire.PathCorrectionAfter(state.PositionRevision);
  Check(correction.Cursor.PositionRevision>state.PositionRevision&&correction.Cursor.Saved,"real_background_tick_persisted");
  var ack=(PathHeartbeatAck)PathMovementCodec.DecodeServerUpdate(await wire.PathCall(Heartbeat(negotiated.Binding,1,correction.Cursor.ServerSequence)));
  Check(ack.LeaseMilliseconds==5000,"bounded_lease");
  var stopped=(PathStopped)PathMovementCodec.DecodeServerUpdate(await wire.PathCall(new PathStop{Version=1,RequestId=Guid.NewGuid().ToString("N"),Binding=negotiated.Binding,InputSequence=2,CancelThroughInputSequence=2}));
  Check(!stopped.Cursor.Moving,"real_stop");
  // Lost/late negotiation reply then explicit legacy input must not be killed
  // by a later sweep of the abandoned path capability.
  var legacyState=await AdventureFixture.State(wire);
  var legacyMove=(await wire.Call(AdventureMovementOp.Move,AdventureFixture.Move(legacyState,AdventureFixture.Target("li-feng-shou")))).Json<AdventureMovementReply>();
  Check(legacyMove.Accepted,"negotiated_to_legacy_handoff_admitted");fixture.Clock.Advance(TimeSpan.FromMilliseconds(100));
  var legacyProgress=await wire.ChangedAfter(legacyMove.State!.PositionRevision);Check(legacyProgress.Moving,"retired_path_lease_does_not_cancel_legacy_route");
  Check(wire.Observed.Any(p=>p.Opcode==PathMovementOp.Reset&&((PathReset)PathMovementCodec.DecodeServerUpdate(p)).Code=="path_legacy_handoff"),"legacy_handoff_barrier_sent");
  Check((await wire.Call(AdventureMovementOp.Stop,AdventureFixture.Stop(legacyProgress))).Json<AdventureMovementReply>().Accepted,"legacy_handoff_stopped");
  negotiated=(PathNegotiated)PathMovementCodec.DecodeServerUpdate(await wire.PathCall(Negotiate(await AdventureFixture.State(wire))));Check(negotiated.Enabled,"path_after_legacy_handoff");
  // Lease is an idle session condition too; no direct Tick is invoked.
  fixture.Clock.Advance(TimeSpan.FromSeconds(6));var reset=(PathReset)await wire.PathUpdate(PathMovementOp.Reset);
  Check(reset.Code=="path_lease_expired"&&reset.Cursor is{Saved:true,Moving:false},"idle_lease_reset");
  state=await AdventureFixture.State(wire);var request2=Negotiate(state);
  var negotiated2=(PathNegotiated)PathMovementCodec.DecodeServerUpdate(await wire.PathCall(request2));Check(negotiated2.Enabled&&negotiated2.Binding.WorldEpoch!=negotiated.Binding.WorldEpoch,"renegotiation_new_epoch");
  var oldHeartbeat=await wire.PathCall(Heartbeat(negotiated.Binding,2));Check(oldHeartbeat.Opcode==Op.Result,"old_epoch_heartbeat_denied");
  var liveHeartbeat=Heartbeat(negotiated2.Binding,0);var firstAck=(PathHeartbeatAck)PathMovementCodec.DecodeServerUpdate(await wire.PathCall(liveHeartbeat));Check(firstAck.LastInputSequence==0,"old_heartbeat_cannot_reset_new_session");
  fixture.Clock.Advance(TimeSpan.FromSeconds(4));var replay=(PathHeartbeatAck)PathMovementCodec.DecodeServerUpdate(await wire.PathCall(liveHeartbeat));Check(replay.ServerSequence==firstAck.ServerSequence,"request_replay_is_cached_not_renewed");
  fixture.Clock.Advance(TimeSpan.FromSeconds(2));reset=(PathReset)await wire.PathUpdate(PathMovementOp.Reset);Check(reset.Code=="path_lease_expired","replay_cannot_extend_lease");
  // Real replacement failure, armed through an authenticated Ping under host gate.
  state=await AdventureFixture.State(wire);var negotiated3=(PathNegotiated)PathMovementCodec.DecodeServerUpdate(await wire.PathCall(Negotiate(state)));
  Check(((PathAccepted)PathMovementCodec.DecodeServerUpdate(await wire.PathCall(Intent(negotiated3.Binding,1)))).Cursor.Saved,"failure_route_admitted");
  await fixture.Fault(wire,true);fixture.Clock.Advance(TimeSpan.FromMilliseconds(100));reset=(PathReset)await wire.PathUpdate(PathMovementOp.Reset);
  Check(reset.Cursor is{Saved:false,Moving:false},"save_failure_reset_never_claims_durable_stop");
  var pending=fixture.Host.Store.State.AdventurePlayers[created.CharacterId].Position;
  var denied=await wire.PathCall(Negotiate(await AdventureFixture.State(wire)));Check(denied.Opcode==Op.Result,"dirty_world_cannot_renegotiate");
  await fixture.Fault(wire,false);fixture.Clock.Advance(TimeSpan.FromMilliseconds(100));
  var recovered=await AdventureFixture.State(wire);for(int attempt=0;attempt<40&&!recovered.Saved;attempt++){await Task.Delay(50);recovered=await AdventureFixture.State(wire);}Check(recovered.Saved&&fixture.Host.Store.State.AdventurePlayers[created.CharacterId].Position==pending&&!recovered.Moving,"retry_freezes_exact_position");
  // A real durable replace followed by an injected publication fault must block
  // even cached path responses. Proposal is an identical valid state clone: no
  // earned gameplay is fabricated, and the test never clears the fatal latch.
  var finalNegotiated=(PathNegotiated)PathMovementCodec.DecodeServerUpdate(await wire.PathCall(Negotiate(recovered)));
  var cachedHeartbeat=Heartbeat(finalNegotiated.Binding,0);Check((await wire.PathCall(cachedHeartbeat)).Opcode==PathMovementOp.HeartbeatAck,"pre_fault_heartbeat_cached");
  string faultId=Guid.NewGuid().ToString("N");fixture.Host.BeforeHandle=packet=>
  {
   if(packet.Opcode!=Op.Ping||packet.Json<EmptyRequest>().RequestId!=faultId)return;fixture.Host.BeforeHandle=null;
   var store=fixture.Host.Store;var proposal=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(store.State,BusinessStore.Json),BusinessStore.Json)!;
   store.AfterWholeTransitionReplace=()=>throw new IOException("path_test_post_replace_publication_fault");
   try{store.WritePreparedWholeTransition(proposal,PreparedWholeTransition.Fingerprint(store.State));}catch(IOException){}
  };
  await wire.Call(Op.Ping,new EmptyRequest{RequestId=faultId});Check(fixture.Host.Store.WholeTransitionUnpublished,"real_durable_unpublished_fault_latched");
  int faultStart=wire.Observed.Count;var afterFault=await wire.PathCall(cachedHeartbeat);Check(afterFault.Opcode!=PathMovementOp.HeartbeatAck,"fatal_gate_precedes_cache_replay");
  Check(afterFault.Opcode==Op.Result||afterFault.Opcode==PathMovementOp.Reset&&((PathReset)PathMovementCodec.DecodeServerUpdate(afterFault)).Cursor is null,"unpublished_reset_has_no_untrusted_authority");
  Check((await wire.PathCall(Negotiate(recovered))).Opcode==Op.Result,"unpublished_cannot_negotiate");
  Check(wire.Observed.Skip(faultStart).Where(p=>p.Opcode==PathMovementOp.Reset).All(p=>((PathReset)PathMovementCodec.DecodeServerUpdate(p)).Cursor is null),"all_fault_resets_omit_cursor");
  Check(!wire.Observed.Skip(faultStart).Any(p=>p.Opcode is PathMovementOp.Accepted or PathMovementOp.Correction or PathMovementOp.Stopped or PathMovementOp.HeartbeatAck),"no_path_authority_published_after_fault");
  bool shutdownBlocked=false;try{await fixture.Host.DisposeAsync();}catch(Exception error)when(error.ToString().Contains("unpublished_snapshot")){shutdownBlocked=true;}
  Check(shutdownBlocked,"fault_shutdown_does_not_save_stale_memory");
 }
 // A second fresh Host proves the gate is rechecked AFTER the shared movement
 // command, not just on entry. The hook only injects the real storage failure at
 // that boundary; it does not synthesize a response or grant gameplay receipts.
 await using(var mid=new AdventureFixture(root,maps,Path.Combine(privateRoot,"within-command"),pathEnabled:true))
 {
  await mid.Host.StartAsync();await using var wire=await mid.Register(AdventureFixture.Credentials());
  var created=await AdventureFixture.Create(wire,AdventureFixture.Intent());var state=await AdventureFixture.Select(wire,created.CharacterId);
  var negotiated=(PathNegotiated)PathMovementCodec.DecodeServerUpdate(await wire.PathCall(Negotiate(state)));
  string arm=Guid.NewGuid().ToString("N");mid.Host.BeforeHandle=packet=>
  {
   if(packet.Opcode!=Op.Ping||packet.Json<EmptyRequest>().RequestId!=arm)return;mid.Host.BeforeHandle=null;
   mid.Host.AfterPathCommandForTest=()=>
   {
    mid.Host.AfterPathCommandForTest=null;var store=mid.Host.Store;
    var proposal=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(store.State,BusinessStore.Json),BusinessStore.Json)!;
    store.AfterWholeTransitionReplace=()=>throw new IOException("path_test_within_command_post_replace_fault");
    try{store.WritePreparedWholeTransition(proposal,PreparedWholeTransition.Fingerprint(store.State));}catch(IOException){}
   };
  };
  await wire.Call(Op.Ping,new EmptyRequest{RequestId=arm});int start=wire.Observed.Count;
  var response=await wire.PathCall(Intent(negotiated.Binding,1));Check(response.Opcode==PathMovementOp.Reset,"within_command_fault_returns_only_reset");
  Check(((PathReset)PathMovementCodec.DecodeServerUpdate(response)).Cursor is null,"within_command_fault_has_no_saved_cursor");
  Check(mid.Host.Store.WholeTransitionUnpublished&&!mid.Host.AdventureMovement!.State(created.CharacterId,1)!.Moving,"within_command_fault_retires_route");
  Check(!wire.Observed.Skip(start).Any(p=>p.Opcode is PathMovementOp.Accepted or PathMovementOp.Rejected or PathMovementOp.Correction or AdventureOp.World or AdventureMovementOp.Changed),"within_command_fault_no_authority_or_world_publication");
  bool refused=false;try{await mid.Host.DisposeAsync();}catch(Exception e)when(e.ToString().Contains("unpublished_snapshot")){refused=true;}Check(refused,"within_command_fault_shutdown_preserves_disk");
 }
 Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,transport="actual authenticated production Host TCP and scheduler",defaultEnabled=false,godot=false}));
}
finally{if(Directory.Exists(privateRoot))Directory.Delete(privateRoot,true);}
