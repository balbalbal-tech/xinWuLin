using Jianxia2.Shared;
namespace Jianxia2.Client.World;

/// <summary>Original AutoPath/PathMoveComponent keepDist intent, adapted to the
/// existing server-owned point-to-point route. This only selects a requested
/// endpoint; it never moves an actor, proves contact or opens an NPC menu.</summary>
internal static class SourceNpcApproachPlanner
{
    // Source guard1484 and the retained Quanzhou NPC prototypes use 1.0.
    // NEW: 0.05 inward reserve prevents float/Q16 rounding from exceeding the
    // rebuilt server's inclusive radius1.0. Its contact/LOS check remains final.
    internal const float SourceKeepDistance = 1f;
    internal const float QuantizationReserve = .05f;
    internal const float StopDistance = SourceKeepDistance - QuantizationReserve;
    internal const int MaximumCandidates = 16;

    internal static bool TryChoose(NavigationMesh navigation, Vec3 from, Vec3 npc, out Vec3 destination)
    {
        destination=default;
        if(!from.IsFinite||!npc.IsFinite||from.Y!=0||npc.Y!=0||
            !navigation.Contains(from.X,from.Z)||!navigation.Contains(npc.X,npc.Z))return false;
        double dx=(double)from.X-npc.X,dz=(double)from.Z-npc.Z;
        if(dx*dx+dz*dz<1e-10)return false; // No invented facing for identical feet.
        var route=navigation.FindPath(from,npc);
        if(route is null||route.Count==0)return false;
        // Prefer the source route's final nonzero approach tangent, not an
        // arbitrary screen direction. A wall can make this differ from from-NPC.
        var previous=from;
        for(int i=route.Count-1;i>=0;i--)
            if(DistanceSquared(route[i],npc)>1e-10){previous=route[i];break;}
        dx=(double)previous.X-npc.X;dz=(double)previous.Z-npc.Z;
        double length=Math.Sqrt(dx*dx+dz*dz);
        if(!double.IsFinite(length)||length<=1e-5)return false;
        double ux=dx/length,uz=dz/length;
        // Finite, deterministic alternatives; never fall back to the NPC center.
        // Try the incoming path direction, then alternating angular neighbors.
        for(int attempt=0;attempt<MaximumCandidates;attempt++)
        {
            int step=attempt==0?0:((attempt+1)/2)*(attempt%2==1?1:-1);
            double angle=step*(Math.PI/8),c=Math.Cos(angle),s=Math.Sin(angle);
            var point=new Vec3((float)(npc.X+StopDistance*(ux*c-uz*s)),0,
                (float)(npc.Z+StopDistance*(ux*s+uz*c)));
            double distanceSquared=DistanceSquared(point,npc);
            if(!point.IsFinite||distanceSquared<.94*.94||distanceSquared>.96*.96||
                !navigation.Contains(point.X,point.Z)||!navigation.ContainsSegment(point,npc))continue;
            var approach=navigation.FindPath(from,point);
            if(approach is null||approach.Count==0)continue;
            // FindPath currently validates each segment; retain that boundary
            // here so a future query implementation cannot silently weaken it.
            var anchor=from;bool safe=true;
            foreach(var corner in approach)
            {if(!corner.IsFinite||!navigation.ContainsSegment(anchor,corner)){safe=false;break;}anchor=corner;}
            if(!safe||DistanceSquared(anchor,point)>1e-8)continue;
            destination=point;return true;
        }
        return false;
    }
    private static double DistanceSquared(Vec3 a,Vec3 b)
    {double x=(double)a.X-b.X,z=(double)a.Z-b.Z;return x*x+z*z;}
}
