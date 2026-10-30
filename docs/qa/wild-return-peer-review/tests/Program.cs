using Jianxia2.BusinessHost.ConfiguredWorld;
using R=Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryReturnRoute;
using P=Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryProximityAcquisition;
int count=0;void Check(bool v,string name){if(!v)throw new Exception(name);Console.WriteLine($"PASS {++count} {name}");}
var scope=new R.Scope(1,3,1,"instance",634,1,1);bool Clear(double x,double z,double tx,double tz)=>true;
IReadOnlyList<R.Point>? NoFind(double x,double z,double tx,double tz)=>throw new Exception("unexpected find");
var route=new R(scope,0,0,0);var first=route.Next(scope,0,2,0,0,Clear,NoFind);Check(first.X==1.6&&first.Moving&&first.NeedsNavigation&&first.Terminal==R.End.None,"first exact .4m source-home step");
var early=route.Next(scope,199,first.X,first.Z,first.Heading,Clear,NoFind);Check(!early.NeedsNavigation&&early.X==first.X,"no movement before200ms");
var late=route.Next(scope,5000,first.X,first.Z,first.Heading,Clear,NoFind);Check(Math.Abs(late.X-1.2)<1e-9,"long pause never catch-up");
var step=late;long now=5200;while(step.Terminal==R.End.None){var old=step;step=route.Next(scope,now,step.X,step.Z,step.Heading,Clear,NoFind);Check(Math.Sqrt(Math.Pow(step.X-old.X,2)+Math.Pow(step.Z-old.Z,2))<=.400001,"bounded each terminal-route step");now+=200;}
Check(step.Terminal==R.End.Arrived&&!step.Moving&&Math.Abs(step.X)<=R.HomeTolerance,"arrives sourcehome no1.2 contact stop");Check(route.Next(scope,now,0,0,0,Clear,NoFind).Terminal==R.End.Rejected,"terminal cannot restart implicitly");
foreach(var other in new[]{scope with{Connection=2},scope with{Map=25},scope with{Epoch=2},scope with{Instance="other"},scope with{Entity=635},scope with{Generation=2},scope with{PlayerLife=2}}){var r=new R(scope,0,0,0);Check(r.Next(other,0,2,0,0,Clear,NoFind).Terminal==R.End.Rejected,"changed scope rejects old route");Check(r.Next(scope,200,2,0,0,Clear,NoFind).Terminal==R.End.Rejected,"old scope return does not revive retired intent");}
var deadline=new R(scope,0,0,0);var pre=deadline.Next(scope,29999,2,0,0,Clear,NoFind);Check(pre.Terminal==R.End.None,"strict predeadline may progress");Check(deadline.Next(scope,30000,pre.X,0,0,Clear,NoFind).Terminal==R.End.Rejected,"absolute30s not extended by last progress");
Check(new R(scope,0,0,100).Next(scope,99,2,0,0,Clear,NoFind).Terminal==R.End.Rejected,"backward clock failclosed");
Check(new R(scope,0,0,0).Next(scope,0,double.NaN,0,0,Clear,NoFind).Terminal==R.End.Rejected,"nonfinite current position rejected");Check(new R(scope,double.NaN,0,0).Next(scope,0,2,0,0,Clear,NoFind).Terminal==R.End.Rejected,"nonfinite sourcehome rejected");Check(new R(scope,0,0,0).Next(scope,0,12.01,0,0,Clear,NoFind).Terminal==R.End.Rejected,"outside source leash not snapped");
var drift=new R(scope,0,0,0);drift.Next(scope,0,2,0,0,Clear,NoFind);Check(drift.Next(scope,200,1,0,0,Clear,NoFind).Terminal==R.End.Rejected,"unowned pose drift rejects cached route");
bool BlockDirect(double x,double z,double tx,double tz)=>!(x==2&&z==0&&tx==0&&tz==0);
IReadOnlyList<R.Point> Corners(double x,double z,double tx,double tz)=>new[]{new R.Point(2,1),new R.Point(0,1),new R.Point(0,0)};
var corner=new R(scope,0,0,0);var a=corner.Next(scope,0,2,0,0,BlockDirect,Corners);a=corner.Next(scope,200,a.X,a.Z,a.Heading,BlockDirect,Corners);a=corner.Next(scope,400,a.X,a.Z,a.Heading,BlockDirect,Corners);Check(a.X==2&&a.Z==1,"finish current corner without spending spare distance past wall");
Check(new R(scope,0,0,0).Next(scope,0,2,0,0,BlockDirect,(x,z,tx,tz)=>null).Terminal==R.End.Rejected,"missing native path rejected");
foreach(int n in new[]{64,65}){var path=Enumerable.Range(0,n-1).Select(i=>new R.Point(1.99-i*.001,0)).Append(new R.Point(0,0)).ToArray();var r=new R(scope,0,0,0);var q=r.Next(scope,0,2,0,0,BlockDirect,(x,z,tx,tz)=>path);Check((q.Terminal==R.End.Rejected)==(n==65),"64 vs65 path corner bound");}
var longPath=new[]{new R.Point(12,0),new R.Point(-12,0),new R.Point(12,0),new R.Point(0,0)};Check(new R(scope,0,0,0).Next(scope,0,2,0,0,BlockDirect,(x,z,tx,tz)=>longPath).Terminal==R.End.Rejected,"cumulative48m cap even all points insideleash");
Check(new R(scope,0,0,0).Next(scope,0,2,0,0,BlockDirect,(x,z,tx,tz)=>new[]{new R.Point(1,0)}).Terminal==R.End.Rejected,"path must end at originalhome");Check(new R(scope,0,0,0).Next(scope,0,2,0,0,BlockDirect,(x,z,tx,tz)=>new[]{new R.Point(double.NaN,0),new R.Point(0,0)}).Terminal==R.End.Rejected,"nonfinite native path rejected");
var ps=new P.Scope(1,3,1,"instance",1);var candidate=new P.Candidate(634,1,1,3,1183,4058,true,true,0,0,0,0);
P Gate(){var g=new P();g.Select(ps,0,false,30,0,()=>new[]{candidate},Clear);g.Retire(634,1,1,10000);return g;}
Check(Gate().Select(ps,11999,false,1,0,()=>new[]{candidate},Clear)==null,"terminaltime backoff before2s rejects");Check(Gate().Select(ps,12000,false,1,0,()=>new[]{candidate},Clear)!=null,"terminaltime exact2s permits normal acquire");Check(Gate().Select(ps,12000,false,13,0,()=>new[]{candidate},Clear)==null,"outside12 static player cannot6m reacquire");
Console.WriteLine($"PASS TOTAL {count} ACTUAL_RETURN_HELPER_AND_PROXIMITY_GATE_NO_HOST_NO_ENGINE");
