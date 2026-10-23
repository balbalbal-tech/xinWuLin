using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

/// <summary>
/// Unpublished, budgeted native-root lease. This is deliberately not an ordinary map entry,
/// recipient roster, or a claim that a fixed NPC was sent to a client. The integration caller
/// must reserve a real runtime UID in its common allocator before calling this factory.
/// </summary>
internal sealed class SourceFixedRootLease : IDisposable
{
    private readonly NewSourceStationaryNpcRuntime root;
    internal SourceFixedAdmission Admission { get; }
    internal int? SourceHp=>Admission.Plan.Template.SourceHp;
    internal int? SourceLevel=>Admission.Plan.Template.SourceLevel;
    internal int? SourceKind=>Admission.Plan.Template.SourceKind;
    internal string InitializationAuthority=>Admission.Policy.SelectedProfile;
    // This is engine-state readback, explicitly NOT source HP/level/kind evidence.
    internal SourceStationaryRootInspection InspectEngine()=>root.Inspect();
    internal Jianxia2.Server.GS.MobileRegionSampling.SourceSubjectState ReadSamplingState()=>root.ReadSamplingState();
    internal FiniteHeartbeatResult Continue(AcceptedCoreFrame frame)=>root.Continue(frame);
    private SourceFixedRootLease(SourceFixedAdmission admission,NewSourceStationaryNpcRuntime runtime)
    {Admission=admission;root=runtime;}
    internal static SourceFixedRootLease Create(SourceFixedAdmission admission,uint reservedRuntimeUid,
        object privateShimOwner,NewMobileRuntimeRegistry registry,Func<NewSourceDisplayPoint,bool> currentNavigationContains)
        =>CreateCore(admission,reservedRuntimeUid,privateShimOwner,registry,currentNavigationContains,null);
    internal static SourceFixedRootLease CreateShared(SourceFixedAdmission admission,uint reservedRuntimeUid,
        NewSourceStationaryRegionOwner owner,NewMobileRuntimeRegistry registry,Func<NewSourceDisplayPoint,bool> currentNavigationContains)
        =>CreateCore(admission,reservedRuntimeUid,owner,registry,currentNavigationContains,owner);
    private static SourceFixedRootLease CreateCore(SourceFixedAdmission admission,uint reservedRuntimeUid,
        object privateShimOwner,NewMobileRuntimeRegistry registry,Func<NewSourceDisplayPoint,bool> currentNavigationContains,NewSourceStationaryRegionOwner? shared)
    {
        ArgumentNullException.ThrowIfNull(admission);ArgumentNullException.ThrowIfNull(privateShimOwner);
        ArgumentNullException.ThrowIfNull(registry);ArgumentNullException.ThrowIfNull(currentNavigationContains);
        if(reservedRuntimeUid==0||!currentNavigationContains(admission.Display))throw new InvalidDataException("fixed_root_current_admission");
        var t=admission.Plan.Template;var p=admission.Policy;
        p.RequireResolvedFor(t);
        if(shared is not null&&(t.SourceKind is null or 4||p.InternalKind!=0))throw new NotSupportedException("fixed_shared_requires_known_non_kind4_source_and_stationary_engine0");
        // Reuse the proven kind0 idle engine initialization domain, not the dynamic
        // SourceWorldAttempt path. The selected policy supplies effective scalar values;
        // Only the opt-in source-scalar policy binds HP/level; kind/action/recovery remain NEW.
        var engineSeed=p.UsesSourceDefaults?SourceStationaryNativeSeed.FromFixedSourceDefaults(admission):
            new SourceStationaryNativeSeed(t.LookupHash,p.InternalLevel,p.InternalHp,p.InternalKind,p.InternalHpRecoveryGate);
        var runtime=shared is null?NewSourceStationaryNpcRuntime.Create(reservedRuntimeUid,engineSeed,privateShimOwner,
            admission.Plan.Native.X,admission.Plan.Native.Y,0,registry):
            NewSourceStationaryNpcRuntime.CreateShared(reservedRuntimeUid,engineSeed,shared,admission.Plan.Native.X,admission.Plan.Native.Y,0,registry);
        try
        {
            var state=runtime.Inspect();
            // NativeX/Y on the inspection are constructor caches, not root readback.
            // PrivateShimLocation comes from the held authority's current root. Its
            // offsets are 10-bit fixed-point native units; widen is unnecessary here
            // because checked int32 addition must reject any unrepresentable result.
            var location=state.PrivateShimLocation;
            int actualX=checked(location.BaseX+(location.OffsetX>>10));
            int actualY=checked(location.BaseY+(location.OffsetY>>10));
            if(!state.PoolResolvesSame||!state.SameFifo||!state.AttributeOwnerIsSelf||state.RuntimeUid!=reservedRuntimeUid||
                !ReferenceEquals(state.PrivateShimOwner,privateShimOwner)||state.SourceTemplateLookupHash!=t.LookupHash||
                state.NativeTemplateInitialLevel!=p.InternalLevel||state.Hp!=p.InternalHp||state.MaxHp!=p.InternalHp||state.BaseHp!=p.InternalHp||
                state.Kind!=p.InternalKind||state.HpRecoveryGate!=p.InternalHpRecoveryGate||actualX!=admission.Plan.Native.X||actualY!=admission.Plan.Native.Y||location.Direction!=0)
                throw new InvalidOperationException("fixed_root_engine_readback");
            return new(admission,runtime);
        }
        catch{runtime.Dispose();throw;}
    }
    public void Dispose()=>root.Dispose();
}
