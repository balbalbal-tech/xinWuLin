namespace GsAiStaticRecovery.CandidateGate;

// Static recovery only: no production storage, runtime binding or original execution.
public static class CandidateGateCore
{
    // 5d0b00..5d0b8c. Canonical result0/1, arbitrary nonzero virtual result accepts.
    public static int Gate5D0B00(IGateActorImage actor)
    {
        if(Flags4D48E2(actor,8)!=0)return 0;
        if(Current5D6EF0(actor)!=null)
        {
            IGateStrategyImage? current=Current5D6EF0(actor); // do not reuse first pointer
            // No second null guard exists in the source. Ordinary domain requires
            // a valid second receiver. Managed faults are not native fault equivalence.
            IGateVTableImage table=current!.ReadVTable00();
            IGateVirtual20 target=table.ReadSlot20();
            if(target.Invoke(current,0)==0)return 0;
        }
        return 1;
    }

    // 4d48e2..4d4906: complete pure getter/mask leaf, not unknown Action policy.
    public static int Flags4D48E2(IGateActorImage actor,int mask)
        =>(actor.ReadI32(0x1448)&mask)!=0?1:0;

    // 5d6ef0..5d6f05: original receiver holder=actor+EF8; QWORD holder+A8.
    // This managed projection accepts actor to avoid inventing subobject storage.
    public static IGateStrategyImage? Current5D6EF0(IGateActorImage actor)
        =>actor.ReadCurrentStrategyFA0();

    // Conditional leaf ONLY when the resolved native virtual target is E0B96C.
    // No automatic registry/type dispatch is provided.
    public static int SelectorE0B96C(IGateStrategyImage strategy,int selector)
    {
        if(selector<0)return -1;
        if(selector>0)return -1;
        return strategy.ReadI32(8);
    }

    // Three distinct18-byte native leaves, each MOV EAX,0; RET after its prologue.
    // These are instruction-proven constants, NOT defaults for an unknown target.
    public static int Selector560C70(IGateStrategyImage strategy,int selector)=>0;
    public static int Selector8D5B24(IGateStrategyImage strategy,int selector)=>0;
    public static int Selector59B2E6(IGateStrategyImage strategy,int selector)=>0;
}
