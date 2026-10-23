using System.Text.Json;

namespace Jianxia2.Client.SkillVisual.SourceSingle;

/// <summary>Local packaged presentation data. No response or script may register a profile.</summary>
internal static class SourceSinglePresentationConfiguration
{
    internal const string ResourceName = "Jianxia2.Client.SourceSinglePresentation.v1.json";
    internal static IReadOnlyList<SourceSinglePresentationProfile> Load()
    {
        using var stream = typeof(SourceSinglePresentationConfiguration).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidDataException("source_single_configuration_missing");
        using var document = JsonDocument.Parse(stream);
        var root = document.RootElement;
        if (root.GetProperty("SchemaVersion").GetInt32() != 1 ||
            root.GetProperty("Purpose").GetString() != "source-single-presentation-only-no-gameplay-authority")
            throw new InvalidDataException("source_single_configuration_schema");
        var profiles = root.GetProperty("Profiles").EnumerateArray().Select(ReadProfile).ToArray();
        var keys = new HashSet<string>(StringComparer.Ordinal);
        var ids = new HashSet<int>();
        foreach (var profile in profiles)
        {
            Validate(profile);
            if (!keys.Add(profile.RegistryKey) || !ids.Add(profile.GsRootId))
                throw new InvalidDataException("source_single_configuration_duplicate");
        }
        return Array.AsReadOnly(profiles);
    }

    private static SourceSinglePresentationProfile ReadProfile(JsonElement r) => new()
    {
        RegistryKey = r.GetProperty("RegistryKey").GetString() ?? throw new InvalidDataException("source_single_null_string"),
        GsRootId = r.GetProperty("GsRootId").GetInt32(),
        SourceClientSkillId = r.GetProperty("SourceClientSkillId").GetInt32(),
        OriginalLevelId = r.GetProperty("OriginalLevelId").GetInt32(),
        OriginalCastId = r.GetProperty("OriginalCastId").GetInt32(),
        MinimumSkillLevel = r.GetProperty("MinimumSkillLevel").GetInt32(),
        MaximumSkillLevel = r.GetProperty("MaximumSkillLevel").GetInt32(),
        ExecutionKind = r.GetProperty("ExecutionKind").GetString() ?? throw new InvalidDataException("source_single_null_string"),
        WeaponMask = r.GetProperty("WeaponMask").GetInt32(),
        WeaponType = r.GetProperty("WeaponType").GetInt32(),
        FeedbackEffectStage = ReadEnum<SourceSingleEffectStage>(r.GetProperty("FeedbackEffectStage")),
        FeedbackOffsetMilliseconds = r.GetProperty("FeedbackOffsetMilliseconds").GetInt32(),
        AutoCastGoTimeMilliseconds = r.GetProperty("AutoCastGoTimeMilliseconds").GetInt32(),
        DamageSoundKey = r.GetProperty("DamageSoundKey").GetString() ?? throw new InvalidDataException("source_single_null_string"),
        DamageSoundPath = r.GetProperty("DamageSoundPath").GetString() ?? throw new InvalidDataException("source_single_null_string"),
        OriginalHitKey = r.GetProperty("OriginalHitKey").GetString() ?? throw new InvalidDataException("source_single_null_string"),
        OriginalHitSocketIndex = r.GetProperty("OriginalHitSocketIndex").GetInt32(),
        ReadyStatus = ReadEnum<SourceSingleLayerStatus>(r.GetProperty("ReadyStatus")),
        GoStatus = ReadEnum<SourceSingleLayerStatus>(r.GetProperty("GoStatus")),
        HitStatus = ReadEnum<SourceSingleLayerStatus>(r.GetProperty("HitStatus")),
        MissileStatus = ReadEnum<SourceSingleLayerStatus>(r.GetProperty("MissileStatus")),
        PlaybackEndPolicy = ReadEnum<SourceSinglePlaybackEndPolicy>(r.GetProperty("PlaybackEndPolicy")),
        Coverage = r.GetProperty("Coverage").GetString() ?? throw new InvalidDataException("source_single_null_string"),
        OriginalEffectIds = Array.AsReadOnly(r.GetProperty("OriginalEffectIds").EnumerateArray().Select(x => x.GetInt32()).ToArray()),
        DefaultStageDurationsMs = Array.AsReadOnly(r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x => x.GetInt32()).ToArray()),
        Bodies = Array.AsReadOnly(r.GetProperty("Bodies").EnumerateArray().Select(ReadBody).ToArray()),
    };

    private static SourceSingleBodyVariant ReadBody(JsonElement r) => new()
    {
        AppearanceId = r.GetProperty("AppearanceId").GetInt32(),
        UnitySizeId = r.GetProperty("UnitySizeId").GetInt32(),
        Gender = r.GetProperty("Gender").GetString() ?? throw new InvalidDataException("source_single_null_string"),
        CurveIdentity = r.GetProperty("CurveIdentity").GetString() ?? throw new InvalidDataException("source_single_null_string"),
        ClipName = r.GetProperty("ClipName").GetString() ?? throw new InvalidDataException("source_single_null_string"),
        ProfilePath = r.GetProperty("ProfilePath").GetString() ?? throw new InvalidDataException("source_single_null_string"),
        ModelPath = r.GetProperty("ModelPath").GetString() ?? throw new InvalidDataException("source_single_null_string"),
        SkeletonName = r.GetProperty("SkeletonName").GetString() ?? throw new InvalidDataException("source_single_null_string"),
        KeyExtent = r.GetProperty("KeyExtent").GetDouble(),
        SerializedStopTime = r.GetProperty("SerializedStopTime").GetDouble(),
        PlaybackDurationSeconds = r.GetProperty("PlaybackDurationSeconds").GetDouble(),
        ChannelBindings = ReadChannelBindings(r),
        SourcePaths = Array.AsReadOnly(r.GetProperty("SourcePaths").EnumerateArray().Select(x => x.GetString() ?? throw new InvalidDataException("source_single_null_path")).ToArray()),
        ChannelSoundKey = r.GetProperty("ChannelSoundKey").GetString() ?? throw new InvalidDataException("source_single_null_string"),
        ChannelSoundPath = r.GetProperty("ChannelSoundPath").GetString() ?? throw new InvalidDataException("source_single_null_string"),
        ChannelLocalDelayMilliseconds = r.GetProperty("ChannelLocalDelayMilliseconds").GetInt32(),
    };

    private static IReadOnlyList<SourceSingleChannelBinding> ReadChannelBindings(JsonElement body)
    {
        if (!body.TryGetProperty("ChannelBindings", out var rows)) return Array.Empty<SourceSingleChannelBinding>();
        if (rows.ValueKind != JsonValueKind.Array || rows.GetArrayLength() is < 1 or > 768)
            throw new InvalidDataException("source_single_channel_bindings_shape");
        return Array.AsReadOnly(rows.EnumerateArray().Select(r =>
        {
            var fields = r.EnumerateObject().Select(p => p.Name).OrderBy(x => x, StringComparer.Ordinal).ToArray();
            if (!fields.SequenceEqual(new[] { "Disposition", "Evidence", "Kind", "Path" }, StringComparer.Ordinal))
                throw new InvalidDataException("source_single_channel_binding_fields");
            return new SourceSingleChannelBinding(r.GetProperty("Path").GetString() ?? "",
                r.GetProperty("Kind").GetString() ?? "", ReadEnum<SourceSingleChannelDisposition>(r.GetProperty("Disposition")),
                r.GetProperty("Evidence").GetString() ?? "");
        }).ToArray());
    }

    private static T ReadEnum<T>(JsonElement value) where T : struct, Enum
    {
        string? name = value.GetString();
        if (name is null || !Enum.GetNames<T>().Contains(name, StringComparer.Ordinal))
            throw new InvalidDataException("source_single_configuration_enum");
        return Enum.Parse<T>(name);
    }

    private static bool LocalPath(string path, string prefix, string suffix) =>
        path.StartsWith(prefix, StringComparison.Ordinal) && path.EndsWith(suffix, StringComparison.Ordinal) &&
        !path.Contains("..", StringComparison.Ordinal) && !path.Contains('\\') && !path.Contains('\0');

    private static bool ValidSound(string key, string path) => key.Length == 0
        ? path.Length == 0 : LocalPath(path, "SkillVisual/", ".ogg");

    private static void Validate(SourceSinglePresentationProfile p)
    {
        if (string.IsNullOrWhiteSpace(p.RegistryKey) || p.GsRootId <= 0 || p.SourceClientSkillId <= 0 ||
            p.OriginalLevelId <= 0 || p.OriginalCastId <= 0 || p.OriginalEffectIds.Any(x => x <= 0) ||
            p.MinimumSkillLevel <= 0 || p.MaximumSkillLevel < p.MinimumSkillLevel ||
            p.ExecutionKind != "test-proxy-single-impact" || p.WeaponMask < 0 || p.WeaponType < 0 ||
            p.DefaultStageDurationsMs.Count != 4 || p.DefaultStageDurationsMs.Any(x => x < 0 || x > 60000) ||
            p.NominalEndMilliseconds <= 0 || p.FeedbackOffsetMilliseconds < 0 ||
            p.FeedbackOffsetMilliseconds > p.NominalEndMilliseconds || p.AutoCastGoTimeMilliseconds < 0 ||
            p.OriginalHitSocketIndex < 0 || p.Bodies.Count == 0 || string.IsNullOrEmpty(p.Coverage) ||
            !ValidSound(p.DamageSoundKey, p.DamageSoundPath))
            throw new InvalidDataException("source_single_configuration_invalid");
        // This player has no generic Ready/Go/Hit/Missile renderer. A JSON row cannot invent it.
        if (new[] { p.ReadyStatus, p.GoStatus, p.HitStatus, p.MissileStatus }.Contains(SourceSingleLayerStatus.Supported))
            throw new InvalidDataException("source_single_configuration_renderer_unsupported");
        var appearances = new HashSet<int>();
        var models = new HashSet<string>(StringComparer.Ordinal);
        foreach (var b in p.Bodies)
        {
            b.ValidateChannelBindings();
            if (b.AppearanceId <= 0 || b.UnitySizeId <= 0 || string.IsNullOrEmpty(b.Gender) ||
                string.IsNullOrEmpty(b.CurveIdentity) || string.IsNullOrEmpty(b.ClipName) ||
                string.IsNullOrEmpty(b.SkeletonName) || !double.IsFinite(b.KeyExtent) || b.KeyExtent <= 0 ||
                !double.IsFinite(b.SerializedStopTime) || b.SerializedStopTime <= 0 ||
                !double.IsFinite(b.PlaybackDurationSeconds) || b.PlaybackDurationSeconds <= 0 || !p.SupportsPlayback(b) ||
                !LocalPath(b.ProfilePath, "SkillVisual/", ".json") ||
                !LocalPath(b.ModelPath, "res://assets/characters/", ".gltf") ||
                !ValidSound(b.ChannelSoundKey, b.ChannelSoundPath) || b.ChannelLocalDelayMilliseconds < 0 ||
                b.SourcePaths.Count == 0 || b.SourcePaths.Any(string.IsNullOrEmpty) ||
                b.SourcePaths.Distinct(StringComparer.Ordinal).Count() != b.SourcePaths.Count ||
                !appearances.Add(b.AppearanceId) || !models.Add(b.ModelPath))
                throw new InvalidDataException("source_single_configuration_body_invalid");
        }
    }
}
