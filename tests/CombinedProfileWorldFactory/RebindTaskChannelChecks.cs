using Jianxia2.Shared;using Jianxia2.Shared.ConfiguredWorld;using Jianxia2.BusinessHost.ConfiguredWorld;using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.Client.Business;
using XinWuLin.All31ManualLevel.Persistence;using G=XinWuLin.GenericNewQuest;
internal static class RebindTaskChannelChecks
{
 sealed class Clock:G.IMonotonicClock{public long Milliseconds=>Environment.TickCount64;}
 internal static async Task<int> Run(RebindTaskSelectedMapJoin joined,Stream peer,NewConfiguredWorldCatalog catalog,NewGuide1267SourceBinding binding,CombatQuestSnapshot expected,string scenario,CancellationToken stop)
 {
  int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine($"CHANNEL PASS {++checks} {n}");}
  async Task Reject(Func<Task> a,string n){try{await a();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or IOException){Check(true,n);return;}throw new Exception("accepted_"+n);}
  var opening=joined.AcceptTaskChannelAsync(catalog,binding,new Clock(),stop);
  var intent=new NewRebindTaskChannelOpen(1,NewRebindTaskChannelOpenProtocol.Mode,scenario=="join-channel-bad-identity"?new string('a',64):NewRebindGuideFrameRoute.Identity(binding));
  await FrameCodec.WriteAsync(peer,NewRebindTaskChannelOpenProtocol.Request,NewRebindTaskChannelOpenProtocol.Encode(intent),stop);
  if(scenario=="join-channel-bad-identity")
  {await Reject(async()=>{using var wrong=await opening;},"wrong_task_identity_closes_join");return checks;}
  using var channel=await opening;
  if(scenario=="join-channel-client")return await RunClient(channel,joined,peer,intent.Identity,expected,stop);
  var packet=await FrameCodec.ReadAsync(peer,stop);
  Check(packet?.Opcode==NewRebindGuideProtocol.ReplyOpcode,"actual_task_ready_opcode");var ready=NewRebindGuideProtocol.DecodeReply(packet!.Payload);
  Check(ready.Code==NewRebindGuideCode.Ready&&ready.RequestId==0&&ready.SessionIdentity==intent.Identity&&ready.RootSha256==expected.AggregateSha256&&ready.StoreRevision==expected.StoreRevision&&ready.Pages.Length==0,"nonce_ready_matches_actual_map_root");
  await Reject(()=>{joined.ReadCurrent();return Task.CompletedTask;},"join_state_access_retired_after_transfer");
  await Reject(async()=>{using var second=await joined.AcceptTaskChannelAsync(catalog,binding,new Clock(),stop);},"only_one_task_channel_transfer");
  NewRebindGuideRequest Request(long id,NewRebindGuideOperation operation)=>new(NewRebindGuideProtocol.Version,NewRebindGuideProtocol.Mode,ready.SessionIdentity,ready.Nonce,id,operation,ready.StoreRevision,ready.RootSha256,operation==NewRebindGuideOperation.Begin1267?binding.Require(1267).Publisher.Identity.EntityId:0,0,0,0,"");
  async Task<NewRebindGuideReply> Round(NewRebindGuideRequest r)
  {var running=channel.ProcessNextAsync(stop);await FrameCodec.WriteAsync(peer,NewRebindGuideProtocol.RequestOpcode,NewRebindGuideProtocol.Encode(r),stop);Check(await running,"same_reader_processed_task_frame");var p=await FrameCodec.ReadAsync(peer,stop);Check(p?.Opcode==NewRebindGuideProtocol.ReplyOpcode,"task_reply_opcode");return NewRebindGuideProtocol.DecodeReply(p!.Payload);}
  if(scenario=="join-channel-old-v1")
  {
   var running=channel.ProcessNextAsync(stop);
   var old=Request(1,NewRebindGuideOperation.Cancel) with{Version=1,Mode="NEW-rebind-guide1267-source-contact-v1"};
   var bytes=System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(old,new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
   await FrameCodec.WriteAsync(peer,NewRebindGuideProtocol.RequestOpcode,bytes,stop);
   await Reject(async()=>{await running;},"v1_wire_request_cannot_enter_v5_task_route");return checks;
  }
  if(scenario=="join-channel-bad-nonce")
  {
   var running=channel.ProcessNextAsync(stop);string nonce=ready.Nonce[0]=='0'?'1'+ready.Nonce[1..]:'0'+ready.Nonce[1..];
   await FrameCodec.WriteAsync(peer,NewRebindGuideProtocol.RequestOpcode,NewRebindGuideProtocol.Encode(Request(1,NewRebindGuideOperation.Cancel) with{Nonce=nonce}),stop);
   await Reject(async()=>{await running;},"foreign_nonce_closes_entire_lifecycle");return checks;
  }
  var cancelled=await Round(Request(1,NewRebindGuideOperation.Cancel));Check(cancelled.Code==NewRebindGuideCode.Cancelled&&cancelled.RootSha256==expected.AggregateSha256,"real_service_cancel_no_root_mutation");
  var stale=await Round(Request(2,NewRebindGuideOperation.Cancel) with{StoreRevision=ready.StoreRevision+1});Check(stale.Code==NewRebindGuideCode.Rejected&&stale.RootSha256==expected.AggregateSha256,"real_service_stale_root_cas_rejected");
  var low=await Round(Request(3,NewRebindGuideOperation.Begin1267));Check(low.Code==NewRebindGuideCode.Rejected&&low.RootSha256==expected.AggregateSha256&&low.Pages.Length==0,"fresh_level1_cannot_bypass_real_contact_qualification");
  var replay=channel.ProcessNextAsync(stop);await FrameCodec.WriteAsync(peer,NewRebindGuideProtocol.RequestOpcode,NewRebindGuideProtocol.Encode(Request(3,NewRebindGuideOperation.Cancel)),stop);
  await Reject(async()=>{await replay;},"replay_closes_task_root_and_transport");
  await Reject(()=>{joined.ReadCurrent();return Task.CompletedTask;},"closed_join_no_access_after_task_exit");
  return checks;
 }
 static async Task<int> RunClient(RebindTaskSelectedMapJoin.TaskChannel channel,RebindTaskSelectedMapJoin joined,Stream peer,string identity,CombatQuestSnapshot expected,CancellationToken stop)
 {
  int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine($"CLIENT PASS {++checks} {n}");}
  async Task Reject(Func<Task> a,string n){try{await a();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or IOException){Check(true,n);return;}throw new Exception("accepted_"+n);}
  using(var clear=new MemoryStream())await Reject(async()=>{using var unsafeClient=await NewRebindGuideSelectedClient.OpenAsync(clear,identity,()=>true,stop);},"client_rejects_unprotected_transport");
  bool active=true;using var client=await NewRebindGuideSelectedClient.OpenAsync(peer,identity,()=>active,stop);
  Check(client.Current.Code==NewRebindGuideCode.Ready&&client.Current.StoreRevision==expected.StoreRevision&&client.Current.RootSha256==expected.AggregateSha256,"actual_client_adopts_ready_root");
  await Reject(()=>{NewRebindGuideProtocol.EncodeReply(client.Current with{Version=4,Mode="NEW-rebind-guide1267-1268-source-contact-visit-submit-v4"});return Task.CompletedTask;},"old_v4_reply_not_silently_upgraded");
  await Reject(()=>{NewRebindGuideProtocol.EncodeReply(client.Current with{Version=3,Mode="NEW-rebind-guide1267-source-contact-visit-submit-v3"});return Task.CompletedTask;},"old_v3_reply_not_silently_upgraded");
  await Reject(()=>{NewRebindGuideProtocol.EncodeReply(client.Current with{Version=2,Mode="NEW-rebind-guide1267-source-contact-visit-v2"});return Task.CompletedTask;},"old_v2_reply_not_silently_upgraded");
  await Reject(()=>{NewRebindGuideProtocol.EncodeReply(client.Current with{Code=NewRebindGuideCode.Submitted,ReceiptId=""});return Task.CompletedTask;},"submitted_requires_real_receipt_shape");
  await Reject(()=>{NewRebindGuideProtocol.EncodeReply(client.Current with{Code=NewRebindGuideCode.SubmitReady,ReceiptId=new string('a',64)});return Task.CompletedTask;},"submit_ready_cannot_carry_reward_receipt");
  await Reject(async()=>{using var duplicate=await NewRebindGuideSelectedClient.OpenAsync(peer,identity,()=>active,stop);},"actual_client_single_reader_claim");
  var serving=channel.ProcessNextAsync(stop);var cancelled=await client.CancelAsync(stop);
  Check(await serving&&cancelled.Code==NewRebindGuideCode.Cancelled&&cancelled.RequestId==1&&client.Current==cancelled,"actual_client_cancel_response_correlated");
  serving=channel.ProcessNextAsync(stop);var visit=await client.VisitAsync(stop);
  Check(await serving&&visit.Code==NewRebindGuideCode.Rejected&&visit.RequestId==2&&visit.RootSha256==expected.AggregateSha256,"actual_client_level1_visit_rejected_without_progress");
  var pending=client.CancelAsync(stop);active=false;
  Check(await channel.ProcessNextAsync(stop),"real_server_replies_to_inflight_request");
  await Reject(async()=>{await pending;},"retired_selection_cannot_adopt_late_reply");
  await Reject(()=>{_=client.Current;return Task.CompletedTask;},"closed_client_has_no_current_state");
  Check(!await channel.ProcessNextAsync(stop),"client_retirement_retires_server_map_on_eof");
  await Reject(()=>{joined.ReadCurrent();return Task.CompletedTask;},"closed_server_join_after_client_exit");
  return checks;
 }

}
