using Godot;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.Shiduren;

// Original body-m1 clip: 136 source channels, 128 skeleton channels. The eight mod_m1_1004_*
// mesh channels do not exist below the original merged SkeletonObj or this1011 model.
// In particular, the original non-default pants rotation is NEVER applied to other equipment.
public sealed class ShidurenPresentationProfile
{
    public const int GsRootId = 2429, SourceClientSkillId = 11019, OriginalLevelId = 11019, OriginalCastId = 11019;
    public const int WeaponMask = 128, WeaponType = 7;
    public const int DefaultCastOffsetMilliseconds = 600, NominalEndMilliseconds = 1266, AutoCastGoTimeMilliseconds = 1566;
    public const double KeyExtent = 1.5000001, SerializedStopTime = 1;
    public const string ProfilePath = "SkillVisual/Shiduren/Source/shiduren-m1.json";
    internal const string Coverage = "original_shiduren_chant_partial128of136_ready_go_hit_missile_audio_empty";
    internal ShidurenPresentationProfile() { }
    public static ZhanmoSourceData Parse(byte[] bytes)
    {
        if (Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != "f0feaa7bc71fe50c0652d1f0eea0fe6d2c345b373aebf4a3556308a0ff6769f0")
            throw new InvalidDataException("shiduren_exact_source_profile_hash");
        return ZhanmoSourceData.ParseShiduren(bytes);
    }
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ProfilePath, default, 1_500_000));
    internal void Validate(JsonElement r)
    {
        if (r.GetProperty("GsRootId").GetInt32()!=2429 || r.GetProperty("SourceClientSkillId").GetInt32()!=11019 ||
            r.GetProperty("AppearanceId").GetInt32()!=1011 || r.GetProperty("Clip").GetString()!="skill_5d_01_m1" ||
            r.GetProperty("ClipKeyExtent").GetDouble()!=KeyExtent || r.GetProperty("PlaybackDurationSeconds").GetDouble()!=KeyExtent ||
            r.GetProperty("DefaultNominalCastOffsetMs").GetInt32()!=600 || r.GetProperty("DefaultNominalEndMs").GetInt32()!=1266 ||
            r.GetProperty("AutoCastGoTimeMsSeparate").GetInt32()!=1566 || r.GetProperty("Tracks").GetArrayLength()!=136 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble()!=1 ||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0 || r.GetProperty("RuntimeStageOverrideVerified").GetBoolean())
            throw new InvalidDataException("shiduren_profile_identity");
    }
}
