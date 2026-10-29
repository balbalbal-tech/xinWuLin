using System.Collections.Immutable;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Shared.ConfiguredWorld;
int checks=0;void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS "+label);checks++;}
var transport=new object();var owner=new NewInventoryClientOwner(transport,1,1,new("ch1",101,1,1,1));var ingress=new NewInventoryClientIngress(transport,1,1);
var rows=Enumerable.Range(0,65).Select(i=>new NewInventoryReadRow($"k{i:000}",i+1)).ToImmutableArray();
NewInventoryReadReply Page(NewInventoryReadRequest request,int index,ImmutableArray<NewInventoryReadRow> values,long revision=1,string? hash=null,long? world=null)
{
 var scope=new NewInventoryReadScope(request.Owner.CharacterId,request.Owner.ConnectionGeneration,request.Owner.MapId,request.Owner.MapEpoch,world??request.Owner.WorldRevision,revision,hash??new string('a',64),NewConfiguredInventoryRead.InventorySha256(values));
 return new(1,NewConfiguredInventoryRead.Mode,request.RequestId,request.Owner,"Page","ok",scope,new(values.Length,index,NewConfiguredInventoryRead.PageCount(values.Length),values.Skip(index*64).Take(64).ToImmutableArray()));
}
bool Deliver(NewConfiguredInventoryReadClientState s,NewInventoryReadReply r,NewInventoryClientOwner? current=null)=>s.Receive(ingress,current??owner,true,NewConfiguredInventoryRead.EncodeReply(r));
(NewConfiguredInventoryReadClientState State,Clock Clock,NewInventoryReadRequest Request) Fresh()
{var c=new Clock();var s=new NewConfiguredInventoryReadClientState(c);s.Activate(owner,NewConfiguredInventoryRead.Mode);return(s,c,s.Refresh(owner)!);}
var a=Fresh();Check(a.State.Display(owner) is null&&a.State.Loading,"unknown_before_complete");Check(a.State.Refresh(owner) is null,"duplicate_refresh_no_second_request");
Check(!a.State.Receive(new(new object(),1,1),owner,true,new byte[]{255}),"malicious_old_transport_before_decode");
Check(!a.State.Receive(new(transport,1,2),owner,true,new byte[]{255}),"old_receive_generation_before_decode");
Check(!a.State.Receive(ingress,owner,false,new byte[]{255}),"expired_actual_lease_before_decode");
Check(Deliver(a.State,Page(a.Request,1,rows))&&a.State.Display(owner) is null&&a.State.ReceivedPages==1,"out_of_order_partial_not_confirmed");
Check(Deliver(a.State,Page(a.Request,0,rows))&&a.State.Display(owner)!.Entries.Length==65,"all_pages_hash_closed_confirmed");
Check(a.State.Display(owner)!.Entries[64].RawKey=="k064","ordinal_rows_preserved");
Check(!Deliver(a.State,Page(a.Request,0,rows)),"replay_after_completion_ignored");
var oldRequest=a.Request;var nextRequest=a.State.Refresh(owner)!;Check(nextRequest.RequestId>oldRequest.RequestId,"request_ids_monotonic");
Check(!Deliver(a.State,Page(oldRequest,0,rows))&&a.State.Loading,"old_request_not_new_request");
var rejected=new NewInventoryReadReply(1,NewConfiguredInventoryRead.Mode,nextRequest.RequestId,nextRequest.Owner,"Rejected","not_ready");
Check(Deliver(a.State,rejected)&&a.State.Display(owner)!.Entries.Length==65&&a.State.Status=="Rejected","rejection_retains_same_owner_last_confirmed_not_zero");
Check(a.State.Display(owner with{Source=owner.Source with{MapEpoch=2}}) is null&&!a.State.IsOpen,"map_epoch_retires_old_display");
var b=Fresh();Deliver(b.State,Page(b.Request,0,rows));b.Clock.Value=10000;
Check(!b.State.Receive(ingress,owner,true,new byte[]{255})&&b.State.Status=="TimedOut"&&b.State.Display(owner) is null,"receive_deadline_before_decode_without_tick");
Check(b.State.Refresh(owner) is{} retry&&retry.RequestId>b.Request.RequestId,"explicit_read_retry_after_timeout");
var c=Fresh();c.Clock.Value=10000;Check(c.State.Refresh(owner) is{} expiredRetry&&expiredRetry.RequestId>c.Request.RequestId,"refresh_expires_pending_without_tick");
var d=Fresh();d.State.Retire();d.State.Activate(owner,NewConfiguredInventoryRead.Mode);var reopened=d.State.Refresh(owner)!;
Check(reopened.RequestId>d.Request.RequestId&&!Deliver(d.State,Page(d.Request,0,rows)),"close_reopen_does_not_accept_old_request");
var empty=Fresh();Check(empty.State.Display(owner) is null,"unknown_is_not_empty");Deliver(empty.State,Page(empty.Request,0,ImmutableArray<NewInventoryReadRow>.Empty));
Check(empty.State.Display(owner) is{} confirmed&&confirmed.Entries.IsEmpty&&empty.State.Status=="Confirmed","one_verified_empty_page_means_empty");
var future=Fresh();Deliver(future.State,Page(future.Request,0,ImmutableArray<NewInventoryReadRow>.Empty,world:2));
Check(future.State.Display(owner) is null&&future.State.Status=="AwaitingWorld","future_world_snapshot_not_displayed");
Check(future.State.Display(owner with{Source=owner.Source with{WorldRevision=2}}) is not null&&future.State.Status=="Confirmed","real_owner_world_catches_up");
void Refuses(Action f,string label){bool failed=false;try{f();}catch(Exception e)when(e is InvalidDataException or System.Text.Json.JsonException){failed=true;}Check(failed,label);}
var dup=Fresh();Deliver(dup.State,Page(dup.Request,0,rows));Refuses(()=>Deliver(dup.State,Page(dup.Request,0,rows)),"duplicate_page_fails_closed");Check(dup.State.Display(owner) is null&&!dup.State.IsOpen,"duplicate_page_clears_display");
var mixed=Fresh();Deliver(mixed.State,Page(mixed.Request,0,rows));Refuses(()=>Deliver(mixed.State,Page(mixed.Request,1,rows,2,new string('b',64))),"mixed_root_pages_rejected");
var wrong=Fresh();var wrongPage=Page(wrong.Request,0,ImmutableArray<NewInventoryReadRow>.Empty);wrongPage=wrongPage with{RequestOwner=wrongPage.RequestOwner with{CharacterId="ch2"},Scope=wrongPage.Scope! with{CharacterId="ch2"}};Refuses(()=>Deliver(wrong.State,wrongPage),"request_owner_echo_cannot_change_character");
foreach(var mode in new[]{"same","higher","lower"})
{
 var s=Fresh();Deliver(s.State,Page(s.Request,0,ImmutableArray<NewInventoryReadRow>.Empty,2));var q=s.State.Refresh(owner)!;
 Refuses(()=>Deliver(s.State,Page(q,0,ImmutableArray<NewInventoryReadRow>.Empty,mode=="same"?2:mode=="higher"?3:1,mode=="same"?new string('b',64):new string('a',64))),"root_equivocation_"+mode);
}
var clockCase=Fresh();clockCase.Clock.Value=1;clockCase.State.Tick(owner);clockCase.Clock.Value=0;Refuses(()=>clockCase.State.Receive(ingress,owner,true,new byte[]{255}),"clock_regression_before_decode");
var disconnected=Fresh();Check(disconnected.State.Display(null) is null&&!disconnected.State.IsOpen,"disconnect_clears_snapshot_and_pending");
var raw=Fresh();var literal=ImmutableArray.Create(new NewInventoryReadRow("[b]opaque-not-an-item[/b]",2));Deliver(raw.State,Page(raw.Request,0,literal));Check(raw.State.Display(owner)!.Entries[0].RawKey==literal[0].RawKey,"raw_key_not_parsed_or_normalized");
var digest=Fresh();var corrupt=Page(digest.Request,0,ImmutableArray<NewInventoryReadRow>.Empty);corrupt=corrupt with{Scope=corrupt.Scope! with{InventorySha256=new string('f',64)}};Refuses(()=>Deliver(digest.State,corrupt),"whole_snapshot_digest_rejected");
var oldDisplay=Fresh();Deliver(oldDisplay.State,Page(oldDisplay.Request,0,ImmutableArray<NewInventoryReadRow>.Empty));var loading=oldDisplay.State.Refresh(owner)!;Deliver(oldDisplay.State,Page(loading,0,rows,2,new string('b',64)));oldDisplay.Clock.Value=10000;oldDisplay.State.Tick(owner);Check(oldDisplay.State.Display(owner)!.Entries.IsEmpty&&oldDisplay.State.Status=="TimedOut","partial_timeout_preserves_prior_confirmed_not_partial");
var server=Fresh();Check(server.State.Display(owner with{Source=owner.Source with{ConnectionGeneration=102}}) is null&&!server.State.IsOpen,"server_connection_change_retires");
var replaced=Fresh();Check(replaced.State.Display(owner with{Transport=new object()}) is null&&!replaced.State.IsOpen,"transport_replacement_retires");
var unnegotiated=new NewConfiguredInventoryReadClientState(new Clock());Refuses(()=>unnegotiated.Activate(owner,null),"default_off_not_negotiated");Check(!unnegotiated.IsOpen,"failed_negotiation_not_open");
var unknown=Fresh();var text=System.Text.Encoding.UTF8.GetString(NewConfiguredInventoryRead.EncodeReply(Page(unknown.Request,0,ImmutableArray<NewInventoryReadRow>.Empty)));text=text[..^1]+",\"invented\":1}";Refuses(()=>unknown.State.Receive(ingress,owner,true,System.Text.Encoding.UTF8.GetBytes(text)),"unknown_dto_field_rejected");
var oversized=Fresh();Refuses(()=>oversized.State.Receive(ingress,owner,true,new byte[NewConfiguredInventoryRead.MaximumPageBytes+1]),"incoming_page_byte_budget");
var pendingFence=Fresh();long oldWrite=pendingFence.Request.RequestId;Check(pendingFence.State.PendingRequestId==oldWrite,"pending_write_id_current");
pendingFence.Clock.Value=10000;pendingFence.State.Tick(owner);Check(pendingFence.State.PendingRequestId is null,"expired_write_id_not_current");
var newer=pendingFence.State.Refresh(owner)!;Check(pendingFence.State.PendingRequestId==newer.RequestId&&newer.RequestId!=oldWrite,"same_window_retry_retires_old_write_id");
Deliver(pendingFence.State,Page(newer,0,ImmutableArray<NewInventoryReadRow>.Empty));Check(pendingFence.State.PendingRequestId is null,"completed_read_retires_write_id");
if(checks!=43)throw new Exception("expected_43_checks");
Console.WriteLine($"RESULT {checks} PASS; cold actual client/Shared protocol sources, simulated packets, no Main/Host");
sealed class Clock:TimeProvider{public long Value;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Value;}
