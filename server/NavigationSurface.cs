using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Server;

/// <summary>Authoritative shared navigation, preferring the source-native sidecar.
/// Legacy road-triangle fixtures remain supported; malformed native data never falls back.</summary>
internal sealed class NavigationSurface
{
    private readonly NavigationMesh _mesh;
    public Vec3? ValidatedSpawn { get; }
    private NavigationSurface(NavigationMesh mesh,Vec3? spawn){_mesh=mesh;ValidatedSpawn=spawn;}
    public static NavigationSurface Load(string path)
    {
        string sidecar=Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path))!,"navigation.json.gz");
        bool native=File.Exists(sidecar);string selected=native?sidecar:path;
        if(new FileInfo(selected).Length>64*1024*1024)throw new InvalidDataException("navigation_payload_too_large");
        using var doc=JsonDocument.Parse(NavigationMesh.ReadPayload(selected));var nav=doc.RootElement.GetProperty("navigation");
        // Published source maps must never silently become road-collider maps.
        // Explicit/synthetic triangle fixtures have no sourceCommit provenance.
        if(!native&&doc.RootElement.TryGetProperty("sourceCommit",out _))throw new InvalidDataException("native_navigation_sidecar_missing");
        var mesh=NavigationMesh.FromJson(nav);Vec3? spawn=null;
        if(native)
        {
            if(!mesh.IsNative)throw new InvalidDataException("native_navigation_sidecar_kind");
            var p=nav.GetProperty("spawn");if(p.GetArrayLength()!=2)throw new InvalidDataException("invalid_native_spawn");
            spawn=new(p[0].GetSingle(),0,p[1].GetSingle());
            if(!mesh.Contains(spawn.Value.X,spawn.Value.Z))throw new InvalidDataException("native_spawn_outside_navigation");
        }
        return new(mesh,spawn);
    }
    public bool Contains(float x,float z)=>_mesh.Contains(x,z);
    public bool ContainsSegment(Vec3 from,Vec3 to)=>_mesh.ContainsSegment(from,to);
    public Vec3 Closest(Vec3 p)=>_mesh.Closest(p);
    public List<Vec3>? FindPath(Vec3 from,Vec3 to)=>_mesh.FindPath(from,to);
    public List<Vec3> SampleSpawnPoints(Vec3 origin,int count,float minDistance,float maxDistance)=>_mesh.SampleSpawnPoints(origin,count,minDistance,maxDistance);
}
