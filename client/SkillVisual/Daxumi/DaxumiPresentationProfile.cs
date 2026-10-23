using Godot;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
namespace Jianxia2.Client.SkillVisual.Daxumi;

// Exact male1011 source curves. The Saved proxy uses NEW default-table presentation
// timing and a 1x source clock clamped after .70000005s until serialized stop1s.
// Original network phases, castSpeed, Go geometry and original GS gameplay remain unbound.
public static class DaxumiPresentationProfile
{
    private static readonly Configuration.LegacyPresentationRegistration Registration = Configuration.LegacyPresentationCatalog.Require(GsRootId, SourceClientSkillId);
    public static string RuntimeProfilePath => Registration.ProfilePath;
    public const int GsRootId = 41, SourceClientSkillId = 11075;
    public const string ClipName = "skill_sl_3014_m1";
    public const double KeyExtent = .70000005, SerializedClipStopTime = 1, PlaybackDurationSeconds = 1;
    public const int DefaultCastOffsetMilliseconds = 433, DefaultNominalEndMilliseconds = 699;
    internal static readonly string Coverage = Registration.Coverage;
    public const string ProfilePath = "SkillVisual/Daxumi/Source/daxumi-m1.json";
    public static ZhanmoSourceData Parse(byte[] bytes) => ZhanmoSourceData.ParseDaxumi(bytes);
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
        RuntimeProfilePath, CancellationToken.None, 1_500_000));
}
