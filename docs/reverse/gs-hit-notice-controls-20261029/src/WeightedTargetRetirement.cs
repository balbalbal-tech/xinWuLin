namespace GsAiStaticRecovery.WeightedTarget;

// Required memory/callee ports. Implementations must preserve the original shared
// backing and pool/actor identity; no default pool, action, distance or frame value.
public interface IWeightedTargetRetirementMemory
{
    ulong ReadPointer(ulong address);
    int ReadInt32(ulong address);
    void WriteInt32(ulong address, int value);
    ulong Lookup4BB42E(ulong pool, int index);
    bool HasAction4D4906(ulong actor, int action);
    int Index4D48BC(ulong actor);
    int Distance4CA0A4(ulong regionRoot, int targetIndex, int ownerIndex);
}

public static class WeightedTargetRetirement
{
    // Original address is a GOT slot, not the live global object itself.
    public const ulong GlobalGotSlot = 0x1E8E4C8;
    public static void ClearInvalid5E1DB8(IWeightedTargetRetirementMemory memory, ulong holder)
    {
        System.ArgumentNullException.ThrowIfNull(memory); // NEW managed caller guard only.
        for (int slot = 0; slot < 3; slot++)
        {
            ulong indexAddress = unchecked(holder + 0x78UL + (ulong)(slot * 4));
            bool clear = false;
            if (memory.ReadInt32(indexAddress) > 0)
            {
                // Do not fold this second slot read or any fresh GOT/owner read.
                int index = memory.ReadInt32(indexAddress);
                ulong globals = memory.ReadPointer(GlobalGotSlot);
                ulong pool = memory.ReadPointer(unchecked(globals + 0x12A9E8UL));
                ulong target = memory.Lookup4BB42E(pool, index);
                if (target == 0) clear = true;
                else
                {
                    int targetWorld = memory.ReadInt32(unchecked(target + 0x74UL));
                    ulong owner = memory.ReadPointer(unchecked(holder + 0xA8UL));
                    int ownerWorld = memory.ReadInt32(unchecked(owner + 0x74UL));
                    if (targetWorld != ownerWorld || memory.HasAction4D4906(target, 5) || memory.HasAction4D4906(target, 6))
                        clear = true;
                    else
                    {
                        globals = memory.ReadPointer(GlobalGotSlot);
                        int frame = memory.ReadInt32(unchecked(globals + 0x1CUL));
                        int recorded = memory.ReadInt32(unchecked(holder + 0x90UL + (ulong)(slot * 4)));
                        if (unchecked(frame - recorded) > 270) clear = true;
                        else
                        {
                            owner = memory.ReadPointer(unchecked(holder + 0xA8UL));
                            int ownerIndex = memory.Index4D48BC(owner);
                            index = memory.ReadInt32(indexAddress);
                            globals = memory.ReadPointer(GlobalGotSlot);
                            int distance = memory.Distance4CA0A4(unchecked(globals + 0x28UL), index, ownerIndex);
                            clear = distance > 800 || distance < 0;
                        }
                    }
                }
            }
            if (clear)
            {
                memory.WriteInt32(indexAddress, 0);
                memory.WriteInt32(unchecked(holder + 0x84UL + (ulong)(slot * 4)), 0);
            }
        }
    }
}
