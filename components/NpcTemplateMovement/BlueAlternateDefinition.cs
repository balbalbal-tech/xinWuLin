namespace Jianxia2.SourceComponents;
public interface IBlueAlternateDefinitionOwner
{
    ushort ReadWord1394(); byte ReadByte1396();
}
// NEW reached-branch result, not a skill, owner capability, or complete cast-admission result.
public readonly record struct BlueAlternateDefinitionResult<T>(bool ContinuesAt6a0ad6,int Id,int Level,T? Definition) where T:class;
public static class BlueAlternateDefinition
{
    // After the real target prefix has returned; stops BEFORE association/type dispatch at6a0ad6.
    public static BlueAlternateDefinitionResult<T> RunReached6a0a55<T>(IBlueAlternateDefinitionOwner owner,
        Func<int,int,int,int,T?> lookup6c0140) where T:class
    {
        int id=unchecked((short)owner.ReadWord1394());
        int level=owner.ReadByte1396(); // Always read, even for a nonpositive ID. Unsigned, unlike138A.
        if(id<=0)return new(true,id,level,null);
        T? definition=lookup6c0140(id,level,0,-1);
        return new(definition is not null,id,level,definition);
    }
}
