using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// NEW presentation lifecycle authority only. No Host hook/opcode is installed here.
// Caller owns real movement, native navigation, root publication and player life.
internal sealed class NewOrdinaryMotionLifecycleAuthority:IDisposable
{
 readonly object gate=new();readonly long connection;readonly Func<uint,double,double,double,double,bool> native;
 NewConfiguredMotionOwner? owner;NewConfiguredWorldPathPoint[] route=[];NewConfiguredMotionLifecycle? last;
 long life,world,sequence,command;double x,z;int consumed;bool alive,active,disposed,busy,faulted;
 internal NewOrdinaryMotionLifecycleAuthority(long authenticatedConnection,Func<uint,double,double,double,double,bool> nativeSegment)
 {if(authenticatedConnection<1)throw new ArgumentOutOfRangeException(nameof(authenticatedConnection));connection=authenticatedConnection;native=nativeSegment??throw new ArgumentNullException(nameof(nativeSegment));}
 internal bool Active{get{lock(gate)return !disposed&&alive&&active;}}
 internal void Enter(NewConfiguredMotionOwner next,long lifeSequence,long worldRevision,bool isAlive,double px,double pz)=>Run(()=>
 {
  Point(px,pz);if(next is null||next.ConnectionGeneration!=connection||next.MapId==0||next.MapEpoch<1||lifeSequence<1||worldRevision<1)throw Bad("entry_owner");
  if(owner is not null&&(next.MapEpoch<=owner.MapEpoch||worldRevision<=world||lifeSequence<life||!alive&&isAlive&&lifeSequence<=life))throw Bad("entry_epoch_life_regression");
  owner=next;life=lifeSequence;world=worldRevision;alive=isAlive;x=px;z=pz;active=false;route=[];consumed=0;last=null;return 0;
 });
 internal NewConfiguredMotionLifecycle AcceptRoute(NewConfiguredMotionOwner expected,long expectedLife,long worldRevision,double px,double pz,IReadOnlyList<NewConfiguredWorldPathPoint> resolvedNativeRoute)=>Run(()=>
 {
  Scope(expected,expectedLife);if(!alive||worldRevision<=world||px!=x||pz!=z||resolvedNativeRoute is null||resolvedNativeRoute.Count is <1 or >NewConfiguredWorldContract.MaximumPathPoints)throw Bad("route_admission");
  var copy=resolvedNativeRoute.ToArray();double ax=x,az=z;foreach(var p in copy){Point(p.X,p.Z);if(!native(owner!.MapId,ax,az,p.X,p.Z))throw Bad("route_native_segment");ax=p.X;az=p.Z;}
  long nextCommand=checked(command+1),nextSequence=checked(sequence+1);world=worldRevision;command=nextCommand;sequence=nextSequence;route=copy;consumed=0;active=true;return last=new(owner!,world,sequence,command,NewConfiguredMotionPhase.Active,x,z);
 });
 internal NewConfiguredMotionLifecycle ObserveResolvedStep(NewConfiguredMotionOwner expected,long expectedLife,long worldRevision,double px,double pz,int remainingCorners)=>Run(()=>
 {
  Current(expected,expectedLife,worldRevision);Point(px,pz);int next=route.Length-remainingCorners;if(remainingCorners<0||next<consumed||next>route.Length)throw Bad("corner_regression");
  double ax=x,az=z;for(int i=consumed;i<next;i++){var corner=route[i];if(!native(owner!.MapId,ax,az,corner.X,corner.Z))throw Bad("consumed_corner_native");ax=corner.X;az=corner.Z;}
  if(next==route.Length){if(px!=route[^1].X||pz!=route[^1].Z)throw Bad("last_corner_not_reached");}
  else{var corner=route[next];if(!OnForwardSegment(ax,az,corner.X,corner.Z,px,pz))throw Bad("outside_current_corner_segment");}
  if(!native(owner!.MapId,ax,az,px,pz))throw Bad("resolved_step_native");long n=checked(sequence+1);x=px;z=pz;consumed=next;sequence=n;return last=new(owner!,world,sequence,command,NewConfiguredMotionPhase.Active,x,z);
 });
 internal NewConfiguredMotionLifecycle Heartbeat(NewConfiguredMotionOwner expected,long expectedLife,long worldRevision)=>Run(()=>{Current(expected,expectedLife,worldRevision);return Emit(NewConfiguredMotionPhase.Active);});
 internal NewConfiguredMotionLifecycle Arrived(NewConfiguredMotionOwner expected,long expectedLife,long worldRevision,double committedX,double committedZ,bool finalPositionCommitAcknowledged)=>Run(()=>
 {Current(expected,expectedLife,worldRevision);if(!finalPositionCommitAcknowledged||consumed!=route.Length||committedX!=x||committedZ!=z||x!=route[^1].X||z!=route[^1].Z)throw Bad("arrival_requires_consumed_native_corner_and_commit");return End(NewConfiguredMotionPhase.Arrived);});
 internal NewConfiguredMotionLifecycle? Stop(NewConfiguredMotionOwner expected,long expectedLife,long worldRevision,NewConfiguredMotionPhase phase)=>Run(()=>
 {Scope(expected,expectedLife);if(worldRevision!=world||phase is not(NewConfiguredMotionPhase.Blocked or NewConfiguredMotionPhase.Cancelled or NewConfiguredMotionPhase.Died))throw Bad("stop_scope_phase");if(phase==NewConfiguredMotionPhase.Died)alive=false;return active?End(phase):null;});
 internal NewConfiguredMotionLifecycle? Snapshot()=>Run(()=>last);
 NewConfiguredMotionLifecycle End(NewConfiguredMotionPhase phase){var result=Emit(phase);active=false;route=[];consumed=0;return result;}
 NewConfiguredMotionLifecycle Emit(NewConfiguredMotionPhase phase){long n=checked(sequence+1);sequence=n;return last=new(owner!,world,sequence,command,phase,x,z);}
 void Scope(NewConfiguredMotionOwner expected,long expectedLife){if(owner is null||expected!=owner||expectedLife!=life)throw Bad("retired_owner_or_life");}
 void Current(NewConfiguredMotionOwner expected,long expectedLife,long revision){Scope(expected,expectedLife);if(!alive||!active||revision!=world)throw Bad("no_current_live_route");}
 T Run<T>(Func<T> action){lock(gate){if(disposed||busy||faulted)throw Bad("disposed_reentrant_or_faulted");busy=true;try{return action();}catch(OverflowException){faulted=true;active=false;route=[];last=null;throw;}finally{busy=false;}}}
 static bool OnForwardSegment(double ax,double az,double bx,double bz,double px,double pz){double dx=bx-ax,dz=bz-az,length=dx*dx+dz*dz;if(length==0)return px==ax&&pz==az;double dot=(px-ax)*dx+(pz-az)*dz,cross=(px-ax)*dz-(pz-az)*dx;return dot>=-1e-8&&dot<=length+1e-8&&cross*cross<=1e-10*length;}
 static void Point(double px,double pz){if(!double.IsFinite(px)||!double.IsFinite(pz)||Math.Abs(px)>100000||Math.Abs(pz)>100000)throw Bad("finite_point");}
 static InvalidOperationException Bad(string code)=>new("ordinary_motion_"+code);
 public void Dispose(){lock(gate){if(busy)throw Bad("reentrant_dispose");disposed=true;active=false;route=[];last=null;}}
}
