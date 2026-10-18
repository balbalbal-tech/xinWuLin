using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using WorldPacket=Jianxia2.MobileWorldProtocol.Packet;

if(args.Length!=3)throw new ArgumentException("source-root maps-s-pak fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
Directory.CreateDirectory(output);int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(Exception e)when(e is ArgumentException or InvalidDataException){rejected=true;}Check(rejected,label);}
string navPath=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
var nav=NavigationMesh.Load(navPath);var metricNav=MetricNavigation.Load(navPath);
var origin=new Vector3f((float)metricNav.Map.SpawnX,0,(float)metricNav.Map.SpawnZ);
var from=new MetricPoint(origin.X,origin.Z);
Vector3f target=default;List<Vec3>? route=null;
foreach(var candidate in new[]{new Vec3(42.666668f,0,66.13333f),new Vec3(32.96f,0,75.02f),new Vec3(36.716667f,0,69.058334f),new Vec3(74.416f,0,79.4823f)})
{
    var p=nav.Closest(candidate);var r=nav.FindPath(new(origin.X,0,origin.Z),p);
    if(r is null||r.Count<2||nav.ContainsSegment(new(origin.X,0,origin.Z),p))continue;
    var points=r.Select(v=>new MetricPoint(v.X,v.Z)).ToArray();
    if(!metricNav.TryAcceptPath(from,new(p.X,p.Z),points,out _,out _))continue;
    target=new(p.X,0,p.Z);route=r;break;
}
Check(route is not null,"real map25 route has multiple corners and blocked direct chord");
var supplied=route!.Select(p=>new MetricPoint(p.X,p.Z)).ToArray();
Check(metricNav.TryAcceptPath(from,new(target.X,target.Z),supplied,out var accepted,out _),"actual all-segment route accepted");
var validRoute=accepted??throw new InvalidOperationException("accepted route missing");
var first=validRoute.Waypoints[0];supplied[0]=new(-99999,-99999);
Check(validRoute.Waypoints[0]==first,"caller array cannot mutate admitted route");
Check(!metricNav.TryAcceptPath(from,new(target.X,target.Z),[],out _,out _),"empty list rejected");
Check(!metricNav.TryAcceptPath(from,from,Enumerable.Repeat(from,257).ToArray(),out _,out _),"NEW257 point count rejected");
Check(!metricNav.TryAcceptPath(from,from,validRoute.Waypoints,out _,out _),"wrong final target rejected");
Check(!metricNav.TryAcceptPath(from,new(target.X,target.Z),[new(target.X,target.Z)],out _,out _),"illegal direct shortcut rejected");
var near=new[]{new MetricPoint(from.X+2.5,from.Z),new MetricPoint(from.X-2.5,from.Z),new MetricPoint(from.X,from.Z+2.5),new MetricPoint(from.X,from.Z-2.5)}.First(p=>metricNav.ContainsSegment(from,p));
var longPath=Enumerable.Range(0,130).Select(i=>i%2==0?near:from).ToArray();
Check(!metricNav.TryAcceptPath(from,from,longPath,out _,out var budget)&&budget=="metric_path_budget","NEW total256m budget enforced without truncation");
var unit=new MetricPoint((near.X-from.X)/2.5,(near.Z-from.Z)/2.5);
MetricPoint Along(double d)=>new(from.X+unit.X*d,from.Z+unit.Z*d);
Check(metricNav.TryAcceptPath(from,Along(1),[Along(.05),Along(.1),Along(1)],out var shortRoute,out _),"small actual walkable route constructed");
var initial=MetricState.Initial(new(1,1,1),from,new(1,0),metricNav);
Check(MetricAction.TryEstablish(initial,new(initial.Lifetime,1,2),shortRoute!,out var establish,out _),"one command establishes whole route");
Check(MetricAction.TryAcceptedCallback(establish!.Proposed,new(initial.Lifetime,1),out var frame,out _)&&frame!.Proposed.WaypointIndex==2&&Math.Abs(frame.DistanceConsumed-MetricAction.FrameBudget)<1e-12,"one accepted callback crosses two corners with single4/18 budget");
Check(MetricAction.TryStop(frame!.Proposed,new(initial.Lifetime,2,1),out var stopPlan,out _)&&stopPlan!.Proposed.Position==frame.Proposed.Position,"49 planner preserves actual current position");
MultiCornerQueueChecks.Run(metricNav, Check);
MobileRepeatedPathState Make(bool enabled)
{
    var p=new MobileRepeatedPathState(ObjGuid.Create(1,11),origin,new(1,0,0),enableMultiCornerPath:enabled);
    p.SetNavigation(nav);p.Install(new(1,2,4));p.DrainActions();p.AcknowledgmentQueued();return p;
}
var legacy=Make(false);Check(legacy.TryWalk(target) is null,"defaultoff retains old clear-segment refusal");
var prediction=Make(true);var operation=prediction.TryWalk(target);Check(operation is not null,"new live predictor accepts real multi-corner target");
var starts=prediction.DrainActions().Where(x=>x.Packet is not null).Select(x=>x.Packet!).ToArray();
Check(starts.Length==1&&starts[0].Opcode==47,"one original47 for the entire operation");
var wire=MobileWorldCodec.DecodeWalkRequest(starts[0]);
Check(wire.PathIndex==0&&wire.Points.Count==validRoute.Waypoints.Count&&wire.Points.Select(p=>new MetricPoint(p.X,p.Z)).SequenceEqual(validRoute.Waypoints)&&starts[0].Payload.Length==52+12*wire.Points.Count,"fresh0 exact full point list and original47 byte length");
int completedPackets=0;
for(int i=0;i<2048&&prediction.Motion.Moving;i++)
{
    prediction.Advance(operation!,.125);
    foreach(var a in prediction.DrainActions().Where(x=>x.Packet is not null))
    {Check(!prediction.Motion.Moving&&a.Packet!.Opcode==49,"no intermediate47 or49 at corners");completedPackets++;}
}
Check(!prediction.Motion.Moving&&prediction.Motion.Position==target&&completedPackets==1&&ReferenceEquals(prediction.ReachedOperation,operation),"one final49 and exact local endpoint for whole operation");
Check(!prediction.TryComplete(operation!)&&prediction.DrainActions().Count==0,"duplicate finish callback is inert");
var replaced=Make(true);var old=replaced.TryWalk(target);replaced.DrainActions();var newer=replaced.TryWalk(new((float)near.X,0,(float)near.Z));
Check(newer is not null&&!replaced.TryComplete(old!)&&replaced.DrainActions().Count(x=>x.Packet is{Opcode:47})==1,"replacement preserves operation identity without old49");
var beforeStop=replaced.Motion.Position;Check(replaced.RequestStop()&&replaced.Motion.Position==beforeStop&&replaced.DrainActions().Count(x=>x.Packet is{Opcode:49})==1,"manual stop retains prediction and queues exactly49");
replaced.Retire();Check(!replaced.CanClick&&replaced.TryWalk(target) is null,"retired route cannot be reused");
Check(!MobileMultiCornerPathLaunchOptions.Parse([],true,true),"new capability defaults off");
Check(MobileMultiCornerPathLaunchOptions.Parse(["--mobile-multicorner-path","true"],true,true),"strict client optin accepted");
foreach(var excluded in new[]{"--mobile-two-player-v1","--mobile-two-player-crossmap-v1","--mobile-equipment-preview-v1","--mobile-equipment-crossmap-v1","--mobile-crossmap-v1","--mobile-ordinary-creature-v1"})
    Reject(()=>MobileMultiCornerPathLaunchOptions.Parse(["--mobile-multicorner-path","true",excluded],true,true),"client rejects "+excluded);
Reject(()=>new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableTwoPlayer:true,enableOrdinaryCreature:true,enableMultiCornerPath:true),"client constructor rejects two-player combo");
var projection=MobileBootstrapLaunch.ReadProjection(projectionPath);
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.RepeatedProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",output,"--adventure-navigation",navPath];
Check(MobileBootstrapLaunch.Parse([..cli,"--mobile-multicorner-path","true"]) is{EnableMultiCornerPath:true},"Host actual parser accepts only explicit flag");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-multicorner-path","yes"]),"Host rejects nonboolean");
foreach(var audience in new[]{MobileBootstrapAudience.GodotTwoPlayerRepeatedAdmission,MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission})
    Reject(()=>new BusinessServer(new(business,Path.Combine(output,"forbidden-"+audience),args[1],0,AdventureNavigationPath:navPath,MobileBootstrap:new(projection,Audience:audience,EnableMultiCornerPath:true))),"Host rejects before save "+audience);
Check(!Directory.EnumerateDirectories(output).Any(),"bad constructor combinations created no save directories");

// Exactly one fresh real TCP navigation chain. No NPC/skill/portal matrix.
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission);
var options=new MobileBootstrapOptions(projection,Audience:MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission,EnableMultiCornerPath:true);
var host=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:navPath,MobileBootstrap:options));
object gate=typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
NewMobileRuntimeRegistry? registry=null;NewMobileRuntimeHandle? handle=null;
host.BeforeMobilePlayerPublishForTest=(r,h)=>{registry=r;handle=h;};
MetricState? Actual(){lock(gate)return handle is null?null:registry!.CaptureMetric(handle).State;}
int QueueCount(){lock(gate)return handle is null?-1:registry!.InspectMetricQueue(handle).PendingCount;}
string Diagnostics()
{
    string actual;try{var state=Actual();actual=state is null?"not_published":$"{state.Position}/moving={state.Moving}/index={state.WaypointIndex}";}
    catch(InvalidOperationException e){actual="unavailable:"+e.Message;}
    return $"admission={host.MobileAdmissionDiagnostics};bootstrap={host.MobileBootstrapDiagnostics};actual={actual}";
}
void Wait(MobileBootstrapClient client,Func<bool> done,string label,bool advance=false,int seconds=30)
{
    long end=Environment.TickCount64+1000L*seconds,last=Stopwatch.GetTimestamp();
    while(true)
    {
        long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(last,now).TotalSeconds;last=now;
        client.Pump();if(advance)client.AdvanceRepeated(dt);
        if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+Diagnostics());
        if(done())return;
        if(Environment.TickCount64>end)throw new Exception(label+":timeout:"+client.Phase+":"+client.Failure+":"+Diagnostics());
        Thread.Sleep(2);
    }
}
T Call<T>(MobileBootstrapClient client,ushort opcode,Versioned request)where T:Versioned
{
    string id=client.SendControl(opcode,request);T? result=null;
    Wait(client,()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)result=(T)reply.Value;return result is not null;},"control "+opcode);return result!;
}
try
{
    host.StartAsync().GetAwaiter().GetResult();
    using(var oldClient=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true))
    {
        Check(oldClient.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old-cap real TCP connected");
        int accounts=host.Store.State.Accounts.Count;
        var denied=Call<AuthResult>(oldClient,Op.AuthRegister,new AuthRequest{Username="oldpath"+Guid.NewGuid().ToString("N")[..8],Password=Guid.NewGuid().ToString("N")});
        Check(!denied.Success&&denied.Error=="mobile_multicorner_path_capability_mismatch"&&host.Store.State.Accounts.Count==accounts,"old-cap refused before account save");
    }
    using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableMultiCornerPath:true);
    using var relay=new MovementCaptureProxy(host.Port);
    Check(client.ConnectAsync("127.0.0.1",relay.Port).GetAwaiter().GetResult(),"new-cap real TCP connected");
    var auth=Call<AuthResult>(client,Op.AuthRegister,new AuthRequest{Username="path"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")});
    Check(auth.Success&&auth.MultiCornerPathAccepted&&client.MultiCornerPathAccepted,"actual capability accepted by both endpoints");
    var created=Call<AdventureCreateResult>(client,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="多点行走",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
    Check(created.Accepted&&created.Saved,"fresh actual role saved");
    Check(Call<ActionResult>(client,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"actual character selection");
    Wait(client,()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45");
    Wait(client,()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"82/56");
    var livePath=client.RepeatedPath??throw new InvalidOperationException("actual repeated path missing");
    livePath.SetNavigation(nav);Wait(client,()=>livePath.CanClick&&client.MovementWritesCompleted,"57 ready");
    Check(client.EnteredMap!.InstanceGuid.MapId==25&&livePath.Motion.Position==origin,"actual map25 spawn without fixture relocation");
    Check(client.RequestRepeatedPath(target),"same facade used by ground click accepts route");
    int maxIndex=0,largestRemaining=0;bool sawMoving=false;
    Wait(client,()=>
    {
        var actual=Actual();if(actual is not null){maxIndex=Math.Max(maxIndex,actual.WaypointIndex);largestRemaining=Math.Max(largestRemaining,actual.RemainingWaypoints.Count);sawMoving|=actual.Moving;}
        return !livePath.Motion.Moving&&client.MovementWritesCompleted&&Actual() is{Moving:false}&&QueueCount()==0;
    },"whole real route then49",advance:true,seconds:90);
    var actualStop=Actual()!;var motion=livePath.Motion;
    var packets=relay.Sent.ToArray();
    Check(packets.Count(x=>x.Opcode==47)==1&&packets.Count(x=>x.Opcode==49)==1&&packets[0].Opcode==47&&packets[^1].Opcode==49,"actual TCP one47 then one49 for all corners");
    var sent=MobileWorldCodec.DecodeWalkRequest(new WorldPacket(47,packets.Single(x=>x.Opcode==47).Payload));
    Check(sent.PathIndex==0&&sent.Points.SequenceEqual(wire.Points),"actual received47 retained full ordered list");
    Check(sawMoving&&largestRemaining>1&&maxIndex>=1,"actual metric progressed through a multi-corner route");
    Check(!actualStop.Moving&&QueueCount()==0&&actualStop.Position!=from,"actual49 stops authority with empty FIFO away from spawn");
    double delta=MetricPoint.Distance(actualStop.Position,new(motion.Position.X,motion.Position.Z));
    Console.WriteLine($"OBSERVED final prediction=({motion.Position.X},{motion.Position.Z}) actual={actualStop.Position} distance={delta:R}; independent-clock endpoint reconciliation not restored");
    File.WriteAllText(Path.Combine(output,"actual-route.json"),JsonSerializer.Serialize(new{sent,serverStop=actualStop.Position,predicted=motion.Position,endpointDifference=delta,maxIndex,largestRemaining,packetOrder=packets.Select(x=>x.Opcode).ToArray()}));
    var oldPath=livePath;
    Check(Call<ActionResult>(client,Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");
    Check(oldPath.IsRetired&&!oldPath.CanClick,"leaving retires original route owner");
}
finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine($"PASS {checks} multicorner pure/profile/actual TCP checks; no visual or original GS54 claim");
