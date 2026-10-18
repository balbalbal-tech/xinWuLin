using Jianxia2.MobileSourceMovementOrder;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(ArgumentException){rejected=true;}Check(rejected,label);}
void BadLease(Action action,string label){bool rejected=false;try{action();}catch(InvalidOperationException){rejected=true;}Check(rejected,label);}
object creation=new(),scope=new(),selection=new(),ticket=new(),session=new();
var authority=new New_SendAuthority(scope,selection,ticket,session);
var observed=new New_DispatchObservation(17,28732,creation,2,true,true,true,true);
var walk=New_DispatchProvenance.FromKnownSuccessfulCallback(observed)!;
var stop=New_DispatchProvenance.FromKnownSuccessfulCallback(observed with{AcceptedFrame=18,CommandKind=1})!;
Check(walk.MobileOpcode==215&&stop.MobileOpcode==217,"successful command2/1 chooses only its mobile bridge");
foreach(var invalid in new[]{observed with{HeadPopped=false},observed with{DispatcherSucceeded=false},observed with{SuccessfulCopyCommitted=false},observed with{NotificationAllowed=false},observed with{CommandKind=9},observed with{AcceptedFrame=0},observed with{SourceUid=0}})
 Check(New_DispatchProvenance.FromKnownSuccessfulCallback(invalid) is null,"unproven callback has no source provenance: "+invalid);
var order=new New_MovementSendOrder();
Reject(()=>order.EnqueueSource("forged",10,215,authority,28732,creation,null!),"opcode215 alone cannot enter source lane");
Reject(()=>order.EnqueueSource("wrong kind",10,217,authority,28732,creation,walk),"wire kind must match dispatch receipt");
Reject(()=>order.EnqueueSource("wrong uid",10,215,authority,28733,creation,walk),"actual UID must match dispatch receipt");
Reject(()=>order.EnqueueSource("old creation",10,215,authority,28732,new object(),walk),"exact creation must match dispatch receipt");
Check(order.ReservedFrames==0,"failed provenance grants no reservation");
Check(order.EnqueueSource("walk-before-stop",20,215,authority,28732,creation,walk),"actual source receipt queues");
Check(order.TryBeginWrite(_=>throw new Exception("not due")) is null&&order.ReservedBytes==20,"source prefix waits without granting write");
order.AtSourceMainTail(false,17);order.AtSourceOuterReturn(false);
Check(order.TryBeginWrite(_=>throw new Exception("not due")) is null,"rejected round is not a drain opportunity");
Check(order.EnqueueImmediate("new-chase-stop",12,217,authority),"NEW immediate217 is an ordering barrier without source receipt");
Check(order.EnqueueSource("later-source-walk",20,215,authority,28732,creation,walk),"later source entry stays behind barrier");
var first=order.TryBeginWrite(_=>true)!;
Check(first.Id=="walk-before-stop"&&first.Provenance==walk,"pre-barrier215 must begin before immediate217");
BadLease(()=>order.TryBeginWrite(_=>true),"one active write cannot be overtaken");
order.CompleteWrite(first,true);
var immediate=order.TryBeginWrite(_=>true)!;
Check(immediate.Id=="new-chase-stop"&&immediate.Provenance is null,"immediate stop follows completed prefix");
order.CompleteWrite(immediate,true);
Check(order.TryBeginWrite(_=>true) is null&&order.ReservedFrames==1,"source after immediate barrier is not accidentally released");
order.AtSourceMainTail(true,1);var later=order.TryBeginWrite(_=>true)!;
Check(later.Id=="later-source-walk","next original main opportunity releases current source prefix");order.CompleteWrite(later,true);
order.AtSourceOuterReturn(true); // first accepted outer toggle is0 ->1, no drain.
Check(order.EnqueueSource("next-stop",12,217,authority,28732,creation,stop),"proven queued source stop stays bufferable");
order.AtSourceMainTail(true,2);Check(order.TryBeginWrite(_=>true) is null,"even main frame alone is not an opportunity");
order.AtSourceOuterReturn(true);var next=order.TryBeginWrite(_=>true)!;Check(next.Id=="next-stop","alternating outer opportunity releases source stop");order.CompleteWrite(next,true);
Check(order.ReservedFrames==0&&order.ReservedBytes==0,"all completed entries release exact reservations");
BadLease(()=>order.CompleteWrite(next,true),"completed write lease cannot replay");
// Retired authority cannot be revived by matching numeric character IDs.
var replacement=new New_SendAuthority(new(),new(),new(),new());
var retired=new New_MovementSendOrder();retired.EnqueueSource("old-world215",10,215,authority,28732,creation,walk);retired.EnqueueImmediate("new-world82",10,82,replacement);
bool Current(New_SendAuthority a)=>ReferenceEquals(a.Scope,replacement.Scope)&&ReferenceEquals(a.Selection,replacement.Selection)&&ReferenceEquals(a.Ticket,replacement.Ticket)&&ReferenceEquals(a.Session,replacement.Session);
var fresh=retired.TryBeginWrite(Current)!;
Check(fresh.Id=="new-world82"&&retired.RetiredBeforeWrite==1,"fresh82 remains after dropping retired source prefix");retired.CompleteWrite(fresh,true);
foreach(var mismatch in new[]{replacement with{Scope=new()},replacement with{Selection=new()},replacement with{Ticket=new()},replacement with{Session=new()}})
{
 var q=new New_MovementSendOrder();q.EnqueueImmediate("retired",8,217,mismatch);
 Check(q.TryBeginWrite(Current) is null&&q.ReservedBytes==0,"each exact authority component can retire queued bytes");
}
// Once begun, a send may already be partly in flight. Never replay its prefix.
var failed=new New_MovementSendOrder();failed.EnqueueSource("A",4,215,authority,28732,creation,walk);failed.EnqueueImmediate("B-stop",4,217,authority);failed.EnqueueImmediate("C-control",4,4,authority);
var a=failed.TryBeginWrite(_=>true)!;failed.CompleteWrite(a,true);var b=failed.TryBeginWrite(_=>true)!;failed.CompleteWrite(b,false);
Check(failed.Closed&&failed.CloseReason=="write_failed_no_replay"&&failed.SuccessfulPrefixThrough==a.Sequence,"ambiguous partial failure preserves successful prefix and closes");
Check(failed.TryBeginWrite(_=>true) is null&&!failed.EnqueueImmediate("retryA",4,215,authority)&&failed.ReservedFrames==0,"failure discards suffix and cannot replay on same owner");
BadLease(()=>failed.CompleteWrite(a,true),"old completed prefix cannot be completed twice after failure");
var stopped=new New_MovementSendOrder();stopped.EnqueueImmediate("in-flight",4,215,authority);stopped.EnqueueImmediate("queued",4,217,authority);var inFlight=stopped.TryBeginWrite(_=>true)!;stopped.Close("cancelled");
Check(stopped.ReservedFrames==1&&stopped.ReservedBytes==4,"cancellation drops queued suffix but cannot recall in-flight bytes");stopped.CompleteWrite(inFlight,true);Check(stopped.ReservedFrames==0,"actual in-flight completion releases final reservation");
var frames=new New_MovementSendOrder();bool allSlots=true;
for(int i=0;i<64;i++)allSlots&=frames.EnqueueSource("f"+i,1,215,authority,28732,creation,walk);
Check(allSlots&&frames.ReservedFrames==64,"64 slots reserve the full bounded source queue");
frames.AtSourceMainTail(true,1);var held=frames.TryBeginWrite(_=>true)!;
Check(!frames.EnqueueImmediate("65th",1,4,authority)&&frames.Closed&&frames.ReservedFrames==1,"held source and active write cannot expand64-frame bound");frames.CompleteWrite(held,true);
var bytes=new New_MovementSendOrder();Check(bytes.EnqueueSource("exact1MiB",1024*1024,215,authority,28732,creation,walk),"exact1MiB boundary accepted");
Check(!bytes.EnqueueImmediate("extra",1,4,authority)&&bytes.Closed&&bytes.ReservedBytes==0,"one extra byte closes without hidden holding buffer");
BadLease(()=>new New_MovementSendOrder().CompleteWrite(null!,true),"missing active write cannot complete a null lease");
var unknown=new New_MovementSendOrder();unknown.EnqueueImmediate("authority-unknown",4,217,authority);
bool unknownRethrown=false;try{unknown.TryBeginWrite(_=>throw new IOException("observation unavailable"));}catch(IOException){unknownRethrown=true;}
Check(unknownRethrown&&unknown.Closed&&unknown.CloseReason=="authority_observation_failed"&&unknown.ReservedBytes==0,"unknown authority closes and preserves original exception");
Console.WriteLine($"FINALPASS {checks} NEW provenance ordering/barrier model checks; no Host socket integration");
