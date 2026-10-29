namespace GsAiStaticRecovery.EventRouter;

/// <summary>Required one-backing memory and admitted dynamic dispatch. This interface
/// never treats an arbitrary function pointer as known recovered code.</summary>
public interface IAiEventRouterNative
{
    ulong ReadPointer(ulong address);
    int ReadInt32(ulong address);
    void WriteInt32(ulong address,int value);
    int PredicateVirtual(ulong capturedFunction,ulong receiver);
    ulong Lookup4BB42E(ulong pool,int index);
    int DispatchMember(ulong capturedFunction,ulong adjustedReceiver,ulong normalizedSource,ulong normalizedOwner);
}

public static class AiEventRouter
{
    const ulong GlobalGot=0x1e8e4c8;
    // Original E08D96 through inclusive RET E09050. The native fifth/sixth
    // pointer arguments are saved in the prologue but not consumed by this body.
    public static int RouteE08D96(IAiEventRouterNative n,ulong strategy,int eventId,ulong source,ulong owner)
    {
        System.ArgumentNullException.ThrowIfNull(n); // NEW managed dependency guard only.
        ulong normalizedSource=Normalize(n,source);
        // Original normalizes owner even when the source normalization returned zero.
        ulong normalizedOwner=Normalize(n,owner);
        if(normalizedSource==0 || normalizedOwner==0)return 0;
        ulong global=n.ReadPointer(GlobalGot);
        int frame=n.ReadInt32(unchecked(global+0x1c));
        n.WriteInt32(unchecked(normalizedOwner+0xf20),frame);
        // The frame write precedes event validation and null-member checks.
        int memberOffset;
        if(eventId==0)memberOffset=0x20;
        else if(eventId==1)memberOffset=0x30;
        else if(eventId==2)memberOffset=0x40;
        else return 0;
        ulong memberAddress=unchecked(strategy+(ulong)memberOffset);
        if(n.ReadPointer(memberAddress)==0)return 0;
        ulong function;
        if((n.ReadPointer(memberAddress)&1)!=0)
        {
            ulong firstAdjustment=n.ReadPointer(unchecked(memberAddress+8));
            ulong table=n.ReadPointer(unchecked(strategy+firstAdjustment));
            ulong freshToken=n.ReadPointer(memberAddress);
            function=n.ReadPointer(unchecked(table+freshToken-1));
        }
        else function=n.ReadPointer(memberAddress);
        ulong finalAdjustment=n.ReadPointer(unchecked(memberAddress+8));
        ulong receiver=unchecked(strategy+finalAdjustment);
        return n.DispatchMember(function,receiver,normalizedSource,normalizedOwner);
    }

    private static ulong Normalize(IAiEventRouterNative n,ulong actor)
    {
        // Unlike the outer 58BA7E gate this router tests virtual+8 BEFORE +10.
        // There is no native actor-null guard; admission is an external requirement.
        ulong table=n.ReadPointer(actor);
        ulong function=n.ReadPointer(unchecked(table+8));
        if(n.PredicateVirtual(function,actor)!=0)
        {
            int index=n.ReadInt32(unchecked(actor+0x178));
            ulong global=n.ReadPointer(GlobalGot);
            ulong pool=n.ReadPointer(unchecked(global+0x12a9e8));
            return n.Lookup4BB42E(pool,index);
        }
        table=n.ReadPointer(actor);
        function=n.ReadPointer(unchecked(table+0x10));
        return n.PredicateVirtual(function,actor)!=0?actor:0;
    }
}
