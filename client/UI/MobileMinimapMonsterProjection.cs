using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.Client.UI;

public sealed record MobileMinimapMonsterMarker(object CreationIdentity, object DeathIdentity,
    ObjGuid Guid, double X, double Y, string Name);

// Original MiniMapForm uses icon_guaiwu for ordinary living monsters without
// a special icon. This NEW finite adapter only observes admitted map8/1183
// projections; it does not classify arbitrary source NPCs, players or camps.
public static class MobileMinimapMonsterProjection
{
    public const int MaximumMarkers=128;
    public static IReadOnlyList<MobileMinimapMonsterMarker> Project(MobileBootstrapSnapshot snapshot,
        MobileMapPresentation expectedMap, New_OrdinaryRenderScope? scope, MobileMinimapProjection view)
    {
        if(!snapshot.Entered||!ReferenceEquals(snapshot.Map,expectedMap)||expectedMap.InstanceGuid.MapId!=8||
            snapshot.Hero is not{} hero||hero.IsDead||snapshot.CurrentHp is not >0||
            hero.Guid!=expectedMap.HeroGuid||hero.InstanceGuid!=expectedMap.InstanceGuid||!snapshot.ContainsCreation(hero.Guid,hero)||
            scope is null||scope.AdmissionPolicy!=OrdinaryAdmissionPolicy.CanonicalCreatureV1||!scope.Active||
            scope.Hero!=hero.Guid||scope.Instance!=expectedMap.InstanceGuid||view.Map!=MobileMinimapMap.Resolve(8))return [];
        var entries=scope.Entries.Take(MaximumMarkers+1).ToArray();
        if(entries.Length>MaximumMarkers)return []; // No unbounded or partial roster rendering.
        var result=new List<MobileMinimapMonsterMarker>();
        try
        {
            foreach(var entry in entries)
            {
                if(!scope.Current(entry)||entry.Guid.TypeId!=10||entry.Guid.ServerId!=0)continue;
                var value=scope.Project(entry);
                if(value.Asset!=OrdinaryAssetContract.Creature1183||value.Dead||
                    !TryProject(view,value.Position.X,value.Position.Z,out double x,out double y))continue;
                result.Add(new(entry.CreationIdentity,entry.DeathIdentity,entry.Guid,x,y,value.Name));
            }
        }
        catch(Exception error) when(error is InvalidOperationException or InvalidDataException)
        { return []; } // Retired/invalid observations never retain the previous frame's markers.
        return result.AsReadOnly();
    }

    public static bool TryProject(MobileMinimapProjection view,double x,double z,out double markerX,out double markerY)
    {
        markerX=markerY=0;var map=view.Map;
        if(map!=MobileMinimapMap.Resolve(8)||!double.IsFinite(x)||!double.IsFinite(z)||
            x<map.MinX||x>map.MaxX||z<map.MinZ||z>map.MaxZ||!double.IsFinite(view.CropX)||!double.IsFinite(view.CropY)||
            view.CropX<0||view.CropX>map.Width-MobileMinimapProjection.ViewWidth||
            view.CropY<0||view.CropY>map.Height-MobileMinimapProjection.ViewHeight)return false;
        double px=(x-map.MinX)/(map.MaxX-map.MinX)*map.Width-view.CropX;
        double py=(1-(z-map.MinZ)/(map.MaxZ-map.MinZ))*map.Height-view.CropY;
        if(px<0||px>MobileMinimapProjection.ViewWidth||py<0||py>MobileMinimapProjection.ViewHeight)return false;
        markerX=px;markerY=py;return true;
    }
}
