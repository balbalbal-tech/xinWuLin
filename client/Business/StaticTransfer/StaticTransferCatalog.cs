using System.Text.Json;

namespace Jianxia2.Client.Business.StaticTransfer;

// Source identities/coordinates stay in their original worlddb namespace.
// ClientMap and GsMap identify the existing NEW presentation profile only.
internal readonly record struct StaticTransferPoint(double X, double Y, double Z);
internal sealed record StaticTransferDestination(uint Id, uint SourceMapId, uint SourceMapType,
    string Name, StaticTransferPoint Position, double Heading, double Radius, uint Trait);
internal sealed record StaticTransferObject(string Key, uint SpawnId, uint PrototypeId,
    uint SourceMapId, uint SourceMapType, string Name, StaticTransferPoint Position, double Heading,
    uint ModelId, string? ModelSfx, double SpawnTriggerRadius, double PrototypeTriggerRadius,
    double InteractiveBestDistance, uint TriggerSpellId, IReadOnlyList<uint> PlayScriptIds,
    bool ClientInvisible, bool ShowMinimap, StaticTransferDestination Destination);

internal sealed class StaticTransferCatalog
{
    internal const int MaxBytes = 1024 * 1024, MaxObjects = 256;
    internal const string ResourcePath = "assets/data/quanzhou_static_transfers.json";
    internal IReadOnlyList<StaticTransferObject> Objects { get; }
    private StaticTransferCatalog(StaticTransferObject[] objects) => Objects = Array.AsReadOnly(objects);
    internal static bool MatchesMap(int gsMap, int clientMap) => gsMap == 100 && clientMap == 10025;

    internal static StaticTransferCatalog Parse(byte[] bytes)
    {
        if (bytes.Length is 0 or > MaxBytes) throw Bad("byte_budget");
        try
        {
            using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 16 });
            var root = document.RootElement;
            CheckTree(root);
            Fields(root, "formatVersion kind scope provenance presentation objects");
            if (UInt(root, "formatVersion") != 1 || Text(root, "kind") != "static-transfer-source-catalogue") throw Bad("format");
            var scope = root.GetProperty("scope");
            Fields(scope, "sourceMapId sourceMapType clientMapId gsMapId bindingOrigin");
            if (UInt(scope, "sourceMapId") != 25 || UInt(scope, "sourceMapType") != 1 ||
                UInt(scope, "clientMapId") != 10025 || UInt(scope, "gsMapId") != 100 ||
                Text(scope, "bindingOrigin") != "new-presentation-binding") throw Bad("scope");
            var presentation = root.GetProperty("presentation");
            Fields(presentation, "mode originalFx originalTriggerMode transferEnabled");
            if (Text(presentation, "mode") != "new-source-label-only" || Text(presentation, "originalFx") != "unresolved" ||
                Text(presentation, "originalTriggerMode") != "unresolved" || Flag(presentation, "transferEnabled")) throw Bad("unsupported_behavior");
            // Provenance is informational. It cannot authorize script execution,
            // pick a model/FX path, unlock transport, or act as a byte hash gate.
            if (root.GetProperty("provenance").ValueKind != JsonValueKind.Object) throw Bad("provenance");
            var rows = root.GetProperty("objects");
            if (rows.ValueKind != JsonValueKind.Array || rows.GetArrayLength() is 0 or > MaxObjects) throw Bad("object_budget");
            HashSet<uint> ids = [];
            HashSet<string> keys = new(StringComparer.Ordinal);
            List<StaticTransferObject> objects = [];
            foreach (var row in rows.EnumerateArray())
            {
                Fields(row, "key spawn prototype destination");
                var spawn = row.GetProperty("spawn"); var proto = row.GetProperty("prototype"); var dest = row.GetProperty("destination");
                Fields(spawn, "spawnId flags entry map_id map_type x y z o triggerRadius stageIndex trait");
                Flags(spawn.GetProperty("flags"), "isRespawn isPlaceholder");
                UIntFields(spawn, "spawnId entry map_id map_type stageIndex trait");
                Fields(proto, "sobjTypeId sobjFlags modelId modelSfx modelScale minimapIconId minimapFontSize titleColor minRespawnTime maxRespawnTime teleportPointID teleportDelayTime lootSetID triggerSpellID triggerSpellLv triggerAnimTime triggerCostItems sobjReqQuestDoings sobjReqTrait interactiveBestDist triggerRadius delayEffective spawnScriptIds spawnScriptArgs playScriptIds playScriptArgs triggerScriptIds triggerScriptArgs triggerReqScriptIds triggerReqScriptArgs sobjRemark");
                Flags(proto.GetProperty("sobjFlags"), "isExclusiveTrigger isRemoveAfterTriggerDone isPlayerInteresting isCreatureInteresting isClientInvisible isShowUIAlways isShowMinimap isActivity is2DModel isHideName isCheckSpellLevel isTransfer");
                UIntFields(proto, "sobjTypeId modelId minimapIconId minimapFontSize titleColor minRespawnTime maxRespawnTime teleportPointID teleportDelayTime lootSetID triggerSpellID triggerSpellLv triggerAnimTime sobjReqTrait delayEffective");
                Radius(proto, "modelScale"); Radius(proto, "interactiveBestDist"); Radius(proto, "triggerRadius");
                NullableText(proto, "modelSfx");
                UIntSequence(proto.GetProperty("sobjReqQuestDoings"));
                foreach (var item in Sequence(proto.GetProperty("triggerCostItems")))
                { Fields(item, "itemId itemNum"); UIntFields(item, "itemId itemNum"); }
                foreach (string kind in new[] { "spawn", "play", "trigger", "triggerReq" })
                {
                    var scriptIds = UIntSequence(proto.GetProperty(kind + "ScriptIds"));
                    var scriptArgs = Sequence(proto.GetProperty(kind + "ScriptArgs")).ToArray();
                    if (scriptIds.Length != scriptArgs.Length) throw Bad("script_argument_count");
                    foreach (var argument in scriptArgs) ValidateNullableText(argument);
                }
                Fields(dest, "Id name map_id map_type x y z o r trait");
                UIntFields(dest, "Id map_id map_type trait");
                uint spawnId = UInt(spawn, "spawnId"), protoId = UInt(proto, "sobjTypeId");
                string key = Text(row, "key");
                if (spawnId == 0 || protoId == 0 || !ids.Add(spawnId) || !keys.Add(key) ||
                    key != $"static:25:1:{spawnId}:{protoId}" || UInt(spawn, "entry") != protoId ||
                    UInt(spawn, "map_id") != 25 || UInt(spawn, "map_type") != 1 || !Flag(proto.GetProperty("sobjFlags"), "isTransfer") ||
                    UInt(proto, "teleportPointID") == 0 || UInt(proto, "teleportPointID") != UInt(dest, "Id") ||
                    UInt(dest, "map_id") == 0 || UInt(dest, "map_type") == 0) throw Bad("join");
                string name = Text(proto, "sobjRemark");
                if (string.IsNullOrWhiteSpace(name)) throw Bad("name");
                var destination = new StaticTransferDestination(UInt(dest, "Id"), UInt(dest, "map_id"), UInt(dest, "map_type"),
                    NullableText(dest, "name") ?? "", Point(dest), Number(dest, "o"), Radius(dest, "r"), UInt(dest, "trait"));
                objects.Add(new(key, spawnId, protoId, 25, 1, name, Point(spawn), Number(spawn, "o"), UInt(proto, "modelId"),
                    NullableText(proto, "modelSfx"), Radius(spawn, "triggerRadius"), Radius(proto, "triggerRadius"), Radius(proto, "interactiveBestDist"),
                    UInt(proto, "triggerSpellID"), Array.AsReadOnly(UIntSequence(proto.GetProperty("playScriptIds"))),
                    Flag(proto.GetProperty("sobjFlags"), "isClientInvisible"), Flag(proto.GetProperty("sobjFlags"), "isShowMinimap"), destination));
            }
            return new(objects.ToArray());
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException or KeyNotFoundException or FormatException or OverflowException)
        { throw Bad("structure", error); }
    }

    private static InvalidDataException Bad(string reason, Exception? cause = null) => new("static_transfer_" + reason, cause);
    private static void Fields(JsonElement element, string names)
    {
        if (element.ValueKind != JsonValueKind.Object) throw Bad("object_required");
        HashSet<string> expected = new(names.Split(' '), StringComparer.Ordinal);
        foreach (var property in element.EnumerateObject()) if (!expected.Remove(property.Name)) throw Bad("field");
        if (expected.Count != 0) throw Bad("field");
    }
    private static void CheckTree(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            HashSet<string> keys = new(StringComparer.Ordinal); int count = 0;
            foreach (var property in element.EnumerateObject())
            { if (++count > 64 || !keys.Add(property.Name) || property.Name.Length > 128) throw Bad("object_fields"); CheckTree(property.Value); }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        { if (element.GetArrayLength() > MaxObjects) throw Bad("array_budget"); foreach (var item in element.EnumerateArray()) CheckTree(item); }
        else if (element.ValueKind == JsonValueKind.String) ValidateNullableText(element);
        else if (element.ValueKind == JsonValueKind.Number)
        { if (!element.TryGetDouble(out double value) || !double.IsFinite(value)) throw Bad("finite"); }
    }
    private static void UIntFields(JsonElement element, string fields) { foreach (string field in fields.Split(' ')) UInt(element, field); }
    private static uint UInt(JsonElement element, string field) => element.GetProperty(field).TryGetUInt32(out uint value) ? value : throw Bad("uint");
    private static bool Flag(JsonElement element, string field) => element.GetProperty(field).GetBoolean();
    private static void Flags(JsonElement element, string names) { Fields(element, names); foreach (string name in names.Split(' ')) Flag(element, name); }
    private static double Number(JsonElement element, string field)
    { double value = element.GetProperty(field).GetDouble(); return double.IsFinite(value) && Math.Abs(value) <= 1_000_000 ? value : throw Bad("geometry"); }
    private static double Radius(JsonElement element, string field) { double value = Number(element, field); return value >= 0 ? value : throw Bad("radius"); }
    private static StaticTransferPoint Point(JsonElement element) => new(Number(element, "x"), Number(element, "y"), Number(element, "z"));
    private static string Text(JsonElement element, string field) => NullableText(element, field) ?? throw Bad("text_required");
    private static string? NullableText(JsonElement element, string field) => ValidateNullableText(element.GetProperty(field));
    private static string? ValidateNullableText(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Null) return null;
        if (element.ValueKind != JsonValueKind.String) throw Bad("text");
        string value = element.GetString()!;
        if (value.Length > 256 || value.Any(char.IsControl)) throw Bad("text_budget");
        return value;
    }
    private static IEnumerable<JsonElement> Sequence(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Null) return [];
        if (element.ValueKind != JsonValueKind.Array || element.GetArrayLength() > 64) throw Bad("sequence_budget");
        return element.EnumerateArray();
    }
    private static uint[] UIntSequence(JsonElement element) => Sequence(element).Select(item => item.TryGetUInt32(out uint value) ? value : throw Bad("sequence_uint")).ToArray();
}
