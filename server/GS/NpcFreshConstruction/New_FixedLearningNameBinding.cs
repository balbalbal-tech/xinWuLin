namespace Jianxia2.Server.GS.Actors;

public sealed partial class Recovered_NpcFreshConstruction
{
    private static readonly byte[] fixedLearningName=Convert.FromHexString("c0eeb7e1cad5");
    private bool fixedLearningNameBound;
    internal void NewBindFixedLearningName(object owner)
    {
        NewAssertAuthority(owner);
        if(fixedLearningNameBound||CurrentIdentityAt08!=24860||CurrentIndexAt0c<=0||CurrentKindAt15c!=0||
           ReadKnownDword(0x138)!=0||!ReadCurrent(0xac).IsKnown||ReadCurrent(0xac).Value!=0)
            throw new InvalidOperationException("fixed_learning_name_fresh_owner_required");
        // Original CreateNpc E399AB strncpy(name,32), then E399B7 terminal NUL.
        for(int i=0;i<32;i++)
            WriteCurrent(0xac+i,new(0xac+i,true,i<fixedLearningName.Length?fixedLearningName[i]:(byte)0,null,null));
        WriteCurrent(0xcb,new(0xcb,true,0,null,null));
        fixedLearningNameBound=true;
    }
    internal byte[] NewReadFixedLearningName(object owner)
    {
        NewAssertAuthority(owner);
        if(!fixedLearningNameBound||CurrentIdentityAt08!=24860||CurrentIndexAt0c<=0)
            throw new InvalidOperationException("fixed_learning_name_not_bound");
        for(int i=0;i<32;i++)
        {
            var value=ReadCurrent(0xac+i);
            byte expected=i<fixedLearningName.Length?fixedLearningName[i]:(byte)0;
            if(!value.IsKnown||value.Value!=expected||value.ReferenceTag is not null)
                throw new InvalidOperationException("fixed_learning_name_changed");
        }
        return (byte[])fixedLearningName.Clone();
    }
}
