using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// NEW local diagnostic cursor, never a character/owner movement state.
public sealed class NewMapNavigationProbe
{
    public delegate bool GroundQuery(Vec3 sourceRayOrigin, out float groundY);
    public sealed record Result(string Status, Vec3? Position, bool Changed);
    public Vec3? Position { get; private set; }
    public bool Closed { get; private set; }
    public NewMapNavigationProbe(Vec3 entry)
    {
        if (!Finite(entry)) throw new ArgumentOutOfRangeException(nameof(entry));
        Position = entry;
    }
    private static bool Finite(Vec3 p) => float.IsFinite(p.X) && float.IsFinite(p.Y) && float.IsFinite(p.Z) &&
        Math.Abs(p.X) <= 100000 && Math.Abs(p.Y) <= 100000 && Math.Abs(p.Z) <= 100000;
    public static bool TrySourceRay(Vec3 godotOrigin, Vec3 godotDirection, out Vec3 sourceOrigin)
    {
        sourceOrigin = default;
        // This diagnostic has a fixed orthographic top-down camera. Reject tilted/upward
        // rays rather than pretending a plane hit is a general source-collider intersection.
        if (!Finite(godotOrigin) || !Finite(godotDirection) || Math.Abs(godotDirection.X) > .00001f ||
            Math.Abs(godotDirection.Z) > .00001f || godotDirection.Y > -.99999f || godotDirection.Y < -1.00001f) return false;
        sourceOrigin = new(godotOrigin.X, godotOrigin.Y, -godotOrigin.Z);
        return true;
    }
    public Result Click(Vec3 godotOrigin, Vec3 godotDirection, Func<Vec3, bool> contains,
        Func<Vec3, Vec3, bool> segment, GroundQuery ground)
    {
        Result Reject(string reason) => new(reason, Position, false);
        if (Closed || Position is not { } current) return Reject("closed");
        if (!TrySourceRay(godotOrigin, godotDirection, out var source)) return Reject("invalid_ray");
        if (!contains(source)) return Reject("outside_native_navigation");
        if (!segment(current, source)) return Reject("disconnected_native_segment");
        if (!ground(source, out float y) || !float.IsFinite(y) || y > source.Y || source.Y - y > 64)
            return Reject("no_source_ground");
        var next = new Vec3(source.X, y, source.Z);
        if (current.X == next.X && current.Y == next.Y && current.Z == next.Z) return Reject("repeat");
        Position = next;
        return new("accepted_diagnostic_only", next, true);
    }
    public void Close() { Closed = true; Position = null; }
}
