global using System;global using System.Linq;global using System.Collections.Generic;using System.Text.Json;namespace Jianxia2.Client.Business;internal static class AdventureEnvelope{
    internal static bool Object(JsonElement value, params string[] names)
    {
        if (value.ValueKind != JsonValueKind.Object) return false;
        var expected = names.ToHashSet(StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject()) if (!expected.Remove(property.Name)) return false;
        return expected.Count == 0;
    }
}
