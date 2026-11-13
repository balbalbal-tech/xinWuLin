using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
static class Program
{
 const string Ready="NEW观察式准备攻击已协商：T选目标，2准备，3请求取消；非原版技能";
 const string Waiting="NEW观察式准备攻击：300ms准备，3请求取消；零资源临时规则，非原版技能701";
 const string Cancelled="NEW观察式准备攻击：Cancelled:moving；伤害与HP仅以完整服务器状态为准";
 const string Preparing="NEW观察式准备攻击：Preparing；伤害与HP仅以完整服务器状态为准";
 const string Committed="NEW观察式准备攻击：Committed；伤害与HP仅以完整服务器状态为准";
 const string TimedOut="NEW观察式准备攻击响应超时，执行结果未确认；不会重发，请显式重连核对";
 static int checks;
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
 static NewConfiguredWorldMain Opened(){var u=new NewConfiguredWorldMain();u.Open();u.Deliver(u.OpenReply(true));return u;}
 static (NewConfiguredWorldMain Ui,NewObservedPreparedStrikeRouteReply Terminal,long CancelId) CancelFlow()
 {
  var u=Opened();u.Press(Key.Key2);var progress=u.PreparingReply();u.Deliver(progress);
  u.Press(Key.Key3);long cancel=u.LastRequestId;var terminal=u.CancelEvent(progress);u.Deliver(terminal);
  if(u.Message!=Cancelled||u.Busy||u.Waiting||u.Releases!=1)throw new Exception("terminal precondition");
  return(u,terminal,cancel);
 }
 static void Main()
 {
  var flow=CancelFlow();var u=flow.Ui;u.Press(Key.Key2);
  if(u.Message!=Waiting||!u.Busy||!u.Waiting||u.Code!="AwaitingPrepare"||u.PendingRequest!=u.LastRequestId)throw new Exception("new prepare precondition");
  var progress=u.PreparingReply();int writes=u.HeaderWrites;var snap=u.Capture();
  u.Deliver(u.LateCancelReply(flow.CancelId,flow.Terminal));
#if BEFORE
  Check(u.Message==Ready&&u.HeaderWrites==writes+1&&snap.Same(u.Capture()),"before_old_cancel_ack_overwrites_new_wait_only");
  flow=CancelFlow();u=flow.Ui;writes=u.HeaderWrites;snap=u.Capture();u.Deliver(flow.Terminal);
  Check(u.Message==Ready&&u.HeaderWrites==writes+1&&snap.Same(u.Capture()),"before_duplicate_terminal_overwrites_confirmed_header_only");
  u=new();u.Open();writes=u.HeaderWrites;string old=u.Message;u.Deliver(u.OpenReply(false));
  Check(!u.Enabled&&!u.Opened&&!u.Busy&&!u.Waiting&&u.Code=="Rejected:server_disabled"&&u.Message==old&&u.HeaderWrites==writes&&u.Sends==1&&u.Failures==0,"before_real_first_denial_has_no_feedback");
  if(checks!=3)throw new Exception("before count");Console.WriteLine("RESULT before_gap=3 native=false");
#else
  Check(u.Message==Waiting&&u.HeaderWrites==writes&&snap.Same(u.Capture()),"old_cancel_ack_preserves_complete_new_wait_snapshot");
  u.AtResponseAge(29999);u.Deliver(progress);
  Check(u.Message==Preparing&&u.HeaderWrites==writes+1&&u.Busy&&u.Waiting&&u.PendingRequest==0&&u.Code=="Preparing"&&u.Sends==4&&u.Releases==1&&u.Imports==0&&u.Failures==0,"real_prepare_reply_before_deadline_updates_feedback");
  flow=CancelFlow();u=flow.Ui;writes=u.HeaderWrites;snap=u.Capture();u.Deliver(flow.Terminal);
  Check(u.Message==Cancelled&&u.HeaderWrites==writes&&snap.Same(u.Capture()),"duplicate_cancel_terminal_preserves_complete_snapshot");
  u=new();u.Open();if(!u.Enabled||u.Opened||!u.Busy||!u.Waiting)throw new Exception("opening precondition");
  writes=u.HeaderWrites;u.Deliver(u.OpenReply(true));
  Check(u.Enabled&&u.Opened&&!u.Busy&&!u.Waiting&&u.Code=="Opened"&&u.Message==Ready&&u.HeaderWrites==writes+1&&u.PendingRequest==0&&u.Sends==1&&u.OwnerCurrent&&u.Failures==0,"real_open_transition_writes_ready_and_clears_waiting");
  u=new();u.Open();writes=u.HeaderWrites;u.Deliver(u.OpenReply(false));
  Check(!u.Enabled&&!u.Opened&&!u.Busy&&!u.Waiting&&u.Code=="Rejected:server_disabled"&&u.Message=="Rejected:server_disabled"&&u.HeaderWrites==writes+1&&u.PendingRequest==0&&u.Sends==1&&u.OwnerCurrent&&u.Failures==0,"real_first_denial_writes_code_and_clears_waiting");
  u=Opened();var open=u.OpenReply(true);writes=u.HeaderWrites;snap=u.Capture();u.Deliver(open);
  Check(u.Message==Ready&&u.HeaderWrites==writes&&snap.Same(u.Capture()),"duplicate_open_is_not_new_handshake");
  u=new();writes=u.HeaderWrites;string old=u.Message;snap=u.Capture();u.Deliver(u.UnownedDenied());
  Check(u.Message==old&&u.HeaderWrites==writes&&snap.Same(u.Capture())&&!u.OwnerCurrent,"never_opened_denial_keeps_complete_snapshot");
  flow=CancelFlow();u=flow.Ui;u.Press(Key.Key2);long request=u.PendingRequest;writes=u.HeaderWrites;snap=u.Capture();u.AtResponseAge(30000);u.Deliver(u.LateCancelReply(flow.CancelId,flow.Terminal));
  Check(u.Unknown&&u.Busy&&u.Waiting&&u.Code=="OutcomeUnknown:transport"&&u.Message==TimedOut&&u.HeaderWrites==writes+1&&u.Failures==1&&u.PendingRequest==request&&u.Sends==snap.Sends&&u.Releases==snap.Releases&&u.Imports==snap.Imports&&u.WaitAt==snap.WaitAt,"hard_deadline_precedes_even_ignored_reply_no_import");
  u=Opened();u.Press(Key.Key2);progress=u.PreparingReply();u.SetAlive(false);writes=u.HeaderWrites;snap=u.Capture();old=u.Message;u.Deliver(progress);
  Check(u.Message==old&&u.HeaderWrites==writes&&snap.Same(u.Capture()),"dead_life_filters_nonterminal_before_helper");
  u.Deliver(u.CancelEvent(progress));
  Check(!u.Busy&&!u.Waiting&&u.Message==Cancelled&&u.HeaderWrites==writes+1&&u.Releases==1&&u.Imports==0&&u.PendingRequest==0&&u.Failures==0,"same_dead_life_accepts_terminal_and_releases_once");
  u=Opened();u.Press(Key.Key2);progress=u.PreparingReply();u.AdvanceReceiveGeneration();writes=u.HeaderWrites;snap=u.Capture();old=u.Message;u.Deliver(progress);
  Check(!u.OwnerCurrent&&u.Message==old&&u.HeaderWrites==writes&&snap.Same(u.Capture()),"changed_receive_generation_does_not_write_old_reply");
  u=Opened();u.Press(Key.Key2);progress=u.PreparingReply();u.Deliver(progress);var terminal=u.CommitEvent(progress);writes=u.HeaderWrites;u.Deliver(terminal);
  Check(!u.Busy&&!u.Waiting&&u.Message==Committed&&u.HeaderWrites==writes+1&&u.Imports==1&&u.Releases==0&&u.PendingRequest==0&&u.Code=="Committed"&&u.Failures==0,"valid_commit_imports_once_and_clears_waiting");
  writes=u.HeaderWrites;snap=u.Capture();u.Deliver(terminal);
  Check(u.Message==Committed&&u.HeaderWrites==writes&&snap.Same(u.Capture())&&u.Imports==1,"duplicate_commit_preserves_header_and_import_snapshot");
  if(checks!=13)throw new Exception("candidate count");Console.WriteLine("RESULT candidate=13 native=false production_files=1");
#endif
 }
}
