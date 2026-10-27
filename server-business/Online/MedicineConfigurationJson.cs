using System.Text.Json;
namespace Jianxia2.BusinessHost;

// NEW typed medicine JSON schemas are case-sensitive and contain no dictionary fields.
// Match ConfiguredWeaponSourceRegistry's recursive ordinal duplicate-property rule.
// Strip only a text BOM; preserve case-sensitive schema and recursive duplicate rejection.
internal static class MedicineConfigurationJson
{
    internal static byte[] RequireUniqueProperties(byte[] bytes,string error)
    {
        bytes=ResourceAssetBytes.Json(bytes);
        using var document=JsonDocument.Parse(bytes);
        Visit(document.RootElement,error);
        return bytes;
    }
    private static void Visit(JsonElement value,string error)
    {
        if(value.ValueKind==JsonValueKind.Object)
        {
            var names=new HashSet<string>(StringComparer.Ordinal);
            foreach(var property in value.EnumerateObject())
            {
                if(!names.Add(property.Name))throw new InvalidDataException(error);
                Visit(property.Value,error);
            }
        }
        else if(value.ValueKind==JsonValueKind.Array)
            foreach(var item in value.EnumerateArray())Visit(item,error);
    }
}
