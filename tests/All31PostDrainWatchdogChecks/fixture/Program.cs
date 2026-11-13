using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
static class Program
{
 static int checks;
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
 static void Main()
 {
  foreach(long now in new long[]{29999,30000})
  foreach(string kind in new[]{"complete","partial","rejected"})
  {
   var flow=NewConfiguredWorldMain.Create();var ui=flow.Ui;var q=flow.Request;
   var result=new NewConfiguredAll31AttackResult(1,q.RequestSequence,q.MapId,q.MapEpoch,q.WorldRevision,kind=="rejected"?"Rejected:test":"Committed",new string('a',32),kind=="rejected"?0:1,new string(kind=="rejected"?'b':'c',64));
   ui.QueueResult(result);
   if(kind!="rejected"){ui.QueueHealth(flow.Complete[0]);if(kind=="complete")ui.QueueHealth(flow.Complete[1]);}
   ui.AdvanceTo(now);
   ui._Process(0); // Actual full _Process drives the real dispatcher and two real ingress methods.
   bool partial=kind=="partial",timeout=partial&&now==30000;
   var expected=new List<string>{"result"};
   if(kind!="rejected"){expected.Add("health");if(kind=="complete")expected.Add("health");}
   expected.Add(partial?"tick-waiting":"tick-ready");
   if(timeout)expected.Add("watchdog-fail");
   Check(ui.Trace.SequenceEqual(expected)&&ui.Queued==0&&ui.Ready==!partial&&ui.Pending==partial&&
    ui.Hp==(kind=="complete"?75:100)&&ui.Publications==(kind=="complete"?1:0)&&
    ui.Failure==(timeout?"NEW全图战斗响应超时；不自动重试，请显式重连":null)&&ui.PendingAt==0,
    kind+"_processing_tick_"+now);
  }
  if(checks!=6)throw new Exception("count");
  Console.WriteLine("RESULT groups=6 production_changes=0 network_arrival_time=false native=false");
 }
}

