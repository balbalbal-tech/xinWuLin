using System.Text.Json;
using Jianxia2.MobileMetric;
long count=0;void Check(bool value,string label){count++;if(!value)throw new InvalidOperationException(label);}
var nav=MetricNavigation.Load(args[0]);
// The persistence contract is numeric canonical-value preservation only; no live save adapter exists here.
foreach(var point in new[]{new MetricPoint(75.31600000000002,78.8006),new MetricPoint(-0d,double.Epsilon),new MetricPoint(99999.99999999999,-99999.99999999999)})
{
 var clone=JsonSerializer.Deserialize<MetricPoint>(JsonSerializer.Serialize(point));
 Check(BitConverter.DoubleToInt64Bits(clone.X)==BitConverter.DoubleToInt64Bits(point.X)&&BitConverter.DoubleToInt64Bits(clone.Z)==BitConverter.DoubleToInt64Bits(point.Z),"binary64 position JSON exact roundtrip");
 Check(point.IsValid,"roundtrip bounded points");
}
var points=new List<MetricPoint>();
for(int x=10;x<=145;x+=5)for(int z=10;z<=100;z+=5){var p=new MetricPoint(x,z);if(nav.Contains(p))points.Add(p);}
MetricRoute? route=null;
foreach(var from in points){foreach(var to in points){if(MetricPoint.Distance(from,to)<5||MetricPoint.Distance(from,to)>50)continue;if(nav.TryPlan(from,to,out var candidate,out _)&&candidate!.Waypoints.Count>=2){route=candidate;break;}}if(route is not null)break;}
Check(route is not null,"actual Unity provider route crosses multiple waypoints");
var life=new MetricLifetime(2,3,4);var initial=MetricState.Initial(life,route!.Origin,new(0,1),nav);
Check(MetricAction.TryEstablish(initial,new(life,1,2),route,out var established,out _),"actual provider route establishes");
var state=established!.Proposed;double consumed=0;bool crossedWithRemainder=false;ulong frame=1;
while(state.Moving&&frame<2000)
{
 var previous=state;Check(MetricAction.TryAcceptedCallback(previous,new(life,frame),out var plan,out _),"real nav multisegment callback");state=plan!.Proposed;
 Check(plan.DistanceConsumed<=MetricAction.FrameBudget+1e-12,"cross waypoint uses one shared budget");
 Check(MetricPoint.Distance(previous.Position,state.Position)<=MetricAction.FrameBudget+1e-12,"actual displacement bounded");
 if(state.Moving&&state.WaypointIndex>previous.WaypointIndex){crossedWithRemainder=true;Check(Math.Abs(plan.DistanceConsumed-MetricAction.FrameBudget)<1e-10,"remaining budget crosses corner rather than resetting");}
 Check(nav.Contains(state.Position)&&nav.ContainsSegment(previous.Position,state.Position)||state.WaypointIndex!=previous.WaypointIndex||!state.Moving,"provider stays on segment path");
 var clone=JsonSerializer.Deserialize<MetricPoint>(JsonSerializer.Serialize(state.Position));
 Check(BitConverter.DoubleToInt64Bits(clone.X)==BitConverter.DoubleToInt64Bits(state.Position.X)&&BitConverter.DoubleToInt64Bits(clone.Z)==BitConverter.DoubleToInt64Bits(state.Position.Z),"moving canonical position binary64 roundtrip");
 consumed+=plan.DistanceConsumed;frame++;
}
Check(!state.Moving&&state.Position==route.Destination,"exact final float-quantized destination");
Check(crossedWithRemainder,"actual tested frame crossed waypoint with remaining budget");
Check(Math.Abs(consumed-route.Length)<1e-8,"sum consumed matches bounded entire route length");
Check(initial.Position==route.Origin&&initial.Revision==0,"immutable original state never authority mutated");
Check(!MetricAction.TryAcceptedCallback(state,new(new(2,3,5),frame),out _,out _),"wrong lifetime callback refused");
Check(!MetricAction.TryEstablish(state,new(life,2,1),route,out _,out _),"wrong source command number refused");
foreach(var value in new[]{double.NaN,double.PositiveInfinity,double.NegativeInfinity,100001d})Check(!nav.TryPlan(route.Origin,new(value,0),out _,out _),"finite bounded target refused");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",assertions=count,waypoints=route.Waypoints.Count,frames=frame-1,routeLength=route.Length,consumed,scope="pure metric plans and numeric persistence only; no live FIFO callback admission or save implementation"}));
