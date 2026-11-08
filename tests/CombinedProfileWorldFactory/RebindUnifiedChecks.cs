using System.Net.Security;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
internal static class RebindUnifiedChecks
{
 sealed class Clock:G.IMonotonicClock{public long Milliseconds=>Environment.TickCount64;}
 internal static async Task<(int Checks,byte[] Bytes)> Run(SslStream server,SslStream peer,NewRebindTaskTlsSelection selection,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,NewGuide1267SourceBinding binding)
 {
  int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine($"UNIFIED PASS {++checks} {n}");}
  using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(15));var serving=RebindUnifiedFrameRoute.AcceptAsync(server,selection,catalog,population,binding,new Clock(),stop.Token);
  using var client=await NewRebindUnifiedSelectedClient.OpenAsync(peer,RebindUnifiedFrameRoute.Identity(binding),NewRebindGuideFrameRoute.Identity(binding),RebindMovementFrameRoute.IdentitySha256,selection.Authorization.Result.SelectionId,()=>true,stop.Token);
  using var route=await serving;var world=selection.Game.WorldSave;var initial=world.Aggregate.Read();Check(client.Current.RootSha256==initial.AggregateSha256,"both_ready_handlers_share_actual_map_root");
  var pending=route.ProcessNextAsync(stop.Token);bool duplicate=false;try{await route.ProcessNextAsync(stop.Token);}catch(InvalidOperationException){duplicate=true;}Check(duplicate,"one_outer_reader_rejects_second_receive");
  var state=await client.TaskAsync(client.Current,NewRebindGuideOperation.InspectTasks,0,stop.Token);Check(await pending&&state.Code==NewRebindGuideCode.TaskState&&state.Tasks!.All(t=>t.Phase==NewRebindGuidePhase.NotStarted),"same_owner_task_inspection_has_no_accept_permission");
  var position=world.Position;var points=catalog.FindAuthoritativePath(position.ClientMapId,position.X,position.Z,position.X+3,position.Z)??throw new Exception("source_path");var target=points[^1];
  var planning=route.ProcessNextAsync(stop.Token);var planned=await client.MoveAsync(client.Current,NewRebindMovementOperation.Destination,target.X,target.Z,stop.Token);Check(await planning&&planned.State!.Moving,"same_connection_can_plan_source_movement");
  var old=client.Current;var inspection=route.ProcessNextAsync(stop.Token);var task=client.TaskAsync(old,NewRebindGuideOperation.InspectTasks,0,stop.Token);var queued=client.MoveAsync(old,NewRebindMovementOperation.Advance,0,0,stop.Token);var inspected=await task;Check(await inspection&&inspected.Code==NewRebindGuideCode.TaskState,"switch_to_tasks_uses_single_response_reader");
  bool stale=false;try{await queued;}catch(NewRebindUnifiedSelectedClient.StaleIntentException){stale=true;}Check(stale,"old_cross_channel_intent_is_not_sent");
  var advancing=route.ProcessNextAsync(stop.Token);var stationary=await client.MoveAsync(client.Current,NewRebindMovementOperation.Advance,0,0,stop.Token);Check(await advancing&&stationary.Code==NewRebindMovementCode.State&&!stationary.State!.Moving&&stationary.State.RootSha256==initial.AggregateSha256,"task_request_stops_path_before_contact_or_inspection");
  var replan=route.ProcessNextAsync(stop.Token);await client.MoveAsync(client.Current,NewRebindMovementOperation.Destination,target.X,target.Z,stop.Token);Check(await replan,"new_explicit_move_after_task_read");await Task.Delay(310);
  var ticking=route.ProcessNextAsync(stop.Token);var moved=await client.MoveAsync(client.Current,NewRebindMovementOperation.Advance,0,0,stop.Token);Check(await ticking&&moved.Code==NewRebindMovementCode.Advanced&&moved.State!.RootSha256==world.Aggregate.Read().AggregateSha256,"same_root_cas_commits_real_timed_move");
  var postMove=route.ProcessNextAsync(stop.Token);var refreshed=await client.TaskAsync(client.Current,NewRebindGuideOperation.InspectTasks,0,stop.Token);Check(await postMove&&refreshed.RootSha256==moved.State!.RootSha256,"task_handler_accepts_latest_movement_root_without_retry");
  var begin=route.ProcessNextAsync(stop.Token);var denied=await client.TaskAsync(client.Current,NewRebindGuideOperation.Begin1267,binding.Require(1267).Publisher.Identity.EntityId,stop.Token);Check(await begin&&denied.Code==NewRebindGuideCode.Rejected&&world.Aggregate.Read().TotalExperience==0,"combined_channel_does_not_bypass_fresh_level_or_contact");
  var cancel=route.ProcessNextAsync(stop.Token);var cancelled=await client.TaskAsync(client.Current,NewRebindGuideOperation.Cancel,0,stop.Token);Check(await cancel&&cancelled.Code==NewRebindGuideCode.Cancelled,"task_cancel_keeps_same_owner_channel_live");
  var current=world.Aggregate.Read();var bytes=world.Aggregate.ReadCommittedBytes();var invalid=new NewRebindMovementRequest(1,NewRebindMovementProtocol.Mode,RebindMovementFrameRoute.IdentitySha256,cancelled.Nonce,999,NewRebindMovementOperation.Read,current.StoreRevision,current.AggregateSha256,0,0);
  var attack=route.ProcessNextAsync(stop.Token);await FrameCodec.WriteAsync(peer,NewRebindMovementProtocol.Request,NewRebindMovementProtocol.Encode(invalid),stop.Token);bool rejected=false;try{await attack;}catch(System.IO.InvalidDataException){rejected=true;}Check(rejected,"task_nonce_cannot_authorize_movement_and_retires_whole_owner");return(checks,bytes);
 }
}
