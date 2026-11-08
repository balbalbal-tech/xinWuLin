namespace Jianxia2.SourceComponents;
public sealed partial class NpcDefendTemplateLookup
{
    private readonly Dictionary<uint,byte> fields=new();
    private readonly byte fallback4C;
    // Explicitly complete observed key->field projection plus actual fallback observation.
    public NpcDefendTemplateLookup(IEnumerable<KeyValuePair<uint,byte>> observed,byte observedFallback4C)
    {
        fallback4C=observedFallback4C;
        foreach(var entry in observed)if(!fields.TryAdd(entry.Key,entry.Value))throw new ArgumentException("Duplicate keys cannot describe a complete observed map snapshot.");
    }
    // Reached loader insertion after a row's parsing/key production succeeded.
    // Existing keys retain the old payload, including a different defense byte.
    public bool InsertReachedParsedTemplate(ReadOnlySpan<byte> name,int parsedDefenseColumn3)
    {
        if(name.IsEmpty||name[0]==0)throw new ArgumentException("Empty-name rows cannot reach loader insertion.");
        uint key=NameKey(name);
        return fields.TryAdd(key,unchecked((byte)parsedDefenseColumn3));
    }
    public int Count=>fields.Count;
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
