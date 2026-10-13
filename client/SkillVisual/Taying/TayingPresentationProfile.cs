using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.Taying;

// Exact original m1 source only. 123/123 channels bind to the1011 skeleton.
// Original default stage evidence is not a reconstruction of Lua, cast speed or area geometry.
public sealed class TayingPresentationProfile
{
    public const int GsRootId = 2440, SourceClientSkillId = 11393, OriginalLevelId = 11393, OriginalCastId = 11393, OriginalAttackEffectId = 838, OriginalReferenceAuraEffectId = 839;
    public const int WeaponMask = 2048, WeaponType = 11;
    public const int FeedbackOffsetMilliseconds = 966, ChannelOffsetMilliseconds = 866, OriginalCastOffsetMilliseconds = 966;
    public const int NominalEndMilliseconds = 999, AutoCastGoTimeMilliseconds = 1000;
    // Feedback uses both original effects at Cast966ms; Channel866ms dispatches only the original sound.
    public const double KeyExtent = 1, SerializedStopTime = 1, PlaybackDurationSeconds = KeyExtent;
    public const string ClipName = "skill_5d_2001_m1";
    public const string ProfilePath = "SkillVisual/Taying/Source/taying-m1.json";
    public const string ChannelSoundKey = "wgstA", ChannelSoundPath = "SkillVisual/Taying/Source/wgstA.ogg";
    public const int ChannelSoundBytes = 75158;
    public const int OriginalReferenceScriptId = 213, ChannelSoundSampleRate = 44100, ChannelSoundGranuleFrames = 59584;
    public const double ChannelSoundDurationSeconds = (double)ChannelSoundGranuleFrames / ChannelSoundSampleRate;
    public const double NominalAudioEndMilliseconds = ChannelOffsetMilliseconds + ChannelSoundDurationSeconds * 1000;
    public const string ProfileSha256 = "b34a067b6c44cc5f1b33cb5f76fea659051f1dcff083d8a11e1851eca7d70449";
    public const string ChannelSoundSha256 = "25c7df0c56c532b11094c5d430cc61b701e577cab99daaf1c55e5b81d36e12db";
    internal const string Coverage = "original_taying_m1_chant123_channel866_feedback966_root_fx_empty_NEW_single_impact_proxy_Sector_ReferenceScript213_unresolved";
    internal TayingPresentationProfile() { }
    // Source hashes/byte counts are development evidence, not runtime resource locks.
    public static ZhanmoSourceData Parse(byte[] bytes)
    {
        return ZhanmoSourceData.ParseTaying(bytes);
    }
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ProfilePath, default, 1_500_000));
    public static byte[] LoadChannelSound()
    {
        var bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ChannelSoundPath, default, 1_048_576);
        return bytes;
    }
    internal void Validate(JsonElement r)
    {
        if (r.GetProperty("Version").GetInt32()!=1 || r.GetProperty("ResearchOnly").GetBoolean() || r.GetProperty("OriginalGameplayRestored").GetBoolean() || r.GetProperty("GsRootId").GetInt32()!=GsRootId ||
            r.GetProperty("SourceClientSkillId").GetInt32()!=SourceClientSkillId || r.GetProperty("OriginalLevelId").GetInt32()!=OriginalLevelId ||
            r.GetProperty("OriginalCastId").GetInt32()!=OriginalCastId || !r.GetProperty("OriginalEffectIds").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{838,839}) ||
            r.GetProperty("AppearanceId").GetInt32()!=1011 || r.GetProperty("UnitySizeId").GetInt32()!=1 || r.GetProperty("Gender").GetString()!="male" ||
            r.GetProperty("Clip").GetString()!=ClipName || r.GetProperty("ModelPath").GetString()!=ZhanmoSourceData.MaleModelPath ||
            r.GetProperty("SkeletonName").GetString()!="skeleton_m1" || r.GetProperty("ClipKeyExtent").GetDouble()!=KeyExtent ||
            r.GetProperty("PlaybackDurationSeconds").GetDouble()!=KeyExtent || r.GetProperty("SerializedClipStopTime").GetDouble()!=SerializedStopTime ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{866,100,33,0}) ||
            r.GetProperty("OriginalCastOffsetMilliseconds").GetInt32()!=966 || r.GetProperty("FeedbackOffsetMilliseconds").GetInt32()!=966 || r.GetProperty("CastOffsetMs").GetInt32()!=966 || r.GetProperty("NominalEndMs").GetInt32()!=999 ||
            r.GetProperty("AutoCastGoTimeMsSeparate").GetInt32()!=1000 || r.GetProperty("ChannelOffsetMs").GetInt32()!=866 ||
            r.GetProperty("ChannelLocalDelayMs").GetInt32()!=0 || r.GetProperty("ChannelSoundKey").GetString()!=ChannelSoundKey ||
            r.GetProperty("OriginalSampleRate").GetInt32()!=30 || r.GetProperty("Tracks").GetArrayLength()!=123 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StartTime").GetDouble()!=0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble()!=1 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32()!=0 ||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0 || r.GetProperty("RuntimeStageOverrideVerified").GetBoolean())
            throw new InvalidDataException("taying_profile_identity");
    }
}
