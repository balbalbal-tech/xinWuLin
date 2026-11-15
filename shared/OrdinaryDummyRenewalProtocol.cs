namespace Jianxia2.Shared;
// NEW explicit finite teaching-target renewal, not a rabbit respawn or original protocol.
public static class OrdinaryDummyRenewalOp { public const ushort Renew=2446,Reply=2447; }
public sealed record OrdinaryDummyRenewalRequest:Versioned
{
    public int Generation{get;init;}
    public string MovementSession{get;init;}="";
    public long PositionRevision{get;init;}
    public long ExpectedPlayerRevision{get;init;}
    public long ExpectedActorRevision{get;init;}
    public long ExpectedCombatRevision{get;init;}
    public long TargetId{get;init;}
    public int TargetGeneration{get;init;}
    public long TargetRevision{get;init;}
    public long CastSequenceCut{get;init;}
}

public sealed record OrdinaryDummyRenewalView(int Generation,long CastSequenceCut,long AcceptedUnixMs,long ActorRevisionBefore,long PlayerRevisionBefore,long CombatRevisionBefore);
