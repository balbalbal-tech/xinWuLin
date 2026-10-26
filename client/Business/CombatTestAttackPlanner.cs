using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

/// <summary>Bounded endpoint planning only; never movement/damage authority.
/// Legacy V1 preserves its0.5 guaranteed floor. Explicit narrow-range V2 supplies
/// a conservative learned/executable reach bound, not individual source reach.
/// This NEW adapter approaches closer without guessing. Original HeroController's
/// range-based keep-distance/callback shape is retained, not its missing data.</summary>
internal static class CombatTestAttackPlanner
{
    internal const float PlannedStopDistance = .35f;
    internal const float MaximumCastDistance = .45f; // reserve below Host's0.5 floor
    internal const int MaximumCandidates = 48;
    // NEW local center-exclusion disk, not an inferred original body collider.
    // Static source nav / current wire expose no dynamic monster radius.
    internal const float CenterExclusionRadius = .10f;
    internal static double DistanceSquared(Vec3 a, Vec3 b)
    { double x = (double)a.X - b.X, z = (double)a.Z - b.Z; return x * x + z * z; }
    internal static bool CanPlan(double? reach) => TryMaximum(reach,out _);
    private static bool TryMaximum(double? reach,out float maximum)
    {
        maximum=MaximumCastDistance;
        if(!CombatTestApproachReachContract.Valid(reach))return false;
        if(reach is null)return true;
        // Preserve the center-exclusion disk and a finite endpoint/arrival reserve.
        // An extremely narrow server setting need not admit automatic approach.
        maximum=(float)Math.Min(MaximumCastDistance,reach.Value-.05);
        if(maximum<=CenterExclusionRadius+.02f)return false;
        double outer=Math.Min(PlannedStopDistance,(double)maximum-.02);
        double inner=(double)CenterExclusionRadius+.005;
        if(outer<=inner)return false;
        return true;
    }
    internal static bool InRange(Vec3 actor, Vec3 target,double? reach=null) =>
        TryMaximum(reach,out float maximum) && actor.IsFinite && target.IsFinite &&
        actor.Y == 0 && target.Y == 0 && DistanceSquared(actor, target) <= maximum * maximum;

    internal static bool KeepsTargetCenterClear(Vec3 from, Vec3 to, Vec3 target)
    {
        if (!from.IsFinite || !to.IsFinite || !target.IsFinite || from.Y != 0 || to.Y != 0 || target.Y != 0) return false;
        double dx = (double)to.X - from.X, dz = (double)to.Z - from.Z, lengthSquared = dx * dx + dz * dz;
        double t = lengthSquared <= 1e-20 ? 0 : Math.Clamp((((double)target.X - from.X) * dx + ((double)target.Z - from.Z) * dz) / lengthSquared, 0, 1);
        double x = from.X + t * dx - target.X, z = from.Z + t * dz - target.Z;
        return x * x + z * z >= (double)CenterExclusionRadius * CenterExclusionRadius;
    }

    internal static bool TryChoose(NavigationMesh navigation, Vec3 from, Vec3 target, out Vec3 destination,double? reach=null)
    {
        destination = default;
        if (!TryMaximum(reach,out float maximum) || navigation is null || !from.IsFinite || !target.IsFinite || from.Y != 0 || target.Y != 0 ||
            !navigation.Contains(from.X, from.Z) || !navigation.Contains(target.X, target.Z)) return false;
        if (InRange(from, target,reach) && navigation.ContainsSegment(from, target)) { destination = from; return true; }
        var route = navigation.FindPath(from, target);
        if (route is null || route.Count == 0) return false;
        Vec3 prior = from;
        for (int i = route.Count - 1; i >= 0; i--)
            if (DistanceSquared(route[i], target) > 1e-10) { prior = route[i]; break; }
        double dx = (double)prior.X - target.X, dz = (double)prior.Z - target.Z;
        double length = Math.Sqrt(dx * dx + dz * dz);
        if (!double.IsFinite(length) || length < 1e-5) return false;
        double ux = dx / length, uz = dz / length;
        // Prefer the incoming path tangent, then bounded angular alternatives.
        // Narrow source-nav edges can require a smaller safe ring. No snap,
        // teleport, target-center fallback or unchecked straight-line route.
        double outer=Math.Min(PlannedStopDistance,(double)maximum-.02),inner=(double)CenterExclusionRadius+.005;
        double[] radii=reach is null?[(double)PlannedStopDistance,.25,.15]:[outer,(outer+inner)/2,inner];
        foreach (double radius in radii)
        for (int n = 0; n < 16; n++)
        {
            int step = n == 0 ? 0 : (n + 1) / 2 * (n % 2 == 1 ? 1 : -1);
            double angle = step * Math.PI / 8, c = Math.Cos(angle), s = Math.Sin(angle);
            Vec3 point = new((float)(target.X + radius * (ux * c - uz * s)), 0,
                (float)(target.Z + radius * (ux * s + uz * c)));
            if (!InRange(point, target,reach) || !navigation.Contains(point.X, point.Z) || !navigation.ContainsSegment(point, target)) continue;
            var approach = navigation.FindPath(from, point);
            if (approach is null || approach.Count == 0) continue;
            Vec3 anchor = from; bool valid = true;
            foreach (var corner in approach)
            {
                if (!corner.IsFinite || !navigation.ContainsSegment(anchor, corner) || !KeepsTargetCenterClear(anchor, corner, target)) { valid = false; break; }
                anchor = corner;
            }
            if (!valid || DistanceSquared(anchor, point) > 1e-8) continue;
            destination = point; return true;
        }
        return false;
    }
}
