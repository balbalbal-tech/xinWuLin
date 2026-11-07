using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;
public partial class MapLoader
{
    // Match the configured Host contact query, including native float conversion
    // and the separate road mode's full-precision doubles. This grants no travel.
    public bool HasConfiguredPortalContactSegment(double fromX,double fromZ,double toX,double toZ)
    {
        if(!NewConfiguredWorldContract.Finite(fromX)||!NewConfiguredWorldContract.Finite(fromZ)||
           !NewConfiguredWorldContract.Finite(toX)||!NewConfiguredWorldContract.Finite(toZ))return false;
        if(_experimentalRoad is{} road)return road.Contains(fromX,fromZ)&&road.Contains(toX,toZ)&&road.ContainsSegment(fromX,fromZ,toX,toZ);
        return _navigation is{IsNative:true} nav&&nav.Contains((float)fromX,(float)fromZ)&&nav.Contains((float)toX,(float)toZ)&&
            nav.ContainsSegment(new((float)fromX,0,(float)fromZ),new((float)toX,0,(float)toZ));
    }
}
