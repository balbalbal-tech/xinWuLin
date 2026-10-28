using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.RecursivePredicate;
namespace GsAiStaticRecovery.CommandConsumer;

// Full5AF3CC..5AFB19 control/observation projection. All unknown native execution
// and actual storage remain required. No claim of cast, damage, delivery or ABI return.
public sealed class ConsumerCore
{
    readonly IConsumerRoots roots;readonly IConsumerMemory memory;readonly IConsumerNative n;
    readonly IConsumerFloat32 fp;readonly IConsumerConstantImage constants;
    public ConsumerCore(IConsumerRoots roots,IConsumerMemory memory,IConsumerNative native,IConsumerFloat32 fp,IConsumerConstantImage constants)
    {
        this.roots=roots??throw new ArgumentNullException(nameof(roots));this.memory=memory??throw new ArgumentNullException(nameof(memory));
        n=native??throw new ArgumentNullException(nameof(native));this.fp=fp??throw new ArgumentNullException(nameof(fp));this.constants=constants??throw new ArgumentNullException(nameof(constants));
    }
    public void ConsumeOne5AF3CC(IConsumerActorImage actor)
    {
        ICommandSlotImage? slot=ConsumerQueueCore.Peek5DAA8E(actor.QueueAddress144C());
        if(slot==null||n.Gate5AE9EE(actor,slot)==0)return;
        // Three INTERLEAVED QWORD copies, not an atomic/preloaded24-byte snapshot.
        actor.WriteU64(0x12f0,memory.ReadSlotU64(slot,0));
        actor.WriteU64(0x12f8,memory.ReadSlotU64(slot,8));
        actor.WriteU64(0x1300,memory.ReadSlotU64(slot,16));
        ConsumerQueueCore.Pop5DAACC(actor.QueueAddress144C());
        CopyActor24(actor,0x12f0,0x1308); // AFTER pop, BEFORE dispatch
        if(n.Dispatch5AE43E(actor)==0)return; // already popped; no rollback
        CopyActor24(actor,0x12f0,0x1320); // freshly observed post-dispatch snapshot
        if(actor.ReadI32(0x12f0)==3||actor.ReadI32(0x12f0)==25)NormalizeSkillRegion(actor);
        if(CommandProducerCore.Flags138And200_4B9EEE(actor)==0&&
            (actor.ReadI32(0x12f0)==2||actor.ReadI32(0x12f0)==18||actor.ReadI32(0x12f0)==24))
            actor.WriteI32(0x12fc,unchecked(RecursivePredicateCore.Attribute4D483A(actor,0x99)<<16));
        if(CommandProducerCore.Flags138And200_4B9EEE(actor)!=0)
        {
            IPredicateActorImage? related=n.Resolve5FFB94(actor);if(related==null)return;
            int compared=related.ReadI32(0x5b20);
            int uid=RecursivePredicateCore.Dword08_4B9ECA(actor);
            if(compared==uid)return;
        }
        // Both source send arms load arguments in this reverse field order, and
        // only then fetch the global-function sender root/address. Not delivery proof.
        int p5=actor.ReadI32(0x1304),p4=actor.ReadI32(0x1300),p3=actor.ReadI32(0x12fc);
        int p2=actor.ReadI32(0x12f8),p1=actor.ReadI32(0x12f4);
        byte command=unchecked((byte)actor.ReadI32(0x12f0));
        roots.ReadPacketSender2950().Send64935A(actor,command,p1,p2,p3,p4,p5);
    }
    static void CopyActor24(IConsumerActorImage a,int from,int to)
    {
        a.WriteU64(to,a.ReadU64(from));
        a.WriteU64(to+8,a.ReadU64(from+8));
        a.WriteU64(to+16,a.ReadU64(from+16));
    }
    // This is an explicit source-region helper, NOT a claimed native function.
    void NormalizeSkillRegion(IConsumerActorImage a)
    {
        short actualId=a.ReadI16(0x1388);sbyte actualLevel=a.ReadI8(0x138a);byte opaque=unchecked((byte)a.ReadI8(0x13c0));
        a.WriteI32(0x12fc,unchecked((int)RecoveredCommandLeaves.EncodeActualSkill(actualId,actualLevel,opaque)));
        ICommandSkillImage? selected;
        if(a.ReadI16(0x1394)>0)
        {
            int level=a.ReadI8(0x138a);int id=a.ReadI16(0x1394);
            selected=roots.ReadSkillManager().Lookup6C0140(id,level,0,-1);
        }
        else
        {
            int level=a.ReadI8(0x138a);int id=a.ReadI16(0x1388);
            selected=roots.ReadSkillManager().Lookup6C0140(id,level,0,-1);
        }
        bool special=false;
        if(selected!=null)
        {
            ICommandVirtual10 type=selected.ReadVTable00().ReadSlot10();
            if(type.Invoke(selected,4)==20)
            {
                ICommandVirtual10 firstId=selected.ReadVTable00().ReadSlot10();
                special=firstId.Invoke(selected,0x12)>0;
            }
        }
        if(special)
        {
            // Level captured BEFORE the third fresh vtable/selector18 call.
            int level=a.ReadI8(0x138a);
            ICommandVirtual10 freshId=selected!.ReadVTable00().ReadSlot10();
            int id=freshId.Invoke(selected,0x12);
            ICommandSkillImage? replacement=roots.ReadSkillManager().Lookup6C0140(id,level,0,-1);
            if(replacement!=null)
            {
                ICommandSkillVTable table20=replacement.ReadVTable00();
                IConsumerVirtual20 fn20=memory.ReadSlot20(table20);
                int level20=a.ReadI8(0x138a);
                int first=fn20.Invoke(replacement,0x10,level20,a);
                ICommandVirtual18 fn18=replacement.ReadVTable00().ReadSlot18();
                int level18=a.ReadI8(0x138a);
                int second=fn18.Invoke(replacement,0x11,level18);
                int level0=a.ReadI8(0x138a),index0=a.ReadI32(0xc);
                int denominator0=n.Timing6AA83C(replacement,index0,level0,0,-1);
                int level1=a.ReadI8(0x138a),index1=a.ReadI32(0xc);
                int denominator1=n.Timing6AA83C(replacement,index1,level1,1,-1);
                int ratio0=Ratio(first,denominator0),ratio1=Ratio(second,denominator1);
                byte b0=unchecked((byte)a.ReadI8(0x1440));byte b1=unchecked((byte)a.ReadI8(0x1441));
                a.WriteI32(0x1300,PackTiming(b0,b1,ratio0,ratio1));
            }
            else
            {
                byte b0=unchecked((byte)a.ReadI8(0x1440));byte b1=unchecked((byte)a.ReadI8(0x1441));
                a.WriteI32(0x1300,unchecked(b0+(b1<<8)+0x0a0a0000));
            }
        }
        else
        {
            byte b0=unchecked((byte)a.ReadI8(0x1440));byte b1=unchecked((byte)a.ReadI8(0x1441));
            int first=a.ReadI32(0x1398),second=a.ReadI32(0x139c);
            a.WriteI32(0x1300,PackTiming(b0,b1,first,second));
        }
        a.WriteI32(0x1304,0);
        if(a.ReadI16(0x1394)>0)
        {
            ushort id=unchecked((ushort)a.ReadI16(0x1394));byte level=unchecked((byte)a.ReadI8(0x1396));
            a.WriteI32(0x1304,unchecked(0x40000000+id+(level<<16)));
        }
        n.AfterNormalization5D75D0(a);
        if(CommandProducerCore.Flags138And200_4B9EEE(a)!=0&&a.ReadI32(0x12f0)==25)n.ExtraCommand25_5CE15A(a,0);
    }
    int Ratio(int numerator,int denominator)
    {
        if(denominator<=0)return 0;
        var a=fp.Cvtsi2ss(numerator);var b=fp.Cvtsi2ss(denominator);
        var divided=fp.Divss(a,b);var constant=constants.Read13939A8();
        var multiplied=fp.Mulss(divided,constant);return fp.Cvttss2si(multiplied);
    }
    // Two original magic-multiply signed divisions are exactly /10 in this int32
    // range. This pure local projection does not name units/cooldowns/game effects.
    public static int PackTiming(byte b0,byte b1,int first,int second)
        =>unchecked(b0+(b1<<8)+(((first/10)&255)<<16)+((second/10)<<24));
}
