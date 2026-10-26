using Jianxia2.Client.Business;
using Jianxia2.Shared;
namespace Jianxia2.Client.World;

public partial class MapLoader
{
    // NEW one-click-attack approach. The exact loaded map navigation remains
    // the planning source; no endpoint is accepted without a complete path.
    internal bool TryCombatTestAttackDestination(Vec3 from, Vec3 target, out Vec3 destination,double? reach=null)
    {
        destination = default;
        return MapId == 10008 && _navigation is not null &&
            CombatTestAttackPlanner.TryChoose(_navigation, from, target, out destination,reach);
    }
}
