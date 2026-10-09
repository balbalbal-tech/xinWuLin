using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.Shared;

/// <summary>A semantic protocol descriptor, NOT a file-integrity or resource-load
/// gate. Ignores JSON layout, CRLF, object property order and source metadata.
/// Keeps effective array order because it affects planner indexing/tie breaking.</summary>
public static class NavigationSemantics
{
    public static string Describe(JsonElement root)
    {
        JsonElement nav=root.TryGetProperty("navigation",out var nested)?nested:root;
        _=NavigationMesh.FromJson(nav); // Existing bounded geometry validation.
        if(nav.GetProperty("kind").GetString()!="unity-native-navmesh-v16")throw new InvalidDataException("path_navigation_kind");
        using var bytes=new MemoryStream();using var writer=new BinaryWriter(bytes,Encoding.UTF8,true);
        writer.Write("predicted-path-v1|native-v16|shared-findpath-v1|quanzhou-q16-v1");
        var vertices=nav.GetProperty("vertices");writer.Write(vertices.GetArrayLength());foreach(var value in vertices.EnumerateArray())Float(writer,value);
        var polygons=nav.GetProperty("polygons");writer.Write(polygons.GetArrayLength());
        foreach(var polygon in polygons.EnumerateArray()){var indices=polygon.GetProperty("vertices");writer.Write(indices.GetArrayLength());foreach(var index in indices.EnumerateArray())writer.Write(index.GetInt32());}
        var portals=nav.GetProperty("portals");writer.Write(portals.GetArrayLength());
        foreach(var portal in portals.EnumerateArray()){writer.Write(portal[0].GetInt32());writer.Write(portal[1].GetInt32());for(int i=2;i<6;i++)Float(writer,portal[i]);}
        writer.Flush();return Convert.ToHexString(SHA256.HashData(bytes.ToArray())).ToLowerInvariant();
    }
    private static void Float(BinaryWriter writer,JsonElement value)
    {float n=value.GetSingle();if(!float.IsFinite(n))throw new InvalidDataException("navigation_number");writer.Write(n==0?0f:n);}
}
