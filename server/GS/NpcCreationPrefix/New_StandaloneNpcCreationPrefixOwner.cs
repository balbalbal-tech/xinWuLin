namespace Jianxia2.Server.GS.Actors;

public enum New_NpcPrefixRepresentation { Audit, Compact }
public enum New_NpcCounterOrigin { ExplicitUnverifiedObservation, RecoveredSeedWriteFragmentAt4b0945 }
public enum New_NpcCreationPrefixStatus { EnteringPoolReservation, PendingFullDiagnostic, NewPoolReservationStopped,
    EnteringIndexSetup, EnteringCounterStep, EnteringIdentityStore, EnteringRegistryMapping,
    NewRegistryMappingStopped, PendingTemplate }
public enum New_NpcPrefixDisposalPhase { Live, RegistryReleased, PoolReleased }
public readonly record struct Recovered_NpcCreationArguments(int TemplateId,int SubWorldIndex,int RegionIndex,
    int CellX,int CellY,int OffsetX,int OffsetY,int RequestedKind);
public readonly record struct Recovered_HeldIdentityCounterStep(uint Before,uint FirstStore,uint? SecondStore,uint Returned);
public readonly record struct New_NpcPrefixInitializationResult(New_StandaloneNpcCreationPrefixOwner? Owner,
    string? NewFailure,New_NpcColdInitializationStatus PoolInitializationStatus,int? OriginalColdPoolInitializerReturn);
public readonly record struct Recovered_PendingNpcTemplateCall(Recovered_NpcFreshConstruction BorrowedRoot,
    int EntryPoint,int TemplateId,int SubWorldIndex,int RequestedKind,int TemplateIdMinusOneFlag);
public readonly record struct New_NpcCreationPrefixResult(New_NpcCreationPrefixStatus Status,int BoundaryPc,
    Recovered_NpcCreationArguments Arguments,New_NpcColdReservation? Reservation,
    Recovered_NpcFreshConstruction? BorrowedUnfinishedRoot,Recovered_HeldIdentityCounterStep? CounterStep,
    Recovered_IdentityRegistry.Entry? MappingEntry,string? NewFailure)
{
    // No result of this bounded operation represents the pointer return of full4ca9f6.
    public object? OriginalReturn=>null;
    public bool TemplateCalled=>false;
    public bool ActorActivated=>false;
    /// <summary>Prepared argument values at the unexecuted call boundary, not its result.</summary>
    public Recovered_PendingNpcTemplateCall? PendingTemplateCall=>
        Status==New_NpcCreationPrefixStatus.PendingTemplate&&BorrowedUnfinishedRoot is not null?
        new(BorrowedUnfinishedRoot,0x5ad3f6,Arguments.TemplateId,Arguments.SubWorldIndex,
            Arguments.RequestedKind,Arguments.TemplateId==-1?1:0):null;
}
public readonly record struct New_NpcPrefixDisposalObservation(New_NpcPrefixDisposalPhase Phase,
    int RegistryNodesBefore,int RegistryNodesAfter,New_NpcOwnerDisposal? PoolCleanup);

/// <summary>Explicit NEW standalone ownership context for a finite4ca9f6 prefix.
/// Owns its actual pool, held counter and registry; no caller startup/freshness token.
/// Fixed-NPC source receiver is global+28h, hence registry global+12a8a8h;
/// NPC pool global+12a9e8h and identity counter global+12ef0ch are distinct.
/// No original global initializer, template, world, script or activation is completed.</summary>
public sealed class New_StandaloneNpcCreationPrefixOwner : IDisposable
{
    private readonly object gate=new();
    private readonly Recovered_IdentityRegistry registry;
    private Recovered_ColdNpcPool? pool;
    private uint? counter;
    private readonly New_NpcCounterOrigin origin;
    private readonly New_NpcPrefixRepresentation representation;
    private New_NpcCreationPrefixResult? lastPrefix;
    private Recovered_HeldIdentityCounterStep? lastCounterStep;
    private New_NpcPrefixDisposalObservation disposal;
    private New_StandaloneNpcCreationPrefixOwner(New_NpcCounterOrigin origin,New_NpcPrefixRepresentation representation,
        Recovered_IdentityNodeLimits registryLimits)
    {this.origin=origin;this.representation=representation;registry=Recovered_IdentityRegistry.Recovered_ConstructAt4d4e8a(registryLimits);}

    /// <summary>Imports one explicit unverified scalar observation into a NEW private
    /// context. This is not an original global-memory read or startup attestation.</summary>
    public static New_NpcPrefixInitializationResult New_FromExplicitCounterObservation(
        uint observedCounter,New_NpcPrefixRepresentation representation,int configuredMaximum,
        Recovered_IdentityNodeLimits registryLimits,New_NpcColdPoolLimits? poolLimits=null)
        =>Create(observedCounter,New_NpcCounterOrigin.ExplicitUnverifiedObservation,representation,configuredMaximum,registryLimits,poolLimits);
    /// <summary>Explicitly selects only the proved10000 DWORD seed-write fragment.
    /// No default seed, native initializer call or original-startup-complete credential.</summary>
    public static New_NpcPrefixInitializationResult New_FromSeedWriteFragmentAt4b0945(
        New_NpcPrefixRepresentation representation,int configuredMaximum,
        Recovered_IdentityNodeLimits registryLimits,New_NpcColdPoolLimits? poolLimits=null)
        =>Create(10000,New_NpcCounterOrigin.RecoveredSeedWriteFragmentAt4b0945,representation,configuredMaximum,registryLimits,poolLimits);
    private static New_NpcPrefixInitializationResult Create(uint value,New_NpcCounterOrigin origin,
        New_NpcPrefixRepresentation representation,int maximum,Recovered_IdentityNodeLimits registryLimits,New_NpcColdPoolLimits? poolLimits)
    {
        if(representation is not New_NpcPrefixRepresentation.Audit and not New_NpcPrefixRepresentation.Compact)
            throw new ArgumentOutOfRangeException(nameof(representation));
        // Owner metadata and empty registry are allocated before any pool/root lifetime.
        var owner=new New_StandaloneNpcCreationPrefixOwner(origin,representation,registryLimits);
        var initialized=representation==New_NpcPrefixRepresentation.Compact?
            New_CompactRuntimeColdNpcPool.New_InitializeCompactRuntimeConfiguredAt4b08c7(maximum,poolLimits):
            Recovered_ColdNpcPool.Recovered_InitializeConfiguredAt4b08c7(maximum,poolLimits);
        if(initialized.State is null){owner.registry.Dispose();return new(null,initialized.NewFailure,initialized.Status,initialized.OriginalInitializerReturn);}
        owner.pool=initialized.State;
        // The explicit source seed fragment, or explicit NEW observation import, only
        // becomes known here. No unobserved CLR-zero counter can escape the factory.
        owner.counter=value;
        return new(owner,null,initialized.Status,initialized.OriginalInitializerReturn);
    }
    private void Live()
    {if(pool is null||counter is null||disposal.Phase!=New_NpcPrefixDisposalPhase.Live)throw new ObjectDisposedException(nameof(New_StandaloneNpcCreationPrefixOwner));}
    public New_NpcCounterOrigin CounterOrigin=>origin;
    public New_NpcPrefixRepresentation Representation=>representation;
    public uint ReadCurrentCounter(){lock(gate){Live();return counter!.Value;}}
    public uint? LastHeldCounterObservation {get{lock(gate)return counter;}}
    public Recovered_HeldIdentityCounterStep? LastCounterStep {get{lock(gate)return lastCounterStep;}}
    public New_NpcCreationPrefixResult? LastPrefix {get{lock(gate)return lastPrefix;}}
    public New_NpcPrefixDisposalObservation DisposalObservation {get{lock(gate)return disposal;}}
    public Recovered_NpcColdPoolState ReadCurrentPoolState(){lock(gate){Live();return pool!.ReadCurrentState();}}
    public New_NpcBlockAccounting ReadActualBlockAccounting(){lock(gate){Live();return pool!.ReadActualBlockAccounting();}}
    public Recovered_RegistryHeader ReadCurrentRegistryHeader(){lock(gate){Live();return registry.ReadCurrentHeader();}}
    public Recovered_IdentityNodeAccounting ReadRegistryAccounting(){lock(gate)return registry.ReadAccounting();}
    public Recovered_IdentityRegistry.Entry? New_InspectExactMapping(uint identity)
    {lock(gate){Live();return registry.Recovered_LowerBoundAt4d65dc(identity) is Recovered_IdentityRegistry.Entry e&&e.CurrentPair.Key==identity?e:null;}}
    /// <summary>Read-only diagnostic storage observation, independent of membership.
    /// The root remains borrowed and unfinished; its lifetime is exclusively owned here.</summary>
    public New_OwnedNpcStorageObservation New_InspectUnfinishedStorage(int rawIndex)
    {lock(gate){Live();return pool!.Recovered_InspectRawStorageIndex(rawIndex);}}
    public bool New_IsCurrentReservation(Recovered_LocalActorIndexHandle handle)
    {lock(gate){Live();return pool!.New_IsCurrentLocalHandle(handle);}}
    private uint AdvanceHeldCounterAt4b3b5e()
    {
        uint before=counter!.Value;
        counter=unchecked(before+1u); //4b3b7d: first real store to this held field.
        uint first=counter.Value;uint? second=null;
        if((unchecked(counter.Value+1u)&0x7ffu)==0u){counter=unchecked(counter.Value+1u);second=counter;}//4b3bb3
        lastCounterStep=new(before,first,second,counter.Value);return counter.Value;
    }
    /// <summary>One standalone controlled prefix, not a resumed/completed creation.
    /// Previous pending roots stay reserved. No automatic cleanup, refund or template callback.
    /// Borrowers must not dispose/mutate returned roots concurrently with this owner.</summary>
    public New_NpcCreationPrefixResult Recovered_RunPrefixAt4ca9f6(Recovered_NpcCreationArguments arguments)
    {
        lock(gate)
        {
            Live();lastPrefix=new(New_NpcCreationPrefixStatus.EnteringPoolReservation,0x4caa2c,arguments,null,null,null,null,null);
            var reservation=pool!.Recovered_ReserveLocalIndexAt4d5f80();
            if(reservation.Status==New_NpcColdReservationStatus.Full)
                return Set(lastPrefix.Value with{Status=New_NpcCreationPrefixStatus.PendingFullDiagnostic,BoundaryPc=0x4caa49,Reservation=reservation});
            if(reservation.Status!=New_NpcColdReservationStatus.ReservedLocalIndex)
                return Set(lastPrefix.Value with{Status=New_NpcCreationPrefixStatus.NewPoolReservationStopped,Reservation=reservation,NewFailure="NEW pool reservation/materialization stopped inside4d5220"});
            var root=reservation.BorrowedActualRoot??throw new InvalidOperationException("Owned reservation lacks actual root");
            Set(lastPrefix.Value with{Status=New_NpcCreationPrefixStatus.EnteringIndexSetup,BoundaryPc=0x4caaa6,Reservation=reservation,BorrowedUnfinishedRoot=root});
            root.Recovered_SetupIndexAt5ae3ee(reservation.LocalHandle.RawIndex);
            Set(lastPrefix.Value with{Status=New_NpcCreationPrefixStatus.EnteringCounterStep,BoundaryPc=0x4caab2});
            uint identity=AdvanceHeldCounterAt4b3b5e();
            Set(lastPrefix.Value with{Status=New_NpcCreationPrefixStatus.EnteringIdentityStore,BoundaryPc=0x4caac2,CounterStep=lastCounterStep});
            root.Recovered_StoreIdentityAt4d4878(identity);
            // Original4b9eca reads back from this actual root; do not map a shadow key.
            uint key=root.CurrentIdentityAt08;
            Set(lastPrefix.Value with{Status=New_NpcCreationPrefixStatus.EnteringRegistryMapping,BoundaryPc=0x4caaeb});
            var mapped=registry.New_MapObservedIdentityToIndex(key,reservation.LocalHandle.RawIndex);
            if(mapped.Entry is null)return Set(lastPrefix.Value with{Status=New_NpcCreationPrefixStatus.NewRegistryMappingStopped,NewFailure=mapped.NewFailure});
            return Set(lastPrefix.Value with{Status=New_NpcCreationPrefixStatus.PendingTemplate,BoundaryPc=0x4cab1a,MappingEntry=mapped.Entry});
        }
    }
    private New_NpcCreationPrefixResult Set(New_NpcCreationPrefixResult result){lastPrefix=result;return result;}
    /// <summary>NEW whole-context lifetime cleanup: release actual registry backing,
    /// then actual pool-owned roots. Retains counter/history; no per-actor4ca324 claim.
    /// Dependency exceptions propagate with the last completed disposal phase visible.
    /// Normal duplicate disposal rejects; no generic failed-disposal retry guarantee.</summary>
    public void Dispose()
    {
        lock(gate)
        {
            Live();int before=registry.ReadAccounting().LiveNodes;
            registry.Dispose();disposal=new(New_NpcPrefixDisposalPhase.RegistryReleased,before,registry.ReadAccounting().LiveNodes,null);
            var cleanup=pool!.New_DisposeOwnedRoots();
            disposal=new(New_NpcPrefixDisposalPhase.PoolReleased,before,registry.ReadAccounting().LiveNodes,cleanup);
        }
    }
}
