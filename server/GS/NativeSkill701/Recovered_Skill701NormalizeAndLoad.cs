namespace Jianxia2.Server.GS.NativeSkill701;

public sealed partial class NewOwnedOriginalSkill701
{
    // Only the private owning cache calls this after the real table/Lua stages.
    internal void RecoveredFinish701Level2(Recovered_Skill701ManagerInputs manager, Action<ulong> recordStep)
    {
        lock (gate)
        {
            RequireHeld();
            if (state != NewSkill701LoadState.UnsupportedOriginalLevelNormalization)
                throw new InvalidOperationException("Expected suspended original normalization.");
            int id = ReadHeld(8);
            // 69dc02..69dc32 uses actual held ID and manager+30 through 5d71b8(...,true).
            if (id != 701 || manager.Find(id) != manager.OriginalIndex701 || manager.MaxExpand701(id) < 2)
                throw new NotSupportedException("Original 701 level normalization gate is not available.");
            int input = ReadHeld(Level2Base + 0x9c); // 69dc60
            WriteHeld(Level2Base + 0x9c, 0); // 69dc8e, before ordered OR writes
            foreach (var (mask, bits) in OriginalValidObjectWrites)
                if ((input & mask) != 0)
                    WriteHeld(Level2Base + 0x9c, ReadHeld(Level2Base + 0x9c) | bits);
            recordStep(0x69e64b); // normalization returned; loaded still0
            recordStep(0x6a7144); // original level loader returns after 6a712e
            WriteHeld(Level2Base + 0x98, 1); // 6aa828; deliberately after complete original load path
            state = NewSkill701LoadState.LoadedOriginal701Level2;
            recordStep(0x6aa828);
            recordStep(0x6aa82f); // virtual+28 return1; caller has not installed cache yet
        }
    }
    internal void RecoveredReuseLoaded701Level2()
    {
        lock (gate)
        {
            RequireHeld();
            // 6c057b virtual+28 with already-existing=true skips static load; 6aa7e5 skips loaded level.
            if (state != NewSkill701LoadState.LoadedOriginal701Level2 || ReadHeld(Level2Base + 0x98) == 0)
                throw new NotSupportedException("Only already-loaded original 701/L2 cache reuse is supported.");
        }
    }
    // Complete 69dbec OR sequence. Each pair is one source write; bit4/bit8 each write twice.
    // No bit1 branch or default identity mapping exists in the original routine.
    private static readonly (int Mask, int Bits)[] OriginalValidObjectWrites = [
        (0x2,0x2), // 69dccf
        (0x4,0x4),(0x4,0x6a000), // 69dd38 / 69dd93
        (0x8,0x8),(0x8,0x72000), // 69ddff / 69de5a
        (0x10,0x10),(0x20,0x20),(0x40,0x48),(0x80,0x88),(0x100,0x108), // 69dec2/69df27/69df8c/69dff3/69e05a
        (0x200,0x200),(0x400,0x400),(0x800,0x800),(0x1000,0x1000), // 69e0c4/69e12b/69e192/69e1f9 (CH writes)
        (0x2000,0x6000),(0x4000,0xa000),(0x8000,0x12000), // 69e260/69e2c7/69e32e
        (0x10000,0x80000),(0x20000,0x24000),(0x40000,0x28000),(0x80000,0x30000), // 69e398/69e402/69e46c/69e4d6
        (0x100000,0x44000),(0x200000,0x48000),(0x400000,0x50000) // 69e540/69e5aa/69e614
    ];
}
