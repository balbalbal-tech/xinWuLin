using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int n=0;void Check(bool b){n++;if(!b)throw new Exception($"check {n}");}
ActivationRecord Make(byte[] b,int time,int flag){var r=ActivationRecord.CreateReached70f453(b,1,695);r.CaptureSourceReached70f49c(0,8,_=>null,_=>0);r.PopulateReached70f511(time,1,0,flag,new Metadata());return r;}
foreach(int time in new[]{int.MinValue,-2,-1,0,1,int.MaxValue})foreach(int flag in new[]{int.MinValue,-1,0,1,int.MaxValue})foreach(int frame in new[]{int.MinValue,-1,0,1,int.MaxValue})
{
 byte[] b=new byte[8];var r=Make(b,time,flag);var calls=new Calls{Frame=frame};var route=r.RouteReached70f662(12,13,b,calls);
 var expected=flag!=0?EffectConstructionRoute.RegisterAC8:time==-1?EffectConstructionRoute.RegisterB58:time>0?EffectConstructionRoute.RegisterA98:EffectConstructionRoute.Immediate;
 Check(route==expected);Check(calls.Frames==(time>0?1:0));Check(r.Deadline2C==(time>0?unchecked(time+frame):time));Check(r.TemporaryReleased==(expected==EffectConstructionRoute.Immediate));Check(calls.Events.SequenceEqual(expected==EffectConstructionRoute.Immediate?new[]{"apply","release"}:time>0?new[]{"frame","register"}:new[]{"register"}));
}
byte[] items=new byte[8];BinaryPrimitives.WriteInt16LittleEndian(items,0x172);BinaryPrimitives.WriteInt32LittleEndian(items.AsSpan(4),100);var temp=Make(items,0,0);BinaryPrimitives.WriteInt32LittleEndian(items.AsSpan(4),200);
var target=new NonPlayerDefenseRefresh(new int[0x174]);var actual=new Calls{Apply=c=>{Check(c.FinalFlag==1&&c.Source is null&&c.Count==1);var d=new AbsorbItemDispatch(c.OriginalItems.Span,c.Count,target);d.DispatchReachedCurrent();d.ContinueReachedNoAttenuation(true,new HashSet<int>());Check(d.Boundary==AbsorbDispatchBoundary.PostLoop);}};
temp.RouteReached70f662(12,13,items,actual);Check(target.ReadAttribute(0x172)==200);Check(BinaryPrimitives.ReadInt32LittleEndian(temp.Items3C.Span[4..])==100);
try{new HeldEffectActivation().AppendObserved(HeldEffectList.A98,temp);throw new Exception();}catch(InvalidOperationException){Check(true);}
var broken=Make(items,0,0);var fail=new Calls{Apply=_=>throw new ApplicationException()};try{broken.RouteReached70f662(12,13,items,fail);}catch(ApplicationException){Check(broken.ConstructionFaulted&&!broken.TemporaryReleased&&fail.Events.SequenceEqual(new[]{"apply"}));}
var held=Make(items,10,0);var owner=new HeldEffectActivation();var registered=new Calls{Frame=5,Register=r=>owner.AppendObserved(HeldEffectList.A98,r)};held.RouteReached70f662(12,13,items,registered);owner.EnableReached60dbae(_=>null,_=>0,c=>Check(c.Record.Deadline2C==15));
Console.WriteLine($"PASS {n} checks; route callbacks explicit; live source-buffer immediate dispatch verified.");
sealed class Metadata:IEffectConstructionCalls{public byte ReadSourceD2(object s)=>0;public int QueryFamily6166da(int s)=>0;public int QueryFamilyRule6c3cc8(int f)=>0;public object? ResolveSkill6c0140(int s,int l,int a,int b)=>null;public int QueryVirtual10(object s,int f)=>throw new Exception();}
sealed class Calls:IEffectConstructionRouting
{
 public int Frame,Frames;public List<string> Events=new();public Action<ImmediateEffectCall>? Apply;public Action<ActivationRecord>? Register;
 public int ReadFrame4d4a8a(){Frames++;Events.Add("frame");return Frame;}
 void IEffectConstructionRouting.Register(EffectConstructionRoute route,ActivationRecord r,int a,int b){Events.Add("register");if(a!=12||b!=13)throw new Exception();Register?.Invoke(r);}
 public void Apply70f8ae(ImmediateEffectCall c){Events.Add("apply");Apply?.Invoke(c);}
 public void ReleaseVirtual8(ActivationRecord r)=>Events.Add("release");
}
