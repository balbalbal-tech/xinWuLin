using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.Jinzhong;

// Independent original skill_sl_1010_m1. Preserve the full1.9000001s key extent beyond serializedStop1.
public sealed class JinzhongPresentationProfile
{
    public const string ClipName = "skill_sl_1010_m1", ProfilePath = "SkillVisual/Jinzhong/Source/jinzhong-m1.json";
    public const string ChannelSoundPath = "assets/audio/jzzA.ogg";
    public const double KeyExtent = 1.9000001, PlaybackDurationSeconds = KeyExtent;
    internal JinzhongPresentationProfile() { }
    public static ZhanmoSourceData Load() => ZhanmoSourceData.ParseJinzhong(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ProfilePath, default, 1_500_000));
    internal void Validate(JsonElement r)
    {
        if (r.GetProperty("Version").GetInt32()!=1 || r.GetProperty("GsRootId").GetInt32()!=26 || r.GetProperty("UnitySpellId").GetInt32()!=11043 ||
            r.GetProperty("AppearanceId").GetInt32()!=1011 || r.GetProperty("UnitySizeId").GetInt32()!=1 || r.GetProperty("Gender").GetString()!="male" ||
            r.GetProperty("Clip").GetString()!=ClipName || r.GetProperty("ModelPath").GetString()!=ZhanmoSourceData.MaleModelPath || r.GetProperty("SkeletonName").GetString()!="skeleton_m1" ||
            r.GetProperty("ClipKeyExtent").GetDouble()!=KeyExtent || r.GetProperty("PlaybackDurationSeconds").GetDouble()!=PlaybackDurationSeconds || r.GetProperty("SerializedClipStopTime").GetDouble()!=1 ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{0,0,1533,366}) ||
            r.GetProperty("DefaultNominalCastOffsetMs").GetInt32()!=0 || r.GetProperty("DefaultNominalEndMs").GetInt32()!=1899 ||
            r.GetProperty("OriginalSampleRate").GetDouble()!=30 || r.GetProperty("OriginalClipSettings").GetProperty("m_StartTime").GetDouble()!=0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble()!=1 || r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32()!=0 ||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0 || r.GetProperty("RuntimeStageOverrideVerified").GetBoolean())
            throw new InvalidDataException("jinzhong_profile_identity");
    }
}
