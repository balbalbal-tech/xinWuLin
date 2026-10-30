using Jianxia2.BusinessHost.ConfiguredWorld;
using R=Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryChaseRoute;
int checks=0;void Check(bool x,string label){if(!x)throw new Exception(label);checks++;}
var owner=new R.Scope(1,1,"instance",1,1,1);var r=new R();int plans=0;
bool Wall(double x,double z,double tx,double tz)=>!(Math.Min(x,tx)<1&&Math.Max(x,tx)>1&&Math.Min(z,tz)<1.5);
IReadOnlyList<R.Point>? Path(double x,double z,double tx,double tz){plans++;return [new(0,2),new(3,2),new(tx,tz)];}
double x=0,z=0;long now=0;bool moved=false;
for(int i=0;i<100;i++)
{
 var s=r.Next(owner,now,x,z,0,3,0,0,0,Wall,Path);Check(!s.Retire,"route retained");
 Check(Math.Sqrt((s.X-x)*(s.X-x)+(s.Z-z)*(s.Z-z))<=.40000001,"step bound");Check(Wall(x,z,s.X,s.Z),"no wall cut");
 if(s.NeedsNavigation){moved=true;x=s.X;z=s.Z;}now+=200;
 if(!s.Moving&&Math.Abs(Math.Sqrt((x-3)*(x-3)+z*z)-1.2)<1e-7)break;
}
Check(moved&&plans==1,"cached one query");Check(Math.Abs(Math.Sqrt((x-3)*(x-3)+z*z)-1.2)<1e-7,"stop at visible 1.2 without overshoot");
var turn=r.Next(owner,now,x,z,17,3,0,0,0,Wall,Path);Check(!turn.Moving&&!turn.NeedsNavigation&&!turn.Retire,"near facing preserves stop");
// Closed near wall must route even at Euclidean distance <1.2.
r.Reset();plans=0;bool NearWall(double a,double b,double c,double d)=>!((a<.25&&c>.25||c<.25&&a>.25)&&Math.Min(b,d)<1);
IReadOnlyList<R.Point> NearPath(double a,double b,double c,double d){plans++;return [new(0,1.5),new(.5,1.5),new(c,d)];}
var near=r.Next(owner,0,0,0,0,.5,0,0,0,NearWall,NearPath);Check(near.Moving&&near.Z>0&&plans==1,"near blocked route not false contact");
// Cached goal moving more than .5m waits until 1 second before another blocked path query.
var waiting=r.Next(owner,200,near.X,near.Z,0,.8,-.5,0,0,NearWall,NearPath);Check(!waiting.Retire,"goal change does not teleport");Check(plans==1,"goal change query throttle");
// Invalid scope cannot retain a prior path or throttle.
var nextOwner=owner with{Epoch=2};var fresh=r.Next(nextOwner,300,0,0,0,.5,0,0,0,NearWall,NearPath);Check(plans==2&&fresh.Z>0,"epoch clears cached path and throttle");
foreach(var bad in new IReadOnlyList<R.Point>?[]{null,[],[new(double.NaN,0)],[new(13,0)],[new(0,2)],Enumerable.Range(0,65).Select(i=>new R.Point(0,2)).ToArray()})
{
 r.Reset();var badStep=r.Next(owner,0,0,0,0,.5,0,0,0,NearWall,(_,_,_,_)=>bad);Check(badStep.Retire&&!badStep.Moving&&badStep.X==0&&badStep.Z==0,"invalid route retires in place");
}
r.Reset();var leash=r.Next(owner,0,0,0,0,12.1,0,0,0,(_,_,_,_)=>true,(_,_,_,_)=>throw new Exception("must not plan"));Check(leash.Retire,"outside leash no plan");
foreach(var changed in new[]{owner with{Map=2},owner with{Instance="other"},owner with{Entity=2},owner with{Generation=2},owner with{PlayerLife=2}})
{
 r.Reset();plans=0;_=r.Next(owner,0,0,0,0,.5,0,0,0,NearWall,NearPath);
 var scoped=r.Next(changed,100,0,0,0,.5,0,0,0,NearWall,NearPath);
 Check(plans==2&&scoped.Z>0,"each scope component clears route and budget");
}
r.Reset();plans=0;var origin=r.Next(owner,0,0,0,0,.5,0,0,0,NearWall,NearPath);
var drift=r.Next(owner,200,origin.X+.1,origin.Z,0,.5,0,0,0,NearWall,NearPath);
Check(!drift.Moving&&!drift.NeedsNavigation&&drift.X==origin.X+.1&&drift.Z==origin.Z&&plans==1,"pose coordinate deviation invalidates cached route and waits");
r.Reset();var duplicate=r.Next(owner,0,0,0,0,.5,0,0,0,NearWall,(a,b,c,d)=>new R.Point[]{new(a,b),new(a,b),new(0,1.5),new(.5,1.5),new(c,d)});
Check(duplicate.Z==.4&&!duplicate.Retire,"duplicate zero-length corners safely skipped");
r.Reset();var longPath=Enumerable.Range(0,60).Select(i=>new R.Point(0,2+i%2)).Append(new R.Point(.5,0)).ToArray();
var tooLong=r.Next(owner,0,0,0,0,.5,0,0,0,NearWall,(_,_,_,_)=>longPath);
Check(tooLong.Retire&&!tooLong.NeedsNavigation,"route length cap independent from corner cap");
Console.WriteLine($"PASS bounded detour policy checks={checks}");
