using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW client reconstruction against the published b847 server contract.
// The optional field is validated in the SAME World before its NPC list is read.
// This helper never establishes current ownership: the existing World controller
// still admits character, generation, session, sequence and revision afterward.
internal static class CombatTestWorldContract
{
    internal const uint DisplaySourceId = 910500;
    internal const int NameRenderPriority = 110, NameOutlineRenderPriority = 109;
    private static readonly string[] WorldFields =
    ["version", "requestId", "characterId", "characterGeneration", "sequence", "policyId", "policyVersion", "navigationSha256",
        "gsMap", "clientMap", "mapName", "saved", "self", "movement", "players", "npcs"];
    internal static bool TryWorldShape(JsonElement world, out bool enabled)
    {
        enabled = false;
        if (world.ValueKind != JsonValueKind.Object) return false;
        bool hasPolicy = world.TryGetProperty("combatTestPolicy", out var policy);
        if (hasPolicy && (policy.ValueKind != JsonValueKind.String || policy.GetString() != CombatTestContract.Policy)) return false;
        var expected = WorldFields.ToHashSet(StringComparer.Ordinal);
        if (hasPolicy) expected.Add("combatTestPolicy");
        foreach (var field in world.EnumerateObject()) if (!expected.Remove(field.Name)) return false;
        if (expected.Count != 0) return false;
        enabled = hasPolicy; return true;
    }
    internal static bool Enabled(string? policy) => policy == CombatTestContract.Policy;
    internal static bool IsTestNpc(AdventureVisibleNpc? npc, int gsMap, bool enabled) => enabled && gsMap == 100 &&
        npc is { Key: CombatTestContract.NpcKey, Name: "战斗测试员", ModelResource: "npc_10094", HeadingDegrees: 180, InteractionImplemented: true } &&
        npc.Position == new Vec3(76, 0, 79);
    internal static string RequiredTownNpc(string? policy) => Enabled(policy) ? CombatTestContract.NpcKey : FactionTravelContract.Guide;
}
