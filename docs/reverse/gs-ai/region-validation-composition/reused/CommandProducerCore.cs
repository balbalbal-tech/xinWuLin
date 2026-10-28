using GsAiStaticRecovery.RecursivePredicate;
namespace GsAiStaticRecovery.CommandProducer;

// Request/queue producer projection only. No claim of acceptance, consumption,
// movement, actual skill execution, damage or portable native return semantics.
public sealed class CommandProducerCore
{
    readonly ICommandRoots roots;readonly ICommandProducerNative n;
    public CommandProducerCore(ICommandRoots roots,ICommandProducerNative native)
    {this.roots=roots??throw new ArgumentNullException(nameof(roots));n=native??throw new ArgumentNullException(nameof(native));}

    // 5ACA52..5ACCE2. P6/P7 are captured byte arguments but not subsequently used
    // in this FDE. Six DWORDs, not those bytes, form the stored command record.
    public void Request5ACA52(ICommandActorImage actor,CommandRequest32 request)
    {
        if((actor.ReadI32(0x1448)&0x100000)!=0)return;
        if(n.Gate5ACCE2(actor,request.Command,request.P1,request.P2,request.P3,request.P4)==0)return;
        int index=Index13C_4B9F08(actor);
        IPredicatePoolImage? pool=roots.ReadGlobalVariable().ReadRelatedPool12A9E0();
        IPredicateActorImage? related=PoolLookup4D4F3C(pool,index);
        if(related!=null&&RelatedFlags4D49B8(related,0x40000)!=0&&request.Command!=8&&request.Command!=9)return;

        int p4=request.P4;
        if(request.Command==2&&actor.ReadI32(0x140)==7)
        {
            ICommandSkillImage? skill=CurrentSkill5D74F8(actor);
            if(skill!=null)
            {
                ICommandVirtual10 first=skill.ReadVTable00().ReadSlot10();
                if(first.Invoke(skill,4)==20)
                {
                    // Resolve a FRESH vtable/slot before observing the signed level.
                    ICommandVirtual18 second=skill.ReadVTable00().ReadSlot18();
                    int level=actor.ReadI8(0x138a);
                    if(second.Invoke(skill,0x42,level)<0)p4=actor.ReadI32(0x1300);
                }
            }
        }
        if(request.Command==8||request.Command==9)CommandQueueCore.Clear5DAB2A(actor.QueueAddress144C());
        if(request.Command==2&&RecursivePredicateCore.ActionEquals4D4906(actor,23)!=0)
            _=n.Action23Effect5BB940(actor); // return unused, effects not presumed
        ICommandSlotImage? slot=CommandQueueCore.Append5DAA0C(actor.QueueAddress144C());
        if(slot==null)return;
        slot.WriteI32(0,request.Command);
        slot.WriteI32(4,request.P1);
        slot.WriteI32(8,request.P2);
        slot.WriteI32(12,request.P3);
        slot.WriteI32(16,p4);
        slot.WriteI32(20,request.P5);
        if(Flags138And200_4B9EEE(actor)!=0)
        {
            int current=actor.ReadI32(0x1448);
            actor.WriteI32(0x1448,current&unchecked((int)0xfff7ffff));
        }
        Stamp5CDF62(actor);
        object? unusedFrameReceiver=roots.ReadWorldSetRootAddress();
        int frame=Frame4D4A8A(unusedFrameReceiver);
        actor.WriteI32(0x18e4,frame);
    }

    // 5D74F8..5D758E. Repeated action observations, signed BYTE then signed WORD,
    // then fresh skill-manager root. Lookup itself remains a mandatory boundary.
    public ICommandSkillImage? CurrentSkill5D74F8(ICommandActorImage actor)
    {
        if(actor.ReadI32(0x140)!=7&&actor.ReadI32(0x140)!=8&&actor.ReadI32(0x140)!=15&&
           actor.ReadI32(0x140)!=14&&actor.ReadI32(0x140)!=16)return null;
        int level=actor.ReadI8(0x138a);
        int id=actor.ReadI16(0x1388);
        return roots.ReadSkillManager().Lookup6C0140(id,level,0,-1);
    }
    public static int Index13C_4B9F08(ICommandActorImage actor)=>actor.ReadI32(0x13c);
    // 4D4F3C's complete61 native bytes equal4BB42E byte-for-byte. Reuse that
    // exact compiled source under identical pool/index/address-layout contracts.
    public static IPredicateActorImage? PoolLookup4D4F3C(IPredicatePoolImage? pool,int index)
        =>RecursivePredicateCore.PoolLookup4BB42E(pool,index);
    public static int RelatedFlags4D49B8(IPredicateActorImage related,int mask)
        =>(related.ReadI32(0x8720c)&mask)!=0?1:0;
    public static int Flags138And200_4B9EEE(ICommandActorImage actor)=>actor.ReadI32(0x138)&0x200;
    public void Stamp5CDF62(ICommandActorImage actor)
    {int frame=roots.ReadGlobalVariable().ReadI32(0x1c);actor.WriteI32(0x18d8,frame);}
    // Receiver is saved but not read by the native FDE. Caller root observation
    // still occurs before this helper's separate global root and frame load.
    public int Frame4D4A8A(object? unusedReceiver)=>roots.ReadGlobalVariable().ReadI32(0x1c);
}
