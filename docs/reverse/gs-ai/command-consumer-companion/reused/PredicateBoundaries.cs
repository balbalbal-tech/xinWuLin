namespace GsAiStaticRecovery.RecursivePredicate;

// Required storage projections only: all six native function bodies are recovered.
// No game-backed storage, pointer/identity repair, or defaults are provided.
public interface IPredicateActorImage { int ReadI32(long byteOffset); }
public interface IPredicateRoots
{
    // Fresh GOT g_GlobalVariable load, then QWORD root+12A9E8, every recursion.
    IPredicatePoolImage? ReadPool5D0C30();
}
public interface IPredicatePoolImage
{
    int ReadCapacity08();
    IPredicatePointerArrayImage? ReadArray00();
}
public interface IPredicatePointerArrayImage
{
    IPredicateActorImage? ReadActorAtByteOffset(long byteOffset);
}
