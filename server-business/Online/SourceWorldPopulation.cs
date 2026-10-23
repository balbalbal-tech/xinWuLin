using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

internal sealed record SourceWorldAttemptOutcome(string AttemptIdentitySha256,int SortIndex,int AttemptIndex,
    string Phase,string Reason,uint? RuntimeUid,bool Allocated,bool Attached);
internal sealed record SourceNpcAdmissionReceipt(SourceWorldAttempt Attempt,MobileOrdinaryMapEntry Entry,
    object Root,object Fifo,object Creation,long Generation,int PoolIndex,object PrivateShimOwner,object WorldOwner,
    string WorldEpoch,InstGuid Instance,string MembershipPolicy);

/// <summary>Actual startup ownership, not another proposed-spawn planner. Map entries own root disposal.</summary>
internal sealed partial class SourceWorldPopulation
{
    internal const string MembershipPolicy="NEW-map-level-region0-sampler/private-single-root-shim/native-direction0-v1";
    internal SourceWorldStartup Startup {get;}
    internal string WorldEpoch {get;}=System.Guid.NewGuid().ToString("N");
    private readonly List<MobileOrdinaryMapEntry> ownedEntries=[];
    internal IReadOnlyList<MobileOrdinaryMapEntry> Entries {get;}
    private readonly object fixedLifecycleGate=new();
    private SourceFixedSharedRegionSession? fixedSession;
    internal bool UsesSharedFixed=>Startup.FixedPopulation?.MembershipProfile is not null;
    internal bool SharedFixedClosed=>fixedSession is null||fixedSession.IsClosed;
    internal void CloseSharedFixed() {lock(fixedLifecycleGate)fixedSession?.Dispose();}
    internal void RetrySharedFixedCleanup()
    {
        lock(fixedLifecycleGate)
        {
        List<Exception> failures=[];
        foreach(var entry in Entries){try{entry.Dispose();}catch(Exception ex){failures.Add(ex);}}
        if(failures.Count==0){try{fixedSession?.RetireRemaining();CloseSharedFixed();}catch(Exception ex){failures.Add(ex);}}
        if(failures.Count>0)throw new AggregateException("fixed_shared_cleanup_pending",failures);
        }
    }
    internal IReadOnlyList<SourceWorldAttemptOutcome> Outcomes=>Array.AsReadOnly(outcomes);
    internal IReadOnlyList<SourceNpcAdmissionReceipt> Receipts=>receipts.AsReadOnly();
    private readonly SourceWorldAttemptOutcome[] outcomes;
    private readonly List<SourceNpcAdmissionReceipt> receipts=[];
    private readonly Dictionary<MobileOrdinaryMapEntry,SourceNpcAdmissionReceipt> byEntry=new(ReferenceEqualityComparer.Instance);
    internal Action<string>? SharedProfileFaultForTest {get;set;}
    private bool committed;
    internal long Queued82 {get;private set;}
    internal static SourceWorldPopulation Create(SourceWorldStartup startup,TimeProvider time,
        NewMobileRuntimeRegistry registry,New_MobileWorldRegionOwner world,IEnumerable<uint> occupied,
        Action<SourceWorldPopulation>? retainOwnership=null)
    {
        if(startup.FixedPopulation?.MembershipProfile is not null&&retainOwnership is null)
            throw new InvalidOperationException("fixed_shared_retained_owner_required");
        var population=new SourceWorldPopulation(startup);
        lock(population.fixedLifecycleGate)
        {
            retainOwnership?.Invoke(population); // Before any root or session allocation.
            population.Initialize(time,registry,world,occupied);return population;
        }
    }
    private SourceWorldPopulation(SourceWorldStartup startup)
    {Startup=startup;outcomes=new SourceWorldAttemptOutcome[startup.Plan.Attempts.Count];Entries=ownedEntries.AsReadOnly();}
    private void Initialize(TimeProvider time,NewMobileRuntimeRegistry registry,New_MobileWorldRegionOwner world,IEnumerable<uint> occupied)
    {
        var startup=Startup;var plan=startup.Plan;var used=occupied.ToHashSet();var entries=ownedEntries;
        try
        {
            for(int ordinal=0;ordinal<plan.Attempts.Count;ordinal++)
            {
                var a=plan.Attempts[ordinal];
                SourceWorldAttemptOutcome Result(string phase,string reason,uint? uid=null,bool allocated=false)=>new(a.IdentitySha256,a.Sort.IniSortIndex,a.AttemptIndex,phase,reason,uid,allocated,false);
                if(a.Display.Status!=SourceNewDisplayAdmissionStatus.WithinNewNavigation)
                {outcomes[ordinal]=Result("NEW-display-admission",a.Display.Status.ToString());continue;}
                if(!a.Sort.Template.Capabilities.StationaryDisplayPlan)
                {outcomes[ordinal]=Result("template-contract",string.Join(",",a.Sort.Template.UnsupportedReasons));continue;}
                // NEW scoped UID namespace, unrelated to source hash or client prototype. Every failed attempt keeps its ordinal gap.
                uint uid=checked(910000u+(uint)ordinal);
                if(!used.Add(uid)){outcomes[ordinal]=Result("allocation","runtime_uid_conflict",uid);continue;}
                try
                {
                    var entry=MobileOrdinaryMapEntry.CreateSource(a,uid,InstGuid.Create(1,checked((ushort)startup.RuntimeMapBinding.MobileMapId),startup.RuntimeMapBinding.MobileMap.InstanceType),time,registry,world);
                    entries.Add(entry);outcomes[ordinal]=Result("allocated-unattached","",uid,true);
                }
                catch(Exception error)when(error is ArgumentException or InvalidDataException or InvalidOperationException or NotSupportedException or OverflowException)
                {outcomes[ordinal]=Result("allocation",error.Message,uid);}
            }
            CreateFixedEntries(time,registry,world,used,entries);

        }
        catch(Exception error)
        {
            if(UsesSharedFixed)
            {try{RetrySharedFixedCleanup();}catch(Exception cleanup){throw new AggregateException("fixed_shared_initialization_cleanup",error,cleanup);}}
            else CleanupAfterStartupFailure(entries,error);
            throw;
        }
    }
    internal void CommitMembership()
    {
        if(committed)throw new InvalidOperationException("source_population_duplicate_commit");
        foreach(var entry in Entries.Where(e=>e.Creature.SourceFixed is null))
        {
            var a=entry.Creature.SourceAttempt!;var root=entry.Creature.InspectSourceRuntime();var state=entry.Creature.Capture();
            if(!entry.Sampler.ContainsSubject(entry.Subject)||!root.PoolResolvesSame||!root.SameFifo||!root.AttributeOwnerIsSelf||
                !state.Live||!ReferenceEquals(root.PrivateShimOwner,entry.RegionOwner)||!ReferenceEquals(state.CreationIdentity,entry.CreationIdentity)||
                state.Instance!=entry.Instance||entry.Instance.MapId!=Startup.RuntimeMapBinding.MobileMapId||entry.LoadedWorld is not{IsRetired:false} world||world.Descriptor.MapId!=Startup.RuntimeMapBinding.SourceGsMapId)
                throw new InvalidOperationException("source_population_actual_membership");
            receipts.Add(new(a,entry,root.RootLifetime,root.FifoLifetime,entry.CreationIdentity,entry.Creature.SourceGeneration,root.PoolIndex,
                entry.RegionOwner,world,WorldEpoch,entry.Instance,MembershipPolicy));
            int index=Array.FindIndex(outcomes,x=>x.AttemptIdentitySha256==a.IdentitySha256);
            outcomes[index]=outcomes[index] with{Phase="NEW-membership",Attached=true};
        }
        CommitFixedMembership();
        foreach(var receipt in receipts)byEntry.Add(receipt.Entry,receipt);
        committed=true;
    }
    internal SourceNpcAdmissionReceipt? Find(MobileOrdinaryMapEntry entry)=>committed?byEntry.GetValueOrDefault(entry):null;
    internal SourceNpcWireInstance[] Roster(uint mapId)=>committed?receipts.Where(r=>r.Instance.MapId==mapId).Select(r=>
    {
        var t=Startup.PublicContract.Templates.Single(t=>t.BoundTemplateSha256==r.Attempt.Sort.Template.IdentitySha256);
        var s=r.Entry.Creature.Capture();var n=r.Entry.Creature.InspectSourceRuntime();
        return new SourceNpcWireInstance(s.Guid.Uid,t.Ordinal,r.Generation,r.Attempt.IdentitySha256,n.NativeX,n.NativeY,s.Position.X,s.Position.Y,s.Position.Z,0);
    }).ToArray():throw new InvalidOperationException("source_population_not_committed");
    internal void RecordQueued82()=>Queued82++;
    internal object Diagnostics()
    {
        if(Startup.PlanV2 is {} v2)
        {
            var fixedPart=v2.FixedPart;
            var result=new{profile=Startup.Identity.Profile,WorldEpoch,MembershipPolicy,Startup.Identity,
                joinExclusions=v2.JoinExclusions is {} exclusions?new {profile=SourceJoinExclusionPolicy.Profile,exclusions.IdentitySha256,
                    exclusions.SourceGsMapId,exclusions.SourceInventorySha256,exclusions.IniSourceSha256,exclusions.DatSourceSha256,
                    exclusions.ExcludedIni,exclusions.ExcludedDat}:null,
                planVersion=2,attempted=outcomes.Length,allocated=outcomes.Count(x=>x.Allocated),attached=receipts.Count,
                live=receipts.Count(x=>x.Entry.Creature.Live),Queued82,
                fixedRecords=fixedPart.SourceRecordCount,fixedReady=fixedPart.ReadyCount,
                fixedBlocked=fixedPart.Entries.Count(e=>!e.ReadyForAllocation),fixedAllocated=fixedOutcomes.Count(o=>o.Allocated),fixedAttached=fixedReceipts.Count,fixedQueued82=FixedQueued82,
                fixedFailures=fixedOutcomes.Where(o=>!o.Attached),
                missingFixedRegions=fixedPart.MissingRegions,
                unsupportedFixed=fixedPart.Entries.Where(e=>!e.ReadyForAllocation).Select(e=>new{
                    e.RegionPath,e.RecordIndex,e.SourceTemplateKey,IdentitySha256=e.Plan?.IdentitySha256,e.Blocker}),
                perTemplate=outcomes.GroupBy(o=>o.SortIndex).Select(g=>new{sort=g.Key,attempted=g.Count(),allocated=g.Count(o=>o.Allocated),attached=g.Count(o=>o.Attached)}),
                failures=outcomes.Where(o=>!o.Attached).GroupBy(o=>new{o.Phase,o.Reason}).Select(g=>new{g.Key.Phase,g.Key.Reason,count=g.Count()})};
            if(fixedPart.MembershipProfile is null)return result;
            var shared=System.Text.Json.JsonSerializer.SerializeToNode(result)!.AsObject();
            shared["fixedMembershipProfile"]=fixedPart.MembershipProfile;
            shared["fixedOccupancyScope"]="fixed-only; excludes players, dynamic and retained fixtures; not whole-world terrain evidence";
            return shared;
        }
        return new{profile=Startup.Identity.Profile,WorldEpoch,MembershipPolicy,Startup.Identity,
        attempted=outcomes.Length,allocated=outcomes.Count(x=>x.Allocated),attached=receipts.Count,live=receipts.Count(x=>x.Entry.Creature.Live),Queued82,
        fixedRecords=Startup.Plan.FixedRecords.Count,unsupportedFixed=Startup.Plan.FixedRecords.Select(f=>new{f.IdentitySha256,f.UnsupportedReasons}),
        perTemplate=outcomes.GroupBy(o=>o.SortIndex).Select(g=>new{sort=g.Key,attempted=g.Count(),allocated=g.Count(o=>o.Allocated),attached=g.Count(o=>o.Attached)}),
        failures=outcomes.Where(o=>!o.Attached).GroupBy(o=>new{o.Phase,o.Reason}).Select(g=>new{g.Key.Phase,g.Key.Reason,count=g.Count()})};
    }
}
