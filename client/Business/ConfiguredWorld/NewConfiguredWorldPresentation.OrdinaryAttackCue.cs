using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.ConfiguredWorld;
public partial class NewConfiguredWorldPresentation
{
 internal bool ApplyOrdinaryAttackCue(int localConnection,NewOrdinaryPlayerLifeState admitted,NewOrdinaryPlayerDamageProof proof)
 {
  var scope=admitted.Scope;
  var actor=ResolveAll31MotionTarget(scope.MapEpoch,proof.AttackerEntityId);
  if(actor is null||!_actors.TryGetValue(proof.AttackerEntityId,out var mounted)||
   !ReferenceEquals(actor,mounted.Actor)||mounted.Row.ClientMapId!=scope.MapId)return false;
  return actor.PlayOrdinaryAttackCue(localConnection,scope,admitted.LifeSequence,proof,mounted.Row,mounted.Mesh);
 }
}
