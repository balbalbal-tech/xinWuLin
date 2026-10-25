using System.Text.Json;

namespace Jianxia2.Shared;

// NEW consistency policy for converted payloads, not a recovered GS association,
// asset-history lock, scene admission rule, or shader/rendering acceptance.
public static class NewMapBundleIdentityContract
{
    public const bool OriginalGsPairingRecovered = false;
    public static JsonDocument ParseSidecar(byte[] compressed)
    {
        ArgumentNullException.ThrowIfNull(compressed);
        try { return JsonDocument.Parse(NavigationMesh.DecodePayload(compressed, true), new JsonDocumentOptions { MaxDepth = 64 }); }
        catch (Exception error) when (error is JsonException or IOException)
        { throw new InvalidDataException("new_map_bundle_sidecar_decode", error); }
    }
    public static void Validate(JsonElement map, JsonElement navigation, JsonElement ground, JsonElement rendering,
        string? expectedScene = null, uint? expectedResourceId = null)
    {
        Schema(map); Schema(navigation); Schema(ground); Schema(rendering);
        var idValue = Property(map, "id");
        if (idValue.ValueKind != JsonValueKind.Number || !idValue.TryGetUInt32(out uint id) || id == 0 || (expectedResourceId is uint expected && id != expected))
            throw Bad("resource_id");
        string name = Text(map, "name");
        if (name.Length > 128 || !name.StartsWith(id.ToString(System.Globalization.CultureInfo.InvariantCulture) + "_", StringComparison.Ordinal)
            || name.Any(c => !(char.IsAsciiLetterOrDigit(c) || c == '_'))) throw Bad("resource_name");
        string scene = "Assets/AssetUse/Scene/" + name + ".unity";
        if (expectedScene is not null && scene != expectedScene) throw Bad("expected_scene");
        var sources = Property(map, "sources");
        string sceneHash = Text(sources, scene); Hex(sceneHash, 64);
        string revision = Text(map, "sourceCommit"); Hex(revision, 40);
        var nav = Property(navigation, "navigation");
        if (Text(nav, "kind") != "unity-native-navmesh-v16") throw Bad("navigation_kind");
        var navSource = Property(nav, "source");
        if (Text(navSource, "scene") != scene || Text(navSource, "commit") != revision) throw Bad("navigation_identity");
        foreach (var sidecar in new[] { ground, rendering })
            if (!string.Equals(Text(sidecar, "sourceSceneSha256"), sceneHash, StringComparison.OrdinalIgnoreCase)
                || Text(sidecar, "sourceCommit") != revision) throw Bad("sidecar_identity");
    }
    private static void Schema(JsonElement value)
    {
        var version = Property(value, "schemaVersion");
        if (version.ValueKind != JsonValueKind.Number || !version.TryGetInt32(out int v) || v != 1) throw Bad("schema");
    }
    private static JsonElement Property(JsonElement value, string name)
    {
        if (value.ValueKind != JsonValueKind.Object) throw Bad("object");
        JsonElement found = default; bool present = false;
        foreach (var property in value.EnumerateObject())
        {
            if (property.Name != name) continue;
            if (present) throw Bad("duplicate_identity_field");
            present = true; found = property.Value;
        }
        return present ? found : throw Bad("missing_identity_field");
    }
    private static string Text(JsonElement value, string name)
    {
        var field = Property(value, name);
        return field.ValueKind == JsonValueKind.String ? field.GetString()! : throw Bad("identity_string");
    }
    private static void Hex(string value, int length)
    {
        if (value.Length != length || value.Any(c => !char.IsAsciiHexDigit(c))) throw Bad("identity_digest");
    }
    private static InvalidDataException Bad(string reason) => new("new_map_bundle_" + reason);
}
