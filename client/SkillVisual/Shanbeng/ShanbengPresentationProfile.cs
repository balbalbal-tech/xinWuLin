using Godot;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
namespace Jianxia2.Client.SkillVisual.Shanbeng;

// Exact m1 source only. NEW Saved presentation; no Yulong consumption, rectangle AOE or 627/2335 chain.
public static class ShanbengPresentationProfile
{
    public const int GsRootId = 2329, SourceClientSkillId = 11022;
    public const string ClipName = "skill_gb_01_m1";
    public const double KeyExtent = 1.0666667, SerializedClipStopTime = 1, PlaybackDurationSeconds = KeyExtent;
    public const int DefaultCastOffsetMilliseconds = 500, DefaultNominalEndMilliseconds = 1067;
    internal const string Coverage = "original_shanbeng_chant_channel_ready_go_hit_missile_empty";
    public const string ProfilePath = "SkillVisual/Shanbeng/Source/shanbeng-m1.json";
    public static ZhanmoSourceData Parse(byte[] bytes) => ZhanmoSourceData.ParseShanbeng(bytes);
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
        ProfilePath, CancellationToken.None, 1_500_000));
}
