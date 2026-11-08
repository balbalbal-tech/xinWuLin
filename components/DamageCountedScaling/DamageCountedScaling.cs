namespace Jianxia2.SourceComponents;
public interface ICountedDamageTarget
{
    int ReadAttribute(int id);
    void Write60abe0(int id, int value, int mode);
}
// One-shot reached-state owner. Not a direct continuation of the split subtotal:
// intervening 1250, local268 and random override branches must execute first.
public sealed partial class DamageCountedScaling(long reachedAmount270)
{
    public long Amount { get; private set; } = reachedAmount270;
    public bool Started { get; private set; }
    public bool Completed { get; private set; }
    public bool Faulted { get; private set; }
    public void RunReached5ca10c(ICountedDamageTarget target)
    {
        if (Started) throw new InvalidOperationException("Reached counted scaling cannot replay.");
        Started = true;
        try
        {
            if (target.ReadAttribute(0xaa) > 0)
            {
                Amount = unchecked(Amount * (long)unchecked(100 + target.ReadAttribute(0x43))) / 100;
                target.Write60abe0(0xaa, -1, 1);
            }
            if (target.ReadAttribute(0x1dd) > 0)
                Amount = unchecked(Amount * (long)unchecked(100 - target.ReadAttribute(0x1dd))) / 100;
            if (target.ReadAttribute(0xa9) > 0)
            {
                Amount = unchecked(Amount * (long)unchecked(100 - target.ReadAttribute(0x42))) / 100;
                target.Write60abe0(0xa9, -1, 1);
            }
            Completed = true; // before effect-ID gate at 5ca2e9, not final damage
        }
        catch { Faulted = true; throw; } // NEW no retry; prior amount/actor writes survive
    }
}
