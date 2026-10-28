namespace GsAiStaticRecovery.HolderInitialization;

// Pointer/storage images only, not original class/sizeof/allocation declarations.
public interface IInitializationOwnerImage { }
public interface IInitializationAddress { }
public interface IInitializationHolder
{
    void WriteI32(int offset, int value);
    void WriteU8(int offset, byte value);
    void WriteNullPointer(int offset); // QWORD zero at A8 or B0, not a DWORD store
    void WriteOwnerB8(IInitializationOwnerImage? owner);
    IInitializationAddress AddressAt(long offset); // pure LEA, identity-preserving
}
public interface IInitializationNative
{
    // Symbol/PLT identified; implementation/actual memory still REQUIRED.
    // Caller ignores native return. Keep int value=-1, not argument255.
    void Memset44B268(IInitializationAddress destination, int value, ulong count);
    // 591C22..591C60 (62B) deliberately unexpanded, no invented effect/default.
    // Must receive same holder; no owner argument is passed by original call.
    void Unknown591C22(IInitializationHolder holder);
}
