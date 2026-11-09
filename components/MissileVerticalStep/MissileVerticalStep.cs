namespace Jianxia2.SourceComponents;

public readonly record struct MissileVerticalFields(int Field0c, byte Field14, byte Field15);
public readonly record struct MissileVerticalResult(MissileVerticalFields Fields, bool Wrote0cAnd14);

/// <summary>Original e24b13..e24b6e conditional active-callback leaf.
/// Caller must independently establish entry; no object/clock/collision authority.</summary>
public static class MissileVerticalStep
{
    public static MissileVerticalResult Evaluate(MissileVerticalFields observed)
    {
        if (observed.Field14 == 0) return new(observed, false);
        unchecked
        {
            int next = observed.Field0c + (sbyte)observed.Field14;
            if (next < 0) next = 0;
            byte speed = (byte)(observed.Field14 - observed.Field15);
            return new(new(next, speed, observed.Field15), true);
        }
    }
}
