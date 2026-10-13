using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;

namespace Jianxia2.Client.SkillVisual.SourceSingle;

public enum SourceSingleLayerStatus { Empty, Supported, Unresolved }
public enum SourceSingleEffectStage { Chant, Channel, Cast, Cleanup }
public enum SourceSinglePlaybackEndPolicy { ReleaseAtLastSourceKey }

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
    internal SourceSingleBodyVariant() { }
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

/// <summary>Finite compiled allowlist. New entries add reviewed data here; no external
/// JSON can register a skill, change a resource path, select scripts, or route Qilin NEW3.</summary>
public static class SourceSinglePresentationRegistry
{
    public static SourceSinglePresentationProfile Qiongtu { get; } = new()
    {
        RegistryKey = "qiongtu-m1", GsRootId = 2336, SourceClientSkillId = 11802, OriginalLevelId = 11820, OriginalCastId = 11802,
        OriginalEffectIds = Array.AsReadOnly(new[] { 1503 }), MinimumSkillLevel = 1, MaximumSkillLevel = 1,
        ExecutionKind = "test-proxy-single-impact", WeaponMask = 32, WeaponType = 5,
        DefaultStageDurationsMs = Array.AsReadOnly(new[] { 0, 166, 166, 266 }), FeedbackEffectStage = SourceSingleEffectStage.Cast,
        FeedbackOffsetMilliseconds = 166, AutoCastGoTimeMilliseconds = 833,
        DamageSoundKey = "qsgf", DamageSoundPath = "SkillVisual/SourceSingle/Source/qsgf.ogg",
        OriginalHitKey = "sfx_gb_skr2004_sf", OriginalHitSocketIndex = 0,
        ReadyStatus = SourceSingleLayerStatus.Empty, GoStatus = SourceSingleLayerStatus.Empty,
        HitStatus = SourceSingleLayerStatus.Unresolved, MissileStatus = SourceSingleLayerStatus.Empty,
        PlaybackEndPolicy = SourceSinglePlaybackEndPolicy.ReleaseAtLastSourceKey,
        Coverage = "original_qiongtu_m1_126_tracks_damage_qsgf_feedback166_NEW_single_proxy_original_hit_unresolved_no_substitute",
        Bodies = Array.AsReadOnly(new[] { new SourceSingleBodyVariant
        {
            AppearanceId = 1011, UnitySizeId = 1, Gender = "male", CurveIdentity = "skill_gb_2004", ClipName = "skill_gb_2004_m1",
            ProfilePath = "SkillVisual/SourceSingle/Source/qiongtu-m1.json", ModelPath = ZhanmoSourceData.MaleModelPath,
            SkeletonName = "skeleton_m1", KeyExtent = .8333334, SerializedStopTime = 1, PlaybackDurationSeconds = .8333334,
            // Complete original source path identity, including U+3000 U+E813 U+E811.
            // Do not normalize whitespace, transliterate, or bind a same-leaf replacement.
            SourcePaths = Array.AsReadOnly(new[] {
                "Bip001",
                "Bip001/$wing",
                "Bip001/$youshou",
                "Bip001/$zuoshou",
                "Bip001/Bip001 Footsteps",
                "Bip001/Bip001 Pelvis",
                "Bip001/Bip001 Pelvis/Bip001 Spine",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Thigh",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Thigh/Bip001 L Calf",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Thigh/Bip001 L Calf/Bip001 L Foot",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Thigh/Bip001 L Calf/Bip001 L Foot/Bip001 L Toe0",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Thigh/Bip001 L Calf/Bip001 L Foot/Bip001 L Toe0/Bip001 L Toe0Nub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Thigh",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Thigh/Bip001 R Calf",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Thigh/Bip001 R Calf/Bip001 R Foot",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Thigh/Bip001 R Calf/Bip001 R Foot/Bip001 R Toe0",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Thigh/Bip001 R Calf/Bip001 R Foot/Bip001 R Toe0/Bip001 R Toe0Nub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 Head",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 Head/Bip001 HeadNub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger0",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger0/Bip001 L Finger01",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger0/Bip001 L Finger01/Bip001 L Finger0Nub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger1",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger1/Bip001 L Finger11",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger1/Bip001 L Finger11/Bip001 L Finger1Nub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger0",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger0/Bip001 R Finger01",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger0/Bip001 R Finger01/Bip001 R Finger0Nub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger1",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger1/Bip001 R Finger11",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger1/Bip001 R Finger11/Bip001 R Finger1Nub",
                "　",
            })
        } })
    };
    public static SourceSinglePresentationProfile Miehun { get; } = new()
    {
        RegistryKey = "miehun-m1", GsRootId = 2451, SourceClientSkillId = 12076, OriginalLevelId = 12094, OriginalCastId = 12076,
        OriginalEffectIds = Array.AsReadOnly(new[] { 1988 }), MinimumSkillLevel = 1, MaximumSkillLevel = 1,
        ExecutionKind = "test-proxy-single-impact", WeaponMask = 2048, WeaponType = 11,
        DefaultStageDurationsMs = Array.AsReadOnly(new[] { 0, 400, 600, 0 }), FeedbackEffectStage = SourceSingleEffectStage.Cast,
        FeedbackOffsetMilliseconds = 400, AutoCastGoTimeMilliseconds = 1000,
        DamageSoundKey = "dgz", DamageSoundPath = "SkillVisual/SourceSingle/Source/dgz.ogg",
        OriginalHitKey = "sfx_mj_skr3003_01sf", OriginalHitSocketIndex = 0,
        ReadyStatus = SourceSingleLayerStatus.Empty, GoStatus = SourceSingleLayerStatus.Empty,
        HitStatus = SourceSingleLayerStatus.Unresolved, MissileStatus = SourceSingleLayerStatus.Empty,
        PlaybackEndPolicy = SourceSinglePlaybackEndPolicy.ReleaseAtLastSourceKey,
        Coverage = "original_miehun_m1_126_tracks_damage_dgz_feedback400_NEW_single_proxy_original_hit_unresolved_no_substitute",
        Bodies = Array.AsReadOnly(new[] { new SourceSingleBodyVariant
        {
            AppearanceId = 1011, UnitySizeId = 1, Gender = "male", CurveIdentity = "skill_mj_3003", ClipName = "skill_mj_3003_m1",
            ProfilePath = "SkillVisual/SourceSingle/Source/miehun-m1.json", ModelPath = ZhanmoSourceData.MaleModelPath,
            SkeletonName = "skeleton_m1", KeyExtent = 1, SerializedStopTime = 1, PlaybackDurationSeconds = 1,
            // Complete original source path identity, including U+3000 U+E813 U+E811.
            // Do not normalize whitespace, transliterate, or bind a same-leaf replacement.
            SourcePaths = Array.AsReadOnly(new[] {
                "Bip001",
                "Bip001/$wing",
                "Bip001/$youshou",
                "Bip001/$zuoshou",
                "Bip001/Bip001 Footsteps",
                "Bip001/Bip001 Pelvis",
                "Bip001/Bip001 Pelvis/Bip001 Spine",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Thigh",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Thigh/Bip001 L Calf",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Thigh/Bip001 L Calf/Bip001 L Foot",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Thigh/Bip001 L Calf/Bip001 L Foot/Bip001 L Toe0",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Thigh/Bip001 L Calf/Bip001 L Foot/Bip001 L Toe0/Bip001 L Toe0Nub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Thigh",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Thigh/Bip001 R Calf",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Thigh/Bip001 R Calf/Bip001 R Foot",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Thigh/Bip001 R Calf/Bip001 R Foot/Bip001 R Toe0",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Thigh/Bip001 R Calf/Bip001 R Foot/Bip001 R Toe0/Bip001 R Toe0Nub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 Head",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 Head/Bip001 HeadNub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger0",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger0/Bip001 L Finger01",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger0/Bip001 L Finger01/Bip001 L Finger0Nub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger1",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger1/Bip001 L Finger11",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger1/Bip001 L Finger11/Bip001 L Finger1Nub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger0",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger0/Bip001 R Finger01",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger0/Bip001 R Finger01/Bip001 R Finger0Nub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger1",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger1/Bip001 R Finger11",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger1/Bip001 R Finger11/Bip001 R Finger1Nub",
                "　",
            })
        } })
    };
    public static SourceSinglePresentationProfile Kuanglei { get; } = new()
    {
        RegistryKey = "kuanglei-m1", GsRootId = 2423, SourceClientSkillId = 11280, OriginalLevelId = 11280, OriginalCastId = 11280,
        OriginalEffectIds = Array.AsReadOnly(new[] { 453 }), MinimumSkillLevel = 1, MaximumSkillLevel = 1,
        ExecutionKind = "test-proxy-single-impact", WeaponMask = 64, WeaponType = 6,
        DefaultStageDurationsMs = Array.AsReadOnly(new[] { 0, 533, 400, 0 }), FeedbackEffectStage = SourceSingleEffectStage.Cast,
        FeedbackOffsetMilliseconds = 533, AutoCastGoTimeMilliseconds = 933,
        DamageSoundKey = "yjpfqB", DamageSoundPath = "SkillVisual/SourceSingle/Source/yjpfqB.ogg",
        OriginalHitKey = "sfx_ym_skr1001_hit", OriginalHitSocketIndex = 1,
        ReadyStatus = SourceSingleLayerStatus.Empty, GoStatus = SourceSingleLayerStatus.Empty,
        HitStatus = SourceSingleLayerStatus.Unresolved, MissileStatus = SourceSingleLayerStatus.Empty,
        PlaybackEndPolicy = SourceSinglePlaybackEndPolicy.ReleaseAtLastSourceKey,
        Coverage = "original_kuanglei_m1_123_tracks_damage_yjpfqB_feedback533_NEW_single_proxy_original_hit_unresolved_no_substitute",
        Bodies = Array.AsReadOnly(new[] { new SourceSingleBodyVariant
        {
            AppearanceId = 1011, UnitySizeId = 1, Gender = "male", CurveIdentity = "skill_ym_1003", ClipName = "skill_ym_1003_m1",
            ProfilePath = "SkillVisual/SourceSingle/Source/kuanglei-m1.json", ModelPath = ZhanmoSourceData.MaleModelPath,
            SkeletonName = "skeleton_m1", KeyExtent = 1.0666667, SerializedStopTime = 1, PlaybackDurationSeconds = 1.0666667,
            // Complete original 41-path skeleton identity; no added or same-leaf replacement paths.
            SourcePaths = Array.AsReadOnly(new[] {
                "Bip001",
                "Bip001/$wing",
                "Bip001/$youshou",
                "Bip001/$zuoshou",
                "Bip001/Bip001 Footsteps",
                "Bip001/Bip001 Pelvis",
                "Bip001/Bip001 Pelvis/Bip001 Spine",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Thigh",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Thigh/Bip001 L Calf",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Thigh/Bip001 L Calf/Bip001 L Foot",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Thigh/Bip001 L Calf/Bip001 L Foot/Bip001 L Toe0",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Thigh/Bip001 L Calf/Bip001 L Foot/Bip001 L Toe0/Bip001 L Toe0Nub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Thigh",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Thigh/Bip001 R Calf",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Thigh/Bip001 R Calf/Bip001 R Foot",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Thigh/Bip001 R Calf/Bip001 R Foot/Bip001 R Toe0",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Thigh/Bip001 R Calf/Bip001 R Foot/Bip001 R Toe0/Bip001 R Toe0Nub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 Head",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 Head/Bip001 HeadNub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger0",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger0/Bip001 L Finger01",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger0/Bip001 L Finger01/Bip001 L Finger0Nub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger1",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger1/Bip001 L Finger11",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/Bip001 L Finger1/Bip001 L Finger11/Bip001 L Finger1Nub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger0",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger0/Bip001 R Finger01",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger0/Bip001 R Finger01/Bip001 R Finger0Nub",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger1",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger1/Bip001 R Finger11",
                "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/Bip001 R Finger1/Bip001 R Finger11/Bip001 R Finger1Nub",
            })
        } })
    };
    public static IReadOnlyList<SourceSinglePresentationProfile> Entries { get; } = Array.AsReadOnly(new[] { Qiongtu, Miehun, Kuanglei });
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
