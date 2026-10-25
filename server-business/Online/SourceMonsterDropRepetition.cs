namespace Jianxia2.BusinessHost;

/// <summary>Pure arithmetic slice of the original drop consumer. Does not prove
/// that an actor died, qualify a recipient, or perform any item transaction.</summary>
public static class SourceMonsterDropRepetition
{
    public readonly record struct Result(uint State, int Count, bool DrawConsumed);

    // [0x4cc84e,0x4cc8a8): low word is unsigned, high word is SIGNED.
    // Count calculation precedes the native pointer and per-iteration gates.
    // The packed value is already native storage; this is not a source-text parser.
    public static Result Calculate(int packed, uint state)
    {
        int lower = packed & 0xffff;
        int upper = packed >> 16;
        if (upper <= lower) return new(state, lower, false);
        var sampled = SourceMonsterDropSelection.Draw(state, (uint)(upper - lower));
        return new(sampled.State, lower + (int)sampled.Draw, true);
    }
}
