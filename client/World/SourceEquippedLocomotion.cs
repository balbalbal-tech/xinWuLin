namespace Jianxia2.Client.World;

// jian2Code AnimationComponent.EnterState: body*10000 + Item.Get3rdClass()*100 + state.
// Unity item3rdClass is NOT the GS itemCatalog detail or the model's handType.
internal static class SourceEquippedLocomotion
{
    internal readonly record struct Selection(int Index, string SourceClip, string FallbackAlias, string Diagnostic);
    private const string ClassResource = "Jianxia2.Client.EquipmentLocomotion.v1.json";
    private static readonly Lazy<IReadOnlyDictionary<uint, int>> Classes = new(LoadClasses);
    internal static int ThirdClass(uint unityItem)
    {
        if (unityItem == 0) return 0;
        var classes = Classes.Value;
        if (classes.TryGetValue(unityItem, out int sourceClass)) return sourceClass;
        // Only an explicitly registered NEW identity can reuse a direct source donor.
        // Never follow recursive alias chains or infer class from GS detail/hand/model.
        var configured = Jianxia2.Shared.ConfiguredWeaponDefinitions.FindType(unityItem);
        return configured is not null && configured.VisualAlias != unityItem &&
            classes.TryGetValue(configured.VisualAlias, out sourceClass) ? sourceClass : -1;
    }
    private static IReadOnlyDictionary<uint, int> LoadClasses()
    {
        using var stream = typeof(SourceEquippedLocomotion).Assembly.GetManifestResourceStream(ClassResource)
            ?? throw new InvalidDataException("equipment_locomotion_resource_missing");
        using var bytes = new MemoryStream(); var buffer = new byte[4096]; int count;
        while ((count = stream.Read(buffer, 0, buffer.Length)) != 0)
        {
            if (bytes.Length + count > 1048576) throw new InvalidDataException("equipment_locomotion_budget");
            bytes.Write(buffer, 0, count);
        }
        return ParseClasses(bytes.ToArray());
    }
    private static IReadOnlyDictionary<uint, int> ParseClasses(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1048576) throw new InvalidDataException("equipment_locomotion_budget");
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse((byte[])bytes.Clone(), new System.Text.Json.JsonDocumentOptions { MaxDepth = 8 });
            var root = doc.RootElement; ClassShape(root, "schemaVersion", "source", "items");
            if (root.GetProperty("schemaVersion").GetInt32() != 1) throw ClassError("schema");
            var source = root.GetProperty("source"); ClassShape(source, "baselineCommit", "path", "gitBlob", "attribution");
            static bool Hex(string? s) => s is { Length: 40 } && s.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
            if (!Hex(source.GetProperty("baselineCommit").GetString()) || !Hex(source.GetProperty("gitBlob").GetString()) ||
                source.GetProperty("path").GetString() != "client/World/SourceEquippedLocomotion.cs" ||
                string.IsNullOrWhiteSpace(source.GetProperty("attribution").GetString())) throw ClassError("source");
            var rows = root.GetProperty("items");
            if (rows.ValueKind != System.Text.Json.JsonValueKind.Array || rows.GetArrayLength() is < 1 or > 4096) throw ClassError("rows");
            var result = new Dictionary<uint, int>();
            foreach (var row in rows.EnumerateArray())
            {
                ClassShape(row, "unityItem", "thirdClass");
                uint item = row.GetProperty("unityItem").GetUInt32(); int value = row.GetProperty("thirdClass").GetInt32();
                if (item == 0 || Jianxia2.Shared.ConfiguredWeaponDefinitions.FindType(item) is not null ||
                    value is < 1 or > 15 || !result.TryAdd(item, value)) throw ClassError("row_identity");
            }
            return new System.Collections.ObjectModel.ReadOnlyDictionary<uint, int>(result);
        }
        catch (Exception e) when (e is System.Text.Json.JsonException or InvalidOperationException or FormatException or OverflowException)
        { throw new InvalidDataException("equipment_locomotion_structure", e); }
    }
    private static void ClassShape(System.Text.Json.JsonElement value, params string[] names)
    {
        if (value.ValueKind != System.Text.Json.JsonValueKind.Object) throw ClassError("object");
        var expected = names.ToHashSet(StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject()) if (!expected.Remove(property.Name)) throw ClassError("unknown_or_duplicate_field");
        if (expected.Count != 0) throw ClassError("missing_field");
    }
    private static InvalidDataException ClassError(string reason) => new("equipment_locomotion_" + reason);
    internal static int Body(string model) => model switch
    {
        "res://assets/characters/player_unity_1011.gltf" => 1,
        "res://assets/characters/player_unity_10212.gltf" => 2,
        _ => 0
    };
    internal static Selection Select(int body, int thirdClass, bool running, bool walking = false)
    {
        int state = running ? (walking ? 2 : 3) : 0;
        int index = body * 10000 + thirdClass * 100 + state;
        string fallback = running ? "locomotion_run" : "locomotion_idle";
        string suffix = body == 1 ? "m1" : "w1";
        // Exact Body2 auto_basic_actions rows. In particular flute Run3 uses
        // b_walk_w1 and spirit-branch Walk2 uses d_move_w1: no filename inference.
        if (body == 2 && thirdClass is 11 or 13 or 14)
        {
            string clip = (thirdClass, state) switch
            {
                (11, 0) => "qin_stand2_w1", (11, 2 or 3) => "qin_walk_w1",
                (13, 0) => "d_stand2_w1", (13, 2) => "d_walk_w1", (13, 3) => "b_walk_w1",
                (14, 0) => "b_stand2_w1", (14, 2) => "d_move_w1", (14, 3) => "d_walk_w1",
                _ => throw new InvalidOperationException("female_weapon_action_contract")
            };
            return new(index, clip, fallback, $"source_basic_action:{index}:{clip}");
        }
        if (running && walking)
        {
            // Exact auto_basic_actions: admitted male classes and female empty-hand20002.
            // Walk2 is not Run3: d_move/c_move differ from d_walk/c_walk.
            string walk = (body, thirdClass) switch
            {
                (1, 0 or 1 or 2 or 12 or 15) => "z_move_m1",
                (2, 0) => "z_move_w1",
                (1, 3 or 4 or 10) => "d_move_m1",
                (1, 9) => "c_move_m1",
                (1, 7) => "q_move_m1",
                (1, 5) => "g_move_m1",
                (1, 6) => "gun_move_m1",
                (1, 8) => "s_move_m1",
                _ => throw new InvalidOperationException("source_walk_contract")
            };
            return new(index, walk, "locomotion_idle", $"source_basic_action:{index}:{walk}");
        }
        // Explicit finite export of the recovered auto_basic_actions rows.
        // Equipping alone never requests Battle_Stand(1) or Walk(2).
        string? group = (body, thirdClass) switch
        { (1 or 2, 0) => "k", (1, 1 or 2) => "k", (1 or 2, 3 or 4) => "d", (1, 9) => "c", (1, 7) => "q", (1, 5) => "g", (1, 6) => "gun", (1, 10) => "b", (1, 8) => "s", (1, 12) => "z", (1, 15) => "renxia", _ => null };
        if (group is null)
            return new(index, "", fallback, (body, thirdClass) == (2, 9)
                ? $"source_basic_action_empty:{index};new_fallback:{fallback}"
                : $"unverified_basic_action:{index};new_fallback:{fallback}");
        string source = group + (running ? "_walk_" : "_stand2_") + suffix;
        return new(index, source, fallback, $"source_basic_action:{index}:{source}");
    }
}
