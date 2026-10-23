using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.MobileMetric;

// NEW finite binary64 mobile X/Z, never a native GS position or offset.
public readonly record struct MetricPoint(double X, double Z)
{
    public bool IsValid => double.IsFinite(X) && double.IsFinite(Z) && Math.Abs(X) <= 100000 && Math.Abs(Z) <= 100000;
    public Vec3 ToWire() => IsValid ? new((float)X, 0, (float)Z) : throw new InvalidOperationException("invalid_metric_position");
    public static double Distance(MetricPoint a, MetricPoint b) => Math.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z));
}

public sealed class MetricRoute
{
    private readonly MetricPoint[] _points;
    public MetricPoint Origin { get; }
    public MetricPoint Destination => _points[^1];
    public IReadOnlyList<MetricPoint> Waypoints { get; }
    public double Length { get; }
    internal MetricNavigation Navigation { get; }
    internal MetricRoute(MetricNavigation navigation, MetricPoint origin, MetricPoint[] points, double length)
    { Navigation=navigation; Origin=origin; _points=(MetricPoint[])points.Clone(); Waypoints=Array.AsReadOnly(_points); Length=length; }
}

// Runtime validates the real Unity polygon provider format and scene, not one export hash.
// Source-file hashes/commits belong to test provenance, never resource admission.
public sealed class MetricNavigation
{
    public const int MaximumWaypoints=256;
    public const string SceneIdentity="Assets/AssetUse/Scene/10025_quanzhou.unity";
    public const double MaximumPathLength=256, TargetQuantizationBound=.006;
    private readonly NavigationMesh _mesh;
    public MobileMapDefinition Map { get; }
    private MetricNavigation(NavigationMesh mesh, MobileMapDefinition map) { _mesh=mesh; Map=map; }
    public static MetricNavigation Load(string path, MobileMapDefinition? map=null)
    {
        if(new FileInfo(path).Length>64*1024*1024)throw new InvalidDataException("navigation_payload_too_large");
        return LoadSnapshot(File.ReadAllBytes(path),path.EndsWith(".gz",StringComparison.OrdinalIgnoreCase),map);
    }
    /// <summary>Consumes a caller-pinned byte snapshot; never reopens a path. Same decoder and structural budgets as Load.</summary>
    public static MetricNavigation LoadSnapshot(ReadOnlyMemory<byte> payload,bool compressed,MobileMapDefinition? map=null)
    {
        if(payload.Length is <1 or >64*1024*1024)throw new InvalidDataException("navigation_payload_too_large");
        map ??= MobileMapDefinition.Default;
        // Copy only after the compressed-input bound. DecodePayload retains the64MiB expansion cap.
        using var doc=JsonDocument.Parse(NavigationMesh.DecodePayload(payload.ToArray(),compressed));
        var nav=doc.RootElement.GetProperty("navigation"); var src=nav.GetProperty("source");
        if(doc.RootElement.GetProperty("schemaVersion").GetInt32()!=1 || nav.GetProperty("kind").GetString()!="unity-native-navmesh-v16" ||
           src.GetProperty("scene").GetString()!=map.SceneIdentity) throw new InvalidDataException("metric_navigation_schema_or_scene");
        // Validates finite bounded vertices, indices, nonempty convex polygons, valid
        // portals and resource/query budgets. Polygon count is not an identity pin.
        var mesh=NavigationMesh.FromJson(nav);
        if(!mesh.IsNative) throw new InvalidDataException("metric_navigation_domain");
        return new(mesh,map);
    }
    public bool ContainsDisk(MetricPoint point,double radius)=>point.IsValid&&_mesh.ContainsDisk((float)point.X,(float)point.Z,radius);
    public bool Contains(MetricPoint point) => point.IsValid && _mesh.Contains((float)point.X,(float)point.Z);
    public bool ContainsSegment(MetricPoint from,MetricPoint to) => from.IsValid && to.IsValid && _mesh.ContainsSegment(from.ToWire(),to.ToWire());
    // NEW bounded admission of the original47 remaining-points list. The caller
    // supplies a fresh index0 path; we preserve every index, including zero segments.
    public bool TryAcceptPath(MetricPoint from,MetricPoint target,IReadOnlyList<MetricPoint> supplied,out MetricRoute? route,out string code)
    {
        route=null; code="metric_supplied_path_shape";
        if(supplied is null || supplied.Count is <1 or >MaximumWaypoints || !from.IsValid || !target.IsValid) return false;
        var points=supplied.ToArray();
        if(points.Length is <1 or >MaximumWaypoints || points[^1]!=target) return false;
        if(!Contains(from)) {code="metric_not_walkable";return false;}
        double length=0;var previous=from;
        foreach(var point in points)
        {
            if(!point.IsValid || !ContainsSegment(previous,point)) {code="metric_path_segment_invalid";return false;}
            length+=MetricPoint.Distance(previous,point);
            if(!double.IsFinite(length)||length>MaximumPathLength) {code="metric_path_budget";return false;}
            previous=point;
        }
        route=new(this,from,points,length);code="";return true;
    }
    public bool TryPlan(MetricPoint from,MetricPoint requestedTarget,out MetricRoute? route,out string code)
    {
        route=null; code="invalid_metric_target";
        if(!from.IsValid || !requestedTarget.IsValid) return false;
        Vec3 targetWire=requestedTarget.ToWire(); MetricPoint target=new(targetWire.X,targetWire.Z);
        if(!Contains(from) || !Contains(target)) { code="metric_not_walkable"; return false; }
        var raw=_mesh.FindPath(from.ToWire(),targetWire);
        if(raw is null || raw.Count==0 || raw.Count>MaximumWaypoints) { code="metric_path_unavailable"; return false; }
        var points=new List<MetricPoint>(); var previous=from; double length=0;
        foreach(var p in raw)
        {
            var next=new MetricPoint(p.X,p.Z);
            if(!p.IsFinite || p.Y!=0 || !ContainsSegment(previous,next)) { code="metric_path_segment_invalid"; return false; }
            if(next==previous) continue;
            length+=MetricPoint.Distance(previous,next);
            if(length>MaximumPathLength) { code="metric_path_budget"; return false; }
            points.Add(next); previous=next;
        }
        if(previous!=target) { code="metric_path_wrong_endpoint"; return false; }
        if(points.Count==0) points.Add(target);
        route=new(this,from,points.ToArray(),length); code=""; return true;
    }
}
