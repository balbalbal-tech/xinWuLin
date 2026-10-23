using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

internal sealed partial class New_CanonicalCreatureState
{
    private readonly SourceFixedRootLease? sourceFixedRuntime;
    private readonly SourceFixedSharedRegionSession? sourceFixedSession;
    internal void RequireFixedSharedMembership(SourceFixedSharedRegionSession session,New_MobileWorldRegionOwner world,string epoch)
    {
        if(!ReferenceEquals(sourceFixedSession,session)||sourceFixedRuntime is null||!Live)throw new InvalidOperationException("fixed_shared_canonical_identity");
        session.RequireMembership(Guid.Uid,sourceFixedRuntime,world,epoch);
    }
    private void RetireFixedRuntime()
    {
        if(sourceFixedSession is not null)sourceFixedSession.Retire(Guid.Uid,sourceFixedRuntime!);
        else sourceFixedRuntime!.Dispose();
    }
    internal SourceFixedAdmission? SourceFixed {get;}
    internal SourceStationaryRootInspection InspectFixedRuntime()=>sourceFixedRuntime?.InspectEngine()
        ??throw new InvalidOperationException("fixed_root_required");
    internal static New_CanonicalCreatureState CreateFixed(SourceFixedAdmission admission,uint uid,InstGuid instance,
        object regionOwner,TimeProvider time,NewMobileRuntimeRegistry registry,New_MobileWorldRegionOwner world,SourceFixedSharedRegionSession? session=null)
        =>new(admission,uid,instance,regionOwner,time,registry,world,session);
    private New_CanonicalCreatureState(SourceFixedAdmission admission,uint uid,InstGuid instance,object regionOwner,
        TimeProvider time,NewMobileRuntimeRegistry registry,New_MobileWorldRegionOwner world,SourceFixedSharedRegionSession? session)
    {
        ArgumentNullException.ThrowIfNull(admission);ArgumentNullException.ThrowIfNull(regionOwner);
        ArgumentNullException.ThrowIfNull(time);ArgumentNullException.ThrowIfNull(registry);ArgumentNullException.ThrowIfNull(world);
        var t=admission.Plan.Template;var visual=t.PresentationDescriptor;
        if(visual is null||uid==0||world.IsRetired||world.Descriptor.MapId!=t.Map.SourceGsMapId||
            world.Map.MobileMapId!=instance.MapId||admission.MobileMapId!=instance.MapId||visual.MobileMapId!=instance.MapId||
            world.LocateNativePoint(admission.Plan.Native.X,admission.Plan.Native.Y) is null||
            !world.Navigation.Contains(new(admission.Display.X,admission.Display.Z)))
            throw new InvalidDataException("fixed_canonical_world_admission");
        SourceFixed=admission;SourceGeneration=Interlocked.Increment(ref sourceGeneration);
        if(SourceGeneration<1)throw new OverflowException("fixed_root_generation");
        this.instance=instance;this.regionOwner=regionOwner;this.time=time;created=time.GetTimestamp();
        nativeX=admission.Plan.Native.X;nativeY=admission.Plan.Native.Y;nativeDirection=0;
        // Wire-compatible internal slots only; source nullable facts stay on SourceFixed.Template.
        // No generic create82 is permitted until the independent FixedOrigin path is negotiated.
        configuration=new(admission.Policy.SelectedProfile,t.IdentitySha256,t.VisualCatalogSha256,uid,
            visual.PrototypeId,visual.ModelId,admission.Plan.DisplayName,admission.Display.X,0,admission.Display.Z,
            0,0,admission.Policy.InternalLevel,0,0,0,0,0,0,0,0,0);
        movement=new(0,0,0,0,0);runtime=null!;
        sourceFixedSession=session;
        sourceFixedRuntime=session is null?SourceFixedRootLease.Create(admission,uid,regionOwner,registry,
            point=>!world.IsRetired&&world.Navigation.Contains(new(point.X,point.Z))):
            session.Register(admission,uid,point=>!world.IsRetired&&world.Navigation.Contains(new(point.X,point.Z)),Dispose);
        // No additional fallible work follows lease acquisition; this owner now owns cleanup.
    }
    private Snapshot CaptureFixed()
    {
        return new(creation,regionOwner,Guid,instance,revision,live,created,configuration,opaque,flags,movement,
            ReadResources(),potentials,relationships,new(0,0,1),false,false,
            new(configuration.X,0,configuration.Z),BuildMove(null));
    }
}
