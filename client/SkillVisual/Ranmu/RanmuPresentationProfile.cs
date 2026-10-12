using Godot;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Ranmu;

// Source identity only; no GS gameplay, cooldown, range, missile or extra impact.
public static class RanmuPresentationProfile
{
    public const int GsRootId = 27, SourceClientSkillId = 11037;
    public const string ClipName = "skill_sl_1009_m1";
    public const double KeyExtent = 1.0333334, SerializedClipStopTime = 1;
    public const int ReadyDurationMilliseconds = 1033, DefaultCastOffsetMilliseconds = 666;
    internal const string Coverage = "original_ranmu_chant_ready_go_hit_empty_missile_unbound";
    public const string ProfilePath = "SkillVisual/Ranmu/Source/ranmu-m1.json";
    public static ZhanmoSourceData Parse(byte[] bytes) => ZhanmoSourceData.ParseRanmu(bytes);
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
        ProfilePath, CancellationToken.None, 1_500_000));
}
