using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    internal IReadOnlyList<OrdinaryProjectedInspection> MobileOrdinaryProjectedInspections
    {
        get
        {
            lock(_gate)
            {
                if(!MobileBoundedPortalLifetimeEnabled||_mobileOrdinaryMaps is null)
                    throw new NotSupportedException("ordinary_projected_bounded_deployment_required");
                return new uint[]{25,8}.SelectMany(id=>_mobileOrdinaryMaps.ForMap(id))
                    .Select(entry=>entry.Creature.InspectProjectedState()).ToArray();
            }
        }
    }
}
