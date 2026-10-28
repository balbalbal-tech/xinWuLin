namespace GsAiStaticRecovery.Ownership;

// Opaque pointer/storage images. Names describe offsets, not original C++ types.
// No implementation, default result, actor+EF8 bridge or runtime binding supplied.
public interface IOwnershipHolder
{
    IOwnershipStrategy? ReadCurrentA8();
    IOwnershipStrategy? ReadBaselineB0();
    void WriteCurrentA8(IOwnershipStrategy? value);
    void WriteBaselineB0(IOwnershipStrategy? value);
}
public interface IOwnershipStrategy { IOwnershipVTable? ReadVtable00(); }
public interface IOwnershipVTable { IOwnershipCallback? ReadSlot30(); }
public interface IOwnershipCallback
{
    // Unknown dynamic target. The receiver is the THIRD current read, which can
    // differ from the SECOND current read used to resolve this function pointer.
    // Nullable receiver is forwarded, not dereferenced or repaired by this wrapper.
    void Invoke(IOwnershipStrategy? receiver);
}
public interface IOwnershipRoots { IOwnershipGlobalAddress ReadGlobal58B278(); }
public interface IOwnershipGlobalAddress
{
    // Pure LEA root+offset, NOT a QWORD read of a registry pointer field.
    IOwnershipRegistry? RegistryAddressAt(long offset);
}
public interface IOwnershipRegistry
{
    IOwnershipStrategy? ReadStrategyAtByteOffset(long offset);
}
