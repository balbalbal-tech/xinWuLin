using System.Net.Security;
using System.Text;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
internal static class RebindMovementWireChecks
{
 internal static async Task<(int Checks,byte[] Bytes)> Run(SslStream server,SslStream peer,NewRebindTaskTlsSelection selection,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,bool replay)
 {
  int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine($"MOVEMENT WIRE PASS {++checks} {n}");}
  using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(15));bool active=true;
  var serving=RebindMovementFrameRoute.AcceptAsync(server,selection,catalog,population,stop.Token);
  using var client=await NewRebindMovementSelectedClient.OpenAsync(peer,RebindMovementFrameRoute.IdentitySha256,selection.Authorization.Result.SelectionId,()=>active,stop.Token);
  using var route=await serving;var world=selection.Game.WorldSave;var ready=client.Current;var original=world.Aggregate.Read();
  Check(ready.State!.RootSha256==original.AggregateSha256&&ready.State.X==original.Position.X&&ready.State.Z==original.Position.Z,"explicit_wire_join_returns_actual_saved_pose");
  bool duplicate=false;try{using var other=await NewRebindMovementSelectedClient.OpenAsync(peer,RebindMovementFrameRoute.IdentitySha256,selection.Authorization.Result.SelectionId,()=>active,stop.Token);}catch(InvalidOperationException){duplicate=true;}Check(duplicate,"duplicate_movement_reader_rejected_without_closing_owner");
  var read=route.ProcessNextAsync(stop.Token);var first=await client.ReadAsync(ready,stop.Token);Check(await read&&first.Code==NewRebindMovementCode.State,"single_reader_real_state_request");
  var target=catalog.FindAuthoritativePath((uint)original.Position.MapId,original.Position.X,original.Position.Z,original.Position.X+3,original.Position.Z)?.LastOrDefault();
  if(target is null||target.Value.X==original.Position.X&&target.Value.Z==original.Position.Z)
   target=catalog.FindAuthoritativePath((uint)original.Position.MapId,original.Position.X,original.Position.Z,original.Position.X-3,original.Position.Z)?.LastOrDefault();
  if(target is null)throw new Exception("real_navigation_destination");
  var plan=route.ProcessNextAsync(stop.Token);var planning=client.DestinationAsync(first,target.Value.X,target.Value.Z,stop.Token);var stale=client.StopAsync(first,stop.Token);var planned=await planning;Check(await plan&&planned.Code==NewRebindMovementCode.Planned&&planned.State!.RootSha256==first.State!.RootSha256,"plan_only_destination_not_client_pose");
  bool staleRejected=false;try{await stale;}catch(NewRebindMovementSelectedClient.StaleIntentException){staleRejected=true;}Check(staleRejected&&ReferenceEquals(client.Current,planned),"queued_old_stop_is_definitely_not_sent");
  await Task.Delay(310);var advance=route.ProcessNextAsync(stop.Token);var moved=await client.AdvanceAsync(planned,stop.Token);Check(await advance&&moved.Code==NewRebindMovementCode.Advanced,"actual_server_clock_drives_wire_movement");
  double dx=moved.State!.X-original.Position.X,dz=moved.State.Z-original.Position.Z;Check(Math.Sqrt(dx*dx+dz*dz)<=1.500001&&moved.State.RootSha256==world.Aggregate.Read().AggregateSha256,"no_client_time_or_teleport_and_actual_root_echo");
  var stopping=route.ProcessNextAsync(stop.Token);var stopped=await client.StopAsync(moved,stop.Token);Check(await stopping&&stopped.Code==NewRebindMovementCode.Stopped&&!stopped.State!.Moving&&stopped.State.RootSha256==moved.State.RootSha256,"stop_retires_path_without_reward_or_root_write");
  var root=world.Aggregate.Read();Check(root.TotalExperience==original.TotalExperience&&root.DerivedLevel==original.DerivedLevel&&root.MultiEquipment!.Instance is null,"movement_wire_cannot_award_xp_level_or_equipment");
  var sample=new NewRebindMovementRequest(1,NewRebindMovementProtocol.Mode,ready.Identity,ready.Nonce,1,NewRebindMovementOperation.Read,root.StoreRevision,root.AggregateSha256,0,0);
  foreach(var bytes in new[]{Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(NewRebindMovementProtocol.Encode(sample)).Replace("{","{\"Elapsed\":999,")),Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(NewRebindMovementProtocol.Encode(sample)).Replace("{","{\"X\":999,"))})
  {bool rejected=false;try{NewRebindMovementProtocol.DecodeRequest(bytes);}catch(System.IO.InvalidDataException){rejected=true;}Check(rejected,"client_time_or_pose_field_strictly_rejected");}
  byte[] committed=world.Aggregate.ReadCommittedBytes();
  if(replay)
  {
   var packet=NewRebindMovementProtocol.Encode(sample);var pending=route.ProcessNextAsync(stop.Token);await FrameCodec.WriteAsync(peer,NewRebindMovementProtocol.Request,packet,stop.Token);bool rejected=false;try{await pending;}catch(System.IO.InvalidDataException){rejected=true;}Check(rejected,"old_request_id_retires_real_movement_route");

  }
  else{var late=client.ReadAsync(stopped,stop.Token);active=false;Check(await route.ProcessNextAsync(stop.Token),"real_inflight_response_processed");bool refused=false;try{await late;}catch(InvalidOperationException){refused=true;}Check(refused,"retired_selection_rejects_actual_late_response");client.Dispose();Check(!await route.ProcessNextAsync(stop.Token),"client_exit_retires_single_server_reader");}
  return (checks,committed);
 }
}
