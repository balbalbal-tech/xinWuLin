namespace GsAiStaticRecovery.AttackNotice;

/// <summary>All operations require one admitted native backing; no default identity,
/// relation, vtable, pool, or lifecycle implementation is supplied.</summary>
public interface IAttackNoticeNative
{
    ulong ReadPointer(ulong address);
    int ReadInt32(ulong address);
    void WriteInt32(ulong address,int value);
    int PredicateVirtual(ulong capturedFunction,ulong receiver);
    ulong Lookup4BB42E(ulong pool,int index);
    int ActionEquals4D4906(ulong actor,int action);
    int Index4D48BC(ulong actor);
    int Relation4C8F0A(ulong regionRoot,int ownerIndex,int sourceIndex,int zero);
    ulong Controller5CE6FC(ulong actor);
    ulong Owner4E3452(ulong controller);
    void DispatchSlot8(ulong capturedFunction,ulong strategy,int eventId,ulong originalSource,
        ulong owner,ulong holder4Address,ulong holder8Address);
}

public static class AttackNoticeGate
{
    const ulong GlobalGot=0x1e8e4c8;
    // Original 58BA7E through inclusive RET 58BCAC. Void native call, not accepted-damage receipt.
    public static void Notify58BA7E(IAttackNoticeNative n,ulong holder,ulong originalSource)
    {
        System.ArgumentNullException.ThrowIfNull(n); // NEW managed dependency guard only.
        if(originalSource==0)return;
        ulong candidate=0;
        ulong table=n.ReadPointer(originalSource);
        ulong function=n.ReadPointer(unchecked(table+0x10));
        if(n.PredicateVirtual(function,originalSource)!=0)candidate=originalSource;
        else
        {
            table=n.ReadPointer(originalSource);
            function=n.ReadPointer(unchecked(table+8));
            if(n.PredicateVirtual(function,originalSource)!=0)
            {
                int index=n.ReadInt32(unchecked(originalSource+0x178));
                ulong global=n.ReadPointer(GlobalGot);
                ulong pool=n.ReadPointer(unchecked(global+0x12a9e8));
                candidate=n.Lookup4BB42E(pool,index);
            }
        }
        if(candidate==0)return;
        if(n.ReadPointer(unchecked(holder+0xa8))==0)return;
        if(n.ActionEquals4D4906(n.ReadPointer(unchecked(holder+0xb8)),5)!=0)return;
        if(n.ActionEquals4D4906(n.ReadPointer(unchecked(holder+0xb8)),6)!=0)return;
        int sourceIndex=n.Index4D48BC(candidate);
        int ownerIndex=n.Index4D48BC(n.ReadPointer(unchecked(holder+0xb8)));
        ulong region=unchecked(n.ReadPointer(GlobalGot)+0x28);
        int relation=n.Relation4C8F0A(region,ownerIndex,sourceIndex,0);
        if((relation&0x62001)!=0)
        {
            ulong controller=n.Controller5CE6FC(candidate);
            if(controller==0)return;
            candidate=n.Owner4E3452(controller);
            if(candidate==0)return;
            sourceIndex=n.Index4D48BC(candidate);
            ownerIndex=n.Index4D48BC(n.ReadPointer(unchecked(holder+0xb8)));
            region=unchecked(n.ReadPointer(GlobalGot)+0x28);
            relation=n.Relation4C8F0A(region,ownerIndex,sourceIndex,0);
        }
        if(relation!=8)return; // exact value, not an enemy-bit test.
        n.WriteInt32(unchecked(holder+0x2c),0);
        ulong capturedStrategy=n.ReadPointer(unchecked(holder+0xa8));
        table=n.ReadPointer(capturedStrategy);
        function=n.ReadPointer(unchecked(table+8));
        ulong owner=n.ReadPointer(unchecked(holder+0xb8));
        ulong receiver=n.ReadPointer(unchecked(holder+0xa8));
        // Native passes ORIGINAL source here, not the normalized candidate used for relation.
        n.DispatchSlot8(function,receiver,0,originalSource,owner,unchecked(holder+4),unchecked(holder+8));
    }
}
