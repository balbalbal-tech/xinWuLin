using System.Buffers.Binary;
using System.Text;
using System.Text.Json;
namespace Jianxia2.Client.UI;

// Local presentation failure only; never use this exception for protocol/auth/source identity validation.
public sealed class NewConfiguredNpcReadAssetException : IOException
{
    public NewConfiguredNpcReadAssetException(string message,Exception? inner=null):base(message,inner){}
}
public static class NewConfiguredNpcReadAssetPolicy
{
    public const int JsonMaximumBytes=256*1024,ImageMaximumBytes=16*1024*1024,FontMaximumBytes=16*1024*1024;
    public static string ParsePrefab(ReadOnlySpan<byte> bytes)
    {
        if(bytes.Length is <1 or >JsonMaximumBytes)throw new NewConfiguredNpcReadAssetException("NPC UI JSON size budget exceeded");
        if(bytes.StartsWith(new byte[]{239,187,191}))bytes=bytes[3..];
        try
        {
            string text=new UTF8Encoding(false,true).GetString(bytes);
            using var doc=JsonDocument.Parse(text,new JsonDocumentOptions{MaxDepth=64});var root=doc.RootElement;
            RejectDuplicateProperties(root);
            if(root.ValueKind!=JsonValueKind.Object||!root.TryGetProperty("nodes",out var nodes)||nodes.ValueKind!=JsonValueKind.Array||nodes.GetArrayLength() is <1 or >4096)
                throw new NewConfiguredNpcReadAssetException("NPC UI JSON nodes structure invalid");
            return text; // Same validated bytes feed the local renderer; no second text read or platform byte pin.
        }
        catch(Exception e)when(e is JsonException or DecoderFallbackException){throw new NewConfiguredNpcReadAssetException("NPC UI JSON encoding/format invalid",e);}
    }
    private static void RejectDuplicateProperties(JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Object)
        {
            var names=new HashSet<string>(StringComparer.Ordinal);
            foreach(var property in value.EnumerateObject())
            {
                // JsonProperty.Name is decoded: escaped aliases are the same property.
                if(!names.Add(property.Name))throw new NewConfiguredNpcReadAssetException("NPC UI JSON duplicate property: "+property.Name);
                RejectDuplicateProperties(property.Value);
            }
        }
        else if(value.ValueKind==JsonValueKind.Array)
            foreach(var item in value.EnumerateArray())RejectDuplicateProperties(item);
    }
    public static void ValidateBinary(string path,ReadOnlySpan<byte> header,long totalBytes)
    {
        bool png=path.EndsWith(".png",StringComparison.Ordinal),font=path.EndsWith(".ttf",StringComparison.Ordinal);
        int maximum=png?ImageMaximumBytes:FontMaximumBytes;
        if(!png&&!font||totalBytes<12||totalBytes>maximum)throw new NewConfiguredNpcReadAssetException("NPC UI asset size/type invalid: "+path);
        if(png)
        {
            ReadOnlySpan<byte> signature=[137,80,78,71,13,10,26,10];
            if(totalBytes<33||header.Length<33||!header[..8].SequenceEqual(signature)||!header.Slice(12,4).SequenceEqual("IHDR"u8))throw new NewConfiguredNpcReadAssetException("NPC UI PNG header invalid: "+path);
            uint width=BinaryPrimitives.ReadUInt32BigEndian(header.Slice(16,4)),height=BinaryPrimitives.ReadUInt32BigEndian(header.Slice(20,4));
            if(width is 0 or >8192||height is 0 or >8192||(ulong)width*height>16_777_216)throw new NewConfiguredNpcReadAssetException("NPC UI PNG dimensions exceed budget: "+path);
        }
        else if(header.Length<12||!(header[..4].SequenceEqual(new byte[]{0,1,0,0})||header[..4].SequenceEqual("OTTO"u8)||header[..4].SequenceEqual("true"u8)||header[..4].SequenceEqual("ttcf"u8)))
            throw new NewConfiguredNpcReadAssetException("NPC UI font header invalid: "+path);
    }
}
