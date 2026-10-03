namespace Jianxia2.Server.GS.Actors;

public readonly record struct Recovered_NpcIndexObservations(int? IndexAt0c, int? IndexAt108, int? IndexAt14d8);

/// <summary>Example independently witnessed values outside the helper's write set.
/// Null remains unknown; these are not constructor defaults or a full NPC representation.</summary>
public readonly record struct Recovered_NpcIndexUnwrittenObservations(uint? IdentityAt08, int? KindAt15c, uint? HeartbeatStampAt18e8);

/// <summary>Entire finite state operation at 0x5ae3ee, now that its only callee is proved.
/// The self reference identifies this fragment only, not a fully initialized KNpc or a registered actor.
/// Source accepts all int32 indices here; pool membership, generations and range admission are separate.</summary>
public sealed class Recovered_NpcIndexSetupFragment
{
    private readonly Recovered_OwnerSubobject<Recovered_NpcIndexSetupFragment> ownerSubobject;

    public Recovered_NpcIndexSetupFragment(
        Recovered_NpcIndexObservations indices,
        Recovered_OwnerSubobjectObservations<Recovered_NpcIndexSetupFragment> ownerObservations,
        Recovered_NpcIndexUnwrittenObservations unwritten)
    {
        Indices = indices;
        ownerSubobject = new(ownerObservations);
        Unwritten = unwritten;
    }

    public Recovered_NpcIndexObservations Indices { get; private set; }
    public Recovered_OwnerSubobjectObservations<Recovered_NpcIndexSetupFragment> OwnerSubobject => ownerSubobject.State;
    public Recovered_NpcIndexUnwrittenObservations Unwritten { get; }

    public void Recovered_SetupIndexAt5ae3ee(int index)
    {
        // Actual native order: +0xc, +0x108, helper(this+0x118,this), +0x14d8.
        Indices = Indices with { IndexAt0c = index, IndexAt108 = index };
        ownerSubobject.Recovered_InitializeAt5e9e48(this);
        Indices = Indices with { IndexAt14d8 = index };
    }
}
