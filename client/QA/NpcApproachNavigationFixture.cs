using Jianxia2.Shared;
using Jianxia2.Client.World;
// Explicit boundary-test data binding. This never marks a view ready, moves an
// actor, bypasses a production condition, or substitutes an actual Host result.
namespace Jianxia2.Client.Business
{
    internal partial class AdventureView
    {
        internal MapLoader BindNpcApproachNavigationForQa(NavigationMesh navigation,int mapId)
        {if(_map is not null)throw new InvalidOperationException("fixture_already_bound");_map=new();AddChild(_map);_map.BindNpcApproachNavigationForQa(navigation,mapId);return _map;}
        internal void ReleaseNpcApproachNavigationForQa(MapLoader map)
        {if(!ReferenceEquals(_map,map))throw new InvalidOperationException("fixture_not_owned");_map=null;RemoveChild(map);map.Free();}
    }
}
namespace Jianxia2.Client.World
{
    public partial class MapLoader
    {
        internal void BindNpcApproachNavigationForQa(NavigationMesh navigation,int mapId)
        {if(_navigation is not null)throw new InvalidOperationException("fixture_already_bound");_navigation=navigation;MapId=mapId;}
    }
}
