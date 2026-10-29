namespace Jianxia2.Shared.ConfiguredWorld;
// NEW reactive facing only; not recovered GS AI, pursuit or player damage.
public static class NewConfiguredOrdinaryReactionProtocol
{
 public const ushort Facing=63053;
 public const string Mode="NEW-ordinary-source-reactive-facing-v1";
}
public sealed record NewConfiguredOrdinaryReaction(int Version,long ConnectionGeneration,uint MapId,long MapEpoch,long WorldRevision,string CombatInstanceId,long CombatRevision,string Checkpoint,uint EntityId,long Generation,long TargetRevision,int Hp,long ReactionSequence,string TargetCharacterId,double DirectionX,double DirectionZ);
