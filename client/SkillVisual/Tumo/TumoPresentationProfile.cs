using Godot;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
namespace Jianxia2.Client.SkillVisual.Tumo;

// Strict original identity only. Reuses existing source sampler, actor lease and Saved clock.
public static class TumoPresentationProfile
{
    private static readonly Configuration.LegacyPresentationRegistration Registration = Configuration.LegacyPresentationCatalog.Require(GsRootId, SourceClientSkillId);
    public static string RuntimeProfilePath => Registration.ProfilePath;
    public const int GsRootId = 2359, SourceClientSkillId = 1038;
    public const string ClipName = "skill_sl_1005_m1";
    public const double KeyExtent = .9333334, SerializedClipStopTime = 1, PlaybackDurationSeconds = 1;
    public const int DefaultCastOffsetMilliseconds = 666, DefaultNominalEndMilliseconds = 932;
    internal static readonly string Coverage = Registration.Coverage;
    public const string ProfilePath = "SkillVisual/Tumo/Source/tumo-m1.json";
    public static ZhanmoSourceData Parse(byte[] bytes) => ZhanmoSourceData.ParseTumo(bytes);
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
        RuntimeProfilePath, CancellationToken.None, 1_500_000));
}
