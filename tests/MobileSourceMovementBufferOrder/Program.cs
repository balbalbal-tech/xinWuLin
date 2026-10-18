using Jianxia2.MobileSourceMovementOrder;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.SourceLoop;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(InvalidOperationException){rejected=true;}Check(rejected,label);}
object creation=new();var authority=new New_SendAuthority(new(),new(),new(),new());
var proof=New_DispatchProvenance.FromKnownSuccessfulCallback(new(1,28732,creation,2,true,true,true,true))!;
void Source(New_MovementSendOrder q,string id,int bytes=20)=>Check(q.EnqueueSource(id,bytes,215,authority,28732,creation,proof),"source admission "+id);
var clock=new New_GlobalDrainClock();var early=new New_MovementSendOrder();Source(early,"early");
Check(!early.ExactHeadReleased(1),"source callback reserves but cannot release itself");
var main1=clock.AcceptedMainTail(1);early.AtObservedDrain(main1);
Check(main1.Drain&&!main1.Outer&&early.ExactHeadReleased(1),"odd accepted main releases exact prefix");
var lease=early.BeginExactWrite(1);Check(early.ReservedFrames==1,"in-flight frame keeps its reservation");early.CompleteWrite(lease,true);
var outer1=clock.NormalAcceptedOuterReturn(1);early.AtObservedDrain(outer1);
Check(!outer1.Drain&&clock.OuterToggle==1,"first normal outer toggles once without drain");
var late=new New_MovementSendOrder();Source(late,"late");var main2=clock.AcceptedMainTail(2);early.AtObservedDrain(main2);late.AtObservedDrain(main2);
Check(!main2.Drain&&!late.ExactHeadReleased(1),"late peer does not reset global even-frame phase");
var outer2=clock.NormalAcceptedOuterReturn(2);early.AtObservedDrain(outer2);late.AtObservedDrain(outer2);
Check(outer2.Drain&&late.ExactHeadReleased(1)&&clock.OuterToggle==0,"same global outer opportunity releases late peer");
Reject(()=>late.AtObservedDrain(outer2),"duplicate observation rejected");
var foreign=new New_GlobalDrainClock();Reject(()=>late.AtObservedDrain(foreign.AcceptedMainTail(1)),"foreign scheduler observation rejected");
Reject(()=>clock.NormalAcceptedOuterReturn(2),"outer return cannot repeat");Reject(()=>clock.AcceptedMainTail(2),"main accepted frame cannot repeat");
Reject(()=>clock.AcceptedMainTail(4),"global scheduler cannot skip accepted frames");
var main3=clock.AcceptedMainTail(3);Reject(()=>clock.AcceptedMainTail(4),"missing outer cannot manufacture next accepted pair");clock.NormalAcceptedOuterReturn(3);
Check(main3.Drain,"next odd main is one opportunity");
var q=new New_MovementSendOrder();Source(q,"old215");
Check(q.CanReserve(2,24),"atomic immediate batch preflights whole shared budget");
Check(q.EnqueueImmediate("immediate217",12,217,authority)&&q.EnqueueImmediate("control197",12,197,authority),"atomic batch shares prefix barrier under caller gate");Source(q,"after-batch");
foreach(long n in new long[]{1,2,3}){Check(q.ExactHeadReleased(n),"released FIFO head "+n);var item=q.BeginExactWrite(n);q.CompleteWrite(item,true);}
Check(!q.ExactHeadReleased(4)&&q.SuccessfulPrefixThrough==3,"later source never overtakes immediate stop or gets batch release");
q.RetireExactHead(4);Check(q.ReservedFrames==0&&q.RetiredBeforeWrite==1,"retired exact authority drops held bytes without replay");
var count=new New_MovementSendOrder();count.EnqueueImmediate("active",1,4,authority);var active=count.BeginExactWrite(1);
for(int i=0;i<63;i++)count.EnqueueSource("held"+i,1,215,authority,28732,creation,proof);
Check(count.ReservedFrames==64&&!count.CanReserve(1,1),"64 cap includes actual active write plus63 held frames");
Check(!count.CanReserve(2,2),"atomic two-frame batch cannot bypass active reservation");count.CompleteWrite(active,true);
Check(count.CanReserve(1,1)&&count.ReservedFrames==63,"only actual completion releases active capacity");
var bytes=new New_MovementSendOrder();bytes.EnqueueImmediate("active",524288,4,authority);var byteLease=bytes.BeginExactWrite(1);bytes.EnqueueSource("held",524288,215,authority,28732,creation,proof);
Check(bytes.ReservedBytes==1048576&&!bytes.CanReserve(1,1),"1MiB cap includes active and held bytes");bytes.Close("test_close");
Check(bytes.ReservedFrames==1&&bytes.ReservedBytes==524288,"close discards suffix but retains in-flight reservation");bytes.CompleteWrite(byteLease,false);
Check(bytes.ReservedFrames==0&&bytes.Closed&&!bytes.EnqueueImmediate("replay",1,4,authority),"failed possibly-partial write closes with no replay");
var fail=new New_MovementSendOrder();fail.EnqueueImmediate("sent",1,4,authority);var first=fail.BeginExactWrite(1);fail.CompleteWrite(first,true);
fail.EnqueueImmediate("partial",1,217,authority);fail.EnqueueImmediate("suffix",1,197,authority);var partial=fail.BeginExactWrite(2);fail.CompleteWrite(partial,false);
Check(fail.SuccessfulPrefixThrough==1&&fail.ReservedFrames==0&&fail.Closed,"successful prefix preserved while failed suffix terminates");Reject(()=>fail.CompleteWrite(partial,true),"failed lease cannot later be replayed as success");
// Exercise the actual SourceLoop hook position. No socket/timer stand-in is used.
object gate=new();var trace=new List<string>();bool advanced=true;long frame=0;int returns=0,coreCalls=0;
var pump=new New_SourceLoopPump(gate,()=>trace.Add("receive"),()=>{coreCalls++;trace.Add("core");return new(advanced,advanced?++frame:frame);},r=>{Check(Monitor.IsEntered(gate),"accepted tail inside existing gate");trace.Add("tail");},new Waiter((delay,_)=>{Check(!Monitor.IsEntered(gate),"wait outside gate");trace.Add("wait"+delay);}),new(true),r=>{Check(!Monitor.IsEntered(gate),"normal return hook outside main gate");returns++;trace.Add("outer");});
pump.Step();Check(trace.SequenceEqual(new[]{"receive","core","tail","outer","wait0"})&&coreCalls==1&&returns==1,"one accepted core then normal outer then original yield");
trace.Clear();advanced=false;pump.Step();Check(trace.SequenceEqual(new[]{"receive","core","wait1000"})&&returns==1,"rejected core does not invent a drain observation");
var broken=new New_SourceLoopPump(gate,()=>{},()=>new(true,1),_=>throw new InvalidOperationException("tail failed"),new Waiter((_,_)=>throw new Exception("unexpected wait")),new(true),_=>returns++);
Reject(()=>broken.Step(),"accepted-tail exception propagates without fabricated outer");Check(returns==1&&!Monitor.IsEntered(gate),"exception releases gate and does not advance outer toggle");
using(var stop=new CancellationTokenSource())
{
 var cancelled=new New_SourceLoopPump(gate,()=>{},()=>new(true,1),_=>stop.Cancel(),new Waiter((_,_)=>throw new Exception("unexpected wait")),new(true),_=>returns++);
 bool cancelledObserved=false;try{cancelled.Step(stop.Token);}catch(OperationCanceledException){cancelledObserved=true;}
 Check(cancelledObserved&&returns==1&&!Monitor.IsEntered(gate),"shutdown after accepted tail does not create normal-return opportunity");
}
Console.WriteLine($"FINALPASS {checks} source-buffer order/hook checks; no live remote-combat combination");
sealed class Waiter(Action<int,CancellationToken> action):IExternal_SourceLoopWait{public void Wait(int microseconds,CancellationToken token)=>action(microseconds,token);}
