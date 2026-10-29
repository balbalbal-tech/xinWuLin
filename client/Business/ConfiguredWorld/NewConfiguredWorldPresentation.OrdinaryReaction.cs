using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.ConfiguredWorld;
public partial class NewConfiguredWorldPresentation
{
 internal bool ApplyOrdinaryReaction(NewConfiguredOrdinaryReaction r)
 {
  var actor=ResolveAll31MotionTarget(r.MapEpoch,r.EntityId);
  if(actor is null||!_actors.TryGetValue(r.EntityId,out var mounted)||!ReferenceEquals(actor,mounted.Actor)||
   mounted.Row.ClientMapId!=r.MapId||NewConfiguredPresentationPolicy.IsConfiguredStaticWoodstake(mounted.Row))return false;
  return actor.ApplyOrdinaryMonsterFacing(mounted.Row,r.Generation,r.TargetRevision,r.DirectionX,r.DirectionZ);
 }
}
