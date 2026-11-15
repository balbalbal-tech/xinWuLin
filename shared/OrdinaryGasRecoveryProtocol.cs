namespace Jianxia2.Shared;
// NEW finite explicit training-rage recovery; not stamina Rest or original regeneration.
public static class OrdinaryGasRecoveryOp { public const ushort Recover=2448,Reply=2449; }
public sealed record OrdinaryGasRecoveryRequest:Versioned
{
    public int Generation{get;init;}
    public string MovementSession{get;init;}="";
    public long PositionRevision{get;init;}
    public long ExpectedActorRevision{get;init;}
    public long ExpectedPlayerRevision{get;init;}
    public long ExpectedCombatRevision{get;init;}
    public long CastSequenceCut{get;init;}
    public long TargetId{get;init;}
    public int TargetGeneration{get;init;}
    public long TargetRevision{get;init;}
}

public sealed record OrdinaryGasRecoveryView(long CastSequenceCut,long AcceptedUnixMs,long ActorRevisionBefore,long PlayerRevisionBefore,long CombatRevisionBefore,int GasBefore,int GasAfter);
