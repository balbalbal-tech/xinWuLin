using Jianxia2.Server.GS.SendBuffer;
using B=Jianxia2.Server.GS.SendBuffer.Recovered_SendBuffer;
using O=Jianxia2.Server.GS.SendBuffer.Recovered_DrainOpportunities;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
var empty=new Recovered_BufferState(true,true,8,0);var occupied=empty with{BufferedBytes=5};
Check(B.PlanAppendAt4A6906(default,false,true,1)==Recovered_AppendDecision.Reject,"absent socket rejects before allocation");
Check(B.PlanAppendAt4A6906(default,true,false,1)==Recovered_AppendDecision.Reject,"absent payload rejects");
Check(B.PlanAppendAt4A6906(default,true,true,0)==Recovered_AppendDecision.Reject,"zero-length append rejects");
Check(B.PlanAppendAt4A6906(default,true,true,1)==Recovered_AppendDecision.InitializeBuffer,"missing owner requests known initialization");
Check(B.ObserveInitializationAt4A697B(new(false,null,null,null)) is{Success:false,ReleaseNewBuffer:false},"failed allocation does not invent a buffer");
Check(B.ObserveInitializationAt4A697B(new(true,null,null,null)).Success is null,"unknown query result stops");
Check(B.ObserveInitializationAt4A697B(new(true,-1,null,null)) is{Success:false,ReleaseNewBuffer:true,State.Allocated:false},"negative HRESULT releases newly allocated owner");
Check(B.ObserveInitializationAt4A697B(new(true,1,true,8)) is{Success:true,State:{Allocated:true,Capacity:8,BufferedBytes:0}},"positive HRESULT also succeeds and uses actual capacity");
Check(B.PlanAppendAt4A6906(occupied,true,true,3)==Recovered_AppendDecision.AppendToBuffer,"exact fill appends without eager flush");
var full=B.AfterObservedCopyAt4A6B7F(occupied,3);
Check(full.BufferedBytes==8&&B.PlanAppendAt4A6906(full,true,true,1)==Recovered_AppendDecision.DrainBuffer,"next byte requires draining full buffer");
Check(B.PlanAppendAt4A6906(occupied,true,true,uint.MaxValue)==Recovered_AppendDecision.DrainBuffer,"length addition does not wrap in bounded pointer domain");
var rejected=B.ObserveDrainAt4A6C74(occupied,false,default);
Check(rejected is{Success:false,SendAttempted:false}&&rejected.State==occupied,"absent socket preserves buffered bytes");
Check(B.ObserveDrainAt4A6C74(default,true,default) is{Success:true,SendAttempted:false},"absent buffer drains as no-op");
Check(B.ObserveDrainAt4A6C74(empty,true,default) is{Success:true,SendAttempted:false},"empty owner does not read unknown external results");
Check(B.ObserveDrainAt4A6C74(occupied with{ResizeInterface=false},true,default).Success is null,"unsafe null resize dereference remains unsupported");
Check(B.ObserveDrainAt4A6C74(occupied,true,default) is{Success:null,Boundary:"resize_result_unknown"},"unknown resize cannot grant send");
Check(B.ObserveDrainAt4A6C74(occupied,true,new(0,1,1)) is{Success:false,SendAttempted:false},"resize zero stops before send");
Check(B.ObserveDrainAt4A6C74(occupied,true,new(-1,null,1)) is{Success:null,Boundary:"send_result_unknown"},"nonzero resize result reaches socket observation");
foreach(int result in new[]{0,2,-1})
{
 var failure=B.ObserveDrainAt4A6C74(occupied,true,new(1,result,1));
 Check(failure.Success==false&&failure.SendAttempted&&!failure.SendAccepted&&failure.State==occupied,"socket must return exactly1: "+result);
}
var resetUnknown=B.ObserveDrainAt4A6C74(occupied,true,new(1,1,null));
Check(resetUnknown.Success is null&&resetUnknown.SendAccepted&&resetUnknown.State==occupied,"accepted send with unknown reset cannot clear");
var resetFail=B.ObserveDrainAt4A6C74(occupied,true,new(1,1,0));
Check(resetFail.Success==false&&resetFail.SendAccepted&&resetFail.State==occupied,"reset failure after accepted send preserves cursor");
var drained=B.ObserveDrainAt4A6C74(occupied,true,new(1,1,-1));
Check(drained.Success==true&&drained.State.BufferedBytes==0&&drained.SendAccepted,"nonzero reset clears only after accepted send");
Check(B.PlanAfterDrainAt4A6A88(drained.State,8,true)==Recovered_AppendDecision.AppendToBuffer,"payload fitting total capacity appends after drain");
Check(B.PlanAfterDrainAt4A6A88(drained.State,9,true)==Recovered_AppendDecision.AllocateOversizeBuffer,"larger single payload selects separate direct buffer");
Check(B.PlanAfterDrainAt4A6A88(occupied,9,false)==Recovered_AppendDecision.Reject,"failed drain never admits incoming bytes");
Check(B.PlanAfterDrainAt4A6A88(occupied,9,null)==Recovered_AppendDecision.NeedDrainResult,"unknown drain result cannot progress");
Check(B.ObserveOversizeAt4A6AB4(new(false,null,null)) is{Success:false,ReleaseTemporaryBuffer:false},"oversize allocation failure does not send");
Check(B.ObserveOversizeAt4A6AB4(new(true,false,null)) is{Success:false,ReleaseTemporaryBuffer:true,SendAttempted:false},"oversize null data releases temporary owner");
Check(B.ObserveOversizeAt4A6AB4(new(true,true,2)) is{Success:false,ReleaseTemporaryBuffer:true,SendAttempted:true},"oversize socket2 fails with release");
Check(B.ObserveOversizeAt4A6AB4(new(true,true,1)) is{Success:true,ReleaseTemporaryBuffer:true,SendAttempted:true},"oversize exact1 succeeds with release");
Check(B.AfterAppendFailureAt4A6BBD(occupied,false)==occupied&&B.AfterAppendFailureAt4A6BBD(empty,true)==default,"append failure preserves old owner but releases newly allocated owner");
Check(!B.AppendRecipientAt49B88E(-1,3,true,true)&&!B.AppendRecipientAt49B88E(3,3,true,true)&&B.AppendRecipientAt49B88E(2,3,true,true),"invalid append index never means broadcast");
var calls=new List<int>();bool Drain(int index){calls.Add(index);return index!=0;}
var all=O.VisitAt49B95E(-1,new[]{true,false,true},Drain);
Check(all.Success&&calls.SequenceEqual(new[]{0,2})&&all.Visits[0].Success==false,"all drain skips null socket and preserves ignored failure evidence");
calls.Clear();Check(O.VisitAt49B95E(3,new[]{true,false,true},Drain).Success&&calls.SequenceEqual(new[]{0,2}),"out-of-range positive index also drains all");
calls.Clear();Check(!O.VisitAt49B95E(0,new[]{true,false,true},Drain).Success&&calls.SequenceEqual(new[]{0}),"single recipient returns its actual failure");
calls.Clear();Check(!O.VisitAt49B95E(1,new[]{true,false,true},Drain).Success&&calls.Count==0,"single null socket returns false");
Check(O.VisitAt49B95E(-1,Array.Empty<bool>(),_=>throw new Exception()).Success,"empty all loop returns true");
bool propagated=false;try{O.VisitAt49B95E(-1,new[]{true,true},_=>throw new IOException("observed exception"));}catch(IOException){propagated=true;}
Check(propagated,"exception is not translated into successful all drain");
byte toggle=0;var opportunities=new List<string>();
for(uint frame=1;frame<=4;frame++)
{
 bool main=O.MainTailAt453E2B(true,frame);var outer=O.OuterAt453264(true,toggle);toggle=outer.NextToggle;
 Check((main?1:0)+(outer.DrainAll?1:0)==1,"normal accepted frame has one opportunity "+frame);
 opportunities.Add(main?"main":"outer");
}
Check(opportunities.SequenceEqual(new[]{"main","outer","main","outer"})&&toggle==0,"normal opportunities alternate location rather than halve frequency");
Check(!O.MainTailAt453E2B(false,1)&&O.OuterAt453264(false,1)==new Recovered_OuterDrainResult(false,1),"rejected or interrupted round neither drains tail nor flips outer history");
Check(O.MainTailAt453E2B(true,1)&&O.OuterAt453264(true,1).DrainAll,"independently observed parity can produce two opportunities");
Check(!O.MainTailAt453E2B(true,2)&&!O.OuterAt453264(true,0).DrainAll,"independently observed parity can produce zero opportunities");
Check(O.OuterAt453264(true,2)==new Recovered_OuterDrainResult(true,3),"raw source byte uses nonzero test and xor1");
Console.WriteLine($"FINALPASS {checks} pure original send-buffer decisions; Host writer unchanged, no original GS execution");
