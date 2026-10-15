namespace Jianxia2.Server.GS.WalkStep;

// Data-only contract for the resolved, different-map, same-server branch of
// 6406da. It does not execute callbacks, establish membership, or authorize a
// transfer. Inputs are native GS values, never the NEW metric mirror tuple.
public sealed class Recovered_NativeTransferLocationPlan
{
    public readonly record struct Identity(ulong PlayerAddress, int PlayerPoolIndex,
        ulong NpcAddress, int NpcPoolIndex);
    public readonly record struct Location(int MapId, int WorldIndex, int RegionIndex,
        int RegionIdentity, int CellX, int CellY, int OffsetX, int OffsetY);
    public readonly record struct Write(uint SourcePc, int NpcOffset, int Value);
    public Identity RetainedIdentity { get; }
    public Location Before { get; }
    public Location Destination { get; }
    public System.Collections.Generic.IReadOnlyList<Write> PositionWrites { get; }
    // Original 640DBA repeats +88=0 AFTER region/occupancy insertion and the
    // 4AF015/flag800000 call. It must not be coalesced into the first write.
    public Write PostMembershipHeightReset => new(0x640dba, 0x88, 0);

    public Recovered_NativeTransferLocationPlan(Identity identity, Location before, Location destination)
    {
        // NEW finite input domain. These checks are not the original prelude:
        // original 4E1E32 has side effects before destination-coordinate rejection.
        if(identity.PlayerAddress==0 || identity.NpcAddress==0 || identity.PlayerPoolIndex<=0 || identity.NpcPoolIndex<=0)
            throw new System.ArgumentException("native_transfer_identity_required");
        if(before.WorldIndex<0 || before.RegionIndex<0 || destination.WorldIndex<0 || destination.RegionIndex<0 || before.MapId==destination.MapId)
            throw new System.ArgumentException("native_transfer_resolved_distinct_maps_required");
        RetainedIdentity=identity;Before=before;Destination=destination;
        PositionWrites=System.Array.AsReadOnly(new Write[] {
            new(0x640c41,0x74,destination.WorldIndex),
            new(0x640c4b,0x70,destination.MapId),
            new(0x640c55,0x7c,destination.RegionIndex),
            new(0x640c8f,0x78,destination.RegionIdentity),
            new(0x640c99,0x80,destination.CellX),
            new(0x640ca6,0x84,destination.CellY),
            new(0x640cb0,0x88,0),
            new(0x640cc1,0x8c,destination.OffsetX),
            new(0x640cce,0x90,destination.OffsetY)
        });
    }
}
