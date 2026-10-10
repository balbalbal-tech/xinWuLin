using Jianxia2.Shared;
namespace Jianxia2.Client.World;

public partial class MapLoader
{
    internal bool TryNpcApproachDestination(Vec3 from,Vec3 npc,out Vec3 destination)
    {
        destination=default;
        return _navigation is not null && SourceNpcApproachPlanner.TryChoose(_navigation,from,npc,out destination);
    }
}
