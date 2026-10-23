namespace Jianxia2.Gs.SourceKnockbackDecision;

public enum KnockbackImmunityResult { NonPositiveValue, Immune, RequestEvent10 }
public readonly record struct KnockbackImmunityTrace(
    KnockbackImmunityResult Result, uint StateAfter, int DrawCount, int? Draw,
    int? ClampedImmunity, int? RequestedValue, sbyte? RequestedDirectionByte);

public enum KnockbackMovementSelection { NotState9, SuppressedKind3, CounterReachedEventValue, RequestRawStep }
public readonly record struct KnockbackRawStep(
    KnockbackMovementSelection Selection, int? StepParameter, sbyte? DirectionByte);

// Names identify exact original call sites, not inferred gameplay outcomes.
public enum KnockbackTerminalSelection
{
    NotState9, KeepState, Call5Ba0E0, Call5Ba460, Call5B6276
}

/// <summary>
/// Pure selections recovered from one pinned GS binary. No object, event queue,
/// geometry, world coordinates, player movement, skill permission or runtime caller.
/// Immunity, movement selection and post-movement terminal selection are separate:
/// combining their snapshots would invent an atomic transaction absent from the source.
/// </summary>
public static class KnockbackStepDecision
{
    public const string BinarySha256 = "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf";

    // 72abe4..72ad1a; 4d4a00..4d4a20; f628c6..f62903.
    // Caller already supplies the attribute read and the global RNG state. This
    // does not model the earlier attribute298 lookup or actual event acceptance.
    public static KnockbackImmunityTrace InspectImmunity(int value, int attribute252, uint randomState, byte targetByte95)
    {
        if (value <= 0)
            return new(KnockbackImmunityResult.NonPositiveValue, randomState, 0, null, null, null, null);
        int immunity = Math.Clamp(attribute252, 0, 100);
        uint next = unchecked(randomState * 3877u + 29573u);
        int draw = (int)(next % 100u);
        if (draw < immunity)
            return new(KnockbackImmunityResult.Immune, next, 1, draw, immunity, null, null);
        return new(KnockbackImmunityResult.RequestEvent10, next, 1, draw, immunity,
            value, unchecked((sbyte)targetByte95));
    }

    // 5bf086..5bf16a. counter is the value at callback entry, NOT an elapsed
    // wall-clock duration. Event pumping can reset it after outer increment.
    // eventValue12F8 and finishLimit18Ac are distinct original fields.
    public static KnockbackRawStep SelectMovement(
        bool currentStateIs9, int rawField15C, int counter18B0, int eventValue12F8, int eventDirection12F4)
    {
        if (!currentStateIs9) return new(KnockbackMovementSelection.NotState9, null, null);
        if (rawField15C == 3) return new(KnockbackMovementSelection.SuppressedKind3, null, null);
        if (counter18B0 >= eventValue12F8)
            return new(KnockbackMovementSelection.CounterReachedEventValue, null, null);
        int step;
        // Preserve source order exactly, including the shadowed 15 branch for
        // positive event values. Do not replace this with a plausible easing curve.
        if (counter18B0 > (eventValue12F8 >> 2)) step = 7;
        else if (counter18B0 > (eventValue12F8 >> 1)) step = 15;
        else step = 30;
        return new(KnockbackMovementSelection.RequestRawStep, step, unchecked((sbyte)eventDirection12F4));
    }

    // 5bf16a..5bf1df, using AFTER-movement attributes. No call is performed.
    // Flag5 means the result of original 4d4906(target,5), not a guessed bit mask.
    public static KnockbackTerminalSelection SelectTerminal(
        bool currentStateIs9, int counter18B0, int finishLimit18Ac,
        bool flagQuery5, int rawField15C, int currentEventType12F0)
    {
        if (!currentStateIs9) return KnockbackTerminalSelection.NotState9;
        if (counter18B0 < finishLimit18Ac) return KnockbackTerminalSelection.KeepState;
        if (flagQuery5)
            return rawField15C == 5 ? KnockbackTerminalSelection.KeepState : KnockbackTerminalSelection.Call5Ba0E0;
        return currentEventType12F0 == 11 ? KnockbackTerminalSelection.Call5Ba460 : KnockbackTerminalSelection.Call5B6276;
    }
}
