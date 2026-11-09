namespace Jianxia2.SourceComponents;
// Only the classification field of the reached corpse_revival manager, not its full records.
public sealed class DamageAssociationClasses
{
    private readonly Dictionary<uint,byte> classes=new();
    public int Count=>classes.Count;
    public static uint NameKey4b306a(ReadOnlySpan<byte> nativeNameBytes)
    {
        int nul=nativeNameBytes.IndexOf((byte)0);
        if(nul>=0)nativeNameBytes=nativeNameBytes[..nul];
        if(nativeNameBytes.IsEmpty)return 0;
        // NEW safe domain for the native mode-0 scratch buffer.
        if(nativeNameBytes.Length>=32)throw new NotSupportedException("Name does not fit the observed native name buffer.");
        uint hash=0;
        for(int i=0;i<nativeNameBytes.Length;i++)
        {
            byte b=nativeNameBytes[i];if(b>=65&&b<=90)b+=32;
            uint next=unchecked(hash+(uint)(unchecked((sbyte)b)*(i+1)));
            if(next>=0x8000000b)next-=0x8000000b;
            hash=unchecked(next*unchecked((uint)-17));
        }
        return hash^0x12345678;
    }
    // Caller supplies reached KTab name bytes and integer CorpseType, not decoded Unicode.
    // The original operator[] then record assignment replaces this byte on an existing key.
    public uint AssignReached94ca38(ReadOnlySpan<byte> nativeNameBytes,int corpseType)
    {
        uint key=NameKey4b306a(nativeNameBytes);
        classes[key]=unchecked((byte)corpseType);return key;
    }
    // Stable owned map: existence is checked before the second retrieval, never GetOrAdd.
    public sbyte Read5d716e(int rawKey)
    {
        uint key=unchecked((uint)rawKey);
        if(!classes.ContainsKey(key))return -1;
        return unchecked((sbyte)classes[key]);
    }
}
