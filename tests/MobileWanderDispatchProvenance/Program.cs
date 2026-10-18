using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length!=1)throw new ArgumentException("original map25 navigation path");
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(InvalidOperationException){rejected=true;}Check(rejected,label);}
var nav=MetricNavigation.Load(args[0]);var origin=new MetricPoint(nav.Map.SpawnX,nav.Map.SpawnZ);
var lifetime=new MetricLifetime(28732,31,1);object root=new();
var idle=MetricState.Initial(lifetime,origin,new(1,0),nav);
MetricState Begin(double distance)
{
 var target=new[]{new MetricPoint(origin.X+distance,origin.Z),new MetricPoint(origin.X-distance,origin.Z),new MetricPoint(origin.X,origin.Z+distance)}.First(p=>nav.ContainsSegment(origin,p));
 if(!nav.TryPlan(origin,target,out var route,out var code)||!MetricAction.TryEstablish(idle,new(lifetime,1,2),route!,out var plan,out code))throw new Exception(code);
 return plan!.Proposed;
}
NewMobileMetricSnapshot Wrap(MetricState state)=>new(state);
var moving=Begin(1);var original=Wrap(moving);
var proof=New_OrdinarySuccessfulCommand.Capture(7,root,2,original);
Check(ReferenceEquals(proof.SourceSnapshot,original)&&proof.CommandKind==2&&proof.AcceptedFrame==7,"callback keeps exact original snapshot and kind/frame");
Check(proof.MatchesPublication(7,root,lifetime,2,original),"same callback/public state matches");
Check(MetricAction.TryAcceptedCallback(moving,new(lifetime,7),out var advanced,out _),"existing actual metric step planned");
var published=Wrap(advanced!.Proposed);
Check(published.State.Position!=original.State.Position&&published.State.Moving,"public snapshot may advance after the source callback");
Check(proof.MatchesPublication(7,root,lifetime,2,published),"same kind/root/lifetime allows existing post-sync public snapshot");
Check(ReferenceEquals(proof.SourceSnapshot,original)&&proof.SourceSnapshot.State.Position==origin,"later snapshot does not rewrite original callback evidence");
Check(!proof.MatchesPublication(8,root,lifetime,2,published),"old accepted frame cannot label a new frame");
Check(!proof.MatchesPublication(7,new(),lifetime,2,published),"different exact runtime root rejected");
Check(!proof.MatchesPublication(7,root,lifetime with{Generation=32},2,published),"replacement creation generation rejected");
Check(!proof.MatchesPublication(7,root,lifetime with{SelectionEpoch=2},2,published),"new selection lifetime rejected");
Check(!proof.MatchesPublication(7,root,lifetime with{Character=28733},2,published),"different NPC identity rejected");
Check(!proof.MatchesPublication(7,root,lifetime,1,published),"command2 cannot authorize217 by opcode reinterpretation");
var shortMoving=Begin(.05);var shortSnapshot=Wrap(shortMoving);
var shortProof=New_OrdinarySuccessfulCommand.Capture(9,root,2,shortSnapshot);
Check(MetricAction.TryAcceptedCallback(shortMoving,new(lifetime,9),out var arrived,out _)&&!arrived!.Proposed.Moving,"same-frame actual metric command2 reaches its close endpoint");
var arrival=new New_OrdinaryWalkNotification(1,Wrap(arrived!.Proposed),shortProof);
Check(arrival.SuccessfulCommand is not null&&arrival.SuccessfulCommand.SourceSnapshot.State.Moving&&!arrival.Snapshot.State.Moving,"same-frame command2 evidence retained separately from public arrival217");
Check(!shortProof.MatchesPublication(9,root,lifetime,arrival.CommandKind,arrival.Snapshot),"same-frame command2 to stop has no217 source provenance");
var natural=new New_OrdinaryWalkNotification(1,arrival.Snapshot,null);
var chase=new New_OrdinaryWalkNotification(1,arrival.Snapshot,null);
Check(natural.SuccessfulCommand is null&&chase.SuccessfulCommand is null,"natural arrival and NEW immediate stop can remain unproven");
Check(MetricAction.TryStop(moving,new(lifetime,2,1),out var stopped,out _),"existing queued stop metric plan available");
var stopSnapshot=Wrap(stopped!.Proposed);var stopProof=New_OrdinarySuccessfulCommand.Capture(10,root,1,stopSnapshot);
Check(stopProof.MatchesPublication(10,root,lifetime,1,stopSnapshot),"actual command1 callback has its own distinct proof");
Check(!stopProof.MatchesPublication(10,root,lifetime,2,original),"command1 cannot authorize215");
Reject(()=>New_OrdinarySuccessfulCommand.Capture(0,root,2,original),"nonaccepted frame rejected");
Reject(()=>New_OrdinarySuccessfulCommand.Capture(7,root,9,original),"unrelated command kind rejected");
Reject(()=>New_OrdinarySuccessfulCommand.Capture(7,root,1,original),"command1 moving callback mismatch rejected");
Reject(()=>New_OrdinarySuccessfulCommand.Capture(7,root,2,Wrap(idle)),"command2 idle callback mismatch rejected");
Console.WriteLine($"FINALPASS {checks} linked production bridge checks; synthetic callback input and real metric planner, no Host/TCP claim");

namespace Jianxia2.Server.GS.WalkStep
{
 // Test-only immutable envelope: production bridge reads only State. The full
 // runtime class/callers are separately compiled through the existing Wander project.
 public sealed record NewMobileMetricSnapshot(MetricState State);
}
