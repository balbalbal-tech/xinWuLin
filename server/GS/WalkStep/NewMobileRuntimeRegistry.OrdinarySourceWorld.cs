using Jianxia2.MobileWorldRegions;
namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewMobileRuntimeRegistry
{
    internal void ValidateOrdinarySourceWorld(New_MobileWorldRegionOwner world)
    {
        lock(gate)
        {
            ObjectDisposedException.ThrowIf(disposed,this);
            if(!IsMetric||world.IsRetired||!ReferenceEquals(navigation,world.Navigation)||!ReferenceEquals(navigation!.Map,world.Map))
                throw new InvalidOperationException("ordinary_exact_registry_world_required");
        }
    }
}
