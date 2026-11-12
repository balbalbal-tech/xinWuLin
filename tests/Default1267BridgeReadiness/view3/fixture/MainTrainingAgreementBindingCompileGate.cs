using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
// Compile-only exact Main binding statement. This is NOT Main or authentication.
internal sealed class MainTrainingAgreementBindingCompileGate
{
 private readonly NewConfiguredSourceInventoryView inventoryView;
 private readonly NewTrainingEquipmentClientState trainingEquipment;
 private readonly bool trainingEquipmentNegotiated = true;
 private NewTrainingEquipmentClientContext? context;
 private NewTrainingEquipmentClientContext? TrainingEquipmentContext => context;
 private void OpenTrainingEquipmentFromInventory() { }
 internal MainTrainingAgreementBindingCompileGate(NewConfiguredSourceInventoryView view, NewTrainingEquipmentClientState state, NewTrainingEquipmentClientContext? supplied)
 { inventoryView=view; trainingEquipment=state; context=supplied; }
 internal void Bind()
 {
  inventoryView.ConfigureTraining(()=>trainingEquipmentNegotiated,()=>trainingEquipment.OutcomeUnknown||trainingEquipment.Faulted||trainingEquipment.MutationPending?null:trainingEquipment.Display(TrainingEquipmentContext),OpenTrainingEquipmentFromInventory,()=>trainingEquipment.OutcomeUnknown,()=>TrainingEquipmentContext?.Default1267);
 }
}
