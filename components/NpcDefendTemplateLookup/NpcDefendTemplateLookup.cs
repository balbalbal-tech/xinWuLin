namespace Jianxia2.SourceComponents;
public sealed class NpcDefendTemplateLookup
{
    private readonly Dictionary<uint,byte> fields=new();
    private readonly byte fallback4C;
    // Explicitly complete observed key->field projection plus actual fallback observation.
    public NpcDefendTemplateLookup(IEnumerable<KeyValuePair<uint,byte>> observed,byte observedFallback4C)
    {
        fallback4C=observedFallback4C;
        foreach(var entry in observed)if(!fields.TryAdd(entry.Key,entry.Value))throw new ArgumentException("Duplicate observed keys require unresolved native insertion policy.");
    }
    public byte ReadDefendField(uint npc1380)=>fields.TryGetValue(npc1380,out byte value)?value:fallback4C;
    // Loader's mode0 path only. Input is original encoded bytes, not Unicode text.
    public static uint NameKey(ReadOnlySpan<byte> encodedName)
    {
        int nul=encodedName.IndexOf((byte)0);if(nul>=0)encodedName=encodedName[..nul];
        if(encodedName.IsEmpty)return 0;
        if(encodedName.Length>63)throw new ArgumentException("NPC loader name domain exceeds63 bytes.");
        uint state=0;
        unchecked
        {
            for(int i=0;i<encodedName.Length;i++){
                byte b=encodedName[i];if(b>=65&&b<=90)b+=32;
                uint sum=state+(uint)((sbyte)b*(i+1));
                if(sum>=0x8000000bU)sum-=0x8000000bU;
                state=0U-17U*sum;
            }
            return state^0x12345678U;
        }
    }
}
