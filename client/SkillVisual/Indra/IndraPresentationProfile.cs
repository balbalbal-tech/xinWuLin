using System.Text.Json;
using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;

namespace Jianxia2.Client.SkillVisual.Indra;

// Presentation only. Original Ready/Go are explicitly unresolved, never replaced.
public sealed class IndraPresentationProfile
{
    public const int GsSkillId = 51, ClientSkillId = 11058;
    public const string ClipName = "skill_sl_2008_m1";
    public const string ProfilePath = "SkillVisual/Indra/Source/indra-m1.json";
    public const string ProfileSha256 = "fa663edd84cfe5aa34065f31255f0bd3735a3464d0384d53f6c82cfb4406f30d";
    public const string ChannelSoundPath = "SkillVisual/Indra/Source/wzzC.ogg";
    public const string DamageSoundPath = "SkillVisual/Indra/Source/ytllyp.ogg";
    public const string OriginalReady = "sfx_sl_skr2008_sf|true|self";
    public const string OriginalGo = "sfx_sl_skr2003_hit|false|targetpos";
    public const double KeyExtent = 2.0666668, PlaybackDurationSeconds = 2.0666668;
    public const int NormalStopMilliseconds = 2067;
    public const string Coverage = "original_indra_m1_123_tracks_1237_keys_wzzC_channel_ytllyp_positive_damage_ready_go_unresolved_no_substitute";

    internal IndraPresentationProfile() { }
    public static ZhanmoSourceData Load() => ZhanmoSourceData.ParseIndra(AssetFile.Read(
        ProjectSettings.GlobalizePath("res://"), ProfilePath, default, 1_500_000));

    internal void Validate(JsonElement r)
    {
        if (r.GetProperty("Version").GetInt32() != 1 ||
            r.GetProperty("GsRootId").GetInt32() != GsSkillId ||
            r.GetProperty("UnitySpellId").GetInt32() != ClientSkillId ||
            r.GetProperty("AppearanceId").GetInt32() != 1011 ||
            r.GetProperty("UnitySizeId").GetInt32() != 1 || r.GetProperty("Gender").GetString() != "male" ||
            r.GetProperty("Clip").GetString() != ClipName ||
            r.GetProperty("ModelPath").GetString() != ZhanmoSourceData.MaleModelPath ||
            r.GetProperty("SkeletonName").GetString() != "skeleton_m1" ||
            r.GetProperty("ClipKeyExtent").GetDouble() != KeyExtent ||
            r.GetProperty("PlaybackDurationSeconds").GetDouble() != PlaybackDurationSeconds ||
            r.GetProperty("SerializedClipStopTime").GetDouble() != 1 ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x => x.GetInt32()).SequenceEqual(new[] { 0, 1166, 433, 466 }) ||
            r.GetProperty("DefaultNominalCastOffsetMs").GetInt32() != 1166 ||
            r.GetProperty("DefaultNominalEndMs").GetInt32() != 2065 ||
            r.GetProperty("OriginalSampleRate").GetDouble() != 30 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StartTime").GetDouble() != 0 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble() != 1 ||
            r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32() != 0 ||
            r.GetProperty("OriginalEvents").GetArrayLength() != 0 ||
            r.GetProperty("RuntimeStageOverrideVerified").GetBoolean())
            throw new InvalidDataException("indra_profile_identity");
    }
}
