using System.Text.Json;using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class AdventureEnvelope{
    internal static bool Object(JsonElement value, params string[] names)
    {
        if (value.ValueKind != JsonValueKind.Object) return false;
        var expected = names.ToHashSet(StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject()) if (!expected.Remove(property.Name)) return false;
        return expected.Count == 0;
    }

// Unused outer player matcher is deliberately unavailable to this contract check.
internal static bool PlayerValid(AdventurePlayerSummary? p)=>throw new NotSupportedException();
}
