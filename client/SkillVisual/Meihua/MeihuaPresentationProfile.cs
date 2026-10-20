using Godot;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
using System.Text.Json;

namespace Jianxia2.Client.SkillVisual.Meihua;

// A finite visual capability for the NEW GS2374/Unity11063 one-primary entry.
// Original AOE and Recovery are recorded, not scheduled by this presentation.
public sealed class MeihuaPresentationProfile
{
    public const int GsRootId = 2374, SourceClientSkillId = 11063;
    public const string ClipName = "skill_sl_3004_m1";
    public const double KeyExtent = .70000005, SerializedClipStopTime = 1, PlaybackDurationSeconds = 1;
    public const int DefaultCastOffsetMilliseconds = 133, DefaultNominalEndMilliseconds = 699;
    public const string ProfilePath = "SkillVisual/Meihua/Source/meihua-m1.json";
        public const string DamageSoundPath = "assets/audio/wtq.ogg";
    public const string OriginalHit = "sfx_sl_skr3003_hit|1";
    public const string GoStatus = "original_empty_no_substitute";
    internal static IReadOnlyList<string> SourcePaths { get; } = Array.AsReadOnly(new[]
    {
        "Bip001",
        "Bip001/$youshou",
        "Bip001/$zuoshou",
        "Bip001/$wing",
        "Bip001/Bip001 Footsteps",
        "Bip001/Bip001 Pelvis",
        "Bip001/Bip001 Pelvis/Bip001 Spine",
        "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1",
        "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck",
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
        "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 Head",
        "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 Head/Bip001 HeadNub",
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
    });
    internal MeihuaPresentationProfile() { }
    public static ZhanmoSourceData Parse(byte[] bytes) => ZhanmoSourceData.ParseMeihua(bytes);
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
        ProfilePath, default, 1_500_000));
    internal void Validate(JsonElement r)
    {
        if (r.GetProperty("Version").GetInt32() != 1 || r.GetProperty("UnitySpellId").GetInt32() != SourceClientSkillId ||
            r.GetProperty("GsRootId").GetInt32() != GsRootId || r.GetProperty("AppearanceId").GetInt32() != 1011 ||
            r.GetProperty("UnitySizeId").GetInt32() != 1 || r.GetProperty("Gender").GetString() != "male" ||
            r.GetProperty("Clip").GetString() != ClipName || r.GetProperty("ModelPath").GetString() != ZhanmoSourceData.MaleModelPath ||
            r.GetProperty("SkeletonName").GetString() != "skeleton_m1" || r.GetProperty("ClipKeyExtent").GetDouble() != KeyExtent ||
            r.GetProperty("SerializedClipStopTime").GetDouble() != SerializedClipStopTime ||
            r.GetProperty("PlaybackDurationSeconds").GetDouble() != PlaybackDurationSeconds ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(v => v.GetInt32()).SequenceEqual(new[] { 0, 133, 566, 0 }) ||
            r.GetProperty("DefaultNominalCastOffsetMs").GetInt32() != DefaultCastOffsetMilliseconds ||
            r.GetProperty("DefaultNominalEndMs").GetInt32() != DefaultNominalEndMilliseconds ||
            r.GetProperty("AutoCastGoTimeMsSeparate").GetInt32() != 700 ||
            !r.GetProperty("OriginalDamageEffectIds").EnumerateArray().Select(v => v.GetInt32()).SequenceEqual(new[] { 150 }) ||
            !r.GetProperty("OriginalDamageDelayMilliseconds").EnumerateArray().Select(v => v.GetInt32()).SequenceEqual(new[] { 0 }) ||
            r.GetProperty("RuntimeStageOverrideVerified").GetBoolean() || r.GetProperty("OriginalGameplayRestored").GetBoolean() ||
            r.GetProperty("ChannelSoundKey").ValueKind != JsonValueKind.Null || r.GetProperty("DamageSoundKey").GetString() != "wtq" ||
            r.GetProperty("OriginalReady").ValueKind != JsonValueKind.Null || r.GetProperty("OriginalHit").GetString() != OriginalHit ||
            r.GetProperty("OriginalGo").ValueKind != JsonValueKind.Null || r.GetProperty("GoStatus").GetString() != GoStatus ||
            r.GetProperty("RecoveryEffectId").GetInt32() != 678 || r.GetProperty("RecoveryType").GetInt32() != 9 ||
            r.GetProperty("RecoveryArgs").GetString() != "0,0" || r.GetProperty("RecoveryExecuted").GetBoolean() ||
            r.GetProperty("OriginalSampleRate").GetInt32() != 30 || r.GetProperty("OriginalWrapMode").GetInt32() != 1 ||
            r.GetProperty("OriginalEvents").GetArrayLength() != 0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StartTime").GetDouble() != 0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble() != 1 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32() != 0)
            throw new InvalidDataException("meihua_profile_identity");
    }
}
