namespace Jianxia2.SourceComponents;

// Explicitly reached 5cb819: Amount is NOT the Lua factor or record+44.
public sealed partial class DamageTerminalScale
{
    public long Amount { get; private set; }
    public int FirstScaledLow32 { get; private set; }
    public bool ReachedFlag34C { get; private set; }
    private int stage;
    public DamageTerminalScale(long observedProcessedAmount) => Amount = observedProcessedAmount;

    // Result of the already completed 5cf9be call. Wrapping happens BEFORE division.
    public void ApplyReachedFirstResult(int result)
    {
        if (stage != 0) throw new InvalidOperationException("First scale is single-use.");
        Amount = unchecked(Amount * (long)unchecked(100 + result)) / 100;
        ReachedFlag34C = true;
        stage = 1;
    }

    // The actual 5cfc74 call belongs between these methods, not before the first one.
    public void ApplyReachedSecondResult(int result)
    {
        if (stage != 1) throw new InvalidOperationException("Second scale requires first scale.");
        FirstScaledLow32 = unchecked((int)Amount);
        Amount = unchecked(Amount * (long)result) / 1000;
        if (Amount <= 0) Amount = 1;
        stage = 2; // Stops at 5cb8f1, before attr9B/94 and absorption branches.
    }
}
