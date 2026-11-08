using Jianxia2.SourceComponents;
int checks=0;void Check(bool value){checks++;if(!value)throw new Exception($"check {checks}");}
ActivationRecord Record(int id,bool dc)
{
 var r=ActivationRecord.CreateReached70f453(new byte[160],1,id);
 r.CaptureSourceReached70f49c(1,0,_=>new object(),_=>42);
 r.PopulateReached70f511(100,1,0,0,new Metadata(dc));return r;
}
// Every position of first matching family, and exact capacity threshold.
for(int count=0;count<=8;count++)for(int match=-1;match<count;match++)
{
 var owner=new HeldEffectActivation();var queries=new List<int>();var removes=new List<int>();
 owner.AppendObserved(HeldEffectList.A98,Record(900,false));
 for(int i=0;i<count;i++)owner.AppendObserved(HeldEffectList.A98,Record(100+i,true));
 owner.AppendObserved(HeldEffectList.AC8,Record(888,true));owner.AppendObserved(HeldEffectList.B58,Record(889,true));
 owner.EnforceReachedDcCapacity60b3c6(0,id=>{queries.Add(id);return id==100+match?0:7;},removes.Add);
 Check(queries.Count==(match<0?count:match+1));Check(queries.SequenceEqual(Enumerable.Range(100,queries.Count)));
 Check(removes.SequenceEqual(match<0&&count>3?new[]{100}:Array.Empty<int>()));
 // No assumed deletion: a no-op dependency yields the same request on the next call.
 if(match<0&&count>3){owner.EnforceReachedDcCapacity60b3c6(0,_=>7,removes.Add);Check(removes.SequenceEqual(new[]{100,100}));}
}
// A callback appends a fourth DC node. Native traversal reads next after the callback.
var dynamicOwner=new HeldEffectActivation();for(int i=1;i<=3;i++)dynamicOwner.AppendObserved(HeldEffectList.A98,Record(i,true));
int seen=0,removed=0;dynamicOwner.EnforceReachedDcCapacity60b3c6(0,id=>{seen++;if(id==3)dynamicOwner.AppendObserved(HeldEffectList.A98,Record(4,true));return 9;},id=>removed=id);Check(seen==4&&removed==1);
// SkillID zero remains a removal request here, even though the callee may skip it.
var zero=new HeldEffectActivation();for(int i=0;i<4;i++)zero.AppendObserved(HeldEffectList.A98,Record(i,true));
int zeroCalls=0;zero.EnforceReachedDcCapacity60b3c6(1,_=>0,id=>{Check(id==0);zeroCalls++;});Check(zeroCalls==1);
// Explicit dependency failure is retained; no automatic replay or rollback.
var failed=new HeldEffectActivation();for(int i=0;i<4;i++)failed.AppendObserved(HeldEffectList.A98,Record(i,true));
try{failed.EnforceReachedDcCapacity60b3c6(1,_=>0,_=>throw new ApplicationException());throw new Exception();}catch(ApplicationException){}
Check(failed.Faulted);try{failed.EnforceReachedDcCapacity60b3c6(1,_=>0,_=>{});throw new Exception();}catch(InvalidOperationException){checks++;}
Console.WriteLine($"PASS {checks} checks: reached DC capacity on constructed held records; no Host/NPC pool.");
sealed class Metadata(bool dc):IEffectConstructionCalls
{
 public byte ReadSourceD2(object s)=>(byte)(dc?12:0);
 public int QueryFamily6166da(int id)=>id;
 public int QueryFamilyRule6c3cc8(int family)=>1;
 public object? ResolveSkill6c0140(int id,int level,int a,int b)=>null;
 public int QueryVirtual10(object s,int selector)=>throw new Exception();
}
