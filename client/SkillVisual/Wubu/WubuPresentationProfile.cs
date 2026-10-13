using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.Wubu;

// Original skill_sl_01_m1 only: all 123 channels bind to the male1011 skeleton.
// Table timing remains separate from AutoCast.goTime100 and the NEW single-impact
// server proxy. Sector selection, GS2364/Missile620 and Lua gameplay are not restored.
public sealed class WubuPresentationProfile
{
    public const int GsRootId = 2360, SourceClientSkillId = 11027, OriginalLevelId = 11027, OriginalCastId = 11027, OriginalAttackEffectId = 30;
    public const int WeaponMask = 8, WeaponType = 3;
    public const int FeedbackOffsetMilliseconds = 500, ChannelOffsetMilliseconds = 0, OriginalCastOffsetMilliseconds = 500;
    public const int NominalEndMilliseconds = 1000, AutoCastGoTimeMilliseconds = 100;
    public const double KeyExtent = 1, SerializedStopTime = 1, PlaybackDurationSeconds = KeyExtent;
    public const string ClipName = "skill_sl_01_m1";
    public const string ProfilePath = "SkillVisual/Wubu/Source/wubu-m1.json";
    public const string ChannelSoundKey = "zmdf", ChannelSoundPath = "SkillVisual/Wubu/Source/zmdf.ogg";
    public const string OriginalHitKey = "sfx_ks_hit";
    public const int OriginalHitSocketIndex = 1;
    // Original source proof only; local resources are bounded/decoded, never digest-locked.
    public const int ChannelSoundBytes = 11681, ChannelSoundSampleRate = 22050, ChannelSoundGranuleFrames = 11200;
    public const double ChannelSoundDurationSeconds = (double)ChannelSoundGranuleFrames / ChannelSoundSampleRate;
    public const double NominalAudioEndMilliseconds = ChannelOffsetMilliseconds + ChannelSoundDurationSeconds * 1000;
    public const string ProfileSha256 = "879c9804f9c862f8b413ff90438ba86e7c51b91ffa0cd65efaca40ef8d9d4b8e";
    public const string ChannelSoundSha256 = "513f15b272be90b79e459858cd8db7f948ae6a5b4c0f39801fc270db2faceb00";
    internal const string Coverage = "original_wubu_m1_chant123_channel0_feedback500_original_sfx_ks_hit_four_layer_NEW_compat_single_impact_proxy_Sector_GSSub2364_Missile620_Lua_unresolved";
    internal WubuPresentationProfile() { }
    public static ZhanmoSourceData Parse(byte[] bytes) => ZhanmoSourceData.ParseWubu(bytes);
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ProfilePath, default, 1_500_000));
    public static byte[] LoadChannelSound() => AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ChannelSoundPath, default, 1_048_576);
    internal void Validate(JsonElement r)
    {
        if (r.GetProperty("Version").GetInt32()!=1 || r.GetProperty("ResearchOnly").GetBoolean() || r.GetProperty("OriginalGameplayRestored").GetBoolean() || r.GetProperty("GsRootId").GetInt32()!=GsRootId ||
            r.GetProperty("SourceClientSkillId").GetInt32()!=SourceClientSkillId || r.GetProperty("OriginalLevelId").GetInt32()!=OriginalLevelId ||
            r.GetProperty("OriginalCastId").GetInt32()!=OriginalCastId || !r.GetProperty("OriginalEffectIds").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{OriginalAttackEffectId}) ||
            r.GetProperty("AppearanceId").GetInt32()!=1011 || r.GetProperty("UnitySizeId").GetInt32()!=1 || r.GetProperty("Gender").GetString()!="male" ||
            r.GetProperty("Clip").GetString()!=ClipName || r.GetProperty("ModelPath").GetString()!=ZhanmoSourceData.MaleModelPath ||
            r.GetProperty("SkeletonName").GetString()!="skeleton_m1" || r.GetProperty("ClipKeyExtent").GetDouble()!=KeyExtent ||
            r.GetProperty("PlaybackDurationSeconds").GetDouble()!=PlaybackDurationSeconds || r.GetProperty("SerializedClipStopTime").GetDouble()!=SerializedStopTime ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{0,500,500,0}) ||
            r.GetProperty("OriginalCastOffsetMilliseconds").GetInt32()!=OriginalCastOffsetMilliseconds || r.GetProperty("FeedbackOffsetMilliseconds").GetInt32()!=FeedbackOffsetMilliseconds ||
            r.GetProperty("CastOffsetMs").GetInt32()!=OriginalCastOffsetMilliseconds || r.GetProperty("NominalEndMs").GetInt32()!=NominalEndMilliseconds ||
            r.GetProperty("AutoCastGoTimeMsSeparate").GetInt32()!=AutoCastGoTimeMilliseconds || r.GetProperty("ChannelOffsetMs").GetInt32()!=ChannelOffsetMilliseconds ||
            r.GetProperty("ChannelLocalDelayMs").GetInt32()!=0 || r.GetProperty("ChannelSoundKey").GetString()!=ChannelSoundKey ||
            r.GetProperty("OriginalHitKey").GetString()!=OriginalHitKey || r.GetProperty("OriginalHitSocketIndex").GetInt32()!=OriginalHitSocketIndex ||
            r.GetProperty("OriginalHitSoundCatalog").ValueKind!=JsonValueKind.Null ||
            r.GetProperty("OriginalSampleRate").GetInt32()!=30 || r.GetProperty("Tracks").GetArrayLength()!=123 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StartTime").GetDouble()!=0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble()!=SerializedStopTime ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32()!=0 ||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0 || r.GetProperty("RuntimeStageOverrideVerified").GetBoolean())
            throw new InvalidDataException("wubu_profile_identity");
    }
}
