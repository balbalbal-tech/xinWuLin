namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private static void Require(bool value,string name){if(!value)throw new Exception(name);}
 private static NewConfiguredWorldMain Fresh(){var m=new NewConfiguredWorldMain();m.status.Text="prior header";return m;}
 private static NewConfiguredNpcReadRequest Request(long id,string token="")=>new(id,9,3,1,7,11,13,2,token);
 private static void ExpectThrow(Action action){try{action();}catch(InvalidOperationException){return;}throw new Exception("expected direct failure");}
 private static void OpenAndReadWording()
 {
  var m=Fresh();m.OpenNpc(7);
  Require(m.connection.SendCount==1&&ReferenceEquals(m.connection.LastSent,m.npcClient.Pending),"one exact issued request");
  Require(m.npcClient.Pending?.MenuToken==""&&m.status.Text==NpcOpenPendingText&&m.npcReadPendingNotice is not null,"Open banner");
  Require(m.pendingPortal is null&&m.queuedMove is null&&m.closeCalls==1,"original local close/queue effects");
  string fallback=m.npcReadPendingNotice!.PreviousText;
  Require(fallback.Contains("只读资料，不接取/完成任务",StringComparison.Ordinal),"permission fallback unchanged");
  m.npcClient.Cancel();m.RefreshNpcReadPendingNotice();
  Require(m.status.Text==fallback&&m.npcReadPendingNotice is null,"same-scope close restores permission line");
  m.status.Text="confirmed body retained";var read=Request(20,new string('a',64));m.npcClient.Pending=read;
  m.PresentNpcReadPending(read,m.generation,m.connection,m.connection.ReceiveGeneration);
  Require(m.status.Text==NpcReadPendingText&&m.status.Text!=NpcOpenPendingText,"Read banner unchanged");
  object token=m.npcReadPendingNotice!.Write;m.PresentNpcReadPending(read,m.generation,m.connection,m.connection.ReceiveGeneration);
  Require(ReferenceEquals(token,m.npcReadPendingNotice!.Write),"duplicate exact presentation does not replace token");
  m.npcClient.Cancel();m.RefreshNpcReadPendingNotice();Require(m.status.Text=="confirmed body retained","Read fallback");
  Console.WriteLine("CHECK open_and_read_wording_with_exact_request");
 }
 private static void ImmediateFailuresAndReplacement()
 {
  var begin=Fresh();begin.npcClient.OpenHook=()=>throw new InvalidOperationException("begin");ExpectThrow(()=>begin.OpenNpc(7));
  Require(begin.connection.SendCount==0&&begin.npcReadPendingNotice is null&&begin.status.Text=="prior header","begin failure");
  var direct=Fresh();direct.connection.SendHook=(_,_)=>throw new InvalidOperationException("send");ExpectThrow(()=>direct.OpenNpc(7));
  Require(direct.connection.SendCount==1&&direct.npcReadPendingNotice is null&&direct.status.Text=="prior header","direct send failure");
  foreach(Task failed in new[]{Task.FromException(new InvalidOperationException("immediate fault")),Task.FromCanceled(new CancellationToken(true))})
  {
   var m=Fresh();m.connection.SendHook=(_,_)=>failed;m.OpenNpc(7);
   Require(m.npcReadPendingNotice is null&&m.status.Text!=NpcOpenPendingText&&m.connection.SendCount==1,"immediate Task rejection");
   _=failed.Exception;
  }
  var disconnected=Fresh();disconnected.connection.SendHook=(_,_)=>{disconnected.connection.Connected=false;return Task.CompletedTask;};disconnected.OpenNpc(7);
  Require(disconnected.npcReadPendingNotice is null&&disconnected.status.Text!=NpcOpenPendingText,"caught I/O represented by closed transport");
  var replaced=Fresh();var newer=Request(90);replaced.connection.SendHook=(_,_)=>{replaced.npcClient.Pending=newer;return Task.CompletedTask;};replaced.OpenNpc(7);
  Require(ReferenceEquals(replaced.npcClient.Pending,newer)&&replaced.npcReadPendingNotice is null&&replaced.status.Text!=NpcOpenPendingText,"send reentry retires old request");
  var duringStatus=Fresh();var failedDuringStatus=new TaskCompletionSource();duringStatus.connection.SendHook=(_,_)=>failedDuringStatus.Task;
  duringStatus.status.AfterSet=_=>failedDuringStatus.SetException(new InvalidOperationException("before presentation"));duringStatus.OpenNpc(7);
  Require(duringStatus.npcReadPendingNotice is null&&duringStatus.status.Text!=NpcOpenPendingText,"task checked after permission setter");_=failedDuringStatus.Task.Exception;
  Console.WriteLine("CHECK immediate_fault_cancel_throw_and_replaced_request");
 }
 private static void RetirementAndNewerOwnership()
 {
  var m=Fresh();var send=new TaskCompletionSource();m.connection.SendHook=(_,_)=>send.Task;m.OpenNpc(7);
  Require(m.status.Text==NpcOpenPendingText,"incomplete send still locally pending, not success claim");
  send.SetException(new InvalidOperationException("later failure"));_=send.Task.Exception;
  m.connection.Connected=false;m.npcClient.Cancel();m.status.Text="new map status";m.RefreshNpcReadPendingNotice();
  Require(m.status.Text=="new map status"&&m.npcReadPendingNotice is null,"asynchronous retirement cannot overwrite newer text");
  var same=Fresh();same.OpenNpc(7);same.status.Text=NpcOpenPendingText;same.npcClient.Cancel();same.RefreshNpcReadPendingNotice();
  Require(same.status.Text==NpcOpenPendingText&&same.npcReadPendingNotice is null,"same-text new write wins");
  var changed=Fresh();changed.OpenNpc(7);changed.connection.ReceiveGeneration++;changed.npcClient.Cancel();changed.RefreshNpcReadPendingNotice();
  Require(changed.status.Text==""&&changed.npcReadPendingNotice is null,"old transport fallback never restored");
  var reentry=Fresh();var request=Request(100,new string('b',64));
  reentry.status.AfterSet=_=>reentry.status.AfterSet=text=>
  {
   Require(text==NpcOpenPendingText,"hook enters owned Open setter");reentry.npcClient.Pending=request;
   reentry.PresentNpcReadPending(request,reentry.generation,reentry.connection,reentry.connection.ReceiveGeneration);
  };
  reentry.OpenNpc(7);
  Require(ReferenceEquals(reentry.npcReadPendingNotice?.Request,request)&&reentry.status.Text==NpcReadPendingText,"nested newer notice survives outer setter tail");
  reentry.npcClient.Cancel();reentry.RefreshNpcReadPendingNotice();Require(reentry.status.Text=="","provisional Open banner not restored as Read fallback");
  var replaced=Fresh();replaced.OpenNpc(7);var next=Request(101);replaced.npcClient.Pending=next;replaced.status.Text="new request status";replaced.RefreshNpcReadPendingNotice();
  Require(ReferenceEquals(replaced.npcClient.Pending,next)&&replaced.status.Text=="new request status","replacement remains owned by new intent");
  Console.WriteLine("CHECK asynchronous_retirement_same_text_and_reentrant_owner");
 }
 public static int Main()
 {
  try{OpenAndReadWording();ImmediateFailuresAndReplacement();RetirementAndNewerOwnership();Console.WriteLine("PASS 3 NPC_OPEN_PENDING_CHECKS");return 0;}
  catch(Exception error){Console.Error.WriteLine(error);return 1;}
 }
}
