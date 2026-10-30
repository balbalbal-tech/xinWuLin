namespace Jianxia2.Shared.ConfiguredWorld;
// NEW opt-in proposal. No opcode or default negotiation is assigned by this component.
public enum NewConfiguredMotionPhase { Active=1, Arrived=2, Blocked=3, Cancelled=4, Died=5 }
public sealed record NewConfiguredMotionOwner(long ConnectionGeneration,uint MapId,long MapEpoch);
public sealed record NewConfiguredMotionLifecycle(NewConfiguredMotionOwner Owner,long WorldRevision,
 long MotionSequence,long CommandSequence,NewConfiguredMotionPhase Phase,double X,double Z);
