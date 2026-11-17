using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Pure state machine. A dismissed dialog and an in-flight write have independent
// lifetimes: closing never erases evidence that a mutation might have reached Host.
public sealed class NewDefault1267ClientState
{
 public sealed record Flight(NewDefault1267Request Request,long Deadline,long DialogGeneration,bool Mutation);
 // Wire Page.RemainingMilliseconds remains zero. Only Capability carries a <=10s bound.
 const long ReadingMilliseconds=120000,FlightMilliseconds=10000;
 readonly Dictionary<long,Flight> retiredFlights=[];const int MaximumRetiredFlights=16;
 readonly Func<long> clock;long sequence,dialogGeneration,dialogDeadline,dialogIssued;bool confirming;long entity;bool publisher,open;
 long rootFloor=-1;string rootFloorHash="",reportedNotice="";
 NewDefault1267Agreement? agreement;NewDefault1267Negotiation? negotiated;NewDefault1267RootScope? scope;
 public Flight? Pending{get;private set;}public NewDefault1267Reply? Display{get;private set;}
 public bool OutcomeUnknown{get;private set;}public string Notice{get;private set;}="";
 public string? TakeNotice(){if(Notice.Length==0||Notice==reportedNotice)return null;reportedNotice=Notice;return Notice;}
 public string AvailableAction=>Display?.Status=="Page"?"Acknowledge":Display?.Status=="Capability"?(publisher?"ExecuteAccept":"ExecuteSubmit"):Display?.Status=="Snapshot"?(publisher&&Display.Phase=="NotAccepted"?"BeginAccept":!publisher&&Display.Phase=="Ready"?"BeginSubmit":""):"";
 public bool IsOpen=>open;public bool CanAct=>open&&!OutcomeUnknown&&Pending is null&&scope?.State=="Ready";
 // Presentation-only local upper bound, never authority and never a deadline refresh.
 public bool IsReading=>open&&dialogDeadline>0&&!confirming;
 public long LocalRemainingMilliseconds
 {get{if(!open||dialogDeadline==0)return 0;long now=clock();return now<dialogIssued||now>=dialogDeadline?0:dialogDeadline-now;}}
 public NewDefault1267ClientState(Func<long> clock){this.clock=clock;}
 public void Admit(NewDefault1267Agreement expected,NewDefault1267RootScope initial)
 {
  if(!NewDefault1267Agreement.Shape(expected)||!NewDefault1267RootScope.Shape(initial)||!expected.Matches(initial.Negotiation)||initial.State!="AwaitingRosterAck")throw new InvalidDataException("default1267_join_scope");
  Retire();agreement=expected;negotiated=initial.Negotiation;scope=initial;OutcomeUnknown=false;sequence=0;
 }
 public void Observe(NewDefault1267RootScope next)
 {
  if(agreement is null||negotiated is null||!NewDefault1267RootScope.Shape(next)||!agreement.Matches(next.Negotiation)||next.Negotiation.CharacterId!=negotiated.CharacterId||next.Negotiation.ConnectionGeneration!=negotiated.ConnectionGeneration||next.Negotiation.MapEpoch<negotiated.MapEpoch)throw new InvalidDataException("default1267_state_owner");
  Expire();
  if(next.RootRevision is long revision)RememberRoot(revision,next.RootSha256!);
  if(next.State=="ReadOnly"&&scope?.State!="ReadOnly"){reportedNotice="";Notice="1267当前会话为只读；接取、到访结算和提交不可用，不会自动重试。";}
  if(next.Negotiation.MapEpoch!=negotiated.MapEpoch||next.State!="Ready"||scope?.RootRevision!=next.RootRevision||scope?.RootSha256!=next.RootSha256)Close();
  negotiated=next.Negotiation;scope=next;
 }
 public void ClearWorldScope(){Close();scope=null;}
 public bool Open(long selected,bool accept)
 {
  Expire();if(OutcomeUnknown||Pending is not null||scope?.State!="Ready"||selected<=0)return false;
  Close();entity=selected;publisher=accept;open=true;Notice="核验1267来源NPC";return true;
 }
 public NewDefault1267Request? Request(string operation)
 {
  Expire();if(!CanAct||negotiated is null)return null;
  var d=Display;string token="";int page=-1;
  if(operation=="Inspect"){if(d is not null)return null;}
  else if(operation=="BeginAccept"){if(!publisher||d?.Status!="Snapshot"||d.Phase!="NotAccepted")return null;}
  else if(operation=="BeginSubmit"){if(publisher||d?.Status!="Snapshot"||d.Phase!="Ready")return null;}
  else if(operation=="Acknowledge"){if(d?.Status!="Page"||d.Page is null)return null;token=d.Page.AcknowledgeToken;page=d.Page.Index;}
  else if(operation is "ExecuteAccept" or "ExecuteSubmit")
  {if(d?.Status!="Capability"||operation!=(publisher?"ExecuteAccept":"ExecuteSubmit"))return null;token=d.CapabilityToken;}
  else return null;
  var n=negotiated;var q=new NewDefault1267Request(1,n.Mode,1267,n.ManifestIdentity,n.BindingIdentity,n.CharacterId,n.ConnectionGeneration,n.MapEpoch,checked(++sequence),scope!.RootRevision!.Value,scope.RootSha256!,operation,entity,token,page);
  if(!NewDefault1267Protocol.RequestShape(q,n))throw new InvalidDataException("default1267_local_request_shape");
  reportedNotice="";long now=clock();Pending=new(q,checked(now+FlightMilliseconds),dialogGeneration,operation is "BeginAccept" or "ExecuteAccept" or "ExecuteSubmit");
  if(operation is "BeginAccept" or "BeginSubmit")
  {dialogIssued=now;confirming=operation=="BeginSubmit";dialogDeadline=checked(now+(confirming?FlightMilliseconds:ReadingMilliseconds));}
  return q;
 }
 public bool Receive(ReadOnlyMemory<byte> bytes)
 {
  // A late packet cannot win a race with _Process's expiry check.
  Expire();long id=ReplyRequestId(bytes);bool retired=false;Flight flight;
  if(Pending is{} current&&current.Request.RequestId==id)flight=current;
  else{if(!retiredFlights.TryGetValue(id,out var previous))throw new InvalidDataException("default1267_unknown_reply");flight=previous;retired=true;}
  var q=flight.Request;var n=new NewDefault1267Negotiation(1,q.Mode,22,NewDefault1267Protocol.Profile,q.ManifestIdentity,q.BindingIdentity,q.CharacterId,q.ConnectionGeneration,q.MapEpoch);
  var reply=NewDefault1267ReplyCodec.Decode(bytes,n,q.RequestId);
  if(!ExpectedReply(q,reply))throw new InvalidDataException("default1267_reply_operation");
  if(reply.RootRevision<q.RootRevision)throw new InvalidDataException("default1267_reply_root_regression");
  // A correlated durable acknowledgement advances root knowledge even after dismissal.
  bool older=reply.RootRevision<rootFloor;if(!older)RememberRoot(reply.RootRevision,reply.RootSha256);
  if(retired)retiredFlights.Remove(id);else Pending=null;
  if(!older&&negotiated==n&&scope?.State=="Ready")scope=new(n,"Ready",reply.RootRevision,reply.RootSha256);
  // Acknowledgement may request an authoritative ledger read even after dismissal
  // or write timeout; it never clears the session's OutcomeUnknown lock.
  bool ledgerRefresh=reply.Status=="Committed"&&reply.PersistenceAcknowledged&&negotiated==n;
  if(retired||older||!open||flight.DialogGeneration!=dialogGeneration||negotiated!=n)return ledgerRefresh;
  Display=reply;Notice=reply.Code;
  if(reply.Status is "Page" or "Capability")
  {
   long now=clock();
   // Reading completes only on receipt before its absolute deadline, not on final ACK send.
   if(dialogDeadline==0||now<dialogIssued||now>=dialogDeadline){Close();return ledgerRefresh;}
   if(reply.Status=="Capability")
   {
    // A final ACK can start confirmation, but transport delay never grants extra local time.
    long confirmationDeadline=Math.Min(flight.Deadline,checked(now+reply.RemainingMilliseconds));
    if(reply.RemainingMilliseconds<=0||confirmationDeadline<=now){Close();return ledgerRefresh;}
    confirming=true;dialogIssued=now;dialogDeadline=confirmationDeadline;
   }
  }
  return ledgerRefresh;
 }
 static long ReplyRequestId(ReadOnlyMemory<byte> bytes)
 {
  if(bytes.Length is <1 or >16384)throw new InvalidDataException("default1267_reply_budget");using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=12});
  if(doc.RootElement.ValueKind!=JsonValueKind.Object||!doc.RootElement.TryGetProperty("requestId",out var p)||!p.TryGetInt64(out long id)||id<=0)throw new InvalidDataException("default1267_reply_id");return id;
 }
 void RetireFlight(Flight flight){if(retiredFlights.Count>=MaximumRetiredFlights)retiredFlights.Remove(retiredFlights.Keys.Min());retiredFlights[flight.Request.RequestId]=flight;}
 void RememberRoot(long revision,string hash)
 {
  if(revision<rootFloor||revision==rootFloor&&hash!=rootFloorHash)throw new InvalidDataException("default1267_state_root_regression");
  rootFloor=revision;rootFloorHash=hash;
 }
 static bool ExpectedReply(NewDefault1267Request q,NewDefault1267Reply r)
 {
  if(r.Status=="Rejected")return true;
  return q.Operation switch
  {
   "Inspect"=>r.Status=="Snapshot",
   "BeginAccept"=>r.Status=="Page"&&r.Page?.Index==0,
   "Acknowledge"=>r.RootRevision==q.RootRevision&&r.RootSha256==q.RootSha256&&(q.PageIndex<3?r.Status=="Page"&&r.Page?.Index==q.PageIndex+1:r.Status=="Capability"&&r.Phase=="NotAccepted"),
   "BeginSubmit"=>r.Status=="Capability"&&r.Phase=="Ready"&&r.RootRevision==q.RootRevision&&r.RootSha256==q.RootSha256,
   "ExecuteAccept"=>r.Status=="Committed"&&r.Phase=="Active"&&r.RootRevision>q.RootRevision,
   "ExecuteSubmit"=>r.Status=="Committed"&&r.Phase=="Completed"&&r.RootRevision>q.RootRevision,
   _=>false
  };
 }
 public bool SendFailed(NewDefault1267Request request)
 {
  // Completion of an old send must not contaminate a later request or dialog.
  if(Pending is not{} pending||!ReferenceEquals(pending.Request,request))return false;
  RetireFlight(pending);Pending=null;if(pending.Mutation){OutcomeUnknown=true;Notice="发送结果未确认，需要只读核对存档；本候选不自动恢复或重试。";}else Notice="请求发送未确认，请重新核验。";Close();return true;
 }
 public void Expire()
 {
  long now=clock();if(Pending is{} p&&now>=p.Deadline)
  {RetireFlight(p);Pending=null;if(p.Mutation){OutcomeUnknown=true;Notice="任务写入结果未确认，需要只读核对存档；本候选不自动恢复或重试。";}else Notice="任务请求超时，请重新核验。";Close();}
  if(open&&dialogDeadline>0&&(now<dialogIssued||now>=dialogDeadline)){Notice="NPC任务对话已过期，请重新核验；不会自动重试。";Close();}
 }
 public void Close(){dialogGeneration++;open=false;Display=null;dialogDeadline=dialogIssued=0;confirming=false;entity=0;}
 public void Retire(){Close();retiredFlights.Clear();Pending=null;scope=null;negotiated=null;agreement=null;rootFloor=-1;rootFloorHash="";Notice=reportedNotice="";}
}
