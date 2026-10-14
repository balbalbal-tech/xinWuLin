using Jianxia2.Server.GS.PlayerPreCheckerSegments;
using Jianxia2.Server.GS.PlayerRuntimeStateLeaf;

namespace Jianxia2.Server.GS.PlayerCheckerBinding;

/// <summary>
/// Complete scalar setter 4e7c5a..4e7c9c, using the existing real 4e3452 resolver.
/// First write Player+92978, then freshly resolve Player's NPC, then (only when
/// nonnull) write NPC+19d8. No normalization, comparison, checker reset or send.
/// The separate caller4e7c9c has task and direct-packet effects NOT implemented here.
/// This is not a substitute for reaching that caller or the full loaded-Player path.
/// </summary>
public sealed class Recovered_PlayerNpcFlag19d8
{
    private readonly IExternal_PlayerSegmentStorage memory;
    private readonly Recovered_PlayerRuntimeStateLeaf runtime;
    public Recovered_PlayerNpcFlag19d8(IExternal_PlayerSegmentStorage sharedMemory)
    {
        memory = sharedMemory ?? throw new ArgumentNullException(nameof(sharedMemory));
        runtime = new(memory);
    }
    public void SetAt4e7c5a(ulong player, uint rawValue)
    {
        memory.Write32(checked(player + 0x92978), rawValue);
        ulong npc = runtime.ResolveNpc4e3452(player);
        if (npc != 0) memory.Write32(checked(npc + 0x19d8), rawValue);
    }
}
