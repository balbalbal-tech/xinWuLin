using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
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
var addr=r.FindOwnedPlayerBackingAddress(1);Check(addr!=0&&r.FindOwnedPlayerBackingAddress(0)==0);
var a=Prepare(r,1);var b=Prepare(r,2);var old=r.InspectPlayerBacking(a);Check(old.PlayerAddress==addr);
var oldMission=r.BindPlayerTaskMissionMapping(a);var oldMissionInfo=r.InspectPlayerMissionMapping(a);
var oldObject=old.PlayerLifetime;var flags=BindingFlags.Instance|BindingFlags.NonPublic;
var oldRead=oldObject.GetType().GetMethod("Read",flags)!;
Check(r.ReadPlayer32(a,addr+0x8731c)==uint.MaxValue);
Check(r.ReadPlayer32(a,addr+0xb0)==0&&r.ReadPlayer8(a,addr+0xbc)==1);
Check(r.ReadPlayer8(a,addr+0x144)==0&&r.ReadPlayer32(a,addr+0x300)==uint.MaxValue);
Reject(()=>r.ReadPlayer16(a,addr+0xbc));Reject(()=>r.ReadPlayer16(a,addr+0x144));
oldObject.GetType().GetMethod("Put8",flags)!.Invoke(oldObject,new object[]{0xbc,(byte)0});
Check(r.ReadPlayer8(a,addr+0xbc)==0);
oldObject.GetType().GetMethod("Put32",flags)!.Invoke(oldObject,new object[]{0x300,9u});
Check(r.ReadPlayer32(a,addr+0x300)==9);
oldObject.GetType().GetMethod("Put32",flags)!.Invoke(oldObject,new object[]{0x8731c,2u});
Check(r.ReadPlayer32(a,addr+0x8731c)==2); // actual mutable bytes, not a synthesized getter
Reject(()=>r.ReadPlayer32(a,addr+0x87320));
var task=oldObject.GetType().GetProperty("taskStorage",flags)!.GetValue(oldObject)!;
var saveType=oldObject.GetType().GetNestedType("SaveOwnerMemory",BindingFlags.NonPublic)!;
var save=Activator.CreateInstance(saveType,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,new object?[]{oldObject,(Func<uint>)(()=>7)},null)!;
var missionType=oldObject.GetType().GetNestedType("MissionMemory",BindingFlags.NonPublic)!;
var missionMemory=Activator.CreateInstance(missionType,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,new object?[]{oldObject},null)!;
r.BindPlayerConnection(a,new object(),0);r.Publish(a);r.BindPlayerConnection(b,new object(),1);r.Publish(b);
r.Retire(a);Check(r.FindOwnedPlayerBackingAddress(1)==addr&&r.IsLive(b));
var c=Prepare(r,3);var current=r.InspectPlayerBacking(c);
Check(current.PlayerAddress==addr&&!ReferenceEquals(current.PlayerLifetime,oldObject)&&c.SlotGeneration>a.SlotGeneration);
Reject(()=>r.ReadPlayer32(a,addr+0xc));
Reject(()=>oldRead.Invoke(oldObject,new object[]{0xc,4}));
Reject(()=>oldObject.GetType().GetMethod("BindCheckerOwnerForNewAdmission",flags)!.Invoke(oldObject,null));
Reject(()=>task.GetType().GetMethod("ObserveRelativeByte")!.Invoke(task,new object[]{0}));
Reject(()=>saveType.GetMethod("Read64")!.Invoke(save,new object[]{0x1e8e4c8UL}));
Reject(()=>oldMission.Map74401a(oldMissionInfo.MappingAddress,0,0));
Reject(()=>missionType.GetMethod("Read64")!.Invoke(missionMemory,new object[]{oldMissionInfo.MappingAddress}));
Reject(()=>missionType.GetMethod("Read32")!.Invoke(missionMemory,new object[]{oldMissionInfo.CellsAddress}));
var newMission=r.InspectPlayerMissionMapping(c);Check(newMission.Columns==1&&newMission.Rows==36);
var newObject=current.PlayerLifetime;
var newMemory=Activator.CreateInstance(missionType,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,new object?[]{newObject},null)!;
for(int i=0;i<36;i++)Check((int)missionType.GetMethod("Read32")!.Invoke(newMemory,new object[]{newMission.CellsAddress+(ulong)(4*i)})! ==0);
Reject(()=>r.ReadPlayer32(c,addr+0x2fc));
Check(r.ReadPlayer8(c,addr+0xbc)==1&&r.ReadPlayer32(c,addr+0x300)==uint.MaxValue);
Reject(()=>oldRead.Invoke(oldObject,new object[]{0xbc,1}));
Check(r.ReadPlayer32(c,addr+0x8731c)==uint.MaxValue); // reused slot does not retain prior counter
Reject(()=>oldRead.Invoke(oldObject,new object[]{0x8731c,4}));
oldObject.GetType().GetMethod("RetireCanonical",flags)!.Invoke(oldObject,null);
Check(r.ReadPlayer32(c,addr+0xc)==1&&r.ReadPlayer64(c,addr+0x5cf0+0x1a0)==addr);
r.BindPlayerConnection(c,new object(),2);r.Publish(c);Reject(()=>r.Retire(a));Check(r.IsLive(c)&&r.IsLive(b));
r.Retire(c);r.Retire(b);var d=Prepare(r,4);Check(r.InspectPlayerBacking(d).PlayerPoolIndex==2); // permutation, not lowest free scan
bool failFrame=true;
using(var failed=new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricRepeatedV1,1,()=>failFrame?throw new InvalidOperationException("frame fixture"):8u))
{var address=failed.FindOwnedPlayerBackingAddress(1);Reject(()=>Prepare(failed,9));failFrame=false;var ok=Prepare(failed,10);Check(failed.InspectPlayerBacking(ok).PlayerAddress==address);}
Console.WriteLine($"PASS {checks} owned storage/lifetime checks");
