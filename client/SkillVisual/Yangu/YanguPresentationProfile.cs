using Godot;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.Yangu;

// Exact original m1 source only. 123/123 channels bind to the1011 skeleton.
// Original default stage evidence is not a reconstruction of Lua, cast speed or area geometry.
public sealed class YanguPresentationProfile
{
    public const int GsRootId = 2438, SourceClientSkillId = 11391, OriginalLevelId = 11391, OriginalCastId = 11391, OriginalAttackEffectId = 713, OriginalReferenceAuraEffectId = 837;
    public const int WeaponMask = 2048, WeaponType = 11;
    public const int FeedbackOffsetMilliseconds = 866, ChannelOffsetMilliseconds = 866, OriginalCastOffsetMilliseconds = 1732;
    public const int NominalEndMilliseconds = 1732, AutoCastGoTimeMilliseconds = 1733;
    // Feedback uses original Channel effect entry, never the separate table Cast stage.
    public const double KeyExtent = 1.7333335, SerializedStopTime = 1, PlaybackDurationSeconds = KeyExtent;
    public const string ClipName = "skill_5d_2004_m1";
    public const string ProfilePath = "SkillVisual/Yangu/Source/yangu-m1.json";
    public const string ChannelSoundKey = "fgA", ChannelSoundPath = "SkillVisual/Yangu/Source/fgA.ogg";
    public const int ChannelSoundBytes = 11386;
    public const string ProfileSha256 = "1d17a5564324136a54a7d225925bc07098e1b49f1c67e56f8739ef2fcdf064f2";
    public const string ChannelSoundSha256 = "27f36e4947a3366fe99102a73167871b5532e9f9272772a378cb247ff4f9815f";
    internal const string Coverage = "original_yangu_m1_chant123_channel866_root_fx_empty_NEW_single_impact_proxy_Rect_ReferenceAura_unresolved";
    internal YanguPresentationProfile() { }
    public static ZhanmoSourceData Parse(byte[] bytes)
    {
        if (bytes.Length != 217508 || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != ProfileSha256)
            throw new InvalidDataException("yangu_exact_source_profile_hash");
        return ZhanmoSourceData.ParseYangu(bytes);
    }
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ProfilePath, default, 1_500_000));
    public static byte[] LoadChannelSound()
    {
        var bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ChannelSoundPath, default, ChannelSoundBytes);
        if (bytes.Length != ChannelSoundBytes || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != ChannelSoundSha256)
            throw new InvalidDataException("yangu_exact_channel_sound_hash");
        return bytes;
    }
    internal void Validate(JsonElement r)
    {
        if (r.GetProperty("Version").GetInt32()!=1 || r.GetProperty("GsRootId").GetInt32()!=GsRootId ||
            r.GetProperty("SourceClientSkillId").GetInt32()!=SourceClientSkillId || r.GetProperty("OriginalLevelId").GetInt32()!=OriginalLevelId ||
            r.GetProperty("OriginalCastId").GetInt32()!=OriginalCastId || !r.GetProperty("OriginalEffectIds").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{713,837}) ||
            r.GetProperty("AppearanceId").GetInt32()!=1011 || r.GetProperty("UnitySizeId").GetInt32()!=1 || r.GetProperty("Gender").GetString()!="male" ||
            r.GetProperty("Clip").GetString()!=ClipName || r.GetProperty("ModelPath").GetString()!=ZhanmoSourceData.MaleModelPath ||
            r.GetProperty("SkeletonName").GetString()!="skeleton_m1" || r.GetProperty("ClipKeyExtent").GetDouble()!=KeyExtent ||
            r.GetProperty("PlaybackDurationSeconds").GetDouble()!=KeyExtent || r.GetProperty("SerializedClipStopTime").GetDouble()!=SerializedStopTime ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{866,866,0,0}) ||
            r.GetProperty("OriginalCastOffsetMilliseconds").GetInt32()!=1732 || r.GetProperty("FeedbackOffsetMilliseconds").GetInt32()!=866 || r.GetProperty("CastOffsetMs").GetInt32()!=1732 || r.GetProperty("NominalEndMs").GetInt32()!=1732 ||
            r.GetProperty("AutoCastGoTimeMsSeparate").GetInt32()!=1733 || r.GetProperty("ChannelOffsetMs").GetInt32()!=866 ||
            r.GetProperty("ChannelLocalDelayMs").GetInt32()!=0 || r.GetProperty("ChannelSoundKey").GetString()!=ChannelSoundKey ||
            r.GetProperty("ChannelSoundBytes").GetInt32()!=ChannelSoundBytes || r.GetProperty("Tracks").GetArrayLength()!=123 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StartTime").GetDouble()!=0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble()!=1 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32()!=0 ||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0 || r.GetProperty("RuntimeStageOverrideVerified").GetBoolean())
            throw new InvalidDataException("yangu_profile_identity");
    }
}
