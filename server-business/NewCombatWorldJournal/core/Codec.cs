using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace XinWuLin.NewCombatWorldJournal;
internal static class Codec
{
    private static readonly JsonSerializerOptions Options=new(){PropertyNameCaseInsensitive=false,
        UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=32};
    internal static byte[] Encode<T>(T value)=>JsonSerializer.SerializeToUtf8Bytes(value,Options);
    internal static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    internal static string ValueHash<T>(T value)=>Hash(Encode(value));
    internal static T Decode<T>(byte[] bytes) where T:class
    {
        using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=32});
        void Unique(JsonElement e)
        {
            if(e.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw new StoreFailure("duplicate_json_key");Unique(p.Value);}}
            else if(e.ValueKind==JsonValueKind.Array)foreach(var child in e.EnumerateArray())Unique(child);
        }
        Unique(doc.RootElement);T value=JsonSerializer.Deserialize<T>(bytes,Options)??throw new StoreFailure("null_record");
        if(!Encode(value).AsSpan().SequenceEqual(bytes))throw new StoreFailure("noncanonical_record");return value;
    }
}
