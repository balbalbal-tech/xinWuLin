namespace Jianxia2.SourceComponents;

// NEW managed storage for successfully allocated native map entries. Not a live NPC pool.
public sealed class DamageModifierMaps : IDamageRawSource
{
    private readonly Dictionary<int, SortedDictionary<int,int>> maps = new()
    { [0x990]=new(), [0x9c0]=new(), [0x9f0]=new(), [0xa20]=new() };
    private readonly Func<int,int> readAttribute;
    private readonly Action<int,int,int> writeAttribute;
    public DamageModifierMaps(Func<int,int> readAttribute, Action<int,int,int> writeAttribute)
    { this.readAttribute=readAttribute; this.writeAttribute=writeAttribute; }
    private SortedDictionary<int,int> Map(int offset) => maps.TryGetValue(offset,out var map)
        ? map : throw new ArgumentOutOfRangeException(nameof(offset));
    public int ReadAttribute(int id) => readAttribute(id);
    public void Write60abe0(int id,int value,int mode) => writeAttribute(id,value,mode);
    public bool Contains4f3858(int offset,int key) => Map(offset).ContainsKey(key);
    public int Read4f3770(int offset,int key)
    {
        var map=Map(offset);
        if(!map.TryGetValue(key,out int value))map.Add(key,0);
        return value;
    }
    public void Apply7292ce(int packedValue,int mode,Func<int,int> exists5d740e)
    {
        int key=(int)((uint)packedValue>>16), delta=packedValue&0xffff;
        if(exists5d740e(key)==0)return;
        // Unlike the damage maps, removal also obtains/creates the entry.
        int previous=Read4f3770(0x990,key);
        Map(0x990)[key]=mode==0?unchecked(previous+delta):unchecked(previous-delta);
    }
    public void Apply729364(int packedValue,int mode,Func<int,int> type5d7250)
        => Apply(0x9c0,packedValue,mode,type5d7250);
    public void Apply729448(int packedValue,int mode,Func<int,int> type5d7250)
        => Apply(0x9f0,packedValue,mode,type5d7250);
    public void Apply729546(int packedValue,int mode,Func<int,int> type5d7250)
        => Apply(0xa20,packedValue,mode,type5d7250);
    private void Apply(int offset,int packedValue,int mode,Func<int,int> type5d7250)
    {
        int key=(int)((uint)packedValue>>16), delta=packedValue&0xffff;
        // The first producer queries key zero too; the other two bypass that query.
        if((offset==0x9c0||key>0)&&type5d7250(key)<0)return;
        if(mode!=0&&!Contains4f3858(offset,key))return;
        int previous=Read4f3770(offset,key);
        Map(offset)[key]=mode==0?unchecked(previous+delta):unchecked(previous-delta);
    }
}
