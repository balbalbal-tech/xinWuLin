using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using WirePacket=Jianxia2.MobileWorldProtocol.Packet;
using NetPacket=Jianxia2.Shared.Packet;

if(args.Length!=3)throw new ArgumentException("source-root maps-s-pak fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
Directory.CreateDirectory(output);int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool refused=false;try{action();}catch(Exception e)when(e is ArgumentException or InvalidDataException or InvalidOperationException){refused=true;}Check(refused,label);}
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning"),projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json");
var projection=MobileBootstrapLaunch.ReadProjection(projectionPath);
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",output,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-multicorner-path","true"];
Check(!MobileMultiCornerPathLaunchOptions.Parse([],true,true),"capability remains defaultoff");
Check(MobileMultiCornerPathLaunchOptions.Parse(["--mobile-multicorner-path","true","--mobile-ordinary-creature-v1","--mobile-equipment-crossmap-v1"],true,true),"client exact equipment cross-map pair accepted");
foreach(var flag in new[]{"--mobile-crossmap-v1","--mobile-two-player-v1","--mobile-two-player-crossmap-v1","--mobile-equipment-preview-v1","--mobile-npc-walk-demo-v1","--mobile-female-map25-v1"})
    Reject(()=>MobileMultiCornerPathLaunchOptions.Parse(["--mobile-multicorner-path","true",flag],true,true),"client still excludes "+flag);
Reject(()=>MobileBootstrapLaunch.Parse(cli),"equipment multi-corner Host parser requires bounded lifetime");
Check(MobileBootstrapLaunch.Parse([..cli,"--mobile-bounded-portal-lifetime","true"]) is{EnableMultiCornerPath:true,EnableBoundedPortalLifetimeTransfer:true},"Host parses explicit bounded map25 combination");
Check(MobileBootstrapLaunch.Parse([..cli,"--mobile-bounded-portal-lifetime","true","--mobile-map","8"]) is{EnableMultiCornerPath:true,MobileMapId:8},"Host parses existing fresh map8 creation domain");
Reject(()=>new BusinessServer(new(business,Path.Combine(output,"forbidden"),args[1],0,AdventureNavigationPath:east,MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableMultiCornerPath:true))),"Host constructor rejects unbounded combo before save");
Check(!Directory.Exists(Path.Combine(output,"forbidden")),"invalid combo made no save");

// Two independent fresh worlds. Map8 uses the existing real fresh creation
// transaction; no JSON edits, role relocation or observer capability switching.
foreach(uint initialMap in new uint[]{25,8})
{
    string save=Path.Combine(output,"map"+initialMap);MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
    var clock=new TestClock();
    var options=new MobileBootstrapOptions(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileMapId:initialMap,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true,EnableMultiCornerPath:true);
    var host=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options),clock);
    using var mover=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>clock.Milliseconds,enableMultiCornerPath:true);
    using var observer=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>clock.Milliseconds);
    object gate=typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
    var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
    host.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);
    (NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle) Owner(uint id){lock(gate)return owners[id];}
    MetricState Actual(uint id){lock(gate){var o=owners[id];return o.Registry.CaptureMetric(o.Handle).State;}}
    NewMobileMetricQueueInspection Queue(uint id){lock(gate){var o=owners[id];return o.Registry.InspectMetricQueue(o.Handle);}}
    string Diagnostics()=> $"admission={host.MobileAdmissionDiagnostics};core={host.MobileBootstrapDiagnostics};mover={mover.Phase}/{mover.Failure};observer={observer.Phase}/{observer.Failure}";
    void Pump(bool step)
    {
        // Explicit finite source clock; controls/late82 can settle at the same
        // accepted frame. This is not a production clock or endpoint correction.
        if(step)clock.Advance(56);
        // Outer receive admission runs even when the source frame clock is held.
        host.PollMobileBootstrapOnce();
        foreach(var c in new[]{mover,observer})
        {
            c.Pump();
            if(step){c.AdvanceRepeated(.056);c.RemotePlayerScope?.AdvanceStopCorrections(.056f);}
            if(c.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)throw new Exception(Diagnostics());
        }
    }
    void Until(Func<bool> done,string label,bool step=false)
    {
        long end=Environment.TickCount64+20000;
        while(true){Pump(step);if(done())return;if(Environment.TickCount64>end)throw new TimeoutException($"map{initialMap}:{label}:{Diagnostics()}");Thread.Sleep(2);}
    }
    T Call<T>(MobileBootstrapClient client,ushort opcode,Versioned request)where T:Versioned
    {
        string id=client.SendControl(opcode,request);T? result=null;
        Until(()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)result=(T)reply.Value;return result is not null;},"control "+opcode);return result!;
    }
    void Enter(MobileBootstrapClient client)
    {
        Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45 map"+initialMap);
        Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"own82/56");
        client.RepeatedPath!.SetNavigation(NavigationMesh.Load(client.EnteredMap!.InstanceGuid.MapId==8?west:east));
        Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted,"57 readiness");
    }
    void Select(MobileBootstrapClient client,uint id){var result=Call<ActionResult>(client,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id});Check(result.Success,"actual select: "+result.Error+"; "+Diagnostics());Enter(client);}
    uint Create(MobileBootstrapClient client,string name)
    {
        var auth=Call<AuthResult>(client,Op.AuthRegister,new AuthRequest{Username="route"+Guid.NewGuid().ToString("N")[..14],Password=Guid.NewGuid().ToString("N")});
        Check(auth.Success&&auth.MultiCornerPathAccepted==client.EnableMultiCornerPath&&client.MultiCornerPathAccepted==client.EnableMultiCornerPath,"per-peer capability echo, including omitted old-cap");
        var result=Call<AdventureCreateResult>(client,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
        Check(result.Accepted&&result.Saved,"normal fresh role creation");Select(client,result.CharacterId);return result.CharacterId;
    }
    bool SameGuid(NetPacket p,ObjGuid guid)=>new PacketReader(p.Payload).Guid()==guid;
    MobileWalkRequest Original47(NetPacket p)=>MobileWorldCodec.DecodeWalkRequest(new WirePacket(47,p.Payload));
    PlayerPath Remote47(NetPacket p,out ObjGuid guid)
    {
        var r=new PacketReader(p.Payload);guid=r.Guid();_=r.U32();_=r.Vec3();_=r.Vec3();var path=new PlayerPath{TargetPosition=r.Vec3(),KeepDistance=r.F32(),MovePathIndex=r.U32()};int n=r.Count(r.U32(),12);for(int i=0;i<n;i++)path.Points.Add(r.Vec3());r.EnsureEnd();return path;
    }
    try
    {
        host.StartAsync().GetAwaiter().GetResult();using var moverWire=new PathCaptureProxy(host.Port);using var observerWire=new PathCaptureProxy(host.Port);
        Check(mover.ConnectAsync("127.0.0.1",moverWire.Port).GetAwaiter().GetResult()&&observer.ConnectAsync("127.0.0.1",observerWire.Port).GetAwaiter().GetResult(),"two real TCP peers");
        uint moverId=Create(mover,"路线甲"+initialMap),observerId=Create(observer,"观察乙"+initialMap);var moverGuid=mover.HeroGuid;
        Check(mover.EnteredMap!.InstanceGuid.MapId==initialMap&&observer.EnteredMap!.InstanceGuid.MapId==initialMap,"both normal fresh roles enter configured actual map");
        Until(()=>observer.RemotePlayerScope?.Registry.FindController(moverGuid) is not null,"initial remote82");
        var nav=NavigationMesh.Load(initialMap==8?west:east);var metricNav=MetricNavigation.Load(initialMap==8?west:east,MobileMapDefinition.Resolve(initialMap,true));
        // One actual old-cap direct47, never a chain impersonating AutoWay.
        var oldStart=observer.RepeatedPath!.Motion.Position;var oldPoint=new[]{new Vec3(oldStart.X+.8f,0,oldStart.Z),new Vec3(oldStart.X-.8f,0,oldStart.Z),new Vec3(oldStart.X,0,oldStart.Z+.8f),new Vec3(oldStart.X,0,oldStart.Z-.8f)}.First(p=>nav.ContainsSegment(new(oldStart.X,0,oldStart.Z),p));
        ulong priorOld=Queue(observerId).LastToken;Check(observer.RequestRepeatedPath(new(oldPoint.X,0,oldPoint.Z)),"old-cap owner admits its original direct path");
        Until(()=>observer.MovementWritesCompleted&&Queue(observerId).LastToken>priorOld,"old47 accepted");
        ulong oldWalkToken=Queue(observerId).LastToken;
        Until(()=>!observer.RepeatedPath!.Motion.Moving&&observer.MovementWritesCompleted&&Queue(observerId).LastToken>oldWalkToken&&!Actual(observerId).Moving&&Queue(observerId).PendingCount==0,"old direct49 applied",step:true);
        Check(!observer.MultiCornerPathAccepted&&observerWire.Upload.Count(p=>p.Opcode==47)==1&&Original47(observerWire.Upload.Single(p=>p.Opcode==47)).Points.Count==1,"old-cap direct original47 preserved");
        var start=mover.RepeatedPath!.Motion.Position;Vector3f target=default;List<Vec3>? route=null;
        Vec3[] candidates=initialMap==25?[new(32.96f,0,75.02f),new(36.716667f,0,69.058334f),new(42.666668f,0,66.13333f)]:[new(67.410004f,0,7.6f),new(34.1f,0,52.3f),new(16,0,49),new(61,0,20),new(52,0,14)];
        foreach(var candidate in candidates)
        {
            var p=nav.Closest(candidate);var proposed=nav.FindPath(new(start.X,0,start.Z),p);
            if(proposed is null||proposed.Count<2||nav.ContainsSegment(new(start.X,0,start.Z),p))continue;
            if(!metricNav.TryAcceptPath(Actual(moverId).Position,new(p.X,p.Z),proposed.Select(v=>new MetricPoint(v.X,v.Z)).ToArray(),out _,out _))continue;
            route=proposed;target=new(p.X,0,p.Z);break;
        }
        Check(route is not null,"actual map"+initialMap+" multi-corner route with illegal direct chord");
        var oldRemote=observer.RemotePlayerScope!.Registry.FindController(moverGuid)!;int incomingStart=observerWire.Download.Count;int observed47=observer.ObservedOpcodes.Count(x=>x==47);
        ulong beforeToken=Queue(moverId).LastToken;Check(mover.RequestRepeatedPath(target),"ground-click facade queues one whole47");
        Until(()=>mover.MovementWritesCompleted&&Queue(moverId).LastToken>beforeToken,"whole47 admitted");
        ulong wholeWalkToken=Queue(moverId).LastToken;
        Until(()=>observerWire.Download.Skip(incomingStart).Any(p=>p.Opcode==47&&SameGuid(p,moverGuid)),"actual remote47",step:true);
        var sent=Original47(moverWire.Upload.Single(p=>p.Opcode==47));var forwarded=Remote47(observerWire.Download.Skip(incomingStart).First(p=>p.Opcode==47&&SameGuid(p,moverGuid)),out var deliveredGuid);
        Check(deliveredGuid==moverGuid&&forwarded.MovePathIndex==0&&forwarded.Points.SequenceEqual(sent.Points)&&sent.PathIndex==0&&sent.Points.Count>=2,"actual remote47 preserves full ordered original points");
        Until(()=>observer.ObservedOpcodes.Count(x=>x==47)>observed47&&oldRemote.PathMoving,"actual remote47 consumer");
        Check(oldRemote.PathMoving&&oldRemote.PathCount is not null,"old-cap consumer actually installs remote movement");
        Until(()=>Actual(moverId).Moving&&Actual(moverId).WaypointIndex>=1,"real nonzero route index",step:true);
        var held=Actual(moverId);int midStart=observerWire.Download.Count;var previousRemoteScope=observer.RemotePlayerScope;
        // No time advance while the same old-cap observer leaves/reselects.
        // Its new actual82 must carry the active mover's remaining points/index.
        Check(Call<ActionResult>(observer,Op.CharacterLeave,new EmptyRequest()).Success,"old observer actual leave");
        Check(!previousRemoteScope!.Registry.Active&&!oldRemote.Alive,"observer old remote creation retired");Select(observer,observerId);
        Until(()=>observer.RemotePlayerScope?.Registry.FindController(moverGuid) is not null,"late actual remote82");
        var lateWire=observerWire.Download.Skip(midStart).Last(p=>p.Opcode==82&&SameGuid(p,moverGuid));
        var late=MobileWorldCodec.DecodeCreateObject(new WirePacket(82,lateWire.Payload),observer.HeroGuid).Body as PlayerCreateBody??throw new Exception("remote82 body");
        var latePath=late.Player.PlayerNavPath;
        Check(late.Player.HasPlayerNavPath&&latePath.MovePathIndex>0&&latePath.MovePathIndex<sent.Points.Count&&latePath.Points.SequenceEqual(sent.Points.Skip(checked((int)latePath.MovePathIndex))),"mid-route82 carries absolute nonzero index plus once-trimmed remaining list");
        var currentRemote=observer.RemotePlayerScope!.Registry.FindController(moverGuid)!;
        Check(!ReferenceEquals(currentRemote.CreationIdentity,oldRemote.CreationIdentity)&&currentRemote.PathMoving&&currentRemote.PathCount==latePath.MovePathIndex,"new old-cap consumer initializes local cursor at absolute82 index");
        int sampleStart=observerWire.Download.Count;int observed48=observer.ObservedOpcodes.Count(x=>x==48),observed49=observer.ObservedOpcodes.Count(x=>x==49);
        Until(()=>observerWire.Download.Skip(sampleStart).Any(p=>p.Opcode==48&&SameGuid(p,moverGuid)),"post82 actual48",step:true);
        var sync=observerWire.Download.Skip(sampleStart).First(p=>p.Opcode==48&&SameGuid(p,moverGuid));var sr=new PacketReader(sync.Payload);_=sr.Guid();_=sr.U32();_=sr.Vec3();_=sr.Vec3();uint syncIndex=sr.U32();sr.EnsureEnd();
        Until(()=>observer.ObservedOpcodes.Count(x=>x==48)>observed48,"actual remote48 consumer");
        Check(syncIndex>=latePath.MovePathIndex&&syncIndex<sent.Points.Count&&currentRemote.PathCount>=latePath.MovePathIndex,"old consumer accepts actual48 absolute cursor within same route");
        Until(()=>!mover.RepeatedPath!.Motion.Moving&&mover.MovementWritesCompleted&&Queue(moverId).LastToken>wholeWalkToken&&!Actual(moverId).Moving&&Queue(moverId).PendingCount==0,"whole route terminal49 applied",step:true);
        Until(()=>observerWire.Download.Skip(sampleStart).Any(p=>p.Opcode==49&&SameGuid(p,moverGuid)),"actual remote49");
        var stopWire=observerWire.Download.Skip(sampleStart).Last(p=>p.Opcode==49&&SameGuid(p,moverGuid));var stop=MobileWorldCodec.DecodeStopNotification(new WirePacket(49,stopWire.Payload));var actualStop=Actual(moverId);
        Until(()=>observer.ObservedOpcodes.Count(x=>x==49)>observed49&&currentRemote.StopTarget==stop.Position&&!currentRemote.PathMoving,"actual remote49 consumer");
        Check(Math.Abs(stop.Position.X-actualStop.Position.X)<.0001&&Math.Abs(stop.Position.Z-actualStop.Position.Z)<.0001,"remote49 reports authoritative actual stop, not predicted endpoint");
        Check(moverWire.Upload.Where(p=>p.Opcode is 47 or 49).Select(p=>p.Opcode).SequenceEqual(new ushort[]{47,49}),"entire new route uses one47 then one49");
        double difference=MetricPoint.Distance(actualStop.Position,new(mover.RepeatedPath!.Motion.Position.X,mover.RepeatedPath.Motion.Position.Z));
        File.WriteAllText(Path.Combine(save,"route-evidence.json"),JsonSerializer.Serialize(new{map=initialMap,sent,forwarded,heldWaypointIndex=held.WaypointIndex,latePath,syncIndex,actualStop=actualStop.Position,prediction=mover.RepeatedPath.Motion.Position,endpointDifference=difference,clock="explicit finite source clock; no wallclock equivalence claim"},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"OBSERVED map{initialMap} endpointDifference={difference:R}; no correction applied");
        if(initialMap==25)
        {
            int departureStart=observerWire.Download.Count;var originalRemote=currentRemote;
            foreach(uint destinationMap in new uint[]{8,25})
            {
                uint beforeMap=mover.EnteredMap!.InstanceGuid.MapId;var portal=MobileWalkPortal.ForMap(beforeMap);var oldPath=mover.RepeatedPath!;var oldOwner=Owner(moverId);var oldLifetime=Actual(moverId).Lifetime;long oldScope=mover.ScopeEpoch;
                var oldSpeed=moverWire.Download.Where(p=>p.Opcode==56).Select(p=>MobileWorldCodec.DecodeSpeedSettings(new WirePacket(56,p.Payload))).Last();
                bool actualIdleAtTransfer=false;host.BeforeBoundedPortalCommitForTest=()=>{lock(gate)actualIdleAtTransfer=oldOwner.Registry.IsMetricSpatialTransferReady(oldOwner.Handle)&&oldOwner.Registry.InspectMetricQueue(oldOwner.Handle).PendingCount==0;};
                Check(mover.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual original47 portal approach from map"+beforeMap);
                var oldOperation=oldPath.ActiveOperation??throw new Exception("portal operation missing");
                Until(()=>mover.Phase==MobileBootstrapPhase.Loading,"actual portal43/44",step:true);
                Check(actualIdleAtTransfer&&oldPath.IsRetired&&!oldOwner.Registry.IsLive(oldOwner.Handle),"portal only commits actual idle/empty FIFO and revokes old path/handle");host.BeforeBoundedPortalCommitForTest=null;
                Enter(mover);var nextOwner=Owner(moverId);var nextSpeed=moverWire.Download.Where(p=>p.Opcode==56).Select(p=>MobileWorldCodec.DecodeSpeedSettings(new WirePacket(56,p.Payload))).Last();
                Check(mover.EnteredMap!.InstanceGuid.MapId==destinationMap&&mover.ScopeEpoch>oldScope&&Actual(moverId).Lifetime.SelectionEpoch>oldLifetime.SelectionEpoch&&nextSpeed.SpeedEpoch>oldSpeed.SpeedEpoch,"actual target map uses fresh local/selection/speed epochs");
                Check(!ReferenceEquals(oldPath,mover.RepeatedPath)&&!oldPath.TryComplete(oldOperation)&&!Actual(moverId).Moving&&Queue(moverId).PendingCount==0,"new map cannot reuse old operation or remaining route");
                Reject(()=>oldOwner.Registry.EnqueueMetricPath(oldOwner.Handle,oldSpeed.SpeedEpoch,new(portal.X,portal.Z),[new(portal.X,portal.Z)]),"retired Host handle cannot enqueue old route");
                Check(nextOwner.Registry.IsLive(nextOwner.Handle),"new handle remains live after stale-handle rejection");
                if(destinationMap==8)
                {
                    Until(()=>observerWire.Download.Skip(departureStart).Any(p=>p.Opcode==83&&SameGuid(p,moverGuid))&&!originalRemote.Alive&&observer.RemotePlayerScope!.Registry.FindController(moverGuid) is null,"old observer actual83 consumer");
                    Check(!originalRemote.Alive&&observer.RemotePlayerScope!.Registry.FindController(moverGuid) is null,"stationary25 observer retires departing mover");
                }
            }
            Until(()=>observer.RemotePlayerScope?.Registry.FindController(moverGuid) is not null,"return actual82");
            var rejoined=observer.RemotePlayerScope!.Registry.FindController(moverGuid)!;var order=observerWire.Download.Skip(departureStart).Where(p=>(p.Opcode is 47 or 48 or 49 or 82 or 83)&&SameGuid(p,moverGuid)).ToArray();
            int remove=Array.FindIndex(order,p=>p.Opcode==83),create=Array.FindIndex(order,p=>p.Opcode==82);
            Check(remove>=0&&create>remove&&!order.Skip(remove+1).Take(create-remove-1).Any(p=>p.Opcode is 47 or 48 or 49)&&!ReferenceEquals(rejoined.CreationIdentity,originalRemote.CreationIdentity),"real25-to8-to25 gives old83 before fresh82 and no cross-map motion leak");
        }
        Check(mover.Phase==MobileBootstrapPhase.InMap&&observer.Phase==MobileBootstrapPhase.InMap&&!observer.MultiCornerPathAccepted,"both peers remain ready with independent capability states");
    }
    finally{host.BeforeBoundedPortalCommitForTest=null;host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
Console.WriteLine($"PASS {checks} bounded multicorner profile/real TCP checks over two independent fresh maps; max two peers per world; no visual or GS54 claim");

internal sealed class TestClock:TimeProvider
{
    private long milliseconds;
    internal long Milliseconds=>Interlocked.Read(ref milliseconds);
    internal void Advance(long value)=>Interlocked.Add(ref milliseconds,value);
    public override long TimestampFrequency=>1000;
    public override long GetTimestamp()=>Milliseconds;
    // Login history requires a known positive Unix calendar time, independent of frame time.
    public override DateTimeOffset GetUtcNow()=>new DateTimeOffset(2026,10,18,0,0,0,TimeSpan.Zero).AddMilliseconds(Milliseconds);
    // Same explicit-poll seam as the existing bounded portal fixture.
    public override ITimer CreateTimer(TimerCallback callback,object? state,TimeSpan dueTime,TimeSpan period)=>new InertTimer();
    private sealed class InertTimer:ITimer
    {public bool Change(TimeSpan dueTime,TimeSpan period)=>true;public void Dispose(){}public ValueTask DisposeAsync()=>ValueTask.CompletedTask;}
}
