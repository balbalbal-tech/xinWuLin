global using System;
global using System.Collections.Generic;
global using System.Linq;
using Jianxia2.Shared.ConfiguredWorld;
public static class Program
{
 static void Need(bool x){if(!x)throw new Exception("oracle");}
 static void Check(string label)=>Console.WriteLine("CHECK "+label);
 static void Request(ControlledPortal p,long revision){Need(p.Sent.Count==1&&p.SentFlag&&p.ContactCalls>0&&p.HealthCalls==1&&p.CancelNpcCalls==1&&p.ClearFieldCalls==0);Need(p.Sent[0]==new NewConfiguredWorldTravelRequest(7,revision,"fixture-portal"));}
 public static void Main()
 {
  var positive=new ControlledPortal();positive.Tick();Request(positive,20);positive.Tick();Request(positive,20);Check("positive_exact_request_once");
  var cancel=new ControlledPortal();cancel.Outstanding();cancel.ControlledEscapeCancellation();Need(!cancel.Pending&&!cancel.Queued&&cancel.Command==20&&cancel.CommandEpoch==7&&cancel.Handled==1&&cancel.FeedbackCalls==1&&cancel.StatusText=="已取消传送意图；已发送的步行仍由服务器处理，不会自动传送");cancel.SupplyLaterPosition();cancel.Tick();Need(cancel.Sent.Count==0&&!cancel.SentFlag&&cancel.ContactCalls==0&&cancel.HealthCalls==0&&cancel.CancelNpcCalls==0);Check("cancel_then_supplied_late_position_no_send");
  var queued=new ControlledPortal();queued.Outstanding();queued.Queue();queued.ControlledEscapeCancellation();Need(!queued.Pending&&!queued.Queued&&queued.Command==20&&queued.CommandEpoch==7);queued.SupplyLaterPosition();queued.Tick();Need(queued.Sent.Count==0);Check("cancel_clears_queue_not_sent_command");
  var sent=new ControlledPortal();sent.Tick();sent.ControlledEscapeCancellation();Request(sent,20);Need(sent.Pending&&sent.Handled==0&&sent.FeedbackCalls==0);Check("already_sent_not_locally_cancelled");
  var pending=new ControlledPortal();pending.Outstanding();pending.Tick();Need(pending.Pending&&pending.Sent.Count==0&&pending.ContactCalls==0);pending.SupplyLaterPosition();pending.Tick();Request(pending,21);Check("uncancelled_outstanding_resumes_after_supplied_position");
  var distant=new ControlledPortal{Contact=false};distant.Tick();Need(distant.Pending&&!distant.SentFlag&&distant.Sent.Count==0&&distant.ContactCalls==1&&distant.HealthCalls==0);distant.Contact=true;distant.Tick();Request(distant,20);Check("not_in_contact_retains_intent");
  Console.WriteLine("PASS controlled portal cancellation 6");
 }
}
