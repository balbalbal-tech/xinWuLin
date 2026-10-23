namespace Jianxia2.BusinessHost.ActiveSkills;

// Existing NEW accepted-Core clock, not the original native per-object visit clock.
// Pure lifecycle decision only: no skill registration, target authority, RNG,
// collision execution, child dispatch, or state mutation.
internal static class StationaryMissileLifecycle
{
    internal enum Action { Wait, Activate, ProbeCollision, Retire }

    internal static Action Inspect(int delayFrames, int lifeFrames, long dispatchFrame,
        long frame, long? activationFrame, long? collisionFrame, string frameOrderError)
    {
        // Owners validate their closed allocation before entering this method.
        if (dispatchFrame < 0 || frame < dispatchFrame ||
            activationFrame is {} a && (a < dispatchFrame || a > frame) ||
            collisionFrame is {} c && (activationFrame is not {} active || c <= active || c > frame))
            throw new InvalidDataException(frameOrderError);
        long elapsed = checked(frame - dispatchFrame);
        if (collisionFrame is {} collision) return frame > collision ? Action.Retire : Action.Wait;
        if (activationFrame is not {} activated)
            return elapsed >= delayFrames ? Action.Activate : Action.Wait;
        if (frame == activated) return Action.Wait;
        return elapsed >= lifeFrames ? Action.Retire : Action.ProbeCollision;
    }
}
