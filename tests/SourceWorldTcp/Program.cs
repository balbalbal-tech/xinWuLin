using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using Packet=Jianxia2.Shared.Packet;
using M=Jianxia2.MobileWorldProtocol.Packet;

if(args.Length is not(4 or 5))throw new ArgumentException("source maps_s.pak source-config fresh-output");
string initialMap=args.Length==5?args[4]:"8";
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[3]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save=Path.Combine(output,"save");
string[] cli=["--mobile-bootstrap-profile",SourceWorldWire.Profile,"--mobile-source-world-config",args[2],"--mobile-bootstrap-projection",Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-map",initialMap];
int checks=0;void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("actual parser");
Check(!Directory.Exists(save),"preflight creates no save");
var startup=options.SourceWorld!;
startup.ExportPublicContract(Path.Combine(output,"source-world-public-contract.json"));
var badConfig=JsonSerializer.Deserialize<System.Text.Json.Nodes.JsonObject>(File.ReadAllText(args[2]))!;badConfig["sourceInventorySha256"]=new string('0',64);
string badPath=Path.Combine(output,"wrong-pin.json");File.WriteAllText(badPath,badConfig.ToJsonString());
try{SourceWorldStartup.Load(badPath,args[1],west);throw new Exception("bad pin accepted");}catch(InvalidDataException){Check(!Directory.Exists(save),"wrong pin rejects before save");}
// Both launch parser and constructor reject source pins before any store/profile marker writes.
var wrongCli=(string[])cli.Clone();wrongCli[Array.IndexOf(wrongCli,"--mobile-source-world-config")+1]=badPath;
try{MobileBootstrapLaunch.Parse(wrongCli);throw new Exception("bad parser pin accepted");}catch(InvalidDataException){Check(!Directory.Exists(save),"CLI wrong pin zero save");}
string mutableConfig=Path.Combine(output,"mutable-config.json");File.Copy(args[2],mutableConfig);
var checkedStartup=SourceWorldStartup.Load(mutableConfig,args[1],west);File.WriteAllText(mutableConfig,badConfig.ToJsonString());
try{await using var rejected=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options with{SourceWorld=checkedStartup}));throw new Exception("stale preflight accepted");}catch(InvalidDataException){Check(!Directory.Exists(save),"constructor revalidates before store and marker");}
string unknownConfig=Path.Combine(output,"unknown-config.json");var unknown=JsonSerializer.Deserialize<System.Text.Json.Nodes.JsonObject>(File.ReadAllText(args[2]))!;unknown["unknownSourceRule"]=true;File.WriteAllText(unknownConfig,unknown.ToJsonString());
try{SourceWorldStartup.Load(unknownConfig,args[1],west);throw new Exception("unknown config accepted");}catch(JsonException){Check(!Directory.Exists(save),"unknown source configuration rejects zero save");}
string duplicateConfig=Path.Combine(output,"duplicate-config.json");File.WriteAllText(duplicateConfig,File.ReadAllText(args[2]).Replace("{","{\"version\":1,",StringComparison.Ordinal)[..]);
try{SourceWorldStartup.Load(duplicateConfig,args[1],west);throw new Exception("duplicate config accepted");}catch(Exception e)when(e is InvalidDataException or JsonException){Check(!Directory.Exists(save),"duplicate source configuration rejects zero save");}
var clock=new TestClock();await using var host=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options),clock);
object Field(string name)=>typeof(BusinessServer).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
var maps=(MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps");var source=maps.ForMap(8).Where(x=>x.SourceDisplayOnly).ToArray();
Check(startup.Plan.Attempts.Count==351&&startup.Plan.Anchors.Count==138&&startup.Plan.FixedRecords.Count==10,"complete original inventory retained");
Check(source.Length>255&&source.Length<=startup.Plan.Attempts.Count,"actual root memberships exceed255 without Number=live assumption");
foreach(var e in source){var a=e.Creature.InspectSourceRuntime();var t=e.Creature.SourceAttempt!.Sort.Template;Check(a.PoolResolvesSame&&a.Hp==t.InitialHp&&a.NativeTemplateInitialLevel==t.NativeTemplateInitialLevel&&a.NativeX==e.Creature.SourceAttempt.Candidate.Native.X&&a.NativeY==e.Creature.SourceAttempt.Candidate.Native.Y,"actual authoritative root "+e.Subject.SourceNpcId);}
// Actual limited pool exhaustion is a bounded per-attempt failure, never a fallback private slot.
using(var failurePool=new NewMobileRuntimeRegistry.SharedPlayerPool(NewMobilePopulationBudget.CreateExplicit(1,0,2,512L*1024*1024)))
using(var failureRegistry=failurePool.CreateRegistry(MetricNavigation.Load(west,MobileMapDefinition.Resolve(8,true))))
{
 var failedPopulation=SourceWorldPopulation.Create(startup,clock,failureRegistry,source[0].LoadedWorld!,new uint[]{910000});
 Check(failedPopulation.Entries.Count==1&&failedPopulation.Outcomes.Count(x=>x.Allocated)==1,"actual tiny-pool bounded partial allocation");
 Check(failedPopulation.Outcomes.Count(x=>x.Reason=="runtime_uid_conflict")==1&&failedPopulation.Outcomes.Count(x=>x.Phase=="allocation"&&!x.Allocated)==302,"UID conflict and actual pool exhaustion retain failure counts");
 Check(failedPopulation.Receipts.Count==0,"failed partial allocation has no visible receipt");
 foreach(var entry in failedPopulation.Entries)entry.Dispose();
 Check(Enumerable.Range(0,failurePool.PopulationBudget.NpcSlotArrayLength).All(i=>failureRegistry.InspectActualNpcPoolRoot(i) is null),"partial allocation teardown releases every actual pool root");
}
await host.StartAsync();Check(host.Port>0,"actual TCP listener");
using var p1=new WirePeer(startup.Identity);using var p2=new WirePeer(startup.Identity);var peers=new[]{p1,p2};
void Step(){clock.Advance(50);host.PollMobileBootstrapOnce();foreach(var p in peers)p.Pump();Thread.Sleep(2);}
void Until(Func<bool> done,string label){long deadline=Environment.TickCount64+45000;while(!done()){Step();if(Environment.TickCount64>deadline)throw new Exception(label+" timeout "+string.Join(" / ",peers.Select(p=>p.Diagnostic)));} }
T Call<T>(WirePeer p,ushort op,Versioned request)where T:Versioned{string id=p.Send(op,request);Until(()=>p.Replies.ContainsKey(id),"rpc"+op);return WireJson.Decode<T>(p.Replies[id].Payload);}
AuthResult Authenticate(WirePeer p,string username)=>Call<AuthResult>(p,Op.AuthRegister,new AuthRequest{Username=username,Password="source-test-password",SourceWorld=startup.Identity});
uint EnterNew(WirePeer p,string username,string name)
{
 p.Connect(host.Port);var a=Authenticate(p,username);Check(a.Success&&a.SourceWorldAccepted==startup.Identity&&a.RuntimeMode==SourceWorldWire.Profile,"separate source auth "+username+" "+a.Success+":"+a.Error+":"+a.RuntimeMode);p.Token=a.Token;
 File.WriteAllBytes(Path.Combine(output,"private-auth-result-"+username+".json"),p.LastAuthRaw??throw new Exception("actual auth payload missing"));
 var created=Call<AdventureCreateResult>(p,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=1});Check(created.Accepted&&created.Saved,"actual character creation");
 Check(Call<ActionResult>(p,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"actual selection");
 Until(()=>p.Committed&&p.Npcs.Count==(initialMap=="8"?source.Length:0),"full roster and actual82");return created.CharacterId;
}
// Wrong profile does not create an account.
p1.Connect(host.Port);int count=host.Store.State.Accounts.Count;
var denied=Call<AuthResult>(p1,Op.AuthRegister,new AuthRequest{Username="wrongprofile",Password="source-test-password"});Check(!denied.Success&&denied.Error=="source_world_capability_mismatch"&&host.Store.State.Accounts.Count==count,"missing capability rejects before account");p1.Disconnect();
uint first=EnterNew(p1,"sourcea","源图甲");
if(initialMap=="8")File.WriteAllText(Path.Combine(output,"source-wire-capture.json"),JsonSerializer.Serialize(new{PublicContract=startup.PublicContract,HeroRaw=p1.Hero.Raw,InstanceRaw=p1.Instance.Raw,Frames=p1.CapturedFrames}));
uint second=EnterNew(p2,"sourceb","源图乙");
Check(p1.Roster.Select(x=>x.RuntimeUid).Order().SequenceEqual(p2.Roster.Select(x=>x.RuntimeUid).Order()),"two peers same actual roster");
Check(p1.Roster.Select(x=>x.Generation).SequenceEqual(p2.Roster.Select(x=>x.Generation)),"second peer does not recreate roots");
Check(p1.Created.SequenceEqual(p1.Created.Distinct())&&p2.Created.SequenceEqual(p2.Created.Distinct()),"one82 per UID");
foreach(var p in peers){Check(p.TemplateRows.SequenceEqual(startup.PublicContract.Templates),"exact public template contract");Check(p.Opcodes.IndexOf(42)<p.Opcodes.IndexOf(SourceWorldWire.RosterBegin),"EnterMap control prefix precedes roster");}
int sent=p1.Created.Count;var generation=source.Select(e=>e.CreationIdentity).ToArray();p1.SendMobile(MobileWorldCodec.EncodeLoadMapFinish());for(int i=0;i<70;i++)Step();Check(p1.Created.Count==sent&&source.Select(e=>e.CreationIdentity).SequenceEqual(generation),"duplicateReady no rebuild or duplicate82");
long hp=source.Sum(e=>e.Creature.Capture().ResourceState.Hp);
foreach(int skill in new[]{11001,11069,11046})
{p1.SendMobile(MobileWorldCodec.EncodeSpellCastRequest(new(skill,1,source[0].Creature.Guid,new(0,0,0),p1.Speed!.SpeedEpoch,p1.Position,new(0,0,1))));for(int i=0;i<20;i++)Step();Check(source.Sum(e=>e.Creature.Capture().ResourceState.Hp)==hp,"display UID does not authorize basic/skill damage "+skill);}
// Normal leave/reselect owns the same root generation and replaces roster epoch.
long previous=p2.Begin!.SelectionEpoch;Check(Call<ActionResult>(p2,Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");
p2.ResetWorld();Check(Call<ActionResult>(p2,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=second}).Success,"normal reselect");Until(()=>p2.Committed&&p2.Npcs.Count==(initialMap=="8"?source.Length:0),"reselected roster");Check(p2.Begin!.SelectionEpoch>previous&&source.Select(e=>e.CreationIdentity).SequenceEqual(generation),"reselect epoch new, shared roots retained");
string token=p2.Token;p2.Disconnect();for(int i=0;i<15;i++)Step();p2.Connect(host.Port);var wrongResume=Call<AuthResult>(p2,Op.AuthResume,new ResumeRequest{Token=token,SourceWorld=startup.Identity with{PlanSha256=new string('0',64)}});Check(!wrongResume.Success&&wrongResume.Error=="source_world_capability_mismatch","wrong resume identity refuses without consuming ticket");var resume=Call<AuthResult>(p2,Op.AuthResume,new ResumeRequest{Token=token,SourceWorld=startup.Identity});Check(resume.Success&&resume.SourceWorldAccepted==startup.Identity,"actual resume");
p2.ResetWorld();Check(Call<ActionResult>(p2,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=second}).Success,"resume selection");Until(()=>p2.Committed&&p2.Npcs.Count==(initialMap=="8"?source.Length:0),"resume full roster");
if(initialMap=="8")
{
 Check(Call<ActionResult>(p2,Op.CharacterLeave,new EmptyRequest()).Success,"pre paused-writer leave");
 var released=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
 var blocked=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
 host.BeforeOutboundWriteForTest=(op,ct)=>{if(op!=82)return Task.CompletedTask;blocked.TrySetResult();return released.Task.WaitAsync(ct);};
 var population=(SourceWorldPopulation)Field("_sourceWorldPopulation");long queued=population.Queued82;
 p2.ResetWorld();Check(Call<ActionResult>(p2,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=second}).Success,"paused-writer select");
 Until(()=>blocked.Task.IsCompleted&&population.Queued82>queued,"actual source82 queued behind paused writer");
 Check(!p2.Committed&&p2.Npcs.Count==0,"queued82 has no partial client authorization");
 string leave=p2.Send(Op.CharacterLeave,new EmptyRequest());
 bool Unselected(){lock(Field("_gate")){var all=(System.Collections.IDictionary)Field("_peers");foreach(object peer in all.Values){var scope=peer.GetType().GetField("MobileWorld",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(peer);if(scope is not null&&(uint)ProbeField(scope,"Character")==second)return false;}return true;}}
 Until(Unselected,"actual retirement while old82 writer paused");released.TrySetResult();host.BeforeOutboundWriteForTest=null;
 Until(()=>p2.Replies.ContainsKey(leave),"postretirement leave response");for(int i=0;i<15;i++)Step();
 Check(p2.Npcs.Count==0&&!p2.Committed,"sendGate drops old queued82 and roster after selection retired");
 p2.ResetWorld();Check(Call<ActionResult>(p2,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=second}).Success,"selection after stale queue drop");Until(()=>p2.Committed&&p2.Npcs.Count==source.Length,"complete fresh epoch after paused writer");
}
for(int i=0;i<400;i++)Step();Check(source.Sum(e=>e.Creature.Capture().ResourceState.Hp)==hp,"idle source HP unchanged");
object ProbeField(object target, string name) =>
    target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
        .GetValue(target) ?? throw new Exception("portal probe null field " + name);

(uint Map, uint SpeedEpoch, bool Ready, bool SpeedReady, MetricState State,
 NewMobileMetricQueueInspection Queue, bool TransferReady, MetricNavigation Navigation)
PortalActual(uint character)
{
    lock (Field("_gate"))
    {
        // Peer.MobileWorld and every MobileSelection member below are fields in
        // the checked source. No world field, queue, source root, or save is written.
        var all = (System.Collections.IDictionary)Field("_peers");
        object? selected = null;
        foreach (object peer in all.Values)
        {
            var scope = peer.GetType().GetField("MobileWorld", BindingFlags.Instance | BindingFlags.NonPublic)!
                .GetValue(peer);
            if (scope is not null && (uint)ProbeField(scope, "Character") == character)
            {
                if (selected is not null) throw new Exception("duplicate current character scope");
                selected = scope;
            }
        }
        var s = selected ?? throw new Exception("portal current selection missing: " + host.MobileAdmissionDiagnostics);
        var registry = (NewMobileRuntimeRegistry)ProbeField(s, "Registry");
        var handle = (NewMobileRuntimeHandle)ProbeField(s, "Runtime");
        var state = registry.CaptureMetric(handle).State;
        return (((MobileMapDefinition)ProbeField(s, "Map")).MobileMapId,
            (uint)ProbeField(s, "SpeedEpoch"), (bool)ProbeField(s, "Ready"),
            (bool)ProbeField(s, "SpeedReady"), state, registry.InspectMetricQueue(handle),
            registry.IsMetricSpatialTransferReady(handle), (MetricNavigation)ProbeField(s, "Navigation"));
    }
}

Vector3f PortalWire(MetricPoint p) => new((float)p.X, 0, (float)p.Z);
Vector3f PortalFacing(MetricFacing d) => new((float)d.X, 0, (float)d.Z);

void PortalWaitReady(WirePeer peer, uint character, uint map)
{
    Until(() =>
    {
        var a = PortalActual(character);
        return a.Map == map && a.Ready && a.SpeedReady && peer.Instance.MapId == map &&
            peer.Speed?.SpeedEpoch == a.SpeedEpoch && peer.Committed &&
            peer.Npcs.Count == maps.ForMap(map).Count(e => e.SourceDisplayOnly);
    }, "portal map " + map + " actual45/56/57 and complete source roster");
}

void WalkOnePortal(WirePeer peer, uint character)
{
    var start = PortalActual(character);
    PortalWaitReady(peer, character, start.Map);
    start = PortalActual(character);
    Check(!start.State.Moving && start.Queue.PendingCount == 0 && start.TransferReady,
        "portal starts from actual idle/empty FIFO");
    var portal = MobileWalkPortal.ForMap(start.Map);
    var center = new MetricPoint(portal.X, portal.Z);
    if (!start.Navigation.TryPlan(start.State.Position, center, out var route, out string why))
        throw new Exception("portal route unavailable: " + why);
    var targets = route!.Waypoints.ToArray();
    int firstWire = peer.Opcodes.Count;
    long oldRosterEpoch = peer.Begin!.SelectionEpoch;
    uint oldSpeedEpoch = peer.Speed!.SpeedEpoch;
    int sentWalks = 0, sentStops = 0;

    foreach (var target in targets)
    {
        var before = PortalActual(character);
        if (before.Map != start.Map) break; // Portal may already have committed at a prior corner.
        Check(before.Ready && before.SpeedReady && before.SpeedEpoch == oldSpeedEpoch,
            "segment owns current speed epoch");
        Check(before.Navigation.ContainsSegment(before.State.Position, target) &&
              MetricPoint.Distance(before.State.Position, target) <= 256,
            "one legal source-profile segment");
        ulong walkToken = checked(before.Queue.LastToken + 1);
        Vector3f endpoint = PortalWire(target);
        peer.SendMobile(MobileWorldCodec.EncodeWalkRequest(new(
            oldSpeedEpoch, PortalWire(before.State.Position), PortalFacing(before.State.Facing),
            endpoint, 0, 0, new[] { endpoint })));
        sentWalks++;

        // No owner47/48/49 notification exists in the repeated profile. Observe
        // actual accepted FIFO and authoritative position, never wait for ACK.
        // At portal radius <=1.75 stop while still moving, rather than relying
        // exclusively on endpoint auto-idle. This sends the ordinary49 path.
        Until(() =>
        {
            var a = PortalActual(character);
            return a.Map != start.Map || a.Queue.LastToken >= walkToken &&
                (MetricPoint.Distance(a.State.Position, target) <= 0.000001 ||
                 MetricPoint.Distance(a.State.Position, center) <= MobileWalkPortal.ActivationRadius - 0.25);
        }, "actual47 segment arrival");
        var arrived = PortalActual(character);
        if (arrived.Map != start.Map) break; // Never send retired epoch after new Ready.
        ulong stopToken = checked(arrived.Queue.LastToken + 1);
        peer.SendMobile(MobileWorldCodec.EncodeStopRequest(new(
            oldSpeedEpoch, PortalWire(arrived.State.Position), PortalFacing(arrived.State.Facing), false)));
        sentStops++;
        Until(() =>
        {
            var a = PortalActual(character);
            return a.Map != start.Map || a.Queue.LastToken >= stopToken &&
                !a.State.Moving && a.Queue.PendingCount == 0 && a.Queue.RouteToken is null && a.TransferReady;
        }, "actual49 consumed / portal commit");
        var after = PortalActual(character);
        if (after.Map != start.Map) break;
        Check(MetricPoint.Distance(after.State.Position, target) <= 0.000001,
            "completed nonportal segment without teleport");
    }

    PortalWaitReady(peer, character, portal.TargetMapId);
    var finish = PortalActual(character);
    Check(sentWalks > 0 && sentStops > 0, "real TCP47 and49 were sent for portal walk");
    Check(peer.Speed!.SpeedEpoch > oldSpeedEpoch && peer.Begin!.SelectionEpoch > oldRosterEpoch,
        "portal renews speed and roster epochs");
    Check(finish.Map == portal.TargetMapId && !finish.State.Moving && finish.TransferReady &&
          MetricPoint.Distance(finish.State.Position, new(portal.TargetX, portal.TargetZ)) <= 0.000001,
        "portal target position and true idle");
    ushort[] controls = peer.Opcodes.Skip(firstWire).Where(op => op is 43 or 44 or 42 or 56).ToArray();
    Check(controls.SequenceEqual(new ushort[] { 43, 44, 42, 56 }),
        "actual portal43/44/42/56 ordered control sequence");
    Check(source.Select(e => e.CreationIdentity).SequenceEqual(generation),
        "portal retains dormant source NPC roots");
    Console.WriteLine($"PORTAL {start.Map}->{portal.TargetMapId} segments47={sentWalks} stops49={sentStops} " +
        $"speedEpoch={oldSpeedEpoch}->{peer.Speed!.SpeedEpoch} rosterEpoch={oldRosterEpoch}->{peer.Begin!.SelectionEpoch}");
}

// The current Program.cs opts into --mobile-map8 for its initial full-source
// roster assertions. Thus use one normal bootstrap8->25, then prove25->8->25.
// Do not merely change launch to25: existing initial Npcs.Count==source.Length
// checks assume map8 and would need separate corresponding changes.
if (PortalActual(first).Map == 8) WalkOnePortal(p1, first);
Check(PortalActual(first).Map == 25, "normal portal preparation at map25");
WalkOnePortal(p1, first);
Check(PortalActual(first).Map == 8, "normal25->8 portal");
WalkOnePortal(p1, first);
Check(PortalActual(first).Map == 25, "normal8->25 portal return");


Check(source.All(e=>e.Creature.InspectSourceRuntime().LastFrame>=180),"real source accepted maintenance beyond180");
// Default/off server refuses a source client without loading any source startup input.
await using(var defaultHost=new BusinessServer(new(business,Path.Combine(output,"default-save"),args[1],0,AdventureNavigationPath:east)))
{
 await defaultHost.StartAsync();using var socket=new TcpClient();await socket.ConnectAsync("127.0.0.1",defaultHost.Port);
 await FrameCodec.WriteJsonAsync(socket.GetStream(),Op.AuthRegister,new AuthRequest{RequestId="source_to_default",Username="sourceoff",Password="source-test-password",SourceWorld=startup.Identity});
 using var wait=new CancellationTokenSource(TimeSpan.FromSeconds(10));var response=await FrameCodec.ReadAsync(socket.GetStream(),wait.Token)??throw new Exception("default server closed");var rejected=response.Json<AuthResult>();
 Check(!rejected.Success&&rejected.Error=="source_world_capability_mismatch"&&defaultHost.Store.State.Accounts.Count==0,"source capability rejected by default server before account writes");
 Check(!File.Exists(Path.Combine(output,"default-save","source-world-display-save.json")),"default profile creates no source marker");
}
File.WriteAllText(Path.Combine(output,"results.json"),JsonSerializer.Serialize(new{status="PASS",checks,actualLive=source.Length,templates=p2.TemplateRows.Length,host=host.SourceWorldDiagnostics,originalGsExecuted=false,clientRendering="UNRUN",portal="PASS actual8-25-8-25"},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine("PASS SourceWorldTcp "+checks);

sealed class WirePeer(SourceWorldIdentity identity):IDisposable
{
 TcpClient? client;CancellationTokenSource? stop;Task? reader;readonly ConcurrentQueue<Packet> incoming=new();Exception? error;
 public readonly Dictionary<string,Packet> Replies=[];public readonly List<ushort> Opcodes=[];public readonly List<uint> Created=[];public readonly HashSet<uint> Npcs=[];public readonly List<SourceNpcWireInstance> Roster=[];
 public byte[]? LastAuthRaw;
 public readonly List<CapturedFrame> CapturedFrames=[];
 public SourceNpcRosterBegin? Begin;public SourceNpcWireTemplate[] TemplateRows=[];public bool Committed;public ObjGuid Hero;public InstGuid Instance;public Vector3f Position;public MobileSpeedSettings? Speed;public string Token="";int chunks;
 public string Diagnostic=>$"opcodes={string.Join(',',Opcodes.TakeLast(8))} roster={Roster.Count} npcs={Npcs.Count} committed={Committed} error={error}";
 public void Connect(int port){Disconnect();client=new();client.Connect("127.0.0.1",port);stop=new();var stream=client.GetStream();var ct=stop.Token;reader=Task.Run(async()=>{try{while(await FrameCodec.ReadAsync(stream,ct) is{} p)incoming.Enqueue(p);}catch(Exception ex)when(ex is IOException or OperationCanceledException or ObjectDisposedException){if(!ct.IsCancellationRequested)error=ex;}});}
 public string Send(ushort op,Versioned value){var id=Guid.NewGuid().ToString("N");value=value with{RequestId=id};client!.GetStream().Write(FrameCodec.Encode(op,JsonSerializer.SerializeToUtf8Bytes(value,value.GetType(),WireJson.Options)));return id;}
 public void SendMobile(M p)=>client!.GetStream().Write(FrameCodec.Encode(p.Opcode,p.Payload));
 public void Pump()
 {
  while(incoming.TryDequeue(out var p))
  {
   Opcodes.Add(p.Opcode);if(p.Opcode==Op.AuthResult)LastAuthRaw=p.Payload;var m=new M(p.Opcode,p.Payload);
   if(p.Opcode is SourceWorldWire.RosterBegin or SourceWorldWire.RosterChunk or SourceWorldWire.RosterCommit)CapturedFrames.Add(new(p.Opcode,Convert.ToBase64String(p.Payload)));
   if(p.Opcode>=1000&&p.Opcode is not(SourceWorldWire.RosterBegin or SourceWorldWire.RosterChunk or SourceWorldWire.RosterCommit))
   {using var d=JsonDocument.Parse(p.Payload);if(d.RootElement.TryGetProperty("requestId",out var id)&&id.GetString() is{Length:>0} key)Replies[key]=p;continue;}
   switch(p.Opcode)
   {
    case 44:var load=MobileWorldCodec.DecodeLoadMap(m);ResetWorld();Hero=load.HeroGuid;Instance=load.InstanceGuid;Position=new(load.LoadPosition.X,load.LoadPosition.Y,load.LoadPosition.Z);SendMobile(MobileWorldCodec.EncodeLoadMapFinish());break;
    case 56:Speed=MobileWorldCodec.DecodeSpeedSettings(m);SendMobile(MobileWorldCodec.EncodeSpeedAcknowledgment(new(Speed.SpeedEpoch,Speed.AckKey)));break;
    case SourceWorldWire.RosterBegin:if(Begin is not null)throw new Exception("duplicate roster begin");Begin=WireJson.Decode<SourceNpcRosterBegin>(p.Payload);SourceWorldWire.ValidateBegin(Begin,identity,Instance.Raw);TemplateRows=Begin.Templates;break;
    case SourceWorldWire.RosterChunk:var chunk=WireJson.Decode<SourceNpcRosterChunk>(p.Payload);SourceWorldWire.ValidateChunk(chunk,Begin??throw new Exception("chunk before begin"),chunks++);Roster.AddRange(chunk.Instances);break;
    case SourceWorldWire.RosterCommit:var commit=WireJson.Decode<SourceNpcRosterCommit>(p.Payload);SourceWorldWire.ValidateCommit(commit,Begin??throw new Exception("commit before begin"),chunks,Roster);Committed=true;break;
    case 82:var obj=MobileWorldCodec.DecodeCreateObject(m,Hero);if(obj.Guid.TypeId!=10)break;if(!Committed||!Roster.Any(x=>x.RuntimeUid==obj.Guid.Uid)||!Npcs.Add(obj.Guid.Uid))throw new Exception("uncommitted/duplicate/unlisted82");Created.Add(obj.Guid.Uid);CapturedFrames.Add(new(p.Opcode,Convert.ToBase64String(p.Payload)));var item=Roster.Single(x=>x.RuntimeUid==obj.Guid.Uid);var t=TemplateRows[item.TemplateOrdinal];if(obj.Body.Unit.CharPrototypeId!=t.PrototypeId||obj.Body.Locatable.ModelId!=t.ModelId||obj.Body.Values32[4]!=t.Level||obj.Body.Values64[3]!=t.InitialHp||obj.Body.Values64[4]!=t.InitialHp)throw new Exception("source actual82 fields");break;
   }
  }
 }
 public void ResetWorld(){CapturedFrames.Clear();Begin=null;Committed=false;chunks=0;Roster.Clear();Npcs.Clear();Created.Clear();TemplateRows=[];Speed=null;}
 public void Disconnect(){stop?.Cancel();client?.Dispose();try{reader?.GetAwaiter().GetResult();}catch(OperationCanceledException){}stop?.Dispose();stop=null;client=null;reader=null;while(incoming.TryDequeue(out _)){};}
 public void Dispose()=>Disconnect();
}
sealed record CapturedFrame(ushort Opcode,string PayloadBase64);
sealed class TestClock:TimeProvider
{
 long ticks;long utc=new DateTimeOffset(2026,10,22,10,0,0,TimeSpan.Zero).ToUnixTimeMilliseconds();
 public override long TimestampFrequency=>TimeSpan.TicksPerSecond;public override long GetTimestamp()=>Interlocked.Read(ref ticks);public override DateTimeOffset GetUtcNow()=>DateTimeOffset.FromUnixTimeMilliseconds(Interlocked.Read(ref utc));
 internal void Advance(long ms){Interlocked.Add(ref ticks,ms*TimeSpan.TicksPerMillisecond);Interlocked.Add(ref utc,ms);}
 public override ITimer CreateTimer(TimerCallback callback,object? state,TimeSpan due,TimeSpan period)=>new Timer();
 sealed class Timer:ITimer{public bool Change(TimeSpan due,TimeSpan period)=>true;public void Dispose(){}public ValueTask DisposeAsync()=>ValueTask.CompletedTask;}
}
