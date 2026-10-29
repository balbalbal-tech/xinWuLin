namespace GsAiStaticRecovery.KSkillFields;
public interface IKSkillFieldMemory {int ReadI32(ulong address);}
public sealed class RequiredSkillInitialization(string message):InvalidOperationException(message);
public sealed class KSkillLeaves(IKSkillFieldMemory memory) {
 // Full FDE 6B13E4..6B13FF (27 B). Sign extend selector BEFORE address scaling.
 public int Field6B13E4(ulong receiver,int selector)
  =>memory.ReadI32(unchecked(receiver+(ulong)(long)selector*4UL+8UL));
 // Full FDE 6B1400..6B1441 (65 B). Sign extend both source DWORD arguments.
 // Algebraic form of (((level*11)*8 + selector + 0x24)*4)+8, modulo2^64.
 public int Field6B1400(ulong receiver,int selector,int level)
  =>memory.ReadI32(unchecked(receiver+(ulong)(long)level*352UL+(ulong)(long)selector*4UL+0x98UL));
 // PARTIAL 6AA77E..6AA83B (189 B full native function). Only no-callee path.
 // data,rowId are captured arguments but not observed on supported branch.
 public int InitializedOnly6AA77E(ulong receiver,ulong data,int rowId,int level,int existing) {
  if(existing==0)throw new RequiredSkillInitialization("required Init6A59B6 before marker read");
  int marker=memory.ReadI32(unchecked(receiver+(ulong)(long)level*352UL+0x98UL));
  if(marker==0)throw new RequiredSkillInitialization("required Init6A6200 before marker write");
  return 1;
 }
}
