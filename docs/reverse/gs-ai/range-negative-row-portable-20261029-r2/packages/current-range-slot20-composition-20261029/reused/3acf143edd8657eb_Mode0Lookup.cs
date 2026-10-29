using GsAiStaticRecovery.SkillType;
using GsAiStaticRecovery.SkillMap;
namespace GsAiStaticRecovery.SkillLookupPartial;

// Address/memory/dispatch bridges are REQUIRED. No default null/success resolution.
public interface IMode0SkillDispatch {
    // Must enforce canonical address -> live object identity and invoke the
    // captured function on that same receiver. Return original signed result.
    int InvokeCaptured28(ulong function,ulong receiver,ulong data,int rowId,int level,int existing);
}
public sealed class RequiredLookupBoundary(string boundary):InvalidOperationException(boundary);

// Partial control path of 6C0140, not a recovered full function or native binding.
// Supports mode0 guard/cache-hit only. Native miss/lifecycle path never fabricated.
public sealed class Mode0Lookup(ISkillTypeMemory memory,IMode0SkillDispatch dispatch) {
    readonly SkillTypeQuery slots=new(memory,new SkillMapFind(memory));
    public ulong Lookup6C0140Partial(ulong manager,int id,int level,int mode,int finalArgument) {
        if(mode!=0)throw new RequiredLookupBoundary("required nonzero-mode 6C0170..6C047F");
        int slot=slots.Slot5D7476(manager,id);
        if(slot<=0)return 0;
        if(level<=0)return 0;
        ulong row=unchecked(memory.ReadU64(unchecked(manager+0xc8UL))+(ulong)(long)slot*76UL);
        if(memory.ReadI32(unchecked(row+0x30UL))<level)return 0;
        ulong array=memory.ReadU64(unchecked(manager+0xd0UL));
        if(memory.ReadU64(unchecked(array+(ulong)(long)slot*8UL))==0)
            throw new RequiredLookupBoundary("required allocation/constructor/lifetime 6C0594..6C0677");
        // Original cache check and receiver acquisition are separate reads.
        array=memory.ReadU64(unchecked(manager+0xd0UL));
        ulong receiver=memory.ReadU64(unchecked(array+(ulong)(long)slot*8UL));
        ulong vtable=memory.ReadU64(receiver);
        ulong function=memory.ReadU64(unchecked(vtable+0x28UL));
        row=unchecked(memory.ReadU64(unchecked(manager+0xc8UL))+(ulong)(long)slot*76UL);
        int rowId=memory.ReadI32(row);
        ulong data=memory.ReadU64(unchecked(manager+0xf0UL));
        // finalArgument is not consulted on the original mode0 path.
        return dispatch.InvokeCaptured28(function,receiver,data,rowId,level,1)!=0?receiver:0;
    }
}
