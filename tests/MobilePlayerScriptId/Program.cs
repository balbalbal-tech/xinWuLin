using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.Actors;
using System.Reflection;
var nav=MetricNavigation.Load(args[0]);int checks=0;
void Check(bool x){if(!x)throw new Exception($"check{checks+1}");checks++;}
void Reject(Action a){try{a();}catch(Exception e)when(e is InvalidOperationException or ObjectDisposedException or TargetInvocationException){Check(true);return;}throw new Exception("stale accepted");}
NewMobileRuntimeHandle Prepare(NewMobileRuntimeRegistry r,uint id)
{
 var p=new MetricPoint(MetricProjection.AnchorX,MetricProjection.AnchorZ);if(!MetricProjection.TryBusinessMirror(p,out var m))throw new Exception();
 return r.PrepareMetric(new("a"+id,id.ToString(),1,"p"+id,id,100,100,m.XQ16,m.YQ16),p,new MetricFacing(1,0),id,new(100,100,100,100,100,100));
}
using var r=new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricRepeatedV1,2,()=>7);
var a=Prepare(r,101);var b=Prepare(r,102);
var ai=r.InspectPlayerBacking(a);var bi=r.InspectPlayerBacking(b);
uint Read(NewMobileRuntimeHandle h)=>r.ReadPlayer32(h,r.InspectPlayerBacking(h).PlayerAddress+8);
uint Root(NewMobilePlayerBackingInspection i)=>((Recovered_NpcFreshConstruction)i.NpcLifetime).CurrentIdentityAt08;
Check(Read(a)==Root(ai)&&Read(a)==a.SourceId);Check(Read(b)==Root(bi)&&Read(b)==b.SourceId);Check(Read(a)!=Read(b));
var old=ai.PlayerLifetime;var flags=BindingFlags.Instance|BindingFlags.NonPublic;
var oldRead=old.GetType().GetMethod("Read",flags)!;
Check((ulong)oldRead.Invoke(old,new object[]{8,4})! == Read(a));
Reject(()=>old.GetType().GetMethod("BindPairedNpcIdentity",flags)!.Invoke(old,new object[]{bi.NpcLifetime}));
Check(Read(a)==a.SourceId&&Read(b)==b.SourceId);
var bytes=(byte[])old.GetType().GetField("bytes",flags)!.GetValue(old)!;
r.BindPlayerConnection(a,new object(),0);r.BindPlayerConnection(b,new object(),1);r.Publish(a);r.Publish(b);
uint bId=Read(b),aId=Read(a);r.Retire(a);
Check(System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(8,4))==0);
Reject(()=>r.ReadPlayer32(a,ai.PlayerAddress+8));Reject(()=>oldRead.Invoke(old,new object[]{8,4}));Check(Read(b)==bId);
var c=Prepare(r,101);var ci=r.InspectPlayerBacking(c);
Check(ci.PlayerAddress==ai.PlayerAddress);Check(c.SourceId!=a.SourceId&&Read(c)!=aId);Check(Read(c)==Root(ci));Check(Read(b)==bId);
Reject(()=>oldRead.Invoke(old,new object[]{8,4}));
old.GetType().GetMethod("RetireCanonical",flags)!.Invoke(old,null);Check(Read(c)==Root(ci));
r.BindPlayerConnection(c,new object(),2);r.Publish(c);r.Retire(c);r.Retire(b);
Reject(()=>r.ReadPlayer32(c,ci.PlayerAddress+8));Reject(()=>r.ReadPlayer32(b,bi.PlayerAddress+8));
Console.WriteLine($"PASS {checks} paired PlayerId/retirement/reuse checks");
