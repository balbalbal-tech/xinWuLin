using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.Yulong;

// Original skill_gb_1004_m1: 123 channels on male1011, sampled at 1x through every
// key to .90000004s. StopTime1, table899ms, and AutoCast.goTime0 stay separate evidence.
// NEW single-impact feedback uses table Cast566ms; original Sector/Lua remain unbound.
public sealed class YulongPresentationProfile
{
    public const int GsRootId = 2328, SourceClientSkillId = 1034, OriginalLevelId = 1034, OriginalCastId = 1034, OriginalAttackEffectId = 77;
    public const int WeaponMask = 1, WeaponType = 0;
    public const int FeedbackOffsetMilliseconds = 566, ChannelOffsetMilliseconds = 0, OriginalCastOffsetMilliseconds = 566;
    public const int NominalEndMilliseconds = 899, AutoCastGoTimeMilliseconds = 0;
    public const double KeyExtent = .90000004, SerializedStopTime = 1, PlaybackDurationSeconds = KeyExtent;
    public const string ClipName = "skill_gb_1004_m1";
    public const string ProfilePath = "SkillVisual/Yulong/Source/yulong-m1.json";
    public const string ChannelSoundKey = "quan", ChannelSoundPath = "SkillVisual/Yulong/Source/quan.ogg";
    public const string DamageSoundKey = "bwqC", DamageSoundPath = "SkillVisual/Yulong/Source/bwqC.ogg";
    public const string OriginalHitKey = "sfx_ks_hit", OriginalHitSoundCatalog = DamageSoundKey;
    public const int OriginalHitSocketIndex = 1;
    // Original source evidence only. Runtime accepts bounded, decodable local files;
    // their exact lengths and digests are checked in QA, never used as playback gates.
    public const int ChannelSoundBytes = 3795, ChannelSoundSampleRate = 11000, ChannelSoundGranuleFrames = 3072;
    public const int DamageSoundBytes = 8474, DamageSoundSampleRate = 22050, DamageSoundGranuleFrames = 10944;
    public const double ChannelSoundDurationSeconds = (double)ChannelSoundGranuleFrames / ChannelSoundSampleRate;
    public const double DamageSoundDurationSeconds = (double)DamageSoundGranuleFrames / DamageSoundSampleRate;
    public const double NominalChannelAudioEndMilliseconds = ChannelOffsetMilliseconds + ChannelSoundDurationSeconds * 1000;
    public const double NominalDamageAudioEndMilliseconds = FeedbackOffsetMilliseconds + DamageSoundDurationSeconds * 1000;
    internal const string Coverage = "original_yulong_m1_chant123_channel0_damage_bwqC_feedback566_original_sfx_ks_hit_four_layer_NEW_compat_single_impact_proxy_Sector_Lua_unresolved";
    internal YulongPresentationProfile() { }
    public static ZhanmoSourceData Parse(byte[] bytes) => ZhanmoSourceData.ParseYulong(bytes);
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ProfilePath, default, 1_500_000));
    public static byte[] LoadChannelSound() => AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ChannelSoundPath, default, 1_048_576);
    public static byte[] LoadDamageSound() => AssetFile.Read(ProjectSettings.GlobalizePath("res://"), DamageSoundPath, default, 1_048_576);
    internal void Validate(JsonElement r)
    {
        if (r.GetProperty("Version").GetInt32()!=1 || r.GetProperty("ResearchOnly").GetBoolean() || r.GetProperty("OriginalGameplayRestored").GetBoolean() || r.GetProperty("GsRootId").GetInt32()!=GsRootId ||
            r.GetProperty("SourceClientSkillId").GetInt32()!=SourceClientSkillId || r.GetProperty("OriginalLevelId").GetInt32()!=OriginalLevelId ||
            r.GetProperty("OriginalCastId").GetInt32()!=OriginalCastId || !r.GetProperty("OriginalEffectIds").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{OriginalAttackEffectId}) ||
            r.GetProperty("AppearanceId").GetInt32()!=1011 || r.GetProperty("UnitySizeId").GetInt32()!=1 || r.GetProperty("Gender").GetString()!="male" ||
            r.GetProperty("Clip").GetString()!=ClipName || r.GetProperty("ModelPath").GetString()!=ZhanmoSourceData.MaleModelPath ||
            r.GetProperty("SkeletonName").GetString()!="skeleton_m1" || r.GetProperty("ClipKeyExtent").GetDouble()!=KeyExtent ||
            r.GetProperty("PlaybackDurationSeconds").GetDouble()!=PlaybackDurationSeconds || r.GetProperty("SerializedClipStopTime").GetDouble()!=SerializedStopTime ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{0,566,333,0}) ||
            r.GetProperty("OriginalCastOffsetMilliseconds").GetInt32()!=OriginalCastOffsetMilliseconds || r.GetProperty("FeedbackOffsetMilliseconds").GetInt32()!=FeedbackOffsetMilliseconds ||
            r.GetProperty("CastOffsetMs").GetInt32()!=OriginalCastOffsetMilliseconds || r.GetProperty("NominalEndMs").GetInt32()!=NominalEndMilliseconds ||
            r.GetProperty("AutoCastGoTimeMsSeparate").GetInt32()!=AutoCastGoTimeMilliseconds || r.GetProperty("ChannelOffsetMs").GetInt32()!=ChannelOffsetMilliseconds ||
            r.GetProperty("ChannelLocalDelayMs").GetInt32()!=0 || r.GetProperty("ChannelSoundKey").GetString()!=ChannelSoundKey ||
            r.GetProperty("DamageSoundKey").GetString()!=DamageSoundKey || r.GetProperty("OriginalHitSoundCatalog").GetString()!=OriginalHitSoundCatalog ||
            r.GetProperty("OriginalHitKey").GetString()!=OriginalHitKey || r.GetProperty("OriginalHitSocketIndex").GetInt32()!=OriginalHitSocketIndex ||
            r.GetProperty("OriginalSampleRate").GetInt32()!=30 || r.GetProperty("Tracks").GetArrayLength()!=123 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StartTime").GetDouble()!=0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble()!=SerializedStopTime ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32()!=0 ||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0 || r.GetProperty("RuntimeStageOverrideVerified").GetBoolean())
            throw new InvalidDataException("yulong_profile_identity");
    }
}
