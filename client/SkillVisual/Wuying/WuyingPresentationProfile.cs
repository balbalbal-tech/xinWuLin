using Godot;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
using System.Text.Json;

namespace Jianxia2.Client.SkillVisual.Wuying;

// A finite visual capability for the NEW GS42/Unity11076 one-primary entry.
// Original triple damage is recorded, not scheduled by this presentation.
public sealed class WuyingPresentationProfile
{
    public const int GsRootId = 42, SourceClientSkillId = 11076;
    public const string ClipName = "skill_sl_3013_m1";
    public const double KeyExtent = .70000005, SerializedClipStopTime = 1, PlaybackDurationSeconds = 1;
    public const int DefaultCastOffsetMilliseconds = 0, DefaultNominalEndMilliseconds = 699;
    public const string ProfilePath = "SkillVisual/Wuying/Source/wuying-m1.json";
    public const string ChannelSoundPath = "SkillVisual/Wuying/Source/wyjA.ogg";
    public const string DamageSoundPath = "SkillVisual/Wuying/Source/wyjB.ogg";
    public const string OriginalGo = "sfx_sl_skr3013_2sf|false|target;sfx_sl_skr3013_1sf|false|target";
    public const string GoStatus = "unresolved_shape19_null_sprite_and_missing_mesh_no_substitute";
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
    internal WuyingPresentationProfile() { }
    public static ZhanmoSourceData Parse(byte[] bytes) => ZhanmoSourceData.ParseWuying(bytes);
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
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(v => v.GetInt32()).SequenceEqual(new[] { 0, 0, 566, 133 }) ||
            r.GetProperty("DefaultNominalCastOffsetMs").GetInt32() != DefaultCastOffsetMilliseconds ||
            r.GetProperty("DefaultNominalEndMs").GetInt32() != DefaultNominalEndMilliseconds ||
            r.GetProperty("AutoCastGoTimeMsSeparate").GetInt32() != 700 ||
            !r.GetProperty("OriginalDamageEffectIds").EnumerateArray().Select(v => v.GetInt32()).SequenceEqual(new[] { 189, 201, 202 }) ||
            !r.GetProperty("OriginalDamageDelayMilliseconds").EnumerateArray().Select(v => v.GetInt32()).SequenceEqual(new[] { 0, 300, 600 }) ||
            r.GetProperty("RuntimeStageOverrideVerified").GetBoolean() || r.GetProperty("OriginalGameplayRestored").GetBoolean() ||
            r.GetProperty("ChannelSoundKey").GetString() != "wyjA" || r.GetProperty("DamageSoundKey").GetString() != "wyjB" ||
            r.GetProperty("OriginalReady").ValueKind != JsonValueKind.Null || r.GetProperty("OriginalHit").ValueKind != JsonValueKind.Null ||
            r.GetProperty("OriginalGo").GetString() != OriginalGo || r.GetProperty("GoStatus").GetString() != GoStatus ||
            r.GetProperty("OriginalSampleRate").GetInt32() != 30 || r.GetProperty("OriginalWrapMode").GetInt32() != 1 ||
            r.GetProperty("OriginalEvents").GetArrayLength() != 0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StartTime").GetDouble() != 0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble() != 1 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32() != 0)
            throw new InvalidDataException("wuying_profile_identity");
    }
}
