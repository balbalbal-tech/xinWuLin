using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.Wuchang;

// Independent original skill_sl_1008_m1. Null Ready scale preserves prefab root1/child.002.
public sealed class WuchangPresentationProfile
{
    public const string ClipName = "skill_sl_1008_m1", ProfilePath = "SkillVisual/Wuchang/Source/wuchang-m1.json";
    public const string ChannelSoundPath = "assets/audio/wcgfA.ogg", DamageSoundPath = "assets/audio/wcgfB.ogg";
    public const int ReadyDurationMilliseconds = 700;
    public const float ReadyScale = 1;
    public const double KeyExtent = .86666673, PlaybackDurationSeconds = 1;
    internal WuchangPresentationProfile() { }
    public static ZhanmoSourceData Load() => ZhanmoSourceData.ParseWuchang(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ProfilePath, default, 1_500_000));
    internal void Validate(JsonElement r)
    {
        if (r.GetProperty("Version").GetInt32()!=1 || r.GetProperty("GsRootId").GetInt32()!=28 || r.GetProperty("UnitySpellId").GetInt32()!=11041 ||
            r.GetProperty("AppearanceId").GetInt32()!=1011 || r.GetProperty("UnitySizeId").GetInt32()!=1 || r.GetProperty("Gender").GetString()!="male" ||
            r.GetProperty("Clip").GetString()!=ClipName || r.GetProperty("ModelPath").GetString()!=ZhanmoSourceData.MaleModelPath || r.GetProperty("SkeletonName").GetString()!="skeleton_m1" ||
            r.GetProperty("ClipKeyExtent").GetDouble()!=KeyExtent || r.GetProperty("PlaybackDurationSeconds").GetDouble()!=PlaybackDurationSeconds || r.GetProperty("SerializedClipStopTime").GetDouble()!=1 ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{0,600,266,0}) ||
            r.GetProperty("DefaultNominalCastOffsetMs").GetInt32()!=600 || r.GetProperty("DefaultNominalEndMs").GetInt32()!=866 ||
            r.GetProperty("OriginalSampleRate").GetDouble()!=30 || r.GetProperty("OriginalClipSettings").GetProperty("m_StartTime").GetDouble()!=0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble()!=1 || r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32()!=0 ||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0 || r.GetProperty("RuntimeStageOverrideVerified").GetBoolean())
            throw new InvalidDataException("wuchang_profile_identity");
    }
}
