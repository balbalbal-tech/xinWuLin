namespace GsAiStaticRecovery.CurrentSelection;

// Opaque source images, not guessed original C++ classes or real backing.
public interface ISelectionActor
{
    ISelectionContainer SkillsAddressAt(long offset); // pure actor+14D8
    void WriteU16(int offset, ushort value);
    void WriteU8(int offset, byte value);
}
public interface ISelectionContainer
{
    ISelectionMap MapAddressAt(long offset); // pure container+248
    byte ReadU8(long offset);
}
public interface ISelectionMap { }
public interface ISelectionInt32Cell { int ReadI32(); }
public interface ISelectionNative
{
    // Unknown4F3770. Do not assume read-only map lookup, missing=>0, allocation,
    // key preservation, valid pointer or a specific standard-library container.
    // Native caller supplies address of its own local key copy, not caller's key.
    ISelectionInt32Cell? Lookup4F3770(ISelectionMap map, ref int localKey);
}
