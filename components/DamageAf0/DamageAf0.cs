namespace Jianxia2.SourceComponents;
public readonly record struct DamageAf0Key(int SourceGuid,int SkillId,int RecordIndex);
public readonly record struct DamageAf0Entry(DamageAf0Key Key,int Value,int Count);
public sealed class DamageAf0Map
{
    private sealed class ValuePair(int value,int count){public int Value=value,Count=count;}
    private readonly Dictionary<DamageAf0Key,ValuePair> entries=[];
    // Complete finite observation. Exact tuple equality equals equality of the native 12 key bytes;
    // no native tree ordering, allocator, iterator lifetime or failure semantics are asserted.
    public DamageAf0Map(IEnumerable<DamageAf0Entry> observed)
    {foreach(var e in observed)if(!entries.TryAdd(e.Key,new(e.Value,e.Count)))throw new ArgumentException("Duplicate observed key.");}
    public DamageAf0Entry? Inspect(DamageAf0Key key)=>entries.TryGetValue(key,out var v)?new(key,v.Value,v.Count):null;
    internal void Activate(DamageAf0Key key,int value)
    {if(entries.TryGetValue(key,out var old))old.Value=value;else entries.Add(key,new(value,1));}
    internal void Remove(DamageAf0Key key)=>entries.Remove(key);
    public int ReadReached5c63ca(Func<int> sourceGuid4b9eca,int skillId,int sourceRecordIndex,int raw308)
    {
        if(entries.Count==0)return raw308;
        int source=sourceGuid4b9eca();
        if(!entries.TryGetValue(new(source,skillId,sourceRecordIndex),out var v))return raw308;
        int value=v.Value,count=v.Count;
        raw308=unchecked(raw308+unchecked(value*count));
        v.Count=unchecked(v.Count+1);
        return raw308;
    }
}
public interface IDamageAf0Target
{
    int ReadAttribute(int id);
    int ReadNpcB80();
    DamageAf0Map Af0 { get; }
}
public interface IDamageAf0Source { int ReadIdentity4b9eca(); }
public interface IDamageAf0Calls
{
    IDamageAf0Source? LookupNpc4bb42e(int sourceIndex);
    bool HasSkill6c0140(int skill,int level,int zero,int minusOne);
}
public static class DamageAf0State
{
    // Only the verified wrappers390..394: channel3, record index0..4. No STATE admission implied.
    public static void Execute390To394(int stateId,int value,int mode,IDamageAf0Target target,IDamageAf0Calls calls)
    {
        if(stateId<390||stateId>394)throw new NotSupportedException("Only the five channel3 wrappers are recovered here.");
        var source=calls.LookupNpc4bb42e(target.ReadAttribute(0x12a));
        if(source is null)return;
        int skill=target.ReadAttribute(0x127),level=target.ReadAttribute(0x128);
        if(!calls.HasSkill6c0140(skill,level,0,-1)||value==0)return;
        var key=new DamageAf0Key(source.ReadIdentity4b9eca(),skill,stateId-390);
        if(mode==0)target.Af0.Activate(key,value);
        else if(target.ReadNpcB80()==0)target.Af0.Remove(key);
    }
}
public sealed class DamageEnmityAdjustment
{
    // Local2EC starts0 once per receiver. This is a separate DAMAGE30 case, not STATE390.
    public int Value2EC { get; private set; }
    public void AssignReached5cc5a5(int processedRaw308)=>Value2EC=processedRaw308;
}
