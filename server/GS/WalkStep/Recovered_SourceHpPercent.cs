namespace Jianxia2.Server.GS.WalkStep;

/// <summary>64a2f2..64a3d9 arithmetic for already captured, stable source HP values.
/// The caller supplies source attributes2/1; this pure helper does not emulate
/// the native getter callbacks or their repeated reads. No clamp or ratio255.</summary>
public static class Recovered_SourceHpPercent
{
    public static byte Encode(int hp,int maximum)
    {
        if(maximum>10000)return unchecked((byte)(hp/(maximum/100)));
        if(maximum>0)return unchecked((byte)(unchecked(hp*100)/maximum));
        return 0; // Original packed HP field remains zero when maximum<=0.
    }
}
