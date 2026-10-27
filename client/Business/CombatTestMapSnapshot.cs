using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// One load's private geometry snapshot. No caller array is retained/exposed and
// no Parse method reopens a path. Textures remain separately bounded presentation IO.
internal sealed class CombatTestMapSnapshot
{
    private readonly byte[] map,ground,rendering;
    private readonly LegacyCombatNavigationSnapshot navigation;
    internal string MapPath=>AdventureMapProfiles.CombatTest.MapPath;
    internal string NavigationIdentity=>navigation.NavigationIdentity;
    internal string GroundIdentity {get;}
    internal NavigationMesh Navigation=>navigation.Navigation;
    private CombatTestMapSnapshot(byte[] map,LegacyCombatNavigationSnapshot navigation,byte[] ground,byte[] rendering,string groundIdentity)
    {this.map=map;this.navigation=navigation;this.ground=ground;this.rendering=rendering;GroundIdentity=groundIdentity;}
    internal JsonDocument ParseMap()=>JsonDocument.Parse(map);
    internal JsonDocument ParseNavigation()=>navigation.OpenDocument();
    internal JsonDocument ParseGround()=>JsonDocument.Parse(ground);
    internal JsonDocument ParseRendering()=>JsonDocument.Parse(rendering);
    internal void RequireNavigation(string expected)
    {if(NavigationIdentity!=expected)throw new InvalidDataException("combat_test_loaded_navigation_mismatch");}
    internal static CombatTestMapSnapshot Capture(ReadOnlyMemory<byte> map,ReadOnlyMemory<byte> nav,ReadOnlyMemory<byte> ground,ReadOnlyMemory<byte> rendering)
    {
        static byte[] Json(ReadOnlyMemory<byte> input,int limit,bool gzip)
        {if(input.Length<1||input.Length>limit)throw new InvalidDataException("combat_test_snapshot_budget");byte[] own=input.ToArray();var b=NewConfiguredJsonInput.Snapshot(gzip?NavigationMesh.DecodePayload(own,true):own);NewConfiguredJsonInput.ValidateObject(b,64);return b;}
        byte[] m=Json(map,128*1024,false),g=Json(ground,4*1024*1024,true),r=Json(rendering,4*1024*1024,true);var n=LegacyCombatNavigationSnapshot.Capture(nav);
        using var md=JsonDocument.Parse(m);using var nd=n.OpenDocument();using var gd=JsonDocument.Parse(g);using var rd=JsonDocument.Parse(r);
        _=SourceGroundSampler.FromJson(gd.RootElement);
        var result=new CombatTestMapSnapshot(m,n,g,r,GroundProjection(gd.RootElement));
        result.ValidateBundleIdentity(md.RootElement,nd.RootElement,gd.RootElement,rd.RootElement);
        return result;
    }
    // The published NEW compact manifest has no map.sourceCommit field. Do not
    // invent one or weaken the generic configured-world bundle contract.
    internal void ValidateBundleIdentity(JsonElement map,JsonElement nav,JsonElement ground,JsonElement rendering)
    {
        foreach(var value in new[]{map,nav,ground,rendering})
            if(value.GetProperty("schemaVersion").GetInt32()!=1)throw new InvalidDataException("combat_test_snapshot_schema");
        if(map.GetProperty("id").GetInt32()!=10008||map.GetProperty("name").GetString()!="10008_quanzhoufuxi"||!map.GetProperty("newTestManifest").GetBoolean())
            throw new InvalidDataException("combat_test_compact_map_identity");
        var source=nav.GetProperty("navigation").GetProperty("source");
        if(source.GetProperty("scene").GetString()!="Assets/AssetUse/Scene/"+map.GetProperty("name").GetString()+".unity")
            throw new InvalidDataException("combat_test_snapshot_scene");
        string? commit=source.GetProperty("commit").GetString(),scene=ground.GetProperty("sourceSceneSha256").GetString();
        // These are same-bundle declared relationships, not assertions that hashes
        // authenticate the source or that the server loaded presentation ground.
        if(string.IsNullOrEmpty(commit)||string.IsNullOrEmpty(scene)||ground.GetProperty("sourceCommit").GetString()!=commit||rendering.GetProperty("sourceCommit").GetString()!=commit||rendering.GetProperty("sourceSceneSha256").GetString()!=scene)
            throw new InvalidDataException("combat_test_snapshot_sidecar_identity");
    }
    private static string GroundProjection(JsonElement root)
    {
        // Typed, ordered input consumed by SourceGroundSampler; source commit/hash
        // labels are diagnostic metadata, not a substitute for the actual geometry.
        using var stream=new MemoryStream();using(var w=new BinaryWriter(stream,Encoding.UTF8,true))
        {
            w.Write("NEW-combat105-local-ground-consumed-v1");w.Write(root.GetProperty("mask").GetInt32());w.Write(root.GetProperty("queriesHitTriggers").GetBoolean());w.Write(root.GetProperty("queriesHitBackfaces").GetBoolean());
            var shapes=root.GetProperty("shapes");w.Write(shapes.GetArrayLength());foreach(var s in shapes.EnumerateArray())
            {
                string kind=s.GetProperty("kind").GetString()!;w.Write(kind);w.Write(s.GetProperty("layer").GetInt32());w.Write(s.GetProperty("trigger").GetBoolean());
                if(kind=="mesh"){Numbers(w,s.GetProperty("vertices"));var indices=s.GetProperty("indices");w.Write(indices.GetArrayLength());foreach(var n in indices.EnumerateArray())w.Write(n.GetInt32());}
                else{Numbers(w,s.GetProperty("bounds"));var planes=s.GetProperty("planes");w.Write(planes.GetArrayLength());foreach(var p in planes.EnumerateArray())Numbers(w,p);}
            }
        }
        return Convert.ToHexString(SHA256.HashData(stream.ToArray())).ToLowerInvariant();
    }
    private static void Numbers(BinaryWriter w,JsonElement values)
    {w.Write(values.GetArrayLength());foreach(var n in values.EnumerateArray()){double v=n.GetDouble();if(!double.IsFinite(v))throw new InvalidDataException("combat_test_ground_coordinate");w.Write(v==0?0d:v);}}
}
