using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.Inventory;

// Main must build these from its actual opened owner and captured inbound lease,
// never from a reply's self-reported connection/map identity.
public sealed record NewInventoryClientOwner(object Transport,long LocalGeneration,long ReceiveGeneration,NewInventoryReadRequestOwner Source);
public sealed record NewInventoryClientIngress(object Transport,long LocalGeneration,long ReceiveGeneration);

// Cold component only: no Main opcode registration or automatic polling.
public sealed class NewConfiguredInventoryReadClientState
{
 private readonly TimeProvider clock;
 private NewInventoryClientOwner? opened;
 private NewInventoryReadRequest? pending;
 private NewInventoryReadSnapshot? snapshot;
 private readonly SortedDictionary<int,NewInventoryReadReply> pages=[];
 private long sequence,sentAt,lastNow=-1,bufferedBytes;
 public bool IsOpen=>opened is not null;
 public bool Loading=>pending is not null;
 public long? PendingRequestId=>pending?.RequestId;
 public string Status{get;private set;}="Unknown";
 public string Code{get;private set;}="";
 public int ReceivedPages=>pages.Count;
 // Only current admitted fragments contribute; completion/timeout/retirement clears pages.
 public int? ExpectedPages=>pending is not null&&pages.Count>0?pages.Values.First().Page!.PartCount:null;
 public NewConfiguredInventoryReadClientState(TimeProvider? clock=null)=>this.clock=clock??TimeProvider.System;
 private static bool Same(NewInventoryClientOwner a,NewInventoryClientOwner b)=>ReferenceEquals(a.Transport,b.Transport)&&a.LocalGeneration==b.LocalGeneration&&a.ReceiveGeneration==b.ReceiveGeneration&&
  a.Source.CharacterId==b.Source.CharacterId&&a.Source.ConnectionGeneration==b.Source.ConnectionGeneration&&a.Source.MapId==b.Source.MapId&&a.Source.MapEpoch==b.Source.MapEpoch;
 private static bool Valid(NewInventoryClientOwner? o)=>o is not null&&o.Transport is not null&&o.LocalGeneration>0&&o.ReceiveGeneration>0&&NewConfiguredInventoryRead.OwnerShape(o.Source);
 private long Now()
 {
  long now=clock.GetTimestamp();if(now<0||lastNow>=0&&now<lastNow){Retire();Status="Faulted";throw new InvalidDataException("inventory_client_clock_regression");}
  lastNow=now;return now;
 }
 private void ClearPending(){pending=null;pages.Clear();bufferedBytes=0;}
 public void Retire(){opened=null;snapshot=null;ClearPending();Status="Unknown";Code="";}
 public void Activate(NewInventoryClientOwner owner,string? negotiatedMode)
 {
  Retire();if(!Valid(owner)||negotiatedMode!=NewConfiguredInventoryRead.Mode)throw new InvalidDataException("inventory_client_not_negotiated");
  _=Now();opened=owner;
 }
 // A null/disconnected/replaced current owner immediately retires all old display.
 public bool Observe(NewInventoryClientOwner? current)
 {
  if(opened is null)return false;
  if(!Valid(current)||!Same(opened,current!)||current!.Source.WorldRevision<opened.Source.WorldRevision){Retire();return false;}
  opened=current;
  if(snapshot is{} s&&pending is null&&Status=="AwaitingWorld"&&s.Scope.WorldRevision<=current.Source.WorldRevision)Status="Confirmed";
  return true;
 }
 public NewInventoryReadSnapshot? Display(NewInventoryClientOwner? current)
 {return Observe(current)&&snapshot is{} s&&s.Scope.WorldRevision<=current!.Source.WorldRevision?s:null;}
 public NewInventoryReadRequest? Refresh(NewInventoryClientOwner current)
 {
  if(!Observe(current))return null;
  _=Expired(Now());if(pending is not null)return null;
  try{pending=new(NewConfiguredInventoryRead.Version,NewConfiguredInventoryRead.Mode,checked(++sequence),current.Source);}
  catch(OverflowException){Retire();Status="Faulted";throw;}
  if(!NewConfiguredInventoryRead.RequestShape(pending)){Retire();Status="Faulted";throw new InvalidDataException("inventory_client_request_shape");}
  pages.Clear();bufferedBytes=0;sentAt=lastNow;Status="Loading";Code="";return pending;
 }
 private bool Expired(long now)
 {
  if(pending is null)return false;
  double elapsed=clock.GetElapsedTime(sentAt,now).TotalMilliseconds;
  if(!double.IsFinite(elapsed)||elapsed<0){Retire();Status="Faulted";throw new InvalidDataException("inventory_client_clock_elapsed");}
  if(elapsed<NewConfiguredInventoryRead.LifetimeMilliseconds)return false;
  ClearPending();Status="TimedOut";Code="read_timeout";return true;
 }
 public void Tick(NewInventoryClientOwner? current){if(Observe(current))_=Expired(Now());}
 public bool Receive(NewInventoryClientIngress captured,NewInventoryClientOwner? current,bool actualReceiveLeaseCurrent,ReadOnlyMemory<byte> body)
 {
  // No body decode on a retired transport, including a malicious malformed body.
  if(!Observe(current)||!actualReceiveLeaseCurrent)return false;
  if(!ReferenceEquals(captured.Transport,current!.Transport)||captured.LocalGeneration!=current.LocalGeneration||captured.ReceiveGeneration!=current.ReceiveGeneration)return false;
  try
  {
   if(Expired(Now())||pending is null)return false; // deadline is checked here, not only Tick
   var reply=NewConfiguredInventoryRead.DecodeReply(body);
   if(reply.RequestId!=pending.RequestId)return false;
   if(reply.RequestOwner!=pending.Owner)throw new InvalidDataException("inventory_client_request_owner_echo");
   if(reply.Status=="Rejected"){ClearPending();Status="Rejected";Code=reply.Code;return true;}
   var first=pages.Count>0?pages.Values.First():null;
   if(first is not null&&(reply.Scope!=first.Scope||reply.Page!.TotalEntries!=first.Page!.TotalEntries||reply.Page.PartCount!=first.Page.PartCount))throw new InvalidDataException("inventory_client_mixed_snapshot");
   bufferedBytes=checked(bufferedBytes+body.Length);if(bufferedBytes>NewConfiguredInventoryRead.MaximumSnapshotBytes)throw new InvalidDataException("inventory_client_snapshot_budget");
   if(!pages.TryAdd(reply.Page!.PartIndex,reply))throw new InvalidDataException("inventory_client_duplicate_page");
   if(pages.Count<reply.Page.PartCount)return true;
   var complete=NewConfiguredInventoryRead.Complete(pages.Values.ToArray());
   if(snapshot is{} old)
   {
    var before=old.Scope;var after=complete.Scope;
    if(after.StoreRevision<before.StoreRevision||after.WorldRevision<before.WorldRevision||
     after.StoreRevision==before.StoreRevision&&(after.AggregateSha256!=before.AggregateSha256||after.InventorySha256!=before.InventorySha256)||
     after.StoreRevision>before.StoreRevision&&after.AggregateSha256==before.AggregateSha256)throw new InvalidDataException("inventory_client_root_regression_or_equivocation");
   }
   snapshot=complete;ClearPending();Status=complete.Scope.WorldRevision<=current.Source.WorldRevision?"Confirmed":"AwaitingWorld";Code="ok";return true;
  }
  catch(Exception e)when(e is InvalidDataException or System.Text.Json.JsonException or OverflowException or ArgumentException)
  {Retire();Status="Faulted";throw;}
 }
}
