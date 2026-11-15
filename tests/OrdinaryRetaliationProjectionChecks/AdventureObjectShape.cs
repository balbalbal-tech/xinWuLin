global using System;
global using System.Linq;
using System.Text.Json;
namespace Jianxia2.Client.Business;
// Exact Object method excerpt; no other Adventure/asset validators are loaded.
internal static class AdventureEnvelope
{
    internal static bool Object(JsonElement value, params string[] names)
    {
        if (value.ValueKind != JsonValueKind.Object) return false;
        var expected = names.ToHashSet(StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject()) if (!expected.Remove(property.Name)) return false;
        return expected.Count == 0;
    }
}
