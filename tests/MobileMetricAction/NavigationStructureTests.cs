using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.MobileMetric;

// These pins identify the ORIGINAL regression fixture only; production Load does not read them.
internal static class FixtureProvenance
{
    internal static void Verify(string path)
    {
        byte[] bytes=File.ReadAllBytes(path);
        if(bytes.Length!=77338 || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!="ff2144f41bddeb2e9f55f1076893e7d0776a91b9bfab05b5f1fdf8866e6ad293")
            throw new InvalidDataException("test_fixture_provenance_bytes");
        using var doc=JsonDocument.Parse(NavigationMesh.ReadPayload(path));
        var nav=doc.RootElement.GetProperty("navigation");
        if(nav.GetProperty("source").GetProperty("commit").GetString()!="10997606fbcb870f23762487239e6a5fa9f7db72" || nav.GetProperty("polygons").GetArrayLength()!=1806)
            throw new InvalidDataException("test_fixture_provenance_export");
    }
}

internal static class NavigationStructureTests
{
    internal static void Run(string fixture,Action<bool,string> check)
    {
        string directory=Path.Combine(Path.GetTempPath(),"metric-navigation-structure-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var original=JsonNode.Parse(NavigationMesh.ReadPayload(fixture))!;
        string Write(JsonNode document,string name,bool gzip=false)
        {
            string path=Path.Combine(directory,name); byte[] bytes=System.Text.Encoding.UTF8.GetBytes(document.ToJsonString());
            if(gzip) { using var file=File.Create(path); using var zip=new GZipStream(file,CompressionLevel.NoCompression); zip.Write(bytes); }
            else File.WriteAllBytes(path,bytes);
            return path;
        }
        void Reject(JsonNode document,string name)
        {
            bool rejected=false;
            try { MetricNavigation.Load(Write(document,name)); }
            catch(Exception e) when(e is InvalidDataException or JsonException or InvalidOperationException or KeyNotFoundException or FormatException or OverflowException) { rejected=true; }
            check(rejected,"runtime structure refusal: "+name);
        }
        try
        {
            var reexport=original.DeepClone(); var nav=reexport["navigation"]!;
            nav["source"]!["commit"]="different-legitimate-export";
            nav["source"]!["asset"]="Assets/Reexported/Quanzhou.asset";
            // A valid additional disconnected triangle proves count1806 is not a production gate.
            var vertices=nav["vertices"]!.AsArray(); int first=vertices.Count/2;
            foreach(float value in new float[]{99990,99990,99991,99990,99990,99991}) vertices.Add(value);
            nav["polygons"]!.AsArray().Add(new JsonObject { ["vertices"]=new JsonArray(JsonValue.Create(first),JsonValue.Create(first+1),JsonValue.Create(first+2)) });
            var plain=MetricNavigation.Load(Write(reexport,"reexport.json"));
            var compressed=MetricNavigation.Load(Write(reexport,"reexport.json.gz",true));
            check(plain.Contains(new(99990.25,99990.25)) && compressed.Contains(new(99990.25,99990.25)),"same-scene changed hash/length/commit/polygon count accepted");
            var wrongScene=original.DeepClone(); wrongScene["navigation"]!["source"]!["scene"]="Assets/OtherScene.unity"; Reject(wrongScene,"wrong-scene.json");
            var schema=original.DeepClone(); schema["schemaVersion"]=2; Reject(schema,"wrong-schema.json");
            var kind=original.DeepClone(); kind["navigation"]!["kind"]="unknown"; Reject(kind,"wrong-kind.json");
            var invalidVertex=original.DeepClone(); invalidVertex["navigation"]!["vertices"]![0]=100001; Reject(invalidVertex,"invalid-coordinate.json");
            var empty=original.DeepClone(); empty["navigation"]!["polygons"]=new JsonArray(); Reject(empty,"empty-polygons.json");
            var invalidIndex=original.DeepClone(); invalidIndex["navigation"]!["polygons"]![0]!["vertices"]![0]=int.MaxValue; Reject(invalidIndex,"invalid-index.json");
            var degenerate=original.DeepClone(); var ids=degenerate["navigation"]!["polygons"]![0]!["vertices"]!.AsArray();
            for(int i=0;i<ids.Count;i++) ids[i]=0; Reject(degenerate,"degenerate-polygon.json");
        }
        finally { Directory.Delete(directory,true); }
    }
}
