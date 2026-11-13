using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public static class Program
{
 public static void Main()=>NewConfiguredWorldMain.RunAll();
}
public partial class NewConfiguredWorldMain
{
 private static int assertions;
 private static void Assert(bool condition,string name){assertions++;if(!condition)throw new Exception(name);}
 private static void Group(string name,Action action){action();Console.WriteLine("CHECK "+name);}
 internal static void RunAll()
 {
  Group("ordinary_input_retirement",InputRetirement);
  Group("old_move_bookkeeping_and_wait",WaitingMove);
  Group("passive_deadline_and_invalidity",PassiveRetirement);
  Group("newer_header_write_identity",NewerWrite);
  Group("real_cancel_tail_reentry",ReplacementIntent);
  Group("managed_label_setter_reentry",SetterReentry);
  Group("existing_owner_input_order",ExistingOwnerPaths);
  Group("consumed_cleanup_and_unregistered_input",OnceAndConsumed);
  Assert(assertions>=100,"planned assertions exercised");
  Console.WriteLine("PASS 8 controlled NPC notice groups; whole real Notice/Intent, complete adapter methods; facade boundaries; no Main/native/catalog/network");
 }
 private static void InputRetirement()
 {
  InputEvent[] events=[
   new InputEventMouseButton{Pressed=true,ButtonIndex=MouseButton.Left},Right(),
   new InputEventMouseButton{Pressed=true,ButtonIndex=MouseButton.Middle},
   new InputEventScreenTouch{Pressed=true},KeyInput(Key.M),KeyInput(Key.Key1),KeyInput(Key.Kp1),KeyInput(Key.Escape),KeyInput(Key.Space)];
  foreach(var input in events)
  {
   var h=new NewConfiguredWorldMain();h.StartOrdinary();
   Assert(h.npcApproach.HasPending&&h.npcApproachNotice?.IntentId==h.npcApproach.CurrentId,"normal registration");
   Assert(h.status.Text==h.RunningText&&h.connection.Moves.Count==1&&h.closeCalls==1,"real Request and Flush path");
   var before=h.Bookkeeping;int cancels=h.trackerCancels;
   h.guideDestinationRow=new object();h.ObserveNpcApproachInput(input);
   Assert(!h.npcApproach.HasPending&&h.npcApproachNotice is null,"input retires owner");
   Assert(h.status.Text==NpcApproachCancelledNotice,"input not passive wording");
   Assert(h.Bookkeeping==before&&h.openCalls==0,"no Move cancellation or automatic open");
   Assert(h.guideDestinationRow is null&&h.trackerCancels==cancels+1,"original cancellation core order/cleanup");
   Assert(h.inputOrder.SequenceEqual(new[]{"navigation","guide"}),"observers keep order");
  }
  foreach(var input in new InputEvent[]{new InputEventMouseButton{Pressed=false,ButtonIndex=MouseButton.Right},new InputEventKey{Pressed=true,Echo=true,Keycode=Key.Escape},KeyInput(Key.Other)})
  {
   var h=new NewConfiguredWorldMain();h.StartOrdinary();int writes=h.status.Writes;
   h.ObserveNpcApproachInput(input);
   Assert(h.npcApproach.HasPending&&h.status.Writes==writes,"non-cancel input unchanged");
  }
 }
 private static void WaitingMove()
 {
  var h=new NewConfiguredWorldMain();h.StartOrdinary();var before=h.Bookkeeping;
  h.TickNpcApproach();
  Assert(h.npcApproach.HasPending&&h.Bookkeeping==before&&h.openCalls==0,"old Move ACK gate stays pending");
  h.ObserveNpcApproachInput(Right());h.TickNpcApproach();
  Assert(h.Bookkeeping==before&&!h.npcApproach.HasPending&&h.openCalls==0,"local cancel does not clear old command");
  h.StartOrdinary();
  string waiting="NEW NPC：上次行走请求尚未确认；已取消旧靠近意图，请稍后重新点击";
  Assert(h.status.Text==waiting&&!h.npcApproach.HasPending&&h.connection.Moves.Count==1,"new click while old Move pending is explicit wait");
  h.TickNpcApproach();Assert(h.status.Text==waiting,"old terminal cannot overwrite wait");
  // Controlled State seam only: not actual Main.AcceptPosition or a network receipt.
  h.commandRevision=null;h.position=h.position! with{Revision=11,X=9};h.TickNpcApproach();
  Assert(h.openCalls==0&&h.connection.Moves.Count==1,"late controlled arrival cannot resurrect cancelled intent");
  var p=new NewConfiguredWorldMain();p.StartOrdinary();
  p.commandRevision=null;p.position=p.position! with{Revision=11};p.TickNpcApproach();
  Assert(p.npcApproach.HasPending&&p.openCalls==0,"ACK alone is not plan arrival");
 }
 private static void PassiveRetirement()
 {
  var h=new NewConfiguredWorldMain();h.StartOrdinary();var before=h.Bookkeeping;int writes=h.status.Writes;
  h.clock.Milliseconds=44999;h.TickNpcApproach();
  Assert(h.npcApproach.HasPending&&h.status.Writes==writes,"44999ms retains intent");
  h.clock.Milliseconds=45000;h.TickNpcApproach();
  Assert(!h.npcApproach.HasPending&&h.npcApproach.LastEnd==NewConfiguredNpcApproachEnd.Timeout,"45000ms true TimeProvider expiry");
  Assert(h.npcApproachNotice is null&&h.status.Text==NpcApproachEndedNotice,"timeout neutral terminal notice");
  Assert(h.Bookkeeping==before&&h.openCalls==0,"timeout does not stop Move");
  foreach(string kind in new[]{"missing_target","changed_target","owner_scope"})
  {
   var f=new NewConfiguredWorldMain();f.StartOrdinary();var old=f.Bookkeeping;
   if(kind=="missing_target")f.roster.Clear();
   else if(kind=="changed_target")f.roster[0]=f.target with{Generation=2};
   else f.currentOwner=f.currentOwner! with{ReceiveGeneration=2};
   f.TickNpcApproach();
   Assert(!f.npcApproach.HasPending&&f.npcApproachNotice is null,"controlled invalidity retires");
   Assert(f.status.Text==NpcApproachEndedNotice&&f.Bookkeeping==old&&f.openCalls==0,"invalidity presentation only");
  }
 }
 private static void NewerWrite()
 {
  foreach(string change in new[]{"task","map","same_text","label","generation"})
  {
   var h=new NewConfiguredWorldMain();h.StartOrdinary();
   if(change=="label")h.status=new HeaderStatusLabel{Text=h.RunningText};
   else if(change=="generation")h.generation++;
   else h.status.Text=change=="same_text"?h.RunningText:"newer "+change;
   string text=h.status.Text;int writes=h.status.Writes;
   h.ObserveNpcApproachInput(Right());
   Assert(!h.npcApproach.HasPending&&h.npcApproachNotice is null,"cancel still retires with newer display");
   Assert(h.status.Text==text&&h.status.Writes==writes,"newer managed write/label/generation preserved");
  }
  var timeout=new NewConfiguredWorldMain();timeout.StartOrdinary();timeout.status.Text=timeout.RunningText;
  int count=timeout.status.Writes;timeout.clock.Milliseconds=45000;timeout.TickNpcApproach();
  Assert(timeout.status.Writes==count&&timeout.npcApproachNotice is null,"same-text newer write survives passive expiry");
 }
 private static void ReplacementIntent()
 {
  foreach(bool viaTick in new[]{false,true})
  {
   var h=new NewConfiguredWorldMain();h.StartOrdinary();long old=h.npcApproach.CurrentId!.Value;var book=h.Bookkeeping;long newer=0;
   // Only the real core's final CancelTaskTrackerApproach seam can reenter here.
   h.trackerTail=()=>newer=h.BeginForFacade(true);
   if(viaTick){h.clock.Milliseconds=45000;h.TickNpcApproach();}
   else h.ObserveNpcApproachInput(Right());
   Assert(newer>old&&h.npcApproach.CurrentId==newer,"tail callback creates newer real intent");
   Assert(h.npcApproachNotice?.IntentId==newer&&h.status.Text==h.RunningText,"old wrapper preserves new owner and same-text write");
   Assert(h.Bookkeeping==book&&h.openCalls==0,"tail seam is not a Move grant");
  }
 }
 private static void SetterReentry()
 {
  var h=new NewConfiguredWorldMain();long newer=0;
  h.status.NextWrite=()=>newer=h.BeginForFacade(true);
  h.StartOrdinary();
  Assert(newer>1&&h.npcApproach.CurrentId==newer&&h.npcApproachNotice?.IntentId==newer,"running setter cannot restore old owner");
  Assert(h.status.Text==h.RunningText&&h.connection.Moves.Count==1,"running reentry only one real Flush");
  var end=new NewConfiguredWorldMain();end.StartOrdinary();long before=end.npcApproach.CurrentId!.Value;
  end.status.NextWrite=()=>newer=end.BeginForFacade(true);
  end.ObserveNpcApproachInput(Right());
  Assert(newer>before&&end.npcApproach.CurrentId==newer&&end.npcApproachNotice?.IntentId==newer,"terminal setter has no later owner erase");
  Assert(end.status.Text==end.RunningText,"terminal reentry owns final header");
  foreach(bool replaceLabel in new[]{false,true})
  {
   var f=new NewConfiguredWorldMain();
   f.status.NextWrite=()=>{if(replaceLabel)f.status=new HeaderStatusLabel{Text="new label"};else f.generation++;};
   f.StartOrdinary();
   Assert(f.npcApproachNotice is null,"setter generation/label replacement blocks stale owner install");
  }
 }
 private static void ExistingOwnerPaths()
 {
  var nav=new NewConfiguredWorldMain();nav.taskNavigationApproachId=nav.BeginForFacade(false);nav.NavigationInputEnabled=true;
  nav.ObserveNpcApproachInput(KeyInput(Key.Escape));
  Assert(!nav.npcApproach.HasPending&&nav.navigationCancels==1,"task observer retires before NPC input");
  Assert(nav.status.Text=="facade task navigation cancelled"&&nav.npcApproachNotice is null,"task-specific text not replaced");
  var guide=new NewConfiguredWorldMain();guide.GuideInputEnabled=true;guide.guideDestination.Pending=true;
  guide.ObserveNpcApproachInput(KeyInput(Key.Escape));
  Assert(!guide.guideDestination.Pending&&guide.status.Text=="facade guide cancelled","guide dedicated branch preserved");
  foreach(Key key in new[]{Key.Escape,Key.Space})
  {
   var tracker=new NewConfiguredWorldMain();tracker.BeginForFacade(false);tracker.trackerApproach.Current=new object();
   tracker.status.Text="tracker legacy";tracker.ObserveNpcApproachInput(KeyInput(key));
   Assert(!tracker.npcApproach.HasPending&&tracker.trackerApproach.Current is null,"unregistered tracker cancels");
   Assert(tracker.status.Text==NpcApproachCancelledNotice,"unregistered original Escape/Space branch remains");
  }
  Assert(nav.navigationCompletes==0&&nav.trackerCompletes==0,"no task completion capability inferred");
 }
 private static void OnceAndConsumed()
 {
  foreach(bool tracked in new[]{false,true})
  {
   var h=new NewConfiguredWorldMain();h.StartOrdinary();var retiredNotice=h.npcApproachNotice;
   h.commandRevision=null;h.position=h.position! with{Revision=11,X=9};
   int writes=h.status.Writes;h.TickNpcApproach();
   Assert(h.openCalls==1&&!h.npcApproach.HasPending&&h.npcApproach.LastEnd==NewConfiguredNpcApproachEnd.Consumed,"real consumed with neutral Open seam");
   Assert(h.npcApproachNotice is null&&h.status.Writes==writes,"Consumed clears record without ended/cancelled text");
   h.TickNpcApproach();h.CancelNpcApproach();
   Assert(h.openCalls==1&&h.status.Writes==writes,"repeat no-pending work does not write or reopen");
   h.BeginForFacade(false);if(tracked)h.trackerApproach.Current=new object();
   h.status.Text="unregistered after consumed";h.ObserveNpcApproachInput(KeyInput(Key.Escape));
   Assert(!h.npcApproach.HasPending&&h.status.Text==NpcApproachCancelledNotice,"new unregistered intent uses original branch");
   h.BeginForFacade(false);h.npcApproachNotice=retiredNotice; // defensive stale-record injection
   h.status.Text="mismatched record";h.ObserveNpcApproachInput(KeyInput(Key.Space));
   Assert(h.status.Text==NpcApproachCancelledNotice&&!h.npcApproach.HasPending&&h.npcApproachNotice is null,"mismatched old notice ID cannot swallow legacy branch");
  }
 }
}
