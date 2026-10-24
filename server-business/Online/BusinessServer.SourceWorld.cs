using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private SourceWorldStartup? _sourceWorldStartup;
    private SourceWorldPopulation? _sourceWorldPopulation;
    private bool SourceWorldEnabled=>_sourceWorldStartup is not null;
    private bool SourceWorldAuthentication(SourceWorldIdentity? identity)=>identity==_sourceWorldStartup?.Identity;
    internal object? SourceWorldDiagnostics=>_sourceWorldPopulation?.Diagnostics();
    private sealed class SourceRosterDelivery(MobileInitialNpcSnapshotScope scope,byte[][] frames,IEnumerable<MobileOrdinaryMapEntry> entries)
    {
        internal readonly MobileInitialNpcSnapshotScope Scope=scope;
        internal readonly byte[][] Frames=frames;
        internal readonly HashSet<MobileOrdinaryMapEntry> Entries=new(entries,ReferenceEqualityComparer.Instance);
        internal int Next;
        internal bool Committed=>Next==Frames.Length;
    }
    private void BeginSourceWorldRoster(Peer peer,MobileSelection selection)
    {
        if(!SourceWorldEnabled)return;
        var pop=_sourceWorldPopulation??throw new InvalidOperationException("source_world_population_missing");
        if(selection.SourceRoster is not null||selection.InitialSnapshots is not null)throw new InvalidOperationException("source_roster_duplicate_ready");
        var scope=new MobileInitialNpcSnapshotScope(selection,peer.WholeSelectionEpoch,pop.WorldEpoch,selection.Instance);
        var instances=pop.Roster(selection.Instance.MapId);var templates=pop.Startup.PublicContract.Templates;
        var digest=SourceWorldWire.Digest(pop.Startup.Identity,pop.WorldEpoch,peer.WholeSelectionEpoch,selection.Instance.Raw,templates,instances);
        int chunks=(instances.Length+SourceWorldWire.InstancesPerChunk-1)/SourceWorldWire.InstancesPerChunk;
        var begin=new SourceNpcRosterBegin(1,pop.Startup.Identity,pop.WorldEpoch,peer.WholeSelectionEpoch,selection.Instance.Raw,instances.Length,chunks,digest,templates);
        SourceWorldWire.ValidateBegin(begin,pop.Startup.Identity,selection.Instance.Raw);
        var frames=new List<byte[]>();int bytes=0;
        void Add<T>(ushort opcode,T value){bytes=checked(bytes+SourceWorldWire.PayloadBudget(value));if(bytes>SourceWorldWire.MaximumRosterPayloadBytes)throw new InvalidDataException("source_roster_total_bytes");frames.Add(FrameCodec.Encode(opcode,WireJson.Encode(value)));}
        Add(SourceWorldWire.RosterBegin,begin);
        for(int i=0;i<chunks;i++)
        {
            var chunk=new SourceNpcRosterChunk(1,pop.WorldEpoch,peer.WholeSelectionEpoch,selection.Instance.Raw,i,instances.Skip(i*SourceWorldWire.InstancesPerChunk).Take(SourceWorldWire.InstancesPerChunk).ToArray());
            SourceWorldWire.ValidateChunk(chunk,begin,i);Add(SourceWorldWire.RosterChunk,chunk);
        }
        var commit=new SourceNpcRosterCommit(1,pop.WorldEpoch,peer.WholeSelectionEpoch,selection.Instance.Raw,instances.Length,chunks,digest);
        SourceWorldWire.ValidateCommit(commit,begin,chunks,instances);Add(SourceWorldWire.RosterCommit,commit);
        AppendFixedRosterFrames(peer,selection,pop,frames);
        selection.SourceRoster=new(scope,frames.ToArray(),selection.OrdinaryEntries);
        var references=selection.OrdinaryEntries.Where(e=>e.Creature.Live).Select(SourceSnapshotReference).ToArray();
        selection.InitialSnapshots=new(scope,references,pop.Startup.RuntimeBudgetRequirements.OrdinaryCapacity);
        // Control prefix already queued. Roster is independently bounded and never authorizes a partial prefix.
        DrainSourceRoster(peer,selection);
    }
    private static MobileInitialNpcSnapshotReference SourceSnapshotReference(MobileOrdinaryMapEntry entry)
    {
        var creature=entry.Creature;object root=creature.SourceFixed is not null?creature.InspectFixedRuntime().RootLifetime:creature.SourceDisplayOnly?creature.InspectSourceRuntime().RootLifetime:creature.InspectRuntime().RootLifetime;
        return new(entry,root,entry.CreationIdentity,creature.SourceDisplayOnly?creature.SourceGeneration:1,entry.RegionOwner,creature.Guid,entry.Instance);
    }
    private bool SourceScopeCurrent(Peer peer,MobileSelection selected,MobileInitialNpcSnapshotScope scope)
        =>SourceWorldEnabled&&ReferenceEquals(peer.MobileWorld,selected)&&selected.Ready&&peer.WholeSelectionEpoch==scope.SelectionEpoch&&
          ReferenceEquals(scope.Selection,selected)&&scope.WorldEpoch==_sourceWorldPopulation?.WorldEpoch&&scope.Instance==selected.Instance&&
          peer.SourceWorldAccepted==_sourceWorldStartup!.Identity&&SourceFixedAuthentication(peer.SourceFixedAccepted)&&!peer.IsClosing&&MobileAuthority(peer);
    private bool DrainSourceRoster(Peer peer,MobileSelection selected)
    {
        var delivery=selected.SourceRoster;
        if(delivery is null||!SourceScopeCurrent(peer,selected,delivery.Scope))return false;
        int work=0;
        while(!delivery.Committed&&work++<16)
        {
            var result=peer.TryEnqueueSourceRoster(delivery.Frames[delivery.Next],()=>SourceScopeCurrent(peer,selected,delivery.Scope));
            if(result!=MobileInitialNpcSnapshotAdmission.Admitted)return false;
            delivery.Next++;
        }
        return delivery.Committed;
    }
    private MobileInitialNpcSnapshotCurrent? ReadSourceSnapshotCurrent(Peer peer,MobileSelection scope,MobileInitialNpcSnapshotReference reference)
    {
        if(scope.InitialSnapshots is not{} queue||scope.SourceRoster is not{Committed:true}||!SourceScopeCurrent(peer,scope,queue.Scope)||reference.Entry is not MobileOrdinaryMapEntry entry||
            !scope.SourceRoster.Entries.Contains(entry)||!ReferenceEquals(_mobileOrdinaryMaps?.Find(entry.MapId,entry.Subject.SourceNpcId),entry)||entry.LoadedWorld is not{IsRetired:false}||
            !entry.Creature.Live||entry.Instance!=scope.Instance||!ReferenceEquals(entry.Sampler,scope.Sampler))return null;
        if(entry.Creature.SourceFixed is not null)
        {if(peer.SourceFixedAccepted is null||_sourceWorldPopulation?.FindFixed(entry) is null)return null;}
        else if(entry.SourceDisplayOnly&&_sourceWorldPopulation?.Find(entry) is null)return null;
        var lease=scope.PlayerConnection;
        if(lease is null||!TryValidateMobilePlayerSender(lease,out var currentPeer)||!ReferenceEquals(peer,currentPeer))return null;
        var snap=entry.Creature.Capture();
        return new(queue.Scope,SourceSnapshotReference(entry),true,snap.Live,snap.IsDead,
            scope.Sampler.IsEligibleForRecipient(entry.Subject,scope.ReceiverIndex,lease.Link),scope.Knows(entry.Subject.SourceNpcId,entry.CreationIdentity));
    }
    private MobileInitialNpcSnapshotAdmission AdmitSourceSnapshot(Peer peer,MobileSelection scope,
        MobileInitialNpcSnapshotReference reference,Func<MobileInitialNpcSnapshotEligibility> inspect)
        =>peer.TryAdmitInitialNpcSnapshot(inspect,()=>
        {
            var entry=(MobileOrdinaryMapEntry)reference.Entry;
            CreatureCreateBody? body;string? error;
            bool built=entry.Creature.SourceFixed is not null
                ?peer.SourceFixedAccepted is not null&&_sourceWorldPopulation?.FindFixed(entry) is not null
                    ?entry.Creature.TryBuildFixedCreate(entry.RegionOwner,scope.Instance,out body,out error)
                    :RefuseFixedSnapshot(out body,out error)
                :entry.Creature.TryBuildCreate(entry.RegionOwner,scope.Instance,out body,out error);
            if(!built)throw new InvalidDataException(error);
            return MobileInitialNpcSnapshotPayload.Encode(reference,body!,scope.Hero);
        },()=>{scope.MarkKnown(reference.Guid.Uid,reference.Creation);if(((MobileOrdinaryMapEntry)reference.Entry).Creature.SourceFixed is not null)_sourceWorldPopulation!.RecordQueuedFixed82();else if(((MobileOrdinaryMapEntry)reference.Entry).SourceDisplayOnly)_sourceWorldPopulation!.RecordQueued82();});
    private void DrainSourceWorldSnapshots(long frame)
    {
        if(!SourceWorldEnabled)return;
        foreach(var peer in _peers.Values)
        {
            if(peer.MobileWorld is not{Ready:true} scope||scope.InitialSnapshots is not{} queue)continue;
            if(!DrainSourceRoster(peer,scope))continue;
            queue.Drain(frame,s=>SourceScopeCurrent(peer,scope,s),r=>ReadSourceSnapshotCurrent(peer,scope,r),
                (r,inspect)=>AdmitSourceSnapshot(peer,scope,r,inspect));
        }
    }
    private bool PublishSourceWorldSample(StableCurrentRegionSampler sampler,ObjectSampleForRecipient sample)
    {
        if(!SourceWorldEnabled)return false;
        var peer=_peers.Values.SingleOrDefault(p=>p.MobileWorld?.ReceiverIndex==sample.RecipientPlayerIndex&&ReferenceEquals(p.MobileWorld.Sampler,sampler));
        if(peer?.MobileWorld is not{Ready:true} scope||scope.SourceRoster is not{Committed:true}||
            _mobileOrdinaryMaps?.Find(scope.Instance.MapId,sample.SourceNpcId) is not{} entry)return true;
        if(entry.Creature.SourceFixed is not null&&(peer.SourceFixedAccepted is null||_sourceWorldPopulation?.FindFixed(entry) is null))return true;
        if(scope.Knows(sample.SourceNpcId,entry.CreationIdentity))return true; // Stationary source profile has no mutable health/path sidecars.
        var reference=SourceSnapshotReference(entry);var queue=scope.InitialSnapshots;
        if(queue is null)return true;
        MobileInitialNpcSnapshotEligibility Inspect()=>MobileInitialNpcSnapshotIdentity.Inspect(queue.Scope,reference,ReadSourceSnapshotCurrent(peer,scope,reference));
        AdmitSourceSnapshot(peer,scope,reference,Inspect);return true;
    }
    private sealed partial class Peer
    {
        internal SourceWorldIdentity? SourceWorldAccepted;
        private byte[]? sourceRosterAuthorizedFrame;
        internal MobileInitialNpcSnapshotAdmission TryEnqueueSourceRoster(byte[] frame,Func<bool> current)
        {
            lock(_sendGate)
            {
                if(IsClosing||Stop.IsCancellationRequested)return MobileInitialNpcSnapshotAdmission.Closed;
                if(!current())return MobileInitialNpcSnapshotAdmission.Stale;
                if(_sourceOrder is not null?!_sourceOrder.CanReserve(1,frame.Length):!_out.Reader.CanCount||_out.Reader.Count>=64||Volatile.Read(ref _queuedBytes)>1024*1024-frame.Length)
                    return MobileInitialNpcSnapshotAdmission.NoCredit;
                try{sourceRosterAuthorizedFrame=frame;return Enqueue(frame)?MobileInitialNpcSnapshotAdmission.Admitted:MobileInitialNpcSnapshotAdmission.Closed;}
                finally{sourceRosterAuthorizedFrame=null;}
            }
        }
    }
}

public sealed partial class BusinessServer
{
    private static void ValidateSourceWorldOptions(MobileBootstrapOptions value)
    {
        if(value.SourceWorld is null)return;
        bool tasks=value.SourceWorld.FixedTaskContacts is not null;
        if(tasks&&(value.MobileMapId!=25||!value.EnableStarter261||!value.EnableManualLevelUp))throw new InvalidDataException("fixed_task_source_options");
        if(value.Audience!=MobileBootstrapAudience.GodotEquipmentCrossMapAdmission||!value.EnableBoundedPortalLifetimeTransfer||
            value.MobileMapId is not(25 or 8)||value.MobileNavigationPath is null||value.NpcStopAfterSteps is not null||
            value.OriginalNpcRealmPath is not null||value.TaskFlowVersion!=(tasks?MobileTaskFlowContract.Version:0)||value.TaskExperienceRulesVersion!=(tasks?2:1))
            throw new InvalidDataException("source_world_isolated_profile");
        // Only the pre-existing network/portal substrate may be combined. New option flags fail closed by default.
        foreach(var p in typeof(MobileBootstrapOptions).GetProperties())
            if(p.PropertyType==typeof(bool)&&p.Name!=nameof(MobileBootstrapOptions.EnableBoundedPortalLifetimeTransfer)&&!(tasks&&p.Name is nameof(MobileBootstrapOptions.EnableStarter261) or nameof(MobileBootstrapOptions.EnableManualLevelUp))&&p.GetValue(value) is true)
                throw new InvalidDataException("source_world_incompatible_option:"+p.Name);
    }
}

