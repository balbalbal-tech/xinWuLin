using System.Buffers.Binary;
namespace Jianxia2.SourceComponents;
public interface IBlueAdmissionNpc
{
    int ReadField(int offset); int Flags4d48e2(int mask); int Template4d48ce();
    ReadOnlyMemory<byte> NameAc();
}
public interface IBlueAdmissionCalls
{
    IBlueAdmissionNpc? Lookup4bb42e(int index);
    int Select9060e8(int level);
    ushort ReadSelectedWord(int selected,int offset);
    int ReadFrame1c(); int History90c6d4(int world,int template);
    int Count5d78e4(int world,int template); int Name90c752(int world,ReadOnlyMemory<byte> name);
    int Rand100();
}
public static class NpcBlueAdmission
{
    public static bool Run905e4a(int index,IBlueAdmissionCalls calls)
    {
        var npc=calls.Lookup4bb42e(index);if(npc is null||npc.ReadField(0x15c)!=0)return false;
        if(npc.Flags4d48e2(0x4000)!=0)return false;
        int selected=calls.Select9060e8(unchecked((short)npc.ReadField(0xd6)));if(selected==-1)return false;
        int world=npc.ReadField(0x74),frame=calls.ReadFrame1c();
        int history=calls.History90c6d4(world,npc.Template4d48ce());
        int delay=calls.ReadSelectedWord(selected,0x22)*1080;
        if(frame>0&&unchecked(frame-history)<delay)return false;
        int count=calls.Count5d78e4(world,npc.Template4d48ce());
        int percentage=calls.ReadSelectedWord(selected,0x1e);
        int limit=unchecked(unchecked(percentage*calls.Name90c752(world,npc.NameAc()))/100+1);
        if(calls.ReadSelectedWord(selected,0x20)<limit)limit=calls.ReadSelectedWord(selected,0x20);
        if(count>=limit)return false;
        int probability=calls.ReadSelectedWord(selected,0x1c);
        return calls.Rand100()<probability;
    }
    // Already converted Name fields, not raw INI values. NEW bounded-memory domain.
    public static int Name90c752(ReadOnlyMemory<byte> convertedTable,Func<int> readAd8,ReadOnlySpan<byte> nulName)
    {
        int end=nulName.IndexOf((byte)0);if(end<0)throw new ArgumentException("Need observed NUL-terminated NPC name.");
        for(int i=0;readAd8()>i;i++)
        {
            long offset=(long)i*44;
            if(offset+44>convertedTable.Length)throw new NotSupportedException("Original AD8 scan exceeds observed AE0 storage; not silently capped to AD4.");
            var row=convertedTable.Span.Slice((int)offset,44);int stop=row[..32].IndexOf((byte)0);
            if(stop<0)throw new NotSupportedException("Original strcmp outside observed name field is not reconstructed.");
            if(row[..stop].SequenceEqual(nulName[..end]))return BinaryPrimitives.ReadInt32LittleEndian(row[40..]);
        }
        return 0;
    }
}
