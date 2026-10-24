using System.Text.Json;
namespace Jianxia2.Client.Business;
// Exact helper-only extract from current main AdventureEnvelope.cs blob 2350c3b592ff207a690b413af319aa9ae720193f.
// This unit harness compiles the ACTUAL CombatTestEnvelope, not a complete Godot client.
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
