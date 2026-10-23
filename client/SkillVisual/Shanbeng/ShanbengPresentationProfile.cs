using Godot;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
namespace Jianxia2.Client.SkillVisual.Shanbeng;

// Exact m1 source only. NEW Saved presentation; no Yulong consumption, rectangle AOE or 627/2335 chain.
public static class ShanbengPresentationProfile
{
    private static readonly Configuration.LegacyPresentationRegistration Registration = Configuration.LegacyPresentationCatalog.Require(GsRootId, SourceClientSkillId);
    public static string RuntimeProfilePath => Registration.ProfilePath;
    public const int GsRootId = 2329, SourceClientSkillId = 11022;
    public const string ClipName = "skill_gb_01_m1";
    public const double KeyExtent = 1.0666667, SerializedClipStopTime = 1, PlaybackDurationSeconds = KeyExtent;
    public const int DefaultCastOffsetMilliseconds = 500, DefaultNominalEndMilliseconds = 1067;
    internal static readonly string Coverage = Registration.Coverage;
    public const string ProfilePath = "SkillVisual/Shanbeng/Source/shanbeng-m1.json";
    public static ZhanmoSourceData Parse(byte[] bytes) => ZhanmoSourceData.ParseShanbeng(bytes);
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
        RuntimeProfilePath, CancellationToken.None, 1_500_000));
}
