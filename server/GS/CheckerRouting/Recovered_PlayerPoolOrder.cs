using Jianxia2.Server.GS.InplaceAttributeCallers;
namespace Jianxia2.Server.GS.CheckerRouting;

/// <summary>Read-only 4d56b8/4a2746 provider. Addresses and all reached reads are mandatory.
/// NEW qualification: serialized readable normal domain; negative addressing is rejected.
/// No array scan, implicit RootSlot mapping, registration or Host scheduling.</summary>
public sealed class Recovered_PlayerPoolOrder(IRecovered_CheckerRawMemory memory)
{
    private readonly IRecovered_CheckerRawMemory memory = memory ?? throw new ArgumentNullException(nameof(memory));
    public ulong Find(ulong pool, int index) => Recovered_CheckerRoutingSource.Recovered_ResolvePoolLeaf(memory,pool,index);
    public int Next(ulong pool, int cursor)
    {
        if(cursor<0)return 0;
        if(cursor>=I32(pool+8))return 0;
        int block=cursor/I32(pool+12);
        int local=cursor%I32(pool+12); // Deliberately fresh second divisor.
        while(block<I32(pool+16))
        {
            ulong blocks=memory.Read64(pool+24);
            local=NextInBlock(Address(blocks,block,16),local);
            if(local!=0)return unchecked(I32(pool+12)*block+local);
            local=0;block=unchecked(block+1);
        }
        return 0;
    }
    public int NextInBlock(ulong block,int cursor)
    {
        if(cursor<0)return 0;
        if(cursor>=I32(block+8))return 0;
        ulong entries=memory.Read64(block);
        int position=I32(Address(entries,cursor,8)+4);
        if(position>=I32(block+12))return 0;
        entries=memory.Read64(block); // Original second pointer read.
        if(position<0)throw new InvalidOperationException("NEW: unqualified negative permutation position");
        return I32(Address(entries,checked(position+1),8));
    }
    private int I32(ulong address)=>unchecked((int)memory.Read32(address));
    private static ulong Address(ulong address,int index,uint stride)
    {
        if(index<0)throw new InvalidOperationException("NEW: unqualified negative pool offset");
        return checked(address+(ulong)index*stride);
    }
}

/// <summary>Normal-domain 8-byte permutation entries: position→slot, slot→position.
/// f60fc2 initialization, f611be add, f6108e remove, f61318 clear.
/// NEW owned managed storage, serialized callers, no native allocator/fault emulation.
/// Invalid mutation indices reject before effects rather than reproduce native diagnostics.</summary>
public sealed class Recovered_PlayerIndexPermutation
{
    private readonly int[] slots;
    private readonly int[] positions;
    public int Capacity=>slots.Length;
    public int Count {get;private set;}
    public Recovered_PlayerIndexPermutation(int capacity)
    {
        if(capacity<1)throw new ArgumentOutOfRangeException(nameof(capacity));
        slots=new int[capacity];positions=new int[capacity];
        for(int i=0;i<capacity;i++){slots[i]=i;positions[i]=i;}
    }
    public void Add(int index)
    {
        Validate(index);
        int position=positions[index];
        if(Count>=position)return;
        Count++;
        if(Count>=position)return;
        SwapToEnd(index,position);
    }
    public void Remove(int index)
    {
        Validate(index);
        int position=positions[index];
        if(Count<position)return;
        if(Count!=position)SwapToEnd(index,position);
        Count--;
    }
    private void SwapToEnd(int index,int position)
    {
        slots[position]=slots[Count];
        slots[Count]=index;
        positions[index]=Count;
        positions[slots[position]]=position;
    }
    public int Next(int cursor)
    {
        if(cursor<0||cursor>=Capacity)return 0;
        int position=positions[cursor];
        return position>=Count?0:slots[position+1];
    }
    // f61386 with consume=1: reserve next free permutation slot, no swap.
    public int AcquireNextFree()
    {
        if(Count>=Capacity-1)return 0;
        int index=slots[Count+1];
        Count++;
        return index;
    }
    public bool Contains(int index)=>index>0&&index<Capacity&&positions[index]>0&&positions[index]<=Count;
    // Native same-capacity initialization clears count without sorting/resetting entries.
    public void Clear()=>Count=0;
    public int ReadPositionSlot(int position)=>slots[position];
    public int ReadSlotPosition(int slot)=>positions[slot];
    private void Validate(int index)
    {if(index<=0||index>=Capacity)throw new ArgumentOutOfRangeException(nameof(index));}
}
