namespace Jianxia2.Client.Business.ConfiguredWorld;

// Presentation inputs retain real identity and role. Mesh substitution never
// turns an NPC into the endurance target or grants attack/quest/travel authority.
public sealed record NewConfiguredEntityPresentation(uint EntityId, uint ClientMapId,
    uint PrototypeId, uint ModelId, string Name, string Role, double X, double Y,
    double Z, double Heading, string ResourceName, bool ModelBindingVerified,
    bool CombatEnabled = false, uint SourceId = 0, long Generation = 1, bool Alive = true);
public sealed record NewConfiguredPortalPresentation(string Key, uint ClientMapId,
    uint SpawnId, uint PrototypeId, string Name, double X, double Y, double Z,
    double Heading, uint TargetClientMapId, bool TravelAvailable, string BlockedReason);
public sealed record NewConfiguredMeshChoice(string ResourceName, string ModelPath,
    bool IsFallback, string Reason);

public static class NewConfiguredPresentationPolicy
{
    // UID28732 is an instance. The established endurance presentation binds
    // char_prototype1183 -> resource model4058 -> monster_10019, not model28732.
    public const uint WulaiPrototypeId = 1183, WulaiModelId = 4058;
    public const string WulaiResource = "monster_10019";
    public const string WulaiModelPath = "res://assets/characters/monster_10019.gltf";
    public const string PortalEffectClassification = "NEW-provisional-portal-pulse-v1";
    // Current retained converted static body, joined through the original decoded
    // map3 creature/model rows. No original animation/skill is inferred from it.
    internal const string StaticWoodstakeResource = "monster_10013";
    internal const string StaticWoodstakeModelPath = "res://assets/characters/monster_10013.gltf";
    internal static bool IsConfiguredStaticWoodstake(NewConfiguredEntityPresentation row) =>
        row.ClientMapId == 3 && row.Role == "Monster" && row.PrototypeId == 1182 &&
        row.ModelId == 4052 && row.ModelBindingVerified &&
        row.ResourceName == StaticWoodstakeResource &&
        row.EntityId is (100013669 or 100013670 or 100013671 or 100013672 or
            100013714 or 100013715 or 100013716 or 100013717) &&
        row.SourceId == row.EntityId - 100_000_000u;

    // Independent retained body+prop presentation for the exact 47 source map3 rows.
    // No skill, damage, network-policy or arbitrary equipment override is granted.
    internal const string Retained1184Resource = "monster_10011";
    internal const string Retained1184ModelPath = "res://assets/characters/monster_10011.gltf";
    internal const string Retained1184RightProp = "res://assets/characters/wea_monster_10011_stick.gltf";
    internal static bool IsConfiguredRetained1184(NewConfiguredEntityPresentation row) =>
        row.ClientMapId == 3 && row.Role == "Monster" && row.PrototypeId == 1184 &&
        row.ModelId == 4050 && row.ModelBindingVerified && row.ResourceName == Retained1184Resource &&
        (row.EntityId is >= 100013595 and <= 100013603 or >= 100013676 and <= 100013713) &&
        row.SourceId == row.EntityId - 100_000_000u;

    // Exact retained map3 small-wolf source rows; body-only, no inferred prop or skill.
    internal const string Retained1185Resource = "monster_10021";
    internal const string Retained1185ModelPath = "res://assets/characters/monster_10021.gltf";
    internal static bool IsConfiguredRetained1185(NewConfiguredEntityPresentation row) =>
        row.ClientMapId == 3 && row.Role == "Monster" && row.PrototypeId == 1185 &&
        row.ModelId == 4060 && row.ModelBindingVerified && row.ResourceName == Retained1185Resource &&
        row.EntityId is >= 100013645 and <= 100013668 &&
        row.SourceId == row.EntityId - 100_000_000u;
    // Exact 30 map93 source rows. This body uses an authored direct node socket,
    // unlike 1184's skin-joint attachment; it grants no equipment or combat authority.
    internal const string Retained2009Resource = "monster_10122";
    internal const string Retained2009ModelPath = "res://assets/characters/monster_10122.gltf";
    internal const string Retained2009RightProp = "res://assets/characters/wea_monster_10122_sword.gltf";
    internal static bool IsConfiguredRetained2009(NewConfiguredEntityPresentation row) =>
        row.ClientMapId == 93 && row.Role == "Monster" && row.PrototypeId == 2009 &&
        row.ModelId == 4343 && row.ModelBindingVerified && row.ResourceName == Retained2009Resource &&
        (row.EntityId is >= 100035653 and <= 100035663 or >= 100035678 and <= 100035688 or >= 100035699 and <= 100035706) &&
        row.SourceId == row.EntityId - 100_000_000u;
    // Exact 11 map93 source rows. Left direct node under the Bip001 bone attachment;
    // right skin-joint attachment. Neither prop grants equipment/skill authority.
    internal const string Retained2008Resource = "monster_10051";
    internal const string Retained2008ModelPath = "res://assets/characters/monster_10051.gltf";
    internal const string Retained2008LeftProp = "res://assets/characters/wea_monster_10051_box.gltf";
    internal const string Retained2008RightProp = "res://assets/characters/wea_monster_10051_knife.gltf";
    internal static bool IsConfiguredRetained2008(NewConfiguredEntityPresentation row) =>
        row.ClientMapId == 93 && row.Role == "Monster" && row.PrototypeId == 2008 &&
        row.ModelId == 4177 && row.ModelBindingVerified && row.ResourceName == Retained2008Resource &&
        (row.EntityId is 100035664 or >= 100035668 and <= 100035673 or >= 100035695 and <= 100035698) &&
        row.SourceId == row.EntityId - 100_000_000u;
    // Source-prefab warnings remain recorded; these own roles keep only paths
    // present in the original body. No borrowed animation or original formula.
    internal const string Retained2006Resource = "monster_10189";
    internal const string Retained2006ModelPath = "res://assets/characters/monster_10189.gltf";
    internal const string Retained2006RightProp = "res://assets/characters/wea_npc_10202_hammer.gltf";
    internal static bool IsConfiguredRetained2006(NewConfiguredEntityPresentation row) =>
        row.ClientMapId == 93 && row.Role == "Monster" && row.PrototypeId == 2006 &&
        row.ModelId == 1536 && row.ModelBindingVerified && row.ResourceName == Retained2006Resource &&
        row.EntityId == 100035602 && row.SourceId == row.EntityId - 100_000_000u;
    internal const string Retained2007Resource = "monster_10190";
    internal const string Retained2007ModelPath = "res://assets/characters/monster_10190.gltf";
    internal static bool IsConfiguredRetained2007(NewConfiguredEntityPresentation row) =>
        row.ClientMapId == 93 && row.Role == "Monster" && row.PrototypeId == 2007 &&
        row.ModelId == 1537 && row.ModelBindingVerified && row.ResourceName == Retained2007Resource &&
        (row.EntityId is >= 100035665 and <= 100035667 or >= 100035674 and <= 100035677 or >= 100035689 and <= 100035694) &&
        row.SourceId == row.EntityId - 100_000_000u;
    internal static bool IsConfiguredRetainedBody(NewConfiguredEntityPresentation row) =>
        IsConfiguredRetainedRabbit(row) || IsConfiguredRetained1184(row) || IsConfiguredRetained1185(row) || IsConfiguredRetained2009(row) || IsConfiguredRetained2008(row) || IsConfiguredRetained2006(row) || IsConfiguredRetained2007(row);
    internal static string? ConfiguredRetainedBodyPath(NewConfiguredEntityPresentation row) =>
        IsConfiguredRetainedRabbit(row) ? RabbitModelPath(row.PrototypeId) :
        IsConfiguredRetained1184(row) ? Retained1184ModelPath :
        IsConfiguredRetained1185(row) ? Retained1185ModelPath :
        IsConfiguredRetained2009(row) ? Retained2009ModelPath :
        IsConfiguredRetained2008(row) ? Retained2008ModelPath :
        IsConfiguredRetained2006(row) ? Retained2006ModelPath :
        IsConfiguredRetained2007(row) ? Retained2007ModelPath : null;
    // Independent role source contracts; never borrow Wulai or another prototype's clip identity.
    internal static string? RetainedRoleSource(string modelPath, string role) => (modelPath, role) switch
    {
        (Retained1184ModelPath, "idle") => "stand_522", (Retained1184ModelPath, "run") => "walk_327",
        (Retained1184ModelPath, "attack") => "act_280", (Retained1184ModelPath, "hurt") => "hit_187",
        (Retained1184ModelPath, "death") => "die_274",
        (Retained1185ModelPath, "idle") => "stand_513", (Retained1185ModelPath, "run") => "walk_319",
        (Retained1185ModelPath, "attack") => "act_272", (Retained1185ModelPath, "hurt") => "hit_179",
        (Retained1185ModelPath, "death") => "die_265",
        (Retained2009ModelPath, "idle") => "stand_422", (Retained2009ModelPath, "run") => "walk_229",
        (Retained2009ModelPath, "attack") => "act_183", (Retained2009ModelPath, "hurt") => "hit_103",
        (Retained2009ModelPath, "death") => "die_175",
        (Retained2008ModelPath, "idle") => "stand_484", (Retained2008ModelPath, "run") => "walk_291",
        (Retained2008ModelPath, "attack") => "act_244", (Retained2008ModelPath, "hurt") => "hit_156",
        (Retained2008ModelPath, "death") => "die_236",
        (Retained2006ModelPath, "idle") => "stand_359", (Retained2006ModelPath, "run") => "walk_169",
        (Retained2006ModelPath, "attack") => "act_123", (Retained2006ModelPath, "hurt") => "hit_70",
        (Retained2006ModelPath, "death") => "die_115",
        (Retained2007ModelPath, "idle") => "stand_358", (Retained2007ModelPath, "run") => "walk_168",
        (Retained2007ModelPath, "attack") => "act_122", (Retained2007ModelPath, "hurt") => "hit_69",
        (Retained2007ModelPath, "death") => "die_114", _ => RabbitRoleSource(modelPath, role)
    };

    public const string OriginalPortalEffectStatus = "unresolved-playScript16-or373-resource-binding";

    // Exact pre-existing client presentation bindings. Additional models are
    // deliberately unverified until an original prototype->resource join and
    // converted closure are supplied; filenames/species/name guesses do not pass.
    private static readonly IReadOnlyDictionary<(uint, uint), string> Known =
        new Dictionary<(uint, uint), string>
        {
            [(1180, 4099)] = "monster_10025", [(1181, 4100)] = "monster_10026",
            [(1116, 4075)] = "npc_10045", [(1797, 4300)] = "npc_10170",
            [(1166, 4152)] = "npc_10107", [(1449, 4134)] = "npc_10088",
            [(1438, 4115)] = "npc_10069", [(WulaiPrototypeId, WulaiModelId)] = WulaiResource,
            [(1182, 4052)] = StaticWoodstakeResource, [(1184, 4050)] = Retained1184Resource, [(1185, 4060)] = Retained1185Resource, [(2009, 4343)] = Retained2009Resource, [(2008, 4177)] = Retained2008Resource, [(2006, 1536)] = Retained2006Resource, [(2007, 1537)] = Retained2007Resource
        };

    // Exposes only the immutable pre-existing pair join, never a packet-selected
    // filename. The renderer still verifies the actual resource closure.
    public static string? KnownResource(uint prototype, uint model) =>
        Known.TryGetValue((prototype, model), out var resource) ? resource : null;

    public static NewConfiguredMeshChoice Resolve(NewConfiguredEntityPresentation row)
    {
        ArgumentNullException.ThrowIfNull(row);
        if (!IsConfiguredBodyRole(row.Role)) throw new InvalidDataException("configured_visual_role_not_admitted");
        if (!row.ModelBindingVerified) return Fallback("unknown_original_binding:unverified_model_binding");
        if (!Known.TryGetValue((row.PrototypeId, row.ModelId), out var expected))
            return Fallback("unknown_original_binding:unmapped_prototype_model");
        if (!string.Equals(row.ResourceName, expected, StringComparison.Ordinal))
            return Fallback("wrong_or_missing_model_resource");
        if (expected is "monster_10025" or "monster_10026")
            return IsConfiguredRetainedRabbit(row)
                ? new(expected, RabbitModelPath(row.PrototypeId), false, "retained_mobile_rabbit_body:NEW_visual_only")
                : Fallback("rabbit_outside_verified_source_scope");
        if (expected == Retained1184Resource)
            return IsConfiguredRetained1184(row)
                ? new(expected, Retained1184ModelPath, false, "retained_converted_body_and_default3027:NEW_motion_presentation")
                : Fallback("retained1184_outside_verified_source_scope");
        if (expected == Retained1185Resource)
            return IsConfiguredRetained1185(row)
                ? new(expected, Retained1185ModelPath, false, "retained_converted_body_no_prop:NEW_motion_presentation")
                : Fallback("retained1185_outside_verified_source_scope");
        if (expected == Retained2009Resource)
            return IsConfiguredRetained2009(row)
                ? new(expected, Retained2009ModelPath, false, "retained_converted_body_and_default4369:NEW_motion_presentation")
                : Fallback("retained2009_outside_verified_source_scope");
        if (expected == Retained2008Resource)
            return IsConfiguredRetained2008(row)
                ? new(expected, Retained2008ModelPath, false, "retained_converted_body_and_default3083_3082:NEW_motion_presentation")
                : Fallback("retained2008_outside_verified_source_scope");
        if (expected == Retained2006Resource)
            return IsConfiguredRetained2006(row)
                ? new(expected, Retained2006ModelPath, false, "retained_converted_body_and_default4410:NEW_motion_presentation")
                : Fallback("retained2006_outside_verified_source_scope");
        if (expected == Retained2007Resource)
            return IsConfiguredRetained2007(row)
                ? new(expected, Retained2007ModelPath, false, "retained_converted_body_no_prop:NEW_motion_presentation")
                : Fallback("retained2007_outside_verified_source_scope");
        if (expected == StaticWoodstakeResource)
            return IsConfiguredStaticWoodstake(row)
                ? new(expected, StaticWoodstakeModelPath, false, "retained_converted_static_body:no_animation_binding")
                : Fallback("static_original_body_outside_verified_source_scope");
        return new(expected, "res://assets/characters/" + expected + ".gltf", false, "verified_existing_binding");
    }
    public static NewConfiguredMeshChoice Fallback(string reason) =>
        new(WulaiResource, WulaiModelPath, true, reason);

    public static bool IsSyntheticGuide(NewConfiguredPortalPresentation row) =>
        row.ClientMapId is > 0 and <= 65535 && row.TargetClientMapId is > 0 and <= 65535 &&
        row.TargetClientMapId != row.ClientMapId && row.PrototypeId == 0 &&
        row.SpawnId == 0xE0000000u + row.ClientMapId &&
        row.Key == $"NEW-guide:{row.ClientMapId}:{row.TargetClientMapId}";

    private static bool IsConfiguredBodyRole(string? role) => role is "Npc" or "Monster" or "monster" or "CombatMonster";

    public static void Validate(NewConfiguredEntityPresentation row, uint map)
    {
        if (row is null || row.EntityId == 0 || row.Generation <= 0 || row.ClientMapId != map ||
            !Text(row.Name, 256) || !Text(row.Role, 64) || !IsConfiguredBodyRole(row.Role) ||
            !Point(row.X, row.Y, row.Z, row.Heading))
            throw new InvalidDataException("configured_entity_presentation_identity");
    }
    public static void Validate(NewConfiguredPortalPresentation row, uint map)
    {
        if (row is null || row.ClientMapId != map || row.SpawnId == 0 || (row.PrototypeId == 0 && !IsSyntheticGuide(row)) ||
            !Text(row.Key, 256) || !Text(row.Name, 256) || !Point(row.X, row.Y, row.Z, row.Heading) ||
            (row.TravelAvailable && row.TargetClientMapId == 0) || row.BlockedReason is null ||
            row.BlockedReason.Length > 512 || row.BlockedReason.Any(char.IsControl))
            throw new InvalidDataException("configured_portal_presentation_identity");
    }
    private static bool Text(string? value, int max) => value is { Length: > 0 } &&
        value.Length <= max && !value.Any(char.IsControl);
    private static bool Point(params double[] value) => value.All(v => double.IsFinite(v) && Math.Abs(v) <= 1_000_000);

    // Mobile-internal proven bindings. GS semantic pairing remains NEW in the
    // existing source-monster-visual-adapter-v1.json; its global activation stays false.
    internal static bool IsConfiguredRabbitModelPath(string? model) =>
        model is "res://assets/characters/monster_10025.gltf" or "res://assets/characters/monster_10026.gltf";
    internal static string RabbitModelPath(uint prototype) => prototype switch
    {
        1180 => "res://assets/characters/monster_10025.gltf",
        1181 => "res://assets/characters/monster_10026.gltf",
        _ => throw new InvalidDataException("rabbit_prototype_not_admitted")
    };
    private static readonly Lazy<HashSet<(uint Map, uint Prototype, uint Source)>> RabbitSources = new(LoadRabbitSources);
    private static HashSet<(uint Map, uint Prototype, uint Source)> LoadRabbitSources()
    {
        using var stream = typeof(NewConfiguredPresentationPolicy).Assembly.GetManifestResourceStream(
            "Jianxia2.Client.RabbitPresentationSources.v1.json") ??
            throw new InvalidDataException("rabbit_source_configuration_missing");
        using var document = System.Text.Json.JsonDocument.Parse(stream);
        var root = document.RootElement;
        if (root.GetProperty("schemaVersion").GetInt32() != 1 ||
            root.GetProperty("classification").GetString() != "NEW-retained-mobile-source-visual-only")
            throw new InvalidDataException("rabbit_source_configuration_schema");
        var rows = root.GetProperty("sources");
        if (rows.ValueKind != System.Text.Json.JsonValueKind.Array || rows.GetArrayLength() is < 1 or > 10000)
            throw new InvalidDataException("rabbit_source_configuration_size");
        var result = new HashSet<(uint Map, uint Prototype, uint Source)>();
        foreach (var row in rows.EnumerateArray())
        {
            if (row.ValueKind != System.Text.Json.JsonValueKind.Array || row.GetArrayLength() != 3)
                throw new InvalidDataException("rabbit_source_configuration_row");
            uint map = row[0].GetUInt32(), prototype = row[1].GetUInt32(), source = row[2].GetUInt32();
            if (map is not (3 or 8 or 14 or 39) || prototype is not (1180 or 1181) ||
                source is 0 or > 10000000 || !result.Add((map, prototype, source)))
                throw new InvalidDataException("rabbit_source_configuration_identity");
        }
        return result;
    }
    internal static bool IsConfiguredRetainedRabbit(NewConfiguredEntityPresentation row) =>
        row.Role == "Monster" && row.ModelBindingVerified &&
        ((row.PrototypeId == 1180 && row.ModelId == 4099 && row.ResourceName == "monster_10025") ||
         (row.PrototypeId == 1181 && row.ModelId == 4100 && row.ResourceName == "monster_10026")) &&
        row.EntityId == 100_000_000u + row.SourceId &&
        RabbitSources.Value.Contains((row.ClientMapId, row.PrototypeId, row.SourceId));
    private static string? RabbitRoleSource(string model, string role) => (model, role) switch
    {
        ("res://assets/characters/monster_10025.gltf", "idle") => "stand_509",
        ("res://assets/characters/monster_10025.gltf", "run") => "walk_315",
        ("res://assets/characters/monster_10025.gltf", "attack") => "act_268",
        ("res://assets/characters/monster_10025.gltf", "hurt") => "hit_176",
        ("res://assets/characters/monster_10025.gltf", "death") => "die_261",
        ("res://assets/characters/monster_10026.gltf", "idle") => "stand_508",
        ("res://assets/characters/monster_10026.gltf", "run") => "walk_314",
        ("res://assets/characters/monster_10026.gltf", "attack") => "act_267",
        ("res://assets/characters/monster_10026.gltf", "hurt") => "hit_175",
        ("res://assets/characters/monster_10026.gltf", "death") => "die_260",
        _ => null
    };
}
