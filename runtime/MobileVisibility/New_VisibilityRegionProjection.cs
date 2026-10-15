using System.Text.Json;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.RegionTopology;
namespace Jianxia2.MobileVisibility;

// NEW visibility-only classification. Neither native position nor movement authority.
public readonly record struct VisibilityRegionCoordinate(uint MobileMapId,int SourceGsMapId,int X,int Y,int RegionIndex);
public readonly record struct VisibilityNavigationBounds(double MinX,double MinZ,double MaxX,double MaxZ);
public sealed class New_VisibilityRegionProjection
{
    public const string Policy="new-nav-bounds-to-gs-region-visibility-v1";
    public MobileMapDefinition Map {get;}
    public Recovered_RegionRect Rect {get;}
    public VisibilityNavigationBounds Bounds {get;}
    public bool FlipZ {get;}
    private New_VisibilityRegionProjection(MobileMapDefinition map,Recovered_RegionRect rect,VisibilityNavigationBounds bounds,bool flipZ)
    {Map=map;Rect=rect;Bounds=bounds;FlipZ=flipZ;}
    // Rect is mandatory: caller may supply an explicitly approved NEW target or
    // DescribeMap(...).Rect from actual source inputs. No inferred default map rectangle.
    public static New_VisibilityRegionProjection Load(MobileMapDefinition map,Recovered_RegionRect rect,string navigationPath,bool flipZ)
    {
        ArgumentNullException.ThrowIfNull(map);
        if(rect.Left<1||rect.Top<1||rect.Right>65534||rect.Bottom>65534||rect.Right<rect.Left||rect.Bottom<rect.Top||
            rect.Width>short.MaxValue||rect.Height>short.MaxValue||(long)rect.Width*rect.Height>Recovered_MapInputs.MaxRegions)
            throw new ArgumentOutOfRangeException(nameof(rect));
        using var doc=JsonDocument.Parse(NavigationMesh.ReadPayload(navigationPath));
        var nav=doc.RootElement.GetProperty("navigation");
        if(doc.RootElement.GetProperty("schemaVersion").GetInt32()!=1||nav.GetProperty("kind").GetString()!="unity-native-navmesh-v16"||
            nav.GetProperty("source").GetProperty("scene").GetString()!=map.SceneIdentity)
            throw new InvalidDataException("visibility_navigation_identity");
        _=NavigationMesh.FromJson(nav); // reuse actual finite vertex/polygon/index validation
        var vertices=nav.GetProperty("vertices");
        double minX=double.PositiveInfinity,minZ=minX,maxX=double.NegativeInfinity,maxZ=maxX;
        for(int i=0;i<vertices.GetArrayLength();i+=2)
        {
            // Same binary32 coordinates used by NavigationMesh; ignore supplied bounds metadata.
            double x=vertices[i].GetSingle(),z=vertices[i+1].GetSingle();
            minX=Math.Min(minX,x);maxX=Math.Max(maxX,x);minZ=Math.Min(minZ,z);maxZ=Math.Max(maxZ,z);
        }
        if(!(maxX>minX&&maxZ>minZ))throw new InvalidDataException("visibility_navigation_degenerate_bounds");
        return new(map,rect,new(minX,minZ,maxX,maxZ),flipZ);
    }
    public bool TryProject(MetricPoint point,out VisibilityRegionCoordinate coordinate)
    {
        coordinate=default;
        if(!point.IsValid||point.X<Bounds.MinX||point.X>Bounds.MaxX||point.Z<Bounds.MinZ||point.Z>Bounds.MaxZ)return false;
        double u=(point.X-Bounds.MinX)/(Bounds.MaxX-Bounds.MinX);
        double v=FlipZ?(Bounds.MaxZ-point.Z)/(Bounds.MaxZ-Bounds.MinZ):(point.Z-Bounds.MinZ)/(Bounds.MaxZ-Bounds.MinZ);
        int x=checked(Rect.Left*512+(int)Math.Floor(u*(checked(Rect.Width*512)-1)));
        int y=checked(Rect.Top*1024+(int)Math.Floor(v*(checked(Rect.Height*1024)-1)));
        var source=Recovered_RegionGrid.LocateGsPoint(Rect,x,y);
        if(source.Status!=Recovered_GsGridLocationStatus.InRange)throw new InvalidOperationException("visibility_projection_outside_qualified_grid");
        coordinate=new(Map.MobileMapId,Map.SourceGsMapId,x,y,source.RegionArrayIndex!.Value);return true;
    }
    // Callers own every slot identity; no empty/terrain/list objects are fabricated here.
    public Recovered_RectangularRegionTopology BindTopology(object world,IReadOnlyList<object> regionSlots)=>new(world,Rect,regionSlots);
}
