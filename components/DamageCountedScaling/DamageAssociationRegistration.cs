using System.Buffers.Binary;
namespace Jianxia2.SourceComponents;
public interface IAssociationNpcIdentity
{
    int ReadIndex4d48bc();
    int ReadIdentity4b9eca();
}
public interface IAssociationNewNpc : IAssociationNpcIdentity
{
    void WriteOwnerIndexE8(int value);
    void WriteOwnerIdentityEc(int value);
}
// NEW finite managed vector owner, with native 84-byte entry values and live reads.
public sealed class DamageAssociationList : IHeldDamageEntries
{
    private readonly List<byte[]> entries=new();
    public int ReadCount52cf82()=>entries.Count;
    public HeldDamageEntry ReadEntry52cfbc(int index)
    {
        var bytes=entries[index];
        return new(BinaryPrimitives.ReadInt32LittleEndian(bytes),BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(8)));
    }
    public byte[] SnapshotEntry(int index)=>(byte[])entries[index].Clone();
    public void Append955efc(ReadOnlySpan<byte> entry)
    {
        if(entry.Length!=84)throw new ArgumentException("Complete reached 84-byte entry required.");
        entries.Add(entry.ToArray());
    }
}
public sealed partial class DamageAssociationRegistration
{
    private IAssociationNewNpc? boundNpc;
    public bool Started {get;private set;}
    public bool Appended {get;private set;}
    public bool BoundBefore94f5b7 {get;private set;}
    public bool Faulted {get;private set;}
    public void RunReached94f49e(IAssociationNewNpc npc,IAssociationNpcIdentity source,
        DamageAssociationList list,int classificationKey,ushort skillId,byte level,
        ReadOnlySpan<byte> reachedEntry,ReadOnlySpan<byte> reachedPayload68)
    {
        if(Started)throw new InvalidOperationException("Registration attempt cannot be replayed.");
        if(reachedEntry.Length!=84||reachedPayload68.Length!=68)
            throw new ArgumentException("Complete observed entry/payload required; no implicit zero initialization.");
        Started=true;
        try
        {
            byte[] entry=reachedEntry.ToArray();
            BinaryPrimitives.WriteInt32LittleEndian(entry,npc.ReadIndex4d48bc());
            BinaryPrimitives.WriteInt32LittleEndian(entry.AsSpan(4),npc.ReadIdentity4b9eca());
            BinaryPrimitives.WriteInt32LittleEndian(entry.AsSpan(8),classificationKey);
            BinaryPrimitives.WriteUInt16LittleEndian(entry.AsSpan(12),skillId);entry[14]=level;
            reachedPayload68.CopyTo(entry.AsSpan(16)); // byte15 remains the reached prior byte
            list.Append955efc(entry);Appended=true;
            npc.WriteOwnerIndexE8(source.ReadIndex4d48bc());
            npc.WriteOwnerIdentityEc(source.ReadIdentity4b9eca());
            boundNpc=npc;boundSource=source;boundSkill=skillId;boundLevel=level;
            BoundBefore94f5b7=true;
        }
        catch{Faulted=true;throw;}
    }
}
