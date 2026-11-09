namespace Jianxia2.SourceComponents;
public interface IEffectConstructionCalls
{
    byte ReadSourceD2(object source);
    int QueryFamily6166da(int skill);
    int QueryFamilyRule6c3cc8(int family);
    object? ResolveSkill6c0140(int skill,int level,int arg3,int arg4);
    int QueryVirtual10(object skill,int selector);
}
public sealed partial class ActivationRecord
{
    public byte Field30 {get;private set;}
    public byte Field31 {get;private set;}
    public byte Field32 {get;private set;}=20;
    public byte Field33 {get;private set;}=8;
    public byte Field35 {get;private set;}
    public byte FlagDC {get;private set;}
    public int Field20 {get;private set;}
    public bool ConstructionFaulted {get;private set;}
    private bool fieldsStarted,fieldsCompleted,factoryCreated;
    private int constructionTime10,constructionArgument28;
    // Successful allocation/constructor and preceding target/special gates assumed reached.
    public static ActivationRecord CreateReached70f453(ReadOnlySpan<byte> sourceItems,int requestedCount,int skill)
    {
        int count=unchecked((uint)requestedCount)>20?20:requestedCount;
        if(sourceItems.Length<count*8)throw new ArgumentException("NEW complete source copy domain.");
        byte[] items=new byte[160];sourceItems[..(count*8)].CopyTo(items);
        return new ActivationRecord(items){Skill18=skill,Count34=(byte)count,factoryCreated=true};
    }
    // Source captured by previous slice. Stops70f662 BEFORE time/routing branches.
    public void PopulateReached70f511(int time10,int levelArgument,int argument38,int argument28,IEffectConstructionCalls calls)
    {
        if(Owned||!captureCompleted||SourceCaptureFaulted||fieldsStarted)throw new InvalidOperationException("NEW reached unpublished continuation required.");
        ArgumentNullException.ThrowIfNull(calls);fieldsStarted=true;
        try
        {
            if(capturedSource is not null&&calls.ReadSourceD2(capturedSource)==12)
                if(calls.QueryFamilyRule6c3cc8(calls.QueryFamily6166da(Skill18))!=0)FlagDC=1;
            if(unchecked((uint)Skill18)<=9999)
            {
                object? skill=calls.ResolveSkill6c0140(Skill18,1,0,-1);
                if(skill is not null)
                {
                    Field30=unchecked((byte)calls.QueryVirtual10(skill,0x18));
                    Field31=unchecked((byte)calls.QueryVirtual10(skill,0x19));
                    Field32=unchecked((byte)calls.QueryVirtual10(skill,6));
                    Field33=unchecked((byte)calls.QueryVirtual10(skill,7));
                }
            }
            deadline2C=time10;level1C=levelArgument;Field35=unchecked((byte)argument38);Field20=argument28;constructionTime10=time10;constructionArgument28=argument28;fieldsCompleted=true;
        }
        catch{ConstructionFaulted=true;throw;}
    }
}
