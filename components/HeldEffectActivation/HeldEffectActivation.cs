namespace Jianxia2.SourceComponents;
public enum HeldEffectList { A98, AC8, B58 }
public sealed partial class ActivationRecord
{
    internal bool Owned;
    private int skill18; public int Skill18 {get=>skill18;init=>skill18=value;} private int level1C; public int Level1C {get=>level1C;init=>level1C=value;}
    private int identity24,sourceIndex28;
    public int Identity24 {get=>identity24;init=>identity24=value;} public int SourceIndex28 {get=>sourceIndex28;init=>sourceIndex28=value;}
    private int deadline2C; public int Deadline2C {get=>deadline2C;init=>deadline2C=value;} private byte count34; public byte Count34 {get=>count34;init=>count34=value;}
    public byte Active36 {get;internal set;} private int argument38; public int Argument38 {get=>argument38;init=>argument38=value;}
    private readonly byte[] items3C; public ReadOnlyMemory<byte> Items3C=>items3C;
    private byte field37; public byte Field37 {get=>field37;init=>field37=value;}
    public ActivationRecord(ReadOnlySpan<byte> items,byte observedActive36=0){items3C=items.ToArray();Active36=observedActive36;}
}
public readonly record struct ActivationCall(ActivationRecord Record,object? Source,int SignedCount,int FinalFlag);
// Finite owned topology with explicit original dispatch dependency. No NPC pool fabricated.
public sealed partial class HeldEffectActivation
{
    private readonly LinkedList<ActivationRecord>[] lists=[new(),new(),new()];
    private bool busy;
    public bool Faulted {get;private set;}
    public byte CD4 {get;private set;}
    public void AppendObserved(HeldEffectList list,ActivationRecord record)
    {
        if((uint)list>=3||record.Owned||record.SourceCaptureFaulted||record.ConstructionFaulted||record.TemporaryReleased||record.RetiredByMutexRemoval||Faulted)throw new InvalidOperationException("NEW valid owner/single membership domain.");
        lists[(int)list].AddLast(record);record.Owned=true;
    }
    public void EnableReached60dbae(Func<int,object?> lookup4bb42e,Func<object,int> identity4b9eca,Action<ActivationCall> apply70f8ae)
    {
        if(busy||Faulted)throw new InvalidOperationException("NEW no reentry/replay after partial failure.");
        ArgumentNullException.ThrowIfNull(lookup4bb42e);ArgumentNullException.ThrowIfNull(identity4b9eca);ArgumentNullException.ThrowIfNull(apply70f8ae);
        busy=true;CD4=1;
        try
        {
            for(int list=0;list<3;list++)
            {
                var current=lists[list].First;
                while(current is not null)
                {
                    var record=current.Value;
                    object? source=null;
                    if(record.SourceIndex28>0)
                    {
                        source=lookup4bb42e(record.SourceIndex28);
                        if(source is not null&&identity4b9eca(source)!=record.Identity24)source=null;
                    }
                    // Lookup is BEFORE the active-byte test, even when already active.
                    if(record.Active36==0)
                    {
                        record.Active36=1;
                        apply70f8ae(new(record,source,unchecked((sbyte)record.Count34),0));
                    }
                    current=current.Next; // NOT cached before callback
                }
            }
        }
        catch{Faulted=true;throw;}
        finally{busy=false;}
    }
}
