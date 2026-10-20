using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
using System.Text.Json;
namespace Jianxia2.Client.SkillVisual.Wuying;

// The same original curves, with truthful metadata for the separate NEW v2 plan.
// It never schedules a hit from animation time or duplicates193/194 per impact.
public static class WuyingThreePresentationProfile
{
    public const string ProfilePath = "SkillVisual/Wuying/Source/wuying-three-m1.json";
    public const string ExecutionBoundary = "NEW finite L1 three authoritative impacts: GS42/188/189 X30/30/85 at Unity source delays0/300/600ms; same accepted target/snapshot, independent continuous two-stream samples; no original byte-RNG substitution, missile55, AOE or native combo admission.";
    public static ZhanmoSourceData Parse(byte[] bytes)
    {
        var source = WuyingPresentationProfile.Parse(bytes); // Exact identity/paths/keys and duplicate-property gate.
        using var doc = JsonDocument.Parse(bytes);
        var r = doc.RootElement;
        if (r.GetProperty("RuntimeExecutionPlanVersion").GetInt32() != 2 || r.GetProperty("AuthoritativeHitCount").GetInt32() != 3 ||
            r.GetProperty("ExecutionBoundary").GetString() != ExecutionBoundary)
            throw new InvalidDataException("wuying_three_profile_plan");
        return source;
    }
    public static ZhanmoSourceData Load() => Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ProfilePath, default, 1_500_000));
}
