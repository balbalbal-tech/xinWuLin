using System.Diagnostics;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkStep;

if(args.Length!=2)throw new ArgumentException("map25-navigation output-metrics-json");
var navigation=MetricNavigation.Load(Path.GetFullPath(args[0]));
var origin=new MetricPoint(navigation.Map.SpawnX,navigation.Map.SpawnZ);
if(!MetricProjection.TryBusinessMirror(origin,navigation.Map,out var mirror))throw new Exception("navigation mirror");
int checks=0;uint nextUid=700000;
var metrics=new List<object>();
void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;Console.WriteLine("PASS "+why);}
void Reject<T>(Action action,string why) where T:Exception
{try{action();}catch(T){Check(true,why);return;}throw new Exception("Expected "+typeof(T).Name+": "+why);}
object Field(object owner,string name)=>owner.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)!.GetValue(owner)!;
object? Invoke(object owner,string name,params object?[] values)
{
    try{return owner.GetType().GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)!.Invoke(owner,values);}
    catch(TargetInvocationException error) when(error.InnerException is not null)
    {ExceptionDispatchInfo.Capture(error.InnerException).Throw();throw;}
}
NewMobileRuntimeHandle Player(NewMobileRuntimeRegistry registry)
{
    uint id=nextUid++;
    return registry.PrepareMetric(new("budget-fixture",id.ToString(),1,"pool-test",1,100,100,mirror.XQ16,mirror.YQ16),origin,new(1,0),1,new(100,100,100,100,100,100));
}
NewOrdinaryNpcRuntime Npc(NewMobileRuntimeRegistry registry,uint? uid=null,int template=1)
    =>new(uid??nextUid++,template,new object(),512,1024,0,playerRegistry:registry);
int ReservationCount(object avatar)=>((Array)Field(avatar,"members")).Cast<object?>().Count(x=>x is not null);
void RootMatches(Recovered_NpcFreshConstruction root,int index,NewMobileRuntimeRegistry registry,string label)
{
    Check(root.CurrentIndexAt0c==index&&root.ReadKnownDword(0x108)==(uint)index&&root.ReadKnownDword(0x14d8)==(uint)index,label+" exact int32 index +0c/+108/+14d8");
    Check(ReferenceEquals(root,registry.InspectActualNpcPoolRoot(index))&&ReferenceEquals(root.CurrentOwnerAt118,root),label+" exact root/owner resolves");
}

using var countsDocument=JsonDocument.Parse(Assembly.GetExecutingAssembly().GetManifestResourceStream("SourcePopulationCounts.json")!);
var counts=countsDocument.RootElement;
var sorts=counts.GetProperty("dynamicSorts").EnumerateArray().ToArray();
var fixedRecords=counts.GetProperty("fixedRecords").EnumerateArray().ToArray();
int sourceAttempts=0;foreach(var sort in sorts)sourceAttempts=checked(sourceAttempts+sort.GetProperty("attemptCount").GetInt32());
Check(sorts.Select(x=>x.GetProperty("attemptCount").GetInt32()).SequenceEqual(new[]{85,100,1,85,80})&&sourceAttempts==351,"pinned GS105 Number metadata sums checked to351");
Check(fixedRecords.Length==10&&fixedRecords.Select(x=>x.GetProperty("recordSha256").GetString()).Distinct().Count()==10&&fixedRecords.All(x=>x.GetProperty("templateKey").GetString()=="藏红花"),"ten distinct pinned GS105 herb records, not current fixed five");
Check(counts.GetProperty("gsCommit").GetString()=="5988037fa7f800370581c30c23d3b12a37655a9c"&&!counts.GetProperty("activatable").GetBoolean(),"source metadata pinned and remains non-activatable");
var explicitBudget=NewMobilePopulationBudget.CreateExplicit(sourceAttempts,fixedRecords.Length,2,NewMobilePopulationBudget.MaximumMemoryBudgetBytes);
Check(typeof(NewMobilePopulationBudget).IsSealed&&!typeof(NewMobilePopulationBudget).IsValueType&&
    typeof(NewMobilePopulationBudget).GetConstructors().Length==0&&
    typeof(NewMobilePopulationBudget).GetProperties().All(x=>x.SetMethod is null),"budget is sealed reference type with no public constructor or mutable properties");
Reject<ArgumentNullException>(()=>new NewMobileRuntimeRegistry.SharedPlayerPool(default(NewMobilePopulationBudget)!),"default budget is null, not a zero-initialized struct bypass");
Check(explicitBudget.SourceSpawnAttemptCapacity==351&&explicitBudget.FixedNpcCapacity==10&&explicitBudget.OrdinaryNpcCapacity==361,"351 attempts +10 source static records =361 ordinary capacity only");
Check(explicitBudget.AvatarNpcCapacity==363&&explicitBudget.NpcSlotArrayLength==364&&explicitBudget.PlayerSlotArrayLength==3,"361+2 avatars with exactly one invalid slot; no spare population");
Check(NewMobilePopulationBudget.InvalidNpcSlots==1&&NewMobilePopulationBudget.InvalidPlayerSlots==1,"NPC and Player slot zero are separately reserved");
var exact=NewMobilePopulationBudget.CreateExplicit(351,10,2,explicitBudget.RequiredAdmissionBytes);
Check(exact.RequiredAdmissionBytes==exact.MemoryBudgetBytes,"exact admission memory boundary accepted");
Check(exact.RequiredAdmissionBytes==384834472L,"checked byte formula uses wide multiplication and includes sentinel arrays");
Reject<ArgumentException>(()=>NewMobilePopulationBudget.CreateExplicit(351,10,2,explicitBudget.RequiredAdmissionBytes-1),"one byte under admission budget rejected");
Reject<ArgumentOutOfRangeException>(()=>NewMobilePopulationBudget.CreateExplicit(-1,0,2,1),"negative attempt count rejected");
Reject<ArgumentOutOfRangeException>(()=>NewMobilePopulationBudget.CreateExplicit(0,-1,2,1),"negative fixed count rejected");
foreach(int players in new[]{0,3,int.MaxValue})Reject<ArgumentOutOfRangeException>(()=>NewMobilePopulationBudget.CreateExplicit(0,0,players,1),"player domain retained "+players);
foreach(long bytes in new[]{0L,-1L,long.MaxValue,NewMobilePopulationBudget.MaximumMemoryBudgetBytes+1})
    Reject<ArgumentOutOfRangeException>(()=>NewMobilePopulationBudget.CreateExplicit(0,0,2,bytes),"invalid or unbounded memory budget rejected "+bytes);
Reject<OverflowException>(()=>NewMobilePopulationBudget.CreateExplicit(int.MaxValue,1,2,NewMobilePopulationBudget.MaximumMemoryBudgetBytes),"ordinary count overflow rejected before allocation");
Reject<OverflowException>(()=>NewMobilePopulationBudget.CreateExplicit(int.MaxValue-1,0,2,NewMobilePopulationBudget.MaximumMemoryBudgetBytes),"avatar count overflow rejected before allocation");
Reject<OverflowException>(()=>NewMobilePopulationBudget.CreateExplicit(int.MaxValue-2,0,2,NewMobilePopulationBudget.MaximumMemoryBudgetBytes),"exclusive upper bound overflow rejected before allocation");
Reject<ArgumentException>(()=>NewMobilePopulationBudget.CreateExplicit(int.MaxValue-3,0,2,NewMobilePopulationBudget.MaximumMemoryBudgetBytes),"large legal int count rejected by finite memory policy");
Reject<ArgumentException>(()=>NewMobilePopulationBudget.CreateExplicit(600,0,2,NewMobilePopulationBudget.MaximumMemoryBudgetBytes),"population cannot bypass maximum memory policy");
Reject<ArgumentNullException>(()=>new NewMobileRuntimeRegistry.SharedPlayerPool(null!),"null budget rejected");
Reject<ArgumentOutOfRangeException>(()=>new NewMobileRuntimeRegistry.SharedPlayerPool(2,34),"legacy 34 ordinary still rejected");
Reject<ArgumentOutOfRangeException>(()=>new NewMobileRuntimeRegistry.SharedPlayerPool(2,-1),"legacy negative ordinary still rejected");
foreach(int capacity in new[]{0,3})Reject<ArgumentOutOfRangeException>(()=>new NewMobileRuntimeRegistry.SharedPlayerPool(capacity),"legacy player bound retained "+capacity);
using(var defaults=new NewMobileRuntimeRegistry.SharedPlayerPool())
    Check(defaults.PopulationBudget.OrdinaryNpcCapacity==0&&defaults.PopulationBudget.AvatarNpcCapacity==2&&defaults.PopulationBudget.NpcSlotArrayLength==3,"default entry remains 2 avatars /0 ordinary");
using(var unshared=new NewMobileRuntimeRegistry(navigation))
{
    var player=Player(unshared);var inspect=unshared.InspectPlayerBacking(player);
    Check(inspect.PlayerPoolIndex==1&&inspect.NpcPoolIndex==1,"nonshared player remains exact slot1");
    unshared.Retire(player);
}

void Lifecycle(string label,NewMobileRuntimeRegistry.SharedPlayerPool pool,bool playersFirst)
{
    // These are generic stationary capacity fixtures, not source species/herbs.
    // Neither source placement nor template/script/AI activation is requested.
    var budget=pool.PopulationBudget;
    using(pool)
    using(var registry=pool.CreateRegistry(navigation))
    using(var other=pool.CreateRegistry(navigation))
    {
        var state=Field(pool,"state");var avatar=Field(state,"AvatarNpcs");var gate=Field(state,"Gate");
        var members=(Array)Field(avatar,"members");
        Check(members.Length==budget.NpcSlotArrayLength&&members.GetValue(0) is null,label+" actual allocated member array exact");
        foreach(string field in new[]{"Slots","Players","Reservations"})Check(((Array)Field(state,field)).Length==budget.PlayerSlotArrayLength,label+" Player "+field+" not expanded");
        Check(registry.InspectActualNpcPoolRoot(-1) is null&&registry.InspectActualNpcPoolRoot(0) is null&&registry.InspectActualNpcPoolRoot(members.Length) is null,label+" invalid/exclusive bounds unresolved");
        var npcs=new List<NewOrdinaryNpcRuntime>();var players=new List<NewMobileRuntimeHandle>();
        GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
        long heapBefore=GC.GetTotalMemory(true),allocatedBefore=GC.GetTotalAllocatedBytes(true);
        var watch=Stopwatch.StartNew();
        try
        {
            if(playersFirst)for(int i=0;i<budget.PlayerCapacity;i++)players.Add(Player(registry));
            for(int i=0;i<budget.OrdinaryNpcCapacity;i++)npcs.Add(Npc(registry));
            Check(ReservationCount(avatar)==budget.OrdinaryNpcCapacity+(playersFirst?budget.PlayerCapacity:0),label+" exact live reservations, no hidden spare");
            Reject<InvalidOperationException>(()=>Npc(registry),label+" ordinary +1 rejected even when player slots are free");
            if(!playersFirst)for(int i=0;i<budget.PlayerCapacity;i++)players.Add(Player(registry));
            watch.Stop();
            Check(ReservationCount(avatar)==budget.AvatarNpcCapacity,label+" every usable NPC slot occupied");
            Check(members.GetValue(0) is null,label+" full pool never consumes slot0");
            Reject<InvalidOperationException>(()=>Player(other),label+" player +1 rejected across registries");
            Check(ReservationCount(avatar)==budget.AvatarNpcCapacity,label+" exhaustion does not leak or replace reservations");
            var first=(Recovered_NpcFreshConstruction)Field(npcs[0],"root");
            var last=(Recovered_NpcFreshConstruction)registry.InspectActualNpcPoolRoot(budget.AvatarNpcCapacity)!;
            RootMatches(first,playersFirst?budget.PlayerCapacity+1:1,registry,label+" first ordinary");
            RootMatches(last,budget.AvatarNpcCapacity,registry,label+" final slot");
            if(budget.AvatarNpcCapacity>255)
            {
                var high=(Recovered_NpcFreshConstruction)registry.InspectActualNpcPoolRoot(256)!;
                RootMatches(high,256,registry,label+" index256 (not byte-truncated)");
            }
            Check(npcs[0].Inspect().PoolResolvesSame&&npcs[^1].Inspect().PoolResolvesSame,label+" actual ordinary runtime sees shared membership");
            foreach(var player in players)
            {
                var inspection=registry.InspectPlayerBacking(player);
                Check(inspection.PlayerPoolIndex>=1&&inspection.PlayerPoolIndex<=budget.PlayerCapacity,label+" unchanged player backing index");
                RootMatches((Recovered_NpcFreshConstruction)inspection.NpcLifetime,inspection.NpcPoolIndex,registry,label+" avatar");
            }
            Reject<InvalidOperationException>(()=>registry.Dispose(),label+" registry cannot dispose owned ordinary roots");
            Reject<InvalidOperationException>(()=>pool.Dispose(),label+" shared pool cannot dispose live owners");

            int reusedIndex=first.CurrentIndexAt0c;uint uid=first.CurrentIdentityAt08;
            var staleReservation=members.GetValue(reusedIndex)!;
            lock(gate)
            {
                Reject<InvalidOperationException>(()=>Invoke(avatar,"Release",staleReservation,other,first),label+" foreign owner release rejected");
                Reject<InvalidOperationException>(()=>Invoke(avatar,"Release",staleReservation,registry,last),label+" wrong root release rejected");
            }
            npcs[0].Dispose();npcs.RemoveAt(0);
            Check(registry.InspectActualNpcPoolRoot(reusedIndex) is null&&ReservationCount(avatar)==budget.AvatarNpcCapacity-1,label+" released slot removed before reuse");
            Reject<InvalidOperationException>(()=>Npc(registry,template:0),label+" real construction failure after acquire rolls back");
            Check(ReservationCount(avatar)==budget.AvatarNpcCapacity-1,label+" failed root leaves no reservation");
            uint duplicate=((Recovered_NpcFreshConstruction)Field(npcs[0],"root")).CurrentIdentityAt08;
            Reject<InvalidOperationException>(()=>Npc(registry,duplicate),label+" duplicate live UID bind rolls back");
            Check(ReservationCount(avatar)==budget.AvatarNpcCapacity-1,label+" duplicate bind leaves no reservation");
            var replacement=Npc(registry,uid);npcs.Add(replacement);
            var replaced=(Recovered_NpcFreshConstruction)Field(replacement,"root");
            RootMatches(replaced,reusedIndex,registry,label+" replacement uses exact free slot");
            Check(!ReferenceEquals(first,replaced)&&replaced.CurrentIdentityAt08==uid,label+" same UID after retire is a new root lifetime");
            lock(gate)Reject<InvalidOperationException>(()=>Invoke(avatar,"Release",staleReservation,registry,first),label+" stale ABA token cannot release replacement");
            Check(ReferenceEquals(registry.InspectActualNpcPoolRoot(reusedIndex),replaced),label+" stale release leaves new root live");
            var process=Process.GetCurrentProcess();process.Refresh();
            long heapDelta=GC.GetTotalMemory(true)-heapBefore;
            var ledgers=Enumerable.Range(1,budget.AvatarNpcCapacity).Select(i=>((Recovered_NpcFreshConstruction)registry.InspectActualNpcPoolRoot(i)!).ReadManagedAccounting()).ToArray();
            long logicalCumulative=0,logicalLive=0,successfulRequests=0;
            checked{foreach(var ledger in ledgers){logicalCumulative+=ledger.CumulativeLogicalBytes;logicalLive+=ledger.LiveLogicalBytes;successfulRequests+=ledger.SuccessfulRequests;}}
            metrics.Add(new{label,playersFirst,budget.SourceSpawnAttemptCapacity,budget.FixedNpcCapacity,budget.OrdinaryNpcCapacity,budget.AvatarNpcCapacity,budget.NpcSlotArrayLength,budget.RequiredAdmissionBytes,budget.MemoryBudgetBytes,
                admissionMilliseconds=watch.Elapsed.TotalMilliseconds,managedRetainedDeltaBytes=heapDelta,
                totalAllocatedDeltaBytes=GC.GetTotalAllocatedBytes(true)-allocatedBefore,workingSetBytes=process.WorkingSet64,peakWorkingSetBytes=process.PeakWorkingSet64,
                recoveredConstructorChildLedger=new{roots=ledgers.Length,successfulRequests,cumulativeLogicalBytes=logicalCumulative,liveLogicalBytes=logicalLive,scope="Recovered child-allocation logical ledger only; not native execution, managed total or RSS"},
                scope="Capacity-only real managed roots; no source spawning, tick/AI, map activation or network performance claim"});
            Check(heapDelta<budget.RequiredAdmissionBytes,label+" observed retained heap below NEW admission allowance (not RSS guarantee)");
        }
        finally
        {
            foreach(var npc in npcs)npc.Dispose();
            foreach(var player in players)registry.Retire(player);
        }
        Check(ReservationCount(avatar)==0,label+" all reservations released");
        Check(Enumerable.Range(0,members.Length).All(i=>registry.InspectActualNpcPoolRoot(i) is null),label+" full range empty after lifecycle");
    }
    // using disposes both registries before the pool, and then idempotence is safe.
    pool.Dispose();Check(true,label+" clean owner shutdown and idempotent pool disposal");
    Reject<ObjectDisposedException>(()=>pool.CreateRegistry(navigation),label+" disposed pool rejects new registry");
}

Lifecycle("legacy33/players-last",new(2,33),false);
Lifecycle("explicit34/players-first",new(NewMobilePopulationBudget.CreateExplicit(34,0,2,64L*1024*1024)),true);
Lifecycle("source351+10/players-first",new(exact),true);
Lifecycle("source351+10/players-last",new(exact),false);
Lifecycle("source85+10/one-player",new(NewMobilePopulationBudget.CreateExplicit(85,10,1,128L*1024*1024)),false);

// Unbound ordinary reservations consume the same quota, not only bound/live roots.
using(var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(NewMobilePopulationBudget.CreateExplicit(351,10,2,exact.RequiredAdmissionBytes)))
using(var registry=pool.CreateRegistry(navigation))
{
    var state=Field(pool,"state");var avatar=Field(state,"AvatarNpcs");
    var reservations=new List<object>();
    try
    {
        for(int i=0;i<361;i++)reservations.Add(Invoke(registry,"NewAcquireOrdinaryNpc")!);
        Check(ReservationCount(avatar)==361,"all361 unbound ordinary reservations counted");
        Check(Enumerable.Range(1,363).All(i=>registry.InspectActualNpcPoolRoot(i) is null),"unbound reservations do not masquerade as live roots");
        Reject<InvalidOperationException>(()=>Invoke(registry,"NewAcquireOrdinaryNpc"),"unbound ordinary reservation +1 rejected");
        var player=Player(registry);
        Check(registry.InspectPlayerBacking(player).NpcPoolIndex==362,"unbound ordinary quota preserves avatar capacity");
        registry.Retire(player);
    }
    finally{foreach(var reservation in reservations)Invoke(reservation,"Release");}
    Check(ReservationCount(avatar)==0,"unbound reservations release to zero");
}

// Failed player preparation after reservation must not consume the second player.
using(var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(NewMobilePopulationBudget.CreateExplicit(1,0,2,16L*1024*1024)))
using(var oneRoot=pool.CreateRegistry(navigation,1))
using(var second=pool.CreateRegistry(navigation,1))
{
    var first=Player(oneRoot);var state=Field(pool,"state");var avatar=Field(state,"AvatarNpcs");
    Reject<InvalidOperationException>(()=>Player(oneRoot),"root-capacity failure after player acquire rolls back");
    Check(ReservationCount(avatar)==1,"failed player root allocation leaves exact first reservation");
    var next=Player(second);Check(ReservationCount(avatar)==2,"second registry can consume rolled-back player capacity");
    oneRoot.Retire(first);second.Retire(next);
}
File.WriteAllText(Path.GetFullPath(args[1]),JsonSerializer.Serialize(new{checks,metrics,sourceMapActivated=false},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"FINALPASS {checks} capacity/accounting/index/ownership/lifecycle checks; no original map activation");
