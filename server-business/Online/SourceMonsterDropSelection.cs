namespace Jianxia2.BusinessHost;

/// <summary>Pure original GS arithmetic only. Does not own the native global RNG,
/// evaluate actor-death gates, allocate an item or issue a drop.</summary>
public static class SourceMonsterDropSelection
{
    public readonly record struct DrawResult(uint State, uint Draw);

    // FDE [0xf628c6,0xf62903). Callers supply/retain state explicitly; no invented seed.
    public static DrawResult Draw(uint state, uint range)
    {
        if (range == 0) return new(state, 0);
        uint next = unchecked(state * 0xf25u + 0x7385u);
        return new(next, next % range);
    }

    // Arithmetic slice [0x77a26d,0x77a2ec). The native caller stores the unsigned
    // RNG result in a 32-bit slot and compares it as signed; preserve those bits.
    // No normalization, positivity assumptions or probability interpretation.
    // Empty input is exhausted (-1), though the native file loader rejects Count <= 0.
    public static int SelectRow(ReadOnlySpan<int> weights, uint draw)
    {
        int sampled = unchecked((int)draw), cumulative = 0;
        for (int i = 0; i < weights.Length; i++)
        {
            int end = unchecked(cumulative + weights[i]);
            if (sampled >= cumulative && sampled < end) return i;
            cumulative = end;
        }
        return -1;
    }
}
