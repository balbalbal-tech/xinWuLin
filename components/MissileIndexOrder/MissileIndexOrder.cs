namespace Jianxia2.SourceComponents;
public enum IndexMutation { InvalidIndexDiagnosticBoundary, NoChange, Changed }
/// <summary>Owned permutation implementing f61386/f611be/f6108e normal data domain.
/// Construction clones explicit observations; it does not recover native initialization.</summary>
public sealed class MissileIndexOrder
{
    private readonly int[] order,reverse;
    public int ActiveCount {get;private set;}
    public int ExclusiveLimit=>order.Length;
    public MissileIndexOrder(ReadOnlySpan<int> observedOrder,int activeCount)
    {
        if(observedOrder.Length<1||observedOrder.Length>65536||activeCount<0||activeCount>=observedOrder.Length)
            throw new ArgumentOutOfRangeException(nameof(activeCount));
        order=observedOrder.ToArray();reverse=new int[order.Length];
        if(order[0]!=0||order.Any(x=>x<0||x>=order.Length)||order.Distinct().Count()!=order.Length)
            throw new ArgumentException("Canonical unique index permutation required",nameof(observedOrder));
        for(int i=0;i<order.Length;i++)reverse[order[i]]=i;
        ActiveCount=activeCount;
    }
    // f60fc2 changed-capacity successful allocation branch, limited to a fresh owner.
    public static MissileIndexOrder CreateFresh(int capacity)
    {
        if(capacity<1||capacity>65536)throw new ArgumentOutOfRangeException(nameof(capacity));
        return new(Enumerable.Range(0,capacity).ToArray(),0);
    }
    // f61318, also used by f60fc2 when capacity is unchanged. No permutation rewrite.
    public void ResetCountOnly()=>ActiveCount=0;
    // f61386: any nonzero argument increments count; 69ba00 uses zero (peek only).
    public int ReadNext(int consumeArgument=0)
    {
        if(ActiveCount>=order.Length-1)return 0;
        int id=order[ActiveCount+1];if(consumeArgument!=0)ActiveCount++;return id;
    }
    public IndexMutation Commit(int id)
    {
        if(id<=0||id>=order.Length)return IndexMutation.InvalidIndexDiagnosticBoundary;
        int position=reverse[id];if(ActiveCount>=position)return IndexMutation.NoChange;
        ActiveCount++;
        if(ActiveCount<position)SwapInto(position,ActiveCount,id);
        return IndexMutation.Changed;
    }
    public IndexMutation Release(int id)
    {
        if(id<=0||id>=order.Length)return IndexMutation.InvalidIndexDiagnosticBoundary;
        int position=reverse[id];if(ActiveCount<position)return IndexMutation.NoChange;
        if(ActiveCount!=position)SwapInto(position,ActiveCount,id);
        ActiveCount--;return IndexMutation.Changed;
    }
    private void SwapInto(int position,int boundary,int id)
    {
        // Preserve source write order: two forward cells then both inverse cells.
        order[position]=order[boundary];order[boundary]=id;
        reverse[id]=boundary;reverse[order[position]]=position;
    }
    public int[] CopyOrder()=>(int[])order.Clone();
    public int[] CopyInverse()=>(int[])reverse.Clone();
}
