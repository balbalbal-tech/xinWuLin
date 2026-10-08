using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

using Jianxia2.BusinessHost.CityTour;
namespace Jianxia2.BusinessHost.StarterTown;

// NEW semantic pairing of verified GS search destinations with original Unity
// display actors. These are not recovered GS spawn/template records. Generic
// storage explicitly binds the western original display actor as a NEW policy.
internal static class StarterTownContacts
{
    internal const string Id = "new-starter-town-gs100-unity10025-semantic-anchors-v1";
    internal static IReadOnlyList<AdventureNavigationNpc> Npcs { get; } = Array.AsReadOnly(new[]
    {
        Npc("restaurant", "酒楼老板", 1459, 3161, 24869, 1466, "npc_10115", 79.02950286865234f, 22.489999771118164f),
        Npc("escort", "镖师", 1568, 3038, 24873, 1462, "npc_10104", 112.8489990234375f, 41.68009948730469f),
        Npc("storage", "物品保管人", 1387, 2902, 24881, 2318, "npc_10076", 54.630001068115234f, 63.75510025024414f)
    });
    internal static IReadOnlyList<AdventureNavigationNpc> AllNpcs { get; } = Array.AsReadOnly(CityTourContacts.ExtendedNpcs.Concat(Npcs).ToArray());
    internal static IReadOnlyList<AdventureNavigationNpc> ForGender(string gender) => Array.AsReadOnly((gender == "female" ? CityTourContacts.FemaleNpcs : CityTourContacts.AllNpcs).Concat(Npcs).ToArray());
    private static AdventureNavigationNpc Npc(string key, string name, int x, int y, uint spawn, uint entry, string model, float px, float pz)
    {
        var position = new Vec3(px, 0, pz);
        var hint = AdventureNavigation.Project(new(100, x * AdventurePosition.Scale, y * AdventurePosition.Scale));
        return new(key, name, x, y, spawn, entry, model, position, 180, AdventureNavigation.Distance(position, hint),
            "GS npc_search locator only; original Unity display point; NEW semantic placement, not original GS spawn proof");
    }
    internal static void Validate(AdventureNavigation navigation)
    {
        foreach (var npc in Npcs)
            if (!AdventureNavigation.TryQuantize(npc.Position.X, npc.Position.Z, out var position) || !navigation.Contains(position) ||
                !navigation.TryPlan(AdventureNavigation.NewSpawn, npc.Position.X, npc.Position.Z, out _, out _))
                throw new InvalidDataException("town_contact_anchor_unreachable");
    }
    internal static bool CanContact(AdventureNavigation navigation, AdventurePosition player, string key)
    {
        var npc = Npcs.SingleOrDefault(n => n.Key == key);
        return npc is not null && navigation.Contains(player) &&
            AdventureNavigation.TryQuantize(npc.Position.X, npc.Position.Z, out var target) &&
            AdventureNavigation.Distance(AdventureNavigation.Project(player), npc.Position) <= AdventureNavigation.InteractionRadius &&
            navigation.ContainsSegment(player, target);
    }
}
