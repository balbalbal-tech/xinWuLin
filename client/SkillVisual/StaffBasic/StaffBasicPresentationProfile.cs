using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.StaffBasic;

// Independent original act_cz1_m1 for confirmed GS6/mobile11277. No local collision clock.
public sealed class StaffBasicPresentationProfile
{
    public const string ClipName = "act_cz1_m1", ProfilePath = "SkillVisual/StaffBasic/Source/staff-basic-m1.json";
    public const string DamageSoundPath = "SkillVisual/SourceSingle/Source/yjpfqB.ogg";
    public const double KeyExtent = 0.9333334, PlaybackDurationSeconds = 1;
    internal StaffBasicPresentationProfile() { }
    public static ZhanmoSourceData Load() => ZhanmoSourceData.ParseStaffBasic(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ProfilePath, default, 1_500_000));
    internal void Validate(JsonElement r)
    {
        if (r.GetProperty("Version").GetInt32()!=1 || r.GetProperty("GsRootId").GetInt32()!=6 || r.GetProperty("UnitySpellId").GetInt32()!=11277 ||
            r.GetProperty("AppearanceId").GetInt32()!=1011 || r.GetProperty("UnitySizeId").GetInt32()!=1 || r.GetProperty("Gender").GetString()!="male" ||
            r.GetProperty("Clip").GetString()!=ClipName || r.GetProperty("ModelPath").GetString()!=ZhanmoSourceData.MaleModelPath || r.GetProperty("SkeletonName").GetString()!="skeleton_m1" ||
            r.GetProperty("ClipKeyExtent").GetDouble()!=KeyExtent || r.GetProperty("PlaybackDurationSeconds").GetDouble()!=PlaybackDurationSeconds || r.GetProperty("SerializedClipStopTime").GetDouble()!=1 ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{0,500,433,0}) ||
            r.GetProperty("DefaultNominalCastOffsetMs").GetInt32()!=500 || r.GetProperty("DefaultNominalEndMs").GetInt32()!=933 ||
            r.GetProperty("OriginalSampleRate").GetDouble()!=30 || r.GetProperty("OriginalClipSettings").GetProperty("m_StartTime").GetDouble()!=0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble()!=1 || r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32()!=0 ||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0 || r.GetProperty("RuntimeStageOverrideVerified").GetBoolean())
            throw new InvalidDataException("staff_basic_profile_identity");
    }
}
