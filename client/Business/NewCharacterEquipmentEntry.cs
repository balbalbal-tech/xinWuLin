using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;
// Readonly navigation eligibility, never an item identity or equipment capability.
public static class NewCharacterEquipmentEntry
{
 public static bool CanOpen(NewCharacterReadOwner captured,NewConfiguredCharacterReadSnapshot? current,
  NewTrainingEquipmentClientContext? openedEquipment,NewTrainingEquipmentClientContext? equipment,
  bool authenticated,bool unknown,bool mutationPending,bool faulted,bool movementPending)
 {
  if(current is null||!current.Valid||!captured.Same(current.Owner)||openedEquipment is null||equipment is null||
   !authenticated||unknown||mutationPending||faulted||movementPending||!NewTrainingEquipmentAppearanceState.SameEntry(openedEquipment,equipment)||openedEquipment.Owner.WorldRevision>equipment.Owner.WorldRevision)return false;
  var o=current.Owner;var e=equipment.Owner;
  return ReferenceEquals(o.Transport,equipment.Transport)&&o.LocalGeneration==equipment.LocalGeneration&&o.ReceiveGeneration==equipment.ReceiveGeneration&&
   o.CharacterId==e.CharacterId&&o.ServerGeneration==e.Connection&&o.MapId==e.Map&&o.MapEpoch==e.Epoch;
 }
}
