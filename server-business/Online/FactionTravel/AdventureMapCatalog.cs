using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.CombatTestMap;

namespace Jianxia2.BusinessHost.FactionTravel;

// One finite map router around the existing authority; no second player position.
internal sealed record AdventureMapDescriptor(int GsMap, int ClientMap, string Name, string PolicyId,
    int PolicyRevision, string SemanticSha256, string NavigationSha256);

internal sealed class AdventureMapCatalog(AdventureNavigation quanzhou, ShaolinTravelProfile? shaolin, CombatTestMapProfile? combatTest = null)
{
    internal static readonly AdventureMapDescriptor Quanzhou = new(100, 10025, "泉州", AdventureNavigation.PolicyId,
        AdventureNavigation.PolicyVersion, FactionTravelContract.QuanzhouSemanticSha256, AdventureNavigation.NavigationSha256);
    internal static readonly AdventureMapDescriptor Shaolin = new(204, 10007, "少林", ShaolinTravelProfile.Id,
        ShaolinTravelProfile.Revision, ShaolinTravelProfile.SemanticSha256, ShaolinTravelProfile.NavigationBinarySha256);
    // The host supplies this profile only for an explicitly initialized isolated test world.
    internal static readonly AdventureMapDescriptor CombatTest = new(105, 10008, "泉州府西·战斗测试", CombatTestMapProfile.Id,
        CombatTestMapProfile.Revision, CombatTestMapProfile.SemanticSha256, CombatTestMapProfile.NavigationBinarySha256);
    private AdventureMapDescriptor LoadedCombatTest => combatTest is null?throw new InvalidDataException("combat_test_navigation_profile_required"):
        CombatTest with{SemanticSha256=combatTest.Snapshot.SemanticIdentity,NavigationSha256=combatTest.Snapshot.NavigationIdentity};
    internal string CombatNavigationGeometryIdentity=>combatTest?.Snapshot.GeometryIdentity??throw new InvalidDataException("combat_test_navigation_profile_required");
    internal void RequireCombatNavigationGeometry(string? saved)
    {if(combatTest is null)throw new InvalidDataException("combat_test_navigation_profile_required");combatTest.Snapshot.RequireSavedGeometry(saved);}
    internal bool CombatTestLoaded => combatTest is not null;
    internal bool ShaolinLoaded => shaolin is not null;
    internal AdventureNavigation QuanzhouNavigation => quanzhou;
    internal ShaolinTravelProfile ShaolinNavigation => shaolin ?? throw new InvalidOperationException("travel_shaolin_navigation_required");
    internal static readonly AdventureNavigationNpc Guide = new(FactionTravelContract.Guide, "门派接引人", 0, 0,
        22611, 1138, "npc_10041", ShaolinTravelProfile.QuanzhouGuide, 180, 0,
        "GS named Quanzhou guide script; NEW location binding to original Unity spawn22611, no exact GS spawn claim");
    internal static readonly AdventureNavigationNpc JingYuan = new(FactionTravelContract.JingYuan, "净圆", 1506, 3297,
        15286, 1242, "npc_10048", new(73.77429962158203f, 0, 52.20989990234375f), 180, .7062670534576446,
        "GS npc_search locator and faction transport name; return-departure is explicitly NEW, not original GS200 travel");
    internal static readonly AdventureNavigationNpc XuanCi = new(FactionTravelContract.XuanCi, "玄慈", 1599, 3182,
        15280, 1252, "npc_10018", ShaolinTravelProfile.Xuanci, 180, 0,
        "GS Shaolin abbot script explicitly names Xuanci; NEW coordinate anchor, task283 unregistered");
    internal static IReadOnlyList<AdventureNavigationNpc> ShaolinNpcs { get; } = Array.AsReadOnly(new[] { JingYuan, XuanCi });

    internal AdventureMapDescriptor Descriptor(int map) => map switch
    {
        100 => Quanzhou,
        204 when shaolin is not null => Shaolin,
        105 when combatTest is not null => LoadedCombatTest,
        _ => throw new InvalidOperationException("travel_map_profile_unavailable")
    };
    internal bool BindingMatches(StoredAdventurePlayer p) => p.Position.Map switch
    {
        100 => p.MovementProfileId == Quanzhou.PolicyId && p.MovementProfileRevision == Quanzhou.PolicyRevision,
        204 => shaolin is not null && p.MovementProfileId == Shaolin.PolicyId && p.MovementProfileRevision == Shaolin.PolicyRevision,
        105 => combatTest is not null && p.MovementProfileId == CombatTest.PolicyId && p.MovementProfileRevision == CombatTest.PolicyRevision,
        _ => false
    };
    internal static Vec3 Project(AdventurePosition p) => p.Map switch
    {
        100 => AdventureNavigation.Project(p),
        204 => ShaolinTravelProfile.Project(p),
        105 => CombatTestMapProfile.Project(p),
        _ => throw new ArgumentOutOfRangeException(nameof(p), "travel_map_profile_unavailable")
    };
    internal bool Contains(AdventurePosition p) => p.Map switch { 100 => quanzhou.Contains(p), 204 => shaolin?.Contains(p) == true, 105 => combatTest?.Contains(p) == true, _ => false };
    internal bool ContainsSegment(AdventurePosition from, AdventurePosition to) => from.Map == to.Map &&
        (from.Map switch { 100 => quanzhou.ContainsSegment(from, to), 204 => shaolin?.ContainsSegment(from, to) == true, 105 => combatTest?.ContainsSegment(from, to) == true, _ => false });
    internal bool TryQuantize(int map, double x, double z, out AdventurePosition p)
    {
        p = default;
        return map == 100 ? AdventureNavigation.TryQuantize(x, z, out p) :
            map == 204 && shaolin is not null ? ShaolinTravelProfile.TryQuantize(x, z, out p) :
            map == 105 && combatTest is not null && CombatTestMapProfile.TryQuantize(x, z, out p);
    }
    internal bool TryPlan(AdventurePosition from, double x, double z, out AdventureNavigationPlan? plan, out string code)
    {
        if (from.Map == 100) return quanzhou.TryPlan(from, x, z, out plan, out code);
        if (from.Map == 204 && shaolin is not null) return shaolin.TryPlan(from, x, z, out plan, out code);
        if (from.Map == 105 && combatTest is not null) return combatTest.TryPlan(from, x, z, out plan, out code);
        plan = null; code = "travel_map_profile_unavailable"; return false;
    }
    internal AdventureNavigationStep TryAdvance(AdventurePosition from, Vec3 waypoint, double budget)
    {
        if (from.Map == 100) return quanzhou.TryAdvance(from, waypoint, budget); // exact legacy kernel retained
        const double reserve = .0001;
        if (!Contains(from) || !waypoint.IsFinite || waypoint.Y != 0 || !double.IsFinite(budget) ||
            budget < 0 || budget > AdventureNavigation.Speed * AdventureNavigation.TickSeconds + 1e-9)
            return new(from, false, false, "invalid_movement_step");
        Vec3 origin = Project(from); double length = AdventureNavigation.Distance(origin, waypoint);
        if (length < reserve) return new(from, false, true, "");
        if (budget <= reserve) return new(from, false, false, "");
        double permitted = Math.Min(length, budget - reserve), ratio = permitted / length;
        if (!TryQuantize(from.Map, origin.X + (waypoint.X - origin.X) * ratio,
            origin.Z + (waypoint.Z - origin.Z) * ratio, out var next)) return new(from, false, false, "invalid_movement_step");
        Vec3 projected = Project(next);
        if (!ContainsSegment(from, next) || AdventureNavigation.Distance(origin, projected) > budget + 1e-7)
            return new(from, false, false, "movement_segment_blocked");
        return new(next, next != from, AdventureNavigation.Distance(projected, waypoint) <= reserve, "");
    }
    internal bool CanContactGuide(AdventurePosition p) => ShaolinTravelProfile.CanContactQuanzhouGuide(quanzhou, p);
    internal bool CanContactJingYuan(AdventurePosition p) => p.Map == 204 && Contains(p) &&
        AdventureNavigation.Distance(Project(p), JingYuan.Position) <= 1 &&
        TryQuantize(204, JingYuan.Position.X, JingYuan.Position.Z, out var target) && ContainsSegment(p, target);
    internal bool CanContactHuogong(AdventurePosition p) => shaolin?.CanContactHuogong(p)==true;
    internal bool CanContactXuanming(AdventurePosition p) => shaolin?.CanContactXuanming(p)==true;
    internal bool CanContactXuanci(AdventurePosition p) => shaolin?.CanContactXuanci(p) == true;
}
