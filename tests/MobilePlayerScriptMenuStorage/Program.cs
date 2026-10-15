using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
using System.Reflection;
var nav=MetricNavigation.Load(args[0]);int checks=0;
void Check(bool x,string message){if(!x)throw new Exception(message);checks++;}
void Reject(Action a){try{a();}catch(Exception e)when(e is InvalidOperationException or ObjectDisposedException or TargetInvocationException){checks++;return;}throw new Exception("unsupported read accepted");}
NewMobileRuntimeHandle Prepare(NewMobileRuntimeRegistry r,uint id)
{
 var p=new MetricPoint(MetricProjection.AnchorX,MetricProjection.AnchorZ);if(!MetricProjection.TryBusinessMirror(p,out var m))throw new Exception();
 return r.PrepareMetric(new("a"+id,id.ToString(),1,"p"+id,id,100,100,m.XQ16,m.YQ16),p,new MetricFacing(1,0),id,new(100,100,100,100,100,100));
}
using var r=new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricRepeatedV1,2,()=>7);
var a=Prepare(r,101);var b=Prepare(r,102);
var ai=r.InspectPlayerBacking(a);var bi=r.InspectPlayerBacking(b);const int start=0x875a8;
uint D(NewMobileRuntimeHandle h,int offset)=>r.ReadPlayer32(h,r.InspectPlayerBacking(h).PlayerAddress+(ulong)offset);
ulong Q(NewMobileRuntimeHandle h,int offset)=>r.ReadPlayer64(h,r.InspectPlayerBacking(h).PlayerAddress+(ulong)offset);
Check(D(a,start)==0&&D(a,start+4)==0,"current record source zeros");
for(int i=0;i<3;i++)Check(D(a,start+0x2588+i*0x2588)==0&&D(a,start+0x258c+i*0x2588)==0,"three source saved records zero");
Check(D(a,start+0x9620)==0,"cursor zero");
Check(Q(a,start+0x9628)==ai.PlayerAddress&&Q(b,start+0x9628)==bi.PlayerAddress,"actual QWORD owner address");
Reject(()=>D(a,start+0x9624));Reject(()=>r.ReadPlayer8(a,ai.PlayerAddress+start-1));
var flags=BindingFlags.Instance|BindingFlags.NonPublic;var old=ai.PlayerLifetime;
var slot=old.GetType().GetField("ownedSlot",flags)!.GetValue(old)!;
var storage=slot.GetType().GetField("ScriptMenu",flags)!.GetValue(slot)!;
var cells=(byte[])storage.GetType().GetField("records",flags)!.GetValue(storage)!;
// Test-only sentinels prove reuse is not constructor/whole-record reset. No
// production arbitrary mutation API or fake Say execution is introduced.
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(cells.AsSpan(0,4),0x1234abcd);
cells[8]=0x5a;cells[0x2588]=0x7b;cells[0x9620]=2;
Check(D(a,start)==0x1234abcd&&r.ReadPlayer8(a,ai.PlayerAddress+start+8)==0x5a,"reads use actual same-slot storage");
Check(D(b,start)==0,"second actual Player isolated");
var oldRead=old.GetType().GetMethod("Read",flags)!;
r.BindPlayerConnection(a,new object(),0);r.Publish(a);r.Retire(a);
Reject(()=>oldRead.Invoke(old,new object[]{start,4}));Reject(()=>D(a,start));
var c=Prepare(r,103);var ci=r.InspectPlayerBacking(c);
Check(ci.PlayerAddress==ai.PlayerAddress,"same actual slot reused");
Check(D(c,start)==0x1234abcd&&r.ReadPlayer8(c,ci.PlayerAddress+start+8)==0x5a,"reuse preserves entire current record");
Check(D(c,start+0x2588)==0&&D(c,start+0x9620)==0,"reuse clears saved slots and cursor");
Check(Q(c,start+0x9628)==ci.PlayerAddress,"owner survives same-slot reuse");
Reject(()=>D(c,start+0x9624));Check(D(b,start)==0,"reuse does not touch other Player");
// Transfer replacement uses its existing shared data path, not Claim/reset.
var cslot=ci.PlayerLifetime.GetType().GetField("ownedSlot",flags)!.GetValue(ci.PlayerLifetime)!;
Check(ReferenceEquals(storage,cslot.GetType().GetField("ScriptMenu",flags)!.GetValue(cslot)),"persistent storage identity");
r.Retire(c);r.Retire(b);
Console.WriteLine($"PASS {checks} actual Player script-menu construction, same-slot reuse and revoked reads");
