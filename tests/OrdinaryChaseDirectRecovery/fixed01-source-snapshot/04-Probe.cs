using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.ConfiguredWorld;
using R=Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryChaseRoute;
static class Probe
{
 static int checks;
 static void Check(bool x,string label){if(!x)throw new Exception(label);Console.WriteLine($"PASS {++checks} {label}");}
 static double D(double x,double z,double a,double b)=>Math.Sqrt((x-a)*(x-a)+(z-b)*(z-b));
 static bool Same(NewConfiguredOrdinaryChasePolicy.Step a,NewConfiguredOrdinaryChasePolicy.Step b)=>D(a.X,a.Z,b.X,b.Z)<1e-8&&a.NeedsNavigation==b.NeedsNavigation&&a.Retire==b.Retire;
 public sealed record Witness(int Variant,int Tick,double X,double Z,double GoalX,double GoalZ,double ActualX,double ActualZ,double DirectX,double DirectZ,int Plans);
 static readonly R.Scope Scope=new(1,1,"direct-recovery-fixture",100013155,1,1);
 internal static void Run(string root,string phase)
 {
  bool candidate=phase=="Candidate";
  bool Wall(double x,double z,double tx,double tz)=>!((Math.Min(x,tx)<1&&Math.Max(x,tx)>1)&&Math.Min(z,tz)<1.5);
  int plans=0;IReadOnlyList<R.Point> ControlledPath(double x,double z,double tx,double tz){plans++;return [new(0,2),new(3,2),new(tx,tz)];}
  var route=new R();double x=0,z=0;Witness? proof=null;
  for(int i=0;i<40;i++)
  {
   var direct=NewConfiguredOrdinaryChasePolicy.Next(x,z,0,3,0,0,0);
   bool full=Wall(x,z,3,0);int before=plans;
   var step=route.Next(Scope,i*200,x,z,0,3,0,0,0,Wall,ControlledPath);
   Check(!step.Retire&&D(x,z,step.X,step.Z)<=.40000001&&Wall(x,z,step.X,step.Z),"controlled geometry bounded valid step");
   if(before>0&&full&&D(x,z,3,0)>1.2+1e-8&&proof is null)
   {
    proof=new(0,i,x,z,3,0,step.X,step.Z,direct.X,direct.Z,plans);
    Check(candidate?Same(step,direct):!Same(step,direct),candidate?"candidate recovers direct at first full LOS":"old cached detour remains despite full LOS (observation, not intended failure)");
    Check(plans==before,"LOS recovery makes no FindPath call");
   }
   if(!full&&before>0)Check(plans==before,"blocked full LOS keeps cached route without query");
   if(step.NeedsNavigation){x=step.X;z=step.Z;}
   if(!step.Moving)break;
  }
  Check(proof is not null,"controlled first-visible witness found");
  if(candidate)
  {
   var old=JsonSerializer.Deserialize<Witness>(File.ReadAllText(Path.Combine(root,"baseline-controlled.json")))!;
   Check(proof!.Tick==old.Tick&&D(proof.X,proof.Z,old.X,old.Z)<1e-8,"candidate and old reach exact same pre-change geometry");
  }
  else File.WriteAllText(Path.Combine(root,"baseline-controlled.json"),JsonSerializer.Serialize(proof));
  Check(Math.Abs(D(x,z,3,0)-1.2)<1e-7,"contact stays1.2 without overshoot");
  var touch=route.Next(Scope,10000,x,z,41,3,0,0,0,Wall,ControlledPath);Check(!touch.Moving&&!touch.NeedsNavigation&&!touch.Retire,"contact remains stopped");
  var leash=new R().Next(Scope,0,0,0,0,12.1,0,0,0,(_,_,_,_)=>true,(_,_,_,_)=>throw new Exception("leash must precede navigation"));Check(leash.Retire&&!leash.NeedsNavigation,"existing leash rejects before navigation");
  // A near-contact wall is never bypassed merely because the proposed short step is zero.
  bool Near(double a,double b,double c,double d)=>!((a<.25&&c>.25||c<.25&&a>.25)&&Math.Min(b,d)<1);
  int queries=0;IReadOnlyList<R.Point> NearPath(double a,double b,double c,double d){queries++;return[new(0,1.5),new(.5,1.5),new(c,d)];}
  var q=new R();var first=q.Next(Scope,0,0,0,0,.5,0,0,0,Near,NearPath);
  Check(first.Moving&&first.Z==.4&&queries==1,"blocked near contact routes instead of false stop");
  var drift=q.Next(Scope,200,first.X+.1,first.Z,0,.5,0,0,0,Near,NearPath);Check(!drift.Moving&&!drift.NeedsNavigation&&queries==1,"pose drift preserves query cooldown");
  q.Reset();queries=0;first=q.Next(Scope,0,0,0,0,.5,0,0,0,Near,NearPath);
  var changed=q.Next(Scope with{Epoch=2},100,0,0,0,.5,0,0,0,Near,NearPath);Check(changed.Moving&&queries==2,"scope replacement resets path and budget");
  // Explicit dynamic-query fixture isolates throttle; geometry permission is supplied by the caller.
  int stage=0,dynamicPlans=0;var dyn=new R();
  bool Dynamic(double a,double b,double c,double d)=>stage==1||(stage==0&&!((Math.Min(a,c)<.1&&Math.Max(a,c)>.1)&&Math.Min(b,d)<1.5));
  IReadOnlyList<R.Point> DynamicPath(double a,double b,double c,double d){dynamicPlans++;return[new(0,2),new(3,2),new(c,d)];}
  var d0=dyn.Next(Scope,0,0,0,0,3,0,0,0,Dynamic,DynamicPath);
  Check(dynamicPlans==1&&!d0.Retire&&d0.Moving&&d0.NeedsNavigation&&d0.X==0&&d0.Z==.4,"dynamic initial blocked step really establishes cached path and original query budget");
  stage=1;var d1=dyn.Next(Scope,200,d0.X,d0.Z,0,3,0,0,0,Dynamic,DynamicPath);
  stage=2;var d2=dyn.Next(Scope,400,d1.X,d1.Z,0,3,0,0,0,Dynamic,DynamicPath);
  Check(dynamicPlans==1,"reblocking cannot reset1s path query limit");
  if(candidate)Check(!d2.Retire&&!d2.Moving&&!d2.NeedsNavigation,"candidate waits rather than replanning before original budget");
  VerifyMap(root,candidate);
  File.WriteAllText(Path.Combine(root,phase.ToLowerInvariant()+"-checks.json"),JsonSerializer.Serialize(new{phase,checks,scope="policy+actual pinned map geometry; no Session/Store/Host"}));
  Console.WriteLine($"PASS {phase} checks={checks}");
 }
 static void VerifyMap(string root,bool candidate)
 {
  var nav=NavigationMesh.Load(Path.Combine(root,"donor/map1-navigation.json.gz"));Check(nav.IsNative,"actual native map1 geometry");
  const double sx=-38.242801666259766,sz=-20.400699615478516,gx=-40.242801666259766,gz=-16.936598000340762;
  bool Segment(double a,double b,double c,double d)=>nav.Contains((float)a,(float)b)&&nav.Contains((float)c,(float)d)&&nav.ContainsSegment(new((float)a,0,(float)b),new((float)c,0,(float)d));
  Check(!Segment(sx,sz,gx,gz),"pinned map1 source-to-goal blocked");
  Witness? expected=candidate?JsonSerializer.Deserialize<Witness>(File.ReadAllText(Path.Combine(root,"baseline-map.json"))):null;
  Witness? found=null;int firstVariant=expected?.Variant??0,lastVariant=expected?.Variant??8;
  for(int v=firstVariant;v<=lastVariant&&found is null;v++)
  {
   var r=new R();double x=sx,z=sz;int plans=0;
   IReadOnlyList<R.Point>? Find(double a,double b,double c,double d){plans++;return nav.FindPath(new((float)a,0,(float)b),new((float)c,0,(float)d))?.Select(p=>new R.Point(p.X,p.Z)).ToArray();}
   for(int tick=0;tick<60;tick++)
   {
    double angle=(v-1)*Math.PI/4,tx=gx+(v>0&&tick>=4?.4*Math.Cos(angle):0),tz=gz+(v>0&&tick>=4?.4*Math.Sin(angle):0);
    if(!nav.Contains((float)tx,(float)tz))break;
    var direct=NewConfiguredOrdinaryChasePolicy.Next(x,z,0,tx,tz,sx,sz);int before=plans;bool full=Segment(x,z,tx,tz);
    var step=r.Next(Scope,tick*200,x,z,0,tx,tz,sx,sz,Segment,Find);
    if(step.Retire)break;
    Check(D(x,z,step.X,step.Z)<=.40000001&&Segment(x,z,step.X,step.Z),"map1 authoritative segment and step bound");
    bool atExpected=expected is not null&&tick==expected.Tick;
    if((!candidate&&before>0&&full&&!Same(step,direct)&&D(x,z,tx,tz)>1.2+1e-8)||atExpected)
    {
     if(candidate){Check(D(x,z,expected!.X,expected.Z)<1e-7&&D(tx,tz,expected.GoalX,expected.GoalZ)<1e-7,"same real map witness inputs");Check(full&&Same(step,direct),"candidate actual map complete LOS recovers direct");Check(plans==before,"real map recovery no extra query");}
     found=new(v,tick,x,z,tx,tz,step.X,step.Z,direct.X,direct.Z,plans);break;
    }
    if(step.NeedsNavigation){x=step.X;z=step.Z;}if(!step.Moving)break;
   }
  }
  Check(found is not null,"bounded map1 search finds actual cached-detour witness; otherwise unverified and stop");
  File.WriteAllText(Path.Combine(root,candidate?"candidate-map.json":"baseline-map.json"),JsonSerializer.Serialize(found));
 }
}
