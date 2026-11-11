using System.Collections.Immutable;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Client.Networking;
using Jianxia2.Shared.ConfiguredWorld;
internal static class Program
{
 private static int cases,assertions;private static FlowPump pump=null!;
 private static void A(bool value,string why){assertions++;if(!value)throw new InvalidDataException("inventory_equipment_flow:"+why);}
 private static void Case(string name,Action action){action();A(pump.Errors.Count==0,"no posted async-void fault");cases++;Console.WriteLine("CASE "+name+" PASS");}
 private static void Drain(NewConfiguredWorldMain c){c.FinishWrites();pump.DrainAll(c);A(c.Callbacks==0&&c.Barrier.IsCompletedSuccessfully,"all real callback scopes disposed");}
 private static ControlledWrite Last(NewConfiguredWorldMain c)=>c.Writes.Last();
 private static void ReplyRead(NewConfiguredWorldMain c,ControlledWrite w,bool equipped=false,long revision=7,char root='c',char receipt='b')
 {if(!w.Written)w.WriteSuccessfully();c.ReplyGear(w,c.GearReply(w.Gear!,snapshot:c.Snapshot(w.Gear!,equipped,revision,root,receipt)));}
 private static NewConfiguredWorldMain Ready()
 {
  var c=new NewConfiguredWorldMain();c.OpenBag();var bag=Last(c);bag.WriteSuccessfully();c.ReplyBag(bag);
  A(c.Bag.Status=="Confirmed"&&c.GearRequests.Count==1&&!c.Gear.IsOpen,"confirmed bag launches one background read");
  ReplyRead(c,Last(c));Drain(c);c.BagView.BagCallback()();var read=Last(c);
  A(!c.Bag.IsOpen&&c.Gear.IsOpen&&read.Gear?.Operation==NewTrainingEquipmentOperation.Read,"real bag callback closes bag and opens gear");
  ReplyRead(c,read);Drain(c);A(c.View.CanReturn&&c.Gear.Last?.Equipped==false,"settled gear can return");return c;
 }
 private static ControlledWrite Prompt(NewConfiguredWorldMain c)
 {
  c.View.Prepare!(NewTrainingEquipmentAction.Equip);var w=Last(c);A(w.Gear?.Operation==NewTrainingEquipmentOperation.Prepare,"actual prepare callback");
  w.WriteSuccessfully();c.ReplyGear(w,c.GearReply(w.Gear!,"prepared",c.Gear.Last,new(Guid.Parse("12345678-1234-5678-9abc-def012345678"),NewTrainingEquipmentAction.Equip,10000,NewTrainingEquipmentProtocol.Notice)));
  Drain(c);A(c.View.CanConfirm&&!c.View.CanReturn,"prompt blocks return");return w;
 }
 private static ControlledWrite Confirm(NewConfiguredWorldMain c)
 {Prompt(c);c.View.Confirm!();var w=Last(c);A(w.Gear?.Operation==NewTrainingEquipmentOperation.Confirm&&c.Gear.ConfirmPending,"actual confirm issued");w.WriteSuccessfully();return w;}
 private static void Commit(NewConfiguredWorldMain c,ControlledWrite w)=>c.ReplyGear(w,c.GearReply(w.Gear!,"committed",c.Snapshot(w.Gear!,true,8,'d','e')));
 private static (ControlledWrite Cancel,ControlledWrite Bag) Return(NewConfiguredWorldMain c)
 {
  int before=c.Writes.Count;c.View.Back!();A(c.Writes.Count==before+2&&c.Bag.Loading&&!c.Gear.IsOpen,"return sends cancel then fresh bag read");
  var cancel=c.Writes[^2];var bag=c.Writes[^1];A(cancel.Gear?.Operation==NewTrainingEquipmentOperation.Cancel&&bag.Bag is not null,"separate request operations");return(cancel,bag);
 }
 private static void CancelReply(NewConfiguredWorldMain c,ControlledWrite w,bool equipped=false,long revision=7,char root='c',char receipt='b')
 {w.WriteSuccessfully();c.ReplyGear(w,c.GearReply(w.Gear!,"cancelled",c.Snapshot(w.Gear!,equipped,revision,root,receipt)));}
 private static void FinishReturn(NewConfiguredWorldMain c,ControlledWrite cancel,ControlledWrite bag,bool equipped=false,long revision=7,char root='c',char receipt='b')
 {
  CancelReply(c,cancel,equipped,revision,root,receipt);bag.WriteSuccessfully();c.ReplyBag(bag,revision,root);
  A(Last(c).Gear?.Operation==NewTrainingEquipmentOperation.Read,"return bag confirmation issues background read");
  ReplyRead(c,Last(c),equipped,revision,root,receipt);Drain(c);
 }
 internal static void Run(string[] args)
 {
  RuntimeIdentity.Verify(args,"InventoryEquipmentFlowDriver",typeof(NewConfiguredInventoryReadClientState),typeof(NewConfiguredWorldMain));
  var golden=Golden14.Build();Golden14.Compare(Golden14.Read(args[3]),golden);Golden14.DecodeEvery(golden,"flow-real-shared");
  using var context=new FlowPump();pump=context;
  Case("bag_equip_confirm_return_fresh_root",()=>{
   var c=Ready();var commit=Confirm(c);Commit(c,commit);Drain(c);
   A(c.Gear.Last?.Equipped==true&&c.Gear.Last.OwnedQuantity==1,"equip changes state not ownership quantity");
   var (cancel,bag)=Return(c);A(c.Readout() is null,"retired bag is not inferred from commit reply");
   FinishReturn(c,cancel,bag,true,8,'d','e');var joined=c.Readout();
   A(joined is{Equipped:true,StoreRevision:8}&&c.Bag.Status=="Confirmed"&&!c.Gear.OutcomeUnknown,"confirmed same-root readonly view");
   A(c.GearRequests.Count(q=>q.Operation==NewTrainingEquipmentOperation.Confirm)==1,"no retry or second equip");
  });
  Case("background_read_superseded_before_send_continuations",()=>{
   var c=new NewConfiguredWorldMain();c.OpenBag();var bag=Last(c);bag.WriteSuccessfully();c.ReplyBag(bag);var background=Last(c);background.WriteSuccessfully();
   c.BagView.BagCallback()();var visible=Last(c);visible.WriteSuccessfully();A(c.Callbacks==3,"three actual send continuations can remain queued");
   c.ReplyGear(background,c.GearReply(background.Gear!));A(c.Gear.Last is null&&c.Gear.Pending,"old background reply not adopted by newer view");
   c.ReplyGear(visible,c.GearReply(visible.Gear!));Drain(c);A(c.Gear.IsOpen&&c.Gear.Last is not null&&!c.Gear.OutcomeUnknown,"current read settles without old continuation damage");
  });
  Case("committed_reply_then_return_before_send_continuation",()=>{
   var c=Ready();var commit=Confirm(c);Commit(c,commit);A(c.Callbacks==1&&!c.Gear.Pending,"reply settled while actual confirm continuation is queued");
   var (cancel,bag)=Return(c);A(c.Callbacks==3,"return tracks cancel plus readonly read alongside old confirm");
   FinishReturn(c,cancel,bag,true,8,'d','e');A(c.Readout()?.Equipped==true&&c.Bag.IsOpen,"old confirm continuation cannot close returned bag");
  });
  Case("prepared_prompt_requires_close_not_return",()=>{
   var c=Ready();Prompt(c);var oldConfirm=c.View.Confirm!;int before=c.Writes.Count;c.View.Back!();A(c.Writes.Count==before&&!c.Bag.IsOpen,"back cannot bypass prepared capability");
   c.CloseGear();var cancel=Last(c);c.OpenBag();var bag=Last(c);oldConfirm();A(c.Writes.Count==before+2&&!c.Gear.ConfirmPending,"stale confirm closure cannot execute after close");
   FinishReturn(c,cancel,bag);A(c.Readout()?.Equipped==false,"explicit cancel leaves item unequipped");
  });
  Case("close_inflight_confirm_then_readonly_bag",()=>{
   var c=Ready();var confirm=Confirm(c);int before=c.Writes.Count;c.CloseGear();A(c.Writes.Count==before&&c.Gear.MutationPending,"close retains mutation without cancel");
   c.OpenBag();var bag=Last(c);bag.WriteSuccessfully();c.DirectBagAction();A(c.GearRequests.Count(q=>q.Operation==NewTrainingEquipmentOperation.Confirm)==1&&!c.Gear.IsOpen,"new bag cannot reopen mutation view");
   Commit(c,confirm);c.ReplyBag(bag,8,'d');ReplyRead(c,Last(c),true,8,'d','e');Drain(c);
   A(!c.Gear.MutationPending&&!c.Gear.OutcomeUnknown&&c.Readout()?.Equipped==true,"closed view receipt settles then readonly bag joins");
  });
  Case("timeout_unknown_survives_returned_bag_and_late_commit",()=>{
   var c=Ready();var confirm=Confirm(c);Drain(c);c.Clock.Milliseconds=30000;c.Refresh();A(c.Gear.OutcomeUnknown,"real 30-second mutation timeout");
   c.CloseGear();c.OpenBag();var bag=Last(c);bag.WriteSuccessfully();Commit(c,confirm);c.ReplyBag(bag,8,'d');Drain(c);
   A(c.Bag.Status=="Confirmed"&&c.Readout() is null&&c.Gear.OutcomeUnknown,"readonly confirmation cannot unlock unknown");
   int before=c.Writes.Count;c.BagView.BagCallback()();c.ExplicitRefresh();A(c.Writes.Count==before&&!c.Gear.IsOpen,"entry and explicit training refresh remain blocked");
  });
  Case("death_rejection_settles_closed_confirm_without_unknown",()=>{
   var c=Ready();var confirm=Confirm(c);c.Boundary(7);c.Refresh();A(!c.Gear.IsOpen&&c.Gear.MutationPending&&c.Owner is null,"death retires action view but retains correlation");
   var q=confirm.Gear!;c.ReplyGear(confirm,new(1,q.Mode,q.RequestId,false,"Rejected:player_dead",c.Snapshot(q,false,8,'d','b')));Drain(c);
   A(!c.Gear.MutationPending&&!c.Gear.OutcomeUnknown,"same-life typed death rejection settles request");
   int before=c.Writes.Count;c.OpenBag();A(c.Writes.Count==before&&!c.Bag.IsOpen,"default14 dead owner cannot open bag");
  });
  Case("death_during_return_read_retires_bag_without_background",()=>{
   var c=Ready();var (cancel,bag)=Return(c);CancelReply(c,cancel);bag.WriteSuccessfully();var lease=c.Lease;c.Boundary(7);c.Refresh();int before=c.Writes.Count;
   c.ReplyBag(bag,lease:lease);Drain(c);A(!c.Bag.IsOpen&&c.Bag.Status=="Unknown"&&c.Writes.Count==before&&c.Readout() is null,"dead owner drops pending read and sends no training read");
  });
  Case("close_reopen_bag_before_old_send_continuation",()=>{
   var c=new NewConfiguredWorldMain();c.OpenBag();var old=Last(c);old.WriteSuccessfully();c.CloseBag();c.OpenBag();var current=Last(c);current.WriteSuccessfully();
   c.ReplyBag(old);A(c.Bag.Loading&&c.Bag.PendingRequestId==current.Bag!.RequestId&&c.GearRequests.Count==0,"old reply cannot confirm new bag request");
   c.ReplyBag(current);ReplyRead(c,Last(c));Drain(c);A(c.Bag.Status=="Confirmed"&&c.Readout() is not null,"current bag survives both queued continuations");
  });
  Case("owner_boundaries_retire_return_read_before_continuation",()=>{
   foreach(int kind in new[]{0,1,2,3,4,5,6}){
    var c=Ready();var (cancel,bag)=Return(c);CancelReply(c,cancel);bag.WriteSuccessfully();c.Boundary(kind);c.Refresh();c.SetStatus("new-owner-boundary");Drain(c);
    A(!c.Bag.IsOpen&&c.Readout() is null&&c.Status=="new-owner-boundary","old send continuation cannot restore retired owner "+kind);
    // No impossible delivery from a retired reader is injected; this covers queued send completion.
   }
  });
  Case("multipart_bag_only_starts_equipment_read_after_completion",()=>{
   var c=new NewConfiguredWorldMain();c.OpenBag();var bag=Last(c);bag.WriteSuccessfully();
   var rows=Enumerable.Range(0,64).Select(i=>new NewInventoryReadRow("synthetic-"+i.ToString("D3"),1)).Append(new(NewTrainingEquipmentProtocol.RawKey,1)).OrderBy(r=>r.RawKey,StringComparer.Ordinal).ToImmutableArray();
   var replies=c.BagReplies(bag.Bag!,rows:rows);A(replies.Length==2,"two valid protocol pages");c.ReplyBagPage(bag,replies[0],false);c.BagView.BagCallback()();
   A(c.Bag.Loading&&c.GearRequests.Count==0&&!c.Gear.IsOpen,"partial rows cannot open equipment");c.ReplyBagPage(bag,replies[1],true);Drain(c);
   A(c.Bag.Status=="Confirmed"&&c.GearRequests.Count==1&&c.Gear.Pending,"complete snapshot starts exactly one background read");
  });
  Case("background_pending_blocks_refresh_but_open_supersedes",()=>{
   var c=new NewConfiguredWorldMain();c.OpenBag();var bag=Last(c);bag.WriteSuccessfully();c.ReplyBag(bag);var background=Last(c);background.WriteSuccessfully();int before=c.Writes.Count;
   c.ExplicitRefresh();A(c.Writes.Count==before,"explicit refresh cannot overlap pending training read");c.BagView.BagCallback()();var opened=Last(c);opened.WriteSuccessfully();
   A(c.Writes.Count==before+1&&opened.Gear?.Operation==NewTrainingEquipmentOperation.Read,"opening gear deliberately supersedes old read");
   c.ReplyGear(background,c.GearReply(background.Gear!));c.ReplyGear(opened,c.GearReply(opened.Gear!));Drain(c);A(c.Gear.IsOpen&&!c.Gear.Faulted,"ordinary open settles new read");
  });
  Case("receive_checks_independent_bag_and_mutation_deadlines",()=>{
   var c=Ready();var confirm=Confirm(c);c.CloseGear();c.OpenBag();var bag=Last(c);bag.WriteSuccessfully();c.Clock.Milliseconds=30000;
   Commit(c,confirm);c.ReplyBag(bag,8,'d');Drain(c);
   A(c.Gear.OutcomeUnknown&&c.Bag.Status=="TimedOut"&&c.Readout() is null,"without Tick both receive paths enforce their own deadlines");
   int before=c.Writes.Count;c.ExplicitRefresh();A(c.Writes.Count==before,"unknown blocks coupled refresh");c.CloseBag();c.OpenBag();var fresh=Last(c);fresh.WriteSuccessfully();c.ReplyBag(fresh,8,'d');Drain(c);
   A(c.Bag.Status=="Confirmed"&&c.Gear.OutcomeUnknown&&c.Readout() is null,"explicit new readonly window still cannot unlock mutation");
  });
  A(cases==13&&args[2]=="flow"&&args[4]=="none","exact limited suite");
  Console.WriteLine($"PASS inventory equipment cross-request flow: {cases} cases, {assertions} assertions; real reducers and exact Main async/return excerpts, FIFO successful-write/TCS and UI/owner/pump doubles; no complete Main/Host/Store/Godot/TCP proof.");
  Console.WriteLine($"PASS default14 Golden v2: {Checks.Count} real wire assertions; no gameplay runtime.");
 }
}
