using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// Pure display admission. Inputs are supplied by current authenticated Main state,
// never created from the incoming reaction itself.
internal static class NewOrdinaryReactionAdmission
{
 internal static bool Allows(NewConfiguredOrdinaryReaction r,long serverConnection,uint map,long epoch,long world,
  string instance,long combatRevision,string checkpoint,string character,long highWater,NewConfiguredAll31HealthRow hp)
 {
  double norm=r.DirectionX*r.DirectionX+r.DirectionZ*r.DirectionZ;
  return r.Version==1&&serverConnection>0&&r.ConnectionGeneration==serverConnection&&
   r.MapId==map&&map>0&&r.MapEpoch==epoch&&epoch>0&&r.WorldRevision==world&&world>0&&
   instance.Length==32&&r.CombatInstanceId==instance&&r.CombatRevision==combatRevision&&combatRevision>=0&&
   checkpoint.Length==64&&r.Checkpoint==checkpoint&&character.Length>0&&r.TargetCharacterId==character&&
   r.ReactionSequence>highWater&&r.ReactionSequence>0&&r.EntityId==hp.EntityId&&
   hp.Generation>0&&r.Generation==hp.Generation&&r.TargetRevision==hp.TargetRevision&&hp.TargetRevision>0&&
   r.Hp==hp.Hp&&hp.Hp>0&&hp.LifeId==$"{instance}:{hp.EntityId}:{hp.Generation}"&&
   double.IsFinite(r.DirectionX)&&double.IsFinite(r.DirectionZ)&&double.IsFinite(norm)&&Math.Abs(norm-1)<=1e-6;
 }
}
