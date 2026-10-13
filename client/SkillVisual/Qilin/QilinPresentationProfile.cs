using Godot;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.Qilin;

// Exact original m1 source only. 123/123 channels bind to the1011 skeleton.
// Original default stage evidence is not a reconstruction of Lua, cast speed or area geometry.
public sealed class QilinPresentationProfile
{
    public const int GsRootId = 2439, SourceClientSkillId = 11392, OriginalLevelId = 11392, OriginalCastId = 11392, OriginalEffectId = 714;
    public const int WeaponMask = 2048, WeaponType = 11;
    public const int DefaultCastOffsetMilliseconds = 1000, ChannelOffsetMilliseconds = 800;
    public const int NominalEndMilliseconds = 1066, AutoCastGoTimeMilliseconds = 1066;
    public const double KeyExtent = 1.0666667, SerializedStopTime = 1, PlaybackDurationSeconds = KeyExtent;
    public const string ClipName = "skill_5d_2003_m1";
    public const string ProfilePath = "SkillVisual/Qilin/Source/qilin-m1.json";
    public const string ChannelSoundKey = "fgA", ChannelSoundPath = "SkillVisual/Qilin/Source/fgA.ogg";
    public const int ChannelSoundBytes = 11386;
    public const string ProfileSha256 = "4980c6a8d2b417f2f50b37244f9c67cdd251d6f8beb918ce8b5b77af2f84f932";
    public const string ChannelSoundSha256 = "27f36e4947a3366fe99102a73167871b5532e9f9272772a378cb247ff4f9815f";
    internal const string Coverage = "original_qilin_m1_chant123_channel800_ready_go_hit_missile_empty_NEW_area";
    internal QilinPresentationProfile() { }
    public static ZhanmoSourceData Parse(byte[] bytes)
    {
        if (bytes.Length != 244371 || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != ProfileSha256)
            throw new InvalidDataException("qilin_exact_source_profile_hash");
        return ZhanmoSourceData.ParseQilin(bytes);
    }
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ProfilePath, default, 1_500_000));
    public static byte[] LoadChannelSound()
    {
        var bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ChannelSoundPath, default, ChannelSoundBytes);
        if (bytes.Length != ChannelSoundBytes || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != ChannelSoundSha256)
            throw new InvalidDataException("qilin_exact_channel_sound_hash");
        return bytes;
    }
    internal void Validate(JsonElement r)
    {
        if (r.GetProperty("Version").GetInt32()!=1 || r.GetProperty("GsRootId").GetInt32()!=GsRootId ||
            r.GetProperty("SourceClientSkillId").GetInt32()!=SourceClientSkillId || r.GetProperty("OriginalLevelId").GetInt32()!=OriginalLevelId ||
            r.GetProperty("OriginalCastId").GetInt32()!=OriginalCastId || r.GetProperty("OriginalEffectId").GetInt32()!=OriginalEffectId ||
            r.GetProperty("AppearanceId").GetInt32()!=1011 || r.GetProperty("UnitySizeId").GetInt32()!=1 || r.GetProperty("Gender").GetString()!="male" ||
            r.GetProperty("Clip").GetString()!=ClipName || r.GetProperty("ModelPath").GetString()!=ZhanmoSourceData.MaleModelPath ||
            r.GetProperty("SkeletonName").GetString()!="skeleton_m1" || r.GetProperty("ClipKeyExtent").GetDouble()!=KeyExtent ||
            r.GetProperty("PlaybackDurationSeconds").GetDouble()!=KeyExtent || r.GetProperty("SerializedClipStopTime").GetDouble()!=SerializedStopTime ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{800,200,66,0}) ||
            r.GetProperty("DefaultNominalCastOffsetMs").GetInt32()!=1000 || r.GetProperty("DefaultNominalEndMs").GetInt32()!=1066 ||
            r.GetProperty("AutoCastGoTimeMsSeparate").GetInt32()!=1066 || r.GetProperty("ChannelOffsetMs").GetInt32()!=800 ||
            r.GetProperty("ChannelLocalDelayMs").GetInt32()!=0 || r.GetProperty("ChannelSoundKey").GetString()!=ChannelSoundKey ||
            r.GetProperty("ChannelSoundBytes").GetInt32()!=ChannelSoundBytes || r.GetProperty("Tracks").GetArrayLength()!=123 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StartTime").GetDouble()!=0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble()!=1 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32()!=0 ||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0 || r.GetProperty("RuntimeStageOverrideVerified").GetBoolean())
            throw new InvalidDataException("qilin_profile_identity");
    }
}
