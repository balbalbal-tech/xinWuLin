using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;

namespace Jianxia2.Client.SkillVisual.SourceSingle;

public enum SourceSingleLayerStatus { Empty, Supported, Unresolved }
public enum SourceSingleEffectStage { Chant, Channel, Cast, Cleanup }
public enum SourceSingleChannelDisposition { Bind, ExcludeUnsupportedMesh, UseBasePose }
public sealed record SourceSingleChannelBinding(string Path, string Kind,
    SourceSingleChannelDisposition Disposition, string Evidence);
public enum SourceSinglePlaybackEndPolicy { ReleaseAtLastSourceKey, HoldLastKeyUntilPlaybackEnd }

/// <summary>A reviewed body/curve identity. Paths are original source skeleton paths,
/// not resource paths supplied by a response, Lua script, or arbitrary descriptor.</summary>
public sealed class SourceSingleBodyVariant
{
    public int AppearanceId { get; internal init; }
    public int UnitySizeId { get; internal init; }
    public string Gender { get; internal init; } = "";
    public string CurveIdentity { get; internal init; } = "";
    public string ClipName { get; internal init; } = "";
    public string ProfilePath { get; internal init; } = "";
    public string ModelPath { get; internal init; } = "";
    public string SkeletonName { get; internal init; } = "";
    public double KeyExtent { get; internal init; }
    public double SerializedStopTime { get; internal init; }
    public double PlaybackDurationSeconds { get; internal init; }
    public string ChannelSoundKey { get; internal init; } = "";
    public string ChannelSoundPath { get; internal init; } = "";
    public int ChannelLocalDelayMilliseconds { get; internal init; }
    public IReadOnlyList<string> SourcePaths { get; internal init; } = Array.Empty<string>();
    // Omitted means the original complete Position/Rotation/Scale layout.
    public IReadOnlyList<SourceSingleChannelBinding> ChannelBindings { get; internal init; } = Array.Empty<SourceSingleChannelBinding>();
    internal SourceSingleBodyVariant() { }

    internal void ValidateChannelBindings()
    {
        if (ChannelBindings.Count == 0) return;
        if (SourcePaths.Select(p => p.Split('/')[^1]).Distinct(StringComparer.Ordinal).Count() != SourcePaths.Count ||
            ChannelBindings.Any(x => x.Disposition != SourceSingleChannelDisposition.ExcludeUnsupportedMesh && !SourcePaths.Contains(x.Path, StringComparer.Ordinal)) ||
            ChannelBindings.Count > 768 ||
            ChannelBindings.Select(x => (x.Path, x.Kind)).Distinct().Count() != ChannelBindings.Count ||
            ChannelBindings.Any(x => x.Path.Length is < 1 or > 2048 ||
                x.Path.Split('/').Any(p => string.IsNullOrWhiteSpace(p) || p is "." or "..") ||
                x.Kind is not ("Position" or "Rotation" or "Scale") ||
                !Enum.IsDefined(x.Disposition) || string.IsNullOrWhiteSpace(x.Evidence)) ||
            SourcePaths.Any(path => !ChannelBindings
                .Where(x => x.Path == path && x.Disposition != SourceSingleChannelDisposition.ExcludeUnsupportedMesh)
                .Select(x => x.Kind).OrderBy(x => x, StringComparer.Ordinal)
                .SequenceEqual(new[] { "Position", "Rotation", "Scale" }, StringComparer.Ordinal)) ||
            !ChannelBindings.Where(x => x.Disposition != SourceSingleChannelDisposition.ExcludeUnsupportedMesh)
                .Select(x => x.Path).Distinct(StringComparer.Ordinal).OrderBy(x => x, StringComparer.Ordinal)
                .SequenceEqual(SourcePaths.OrderBy(x => x, StringComparer.Ordinal), StringComparer.Ordinal))
            throw new InvalidDataException("source_single_channel_bindings_invalid");
    }
}

/// <summary>Presentation capability only: it cannot authorize a learned skill, execute
/// gameplay, calculate HP, or select multi-target results. Callers admit Saved receipts first.</summary>
public sealed class SourceSinglePresentationProfile
{
    public string RegistryKey { get; internal init; } = "";
    public int GsRootId { get; internal init; }
    public int SourceClientSkillId { get; internal init; }
    public int OriginalLevelId { get; internal init; }
    public int OriginalCastId { get; internal init; }
    public IReadOnlyList<int> OriginalEffectIds { get; internal init; } = Array.Empty<int>();
    public int MinimumSkillLevel { get; internal init; }
    public int MaximumSkillLevel { get; internal init; }
    public string ExecutionKind { get; internal init; } = "";
    public int WeaponMask { get; internal init; }
    public int WeaponType { get; internal init; }
    public IReadOnlyList<int> DefaultStageDurationsMs { get; internal init; } = Array.Empty<int>();
    public SourceSingleEffectStage FeedbackEffectStage { get; internal init; }
    public int FeedbackOffsetMilliseconds { get; internal init; }
    public int OriginalCastOffsetMilliseconds => DefaultStageDurationsMs[0] + DefaultStageDurationsMs[1];
    public int ChannelOffsetMilliseconds => DefaultStageDurationsMs[0];
    public int ChannelLocalDelayMilliseconds => Bodies[0].ChannelLocalDelayMilliseconds;
    public int NominalEndMilliseconds => DefaultStageDurationsMs.Sum();
    public int AutoCastGoTimeMilliseconds { get; internal init; }
    public string ChannelSoundKey => Bodies[0].ChannelSoundKey;
    public string DamageSoundKey { get; internal init; } = "";
    public string DamageSoundPath { get; internal init; } = "";
    public string OriginalHitKey { get; internal init; } = "";
    public int OriginalHitSocketIndex { get; internal init; }
    public SourceSingleLayerStatus ReadyStatus { get; internal init; }
    public SourceSingleLayerStatus GoStatus { get; internal init; }
    public SourceSingleLayerStatus HitStatus { get; internal init; }
    public SourceSingleLayerStatus MissileStatus { get; internal init; }
    public SourceSinglePlaybackEndPolicy PlaybackEndPolicy { get; internal init; }
    public string Coverage { get; internal init; } = "";
    public IReadOnlyList<SourceSingleBodyVariant> Bodies { get; internal init; } = Array.Empty<SourceSingleBodyVariant>();
    internal SourceSinglePresentationProfile() { }

    public bool SupportsSkillLevel(int level) => level >= MinimumSkillLevel && level <= MaximumSkillLevel;

    // Preserve every source key at 1x speed. Holding only extends the terminal pose;
    // it never truncates keys or time-warps the animation to a gameplay stage clock.
    internal bool SupportsPlayback(SourceSingleBodyVariant body)
    {
        if (!double.IsFinite(body.KeyExtent) || body.KeyExtent is <= 0 or > 60 ||
            !double.IsFinite(body.PlaybackDurationSeconds) || body.PlaybackDurationSeconds is <= 0 or > 60)
            return false;
        return PlaybackEndPolicy switch
        {
            SourceSinglePlaybackEndPolicy.ReleaseAtLastSourceKey => body.PlaybackDurationSeconds == body.KeyExtent,
            SourceSinglePlaybackEndPolicy.HoldLastKeyUntilPlaybackEnd => body.PlaybackDurationSeconds >= body.KeyExtent,
            _ => false
        };
    }

    public bool TryGetBody(int appearanceId, out SourceSingleBodyVariant body)
    {
        body = Bodies.FirstOrDefault(b => b.AppearanceId == appearanceId)!;
        return body is not null;
    }
    public bool TryGetBody(string modelPath, out SourceSingleBodyVariant body)
    {
        body = Bodies.FirstOrDefault(b => string.Equals(b.ModelPath, modelPath, StringComparison.Ordinal))!;
        return body is not null;
    }
    internal SourceSingleBodyVariant RequireBody(int appearanceId)
    {
        if (!SourceSinglePresentationRegistry.IsRegistered(this) || !TryGetBody(appearanceId, out var body))
            throw new InvalidDataException("source_single_unregistered_or_unsupported_body");
        return body;
    }
    public ZhanmoSourceData Parse(byte[] bytes, int appearanceId = 1011) => ZhanmoSourceData.ParseSourceSingle(bytes, this, appearanceId);
    public ZhanmoSourceData Load(int appearanceId = 1011)
    {
        var body = RequireBody(appearanceId);
        return Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), body.ProfilePath, default, 1_500_000), appearanceId);
    }
    public byte[]? LoadChannelSound(int appearanceId = 1011)
    {
        var body = RequireBody(appearanceId);
        return body.ChannelSoundKey.Length == 0 ? null : AssetFile.Read(ProjectSettings.GlobalizePath("res://"), body.ChannelSoundPath, default, 1_048_576);
    }
    public byte[]? LoadDamageSound()
    {
        if (!SourceSinglePresentationRegistry.IsRegistered(this)) throw new InvalidDataException("source_single_unregistered_profile");
        return DamageSoundKey.Length == 0 ? null : AssetFile.Read(ProjectSettings.GlobalizePath("res://"), DamageSoundPath, default, 1_048_576);
    }

    internal void Validate(JsonElement r, SourceSingleBodyVariant body)
    {
        if (r.GetProperty("Version").GetInt32() != 1 || r.GetProperty("ResearchOnly").GetBoolean() ||
            r.GetProperty("OriginalGameplayRestored").GetBoolean() || r.GetProperty("RuntimeStageOverrideVerified").GetBoolean() ||
            r.GetProperty("RegistryKey").GetString() != RegistryKey || r.GetProperty("GsRootId").GetInt32() != GsRootId ||
            r.GetProperty("SourceClientSkillId").GetInt32() != SourceClientSkillId || r.GetProperty("OriginalLevelId").GetInt32() != OriginalLevelId ||
            r.GetProperty("OriginalCastId").GetInt32() != OriginalCastId ||
            !r.GetProperty("OriginalEffectIds").EnumerateArray().Select(x => x.GetInt32()).SequenceEqual(OriginalEffectIds) ||
            r.GetProperty("MinimumSkillLevel").GetInt32() != MinimumSkillLevel || r.GetProperty("MaximumSkillLevel").GetInt32() != MaximumSkillLevel ||
            r.GetProperty("ExecutionKind").GetString() != ExecutionKind || r.GetProperty("WeaponMask").GetInt32() != WeaponMask ||
            r.GetProperty("WeaponType").GetInt32() != WeaponType || r.GetProperty("AppearanceId").GetInt32() != body.AppearanceId ||
            r.GetProperty("UnitySizeId").GetInt32() != body.UnitySizeId || r.GetProperty("Gender").GetString() != body.Gender ||
            r.GetProperty("CurveIdentity").GetString() != body.CurveIdentity || r.GetProperty("Clip").GetString() != body.ClipName ||
            r.GetProperty("ModelPath").GetString() != body.ModelPath || r.GetProperty("SkeletonName").GetString() != body.SkeletonName ||
            r.GetProperty("ClipKeyExtent").GetDouble() != body.KeyExtent || r.GetProperty("SerializedClipStopTime").GetDouble() != body.SerializedStopTime ||
            r.GetProperty("PlaybackDurationSeconds").GetDouble() != body.PlaybackDurationSeconds ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x => x.GetInt32()).SequenceEqual(DefaultStageDurationsMs) ||
            r.GetProperty("FeedbackEffectStage").GetString() != FeedbackEffectStage.ToString() ||
            r.GetProperty("FeedbackOffsetMilliseconds").GetInt32() != FeedbackOffsetMilliseconds ||
            r.GetProperty("OriginalCastOffsetMilliseconds").GetInt32() != OriginalCastOffsetMilliseconds ||
            r.GetProperty("CastOffsetMs").GetInt32() != OriginalCastOffsetMilliseconds || r.GetProperty("NominalEndMs").GetInt32() != NominalEndMilliseconds ||
            r.GetProperty("AutoCastGoTimeMsSeparate").GetInt32() != AutoCastGoTimeMilliseconds ||
            r.GetProperty("ChannelOffsetMs").GetInt32() != ChannelOffsetMilliseconds ||
            r.GetProperty("ChannelLocalDelayMs").GetInt32() != body.ChannelLocalDelayMilliseconds ||
            r.GetProperty("ChannelSoundKey").GetString() != body.ChannelSoundKey || r.GetProperty("DamageSoundKey").GetString() != DamageSoundKey ||
            r.GetProperty("OriginalHitKey").GetString() != OriginalHitKey || r.GetProperty("OriginalHitSocketIndex").GetInt32() != OriginalHitSocketIndex ||
            r.GetProperty("ReadyStatus").GetString() != ReadyStatus.ToString() || r.GetProperty("GoStatus").GetString() != GoStatus.ToString() ||
            r.GetProperty("HitStatus").GetString() != HitStatus.ToString() || r.GetProperty("MissileStatus").GetString() != MissileStatus.ToString() ||
            r.GetProperty("PlaybackEndPolicy").GetString() != PlaybackEndPolicy.ToString() || r.GetProperty("OriginalSampleRate").GetInt32() != 30 ||
            r.GetProperty("OriginalEvents").GetArrayLength() != 0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StartTime").GetDouble() != 0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble() != body.SerializedStopTime ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32() != 0)
            throw new InvalidDataException("source_single_profile_identity");
    }
}

/// <summary>Local packaged presentation registry. Configuration does not grant gameplay
/// execution or restore unsupported effect layers. No network response can register profiles.</summary>
public static class SourceSinglePresentationRegistry
{
    public static IReadOnlyList<SourceSinglePresentationProfile> Entries { get; } = SourceSinglePresentationConfiguration.Load();
    // Compatibility accessors for existing probes; new entries need configuration only.
    public static SourceSinglePresentationProfile Qiongtu => Entries.Single(p => p.RegistryKey == "qiongtu-m1");
    public static SourceSinglePresentationProfile Miehun => Entries.Single(p => p.RegistryKey == "miehun-m1");
    public static SourceSinglePresentationProfile Kuanglei => Entries.Single(p => p.RegistryKey == "kuanglei-m1");
    internal static bool IsRegistered(SourceSinglePresentationProfile profile) => Entries.Any(entry => ReferenceEquals(entry, profile));
    public static bool TryGet(int gsRootId, out SourceSinglePresentationProfile profile)
    {
        profile = Entries.FirstOrDefault(entry => entry.GsRootId == gsRootId)!;
        return profile is not null;
    }
    public static bool TryGet(int gsRootId, int sourceClientSkillId, out SourceSinglePresentationProfile profile)
    {
        profile = Entries.FirstOrDefault(entry => entry.GsRootId == gsRootId && entry.SourceClientSkillId == sourceClientSkillId)!;
        return profile is not null;
    }
}
