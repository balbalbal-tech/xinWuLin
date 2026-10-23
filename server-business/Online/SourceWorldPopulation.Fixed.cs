using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

internal sealed record SourceFixedOutcome(int Ordinal,string RegionPath,int RecordIndex,string? OriginIdentitySha256,
    string Phase,string Reason,uint? RuntimeUid,bool Allocated,bool Attached);
internal sealed record SourceFixedReceipt(SourceFixedAdmission Admission,MobileOrdinaryMapEntry Entry,
    object Root,object Fifo,object Creation,long Generation,int PoolIndex,object WorldOwner,string WorldEpoch,InstGuid Instance);

internal sealed partial class SourceWorldPopulation
{
    private SourceFixedOutcome[] fixedOutcomes=[];
    private readonly List<SourceFixedReceipt> fixedReceipts=[];
    private readonly Dictionary<MobileOrdinaryMapEntry,SourceFixedReceipt> fixedByEntry=new(ReferenceEqualityComparer.Instance);
    internal IReadOnlyList<SourceFixedOutcome> FixedOutcomes=>Array.AsReadOnly(fixedOutcomes);
    internal IReadOnlyList<SourceFixedReceipt> FixedReceipts=>fixedReceipts.AsReadOnly();
    internal SourceFixedReceipt? FindFixed(MobileOrdinaryMapEntry entry)=>committed?fixedByEntry.GetValueOrDefault(entry):null;
    internal static void CleanupAfterStartupFailure(IEnumerable<MobileOrdinaryMapEntry> entries,Exception original)
    {
        List<Exception>? failures=null;
        foreach(var entry in entries)
        {
            try{entry.Dispose();}
            catch(Exception cleanup){failures??=[original];failures.Add(cleanup);}
        }
        if(failures is not null)throw new AggregateException("source_population_startup_cleanup_failed",failures);
        // Caller rethrows the original failure preserving its stack when cleanup succeeded.
    }
    internal long FixedQueued82 {get;private set;}
    internal void RecordQueuedFixed82()=>FixedQueued82++;
    internal SourceFixedWireInstance[] FixedRoster(uint mapId)
    {
        if(!committed)throw new InvalidOperationException("fixed_population_not_committed");
        var contract=Startup.FixedPublicContract??throw new InvalidDataException("fixed_public_contract_required");
        return fixedReceipts.Where(r=>r.Instance.MapId==mapId).Select((r,ordinal)=>
        {
            var plan=r.Admission.Plan;var state=r.Entry.Creature.Capture();
            var template=contract.Templates.Single(t=>t.FixedTemplateIdentitySha256==plan.Template.IdentitySha256);
            return new SourceFixedWireInstance(ordinal,state.Guid.Uid,template.Ordinal,r.Generation,
                SourceFixedWire.FixedOriginKind,plan.OriginIdentitySha256,plan.Region.VirtualPath,plan.Region.Sha256,
                plan.RecordIndex,plan.RecordOffset,plan.RecordSha256,plan.DisplayName,plan.Native.X,plan.Native.Y,
                state.Position.X,state.Position.Y,state.Position.Z,0);
        }).ToArray();
    }
    private void CreateFixedEntries(TimeProvider time,NewMobileRuntimeRegistry registry,New_MobileWorldRegionOwner world,
        ISet<uint> used,List<MobileOrdinaryMapEntry> entries)
    {
        if(Startup.PlanV2 is not {} combined)return; // Legacy v1 allocation remains unchanged.
        var fixedPlan=combined.FixedPart;
        if(fixedPlan.SourceRecordCount>combined.CombinedBudget.FixedRecordCapacity)
            throw new InvalidOperationException("fixed_population_budget");
        if(fixedPlan.MembershipProfile is not null)fixedSession=new(registry,world,WorldEpoch);
        fixedOutcomes=new SourceFixedOutcome[fixedPlan.SourceRecordCount];
        for(int ordinal=0;ordinal<fixedOutcomes.Length;ordinal++)
        {
            var source=fixedPlan.Entries[ordinal];
            SourceFixedOutcome Result(string phase,string reason,uint? uid=null,bool allocated=false)=>new(
                ordinal,source.RegionPath,source.RecordIndex,source.Plan?.OriginIdentitySha256,phase,reason,uid,allocated,false);
            if(source.Preallocation is not {} admitted)
            {fixedOutcomes[ordinal]=Result("fixed-preallocation",source.Blocker);continue;}
            // Explicit NEW allocation namespace, not the source template hash or a recovered original UID.
            // Record ordinals include blocked rows; failures retain their gap and never shift later identities.
            uint uid=checked(920000u+(uint)ordinal);
            if(used.Contains(uid)){fixedOutcomes[ordinal]=Result("fixed-allocation","runtime_uid_conflict",uid);continue;}
            try
            {
                var instance=InstGuid.Create(1,checked((ushort)Startup.RuntimeMapBinding.MobileMapId),Startup.RuntimeMapBinding.MobileMap.InstanceType);
                if(fixedSession is not null)SharedProfileFaultForTest?.Invoke("before-fixed:"+ordinal);
                var entry=MobileOrdinaryMapEntry.CreateFixed(admitted,uid,instance,time,registry,world,used,fixedSession);
                entries.Add(entry);fixedOutcomes[ordinal]=Result("fixed-allocated-unattached","",uid,true);
            }
            catch(Exception error)when(error is ArgumentException or InvalidDataException or InvalidOperationException or NotSupportedException or OverflowException)
            {fixedOutcomes[ordinal]=Result("fixed-allocation",error.Message,uid);throw;} // Abort startup on uncertain native failure; outer owner disposes earlier entries.
        }
    }
    private void CommitFixedMembership()
    {
        if(fixedSession is not null)SharedProfileFaultForTest?.Invoke("before-fixed-commit");
        var pending=new List<SourceFixedReceipt>();
        foreach(var entry in Entries.Where(e=>e.Creature.SourceFixed is not null))
        {
            var admission=entry.Creature.SourceFixed!;var root=entry.Creature.InspectFixedRuntime();var state=entry.Creature.Capture();
            var loc=root.PrivateShimLocation;
            int actualX=checked(loc.BaseX+(loc.OffsetX>>10)),actualY=checked(loc.BaseY+(loc.OffsetY>>10));
            if(!entry.Sampler.ContainsSubject(entry.Subject)||!root.PoolResolvesSame||!root.SameFifo||!root.AttributeOwnerIsSelf||
                root.RuntimeUid!=state.Guid.Uid||(fixedSession is null&&!ReferenceEquals(root.PrivateShimOwner,entry.RegionOwner))||
                !ReferenceEquals(state.CreationIdentity,entry.CreationIdentity)||!state.Live||state.Instance!=entry.Instance||
                entry.Instance.MapId!=Startup.RuntimeMapBinding.MobileMapId||entry.LoadedWorld is not{IsRetired:false} world||
                world.Descriptor.MapId!=Startup.RuntimeMapBinding.SourceGsMapId||
                actualX!=admission.Plan.Native.X||actualY!=admission.Plan.Native.Y||loc.Direction!=0||
                world.LocateNativePoint(actualX,actualY) is null||!world.Navigation.Contains(new(admission.Display.X,admission.Display.Z)))
                throw new InvalidOperationException("fixed_population_actual_membership");
            if(fixedSession is not null)entry.Creature.RequireFixedSharedMembership(fixedSession,world,WorldEpoch);
            pending.Add(new(admission,entry,root.RootLifetime,root.FifoLifetime,entry.CreationIdentity,
                entry.Creature.SourceGeneration,root.PoolIndex,world,WorldEpoch,entry.Instance));
        }
        foreach(var receipt in pending)
        {
            int index=Array.FindIndex(fixedOutcomes,o=>o.RuntimeUid==receipt.Entry.Creature.Guid.Uid&&o.Allocated);
            if(index<0)throw new InvalidOperationException("fixed_membership_outcome_missing");
            fixedByEntry.Add(receipt.Entry,receipt);fixedReceipts.Add(receipt);
            fixedOutcomes[index]=fixedOutcomes[index] with{Phase="NEW-fixed-membership",Attached=true};
        }
    }
}
