namespace GsAiStaticRecovery;

// Pure instruction-backed scalar leaves, NOT original execution or gameplay data.
public static class RecoveredEffectDispatchLeaves
{
    // 5b5e92..5b5f64: native side effects are NOT implemented by this predicate.
    public static bool RejectBeforeEffects(int attr15f, int skillId, int style1) =>
        attr15f > 0 && skillId != 366 && style1 is 9 or 11 or 13 or 16 or 18;

    // 5b5fd8..5b6025: selector6 is original table column Style1, not an enum name.
    public static bool StampBothActors(int style1) =>
        unchecked((uint)style1) <= 18u && ((1u << style1) & 0x50affu) != 0;

    public static bool DispatchSecondaryCategory(int targetKind, int count) =>
        targetKind != 4 && targetKind != 14 && count > 0;

    // Complete scalar f628c6. Native state is DWORD at 1e9cda0; this caller-
    // supplied state is hypothetical and NOT a recovered live initial seed.
    // Native DIV treats even a negative signed argument as an unsigned divisor.
    public static uint StepLcg(ref uint state, uint bound)
    {
        if (bound == 0) return 0; // native does NOT advance state for zero bound
        state = unchecked(state * 0xf25u + 0x7385u);
        return state % bound;
    }

    // Complete 4d4a00 wrapper: signed comparison, no explicit percent clamp.
    public static bool PercentCheck(ref uint state, int threshold) =>
        (int)StepLcg(ref state, 100) < threshold;

    // Scalar sample in 5c3834..5c385e and 5c39fd..5c3a31. The native caller's
    // libc rand() is nonnegative. Rejecting a negative injected value is a
    // managed test contract, NOT a new GS branch. No native RNG is invoked.
    public static int SampleRange(int upper, int lower, int injectedRand)
    {
        if (injectedRand < 0) throw new ArgumentOutOfRangeException(nameof(injectedRand));
        if (upper == lower) return lower;
        return unchecked(injectedRand % unchecked(upper - lower) + lower);
    }

    public static int Midpoint(int upper, int lower) => unchecked(upper + lower) / 2;
    public static int PackedUpper(int packed) => packed >> 16;
    public static int PackedLower(int packed) => packed & 0xffff;

    // 5b584f..5b586d only, BEFORE native special-attribute adjustment/cap and
    // all later receiver mitigation. Not a final damage calculation.
    public static int PreModifierXContribution(int factorX, int sampledFirst) =>
        unchecked(factorX * sampledFirst) / 100;

    // cc214e matched-entry arithmetic; resolving the native containers and
    // whether an entry exists are deliberately outside this pure leaf.
    public static int ApplyMatchedModifier(int value, int addend, int percent) =>
        unchecked(addend + unchecked(value * unchecked(percent + 100)) / 100);
}
