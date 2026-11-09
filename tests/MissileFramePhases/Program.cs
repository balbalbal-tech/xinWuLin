using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
MissileCreationSlice Pool(){var b=Enumerable.Range(0,5).Select(_=>new byte[0x120]).ToArray();foreach(var x in b)BinaryPrimitives.WriteInt32LittleEndian(x.AsSpan(0x2c,4),-1);var p=MissileCreationSlice.FromFreshIndexInitialization(0,b);p.BindRegionObservation(0,true);for(int i=0;i<4;i++)p.CreateFromCoordinateObservation(new(0,0,0,0,0));return p;}
for(int trial=0;trial<64;trial++)
{
 var a=Pool();var b=Pool();var qa=new MissileWorldMessageSlice(8);var qb=new MissileWorldMessageSlice(8);var trace=new List<string>();
 qa.TryAppend(new(0xfa1,1,0,0));qb.TryAppend(new(0xfa1,1,0,0));
 var binding=new[]{new FiniteWorldMessageBinding(qa,a,id=>{trace.Add("A"+id);if(id==1)qa.TryAppend(new(0xfa1,2,0,0));return new(0,0);}),new FiniteWorldMessageBinding(qb,b,id=>{trace.Add("B"+id);qa.TryAppend(new(0xfa1,3,0,0));return new(0,0);})};
 var frame=new MissileFramePhases(binding);
 bool early=false;try{frame.RunObservedUpdate(()=>{});}catch(InvalidOperationException){early=true;}Check(early);
 int steps=0;while(frame.Phase==FramePhase.Messages){frame.AdvanceMessages();Check(++steps<10);}
 Check(trace.SequenceEqual(new[]{"A1","A2","B1"}));Check(a.ActiveCount==2&&b.ActiveCount==3&&qa.Count==1);
 frame.RunObservedUpdate(()=>{Check(frame.Phase==FramePhase.UpdateBoundary);qb.TryAppend(new(0xfa1,2,0,0));});
 Check(frame.Phase==FramePhase.Completed&&qb.Count==1&&a.ActiveCount==2&&b.ActiveCount==3);
 Check(frame.AdvanceMessages().Phase==FramePhase.Completed&&qa.Count==1);
 var next=new MissileFramePhases(binding);while(next.Phase==FramePhase.Messages)next.AdvanceMessages();
 Check(a.ActiveCount==1&&b.ActiveCount==2);next.RunObservedUpdate(()=>{});
}
var pool=Pool();var q=new MissileWorldMessageSlice(4);q.TryAppend(new(123,1,0,0));q.TryAppend(new(0xfa1,1,0,0));
var blocked=new MissileFramePhases(new[]{new FiniteWorldMessageBinding(q,pool,_=>new(0,0))});Check(blocked.AdvanceMessages().Phase==FramePhase.Blocked&&q.Count==1);Check(blocked.AdvanceMessages().Phase==FramePhase.Blocked&&q.Count==1);
var empty=new MissileFramePhases(Array.Empty<FiniteWorldMessageBinding>());Check(empty.AdvanceMessages().Phase==FramePhase.UpdateBoundary);bool failed=false;try{empty.RunObservedUpdate(()=>throw new Exception());}catch{failed=true;}Check(failed&&empty.Phase==FramePhase.Faulted);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,gameRuntimeHook=false}));
