namespace Jianxia2.SourceComponents;
// Observed owner+B28 ten DWORDs; not inferred from effect membership or visual table rows.
public sealed partial class MutexViewClear
{
    private readonly int[] slots;
    private bool busy;
    public bool Faulted {get;private set;}
    public MutexViewClear(ReadOnlySpan<int> observedB28)
    {if(observedB28.Length!=10)throw new ArgumentException("NEW all ten B28 slots required.");slots=observedB28.ToArray();}
    public int this[int index] {get=>slots[index];set=>slots[index]=value;}
    // Reached60c823 after nonnull target and any required Type25 text branch.
    // Returns only after ten-slot scan, BEFORE AF8 erase60c8ca.
    public void ClearReached60c823(int heldSkill,Func<int> readRecipient2FC,Action<int,byte[]> send130B20)
    {
        if(heldSkill==0)throw new ArgumentException("NEW reached native scan requires a nonzero held skill ID.");
        if(busy||Faulted)throw new InvalidOperationException("NEW no reentry/replay after partial send.");
        ArgumentNullException.ThrowIfNull(readRecipient2FC);ArgumentNullException.ThrowIfNull(send130B20);busy=true;
        try
        {
            for(int i=0;i<10;i++)
            {
                if(slots[i]!=heldSkill)continue;
                // Original139e1c0 DWORD mapping154..163;64c560 mode0 routes64c4f2.
                byte[] packet=EffectViewNotification.BuildReached64c4f2(154+i,0,0);
                send130B20(readRecipient2FC(),packet);
                slots[i]=0; // occurs after callback, even if callback wrote a different slot value
            }
        }
        catch{Faulted=true;throw;}
        finally{busy=false;}
    }
}
