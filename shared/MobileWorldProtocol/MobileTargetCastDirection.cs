namespace Jianxia2.MobileWorldProtocol;

// Targeted HeroController.CastSpell faces target-self before packing original187.
// This bounded mobile adapter restores the plane direction only for the implemented known-NPC requests.
public static class MobileTargetCastDirection
{
    public static bool Applies(int rootSkill) => rootSkill is 1 or 35 or 36 or 38 or 39 or 41 or 46;

    // Vec3 is three float32 values, not an angle or integer direction index.
    // Reuse the existing Host direction tolerance; zero/nonfinite is never legal.
    public static bool IsLegal(Vector3f value)
    {
        if (!Finite(value) || Math.Abs(value.Y) > 0.01) return false;
        double length = Math.Sqrt((double)value.X * value.X + (double)value.Z * value.Z);
        return length > 0 && Math.Abs(length - 1) <= 0.01;
    }

    public static bool TryResolve(Vector3f self, Vector3f target, Vector3f prior, out Vector3f direction)
    {
        direction = default;
        if (!Finite(self) || !Finite(target)) return false;
        double x = (double)target.X - self.X, z = (double)target.Z - self.Z;
        double length = Math.Sqrt(x * x + z * z);
        if (length == 0)
        {
            // Original Has2DAngle guard leaves the old direction for coincident XZ.
            if (!IsLegal(prior)) return false;
            direction = prior;
            return true;
        }
        direction = new((float)(x / length), 0, (float)(z / length));
        return IsLegal(direction);
    }

    private static bool Finite(Vector3f value) => float.IsFinite(value.X) && float.IsFinite(value.Y) && float.IsFinite(value.Z);
}
