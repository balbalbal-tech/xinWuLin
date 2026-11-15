using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
 // The lethal controller calls this immediately after accepting a death projection,
 // not at the end of a frame that could already contain a later resurrection.
 private void RetireLethalCombatIntents(OrdinaryLethalTrainingState death)
 {
  if(!death.Saved||death.PlayerHp!=0||death.LifeSequence!=1||death.DeathId.Length==0||!LethalStateOwner(death)||
   _cachedBusinessState is not{} actor||actor.Revision>death.ActorRevision||
   _adventureMovement is not{} movement||movement.PositionRevision>death.PositionRevision)return;
  CancelOrdinaryTargetGesture();
  _ordinaryPointerDown=false;_ordinaryRepeatedDown=false;_ordinaryClearedRelease=null;
  _rabbitPressedTarget=0;_rabbitTrainingClick.Cancel();
  _starterTrainingClick.Cancel();
  // No pending cast/basic/receipt/unknown is cleared or purportedly cancelled.
 }
}
