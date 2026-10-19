using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.Damo;

// Independent original skill_sl_1006_m1. Preserve the full1.3000001s key extent beyond serializedStop1.
public sealed class DamoPresentationProfile
{
    public const string ClipName = "skill_sl_1006_m1", ProfilePath = "SkillVisual/Damo/Source/damo-m1.json";
    public const string ChannelSoundPath = "assets/audio/dmwjA.ogg", DamageSoundPath = "assets/audio/dmwjB.ogg";
    public const int ReadyDurationMilliseconds = 1300;
    public const float ReadyScale = .8f;
    public const double KeyExtent = 1.3000001, PlaybackDurationSeconds = KeyExtent;
    internal DamoPresentationProfile() { }
    public static ZhanmoSourceData Load() => ZhanmoSourceData.ParseDamo(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ProfilePath, default, 1_500_000));
    internal void Validate(JsonElement r)
    {
        if (r.GetProperty("Version").GetInt32()!=1 || r.GetProperty("GsRootId").GetInt32()!=31 || r.GetProperty("UnitySpellId").GetInt32()!=11038 ||
            r.GetProperty("AppearanceId").GetInt32()!=1011 || r.GetProperty("UnitySizeId").GetInt32()!=1 || r.GetProperty("Gender").GetString()!="male" ||
            r.GetProperty("Clip").GetString()!=ClipName || r.GetProperty("ModelPath").GetString()!=ZhanmoSourceData.MaleModelPath || r.GetProperty("SkeletonName").GetString()!="skeleton_m1" ||
            r.GetProperty("ClipKeyExtent").GetDouble()!=KeyExtent || r.GetProperty("PlaybackDurationSeconds").GetDouble()!=PlaybackDurationSeconds || r.GetProperty("SerializedClipStopTime").GetDouble()!=1 ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{0,466,400,433}) ||
            r.GetProperty("DefaultNominalCastOffsetMs").GetInt32()!=466 || r.GetProperty("DefaultNominalEndMs").GetInt32()!=1299 ||
            r.GetProperty("OriginalSampleRate").GetDouble()!=30 || r.GetProperty("OriginalClipSettings").GetProperty("m_StartTime").GetDouble()!=0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble()!=1 || r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32()!=0 ||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0 || r.GetProperty("RuntimeStageOverrideVerified").GetBoolean())
            throw new InvalidDataException("damo_profile_identity");
    }
}
