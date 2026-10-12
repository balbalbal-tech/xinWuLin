using Godot;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
namespace Jianxia2.Client.SkillVisual.Tumo;

// Strict original identity only. Reuses existing source sampler, actor lease and Saved clock.
public static class TumoPresentationProfile
{
    public const int GsRootId = 2359, SourceClientSkillId = 1038;
    public const string ClipName = "skill_sl_1005_m1";
    public const double KeyExtent = .9333334, SerializedClipStopTime = 1, PlaybackDurationSeconds = 1;
    public const int DefaultCastOffsetMilliseconds = 666, DefaultNominalEndMilliseconds = 932;
    internal const string Coverage = "original_tumo_chant_channel_ready_go_hit_missile_empty";
    public const string ProfilePath = "SkillVisual/Tumo/Source/tumo-m1.json";
    public static ZhanmoSourceData Parse(byte[] bytes) => ZhanmoSourceData.ParseTumo(bytes);
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
        ProfilePath, CancellationToken.None, 1_500_000));
}
