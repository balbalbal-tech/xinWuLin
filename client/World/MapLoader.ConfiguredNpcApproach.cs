using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;

public partial class MapLoader
{
    // Use this mounted map's private native owner; never a caller-supplied or source-road mesh.
    internal bool TryConfiguredNpcApproach(NewConfiguredWorldPosition position,NewConfiguredEntityState target,out NewConfiguredNpcApproachPlan? plan)
    {
        plan=null;
        return !UsesExperimentalPointRoad&&NewConfiguredNpcApproachPlan.TryCreate(_navigation,position,target,out plan);
    }
}
