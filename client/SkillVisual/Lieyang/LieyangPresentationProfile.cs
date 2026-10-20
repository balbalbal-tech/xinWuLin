using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.Lieyang;

// Presentation descriptor only. Damage, two commits and resource ownership are not granted here.
public sealed class LieyangPresentationProfile
{
    public const int GsRootId = 1056, SourceClientSkillId = 11931;
    public const string ClipName = "skill_mj_01_m1", ProfilePath = "SkillVisual/Lieyang/Source/lieyang-m1.json";
    // SpellExhibitionMgr.PlayAudio runs at Channel. sizeId1 selects the first semicolon alternative.
    public const string ChannelSoundPath = "assets/audio/lyza.ogg";
    public const int ChannelLocalDelayMilliseconds = 0;
    public const double KeyExtent = .9333334, PlaybackDurationSeconds = 1;
    public const int FirstImpactOffsetMilliseconds = 333, SecondImpactOffsetMilliseconds = 599;
    public const string Coverage = "original_male1011_body_and_channel_lyza;Unity_Ready_Go_Hit_Missile_empty;GS442_not_dispatched;NEW_aggregated_qi_owner_cap3_initial1;slow_proc_missile_unexecuted";
    internal LieyangPresentationProfile() { }
    public static ZhanmoSourceData Parse(byte[] bytes) => ZhanmoSourceData.ParseLieyang(bytes);
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ProfilePath, default, 1_500_000));
    internal static IReadOnlyList<string> SourcePaths { get; } = Array.AsReadOnly(new[]
    {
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
    });
    internal void Validate(JsonElement r)
    {
        if (r.GetProperty("Version").GetInt32()!=1 || r.GetProperty("GsRootId").GetInt32()!=GsRootId || r.GetProperty("UnitySpellId").GetInt32()!=SourceClientSkillId ||
            r.GetProperty("AppearanceId").GetInt32()!=1011 || r.GetProperty("UnitySizeId").GetInt32()!=1 || r.GetProperty("Gender").GetString()!="male" ||
            r.GetProperty("Clip").GetString()!=ClipName || r.GetProperty("ModelPath").GetString()!=ZhanmoSourceData.MaleModelPath || r.GetProperty("SkeletonName").GetString()!="skeleton_m1" ||
            r.GetProperty("ClipKeyExtent").GetDouble()!=KeyExtent || r.GetProperty("PlaybackDurationSeconds").GetDouble()!=PlaybackDurationSeconds || r.GetProperty("SerializedClipStopTime").GetDouble()!=1 ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{0,333,266,333}) ||
            r.GetProperty("DefaultNominalCastOffsetMs").GetInt32()!=333 || r.GetProperty("DefaultNominalEndMs").GetInt32()!=932 ||
            r.GetProperty("OriginalSampleRate").GetDouble()!=30 || r.GetProperty("OriginalWrapMode").GetInt32()!=0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StartTime").GetDouble()!=0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble()!=1 || r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32()!=0 ||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0 || r.GetProperty("RuntimeStageOverrideVerified").GetBoolean())
            throw new InvalidDataException("lieyang_profile_identity");
    }
}
