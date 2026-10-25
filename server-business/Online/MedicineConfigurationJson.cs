using System.Text.Json;
namespace Jianxia2.BusinessHost;

// NEW typed medicine JSON schemas are case-sensitive and contain no dictionary fields.
// Match ConfiguredWeaponSourceRegistry's recursive ordinal duplicate-property rule.
// Do not normalize or reserialize: source policy pins still hash the original bytes.
internal static class MedicineConfigurationJson
{
    internal static byte[] RequireUniqueProperties(byte[] bytes,string error)
    {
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
