using Jianxia2.MobileMetric;
int checks=0;
void Check(bool v,string text) { checks++; if(!v) throw new Exception(text); }
if(args.Length!=1) throw new ArgumentException("Provide pinned quanzhou navigation.json.gz path");
FixtureProvenance.Verify(args[0]);
NavigationStructureTests.Run(args[0],Check);
var nav=MetricNavigation.Load(args[0]); var life=new MetricLifetime(1,1,1);
MetricState Initial(MetricPoint p) => MetricState.Initial(life,p,new(0,1),nav);
MetricState Walk(MetricState s,MetricPoint target,ulong command=1)
{
    Check(nav.TryPlan(s.Position,target,out var route,out var code),"route "+code);
    Check(MetricAction.TryEstablish(s,new(life,command,2),route!,out var p,out code),"establish "+code);
    Check(ReferenceEquals(p!.Expected,s),"expected reference"); Check(s.Position==p.Proposed.Position,"establishment does not move");
    return p.Proposed;
}
MetricState Step(MetricState s,ulong frame)
{
    Check(MetricAction.TryAcceptedCallback(s,new(life,frame),out var plan,out var code),"step "+code);
    Check(plan!.DistanceConsumed<=MetricAction.FrameBudget+1e-12,"bounded frame distance");
    Check(plan.Expected.Revision+1==plan.Proposed.Revision,"revision"); return plan.Proposed;
}
MetricPoint? center=null;
for(int x=20;x<150 && center is null;x++) for(int z=20;z<120 && center is null;z++)
{
    var p=new MetricPoint(x,z); var targets=new[]{new MetricPoint(x+8,z),new MetricPoint(x,z+8),new MetricPoint(x+8/Math.Sqrt(2),z+8/Math.Sqrt(2))};
    if(nav.Contains(p) && targets.All(q=>nav.ContainsSegment(p,q))) center=p;
}
Check(center.HasValue,"real nav clear test domain"); var origin=center!.Value;
var targets2=new[]{new MetricPoint(origin.X+8,origin.Z),new MetricPoint(origin.X,origin.Z+8),new MetricPoint(origin.X+8/Math.Sqrt(2),origin.Z+8/Math.Sqrt(2))};
foreach(var target in targets2)
{
    var s=Walk(Initial(origin),target); var unchanged=s;
    Check(!MetricAction.TryAcceptedCallback(s,new(life,0),out _,out _),"zero frame refusal");
    for(ulong i=1;i<=18;i++) s=Step(s,i);
    Check(Math.Abs(MetricPoint.Distance(origin,s.Position)-4)<1e-10,"equal metric X/Z/diagonal speed");
    Check(unchanged.Position==origin,"plans never mutate initial owner");
    Check(!MetricAction.TryAcceptedCallback(s,new(life,18),out _,out _),"repeat frame refusal");
    var jumped=Step(s,10000); Check(Math.Abs(MetricPoint.Distance(s.Position,jumped.Position)-MetricAction.FrameBudget)<1e-10,"no skipped-frame catchup");
    ulong f=19; for(;s.Moving && f<100;f++) s=Step(s,f);
    var wire=target.ToWire(); Check(s.Position==new MetricPoint(wire.X,wire.Z),"exact final quantized target");
    Check(MetricPoint.Distance(s.Position,target)<MetricNavigation.TargetQuantizationBound,"arrival less than interaction radius");
    var idle=Step(s,f); Check(idle.Position==s.Position && !idle.Moving,"idle callback no motion");
}
var moving=Walk(Initial(origin),targets2[0]);
Check(nav.TryPlan(origin,targets2[1],out var replacement,out _),"replacement route");
Check(!MetricAction.TryEstablish(moving,new(life,2,2),replacement!,out _,out _),"overlap refused");
Check(!MetricAction.TryStop(moving,new(new(1,1,2),2,1),out _,out _),"old epoch refused");
Check(MetricAction.TryStop(moving,new(life,2,1),out var stop,out _),"stop");
Check(stop!.BecameIdle && stop.Proposed.Position==moving.Position,"stop actual authority point only");
Check(!MetricAction.TryStop(stop.Proposed,new(life,2,1),out _,out _),"duplicate command refused");
Check(!nav.TryPlan(origin,new(double.NaN,1),out _,out _),"NaN refused");
Check(!nav.TryPlan(origin,new(double.PositiveInfinity,1),out _,out _),"infinity refused");
Check(!nav.TryPlan(origin,new(100001,1),out _,out _),"domain refused");
Check(!nav.TryPlan(origin,new(-99999,-99999),out _,out _),"blocked target refused");
var zero=Walk(Initial(origin),origin); zero=Step(zero,1); Check(!zero.Moving && zero.Position==origin,"zero path exact bounded arrival");
Check(MetricProjection.TryBusinessMirror(origin,out var mirror),"business inverse");
Check(mirror.ScriptX==(int)Math.Floor(mirror.XQ16/65536d),"script mirror floor");
Check(!MetricProjection.TryBusinessMirror(new(100000,100000),out _),"projection domain independently refused");
Console.WriteLine($"PASS {checks} assertions; center={origin}; pure metric plans, real pinned navigation; no live authority");
