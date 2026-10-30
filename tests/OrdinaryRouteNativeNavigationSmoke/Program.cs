using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
using Route=Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryChaseRoute;
var root=Path.GetFullPath(args[0]);var asset=Path.GetFullPath(args[1]);
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(root,"config/configured-world/maps.NEW168-170.v1.json"),Path.Combine(asset,"client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
var registry=All31Registry.LoadFile(Path.Combine(root,"config/new-configured-world/all31-monster-registry.v1.json"));
int checks=0;void Check(bool yes,string name){if(!yes)throw new Exception(name);checks++;}
var output=new List<object>();
foreach(var c in new[]{(Id:100013155u,X:-40.242801666259766,Z:-16.936598000340762),(Id:100013200u,X:23.898070535679263,Z:-11.110600204467774)})
{
 var source=registry.Monsters[c.Id];double x=source.X,z=source.Z,heading=0;var route=new Route();int plans=0,ticks=0;bool stopped=false;var steps=new List<object>();
 Check(!catalog.ContainsSegment(1,x,z,c.X,c.Z),"real direct segment blocked");
 var scope=new Route.Scope(1,1,"fixture-instance",c.Id,1,1);
 for(int i=0;i<200;i++)
 {
  var step=route.Next(scope,1000+i*200,x,z,heading,c.X,c.Z,source.X,source.Z,
   (a,b,d,e)=>catalog.ContainsSegment(1,a,b,d,e),
   (a,b,d,e)=>{plans++;return catalog.FindAuthoritativePath(1,a,b,d,e)?.Select(p=>new Route.Point(p.X,p.Z)).ToArray();});
  Check(!step.Retire,"route must remain active");
  double advance=Math.Sqrt((step.X-x)*(step.X-x)+(step.Z-z)*(step.Z-z));
  Check(advance<=.40000001,"maximum 0.4m step");
  Check(catalog.ContainsSegment(1,x,z,step.X,step.Z),"no corner shortcut/wall crossing");
  Check(Math.Sqrt((step.X-source.X)*(step.X-source.X)+(step.Z-source.Z)*(step.Z-source.Z))<=12,"source leash");
  if(step.NeedsNavigation)Check(catalog.TryResolveMovementStep(1,x,z,step.X,step.Z,out _),"actual resolver accepts step");
  x=step.X;z=step.Z;heading=step.Heading;ticks++;
  bool visible=catalog.ContainsSegment(1,x,z,c.X,c.Z);double distance=Math.Sqrt((c.X-x)*(c.X-x)+(c.Z-z)*(c.Z-z));
  steps.Add(new{Tick=i,X=x,Z=z,step.Heading,step.Moving,step.NeedsNavigation,Advance=advance,Distance=distance,Visible=visible,Plans=plans});
  if(!step.Moving&&visible&&distance<=1.20000001){stopped=true;break;}
 }
 Check(stopped,"visible contact within bounded ticks");Check(plans==1,"single cached plan no per-tick Astar");
 var held=route.Next(scope,1000+ticks*200,x,z,heading,c.X,c.Z,source.X,source.Z,
  (a,b,d,e)=>catalog.ContainsSegment(1,a,b,d,e),
  (a,b,d,e)=>{plans++;return catalog.FindAuthoritativePath(1,a,b,d,e)?.Select(p=>new Route.Point(p.X,p.Z)).ToArray();});
 Check(!held.Moving&&!held.NeedsNavigation&&!held.Retire,"following contact tick remains stationary");
 Check(held.X==x&&held.Z==z,"no epsilon arrival drift");
 output.Add(new{c.Id,Goal=new{c.X,c.Z},Ticks=ticks,Plans=plans,Steps=steps});
}
int nativeChecks=checks;
bool NearWall(double a,double b,double c,double d)=>!((a<.25&&c>.25||c<.25&&a>.25)&&Math.Min(b,d)<1);
var firstOwner=new Route.Scope(1,1,"owner-instance",1,1,1);
var changedOwners=new[]{firstOwner with{Map=2},firstOwner with{Epoch=2},firstOwner with{Instance="new-instance"},firstOwner with{Entity=2},firstOwner with{Generation=2},firstOwner with{PlayerLife=2}};
foreach(var changed in changedOwners)
{
 var cache=new Route();int plans=0;
 IReadOnlyList<Route.Point> Find(double a,double b,double c,double d){plans++;return [new(0,1.5),new(.5,1.5),new(c,d)];}
 var first=cache.Next(firstOwner,0,0,0,0,.5,0,0,0,NearWall,Find);
 Check(first.Moving&&plans==1,"fixture establishes cached route");
 var next=cache.Next(changed,200,first.X,first.Z,first.Heading,.5,0,0,0,NearWall,Find);
 Check(plans==2&&next.Moving&&!next.Retire,"each scope field invalidates cache and query timer");
 Check(NearWall(first.X,first.Z,next.X,next.Z),"new scope still validates actual segment");
}
{
 var cache=new Route();int plans=0;
 IReadOnlyList<Route.Point> Find(double a,double b,double c,double d){plans++;return [new(0,1.5),new(.5,1.5),new(c,d)];}
 var first=cache.Next(firstOwner,0,0,0,0,.5,0,0,0,NearWall,Find);
 var mismatch=cache.Next(firstOwner,200,-.1,.4,0,.5,0,0,0,NearWall,Find);
 Check(plans==1&&!mismatch.Moving&&!mismatch.Retire&&!mismatch.NeedsNavigation,"position mismatch invalidates route but preserves replan throttle");
 Check(mismatch.X==-.1&&mismatch.Z==.4,"position mismatch never snaps to old route");
 var retry=cache.Next(firstOwner,1000,-.1,.4,0,.5,0,0,0,NearWall,Find);
 Check(plans==2&&retry.Moving&&!retry.Retire,"position mismatch replans from current pose at deadline");
}
{
 var cache=new Route();
 var step=cache.Next(firstOwner,0,0,0,0,.5,0,0,0,NearWall,(_,_,_,_)=>new Route.Point[]{new(0,0),new(0,0),new(0,1.5),new(.5,1.5),new(.5,0)});
 Check(step.Moving&&step.NeedsNavigation&&!step.Retire,"coincident leading corners skipped without division zero");
 Check(double.IsFinite(step.X)&&double.IsFinite(step.Z)&&double.IsFinite(step.Heading)&&step.X==0&&Math.Abs(step.Z-.4)<1e-12,"coincident corner returns finite bounded step");
}
Console.WriteLine(JsonSerializer.Serialize(new{NativeChecks=nativeChecks,PolicyChecks=checks-nativeChecks,Scope="actual proposed route helper plus native map1 navigation; fixture owner and target, no Host",Checks=checks,Candidates=output},new JsonSerializerOptions{WriteIndented=true}));
