using System.Collections.Immutable;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
internal static class Program
{
 private static int cases,assertions;private static FlowPump pump=null!;
 private static readonly List<NewConfiguredWorldMain> active=[];
 private static void A(bool value,string why){assertions++;if(!value)throw new InvalidDataException("inventory_equipment_stream:"+why);}
 private static NewConfiguredWorldMain New(){var c=new NewConfiguredWorldMain();active.Add(c);return c;}
 private static void Case(string name,Action action)
 {
  active.Clear();List<Exception> errors=[];
  try{action();}catch(Exception e){errors.Add(e);}
  finally{foreach(var c in active)try{c.Finish(pump);}catch(Exception e){errors.Add(e);}}
  if(errors.Count!=0)throw new AggregateException(name,errors);
  A(pump.Errors.Count==0,"owner pump has no posted async-void errors");
  A(active.All(c=>c.Callbacks==0&&c.Barrier.IsCompletedSuccessfully),"real callback scopes disposed");
  cases++;Console.WriteLine("CASE "+name+" PASS");
 }
 private static void Drain(NewConfiguredWorldMain c)=>pump.DrainAll(c);
 private static void WaitWrites(NewConfiguredWorldMain c,int count)=>pump.DrainUntil(()=>c.Writes.Count>=count);
 private static StreamWrite Last(NewConfiguredWorldMain c)=>c.Writes.Last();
 private static void Receive(NewConfiguredWorldMain c,int count=1)
 {
  pump.DrainUntil(()=>c.Transport.Incoming.Count>=count);
  for(int i=0;i<count;i++)A(c.DispatchOne()==ReceiveQueueStatus.Packet,"real queue admits one stamped packet");
  Drain(c);
 }
 private static void ReadReply(NewConfiguredWorldMain c,StreamWrite w,bool equipped=false,long revision=7,char root='c',char receipt='b')
 {A(w.Written,"actual stream write completed before server reply");c.ReplyGear(w,c.GearReply(w.Gear!,snapshot:c.Snapshot(w.Gear!,equipped,revision,root,receipt)));Receive(c);}
 private static NewConfiguredWorldMain Ready()
 {
  var c=New();c.OpenBag();var bag=Last(c);c.ReplyBag(bag);Receive(c);
  A(c.Bag.Status=="Confirmed"&&c.GearRequests.Count==1,"real inventory frame confirms and sends background read");
  ReadReply(c,Last(c));c.BagView.BagCallback()();ReadReply(c,Last(c));
  A(c.View.CanReturn&&c.Gear.Last?.Equipped==false&&!c.Bag.IsOpen,"real entry opens confirmed equipment");return c;
 }
 private static void Prompt(NewConfiguredWorldMain c)
 {
  c.View.Prepare!(NewTrainingEquipmentAction.Equip);var w=Last(c);
  A(w.Gear?.Operation==NewTrainingEquipmentOperation.Prepare,"prepare passed through real writer");
  c.ReplyGear(w,c.GearReply(w.Gear!,"prepared",c.Gear.Last,new(Guid.Parse("12345678-1234-5678-9abc-def012345678"),NewTrainingEquipmentAction.Equip,10000,NewTrainingEquipmentProtocol.Notice)));Receive(c);
  A(c.View.CanConfirm&&!c.View.CanReturn,"prepared capability controls actual callback");
 }
 private static StreamWrite Confirm(NewConfiguredWorldMain c)
 {Prompt(c);c.View.Confirm!();var w=Last(c);A(w.Gear?.Operation==NewTrainingEquipmentOperation.Confirm&&c.Gear.ConfirmPending,"one real confirm write");return w;}
 private static void Commit(NewConfiguredWorldMain c,StreamWrite w)
 {c.ReplyGear(w,c.GearReply(w.Gear!,"committed",c.Snapshot(w.Gear!,true,8,'d','e')));Receive(c);}
 private static void FinishReturn(NewConfiguredWorldMain c,StreamWrite cancel,StreamWrite bag,bool equipped=false,long revision=7,char root='c',char receipt='b')
 {
  c.ReplyGear(cancel,c.GearReply(cancel.Gear!,"cancelled",c.Snapshot(cancel.Gear!,equipped,revision,root,receipt)));Receive(c);
  c.ReplyBag(bag,revision,root);Receive(c);ReadReply(c,Last(c),equipped,revision,root,receipt);
 }
 internal static void Run(string[] args)
 {
  RuntimeIdentity.Verify(args,"InventoryEquipmentStreamDriver",typeof(NewConfiguredInventoryReadClientState),typeof(GameConnection));
  var golden=Golden14.Build();Golden14.Compare(Golden14.Read(args[3]),golden);Golden14.DecodeEvery(golden,"stream-real-shared");
  using var context=new FlowPump();pump=context;
  Case("real_frames_inventory_equip_return_readonly_join",()=>{
   var c=Ready();var confirm=Confirm(c);Commit(c,confirm);c.View.Back!();var cancel=c.Writes[^2];var bag=c.Writes[^1];
   A(cancel.Gear?.Operation==NewTrainingEquipmentOperation.Cancel&&bag.Bag is not null,"return creates separate actual framed requests");
   A(c.Readout() is null,"commit cannot synthesize fresh bag");FinishReturn(c,cancel,bag,true,8,'d','e');
   A(c.Readout() is{Equipped:true,StoreRevision:8}&&c.Gear.Last?.OwnedQuantity==1,"matching readonly snapshots retain one owned item");
   A(c.StampedPackets==c.AdmittedPackets&&c.StampedPackets>=8,"all responses traversed real reader provenance");
  });
  Case("actual_send_lock_queues_cancel_before_return_inventory",()=>{
   var c=Ready();int before=c.Writes.Count;var held=c.Stream.Plan(hold:true);c.View.Back!();
   A(held.Entered.Task.IsCompleted&&c.Writes.Count==before+1&&c.Callbacks==2,"cancel holds real semaphore and bag waits without entering stream");
   A(c.Bag.Loading&&!c.Gear.IsOpen,"UI return did not imply read completion");held.Release();WaitWrites(c,before+2);Drain(c);
   var cancel=c.Writes[^2];var bag=c.Writes[^1];A(cancel.Number<bag.Number&&cancel.Written&&bag.Written,"real serial writes finish in callback order");
   FinishReturn(c,cancel,bag);A(c.Readout() is{Equipped:false},"queued read finishes same-root view");
  });
  Case("partial_frame_and_inventory_pages_require_complete_read",()=>{
   var c=New();c.OpenBag();var bag=Last(c);
   var rows=Enumerable.Range(0,64).Select(i=>new NewInventoryReadRow("synthetic-"+i.ToString("D3"),1)).Append(new(NewTrainingEquipmentProtocol.RawKey,1)).OrderBy(r=>r.RawKey,StringComparer.Ordinal).ToImmutableArray();
   var pages=c.BagReplies(bag.Bag!,rows:rows);A(pages.Length==2,"actual inventory codec emits two pages");
   var frame=bag.ReplyFrame(new(NewConfiguredInventoryRead.Reply,NewConfiguredInventoryRead.EncodeReply(pages[0])));int readCalls=c.Stream.ReadCalls;
   c.Stream.Feed(frame.AsSpan(0,2));pump.DrainUntil(()=>c.Stream.ReadCalls>=readCalls+2);
   A(c.Transport.Incoming.IsEmpty&&c.Bag.ReceivedPages==0,"partial header cannot mint packet or page");
   c.Stream.Feed(frame.AsSpan(2));Receive(c);A(c.Bag.Loading&&c.Bag.ReceivedPages==1&&c.GearRequests.Count==0,"first page is not full snapshot");
   c.BagView.BagCallback()();A(!c.Gear.IsOpen,"partial inventory blocks entry");c.ReplyBagPage(bag,pages[1],true);Receive(c);
   A(c.Bag.Status=="Confirmed"&&c.GearRequests.Count==1,"actual completed pages issue one background read");
  });
  Case("actual_confirm_write_failure_retires_reader_and_keeps_mutation",()=>{
   var c=Ready();Prompt(c);int reader=c.Lease.ReceiveGeneration;var stream=c.Stream;c.Stream.Plan(fail:true);c.View.Confirm!();Drain(c);
   A(!c.Transport.Connected&&stream.WasDisposed&&c.Lease.ReceiveGeneration!=reader,"real write IOException retires generation");
   A(c.Gear.MutationPending,"retired-reader continuation does not invent confirmed failure receipt");c.Refresh();
   A(!c.Gear.IsOpen&&c.Gear.MutationPending,"owner retirement closes view without allowing retry");
   c.Clock.Milliseconds=30000;c.Refresh();A(c.Gear.OutcomeUnknown,"real mutation deadline keeps result unknown");
   A(c.GearRequests.Count(q=>q.Operation==NewTrainingEquipmentOperation.Confirm)==1,"no confirm replay");
  });
  Case("actual_inventory_write_failure_retires_in_final_render",()=>{
   var c=New();c.Stream.Plan(fail:true);c.OpenBag();Drain(c);
   A(!c.Transport.Connected&&!c.Bag.IsOpen&&c.Bag.Status=="Unknown","real finally Render observes null owner and retires read");c.Refresh();
   A(!c.Bag.IsOpen&&c.GearRequests.Count==0,"owner refresh cannot revive failed inventory or issue background request");
  });
  Case("close_reopen_inventory_uses_real_queued_writes",()=>{
   var c=New();var held=c.Stream.Plan(hold:true);c.OpenBag();var old=Last(c);c.CloseBag();c.OpenBag();
   A(c.Writes.Count==1&&c.Callbacks==2,"new bag send queues behind old held write");held.Release();WaitWrites(c,2);Drain(c);var current=Last(c);
   c.ReplyBag(old);Receive(c);A(c.Bag.Loading&&c.Bag.PendingRequestId==current.Bag!.RequestId&&c.GearRequests.Count==0,"old framed reply cannot settle new request");
   c.ReplyBag(current);Receive(c);ReadReply(c,Last(c));A(c.Bag.Status=="Confirmed"&&c.Readout() is not null,"new request survives old continuation and reply");
  });
  Case("retired_writer_cannot_poison_new_reader_same_connection",()=>{
   var c=New();var oldStream=c.Stream;var held=oldStream.Plan(hold:true,fail:true,ignoreWriteCancellation:true);c.OpenBag();int oldReader=c.Lease.ReceiveGeneration;
   c.AttachStream(new());c.Refresh();c.OpenBag();A(c.Stream.Writes.IsEmpty&&c.Callbacks==2,"replacement generation still waits for shared real semaphore");
   held.Release();WaitWrites(c,2);Drain(c);var fresh=Last(c);
   A(c.Transport.Connected&&c.Lease.ReceiveGeneration!=oldReader&&oldStream.WasDisposed,"old IOException cannot close new reader");
   A(c.Bag.Loading&&c.Bag.PendingRequestId==fresh.Bag!.RequestId,"old continuation cannot retire fresh bag");c.ReplyBag(fresh);Receive(c);
   A(c.Bag.Status=="Confirmed"&&c.GearRequests.Count==0,"bag succeeds but equipment stays unauthenticated for new reader");
  });
  Case("retired_connection_writer_does_not_touch_replacement_owner",()=>{
   var c=New();var old=c.Transport;var held=c.Stream.Plan(hold:true,fail:true,ignoreWriteCancellation:true);c.OpenBag();c.ReplaceConnection();c.Refresh();c.OpenBag();var fresh=Last(c);
   A(!ReferenceEquals(old,c.Transport)&&fresh.Written,"different facade has independent send lock");c.SetStatus("replacement-owner");held.Release();Drain(c);
   A(c.Transport.Connected&&c.Bag.Loading&&c.Status=="replacement-owner","old facade failure cannot change replacement status or pending read");
   c.ReplyBag(fresh);Receive(c);A(c.Bag.Status=="Confirmed"&&c.GearRequests.Count==0,"replacement inventory read remains readonly without forged gear authentication");
  });
  Case("local_owner_change_before_real_send_continuation",()=>{
   var c=New();var held=c.Stream.Plan(hold:true);c.OpenBag();c.Boundary(1);c.Refresh();c.SetStatus("local-owner-changed");held.Release();Drain(c);
   A(c.Transport.Connected&&!c.Bag.IsOpen&&c.Status=="local-owner-changed","actual successful old send does not revive old local owner");
  });
  Case("typed_death_rejection_traverses_actual_read_loop",()=>{
   var c=Ready();var confirm=Confirm(c);c.Boundary(7);c.Refresh();var q=confirm.Gear!;
   A(!c.Gear.IsOpen&&c.Gear.MutationPending&&c.Owner is null,"death closes actions but retains same-session flight");
   c.ReplyGear(confirm,new(1,q.Mode,q.RequestId,false,"Rejected:player_dead",c.Snapshot(q,false,8,'d','b')));Receive(c);
   A(!c.Gear.MutationPending&&!c.Gear.OutcomeUnknown,"stamped typed reply settles dead-view flight");
  });
  Case("late_commit_frame_does_not_clear_real_unknown",()=>{
   var c=Ready();var confirm=Confirm(c);c.Clock.Milliseconds=30000;c.Refresh();A(c.Gear.OutcomeUnknown,"deadline marks unknown before delayed receipt");
   Commit(c,confirm);A(c.Gear.OutcomeUnknown&&!c.Gear.MutationPending,"timely server commit delivered late cannot unlock session");
   int before=c.Writes.Count;c.View.Back!();A(c.Writes.Count==before&&!c.Bag.IsOpen,"late result cannot enable return shortcut");
  });
  Case("actual_read_io_error_closes_admission_of_queued_reply",()=>{
   var c=New();c.OpenBag();c.ReplyBag(Last(c));pump.DrainUntil(()=>c.Transport.Incoming.Count==1);var ended=c.ReaderEnded;c.Stream.FailRead();
   pump.DrainUntil(()=>ended.IsCompleted);A(ended.IsCompletedSuccessfully&&!c.Transport.Connected,"actual read finally completes after stream IOException");
   A(c.DispatchOne()==ReceiveQueueStatus.Closed&&c.AdmittedPackets==0,"queued response cannot bypass real closed admission");c.Refresh();
   A(!c.Bag.IsOpen&&c.GearRequests.Count==0,"closed read cannot create background equipment request");
  });
  Case("actual_replacement_discards_old_reader_queue",()=>{
   var c=New();c.OpenBag();c.ReplyBag(Last(c));pump.DrainUntil(()=>c.Transport.Incoming.Count==1);int oldReader=c.Lease.ReceiveGeneration;
   c.AttachStream(new());A(c.Transport.Incoming.IsEmpty&&c.Transport.TakeIncoming(out _,oldReader)==ReceiveQueueStatus.OwnerChanged,"real replacement clears queued old frames and rejects old lease");
   c.Refresh();A(!c.Bag.IsOpen&&c.GearRequests.Count==0,"no direct retired-reader injection into Main");
  });
  Case("owned_stream_graceful_is_unsupported_not_fake_fin",()=>{
   var c=Ready();int count=c.Writes.Count;c.CloseGracefullyForCheck(pump);Drain(c);c.Refresh();
   A(!c.Transport.Connected&&!c.Gear.IsOpen&&c.Writes.Count==count,"Unsupported close retires actual owner without extra business write or FIN claim");
  });
  A(cases==14&&args[2]=="stream"&&args[4]=="none","exact stream suite scope");
  Console.WriteLine($"PASS inventory equipment actual stream: {cases} cases, {assertions} assertions; real GameConnection frame/write/reader paths and Main excerpts; controlled memory Stream and UI/owner/admission/server doubles; no TCP/Godot/full Main/Host/Store/schema22 proof.");
  Console.WriteLine($"PASS default14 Golden v2: {Checks.Count} real wire assertions; no gameplay runtime.");
 }
}
