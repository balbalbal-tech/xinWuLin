using Jianxia2.Client.Business;
static class Program
{
 const string Timeout="NEW准备攻击响应未确认；不自动重试，请显式重连";
 const string OwnerChanged="NEW准备攻击所属生命/连接已变化；请显式重连";
 static int checks;
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
 static void Main()
 {
#if BEFORE
  foreach(string wait in new[]{"open","prepare","cancel"})
  {var ui=NewConfiguredWorldMain.Create(wait);int sent=ui.SendCount;ui.Elapse(30);ui.Pump();Check(ui.Failures.SequenceEqual(new[]{Timeout})&&ui.Unknown&&ui.Busy&&ui.Code=="OutcomeUnknown:transport"&&ui.SendCount==sent&&ui.SentAt==1000,"before_"+wait+"_times_out_at_30ms");}
  {var ui=NewConfiguredWorldMain.Create("prepare");ui.QueuePreparing();ui.Elapse(30);ui.Pump();Check(ui.Trace.SequenceEqual(new[]{"receive","fail"})&&ui.Unknown&&ui.Failures.SequenceEqual(new[]{Timeout}),"before_preparing_ack_still_times_out_at_30ms");}
  if(checks!=4)throw new Exception("before count");
  Console.WriteLine("RESULT before_gap=4 native=false");
#else
  foreach(string wait in new[]{"open","prepare","cancel"})
  foreach(long age in new long[]{29,30,29999,30000})
  {
   var ui=NewConfiguredWorldMain.Create(wait);int sent=ui.SendCount;ui.Elapse(age);ui.Pump();bool timeout=age==30000;
   Check(ui.Failures.SequenceEqual(timeout?new[]{Timeout}:Array.Empty<string>())&&ui.Unknown==timeout&&ui.Busy&&
    (!timeout||ui.Code=="OutcomeUnknown:transport")&&ui.SendCount==sent&&ui.SentAt==1000,wait+"_wait_"+age+"ms");
  }
  {var ui=NewConfiguredWorldMain.Create("prepare");ui.QueuePreparing();ui.Elapse(30);ui.Pump();Check(ui.Trace.SequenceEqual(new[]{"receive"})&&!ui.Unknown&&ui.Busy&&ui.Code=="Preparing"&&ui.Queued==0,"preparing_ack_at_30ms_remains_pending_without_timeout");}
  {var ui=NewConfiguredWorldMain.Create("cancel");int sent=ui.SendCount;ui.QueueCancelled();ui.Elapse(30000);ui.Pump();Check(ui.Trace.SequenceEqual(new[]{"receive"})&&!ui.Unknown&&!ui.Busy&&ui.Releases==1&&ui.Queued==0&&ui.SendCount==sent,"queued_terminal_drained_before_30000ms_watchdog");}
  {var ui=NewConfiguredWorldMain.Create("prepare");int sent=ui.SendCount;ui.ChangeOwner();ui.Elapse(30000);ui.Pump();Check(ui.Failures.SequenceEqual(new[]{OwnerChanged})&&ui.Unknown&&ui.Code=="OutcomeUnknown:transport"&&ui.SendCount==sent,"owner_change_keeps_existing_fail_not_timeout");}
  {var ui=NewConfiguredWorldMain.Create("cancel");ui.QueueCancelled();ui.Pump();ui.ClearTrace();int sent=ui.SendCount;ui.Elapse(60000);ui.Pump();Check(ui.Failures.Count==0&&!ui.Unknown&&!ui.Busy&&ui.Releases==1&&ui.SendCount==sent,"completed_operation_does_not_timeout_or_retry");}
  {var ui=NewConfiguredWorldMain.Create("disabled");ui.Elapse(30000);ui.Pump();Check(ui.Failures.Count==0&&!ui.Unknown&&!ui.Busy&&ui.SendCount==0,"default_disabled_does_not_open_or_timeout");}
  if(checks!=17)throw new Exception("candidate count");
  Console.WriteLine("RESULT candidate=17 native=false production_delta_lines=1");
#endif
 }
}

