namespace Jianxia2.Server.GS.Actors;

/// <summary>NEW managed diagnostic storage, never a native byte layout. Cell 0 is unknown;
/// 1..256 encode a known scalar byte; 257+ encode a typed source reference fact. Scalar zero
/// and unknown are distinct. Snapshots own their cell arrays and reference catalogs.</summary>
internal sealed class New_CompactNpcFacts
{
    private readonly int baseOffset;
    private readonly ushort[] cells;
    private readonly List<(string Tag,ulong Offset)> references;
    private readonly Dictionary<(string Tag,ulong Offset),ushort>? referenceCodes;
    internal New_CompactNpcFacts(int length):this(0,new ushort[length],[],false) { }
    private New_CompactNpcFacts(int baseOffset,ushort[] cells,List<(string Tag,ulong Offset)> references,bool readOnly)
    {
        this.baseOffset=baseOffset;this.cells=cells;this.references=references;
        if(readOnly)return;
        referenceCodes=new(references.Count);
        for(int i=0;i<references.Count;i++)referenceCodes.Add(references[i],checked((ushort)(257+i)));
    }
    internal Recovered_NpcCurrentByte Read(int offset)
    {
        ushort code=cells[offset-baseOffset];
        if(code==0)return new(offset,false,null,null,null);
        if(code<=256)return new(offset,true,(byte)(code-1),null,null);
        var r=references[code-257];return new(offset,true,null,r.Tag,r.Offset);
    }
    internal void Write(int offset,Recovered_NpcCurrentByte fact)
    {
        if(referenceCodes is null)throw new InvalidOperationException("Immutable history snapshot.");
        int index=offset-baseOffset;
        if((uint)index>=(uint)cells.Length||fact.Offset!=offset)throw new ArgumentOutOfRangeException(nameof(offset));
        if(!fact.IsKnown)
        {
            if(fact.Value is not null||fact.ReferenceTag is not null||fact.ReferenceOffset is not null)throw new ArgumentException("Unknown fact has a value.");
            cells[index]=0;return;
        }
        if(fact.Value is byte value)
        {
            if(fact.ReferenceTag is not null||fact.ReferenceOffset is not null)throw new ArgumentException("Scalar fact has a reference.");
            cells[index]=(ushort)(value+1);return;
        }
        if(fact.ReferenceTag is null||fact.ReferenceOffset is null)throw new ArgumentException("Known fact has neither scalar nor complete typed reference.");
        var key=(fact.ReferenceTag,fact.ReferenceOffset.Value);
        if(!referenceCodes.TryGetValue(key,out ushort code))
        {
            code=checked((ushort)(257+references.Count));
            references.EnsureCapacity(references.Count+1);referenceCodes.EnsureCapacity(referenceCodes.Count+1);
            references.Add(key);referenceCodes.Add(key,code);
        }
        cells[index]=code;
    }
    internal Recovered_NpcCurrentByte[] Copy(int offset,int length)
    {
        if(offset<baseOffset||length<0||offset-baseOffset>cells.Length-length)throw new ArgumentOutOfRangeException(nameof(offset));
        var result=new Recovered_NpcCurrentByte[length];for(int i=0;i<length;i++)result[i]=Read(offset+i);return result;
    }
    internal Recovered_NpcCurrentByte[] CopyAll()=>Copy(baseOffset,cells.Length);
    internal New_CompactNpcFacts Snapshot(int offset,int length)=>new(offset,cells.AsSpan(offset-baseOffset,length).ToArray(),new(references),true);
}
