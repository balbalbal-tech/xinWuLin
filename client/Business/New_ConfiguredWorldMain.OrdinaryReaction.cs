using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private long ordinaryReactionHighWater,ordinaryReactionServerGeneration;
 private int ordinaryReactionLocalGeneration;
 private object? ordinaryReactionConnection;
 private string ordinaryReactionCharacter="";
 private void AdmitOrdinaryReactionJoin(NewConfiguredWorldJoinResult join)
 {
  ordinaryReactionConnection=null;ordinaryReactionCharacter="";ordinaryReactionHighWater=0;
  if(join.OrdinaryReactionMode is null&&join.OrdinaryReactionCharacterId is null)return;
  if(options?.ManualLevelEnabled!=true||options.All31CombatEnabled!=true||options.FieldAiEnabled||
   join.OrdinaryReactionMode!=NewConfiguredOrdinaryReactionProtocol.Mode||
   join.OrdinaryReactionCharacterId is not{Length:>0 and <=128} character||guideServerGeneration<=0)
   throw new InvalidDataException("ordinary_reaction_join_owner");
  ordinaryReactionConnection=connection;ordinaryReactionLocalGeneration=generation;
  ordinaryReactionServerGeneration=guideServerGeneration;ordinaryReactionCharacter=character;
 }
 private void ClearOrdinaryReaction()=>ordinaryReactionHighWater=0;
 private void AcceptOrdinaryReaction(NewConfiguredOrdinaryReaction r)
 {
  // Independent ordinary authority only. Field already owns its movement/cues.
  if(options?.ManualLevelEnabled!=true||options.All31CombatEnabled!=true||options.FieldAiEnabled||
   !ready||!combatJoined||!connection.Connected||travelSent||position is not{} p||mountedEpoch!=p.MapEpoch||
   all31Scope is not{} scope||scope.ConnectionGeneration!=generation||scope.MapEpoch!=p.MapEpoch||
   !all31Client.HasPublished||all31MapRegistry is null||presentation is null||
   !all31MapRegistry.Candidates.ContainsKey(r.EntityId)||!all31Client.Published.TryGetValue(r.EntityId,out var hp)||
   !ReferenceEquals(ordinaryReactionConnection,connection)||ordinaryReactionLocalGeneration!=generation||
   ordinaryReactionServerGeneration!=guideServerGeneration||ordinaryReactionCharacter.Length==0)return;
  if(!NewOrdinaryReactionAdmission.Allows(r,guideServerGeneration,p.ClientMapId,p.MapEpoch,p.Revision,
   all31Client.InstanceId,all31Client.PublishedRevision,all31Client.PublishedCheckpoint,ordinaryReactionCharacter,ordinaryReactionHighWater,hp))return;
  ordinaryReactionHighWater=r.ReactionSequence;
  bool applied=presentation.ApplyOrdinaryReaction(r);
  if(applied)RetireOrdinarySegmentForReaction(r,hp);
  SetMeta("ordinary_reaction_sequence",r.ReactionSequence);
  SetMeta("ordinary_reaction_entity",r.EntityId);
  SetMeta("ordinary_reaction_applied",applied);
  SetMeta("ordinary_reaction_scope",NewConfiguredOrdinaryReactionProtocol.Mode);
 }
}
