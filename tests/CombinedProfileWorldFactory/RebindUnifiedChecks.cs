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
 internal static async Task<(int Checks,byte[] Bytes)> Run(SslStream server,SslStream peer,NewRebindTaskTlsSelection selection,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,NewGuide1267SourceBinding binding,bool level=false,bool badLevelNonce=false)
 {
  int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine($"UNIFIED PASS {++checks} {n}");}
  using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(15));var serving=RebindUnifiedFrameRoute.AcceptAsync(server,selection,catalog,population,binding,new Clock(),stop.Token,enableLevel:level);
  using var client=await NewRebindUnifiedSelectedClient.OpenAsync(peer,level?RebindUnifiedFrameRoute.LevelIdentity(binding):RebindUnifiedFrameRoute.Identity(binding),NewRebindGuideFrameRoute.Identity(binding),RebindMovementFrameRoute.IdentitySha256,selection.Authorization.Result.SelectionId,()=>true,stop.Token,level?RebindLevelFrameHandler.IdentitySha256:null);
  using var route=await serving;var world=selection.Game.WorldSave;var initial=world.Aggregate.Read();Check(client.Current.RootSha256==initial.AggregateSha256,"both_ready_handlers_share_actual_map_root");
  string? levelNonce=null;
  if(level)
  {
   var beforeLevel=world.Aggregate.ReadCommittedBytes();var observed=client.Current;
   bool noIntent=false;try{await client.LevelAsync(observed,NewRebindLevelOperation.Confirm,stop.Token);}catch(NewRebindUnifiedSelectedClient.InvalidIntentException){noIntent=true;}
   Check(noIntent&&ReferenceEquals(observed,client.Current),"level_confirm_without_prepare_sends_nothing");
   var preparing=route.ProcessNextAsync(stop.Token);var prep=client.LevelAsync(observed,NewRebindLevelOperation.Prepare,stop.Token);var queuedLevel=client.LevelAsync(observed,NewRebindLevelOperation.Cancel,stop.Token);
   var rejectedLevel=await prep;levelNonce=rejectedLevel.Nonce;Check(await preparing&&rejectedLevel.Code==NewRebindLevelCode.Rejected&&rejectedLevel.Level==1,"fresh_level_cannot_prepare_without_earned_experience");
   bool staleLevel=false;try{await queuedLevel;}catch(NewRebindUnifiedSelectedClient.StaleIntentException){staleLevel=true;}
   Check(staleLevel,"queued_old_level_observation_sends_nothing");
   var cancelling=route.ProcessNextAsync(stop.Token);var cancelledLevel=await client.LevelAsync(client.Current,NewRebindLevelOperation.Cancel,stop.Token);
   Check(await cancelling&&cancelledLevel.Code==NewRebindLevelCode.Cancelled&&world.Aggregate.ReadCommittedBytes().SequenceEqual(beforeLevel),"level_cancel_and_denial_preserve_exact_root");
   var sample=new NewRebindLevelRequest(1,NewRebindLevelProtocol.Mode,rejectedLevel.Identity,rejectedLevel.Nonce,1,NewRebindLevelOperation.Prepare,observed.StoreRevision,observed.RootSha256,"");
   var encodedLevel=NewRebindLevelProtocol.Encode(sample);Check(NewRebindLevelProtocol.DecodeRequest(encodedLevel)==sample,"level_request_canonical_roundtrip");
   bool unknownField=false;try{NewRebindLevelProtocol.DecodeRequest(System.Text.Encoding.UTF8.GetBytes(System.Text.Encoding.UTF8.GetString(encodedLevel)[..^1]+",\"Experience\":999}"));}catch(System.Text.Json.JsonException){unknownField=true;}catch(InvalidDataException){unknownField=true;}
   Check(unknownField,"level_client_experience_field_rejected");
  }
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
  // All newly exposed actions still use this real level-one owner. No fixture
  // injects task state, levels, pose or receipts to turn denials into success.
  var unchanged=world.Aggregate.ReadCommittedBytes();var beforeInvalid=client.Current;
  foreach(var invalidAction in new[]{(NewRebindGuideOperation.Acknowledge,0L,0),(NewRebindGuideOperation.Begin1268,0L,0),(NewRebindGuideOperation.Restore,1L,0),(NewRebindGuideOperation.InspectTasks,0L,1)})
  {
   bool local=false;try{await client.TaskAsync(client.Current,invalidAction.Item1,invalidAction.Item2,stop.Token,invalidAction.Item3);}catch(NewRebindUnifiedSelectedClient.InvalidIntentException){local=true;}
   Check(local&&ReferenceEquals(beforeInvalid,client.Current),"invalid_action_rejected_before_sequence_or_packet_"+invalidAction.Item1);
  }
  foreach(var operation in new[]{NewRebindGuideOperation.Begin1268,NewRebindGuideOperation.Begin1269,NewRebindGuideOperation.Accept1267,NewRebindGuideOperation.Accept1268,NewRebindGuideOperation.Accept1269,NewRebindGuideOperation.Visit1267,NewRebindGuideOperation.Visit1268,NewRebindGuideOperation.Visit1269,NewRebindGuideOperation.BeginSubmit1267,NewRebindGuideOperation.BeginSubmit1268,NewRebindGuideOperation.BeginSubmit1269,NewRebindGuideOperation.Submit1267,NewRebindGuideOperation.Submit1268,NewRebindGuideOperation.Submit1269,NewRebindGuideOperation.Restore})
  {
   uint quest=operation is NewRebindGuideOperation.Begin1268 or NewRebindGuideOperation.BeginSubmit1268?1268u:operation is NewRebindGuideOperation.Begin1269 or NewRebindGuideOperation.BeginSubmit1269?1269u:1267u;
   long entity=operation is NewRebindGuideOperation.Begin1268 or NewRebindGuideOperation.Begin1269?binding.Require(quest).Publisher.Identity.EntityId:operation is NewRebindGuideOperation.BeginSubmit1267 or NewRebindGuideOperation.BeginSubmit1268 or NewRebindGuideOperation.BeginSubmit1269?binding.Require(quest).Verifier.Identity.EntityId:0;
   var servingAction=route.ProcessNextAsync(stop.Token);var response=await client.TaskAsync(client.Current,operation,entity,stop.Token);
   Check(await servingAction&&response.Code==NewRebindGuideCode.Rejected&&response.ReceiptId==""&&response.Pages.Length==0,"real_authority_denies_unearned_action_"+operation);
   Check(world.Aggregate.ReadCommittedBytes().SequenceEqual(unchanged),"denied_action_preserves_exact_committed_bytes_"+operation);
  }
  var captured=client.Current;var movingRead=route.ProcessNextAsync(stop.Token);var movementRead=client.MoveAsync(captured,NewRebindMovementOperation.Read,0,0,stop.Token);var oldRestore=client.TaskAsync(captured,NewRebindGuideOperation.Restore,0,stop.Token);
  await movementRead;Check(await movingRead,"movement_read_after_action_denials_remains_usable");bool restoreStale=false;try{await oldRestore;}catch(NewRebindUnifiedSelectedClient.StaleIntentException){restoreStale=true;}
  Check(restoreStale&&client.Current.Sequence==captured.Sequence+1,"queued_restore_after_same_root_move_read_sends_no_packet");
  if(level)
  {
   var levelRoot=world.Aggregate.Read();var levelBytes=world.Aggregate.ReadCommittedBytes();
   var attackLevel=new NewRebindLevelRequest(1,NewRebindLevelProtocol.Mode,RebindLevelFrameHandler.IdentitySha256,badLevelNonce?cancelled.Nonce:levelNonce!,badLevelNonce?999:1,NewRebindLevelOperation.Cancel,levelRoot.StoreRevision,levelRoot.AggregateSha256,"");
   var levelServing=route.ProcessNextAsync(stop.Token);await FrameCodec.WriteAsync(peer,NewRebindLevelProtocol.Request,NewRebindLevelProtocol.Encode(attackLevel),stop.Token);
   bool retired=false;try{await levelServing;}catch(InvalidDataException){retired=true;}
   Check(retired,badLevelNonce?"task_nonce_cannot_authorize_level_and_retires_owner":"replayed_level_request_retires_owner");return(checks,levelBytes);
  }
  var current=world.Aggregate.Read();var bytes=world.Aggregate.ReadCommittedBytes();var invalid=new NewRebindMovementRequest(1,NewRebindMovementProtocol.Mode,RebindMovementFrameRoute.IdentitySha256,cancelled.Nonce,999,NewRebindMovementOperation.Read,current.StoreRevision,current.AggregateSha256,0,0);
  var attack=route.ProcessNextAsync(stop.Token);await FrameCodec.WriteAsync(peer,NewRebindMovementProtocol.Request,NewRebindMovementProtocol.Encode(invalid),stop.Token);bool rejected=false;try{await attack;}catch(System.IO.InvalidDataException){rejected=true;}Check(rejected,"task_nonce_cannot_authorize_movement_and_retires_whole_owner");return(checks,bytes);
 }
}
