using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.RecursivePredicate;
namespace GsAiStaticRecovery.CurrentRange;

// Complete three-FDE control/getter projection. Not a Unity range/unit conversion,
// actual-skill1388/138A getter, skill implementation or production actor adapter.
public sealed class CurrentRangeCore
{
    readonly ICurrentRangeRoots roots;readonly ICurrentRangeMemory memory;
    public CurrentRangeCore(ICurrentRangeRoots roots,ICurrentRangeMemory memory)
    {this.roots=roots??throw new ArgumentNullException(nameof(roots));this.memory=memory??throw new ArgumentNullException(nameof(memory));}
    // 56D63C..56D652: signed WORD, not zero-extended ushort.
    public static int Id56D63C(ICommandActorImage actor)=>actor.ReadI16(0x1390);
    // 56D652..56D66A: signed BYTE, not a guessed/clamped level.
    public static int Level56D652(ICommandActorImage actor)=>actor.ReadI8(0x1392);

    // 56D66A..56D802. Getter calls below represent the SAME inline field reads;
    // they do not claim original56D66A makes native calls to56D63C/56D652.
    public int Range56D66A(ICommandActorImage actor)
    {
        int level=Level56D652(actor),id=Id56D63C(actor); // level FIRST
        ICommandSkillImage? skill=roots.ReadSkillManager().Lookup6C0140(id,level,0,-1);
        if(skill==null)return 0;
        if(actor.ReadI32(0xf00)<=0)return 0;
        if(actor.ReadI32(0xefc)==0)return 0; // negative is nonzero, NOT rejected
        if(RecursivePredicateCore.Attribute4D483A(actor,0x16e)==0)
            return ReadVirtual3(skill,actor); // negative result intentionally NOT clamped
        int value=ReadVirtual3(skill,actor);
        int high=unchecked((int)((uint)RecursivePredicateCore.Attribute4D483A(actor,0x16e)>>16));
        int low=RecursivePredicateCore.Attribute4D483A(actor,0x16e)&0xffff;
        if((high==0||Id56D63C(actor)==high)&&low>0)
        {
            // Exact frozen arithmetic reused with addend0. Int32 multiplication
            // wraps BEFORE signed/100. No long product, saturation or pre-clamp.
            value=RecoveredEffectDispatchLeaves.ApplyMatchedModifier(value,0,low);
        }
        return value<0?0:value;
    }
    // Private source-region helper, not a new/native function or virtual binding.
    int ReadVirtual3(ICommandSkillImage skill,ICommandActorImage actor)
    {
        ICommandSkillVTable table=skill.ReadVTable00();
        ICurrentRangeVirtual20 function=memory.ReadSlot20(table); // BEFORE fresh level
        int level=Level56D652(actor);
        return function.Invoke(skill,3,level,actor);
    }
}
