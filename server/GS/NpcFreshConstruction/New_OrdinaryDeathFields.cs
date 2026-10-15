namespace Jianxia2.Server.GS.Actors;

public sealed partial class Recovered_NpcFreshConstruction
{
    // Only source-known empty current children are admitted. These are the same
    // constructed children, inspected through the current root, not fresh replicas.
    internal bool NewOrdinaryDeathChildrenEmpty(object owner)
    {
        NewAssertAuthority(owner);
        bool Zero(int o,int n)=>NewTryReadScalar(owner,o,n,out var b)&&b==0;
        bool Relative(int o,int target)
        {
            for(int i=0;i<8;i++){var b=ReadCurrent(o+i);if(!b.IsKnown||b.ReferenceTag!="npc"||b.ReferenceOffset!=(ulong)target)return false;}
            return true;
        }
        if(!Relative(0xc60,0xc70)||!Zero(0xc68,8)||!Zero(0xc78,8)||!Relative(0xc80,0xc58) ||
           !Relative(0x12e8,0)||!Zero(0x1218,8)||!Zero(0x1228,8)||!Zero(0x1230,8)||!Zero(0x1238,8))return false;
        foreach(int b in new[]{0xda8,0xd48,0xd78,0xac0,0xe98,0x1258,0x1288})
            if(!Zero(b+0x10,8)||!Zero(b+0x28,8)||!Relative(b+0x18,b+8)||!Relative(b+0x20,b+8))return false;
        foreach(int o in new[]{0x1240,0x1244,0x1248,0x124c,0x12b8,0x12bc,0x12c0,0x12c4,0x12c8,0x12cc,0x12d0,0x12d4,0x12d8,0x12dc})
            if(!Zero(o,4))return false;
        return Zero(0x1250,1)&&Zero(0x12e0,2);
    }
    internal void NewCommitOrdinaryDeathReadiness(object owner,uint frame)
    {
        // 5ae9ee ->5ab1b0(reason8): stationary action0 returns at5ab955
        // after these two mandatory globalFrame1c stamps; no skill interruption.
        NewFiniteScalar(owner,0x18e4,4,frame); //5ab288 ->4d4a8a
        NewFiniteScalar(owner,0x18d8,4,frame); //5cdf78
    }
    internal void NewSetOrdinaryLastHitDirection(object owner,sbyte direction)
    {
        if(direction is <0 or >=64)throw new ArgumentOutOfRangeException(nameof(direction));
        NewFiniteScalar(owner,0x95,1,(byte)direction);
    }
    internal void NewCommitOrdinaryDeathMarkers(object owner)
    {
        NewFiniteScalar(owner,0x138c,2,0);NewFiniteScalar(owner,0x138e,1,0);
    }
    internal void NewCommitOrdinaryDeathAiClear(object owner)
    {
        foreach(int o in new[]{0xf00,0xf04,0xf08,0xf20,0xf60,0xf64,0xf1c,0xf24,0xf68})NewFiniteScalar(owner,o,4,0);
        for(int i=0;i<0x1c;i++)NewFiniteScalar(owner,0xf6c+i,1,0);
    }
    internal void NewRepeatOrdinaryEmptyAttributeClear(object owner)
    {
        NewAssertAuthority(owner);
        // 60df58's empty list has no node callbacks. Each of its five trees still
        // performs the source left/root/right/count stores; color is unchanged.
        foreach(int b in new[]{0xda8,0xd48,0xd78,0xac0,0xe98})
        {
            RepeatReference(b+0x18,b+8);NewFiniteScalar(owner,b+0x10,8,0);
            RepeatReference(b+0x20,b+8);NewFiniteScalar(owner,b+0x28,8,0);
        }
        void RepeatReference(int offset,int target)
        {
            // Preflight proved this same held pointer. Re-store its identity rather
            // than manufacture a native address or replace its actual child.
            for(int i=0;i<8;i++)WriteCurrent(offset+i,new(offset+i,true,null,"npc",(ulong)target));
        }
    }
    internal void NewCommitOrdinaryDeathZ(object owner)=>NewFiniteScalar(owner,0x88,4,0);
    internal void NewCommitOrdinaryDeathLastFields(object owner)
    {
        // 5e2022, actual empty child1240 scalar reset, preserving its tree headers.
        foreach(int o in new[]{0x1248,0x124c})NewFiniteScalar(owner,o,4,0);
        NewFiniteScalar(owner,0x1250,1,0);
        foreach(int o in new[]{0x1240,0x1244})NewFiniteScalar(owner,o,4,0);
        for(int i=0;i<0x2a;i++)NewFiniteScalar(owner,0x12b8+i,1,0);
        for(int i=0;i<11;i++)NewFiniteScalar(owner,0x184c+4*i,4,uint.MaxValue);
        for(int i=0;i<44;i++)NewFiniteScalar(owner,0x1878+i,1,0);
        // Empty vector1228 clear repeats end=begin (both proved null).
        NewFiniteScalar(owner,0x1230,8,0);
        NewFiniteScalar(owner,0x1358,4,0);NewFiniteScalar(owner,0x135c,4,0);
        NewFiniteScalar(owner,0x18ac,4,54);
    }
    internal void NewCommitOrdinaryCommand9Deadline(object owner,int deadline)
        =>NewFiniteScalar(owner,0x18ac,4,unchecked((uint)deadline));
    internal void NewCommitOrdinaryCommand9LastFields(object owner,int remaining)
    {
        if(remaining>0)NewFiniteScalar(owner,0x1844,4,unchecked((uint)(remaining-1)));
        NewFiniteScalar(owner,0xf82,1,100);
    }
}
