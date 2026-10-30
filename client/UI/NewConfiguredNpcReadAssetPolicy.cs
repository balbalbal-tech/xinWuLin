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
            ValidateLayout(nodes);
            return text; // Same validated bytes feed the local renderer; no second text read or platform byte pin.
        }
        catch(Exception e)when(e is JsonException or DecoderFallbackException){throw new NewConfiguredNpcReadAssetException("NPC UI JSON encoding/format invalid",e);}
    }
    // Check shapes before SourcePrefabView allocates native widgets. A partial
    // source hierarchy can contain objects not parented yet when rendering fails.
    // This is local layout validation, not a source identity or byte/hash pin.
    private static void ValidateLayout(JsonElement nodes)
    {
        var ids=new HashSet<string>(StringComparer.Ordinal);
        foreach(var node in nodes.EnumerateArray())
        {
            if(node.ValueKind!=JsonValueKind.Object||!Text(node,"id",out var id)||!ids.Add(id)||!Text(node,"name",out _)||
                !node.TryGetProperty("transform",out var transform)||transform.ValueKind!=JsonValueKind.Object||
                !transform.TryGetProperty("m_Children",out var children)||children.ValueKind!=JsonValueKind.Array||
                !node.TryGetProperty("components",out var components)||components.ValueKind!=JsonValueKind.Array)
                throw new NewConfiguredNpcReadAssetException("NPC UI node/transform/components structure invalid");
            foreach(var component in components.EnumerateArray())
            {
                if(component.ValueKind!=JsonValueKind.Object)throw new NewConfiguredNpcReadAssetException("NPC UI component structure invalid");
                if(component.TryGetProperty("color",out var color)&&color.ValueKind==JsonValueKind.Array)Numbers(color,4,"color");
                if(component.TryGetProperty("rect",out var rect)&&rect.ValueKind==JsonValueKind.Array)Numbers(rect,4,"rect");
                if(component.TryGetProperty("sprite",out var sprite)&&sprite.ValueKind!=JsonValueKind.Null)
                {
                    if(sprite.ValueKind!=JsonValueKind.Object||!Text(sprite,"texture",out _)||
                        !sprite.TryGetProperty("rect",out var bounds)||!sprite.TryGetProperty("border",out var border))
                        throw new NewConfiguredNpcReadAssetException("NPC UI sprite structure invalid");
                    Numbers(bounds,4,"sprite rect");Numbers(border,4,"sprite border");
                }
            }
        }
    }
    private static bool Text(JsonElement value,string key,out string text)
    {text="";if(!value.TryGetProperty(key,out var item)||item.ValueKind!=JsonValueKind.String)return false;text=item.GetString()??"";return text.Length>0;}
    private static void Numbers(JsonElement values,int count,string field)
    {
        if(values.ValueKind!=JsonValueKind.Array||values.GetArrayLength()!=count||values.EnumerateArray().Any(v=>v.ValueKind!=JsonValueKind.Number||!v.TryGetSingle(out float number)||!float.IsFinite(number)))
            throw new NewConfiguredNpcReadAssetException("NPC UI "+field+" structure invalid");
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
