using Jianxia2.Server.GS.Lifecycle;
using System.Text.Json;

var checks = 0; var scenarios = new List<string>();
void Check(bool value, string message) { if (!value) throw new Exception(message); checks++; Console.WriteLine("PASS " + message); }
void Throws<T>(Action action, string message) where T : Exception
{ try { action(); } catch (T) { Check(true, message); return; } throw new Exception("Expected " + typeof(T).Name + ": " + message); }
void Equal<T>(IEnumerable<T> actual, IEnumerable<T> expected, string message) => Check(actual.SequenceEqual(expected), message + " :: " + string.Join(',', actual));
void Scenario(string name, Action body) { body(); scenarios.Add(name); }

Scenario("injected-startup-and-cleanup-boundaries", () =>
{
    var clock = new TestClock(); var phases = new List<StartupBoundary>(); var clean = new List<CleanupBoundary>(); var core = new KCoreServerShell(clock, new([]));
    var server = new KSwordOnLineSever(core, s => { phases.Add(s); return true; }, clean.Add, _ => { });
    Check(!server.Breathe().ContinueRunning, "uninitialized server cannot breathe");
    Check(server.Init(), "explicit injected startup succeeds"); Equal(phases, new[]{StartupBoundary.PackagesAndLogging,StartupBoundary.RequiredGsVersion,StartupBoundary.VersionAndServerConfiguration,StartupBoundary.ServiceConfiguration,StartupBoundary.ClientConnections,StartupBoundary.UnknownCategoryAt10C8290,StartupBoundary.CoreInitialize,StartupBoundary.AcquireCoreShell,StartupBoundary.ShellSetupAt673D52,StartupBoundary.ShellSetupAt674F96,StartupBoundary.DatabaseConnection,StartupBoundary.RelayHostConnection,StartupBoundary.RelayChatConnection,StartupBoundary.RelayTongConnection,StartupBoundary.GatewayConnection,StartupBoundary.TimerAndVersionRequests}, "verified startup boundary order");
    Check(server.Fidelity.StartupCoverage.Contains("ordering boundaries only"), "mechanical state does not claim full original Init");
    server.RequestStop(); Check(!server.Breathe().ContinueRunning, "stopped outer loop returns stop"); server.Cleanup(); server.Cleanup();
    Equal(clean, new[]{CleanupBoundary.NoOpBoundaryAt4862F2,CleanupBoundary.StopServerUnderLock,CleanupBoundary.ReleaseCoreShell,CleanupBoundary.CoreUninitialize,CleanupBoundary.ClientCleanupAt4862FC,CleanupBoundary.ReleaseConnectionAt1F64F80,CleanupBoundary.ReleaseConnectionAt1F64700,CleanupBoundary.ReleaseConnectionAt1F5D5A0,CleanupBoundary.ReleaseConnectionAt1F5DE20,CleanupBoundary.ReleaseConnectionAt1F66120,CleanupBoundary.DestroyServerContainer}, "cleanup order and NEW idempotence"); Throws<InvalidOperationException>(() => core.Breathe(), "cleaned core rejects tick"); Throws<InvalidOperationException>(() => server.Init(), "NEW instance cannot reinitialize");
    foreach(var fail in new[]{ StartupBoundary.RequiredGsVersion, StartupBoundary.GatewayConnection })
    {
        phases.Clear(); clean.Clear(); var c = new KCoreServerShell(new TestClock(), new([]));
        var s = new KSwordOnLineSever(c, step => { phases.Add(step); return step != fail; }, clean.Add, _ => { });
        Check(!s.Init(), "failure at " + fail + " is not fabricated success"); Check(phases[^1] == fail, "initialization stops at failed boundary"); Check(!s.Breathe().ContinueRunning, "failed init cannot enter the world"); s.Cleanup();
        Check(clean.Contains(CleanupBoundary.ReleaseCoreShell) == (fail == StartupBoundary.GatewayConnection), "cleanup releases a shell only if acquisition boundary succeeded");
    }
});
Scenario("18fps-zero-equality-and-single-step", () =>
{
    var clock = new TestClock(); var core = new KCoreServerShell(clock, new([])); core.Init();
    Check(core.Breathe() is { Advanced:true, Frame:1 }, "elapsed0 equality accepts first frame"); Check(!core.Breathe().Advanced, "second elapsed0 probe does not advance");
    clock.ElapsedMilliseconds = 55; Check(!core.Breathe().Advanced, "55ms cannot advance second frame"); clock.ElapsedMilliseconds = 56; Check(core.Breathe().Frame == 2, "56ms accepts second frame");
    clock.ElapsedMilliseconds = 111; Check(!core.Breathe().Advanced, "111ms is below next exact 18FPS boundary"); clock.ElapsedMilliseconds = 112; Check(core.Breathe().Frame == 3, "112ms reaches next boundary");
    clock.ElapsedMilliseconds = 1000; Check(core.Breathe().Frame == 4, "large elapsed jump advances only one frame"); int catchups = 0; while(core.Breathe().Advanced) { catchups++; if(catchups > 30) throw new Exception("unbounded catchup"); }
    Check(catchups == 15 && core.Frame == 19, "repeated calls catch up individually, including elapsed0 initial frame");
    Check(core.Breathe().Timing == TimingModel.ObservedGsGate_NewMonotonicClock_CheckedRange, "each result exposes NEW timing adapter mode");
    core.ResetFrameBaseline(); Check(core.FrameBaseline == 19 && core.Breathe().Frame == 20, "explicit baseline reset preserves equality behavior");
    clock.ElapsedMilliseconds = 999; Throws<InvalidOperationException>(() => core.Breathe(), "NEW adapter rejects backward clock");
    Check(!core.Fidelity.OriginalGettimeofdayBaselineBugImplemented && !core.Fidelity.CpuClockForcedAdvanceImplemented && !core.Fidelity.OriginalInt32OverflowEmulated, "timer bug, CPU fallback, and overflow noncoverage are machine-visible");
    var hugeClock = new TestClock(); var huge = new KCoreServerShell(hugeClock, new([])); huge.Init(); hugeClock.ElapsedMilliseconds = KCoreServerShell.MaximumElapsedMilliseconds + 1;
    Throws<OverflowException>(() => huge.Breathe(), "out-of-established ordinary gate range is rejected, not wrapped");
});
Scenario("outer-polling-idle-and-frame-maintenance", () =>
{
    var events = new List<string>(); var clock = new TestClock(); var core = new KCoreServerShell(clock, new([]), (name, _) => events.Add(name));
    var server = new KSwordOnLineSever(core, _ => true, _ => { }, address => events.Add(address), _ => events.Add("frame-maintenance")); server.Init();
    var first = server.Breathe(); Equal(events.Take(6), new[]{"0x47f38e","0x48ed1e","0x46c2d6","0x465bbc","0x4789cc","0x48645e"}, "MsgLoop's six exact poll addresses precede core"); Check(first.ContinueRunning && first.FrameAdvanced && first.SleepRequestMicroseconds == 0, "accepted frame returns continue and source zero-sleep hint"); Check(events[^1] == "frame-maintenance", "frame maintenance follows core/world boundary");
    events.Clear(); var idle = server.Breathe(); Equal(events, new[]{"0x47f38e","0x48ed1e","0x46c2d6","0x465bbc","0x4789cc","0x48645e"}, "idle still polls all six external boundaries"); Check(idle.ContinueRunning && !idle.FrameAdvanced && idle.SleepRequestMicroseconds == 1000, "idle continues without claiming a frame and requests 1ms");
    server.Cleanup();
});
Scenario("all-world-messages-before-any-updates-single-pass", () =>
{
    var events = new List<string>(); var clock = new TestClock(); var pools = new EntityPools(32); var qa = new TestQueue(); var qb = new TestQueue(); var a = new WorldLoop(0,pools,qa); var b = new WorldLoop(1,pools,qb);
    a.UnknownCommandBoundary = m => { events.Add("A:"+m.Command); if(m.Command==10)qb.Enqueue(new(11,0,0,0)); if(m.Command==12)qa.Enqueue(new(13,0,0,0)); };
    b.UnknownCommandBoundary = m => { events.Add("B:"+m.Command); if(m.Command==20)qa.Enqueue(new(21,0,0,0)); };
    a.BeforeRegionBoundaryAt6D8F02 = (_,_)=>events.Add("update-A"); b.BeforeRegionBoundaryAt6D8F02 = (_,_)=>events.Add("update-B"); qa.Enqueue(new(10,0,0,0));qa.Enqueue(new(12,0,0,0)); qb.Enqueue(new(20,0,0,0));
    var core = new KCoreServerShell(clock,new([a,b]));core.Init();core.Breathe();
    Equal(events,new[]{"A:10","A:12","A:13","B:20","B:11","update-A","update-B"},"per-world FIFO/drain and whole message pass before updates"); Check(qa.Count==1&&qb.Count==0,"late-world to earlier-world message stays queued, no global fixed point");
    events.Clear();clock.ElapsedMilliseconds=56;core.Breathe();Equal(events,new[]{"A:21","update-A","update-B"},"deferred earlier-world message appears next frame");
    events.Clear(); a.UnknownGateField0C=-1; b.UnknownGateField10=-1;qa.Enqueue(new(99,0,0,0));clock.ElapsedMilliseconds=112;core.Breathe();Equal(events,new[]{"A:99"},"invalid worlds still drain messages but skip world updates");
});
Scenario("region-stage-order-activation-and-wall-clock", () =>
{
    var pools=new EntityPools(32);var clock=new TestClock{WallClockSeconds=1700000000};var events=new List<string>();FrameContext? playerContext=null;
    var region=new RegionLoop(7,pools,(_,stage)=>events.Add("stage:"+stage)){ActivationValueAt1F80=1};
    region.PrimaryNpcs.Add(pools.Npcs.Insert(1,new(c=>{Check(c.PlayerWallClockSeconds==null,"NPC receives no invented player wallclock argument");events.Add("npc");})));
    var secondary=new KNpc(_=>events.Add("npc2"));region.UnknownCategoryNpcAt38.Add(pools.Npcs.Insert(2,secondary));
    region.Objects.Add(pools.Objects.Insert(1,new(_=>events.Add("object"))));region.Missles.Add(pools.Missles.Insert(1,new(_=>events.Add("missle"))));region.Players.Add(pools.Players.Insert(1,new(c=>{playerContext=c;events.Add("player");})));region.UnknownCategoryAtF8.Add(pools.UnknownCategory.Insert(1,new(_=>events.Add("unknown"))));region.UnrestoredActivationExpiryMissleBoundary=_=>events.Add("expiry-boundary");
    var world=new WorldLoop(0,pools,new WorldMessageQueue());world.Regions.Add(region);world.SupplementalNpcs.Add(pools.Npcs.Insert(3,new(_=>events.Add("supplemental-npc"))));var set=new KSubWorldSet([world]);set.MainLoop(new(1,0),clock);
    Equal(events,new[]{"stage:NpcPrimaryAt08","npc","stage:UnknownCategoryNpcAt38","npc2","stage:ObjectAt68","object","stage:MissleAt98","missle","stage:PlayerAtC8","player","stage:UnknownCategoryAtF8","unknown","expiry-boundary","supplemental-npc"},"source six-stage order, expiry tail, then supplemental NPC");
    Check(secondary.UnknownCategoryCountdownAt1340==17,"NPC2 reset18 immediately decrements17");Check(playerContext?.PlayerWallClockSeconds==1700000000&&clock.WallClockReads==1,"one wall clock read per active region player stage");Check(set.ActiveRegionCount==1&&region.ActivationValueAt1F80==0,"active count includes region before 1-to0 countdown");
    events.Clear();set.MainLoop(new(2,56),clock);Equal(events,new[]{"supplemental-npc"},"activation0 skips all region stages, not supplemental world NPC");Check(set.ActiveRegionCount==0,"active count resets each world pass");
    foreach(int activation in new[]{-1,18,19}){region.ActivationValueAt1F80=activation;region.Update(new(3,112),clock);Check(region.ActivationValueAt1F80==(activation==18?17:activation),"activation !=0 and signed countdown range for "+activation);}
});
Scenario("npc2-per-region-budget-and-expiry",()=>
{
    var pools=new EntityPools(512);var region=new RegionLoop(0,pools){ActivationValueAt1F80=19};var clock=new TestClock();int updated=0;var npcs=new List<KNpc>();
    for(int i=1;i<=101;i++){var npc=new KNpc(_=>updated++);npcs.Add(npc);region.UnknownCategoryNpcAt38.Add(pools.Npcs.Insert(i,npc));}
    region.Update(new(1,0),clock);Check(updated==100,"exactly100 due NPC2 updates per region");Check(npcs.Take(100).All(n=>n.UnknownCategoryCountdownAt1340==17),"all accepted NPC2 counters finish at17");Check(npcs[100].UnknownCategoryCountdownAt1340==-1,"101st due counter still decrements after budget denial");
    region.Update(new(2,56),clock);Check(updated==101&&npcs[100].UnknownCategoryCountdownAt1340==17,"over-budget NPC gets next eligible region visit");Check(npcs[0].UnknownCategoryCountdownAt1340==16,"positive countdown decrements without update");
    var r2=new RegionLoop(1,pools){ActivationValueAt1F80=19};var other=new KNpc(_=>updated++);r2.UnknownCategoryNpcAt38.Add(pools.Npcs.Insert(200,other));r2.Update(new(1,0),clock);Check(updated==102,"budget is per region, not global");
    var expired=new KNpc(_=>throw new Exception("expired update")){ExpiryFrameAt1840=1,UnknownCategoryCountdownAt1340=7};var eh=pools.Npcs.Insert(201,expired);r2.UnknownCategoryNpcAt38.Add(eh);r2.Update(new(2,56),clock);Check(pools.Npcs.Find(eh)==null&&expired.UnknownCategoryCountdownAt1340==7,"expired NPC removal skips countdown branch");
});
Scenario("generation-identity-stale-delete-and-player-association",()=>
{
    var pools=new EntityPools(8);var q=new WorldMessageQueue();var world=new WorldLoop(0,pools,q);var results=new List<WorldCommandResult>();world.MessageObserved=(_,_,r)=>results.Add(r);
    var first=pools.Npcs.Insert(1,new(_=>{}));var player=new KPlayer(_=>{});player.AssociateNpc(first);Check(player.ResolveNpc(pools.Npcs)!=null,"player resolves associated NPC handle");
    q.Enqueue(KWorldMsgNode.NewGenerationCheckedNpcRemoval(first));Check(pools.Npcs.Remove(first),"remove first slot generation");var replacement=pools.Npcs.Insert(1,new(_=>{}));Check(replacement.Generation>first.Generation,"NEW generation changes on slot reuse");world.MsgLoop(new(1,0));
    Check(results[^1]==WorldCommandResult.MissingOrStaleNpcRejected&&pools.Npcs.Find(replacement)!=null,"late queued removal cannot delete replacement NPC");Check(player.ResolveNpc(pools.Npcs)==null,"NEW stale association cannot silently attach to replacement");player.AssociateNpc(replacement);Check(player.ResolveNpc(pools.Npcs)!=null,"explicit association can choose replacement");
    q.Enqueue(KWorldMsgNode.NewGenerationCheckedNpcRemoval(replacement));q.Enqueue(KWorldMsgNode.NewGenerationCheckedNpcRemoval(replacement));world.MsgLoop(new(2,56));Equal(results,new[]{WorldCommandResult.MissingOrStaleNpcRejected,WorldCommandResult.NpcRemoved,WorldCommandResult.MissingOrStaleNpcRejected},"matching delete once and safe repeated/missing rejection");
    q.Enqueue(new(2002,1,2,3));world.MsgLoop(new(3,112));Check(results[^1]==WorldCommandResult.UnknownOrUnimplementedCommand,"unknown relocation semantics are not implemented by guessed args");
    Check(typeof(KPlayer).BaseType==typeof(KCoreObject)&&!typeof(KNpc).IsAssignableFrom(typeof(KPlayer))&&typeof(KNpc).BaseType==typeof(KCharacter),"RTTI inheritance preserved without Player-is-NPC mistake");
    Throws<ArgumentOutOfRangeException>(()=>player.AssociateNpc(new(0,1)),"source Player association rejects index0");Check(pools.Npcs.Find(new(-1,1))==null&&pools.Npcs.Find(new(8,1))==null,"NPC index-table bounds reject negative and capacity indices");
});
Scenario("safe-mutation-and-next-frame-deletion",()=>
{
    var pools=new EntityPools(16);var q=new WorldMessageQueue();var world=new WorldLoop(0,pools,q);var region=new RegionLoop(0,pools){ActivationValueAt1F80=19};world.Regions.Add(region);var clock=new TestClock();int visits=0;EntityHandle self=default;
    self=pools.Npcs.Insert(1,new(_=>{visits++;q.Enqueue(KWorldMsgNode.NewGenerationCheckedNpcRemoval(self));}));region.PrimaryNpcs.Add(self);var set=new KSubWorldSet([world]);var core=new KCoreServerShell(clock,set);core.Init();core.Breathe();Check(visits==1&&pools.Npcs.Find(self)!=null,"update enqueues deletion but queue phase is already over");clock.ElapsedMilliseconds=56;core.Breathe();Check(visits==1&&pools.Npcs.Find(self)==null,"next frame command removes before update, stale list skipped");
    EntityHandle next=default;var first=pools.Npcs.Insert(2,new(_=>region.PrimaryNpcs.Remove(next)));next=pools.Npcs.Insert(3,new(_=>throw new Exception("removed membership still updated")));region.PrimaryNpcs.Clear();region.PrimaryNpcs.Add(first);region.PrimaryNpcs.Add(next);region.Update(new(3,112),clock);Check(pools.Npcs.Find(next)!=null&&!region.PrimaryNpcs.Contains(next),"NEW iteration rechecks removed membership without deleting pool entity");
});
Scenario("reentrant-boundary-rejection",()=>
{
    var clock=new TestClock();var core=new KCoreServerShell(clock,new([]));KSwordOnLineSever? server=null;bool rejected=false;
    server=new(core,_=>true,_=>{},_=>{if(rejected)return;try{server!.MainLoop();}catch(InvalidOperationException){rejected=true;}});server.Init();server.Breathe();Check(rejected&&core.Frame==1,"NEW guard rejects callback reentry without extra frames");server.Cleanup();
});
Scenario("unknown-primary-expiry-bit-is-not-a-named-business-flag",()=>
{
    var pools=new EntityPools(8);var r=new RegionLoop(0,pools){ActivationValueAt1F80=19};int visits=0;
    var normal=pools.Npcs.Insert(1,new(_=>throw new Exception("unflagged expired primary updated")){ExpiryFrameAt1840=1});
    var bypass=pools.Npcs.Insert(2,new(_=>visits++){ExpiryFrameAt1840=1,UnknownFlagWordAt138=0x200});
    var secondary=pools.Npcs.Insert(3,new(_=>throw new Exception("expired secondary used primary bypass")){ExpiryFrameAt1840=1,UnknownFlagWordAt138=0x200});
    r.PrimaryNpcs.Add(normal);r.PrimaryNpcs.Add(bypass);r.UnknownCategoryNpcAt38.Add(secondary);r.Update(new(2,56),new TestClock());
    Check(pools.Npcs.Find(normal)==null,"primary expiration applies when unknown bit0x200 is clear");
    Check(pools.Npcs.Find(bypass)!=null&&visits==1,"source unknown bit0x200 bypasses primary expiration and permits update");
    Check(pools.Npcs.Find(secondary)==null,"secondary expiration does not inherit the primary unknown-bit gate");
});
Scenario("independent-time-and-region-edge-boundaries",()=>
{
    int updates=0;var pools=new EntityPools(4);var world=new WorldLoop(0,pools,new WorldMessageQueue()){BeforeRegionBoundaryAt6D8F02=(_,_)=>updates++};var clock=new TestClock();var core=new KCoreServerShell(clock,new([world]));core.Init();clock.ElapsedMilliseconds=119304647;Check(core.Breathe().Advanced&&updates==1,"independent literal119304647 remains inside normal nonoverflowing operand range");
    var rejectedClock=new TestClock();var rejected=new KCoreServerShell(rejectedClock,new([world]));rejected.Init();rejectedClock.ElapsedMilliseconds=119304648;Throws<OverflowException>(()=>rejected.Breathe(),"independent literal119304648 is outside normal gate range");Check(rejected.Frame==0&&updates==1,"range rejection causes no frame increment or world callback");
    int stageCount=0;var region=new RegionLoop(1,pools,(_,_)=>stageCount++){ActivationValueAt1F80=-9};world.Regions.Add(region);var set=new KSubWorldSet([world]);set.MainLoop(new(1,0),new TestClock());Check(stageCount==6&&set.ActiveRegionCount==1&&region.ActivationValueAt1F80==-9,"negative activation really executes six stages and contributes to active count");
    int npcUpdates=0;var npc=new KNpc(_=>npcUpdates++){UnknownCategoryCountdownAt1340=1,ExpiryFrameAt1840=10};var h=pools.Npcs.Insert(1,npc);region.UnknownCategoryNpcAt38.Add(h);region.Update(new(10,0),new TestClock());Check(npcUpdates==0&&npc.UnknownCategoryCountdownAt1340==0&&pools.Npcs.Find(h)!=null,"NPC2 countdown1 becomes0 without update and expiry==frame survives");region.Update(new(10,0),new TestClock());Check(npcUpdates==1&&npc.UnknownCategoryCountdownAt1340==17,"NPC2 reaches update on the next eligible visit");
});
Scenario("direct-public-loop-cleanup-reentry-is-rejected",()=>
{
    foreach(bool messagePhase in new[]{true,false})
    {
        KSwordOnLineSever? server=null;bool rejected=false;int cleanCalls=0,polls=0;var clock=new TestClock();var core=new KCoreServerShell(clock,new([]),(_,_)=>{if(messagePhase||rejected)return;try{server!.Cleanup();}catch(InvalidOperationException){rejected=true;}});
        server=new(core,_=>true,_=>cleanCalls++, _=>{polls++;if(!messagePhase||rejected)return;try{server!.Cleanup();}catch(InvalidOperationException){rejected=true;}});server.Init();if(messagePhase)server.MsgLoop();else server.MainLoop();Check(rejected&&cleanCalls==0,"direct public "+(messagePhase?"MsgLoop":"MainLoop")+" callback cannot partly clean up lifecycle");server.Cleanup();Check(cleanCalls==11,"normal cleanup remains available after rejected reentry");if(messagePhase)Check(polls==6,"rejected cleanup leaves the complete polling phase intact");
    }
});
var report=new { status="PASS", scenarios=scenarios.Count, checks, scenarioNames=scenarios, fidelity=new FidelityStatus(), originalGsExecuted=false, worlddbRead=false, portsOpened=false, standaloneOnly=true };
Console.WriteLine($"GS_FOUNDATION_LIFECYCLE PASS scenarios={scenarios.Count} checks={checks} original_gs_executed=false worlddb_read=false");
if(args.Length==1)File.WriteAllText(args[0],JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true,Converters={new System.Text.Json.Serialization.JsonStringEnumConverter()}})+"\n");
return 0;

sealed class TestClock : IFrameClock
{
    public long ElapsedMilliseconds { get; set; }
    private long _seconds;
    public int WallClockReads { get; private set; }
    public long WallClockSeconds { get { WallClockReads++;return _seconds; } set=>_seconds=value; }
}
sealed class TestQueue : IWorldMessageQueue
{
    private readonly Queue<KWorldMsgNode> _messages=new();public int Count=>_messages.Count;
    public void Enqueue(KWorldMsgNode m)=>_messages.Enqueue(m);
    public bool TryDequeue(out KWorldMsgNode m)=>_messages.TryDequeue(out m);
}
