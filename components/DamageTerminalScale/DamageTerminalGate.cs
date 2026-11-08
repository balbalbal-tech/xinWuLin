namespace Jianxia2.SourceComponents;

public sealed partial class DamageTerminalScale
{
    public bool GateAttempted { get; private set; }
    public bool GateFaulted { get; private set; }
    public int ObservedFlag34C { get; private set; }

    // NEW one-shot boundary. Amount must already be the local270 reached at 5cb7c1,
    // never the Lua factor, raw record+44, or an earlier defense subtotal.
    public void RunReached5cb7c1(int existingFlag34C, Func<int> query5cf79c,
        Func<uint,uint> randF628c6, Func<int> query5cf9be, Func<int> query5cfc74)
    {
        if (GateAttempted || stage != 0)
            throw new InvalidOperationException("Terminal gate cannot be replayed.");
        GateAttempted = true;
        ObservedFlag34C = existingFlag34C;
        try
        {
            int threshold = query5cf79c();
            // 4d4a00 always consumes Rand(100), including impossible/certain thresholds.
            bool accepted = unchecked((int)randF628c6(100)) < threshold;
            if (accepted)
            {
                ApplyReachedFirstResult(query5cf9be());
                ObservedFlag34C = 1;
            }
            else stage = 1; // original branch to 5cb86b: no first query or scale
            ApplyReachedSecondResult(query5cfc74());
        }
        catch { GateFaulted = true; stage = -1; throw; }
    }
}
