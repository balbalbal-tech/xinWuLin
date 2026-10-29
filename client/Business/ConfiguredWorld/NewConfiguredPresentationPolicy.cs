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
    // Original static body resource contract. No original animation/skill is inferred.
    internal const string StaticWoodstakeResource = "monster_10013";
    internal const string StaticWoodstakeModelPath = "res://assets/characters/monster_10013.gltf";
    internal static bool IsConfiguredStaticWoodstake(NewConfiguredEntityPresentation row) =>
        IsConfiguredContractScope(row, "existing-static-woodstake");

    // Original retained body+prop visual contract, not a map/source allowlist.
    // No skill, damage, network-policy or arbitrary equipment override is granted.
    internal const string Retained1184Resource = "monster_10011";
    internal const string Retained1184ModelPath = "res://assets/characters/monster_10011.gltf";
    internal const string Retained1184RightProp = "res://assets/characters/wea_monster_10011_stick.gltf";
    internal static bool IsConfiguredRetained1184(NewConfiguredEntityPresentation row) =>
        IsConfiguredContractScope(row, "existing-body-prop-1184");

    // Original resource/attachment contract, valid on any current roster map.
    internal const string Retained1185Resource = "monster_10021";
    internal const string Retained1185ModelPath = "res://assets/characters/monster_10021.gltf";
    internal static bool IsConfiguredRetained1185(NewConfiguredEntityPresentation row) =>
        IsConfiguredContractScope(row, "existing-body-1185");
    // Original resource/attachment contract, valid on any current roster map.
    // unlike 1184's skin-joint attachment; it grants no equipment or combat authority.
    internal const string Retained2009Resource = "monster_10122";
    internal const string Retained2009ModelPath = "res://assets/characters/monster_10122.gltf";
    internal const string Retained2009RightProp = "res://assets/characters/wea_monster_10122_sword.gltf";
    internal static bool IsConfiguredRetained2009(NewConfiguredEntityPresentation row) =>
        IsConfiguredContractScope(row, "existing-body-prop-2009");
    // Original resource/attachment contract, valid on any current roster map.
    // right skin-joint attachment. Neither prop grants equipment/skill authority.
    internal const string Retained2008Resource = "monster_10051";
    internal const string Retained2008ModelPath = "res://assets/characters/monster_10051.gltf";
    internal const string Retained2008LeftProp = "res://assets/characters/wea_monster_10051_box.gltf";
    internal const string Retained2008RightProp = "res://assets/characters/wea_monster_10051_knife.gltf";
    internal static bool IsConfiguredRetained2008(NewConfiguredEntityPresentation row) =>
        IsConfiguredContractScope(row, "existing-body-props-2008");
    // Source-prefab warnings remain recorded; these own roles keep only paths
    // present in the original body. No borrowed animation or original formula.
    internal const string Retained2006Resource = "monster_10189";
    internal const string Retained2006ModelPath = "res://assets/characters/monster_10189.gltf";
    internal const string Retained2006RightProp = "res://assets/characters/wea_npc_10202_hammer.gltf";
    internal static bool IsConfiguredRetained2006(NewConfiguredEntityPresentation row) =>
        IsConfiguredContractScope(row, "existing-body-prop-2006");
    internal const string Retained2007Resource = "monster_10190";
    internal const string Retained2007ModelPath = "res://assets/characters/monster_10190.gltf";
    internal static bool IsConfiguredRetained2007(NewConfiguredEntityPresentation row) =>
        IsConfiguredContractScope(row, "existing-body-2007");
    internal static bool IsConfiguredRetainedBody(NewConfiguredEntityPresentation row) =>
        IsConfiguredCatalogBody(row) || IsConfiguredRetainedRabbit(row) || IsConfiguredRetained1184(row) || IsConfiguredRetained1185(row) || IsConfiguredRetained2009(row) || IsConfiguredRetained2008(row) || IsConfiguredRetained2006(row) || IsConfiguredRetained2007(row);
    internal static string? ConfiguredRetainedBodyPath(NewConfiguredEntityPresentation row) =>
        IsConfiguredCatalogBody(row) ? ConfiguredCatalogBinding(row)!.ModelPath :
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
        (Retained2007ModelPath, "death") => "die_114", _ => RabbitRoleSource(modelPath, role) ?? ConfiguredCatalogRoleSource(modelPath, role)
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
        Known.TryGetValue((prototype, model), out var resource) ? resource : ConfiguredCatalogResource(prototype, model);

    public static NewConfiguredMeshChoice Resolve(NewConfiguredEntityPresentation row)
    {
        ArgumentNullException.ThrowIfNull(row);
        if (!IsConfiguredBodyRole(row.Role)) throw new InvalidDataException("configured_visual_role_not_admitted");
        if (row.ClientMapId == 0 || row.Generation <= 0 || row.SourceId == 0 || row.EntityId <= 100_000_000u ||
            row.EntityId - 100_000_000u != row.SourceId) return Fallback("invalid_current_instance_identity");
        string sourceStatus = OriginalVisualStatus(row.PrototypeId, row.ModelId);
        if (IsOriginalNonRenderable(row)) return new("", "", false, sourceStatus);
        if (!row.ModelBindingVerified) return Fallback(sourceStatus == "original_prototype_model_unknown" ? "unknown_original_binding:unverified_model_binding" : sourceStatus);
        string? expected = KnownResource(row.PrototypeId, row.ModelId);
        if (expected is null)
            return Fallback("unknown_original_binding:unmapped_prototype_model");
        if (!string.Equals(row.ResourceName, expected, StringComparison.Ordinal))
            return Fallback("wrong_or_missing_model_resource");
        if ((row.Role == "Npc" && DeclaresConfiguredNpcIdle(row.PrototypeId, row.ModelId)) || IsNpcOnlyOriginal(row.PrototypeId, row.ModelId))
            return IsConfiguredNpcIdle(row)
                ? new(expected, ConfiguredCatalogBinding(row)!.ModelPath, false, "configured_mobile_npc_idle:NEW_visual_only")
                : Fallback("configured_npc_idle_original_visual_identity_mismatch");
        if (DeclaresConfiguredCatalogBody(row.PrototypeId, row.ModelId))
            return IsConfiguredCatalogBody(row)
                ? new(expected, ConfiguredCatalogBinding(row)!.ModelPath, false, "configured_mobile_source_body:NEW_visual_only")
                : Fallback("configured_source_model_original_visual_identity_mismatch");
        if (expected is "monster_10025" or "monster_10026")
            return IsConfiguredRetainedRabbit(row)
                ? new(expected, RabbitModelPath(row.PrototypeId), false, "retained_mobile_rabbit_body:NEW_visual_only")
                : Fallback("rabbit_original_visual_identity_mismatch");
        if (expected == Retained1184Resource)
            return IsConfiguredRetained1184(row)
                ? new(expected, Retained1184ModelPath, false, "retained_converted_body_and_default3027:NEW_motion_presentation")
                : Fallback("retained1184_original_visual_identity_mismatch");
        if (expected == Retained1185Resource)
            return IsConfiguredRetained1185(row)
                ? new(expected, Retained1185ModelPath, false, "retained_converted_body_no_prop:NEW_motion_presentation")
                : Fallback("retained1185_original_visual_identity_mismatch");
        if (expected == Retained2009Resource)
            return IsConfiguredRetained2009(row)
                ? new(expected, Retained2009ModelPath, false, "retained_converted_body_and_default4369:NEW_motion_presentation")
                : Fallback("retained2009_original_visual_identity_mismatch");
        if (expected == Retained2008Resource)
            return IsConfiguredRetained2008(row)
                ? new(expected, Retained2008ModelPath, false, "retained_converted_body_and_default3083_3082:NEW_motion_presentation")
                : Fallback("retained2008_original_visual_identity_mismatch");
        if (expected == Retained2006Resource)
            return IsConfiguredRetained2006(row)
                ? new(expected, Retained2006ModelPath, false, "retained_converted_body_and_default4410:NEW_motion_presentation")
                : Fallback("retained2006_original_visual_identity_mismatch");
        if (expected == Retained2007Resource)
            return IsConfiguredRetained2007(row)
                ? new(expected, Retained2007ModelPath, false, "retained_converted_body_no_prop:NEW_motion_presentation")
                : Fallback("retained2007_original_visual_identity_mismatch");
        if (expected == StaticWoodstakeResource)
            return IsConfiguredStaticWoodstake(row)
                ? new(expected, StaticWoodstakeModelPath, false, "retained_converted_static_body:no_animation_binding")
                : Fallback("static_original_body_original_visual_identity_mismatch");
        if (Known.ContainsKey((row.PrototypeId, row.ModelId)) || row.ModelId == WulaiModelId && expected == WulaiResource && row.Role == "Monster")
            return new(expected, "res://assets/characters/" + expected + ".gltf", false, "verified_existing_binding");
        return Fallback(sourceStatus);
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
    internal static string RabbitModelPath(uint prototype)
    {
        var bindings = ConfiguredModels.Value.Pairs.Where(pair => pair.Key.Prototype == prototype && pair.Value.Contract == "existing-rabbit").Select(pair => pair.Value).ToArray();
        return bindings.Length == 1 ? bindings[0].ModelPath : throw new InvalidDataException("rabbit_original_prototype_binding_missing");
    }
    internal static bool IsConfiguredRetainedRabbit(NewConfiguredEntityPresentation row) =>
        IsConfiguredContractScope(row, "existing-rabbit");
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
    // Data-driven, mobile-internal resource bindings. Source rows remain exact;
    // this is not a GS identifier join or a grant of gameplay authority.
    internal sealed record ConfiguredSourceModelBinding(uint ModelId, string ResourceName, string Contract,
        IReadOnlyDictionary<string, string> Roles, int SkinnedMeshCount = 0, int RigidMeshCount = 0, float SourceScale = 1f, uint LeftPropModelId = 0, uint RightPropModelId = 0, int SourceSkinCount = 1)
    {
        internal string ModelPath => "res://assets/characters/" + ResourceName + ".gltf";
        internal string? LeftPropPath { get; init; }
        internal string? RightPropPath { get; init; }
        internal IReadOnlyDictionary<string, bool>? SourceRoleLoops { get; init; }
    }
    private sealed class ConfiguredSourceModelCatalog
    {
        internal readonly Dictionary<(uint Prototype, uint Model), string> OriginalPairs = new();
        internal readonly Dictionary<(uint Prototype, uint Model), string> SourceStatus = new();
        internal readonly Dictionary<(uint Prototype, uint Model), ConfiguredSourceModelBinding> NpcPairs = new();
        internal readonly HashSet<string> NpcPaths = new(StringComparer.Ordinal);
        internal readonly HashSet<string> PropPaths = new(StringComparer.Ordinal);
        internal readonly HashSet<string> CatalogBodyPaths = new(StringComparer.Ordinal);
        internal readonly Dictionary<(uint Prototype, uint Model), ConfiguredSourceModelBinding> Pairs = new();
        internal readonly Dictionary<string, ConfiguredSourceModelBinding> Paths = new(StringComparer.Ordinal);
        internal ConfiguredSourceModelBinding? Match(NewConfiguredEntityPresentation row)
        {
            if (!row.ModelBindingVerified || row.ClientMapId == 0 || row.Generation <= 0 || row.SourceId == 0 ||
                row.EntityId <= 100_000_000u || row.EntityId - 100_000_000u != row.SourceId ||
                row.Role is not ("Npc" or "Monster")) return null;
            var bindings = row.Role == "Npc" ? NpcPairs : Pairs;
            if (!bindings.TryGetValue((row.PrototypeId, row.ModelId), out var binding) ||
                row.Role == "Monster" && binding.Contract == "npc-body-idle" || row.ResourceName != binding.ResourceName) return null;
            return binding;
        }
    }
    private static readonly Lazy<ConfiguredSourceModelCatalog> ConfiguredModels = new(LoadConfiguredSourceModels);
    private static ConfiguredSourceModelCatalog LoadConfiguredSourceModels()
    {
        var assembly = typeof(NewConfiguredPresentationPolicy).Assembly;
        using var prototypes = assembly.GetManifestResourceStream("Jianxia2.Client.OriginalPrototypeVisuals.v1.json") ?? throw new InvalidDataException("original_prototype_visuals_missing");
        using var resources = assembly.GetManifestResourceStream("Jianxia2.Client.OriginalResourceChain.v1.json.gz") ?? throw new InvalidDataException("original_resource_chain_missing");
        using var exports = assembly.GetManifestResourceStream("Jianxia2.Client.OriginalCharacterManifest.json") ?? throw new InvalidDataException("original_character_manifest_missing");
        return ParseConfiguredSourceModels(prototypes, resources, exports);
    }
    private static ConfiguredSourceModelCatalog ParseConfiguredSourceModels(Stream prototypes, Stream compressedResources, Stream exports)
    {
        using var prototypeDocument = System.Text.Json.JsonDocument.Parse(prototypes);
        using var unzip = new System.IO.Compression.GZipStream(compressedResources, System.IO.Compression.CompressionMode.Decompress, leaveOpen: true);
        using var resourceDocument = System.Text.Json.JsonDocument.Parse(unzip);
        using var exportDocument = System.Text.Json.JsonDocument.Parse(exports);
        var root = prototypeDocument.RootElement;
        if (root.GetProperty("schemaVersion").GetInt32() != 1 || root.GetProperty("classification").GetString() != "original-worlddb-char-prototype-visual-fields")
            throw new InvalidDataException("original_prototype_visual_schema");
        var resources = new Dictionary<uint, System.Text.Json.JsonElement>();
        foreach (var row in resourceDocument.RootElement.GetProperty("resources").EnumerateArray())
            if (!resources.TryAdd(row.GetProperty("Id").GetUInt32(), row)) throw new InvalidDataException("original_resource_duplicate");
        var manifests = new Dictionary<string, System.Text.Json.JsonElement>(StringComparer.Ordinal);
        foreach (var row in exportDocument.RootElement.GetProperty("models").EnumerateArray())
            if (!manifests.TryAdd(row.GetProperty("id").GetString() ?? "", row)) throw new InvalidDataException("original_export_duplicate");
        string? OriginalStaticPropPath(uint resourceId)
        {
            if (resourceId == 0 || !resources.TryGetValue(resourceId, out var prop)) return null;
            string name = prop.GetProperty("strFile").GetString() ?? "";
            if (!System.Text.RegularExpressions.Regex.IsMatch(name, "^[A-Za-z0-9_-]{1,128}$") ||
                prop.GetProperty("combination").ValueKind != System.Text.Json.JsonValueKind.Null ||
                prop.GetProperty("defaultSfx").ValueKind != System.Text.Json.JsonValueKind.Null ||
                prop.GetProperty("modelColour").GetUInt32() != 0 || prop.GetProperty("funcParam").GetInt32() != 0 ||
                prop.GetProperty("frames").ValueKind != System.Text.Json.JsonValueKind.Null ||
                !manifests.TryGetValue(name, out var exported) || exported.GetProperty("kind").GetString() != "weapon" ||
                exported.GetProperty("skin_count").GetInt32() != 0 || exported.GetProperty("animations").EnumerateObject().Any() ||
                exported.GetProperty("warnings").GetArrayLength() != 0 ||
                exported.GetProperty("scene").GetString() != "res://assets/characters/" + name + ".gltf") return null;
            return "res://assets/characters/" + name + ".gltf";
        }
        var catalog = new ConfiguredSourceModelCatalog();
        var identities = new HashSet<uint>();
        foreach (var prototype in root.GetProperty("prototypes").EnumerateArray())
        {
            uint id = prototype.GetProperty("charTypeId").GetUInt32(), model = prototype.GetProperty("modelId").GetUInt32();
            if (id == 0 || !identities.Add(id)) throw new InvalidDataException("original_prototype_duplicate_or_zero");
            catalog.SourceStatus[(id, model)] = "original_visual_structure_not_supported";
            if (model == 0) { catalog.SourceStatus[(id, model)] = "original_model_zero_no_body"; continue; }
            if (!resources.TryGetValue(model, out var resource)) { catalog.SourceStatus[(id, model)] = "original_resource_missing"; continue; }
            string name = resource.GetProperty("strFile").GetString() ?? "";
            if (name.Length == 0) { catalog.SourceStatus[(id, model)] = "original_resource_path_empty_not_hidden"; continue; }
            catalog.OriginalPairs.Add((id, model), name);
            if (Known.TryGetValue((id, model), out var known) && known != name) throw new InvalidDataException("original_existing_binding_conflict");
            // Unknown conversion or structure is a reported fallback, never an invented model.
            if (!System.Text.RegularExpressions.Regex.IsMatch(name, "^[A-Za-z0-9_-]{1,128}$") ||
                !manifests.TryGetValue(name, out var manifest) || manifest.GetProperty("scene").GetString() != "res://assets/characters/" + name + ".gltf") continue;
            if (!prototype.TryGetProperty("modelScale", out var scaleNode) || scaleNode.ValueKind != System.Text.Json.JsonValueKind.Number ||
                !scaleNode.TryGetSingle(out float scale) || !float.IsFinite(scale) || scale < 0)
            { catalog.SourceStatus[(id, model)] = "invalid_original_visual_scale"; continue; }
            if (scale == 0) { catalog.SourceStatus[(id, model)] = "original_zero_scale_no_visible_body"; continue; }
            uint left = prototype.GetProperty("weaponLModelId").GetUInt32(), right = prototype.GetProperty("weaponRModelId").GetUInt32();
            if (prototype.GetProperty("modelSfx").ValueKind != System.Text.Json.JsonValueKind.Null ||
                resource.GetProperty("defaultSfx").ValueKind != System.Text.Json.JsonValueKind.Null ||
                resource.GetProperty("combination").ValueKind != System.Text.Json.JsonValueKind.Null)
            { catalog.SourceStatus[(id, model)] = "original_sfx_or_combined_structure_not_supported"; continue; }
            var clips = manifest.GetProperty("animations");
            var roles = new Dictionary<string, string>(StringComparer.Ordinal);
            bool unsupportedClip = false;
            foreach (var clip in clips.EnumerateObject())
            {
                string path = clip.Value.GetProperty("source").GetString() ?? "";
                if (!path.StartsWith("Assets/Resources/", StringComparison.Ordinal) || !path.EndsWith(".anim", StringComparison.Ordinal)) { unsupportedClip = true; break; }
                string source = path[17..^5];
                if (!System.Text.RegularExpressions.Regex.IsMatch(source, "^[A-Za-z0-9_ -]{1,128}$") || !roles.TryAdd(clip.Name, source)) { unsupportedClip = true; break; }
            }
            if (unsupportedClip) continue;
            string? contract = (model, name) switch
            {
                (4052, "monster_10013") => "existing-static-woodstake",
                (4050, "monster_10011") => "existing-body-prop-1184",
                (4060, "monster_10021") => "existing-body-1185",
                (4343, "monster_10122") => "existing-body-prop-2009",
                (4177, "monster_10051") => "existing-body-props-2008",
                (1536, "monster_10189") => "existing-body-prop-2006",
                (1537, "monster_10190") => "existing-body-2007",
                (4099, "monster_10025") or (4100, "monster_10026") => "existing-rabbit",
                _ => null
            };
            bool isStatic = contract == "existing-static-woodstake";
            int sourceSkinCount = manifest.GetProperty("skin_count").GetInt32();
            if (manifest.GetProperty("kind").GetString() != (isStatic ? "static_prefab" : "skinned_prefab") ||
                (isStatic ? sourceSkinCount != 0 : sourceSkinCount < 1)) continue;
            var keys = roles.Keys.ToHashSet(StringComparer.Ordinal);
            bool fiveRoles = keys.IsSupersetOf(new[] { "idle", "run", "attack", "hurt", "death" });
            bool hasIdle = keys.Contains("idle");
            string? leftPath = OriginalStaticPropPath(left), rightPath = OriginalStaticPropPath(right);
            if (contract is null)
            {
                if (manifest.GetProperty("warnings").GetArrayLength() != 0 ||
                    clips.EnumerateObject().Any(clip => clip.Value.GetProperty("unmatched_paths").GetArrayLength() != 0)) continue;
                if (left != 0 || right != 0)
                {
                    if (!hasIdle || left != 0 && leftPath is null || right != 0 && rightPath is null)
                    { catalog.SourceStatus[(id, model)] = "original_source_props_structure_not_supported"; continue; }
                    contract = "body-source-props";
                }
                else if (fiveRoles) contract = "body-only-five-role";
                else if (hasIdle) contract = "body-available-roles";
                else continue;
            }
            if (isStatic ? roles.Count != 0 : contract is "npc-body-idle" or "body-available-roles" or "body-source-props" ? !hasIdle : !fiveRoles) continue;
            uint expectedLeft = contract == "existing-body-props-2008" ? 3083u : 0u;
            uint expectedRight = contract switch { "existing-body-prop-1184" => 3027u, "existing-body-prop-2009" => 4369u,
                "existing-body-props-2008" => 3082u, "existing-body-prop-2006" => 4410u, _ => 0u };
            if (contract != "body-source-props" && (left != expectedLeft || right != expectedRight)) continue;
            if (contract == "body-only-five-role" && clips.EnumerateObject().Any(clip =>
                (clip.Name is "idle" or "run" or "attack" or "hurt" or "death") && clip.Value.GetProperty("loop").GetBoolean() != (clip.Name is "idle" or "run"))) continue;
            bool passiveIdle = hasIdle && (left == 0 || leftPath is not null) && (right == 0 || rightPath is not null) &&
                clips.GetProperty("idle").GetProperty("loop").GetBoolean() &&
                resource.GetProperty("modelColour").GetUInt32() == 0 && resource.GetProperty("funcParam").GetInt32() == 0 &&
                resource.GetProperty("frames").ValueKind == System.Text.Json.JsonValueKind.Null;
            if (prototype.GetProperty("charFlags").GetProperty("isClientInvisible").GetBoolean())
            { catalog.SourceStatus[(id, model)] = "source_visibility_flag_requires_original_semantics"; continue; }
            if (contract == "npc-body-idle" && !passiveIdle) continue;
            var binding = new ConfiguredSourceModelBinding(model, name, contract,
                new System.Collections.ObjectModel.ReadOnlyDictionary<string, string>(roles),
                contract == "npc-body-idle" ? -1 : 0, contract == "npc-body-idle" ? -1 : 0, scale, left, right, sourceSkinCount)
                { LeftPropPath = leftPath, RightPropPath = rightPath, SourceRoleLoops = new System.Collections.ObjectModel.ReadOnlyDictionary<string, bool>(
                    roles.Keys.ToDictionary(role => role, role => clips.GetProperty(role).GetProperty("loop").GetBoolean(), StringComparer.Ordinal)) };
            // Shared asset paths can have multiple original prototype scales; scale is not path identity.
            if (catalog.Paths.TryGetValue(binding.ModelPath, out var previous) &&
                (previous.SourceSkinCount != binding.SourceSkinCount || previous.Roles.Count != roles.Count || previous.Roles.Any(role => !roles.TryGetValue(role.Key, out var value) || value != role.Value)))
                throw new InvalidDataException("original_shared_resource_contract_conflict");
            catalog.Paths[binding.ModelPath] = binding;
            catalog.Pairs.Add((id, model), binding);
            if (contract is "body-only-five-role" or "body-available-roles" or "body-source-props") catalog.CatalogBodyPaths.Add(binding.ModelPath);
            if (leftPath is not null) catalog.PropPaths.Add(leftPath);
            if (rightPath is not null) catalog.PropPaths.Add(rightPath);
            if (passiveIdle)
            {
                catalog.NpcPairs.Add((id, model), binding with { Contract = "npc-body-idle", SkinnedMeshCount = -1, RigidMeshCount = -1 });
                catalog.NpcPaths.Add(binding.ModelPath);
            }
            catalog.SourceStatus[(id, model)] = "supported_original_visual_structure";
        }
        return catalog;
    }
    private static string? ConfiguredCatalogResource(uint prototype, uint model) =>
        ConfiguredModels.Value.OriginalPairs.TryGetValue((prototype, model), out var resource) ? resource : null;
    internal static ConfiguredSourceModelBinding? ConfiguredCatalogBinding(NewConfiguredEntityPresentation row) => ConfiguredModels.Value.Match(row);
    internal static int ConfiguredOriginalSkinCount(string path) => ConfiguredModels.Value.Paths.TryGetValue(path, out var binding)
        ? binding.SourceSkinCount : throw new InvalidDataException("original_skin_contract_missing");
    internal static bool IsConfiguredCatalogBody(NewConfiguredEntityPresentation row) => ConfiguredCatalogBinding(row)?.Contract is "body-only-five-role" or "body-available-roles" or "body-source-props";
    private static bool IsConfiguredContractScope(NewConfiguredEntityPresentation row, string contract) => ConfiguredCatalogBinding(row)?.Contract == contract;
    private static bool DeclaresConfiguredCatalogBody(uint prototype, uint model) =>
        ConfiguredModels.Value.Pairs.TryGetValue((prototype, model), out var binding) && binding.Contract is "body-only-five-role" or "body-available-roles" or "body-source-props";
    internal static bool IsConfiguredCatalogBodyPath(string? path) => path is not null &&
        ConfiguredModels.Value.CatalogBodyPaths.Contains(path);
    internal static IReadOnlyList<string> ConfiguredOriginalRoleNames(string path) => ConfiguredModels.Value.Paths.TryGetValue(path, out var binding)
        ? binding.Roles.Keys.ToArray() : throw new InvalidDataException("original_role_contract_missing");
    private static string? ConfiguredCatalogRoleSource(string path, string role) =>
        ConfiguredModels.Value.CatalogBodyPaths.Contains(path) && ConfiguredModels.Value.Paths.TryGetValue(path, out var binding) && binding.Roles.TryGetValue(role, out var value) ? value : null;
    internal static int ConfiguredOriginalAnimationCount(string path) => ConfiguredModels.Value.Paths.TryGetValue(path, out var binding)
        ? binding.Roles.Count : throw new InvalidDataException("original_animation_contract_missing");
    internal static string OriginalVisualStatus(uint prototype, uint model) => ConfiguredModels.Value.SourceStatus.TryGetValue((prototype, model), out var reason)
        ? reason : "original_prototype_model_unknown";
    internal static bool IsOriginalNonRenderable(NewConfiguredEntityPresentation row) => OriginalVisualStatus(row.PrototypeId, row.ModelId) is
        "original_model_zero_no_body" or "original_zero_scale_no_visible_body";
    private static bool IsNpcOnlyOriginal(uint prototype, uint model) => ConfiguredModels.Value.Pairs.TryGetValue((prototype, model), out var binding) && binding.Contract == "npc-body-idle";
    internal static bool IsConfiguredNpcIdle(NewConfiguredEntityPresentation row) => ConfiguredCatalogBinding(row)?.Contract == "npc-body-idle";
    private static bool DeclaresConfiguredNpcIdle(uint prototype, uint model) =>
        ConfiguredModels.Value.NpcPairs.ContainsKey((prototype, model));
    internal static bool IsConfiguredNpcPropPath(string? path) => path is not null && ConfiguredModels.Value.PropPaths.Contains(path);
    internal static bool IsConfiguredNpcIdlePath(string? path) => path is not null &&
        ConfiguredModels.Value.NpcPaths.Contains(path);

}
