using Jianxia2.MobileWorldRegions;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    // Assigned once from the actual allocator-owned world, before admissions.
    // The registry borrows this owner; it never disposes or silently replaces it.
    private New_MobileWorldRegionOwner? sourceWorldOwner;
    public int ReadPlayerSubWorldIndex(NewMobileRuntimeHandle handle)
    {
        lock(gate)
        {
            var entry=ResolvePlayerBacking(handle,true);
            // Same real paired root (+178), not P+8, map template or InstGuid.
            if(entry.Player.Read(0x178,4)!=(uint)entry.NpcPoolIndex||
               entry.Player.Read(0x180,8)!=entry.Topology)
                throw new InvalidOperationException("player_subworld_pairing_changed");
            return unchecked((int)entry.Root.ReadKnownDword(0x74));
        }
    }
}
