using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Shared;

// Isolated NEW Combat105 coordinate policy. Identity is the ordered, typed input
// actually consumed by NavigationMesh, not the compressed file or its source labels.
public sealed class LegacyCombatNavigationSnapshot
{
    public const int MaximumEncodedBytes=1024*1024;
    public const string HistoricalNavigationIdentity="554b8fee65899f0d2719b07ccbf88c0ef31923591c63219510ca8590ba57bb47";
    public const string HistoricalSemanticIdentity="9131220bbc73d7eb0543fe0e68cc95d6378eca6e0f225a3970aed4979f7d7b3e";
    // Compatibility alias only: unknown valid geometry is accepted with a new identity.
    public const string BaselineGeometryIdentity="40d7dc055b2fb4265516c4d333c29c83ea27862638c08bddab7ca517f00744d5";
    private const string ProjectionVersion="NEW-combat105-ordered-native-consumed-v1";
    private const string CoordinatePolicy="new-combat-test-gs105-unity10008-v1|1|NEW-q16-coordinates-not-source-raw|anchor1000,1000=43.047934,50.666993|scale.32,-.16|native1225|round-away|path256:256|test-only-no-source-coordinate-equivalence";
    private readonly byte[] decoded;
    public NavigationMesh Navigation {get;}
    public string GeometryIdentity {get;}
    public string ObservedEncodedSha256 {get;}
    public string ObservedDecodedSha256 {get;}
    public bool IsHistoricalGeometry=>GeometryIdentity==BaselineGeometryIdentity;
    public string NavigationIdentity=>IsHistoricalGeometry?HistoricalNavigationIdentity:GeometryIdentity;
    public string SemanticIdentity=>SemanticForNavigationIdentity(NavigationIdentity);
    private LegacyCombatNavigationSnapshot(byte[] encoded,byte[] decoded,NavigationMesh navigation,string identity)
    {this.decoded=decoded;Navigation=navigation;GeometryIdentity=identity;ObservedEncodedSha256=Hash(encoded);ObservedDecodedSha256=Hash(decoded);}
    public JsonDocument OpenDocument()=>JsonDocument.Parse(decoded,new JsonDocumentOptions{MaxDepth=32});
    public static bool IsIdentity(string? value)=>value is{Length:64}&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    public static string SemanticForNavigationIdentity(string navigation)
    {
        if(!IsIdentity(navigation))throw new InvalidDataException("combat_test_navigation_identity_shape");
        return navigation==HistoricalNavigationIdentity?HistoricalSemanticIdentity:Hash(Encoding.UTF8.GetBytes("NEW-combat105-loaded-profile-v2\0"+CoordinatePolicy+"\0"+navigation));
    }
    public void RequireSavedGeometry(string? saved)
    {
        if(saved is null? !IsHistoricalGeometry : saved!=GeometryIdentity)
            throw new InvalidDataException("combat_test_navigation_history_incompatible");
    }
    public static LegacyCombatNavigationSnapshot Capture(ReadOnlyMemory<byte> compressed)
    {
        if(compressed.Length<1||compressed.Length>MaximumEncodedBytes)throw new InvalidDataException("combat_test_navigation_budget");
        byte[] owned=compressed.ToArray();byte[] json=NewConfiguredJsonInput.Snapshot(NavigationMesh.DecodePayload(owned,true));
        NewConfiguredJsonInput.ValidateObject(json,32);
        using var doc=JsonDocument.Parse(json,new JsonDocumentOptions{MaxDepth=32});var root=doc.RootElement;var nav=root.GetProperty("navigation");var source=nav.GetProperty("source");
        // Existing finite profile/schema/scene bindings remain. source.sha256 is
        // declared provenance only, never proof of the currently loaded geometry.
        if(root.GetProperty("schemaVersion").GetInt32()!=1||nav.GetProperty("kind").GetString()!="unity-native-navmesh-v16"||
            source.GetProperty("commit").GetString()!="10997606fbcb870f23762487239e6a5fa9f7db72"||
            source.GetProperty("scene").GetString()!="Assets/AssetUse/Scene/10008_quanzhoufuxi.unity"||
            source.GetProperty("asset").GetString()!="Assets/NavMeshData/NavMesh_21.asset"||
            nav.GetProperty("polygons").EnumerateArray().Any(p=>p.GetProperty("flags").GetInt32()!=1))throw new InvalidDataException("combat_test_navigation_profile");
        var mesh=NavigationMesh.FromJson(nav);
        if(!mesh.IsNative||mesh.PolygonCount!=1225||!mesh.Contains(43.047934f,50.666993f))throw new InvalidDataException("combat_test_navigation_arrival");
        using var stream=new MemoryStream();using(var writer=new BinaryWriter(stream,Encoding.UTF8,true))
        {
            writer.Write(ProjectionVersion);var vertices=nav.GetProperty("vertices");writer.Write(vertices.GetArrayLength());foreach(var n in vertices.EnumerateArray())WriteSingle(writer,n.GetSingle());
            var polygons=nav.GetProperty("polygons");writer.Write(polygons.GetArrayLength());foreach(var p in polygons.EnumerateArray()){var indices=p.GetProperty("vertices");writer.Write(indices.GetArrayLength());foreach(var n in indices.EnumerateArray())writer.Write(n.GetInt32());writer.Write(p.GetProperty("flags").GetInt32());}
            var portals=nav.GetProperty("portals");writer.Write(portals.GetArrayLength());foreach(var p in portals.EnumerateArray()){writer.Write(p[0].GetInt32());writer.Write(p[1].GetInt32());WriteSingle(writer,(p[2].GetSingle()+p[4].GetSingle())*.5f);WriteSingle(writer,(p[3].GetSingle()+p[5].GetSingle())*.5f);}
        }
        return new(owned,json,mesh,Hash(stream.ToArray()));
    }
    private static void WriteSingle(BinaryWriter w,float v){if(!float.IsFinite(v))throw new InvalidDataException("combat_test_navigation_coordinate");w.Write(v==0?0f:v);}
    private static string Hash(ReadOnlySpan<byte> b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
}
