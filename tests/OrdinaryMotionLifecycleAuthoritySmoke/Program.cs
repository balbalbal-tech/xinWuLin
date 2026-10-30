using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
static class Program
{
 static int count;static void Check(string n,bool b){if(!b)throw new Exception(n);Console.WriteLine($"PASS {++count} {n}");}
 static void Reject(string n,Action a){try{a();}catch(Exception e)when(e is InvalidOperationException or ArgumentException or OverflowException){Check(n,true);return;}throw new Exception("accepted:"+n);}
 static NewConfiguredWorldPathPoint P(double x,double z)=>new(x,0,z);
 static void Main(string[] args)
 {
  var owner=new NewConfiguredMotionOwner(7,1,1);using var a=new NewOrdinaryMotionLifecycleAuthority(7,(_,_,_,_,_)=>true);a.Enter(owner,1,1,true,0,0);
  var first=a.AcceptRoute(owner,1,2,0,0,[P(2,0)]);Check("accepted route active command1 motion1",first.Phase==NewConfiguredMotionPhase.Active&&first.CommandSequence==1&&first.MotionSequence==1&&a.Active);
  var beat=a.Heartbeat(owner,1,2);Check("same point heartbeat only increases motion sequence",beat.MotionSequence==2&&beat.CommandSequence==1&&beat.X==0&&beat.Z==0);
  Reject("cannot terminal before consumed corner",()=>a.Arrived(owner,1,2,0,0,true));Reject("step cannot jump away from native route",()=>a.ObserveResolvedStep(owner,1,2,1,1,1));
  a.ObserveResolvedStep(owner,1,2,1,0,1);Reject("no backwards route progress",()=>a.ObserveResolvedStep(owner,1,2,.5,0,1));
  var next=a.AcceptRoute(owner,1,3,1,0,[P(1,2)]);Check("replacement command monotonically advances",next.CommandSequence==2&&next.MotionSequence>beat.MotionSequence);Reject("old command revision cannot stop replacement",()=>a.Stop(owner,1,2,NewConfiguredMotionPhase.Cancelled));
  var block=a.Stop(owner,1,3,NewConfiguredMotionPhase.Blocked)!;Check("blocked terminal is not arrived",block.Phase==NewConfiguredMotionPhase.Blocked&&!a.Active);Check("repeated cancellation emits nothing",a.Stop(owner,1,3,NewConfiguredMotionPhase.Cancelled) is null);Reject("closed command heartbeat rejected",()=>a.Heartbeat(owner,1,3));
  var active=a.AcceptRoute(owner,1,4,1,0,[P(1,1)]);var cancel=a.Stop(owner,1,4,NewConfiguredMotionPhase.Cancelled)!;Check("explicit cancellation same active command",cancel.CommandSequence==active.CommandSequence&&cancel.Phase==NewConfiguredMotionPhase.Cancelled);
  a.AcceptRoute(owner,1,5,1,0,[P(1,1)]);var death=a.Stop(owner,1,5,NewConfiguredMotionPhase.Died)!;Check("death terminal clears active",death.Phase==NewConfiguredMotionPhase.Died&&!a.Active);Reject("dead owner cannot start",()=>a.AcceptRoute(owner,1,6,1,0,[P(1,1)]));
  var epoch2=owner with{MapEpoch=2};Reject("same life cannot resurrect via entry",()=>a.Enter(epoch2,1,6,true,1,0));a.Enter(epoch2,2,6,true,1,0);var revived=a.AcceptRoute(epoch2,2,7,1,0,[P(2,0)]);Check("revive epoch life advances while sequences retained",revived.CommandSequence>death.CommandSequence&&revived.MotionSequence>death.MotionSequence);
  Reject("old life callback rejected",()=>a.Stop(epoch2,1,7,NewConfiguredMotionPhase.Died));Reject("old epoch callback rejected",()=>a.Stop(owner,2,7,NewConfiguredMotionPhase.Cancelled));Reject("same epoch rebind rejected",()=>a.Enter(epoch2,2,8,true,1,0));
  a.ObserveResolvedStep(epoch2,2,7,2,0,0);Reject("native endpoint alone not durable arrived",()=>a.Arrived(epoch2,2,7,2,0,false));var arrived=a.Arrived(epoch2,2,7,2,0,true);Check("consumed corner plus real caller commit ack gives arrived",arrived.Phase==NewConfiguredMotionPhase.Arrived&&!a.Active);Reject("arrival cannot reactivate closed command",()=>a.Heartbeat(epoch2,2,7));Check("snapshot does not invent newer event",a.Snapshot()==arrived);
  using var bornDead=new NewOrdinaryMotionLifecycleAuthority(8,(_,_,_,_,_)=>true);var deadOwner=new NewConfiguredMotionOwner(8,25,1);bornDead.Enter(deadOwner,3,1,false,0,0);Check("dead initial entry has no invented command",bornDead.Snapshot() is null);Reject("initial dead route rejected",()=>bornDead.AcceptRoute(deadOwner,3,2,0,0,[P(1,0)]));
  using var blocked=new NewOrdinaryMotionLifecycleAuthority(9,(_,_,_,_,_)=>false);var b=new NewConfiguredMotionOwner(9,1,1);blocked.Enter(b,1,1,true,0,0);Reject("native route refusal no active grant",()=>blocked.AcceptRoute(b,1,2,0,0,[P(1,0)]));Check("failed native admission no snapshot",blocked.Snapshot() is null);
  NewOrdinaryMotionLifecycleAuthority? reenter=null;using(reenter=new(10,(_,_,_,_,_)=>{reenter!.Snapshot();return true;})){var re=new NewConfiguredMotionOwner(10,1,1);reenter.Enter(re,1,1,true,0,0);Reject("native callback cannot reenter",()=>reenter.AcceptRoute(re,1,2,0,0,[P(1,0)]));Check("reentry leaves no partial route",!reenter.Active&&reenter.Snapshot() is null);}
  using var overflow=new NewOrdinaryMotionLifecycleAuthority(11,(_,_,_,_,_)=>true);var ov=new NewConfiguredMotionOwner(11,1,1);overflow.Enter(ov,1,1,true,0,0);typeof(NewOrdinaryMotionLifecycleAuthority).GetField("sequence",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.SetValue(overflow,long.MaxValue);Reject("sequence exhaustion never wraps",()=>overflow.AcceptRoute(ov,1,2,0,0,[P(1,0)]));Reject("sequence exhaustion stays faulted",()=>overflow.Snapshot());
  a.Dispose();Reject("disposed route cannot restart",()=>a.Enter(epoch2 with{MapEpoch=3},3,8,true,0,0));
  Native(args);Console.WriteLine($"PASS TOTAL {count} ISOLATED_SERVER_MOTION_STATE_WITH_REAL_NATIVE_PATH_NOT_HOST_HOOK");
 }
 static void Native(string[] args)
 {
  var catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath(Path.Combine(args[0],"config/configured-world/maps.NEW168-170.v1.json")),Path.GetFullPath(args[1]),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  double x=-38.242801666259766,z=-20.400699615478516,gx=-40.242801666259766,gz=-16.936598000340762;var route=catalog.FindAuthoritativePath(1,x,z,gx,gz)??throw new Exception("native candidate missing");Check("real native candidate needs corners not direct segment",route.Count>1&&!catalog.ContainsSegment(1,x,z,gx,gz));
  using var a=new NewOrdinaryMotionLifecycleAuthority(12,catalog.ContainsSegment);var owner=new NewConfiguredMotionOwner(12,1,1);a.Enter(owner,1,1,true,x,z);a.AcceptRoute(owner,1,2,x,z,route);int i=0,steps=0;while(i<route.Count){var p=route[i];double dx=p.X-x,dz=p.Z-z,d=Math.Sqrt(dx*dx+dz*dz);double nx=d<=.4?p.X:x+dx/d*.4,nz=d<=.4?p.Z:z+dz/d*.4;if(!catalog.TryResolveMovementStep(1,x,z,nx,nz,out var next))throw new Exception("native step rejected");if(d<=.4)i++;var msg=a.ObserveResolvedStep(owner,1,2,next.X,next.Z,route.Count-i);Check("actual native bounded step active "+steps,msg.Phase==NewConfiguredMotionPhase.Active&&Math.Sqrt(Math.Pow(next.X-x,2)+Math.Pow(next.Z-z,2))<=.400001);x=next.X;z=next.Z;steps++;}
  Reject("real reached native corner still needs commit acknowledgement",()=>a.Arrived(owner,1,2,x,z,false));var done=a.Arrived(owner,1,2,x,z,true);Check("terminal uses final authoritative corner",done.X==route[^1].X&&done.Z==route[^1].Z&&done.Phase==NewConfiguredMotionPhase.Arrived);Check("not a one-step direct-route fixture",steps>3);
 }
}
