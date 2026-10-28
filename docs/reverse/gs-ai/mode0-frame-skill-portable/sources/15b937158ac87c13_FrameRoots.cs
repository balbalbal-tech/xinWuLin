using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.RecursivePredicate;
sealed class FrameRoots(Fixture f):ICommandRoots {
 public ICommandGlobalImage ReadGlobalVariable()=>new Global(f,f.M.ReadU64(0x1e8e4c8));
 public object? ReadWorldSetRootAddress()=>f.M.ReadU64(0x1e8df68);
 public ICommandSkillManager ReadSkillManager()=>throw new InvalidOperationException("required skill manager outside Frame");
 sealed class Global(Fixture f,ulong address):ICommandGlobalImage {
  public int ReadI32(int offset)=>f.M.ReadI32(unchecked(address+(ulong)(long)offset));
  public IPredicatePoolImage? ReadRelatedPool12A9E0()=>throw new InvalidOperationException("required related pool outside Frame");
 }
}
sealed class FrameOnlyNative:ICommandProducerNative {
 public int Gate5ACCE2(ICommandActorImage a,int c,int p1,int p2,int p3,int p4)=>throw new InvalidOperationException("required producer gate");
 public int Action23Effect5BB940(ICommandActorImage a)=>throw new InvalidOperationException("required producer action23");
}
