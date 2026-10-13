using Godot;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Fengmo;

// Exact original m1/Ready/Channel source. NEW Saved presentation only; gameplay remains single-impact proxy.
public static class FengmoPresentationProfile
{
    public const int GsRootId = 25, SourceClientSkillId = 11040;
    public const int AppearanceId = 1011, UnitySizeId = 1;
    public const string ClipName = "skill_sl_1011_m1";
    public const string ProfilePath = "SkillVisual/Fengmo/Source/fengmo-m1.json";
    public const double KeyExtent = 1.0333334, SerializedClipStopTime = 1;
    public const double PlaybackDurationSeconds = KeyExtent; // NEW full-key 1x presentation policy.
    public const int ChantMs = 0, ChannelMs = 600, CastMs = 433, CleanupMs = 0;
    public const int DefaultChannelOffsetMs = 0, DefaultCastOffsetMs = 600, DefaultEndMs = 1033;
    public const int ReadyDurationMilliseconds = 900;
    public const float ReadyScale = .6f;
    public const string ReadyKey = "sfx_sl_ty_dg", ReadySocket = "$youshou";
    public const string ChannelSoundKey = "fmgf"; // Select one body group; not Hit or Cast.
    public const double ChannelSoundDelaySeconds = 0;
    public const string GoKey = "sfx_sl_skr1011", HitKey = "sfx_sl_skr1011_hit", HitSocket = "$hit/1";
    public const bool GoAliasVerified = false, HitDependencyClosed = false, HitRenderable = false;
    public const bool RuntimeStageOverrideVerified = false;
    internal const string Coverage = "original_fengmo_chant_ready_channel_go_alias_unbound_hit_mesh_unbound";
    public static ZhanmoSourceData Parse(byte[] bytes) => ZhanmoSourceData.ParseFengmo(bytes);
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
        ProfilePath, CancellationToken.None, 1_500_000));
    public static bool SupportsAppearance(int appearanceId) => appearanceId == AppearanceId;
}
