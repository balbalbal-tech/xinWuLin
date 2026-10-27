using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.Shared.ConfiguredWorld;

// Resource/configuration JSON only. Never use for tokens, save markers or commit records.
public static class NewConfiguredJsonInput
{
    public static string NavigationIdentity(ReadOnlyMemory<byte> bytes,bool compressedNative)
    {
        if(bytes.Length<1||bytes.Length>(compressedNative?64*1024*1024:2*1024*1024))throw new InvalidDataException("configured_navigation_identity_budget");
        byte[] decoded=compressedNative?Jianxia2.Shared.NavigationMesh.DecodePayload(bytes.ToArray(),true):bytes.ToArray();
        return SemanticIdentity(Snapshot(decoded),32);
    }
    public static string CatalogIdentity(ReadOnlyMemory<byte> configuration,NewConfiguredWorldNavigationUse use,IReadOnlyDictionary<uint,string> navigation)
    {
        using var stream=new MemoryStream();using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8,true))
        {
            writer.Write("NEW-configured-world-loaded-navigation-identity-v1");writer.Write((int)use);writer.Write(SemanticIdentity(configuration,16));
            foreach(var row in navigation.OrderBy(x=>x.Key)){writer.Write(row.Key);writer.Write(row.Value);}
        }
        return Convert.ToHexString(SHA256.HashData(stream.GetBuffer().AsSpan(0,checked((int)stream.Length)))).ToLowerInvariant();
    }
    // Callers must enforce the raw input budget before allocating this owned snapshot.
    public static byte[] Snapshot(ReadOnlyMemory<byte> input)
        => (input.Span.StartsWith(new byte[]{239,187,191})?input[3..]:input).ToArray();
    public static void ValidateObject(ReadOnlyMemory<byte> bytes,int depth)
    {using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=depth});if(doc.RootElement.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("configured_json_object_required");NewConfiguredWorldNavigationPolicy.RejectDuplicateProperties(doc.RootElement);}
    // A negotiated content identity, not an expected file digest. Whitespace, BOM,
    // property order and JSON string escapes do not affect the identity.
    public static string SemanticIdentity(ReadOnlyMemory<byte> bytes,int depth)
    {
        using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=depth});
        NewConfiguredWorldNavigationPolicy.RejectDuplicateProperties(doc.RootElement);
        using var stream=new MemoryStream();using(var writer=new Utf8JsonWriter(stream))Write(writer,doc.RootElement);
        return Convert.ToHexString(SHA256.HashData(stream.GetBuffer().AsSpan(0,checked((int)stream.Length)))).ToLowerInvariant();
    }
    public static string CanonicalText(JsonElement value)
    {using var stream=new MemoryStream();using(var writer=new Utf8JsonWriter(stream))Write(writer,value);return System.Text.Encoding.UTF8.GetString(stream.GetBuffer(),0,checked((int)stream.Length));}
    private static void Write(Utf8JsonWriter writer,JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Object){writer.WriteStartObject();foreach(var p in value.EnumerateObject().OrderBy(p=>p.Name,StringComparer.Ordinal)){writer.WritePropertyName(p.Name);Write(writer,p.Value);}writer.WriteEndObject();}
        else if(value.ValueKind==JsonValueKind.Array){writer.WriteStartArray();foreach(var v in value.EnumerateArray())Write(writer,v);writer.WriteEndArray();}
        else if(value.ValueKind==JsonValueKind.String)writer.WriteStringValue(value.GetString());
        else value.WriteTo(writer);
    }
    public static byte[] DecodeGzip(byte[] compressed,int maximum)
    {
        using var source=new MemoryStream(compressed,false);using var gzip=new GZipStream(source,CompressionMode.Decompress);using var output=new MemoryStream();byte[] buffer=new byte[32768];int count;
        while((count=gzip.Read(buffer))>0){if(output.Length+count>maximum)throw new InvalidDataException("configured_json_decoded_budget");output.Write(buffer,0,count);}return output.ToArray();
    }
}
