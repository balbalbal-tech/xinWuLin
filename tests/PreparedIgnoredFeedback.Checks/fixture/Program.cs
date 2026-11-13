using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
static class Program
{
 const string Ready="NEW训练准备攻击已协商：2准备，3请求取消；非原版技能";
 const string Waiting="NEW训练准备攻击：300ms准备，非原版技能；等待服务端，3请求取消";
 const string Cancelled="NEW准备攻击：Cancelled:moving；伤害仅以完整服务器状态为准";
 static int checks;
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
 static NewConfiguredWorldMain Opened()
 {var ui=new NewConfiguredWorldMain();ui.Open();ui.Deliver(ui.OpenReply(true));return ui;}
 static (NewConfiguredWorldMain Ui,NewPreparedStrikeRouteReply Terminal,long CancelId) CancelledFlow()
 {
  var ui=Opened();ui.Press(Key.Key2);var preparing=ui.PreparingReply();ui.Deliver(preparing);
  ui.Press(Key.Key3);long cancel=ui.LastRequestId;var terminal=ui.CancelEvent(preparing);ui.Deliver(terminal);
  if(ui.Message!=Cancelled||ui.Busy||ui.Releases!=1)throw new Exception("cancel event precondition");
  return(ui,terminal,cancel);
 }
 static void Main()
 {
  var flow=CancelledFlow();var ui=flow.Ui;ui.Press(Key.Key2);
  if(ui.Message!=Waiting||!ui.Busy||ui.Code!="AwaitingPrepare"||!ui.OwnerCurrent||ui.PendingRequest!=ui.LastRequestId||ui.AttackSequence!=2||ui.PreparationSequence!=2)throw new Exception("new prepare precondition");
  var current=ui.PreparingReply();int writes=ui.HeaderWrites,sends=ui.Sends;double wait=ui.WaitAt;long request=ui.LastRequestId;
  var unchanged=ui.Capture();ui.Deliver(ui.LateCancelReply(flow.CancelId,flow.Terminal));
#if BEFORE
  Check(ui.Message==Ready&&ui.HeaderWrites==writes+1&&ui.Busy&&ui.Code=="AwaitingPrepare"&&ui.LastRequestId==request&&ui.Sends==sends&&ui.WaitAt==wait&&ui.Releases==1&&ui.Imports==0&&ui.Failures==0&&unchanged.Same(ui.Capture()),"before_old_cancel_ack_overwrites_new_prepare_wait_only");
  flow=CancelledFlow();ui=flow.Ui;writes=ui.HeaderWrites;sends=ui.Sends;unchanged=ui.Capture();ui.Deliver(flow.Terminal);
  Check(ui.Message==Ready&&ui.HeaderWrites==writes+1&&!ui.Busy&&ui.Code=="Cancelled:moving"&&ui.Releases==1&&ui.Sends==sends&&ui.Imports==0&&ui.Failures==0&&unchanged.Same(ui.Capture()),"before_duplicate_terminal_overwrites_confirmed_terminal_only");
  if(checks!=2)throw new Exception("before count");Console.WriteLine("RESULT before_gap=2 native=false");
#else
  Check(ui.Message==Waiting&&ui.HeaderWrites==writes&&ui.Busy&&ui.Code=="AwaitingPrepare"&&ui.LastRequestId==request&&ui.Sends==sends&&ui.WaitAt==wait&&ui.Releases==1&&ui.Imports==0&&ui.Failures==0&&unchanged.Same(ui.Capture()),"old_cancel_ack_preserves_new_prepare_wait_and_pending");
  ui.Deliver(current);
  Check(ui.Message=="NEW准备攻击：Preparing；伤害仅以完整服务器状态为准"&&ui.HeaderWrites==writes+1&&ui.Busy&&ui.Code=="Preparing"&&ui.Sends==sends&&ui.WaitAt==wait&&ui.Releases==1&&ui.OwnerCurrent&&ui.PendingRequest==0&&ui.AttackSequence==2&&ui.PreparationSequence==2&&ui.Imports==0&&ui.Failures==0,"current_prepare_reply_still_updates_feedback");
  flow=CancelledFlow();ui=flow.Ui;writes=ui.HeaderWrites;sends=ui.Sends;unchanged=ui.Capture();ui.Deliver(flow.Terminal);
  Check(ui.Message==Cancelled&&ui.HeaderWrites==writes&&!ui.Busy&&ui.Code=="Cancelled:moving"&&ui.Releases==1&&ui.Sends==sends&&ui.Imports==0&&ui.Failures==0&&unchanged.Same(ui.Capture()),"duplicate_terminal_preserves_terminal_feedback_without_reimport");
  ui=new();ui.Open();
  if(!ui.Enabled||ui.Opened||!ui.Busy||ui.Code!="Opening")throw new Exception("Open must enable locally before reply");
  writes=ui.HeaderWrites;ui.Deliver(ui.OpenReply(true));
  Check(ui.Enabled&&ui.Opened&&!ui.Busy&&ui.Code=="Opened"&&ui.Message==Ready&&ui.HeaderWrites==writes+1&&ui.Sends==1&&ui.OwnerCurrent&&ui.PendingRequest==0&&!ui.Unknown&&ui.Imports==0&&ui.Releases==0,"real_open_false_to_true_retains_negotiated_feedback");
  ui=new();ui.Open();
  if(!ui.Enabled||ui.Opened||!ui.Busy)throw new Exception("initial denied precondition is enabled pending Open");
  writes=ui.HeaderWrites;ui.Deliver(ui.OpenReply(false));
  Check(!ui.Enabled&&!ui.Opened&&!ui.Busy&&ui.Code=="Rejected:server_disabled"&&ui.Message=="Rejected:server_disabled"&&ui.HeaderWrites==writes+1&&ui.Sends==1&&ui.OwnerCurrent&&ui.PendingRequest==0&&!ui.Unknown&&ui.Imports==0&&ui.Releases==0,"first_real_denial_true_to_false_retains_rejection");
  ui=new();writes=ui.HeaderWrites;string message=ui.Message;unchanged=ui.Capture();ui.Deliver(ui.UnownedDenied());
  Check(!ui.Enabled&&!ui.Opened&&!ui.Busy&&ui.Code=="retired"&&ui.Message==message&&ui.HeaderWrites==writes&&ui.Sends==0&&unchanged.Same(ui.Capture())&&!ui.OwnerCurrent,"never_opened_false_state_ignores_uncorrelated_denial");
  ui=new();ui.Open();var denial=ui.OpenReply(false);ui.Retire();writes=ui.HeaderWrites;message=ui.Message;unchanged=ui.Capture();ui.Deliver(denial);
  Check(!ui.Enabled&&!ui.Opened&&!ui.Busy&&ui.Code=="retired"&&ui.Message==message&&ui.HeaderWrites==writes&&ui.Sends==1&&unchanged.Same(ui.Capture())&&!ui.OwnerCurrent,"retired_false_state_ignores_old_open_denial");
  ui=Opened();var duplicate=ui.OpenReply(true);writes=ui.HeaderWrites;message=ui.Message;unchanged=ui.Capture();ui.Deliver(duplicate);
  Check(ui.Enabled&&ui.Opened&&!ui.Busy&&ui.Code=="Opened"&&ui.Message==message&&ui.HeaderWrites==writes&&ui.Sends==1&&unchanged.Same(ui.Capture())&&ui.OwnerCurrent,"duplicate_open_has_no_new_handshake_write");
  if(checks!=8)throw new Exception("candidate count");Console.WriteLine("RESULT candidate=8 native=false production_files=1");
#endif
 }
}
