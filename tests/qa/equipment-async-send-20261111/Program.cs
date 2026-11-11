using Jianxia2.Client.Business;
using Jianxia2.Client.Networking;
using Jianxia2.Shared.ConfiguredWorld;
internal static class Program
{
 private static VoidPump pump=null!;private static int cases,assertions;
 private static void A(bool value,string name){assertions++;if(!value)throw new InvalidDataException("equipment_send:"+name);}
 private static void Case(string name,Action test){test();A(pump.Outstanding==0&&pump.Errors.Count==0,"case has no lost async work");cases++;Console.WriteLine("CASE "+name+" PASS");}
 private static void End(NewConfiguredWorldMain c){pump.DrainTo();A(c.Callbacks==0&&c.Barrier.IsCompletedSuccessfully,"actual scopes disposed");}
 private static ControlledWrite Last(NewConfiguredWorldMain c)=>c.Transport.Writes.Last();
 private static void Written(NewConfiguredWorldMain c,ControlledWrite? w=null){(w??Last(c)).Complete(GameConnection.BinaryWriteOutcome.SocketWriteCompleted);End(c);}
 private static NewConfiguredWorldMain Ready()
 {var c=new NewConfiguredWorldMain();var q=c.Open();Written(c);A(c.Deliver(c.Reply(q)),"real state reply visible");return c;}
 private static ControlledWrite Preparing(NewConfiguredWorldMain c){c.Click("Equip");var w=Last(c);A(w.Request.Operation==NewTrainingEquipmentOperation.Prepare&&c.State.MutationPending,"real prepare from UI");return w;}
 private static ControlledWrite Confirming(NewConfiguredWorldMain c)
 {var p=Preparing(c);Written(c,p);A(c.Deliver(c.Prepared(p.Request)),"real prompt reply");c.Click("Confirm");var w=Last(c);A(w.Request.Operation==NewTrainingEquipmentOperation.Confirm&&c.State.ConfirmPending,"real confirm from UI");return w;}
 private static void Locked(NewConfiguredWorldMain c)
 {A(c.State.OutcomeUnknown&&!c.State.IsOpen&&!c.View.Visible&&c.View.DelegatesCleared,"mutation failure closes exact UI and locks session");A(c.Status==NewTrainingSendFailureNotice.Describe(true),"real unknown guidance");A(c.State.VerifiedSnapshot is null,"unknown cannot certify snapshot");}
 private static void ExpectedError<T>(NewConfiguredWorldMain c)where T:Exception
 {End(c);A(pump.Errors.Count==1&&pump.Errors[0] is T,"exact async-void posted exception");pump.Errors.Clear();}
 internal static void Run(string[] args)
 {
  RuntimeIdentity.Verify(args,"EquipmentSendDriver",typeof(NewTrainingEquipmentClientState),typeof(NewConfiguredWorldMain),typeof(Jianxia2.Client.UI.NewTrainingEquipmentView));
  var golden=Golden14.Build();Golden14.Compare(Golden14.Read(args[3]),golden);Golden14.DecodeEvery(golden,"equipment-send-real-shared");
  using var context=new VoidPump();pump=context;
  Case("read_success_waits_for_reply",()=>{
   var c=new NewConfiguredWorldMain();var q=c.Open();A(c.State.Pending&&c.View.Visible&&c.Callbacks==1&&pump.Outstanding==1,"exact async void remains outstanding");A(c.View.FindButton("NewTrainingEquipmentRead").Disabled,"real Present disables duplicate read");Written(c);A(c.State.Pending&&c.State.Last is null,"socket success is not business success");A(c.Deliver(c.Reply(q))&&!c.State.Pending,"real read reply settles");A(!c.View.FindButton("NewTrainingEquipmentRead").Disabled&&c.View.Body.Contains("总持有 1"),"actual Present binds read and confirmed text");
  });
  Case("all_five_stable_reader_outcomes",()=>{
   foreach(var outcome in Enum.GetValues<GameConnection.BinaryWriteOutcome>()){
    var c=new NewConfiguredWorldMain();c.Open();Last(c).Complete(outcome);End(c);
    if(outcome==GameConnection.BinaryWriteOutcome.SocketWriteCompleted)A(c.State.Pending&&c.View.Visible,"success retains flight");
    else A(!c.State.OutcomeUnknown&&!c.State.IsOpen&&!c.View.Visible&&c.View.DelegatesCleared&&c.Status==NewTrainingSendFailureNotice.Describe(false),"read failure is not mutation unknown");
   }
  });
  Case("prepare_failure_locks",()=>{
   foreach(var outcome in Enum.GetValues<GameConnection.BinaryWriteOutcome>().Where(x=>x!=GameConnection.BinaryWriteOutcome.SocketWriteCompleted)){
    var c=Ready();Preparing(c).Complete(outcome);End(c);Locked(c);A(c.State.MutationPending,"prepare flight retained for reconciliation");
   }
  });
  Case("confirm_failure_locks",()=>{
   foreach(var outcome in Enum.GetValues<GameConnection.BinaryWriteOutcome>().Where(x=>x!=GameConnection.BinaryWriteOutcome.SocketWriteCompleted)){
    var c=Ready();Confirming(c).Complete(outcome);End(c);Locked(c);A(c.State.ConfirmPending,"confirm flight retained");
   }
  });
  Case("reader_retired_before_writefailed",()=>{
   var c=Ready();var w=Preparing(c);c.SetStatus("old-reader");c.Change(2);c.Change(3);w.Complete(GameConnection.BinaryWriteOutcome.WriteFailed);End(c);
   A(!c.State.OutcomeUnknown&&c.State.MutationPending&&c.Status=="old-reader","reader return happens before TransportFailed");
   c.Refresh();A(!c.State.IsOpen&&!c.View.Visible&&c.View.DelegatesCleared,"actual Tick/Present retires changed reader");c.Clock.Milliseconds=30000;c.Refresh();A(c.State.OutcomeUnknown,"real unresolved mutation deadline still locks");
  });
  Case("same_reader_disconnected_failure",()=>{var c=Ready();var w=Preparing(c);c.Change(3);w.Complete(GameConnection.BinaryWriteOutcome.WriteFailed);End(c);Locked(c);});
  Case("closed_reopened_old_read_failure",()=>{
   var c=new NewConfiguredWorldMain();c.Open();var first=Last(c);c.Close(false);var q=c.Open();var next=Last(c);c.SetStatus("new-read");first.Complete(GameConnection.BinaryWriteOutcome.WriteFailed);pump.DrainTo(1);
   A(c.State.IsOpen&&c.State.Pending&&c.Status=="new-read"&&c.View.Visible,"removed old read cannot retire new view");Written(c,next);A(c.Deliver(c.Reply(q)),"new read still settles");
  });
  Case("old_cancel_failure_after_reopen",()=>{
   var c=Ready();c.Close();var cancel=Last(c);A(cancel.Request.Operation==NewTrainingEquipmentOperation.Cancel,"real Close issues Cancel");var q=c.Open();var current=Last(c);int hides=c.View.Hides;c.SetStatus("new-window");cancel.Complete(GameConnection.BinaryWriteOutcome.Closing);pump.DrainTo(1);
   A(c.View.Visible&&c.View.Hides==hides&&c.Status=="new-window"&&!c.State.OutcomeUnknown,"old cancel flight removed");Written(c,current);c.Deliver(c.Reply(q));
  });
  Case("closed_prepare_retains_mutation",()=>{var c=Ready();var w=Preparing(c);c.Close();A(c.Transport.Writes.Last()==w&&!c.State.IsOpen&&c.State.MutationPending,"close retains mutation without Cancel");w.Complete(GameConnection.BinaryWriteOutcome.WriteFailed);End(c);Locked(c);});
  Case("dead_confirm_retains_mutation",()=>{var c=Ready();var w=Confirming(c);c.Change(4);c.Refresh();A(!c.State.IsOpen&&!c.View.Visible&&c.State.ConfirmPending,"null action context closes UI but preserves confirm");w.Complete(GameConnection.BinaryWriteOutcome.WriteFailed);End(c);Locked(c);});
  Case("prepare_reply_then_confirm_before_old_fault",()=>{
   var c=Ready();var first=Preparing(c);A(c.Deliver(c.Prepared(first.Request)),"synthetic early prepare reply");c.Click("Confirm");var current=Last(c);first.Fail(new IOException("synthetic late prepare fault"));pump.DrainTo(1);
   A(!c.State.OutcomeUnknown&&c.State.ConfirmPending&&c.View.Visible,"removed prepare cannot poison newer confirm");Written(c,current);A(c.Deliver(c.Committed(current.Request))&&c.State.Last!.Equipped,"current confirm settles");
  });
  Case("confirm_reply_before_send_fault",()=>{
   var c=Ready();var w=Confirming(c);A(c.Deliver(c.Committed(w.Request)),"synthetic early committed reply");long sequence=c.State.VerifiedSnapshot!.Sequence;w.Fail(new IOException("synthetic post-reply fault"));End(c);
   A(!c.State.OutcomeUnknown&&c.State.Last!.Equipped&&c.View.Visible&&c.State.VerifiedSnapshot!.Sequence==sequence,"removed confirmed flight cannot be invalidated");
  });
  Case("failure_then_late_receipt_keeps_unknown",()=>{
   var c=Ready();var w=Confirming(c);w.Complete(GameConnection.BinaryWriteOutcome.WriteFailed);End(c);Locked(c);c.Deliver(c.Committed(w.Request));
   A(c.State.OutcomeUnknown&&!c.State.IsOpen&&!c.View.Visible&&c.State.VerifiedSnapshot is null&&!c.State.ConfirmPending,"late receipt reconciles without unlocking or reopening");
  });
  Case("receive_deadline_without_tick",()=>{
   foreach(long elapsed in new long[]{29999,30000}){var c=Ready();var w=Confirming(c);Written(c,w);c.Clock.Milliseconds=elapsed;c.Deliver(c.Committed(w.Request));A(c.State.OutcomeUnknown==(elapsed==30000),"real Receive enforces exact 30s deadline");A((c.State.VerifiedSnapshot is null)==(elapsed==30000),"late proof not promoted");}
  });
  Case("new_transport_session_fences_old_send",()=>{
   var c=Ready();var w=Preparing(c);c.Change(0);c.Change(1);c.Reauthenticate();var q=c.Open();var fresh=Last(c);c.SetStatus("new-session");w.Complete(GameConnection.BinaryWriteOutcome.WriteFailed);pump.DrainTo(1);
   A(!c.State.OutcomeUnknown&&c.State.Pending&&c.View.Visible&&c.Status=="new-session","old facade cannot affect new authenticated session");Written(c,fresh);c.Deliver(c.Reply(q));
  });
  Case("new_reader_session_fences_old_exception",()=>{
   var c=Ready();var w=Preparing(c);c.Change(2);c.Change(1);c.Reauthenticate();var q=c.Open();var fresh=Last(c);w.Fail(new IOException("old reader synthetic fault"));pump.DrainTo(1);
   A(!c.State.OutcomeUnknown&&c.State.Pending&&c.View.Visible,"old local generation cannot mark replacement request");Written(c,fresh);c.Deliver(c.Reply(q));
  });
  Case("retired_ui_held_callbacks_do_not_adopt",()=>{
   var c=Ready();var held=c.View.HeldRead!;var oldButton=c.View.FindButton("NewTrainingEquipmentRead");var pressed=oldButton.CapturePressed();c.Click("Read");var w=Last(c);w.Complete(GameConnection.BinaryWriteOutcome.WriteFailed);End(c);A(c.View.DelegatesCleared,"actual Retire clears callbacks");var q=c.Open();int count=c.Transport.Writes.Count;held();pressed();oldButton.Click();A(c.Transport.Writes.Count==count&&oldButton.Queued,"old button and raw held delegate cannot adopt new view");Written(c);c.Deliver(c.Reply(q));
  });
  Case("actual_focus_close_callback",()=>{var c=Ready();c.View._Notification(Godot.Control.NotificationApplicationFocusOut);A(!c.State.IsOpen&&!c.View.Visible&&c.View.DelegatesCleared,"exact notification routes actual close callback");A(Last(c).Request.Operation==NewTrainingEquipmentOperation.Cancel,"focus close sends one cancel");Written(c);int count=c.Transport.Writes.Count;c.View._Notification(Godot.Control.NotificationApplicationFocusOut);A(c.Transport.Writes.Count==count,"hidden focus callback inert");});
  Case("graceful_rejected_entry",()=>{var c=Ready();var q=Last(c).Request;int count=c.Transport.Writes.Count;var barrier=c.Fence();c.Send(q);End(c);A(ReferenceEquals(barrier,c.Barrier)&&barrier.IsCompletedSuccessfully&&c.Transport.Writes.Count==count,"rejected callback does not extend barrier or send");A(c.GracefulExitApplicationFault=="business_request_after_graceful_fence","actual rejection reason");});
  Case("graceful_failure_and_idempotent_dispose",()=>{var c=Ready();var w=Preparing(c);var extra=c.AcquireScope();var barrier=c.Fence();w.Complete(GameConnection.BinaryWriteOutcome.Closing);pump.DrainTo();A(c.Callbacks==1&&!barrier.IsCompleted,"admitted barrier waits remaining actual scope");extra.Dispose();extra.Dispose();A(c.Callbacks==0&&barrier.IsCompletedSuccessfully,"idempotent Dispose releases barrier once");A(c.GracefulExitApplicationFault=="admitted_trainingequipment_send_failed:IOException","failure is not successful graceful receipt");Locked(c);});
  Case("recoverable_raw_faults_are_defensive",()=>{
   Func<Exception>[] factories=[()=>new IOException(),()=>new UnauthorizedAccessException(),()=>new System.Text.Json.JsonException(),()=>new InvalidDataException(),()=>new ArgumentException(),()=>new InvalidOperationException(),()=>new FormatException(),()=>new KeyNotFoundException(),()=>new IndexOutOfRangeException()];
   foreach(var f in factories)foreach(bool immediate in new[]{false,true}){var c=new NewConfiguredWorldMain();if(immediate)c.Transport.ImmediateError=f();c.Open();if(!immediate)Last(c).Fail(f());End(c);A(!c.State.IsOpen&&!c.View.Visible&&c.View.DelegatesCleared&&!c.State.OutcomeUnknown,"real filter handles injected exception without mutation claim");}
  });
  Case("async_void_exception_is_posted",()=>{var c=new NewConfiguredWorldMain();c.Open();c.Fence();Last(c).Fail(new NotSupportedException("synthetic nonrecoverable"));ExpectedError<NotSupportedException>(c);A(c.GracefulExitApplicationFault=="callback_SendTrainingEquipment_failed:NotSupportedException","posted error recorded before actual Dispose");});
  Case("retire_hide_exception_still_disposes",()=>{var c=new NewConfiguredWorldMain();c.Open();c.Fence();c.View.HideError=new NotSupportedException("engine double hide");Last(c).Complete(GameConnection.BinaryWriteOutcome.WriteFailed);ExpectedError<NotSupportedException>(c);A(!c.State.IsOpen&&c.View.DelegatesCleared&&!c.View.Visible,"real Retire clears delegates before Hide failure");A(c.GracefulExitApplicationFault=="admitted_trainingequipment_send_failed:IOException","first application fault preserved");});
  Case("missing_observer_raw_cancel_and_exit_tree",()=>{
   var c=Ready();var w=Confirming(c);w.CompleteWithoutObserver();End(c);Locked(c);
   var d=Ready();var cancelled=Confirming(d);d.Fence();cancelled.Cancel();ExpectedError<TaskCanceledException>(d);A(!d.State.OutcomeUnknown&&d.State.ConfirmPending,"raw canceled Task is not observed CancelledBeforeWrite");d.Clock.Milliseconds=30000;d.Refresh();A(d.State.OutcomeUnknown,"pending raw-cancel confirm later reaches real deadline");
   var e=Ready();var held=e.View.HeldRead!;int count=e.Transport.Writes.Count;e.View._ExitTree();held();A(e.View.DelegatesCleared&&e.Transport.Writes.Count==count,"actual exit-tree generation fences held delegate");
  });
  A(cases==24&&args[2]=="equipment"&&args[4]=="none"&&pump.Started==pump.Completed,"exact scope and complete async void accounting");
  Console.WriteLine($"PASS equipment async send: {cases} cases, {assertions} assertions; exact async-void Main/UI excerpts and real reducers, explicit TCS/engine/pump doubles; no full Main/Host/Store/game proof.");
  Console.WriteLine($"PASS default14 Golden v2: {Checks.Count} real wire assertions; no gameplay runtime.");
 }
}
