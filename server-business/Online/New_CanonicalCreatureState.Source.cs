using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

internal sealed partial class New_CanonicalCreatureState
{
    private readonly NewSourceStationaryNpcRuntime? sourceRuntime;
    internal SourceWorldAttempt? SourceAttempt {get;}
    internal bool SourceDisplayOnly => sourceRuntime is not null || sourceFixedRuntime is not null;
    internal long SourceGeneration {get;}
    private static long sourceGeneration;
    internal SourceStationaryRootInspection InspectSourceRuntime()=>sourceRuntime?.Inspect()??throw new InvalidOperationException("source_root_required");
    internal static New_CanonicalCreatureState CreateSource(SourceWorldAttempt attempt,uint uid,InstGuid instance,
        object regionOwner,TimeProvider time,NewMobileRuntimeRegistry registry,New_MobileWorldRegionOwner world)
        =>new(attempt,uid,instance,regionOwner,time,registry,world);
    private New_CanonicalCreatureState(SourceWorldAttempt attempt,uint uid,InstGuid instance,object regionOwner,
        TimeProvider time,NewMobileRuntimeRegistry registry,New_MobileWorldRegionOwner world)
    {
        ArgumentNullException.ThrowIfNull(attempt);ArgumentNullException.ThrowIfNull(regionOwner);ArgumentNullException.ThrowIfNull(time);
        var t=attempt.Sort.Template;var v=t.PresentationDescriptor;
        if(!t.Capabilities.StationaryDisplayPlan||v is null||world.IsRetired||world.Descriptor.MapId!=t.Map.SourceGsMapId||
            world.Map.MobileMapId!=instance.MapId||v.MobileMapId!=instance.MapId||uid==0||
            attempt.Display.Status!=SourceNewDisplayAdmissionStatus.WithinNewNavigation||attempt.Display.Projection.Display is not {} point||
            attempt.OriginalSelectionStatus!=SourceOriginalSelectionStatus.NotReplayed||attempt.OriginalSelectedPoint is not null)
            throw new InvalidDataException("source_root_contract");
        SourceAttempt=attempt;SourceGeneration=Interlocked.Increment(ref sourceGeneration);
        if(SourceGeneration<1)throw new OverflowException("source_root_generation");
        this.instance=instance;this.regionOwner=regionOwner;this.time=time;created=time.GetTimestamp();
        nativeX=attempt.Candidate.Native.X;nativeY=attempt.Candidate.Native.Y;nativeDirection=0;
        // Every non-source display field below is an explicit NEW neutral, idle-only default.
        configuration=new("NEW-source-display-template-v1",t.SourceIdentitySha256,t.VisualCatalogIdentitySha256,
            uid,v.PrototypeId,v.ModelId,attempt.Sort.DisplayName,point.X,0,point.Z,0,0,t.NativeTemplateInitialLevel,
            0,0,0,0,0,0,0,0,0);
        movement=new(0,0,0,0,0);runtime=null!;
        sourceRuntime=NewSourceStationaryNpcRuntime.Create(uid,new SourceStationaryNativeSeed(t.SourceTemplateLookupHash,
            t.NativeTemplateInitialLevel,t.InitialHp,t.SourceKind,t.HpRecoveryGate),regionOwner,nativeX,nativeY,0,registry);
        try
        {
            var actual=sourceRuntime.Inspect();
            if(!actual.PoolResolvesSame||!actual.SameFifo||!actual.AttributeOwnerIsSelf||actual.SourceTemplateLookupHash!=t.SourceTemplateLookupHash||
                actual.NativeTemplateInitialLevel!=t.NativeTemplateInitialLevel||actual.BaseHp!=t.InitialHp||actual.Hp!=t.InitialHp||actual.MaxHp!=t.InitialHp||
                actual.HpRecoveryGate!=t.HpRecoveryGate||actual.Kind!=t.SourceKind||checked(actual.PrivateShimLocation.BaseX+(actual.PrivateShimLocation.OffsetX>>10))!=nativeX||checked(actual.PrivateShimLocation.BaseY+(actual.PrivateShimLocation.OffsetY>>10))!=nativeY)
                throw new InvalidOperationException("source_root_readback");
        }
        catch{sourceRuntime.Dispose();throw;}
    }
    private Snapshot CaptureSource()
    {
        var resources=ReadResources();
        return new(creation,regionOwner,Guid,instance,revision,live,created,configuration,opaque,flags,movement,resources,
            potentials,relationships,new(0,0,1),false,false,new(configuration.X,0,configuration.Z),BuildMove(null));
    }
}
