using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.CityTour;

// NEW semantic pairing of verified GS search destinations with original Unity
// display actors. These are not reconstructed GS spawn/template records. Guard
//24854 is the closest of six original labelled display points to the NEW GS
// projection (error0.780702); the choice is explicitly a replacement policy.
internal static class CityTourContacts
{
    internal const string Id = "new-citytour-gs100-unity10025-semantic-anchors-v1";
    internal static IReadOnlyList<AdventureNavigationNpc> Npcs { get; } = Array.AsReadOnly(new[]
    {
        Npc("mens-clothing", "男装店老板", 1339, 3018, 24831, 1441, "npc_10072", 40.494300842285156f, 45.32830047607422f),
        Npc("accessories", "饰品店老板", 1522, 2922, 24855, 1443, "npc_10074", 98.22570037841797f, 60.675498962402344f),
        Npc("medicine", "药店老板", 1439, 2936, 24884, 1439, "npc_10070", 71.91259765625f, 58.49720001220703f),
        Npc("general-store", "杂货店老板", 1477, 2998, 24879, 1440, "npc_10071", 84.7780990600586f, 48.216400146484375f),
        Npc("city-guard", "城门卫兵", 1533, 2873, 24854, 1484, "npc_10093", 101.875f, 68.70130157470703f),
        Npc("martial-teacher", "武师", 1424, 2801, 24843, 1152, "npc_10094", 66.97689819335938f, 79.5916976928711f)
    });
    internal static IReadOnlyList<AdventureNavigationNpc> AllNpcs { get; } = Array.AsReadOnly(AdventureNavigation.Npcs.Concat(Npcs).ToArray());
    internal static AdventureNavigationNpc FemaleNpc { get; } = Npc("womens-clothing", "女装店老板", 1470, 2972,
        24878, 1442, "npc_10073", 82.06739807128906f, 52.75979995727539f);
    internal static IReadOnlyList<AdventureNavigationNpc> ExtendedNpcs { get; } = Array.AsReadOnly(AllNpcs.Append(FemaleNpc).ToArray());
    internal static IReadOnlyList<AdventureNavigationNpc> FemaleNpcs { get; } = Array.AsReadOnly(AllNpcs.Where(n => n.Key != "mens-clothing").Append(FemaleNpc).ToArray());
    private static AdventureNavigationNpc Npc(string key, string name, int x, int y, uint spawn, uint entry, string model, float px, float pz)
    {
        var position = new Vec3(px, 0, pz);
        var hint = AdventureNavigation.Project(new(100, x * AdventurePosition.Scale, y * AdventurePosition.Scale));
        return new(key, name, x, y, spawn, entry, model, position, 180, AdventureNavigation.Distance(position, hint),
            "GS npc_search locator only; original Unity display point; NEW semantic placement, not original GS spawn proof");
    }
    internal static void Validate(AdventureNavigation navigation)
    {
        foreach (var npc in Npcs.Append(FemaleNpc))
            if (!AdventureNavigation.TryQuantize(npc.Position.X, npc.Position.Z, out var position) || !navigation.Contains(position) ||
                !navigation.TryPlan(AdventureNavigation.NewSpawn, npc.Position.X, npc.Position.Z, out _, out _))
                throw new InvalidDataException("city_contact_anchor_unreachable");
    }
    internal static bool CanContact(AdventureNavigation navigation, AdventurePosition player, string key)
    {
        var npc = Npcs.Append(FemaleNpc).SingleOrDefault(n => n.Key == key);
        return npc is not null && navigation.Contains(player) &&
            AdventureNavigation.TryQuantize(npc.Position.X, npc.Position.Z, out var target) &&
            AdventureNavigation.Distance(AdventureNavigation.Project(player), npc.Position) <= AdventureNavigation.InteractionRadius &&
            navigation.ContainsSegment(player, target);
    }
}
