using System; using System.Linq; using System.Text.Json;
namespace Jianxia2.Client.Business;
// Exact Object method only. No full AdventureEnvelope or application lifecycle.
internal static class AdventureEnvelope {
    internal static bool Object(JsonElement value, params string[] names)
    {
        if (value.ValueKind != JsonValueKind.Object) return false;
        var expected = names.ToHashSet(StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject()) if (!expected.Remove(property.Name)) return false;
        return expected.Count == 0;
    }
}
