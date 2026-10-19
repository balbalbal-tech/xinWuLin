using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.BladeBasic;

// Independent original act_d1_m1 for confirmed GS3/mobile11017. No local collision clock.
public sealed class BladeBasicPresentationProfile
{
    public const string ClipName = "act_d1_m1", ProfilePath = "SkillVisual/BladeBasic/Source/blade-basic-m1.json";
    public const string ChannelSoundPath = "assets/audio/dao.ogg", DamageSoundPath = "SkillVisual/SourceSingle/Source/yjpfqB.ogg";
    public const double KeyExtent = 1, PlaybackDurationSeconds = KeyExtent;
    internal BladeBasicPresentationProfile() { }
    public static ZhanmoSourceData Load() => ZhanmoSourceData.ParseBladeBasic(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ProfilePath, default, 1_500_000));
    internal void Validate(JsonElement r)
    {
        if (r.GetProperty("Version").GetInt32()!=1 || r.GetProperty("GsRootId").GetInt32()!=3 || r.GetProperty("UnitySpellId").GetInt32()!=11017 ||
            r.GetProperty("AppearanceId").GetInt32()!=1011 || r.GetProperty("UnitySizeId").GetInt32()!=1 || r.GetProperty("Gender").GetString()!="male" ||
            r.GetProperty("Clip").GetString()!=ClipName || r.GetProperty("ModelPath").GetString()!=ZhanmoSourceData.MaleModelPath || r.GetProperty("SkeletonName").GetString()!="skeleton_m1" ||
            r.GetProperty("ClipKeyExtent").GetDouble()!=KeyExtent || r.GetProperty("PlaybackDurationSeconds").GetDouble()!=PlaybackDurationSeconds || r.GetProperty("SerializedClipStopTime").GetDouble()!=1 ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{0,500,500,0}) ||
            r.GetProperty("DefaultNominalCastOffsetMs").GetInt32()!=500 || r.GetProperty("DefaultNominalEndMs").GetInt32()!=1000 ||
            r.GetProperty("OriginalSampleRate").GetDouble()!=30 || r.GetProperty("OriginalClipSettings").GetProperty("m_StartTime").GetDouble()!=0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble()!=1 || r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32()!=0 ||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0 || r.GetProperty("RuntimeStageOverrideVerified").GetBoolean())
            throw new InvalidDataException("blade_basic_profile_identity");
    }
}
