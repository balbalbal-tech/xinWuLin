namespace Jianxia2.SourceComponents;
public readonly record struct DefenseNpcObservation(int Kind15C,int Base181C,short Base1820,ushort Packed1822);

// Explicitly reached609bce AFTER the preceding5ffb94 lookup completed.
public sealed partial class NonPlayerDefenseRefresh
{
    private readonly int[] words;
    public NonPlayerDefenseRefresh(ReadOnlySpan<int> completeObservedAttributes)
    {
        if(completeObservedAttributes.Length<0x2c4/4)throw new ArgumentException("Complete selected attribute range required.");
        words=completeObservedAttributes.ToArray();
    }
    public int ReadAttribute(int id)=>words[id];
    public int[] CopyAttributes()=>(int[])words.Clone();
    private static int Scale(int value,int percent)=>unchecked(value*unchecked(100+percent))/100;
    public void RefreshReachedNonPlayer(DefenseNpcObservation npc)
    {
        if(npc.Kind15C==5)throw new NotSupportedException("Player equipment branch is not restored.");
        words[0x6c/4]=Math.Max(0,Scale(unchecked(npc.Base1820+words[0x74/4]),words[0x1ec/4]));
        words[0x68/4]=Math.Max(0,Scale(unchecked(npc.Base181C+words[0x70/4]),words[0x1e8/4]));
        int reduction=(words[0x2a0/4]>>6)==3?words[0x2c0/4]:0;
        int high=unchecked((sbyte)(npc.Packed1822>>8));
        words[0x278/4]=Scale(unchecked(high+words[0x1dc/4]-reduction),words[0x1e4/4]);
        int low=(byte)npc.Packed1822;
        words[0x274/4]=Scale(unchecked(low+words[0x1d8/4]-reduction),words[0x1e0/4]);
        // Original jumps to609b7e's epilogue; it does not write9B or clamp these last two fields.
    }
}
