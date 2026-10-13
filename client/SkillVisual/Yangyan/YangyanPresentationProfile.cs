using Godot;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
namespace Jianxia2.Client.SkillVisual.Yangyan;

// Exact original body identity only. NEW single-impact Saved presentation; no GS child chain, AOE or qi.
public static class YangyanPresentationProfile
{
    public const int GsRootId = 2458, SourceClientSkillId = 11926;
    public const double KeyExtent = 1, SerializedClipStopTime = 1, PlaybackDurationSeconds = 1;
    public const int DefaultCastOffsetMilliseconds = 633, DefaultNominalEndMilliseconds = 999;
    internal const string Coverage = "original_yangyan_chant_ready_go_hit_missile_sound_empty";
    public static string ClipNameFor(int appearanceId) => appearanceId switch
    { 1011 => "skill_mj_1003_m1", 10212 => "skill_mj_1003_w1", _ => throw new ArgumentOutOfRangeException(nameof(appearanceId)) };
    public static string ProfilePathFor(int appearanceId) => appearanceId switch
    { 1011 => "SkillVisual/Yangyan/Source/yangyan-m1.json", 10212 => "SkillVisual/Yangyan/Source/yangyan-w1.json", _ => throw new ArgumentOutOfRangeException(nameof(appearanceId)) };
    public static ZhanmoSourceData Parse(byte[] bytes, int appearanceId = 1011) => ZhanmoSourceData.ParseYangyan(bytes, appearanceId);
    public static ZhanmoSourceData Load(int appearanceId = 1011) => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
        ProfilePathFor(appearanceId), CancellationToken.None, 1_500_000), appearanceId);
}
