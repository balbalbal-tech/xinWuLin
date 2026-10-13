using Godot;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
namespace Jianxia2.Client.SkillVisual.Daxumi;

// Exact male1011 source curves. The Saved proxy uses NEW default-table presentation
// timing and a 1x source clock clamped after .70000005s until serialized stop1s.
// Original network phases, castSpeed, Go geometry and original GS gameplay remain unbound.
public static class DaxumiPresentationProfile
{
    public const int GsRootId = 41, SourceClientSkillId = 11075;
    public const string ClipName = "skill_sl_3014_m1";
    public const double KeyExtent = .70000005, SerializedClipStopTime = 1, PlaybackDurationSeconds = 1;
    public const int DefaultCastOffsetMilliseconds = 433, DefaultNominalEndMilliseconds = 699;
    internal const string Coverage = "original_daxumi_chant_channel_damage_sound_ready_hit_empty_go_unbound";
    public const string ProfilePath = "SkillVisual/Daxumi/Source/daxumi-m1.json";
    public static ZhanmoSourceData Parse(byte[] bytes) => ZhanmoSourceData.ParseDaxumi(bytes);
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
        ProfilePath, CancellationToken.None, 1_500_000));
}
