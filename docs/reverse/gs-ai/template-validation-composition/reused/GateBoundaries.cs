namespace GsAiStaticRecovery.CandidateGate;

// Required storage/dispatch interfaces; no original memory, type guesses or defaults.
public interface IGateActorImage
{
    int ReadI32(int offset);
    // Fixed projection actor+EF8 (holder) + A8 (current pointer) = actor+FA0.
    IGateStrategyImage? ReadCurrentStrategyFA0();
}
public interface IGateStrategyImage
{
    IGateVTableImage ReadVTable00();
    int ReadI32(int offset);
}
public interface IGateVTableImage { IGateVirtual20 ReadSlot20(); }
public interface IGateVirtual20
{
    // Must invoke the exact loaded slot with the SECOND getter's receiver.
    // Unknown targets remain required. Do not auto-assume a registry class.
    int Invoke(IGateStrategyImage receiver,int selector);
}
