namespace Jianxia2.Server.GS.Actors;

public sealed partial class Recovered_NpcFreshConstruction
{
    // NEW finite profile admission of the exact original autoexec literal. This
    // commits only E4B17C/E4B185/E4B1AB's path and ID effects, not a VM or EF8.
    private static readonly byte[] learningScriptPath=Convert.FromHexString(
        "5c7363726970745cd6d0d4adb6fec7f85cb3c9b6bc5c6e70635ccad5b8fbd1a7cfb02e6c7561");
    private bool learningScriptBound;
    internal void NewBindFixedLearningScript(object owner)
    {
        NewAssertAuthority(owner);
        if(learningScriptBound || CurrentIdentityAt08!=24860 || CurrentIndexAt0c<=0 ||
           CurrentKindAt15c!=0 || ReadKnownDword(0x138)!=0 ||
           ReadCurrent(0x1058).Value!=0 || ReadKnownDword(0x10f8)!=0)
            throw new InvalidOperationException("fixed_learning_script_fresh_owner_required");
        // strncpy pads its entire 80-byte destination. The separate intervening
        // +10A8..+10F7 region remains untouched and source-unknown where applicable.
        for(int i=0;i<80;i++)
        {
            byte b=i<learningScriptPath.Length?learningScriptPath[i]:(byte)0;
            WriteCurrent(0x1058+i,new(0x1058+i,true,b,null,null));
        }
        WriteCurrent(0x10a7,new(0x10a7,true,0,null,null));
        const uint id=0x4d26ea8f;
        for(int i=0;i<4;i++)WriteCurrent(0x10f8+i,new(0x10f8+i,true,unchecked((byte)(id>>(i*8))),null,null));
        learningScriptBound=true;
    }
    internal uint NewReadFixedLearningScript(object owner)
    {
        NewAssertAuthority(owner);
        if(!learningScriptBound || CurrentIdentityAt08!=24860 || CurrentIndexAt0c<=0)
            throw new InvalidOperationException("fixed_learning_script_not_bound");
        for(int i=0;i<80;i++)
        {
            var b=ReadCurrent(0x1058+i);
            byte expected=i<learningScriptPath.Length?learningScriptPath[i]:(byte)0;
            if(!b.IsKnown || b.Value!=expected || b.ReferenceTag is not null)
                throw new InvalidOperationException("fixed_learning_script_path_changed");
        }
        var id=ReadKnownDword(0x10f8);
        if(id!=0x4d26ea8f)throw new InvalidOperationException("fixed_learning_script_id_changed");
        return id;
    }
}
