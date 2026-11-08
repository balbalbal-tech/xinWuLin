namespace Jianxia2.SourceComponents;
public readonly record struct ReplacementViewBoundary(int NextIndex,int NextOwnerOffset,bool CompleteNativeScan);
public sealed partial class MutexViewClear
{
    private bool replacementPrefixStarted;
    // Reached60bec3 AFTER9C0=1 and a nonnull saved target. This is NOT60c60c's ten-slot loop.
    public ReplacementViewBoundary ClearReplacementPrefixReached60bec3(Func<int> readOldNode18,
        Func<int> readRecipient2FC,Action<int,byte[]> send130B20)
    {
        if(busy||Faulted||replacementPrefixStarted)throw new InvalidOperationException("NEW prefix cannot be replayed or entered recursively.");
        ArgumentNullException.ThrowIfNull(readOldNode18);ArgumentNullException.ThrowIfNull(readRecipient2FC);ArgumentNullException.ThrowIfNull(send130B20);
        busy=true;replacementPrefixStarted=true;
        try
        {
            for(int i=0;i<10;i++)
            {
                int observed=slots[i]; // original field load precedes old node ID load
                if(observed!=readOldNode18())continue;
                send130B20(readRecipient2FC(),EffectViewNotification.BuildReached64c4f2(154+i,0,0));
                slots[i]=0; // do not recompare after callback mutation
            }
            // Native continues to39, crossing scalars and live container representations.
            // NEW safety boundary: no read ofB50, no AF8 erase, no revoke/copy continuation.
            return new(10,0xb50,false);
        }
        catch{Faulted=true;throw;}
        finally{busy=false;}
    }
}
