// Exact production methods, not full Main. See explicit fixture suppliers.
using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private void OpenTrainingEquipment(long? sourceNpcGeneration=null)
 {
  if(!SourceHudVisible||TrainingEquipmentContext is not{} c||!trainingEquipmentAuthenticated||trainingEquipment.OutcomeUnknown||commandRevision is not null||queuedMove is not null)return;
  CancelClickAttack();CancelNpcApproach();ClearBasicAttackSelection();pendingPortal=null;CloseNpc();worldMap.Close();
  trainingEquipmentNpcGeneration=sourceNpcGeneration;
  var request=trainingEquipment.Open(c);if(request is null)return;
  if(trainingEquipmentView is null){trainingEquipmentView=new(){Name="ConfiguredTrainingEquipment"};inventoryCanvas.AddChild(trainingEquipmentView);}
  RefreshTrainingEquipment();SendTrainingEquipment(request);
 }
 private void CloseTrainingEquipment(bool notify=true)
 {
  trainingEquipmentNpcGeneration=null;var request=trainingEquipment.Close(TrainingEquipmentContext,notify);trainingEquipmentView?.Retire();if(request is not null)SendTrainingEquipment(request);
 }
 private void RetireTrainingEquipmentSession()
 {RetireTrainingEquipmentAppearance("session_retired");trainingAppearance.Bind(null,null,true,false,trainingEquipment.VerifiedSnapshot?.Sequence??0);trainingEquipment.Invalidate();trainingEquipmentView?.Retire();trainingEquipmentAuthenticated=false;trainingEquipmentNegotiated=false;trainingEquipmentUnknownNotified=false;}
 private void RefreshTrainingEquipment()
 {
  var c=TrainingEquipmentContext;
  if(trainingEquipmentNegotiated&&!trainingEquipmentAuthenticated&&c is not null){trainingEquipment.Authenticate(c,NewTrainingEquipmentProtocol.PolicySha256);trainingEquipmentAuthenticated=true;}
  if(trainingEquipment.IsOpen&&trainingEquipmentNpcGeneration is{} npcGeneration&&!roster.Any(n=>n.Alive&&n.Generation==npcGeneration&&n.Entity.EntityId==NewTrainingEquipmentProtocol.TrainingNpcEntity))CloseTrainingEquipment();
  trainingEquipment.Tick(c);RefreshTrainingEquipmentAppearance(c);
  if(trainingEquipment.OutcomeUnknown&&!trainingEquipmentUnknownNotified){trainingEquipmentUnknownNotified=true;status.Text="训练装备提交结果未知：本会话已锁定。请使用重新连接后读取最终存档，不要重复领取或装备。";}
  if(trainingEquipmentView is null)return;
  long own=trainingEquipment.ViewGeneration;
  bool Current()=>own==trainingEquipment.ViewGeneration&&trainingEquipment.IsOpen&&TrainingEquipmentContext is{} now&&now==c;
  trainingEquipmentView.Present(trainingEquipment.IsOpen,own,trainingEquipment.Status,trainingEquipment.Display(c),c is not null&&!trainingEquipment.Pending&&!trainingEquipment.OutcomeUnknown,
   trainingEquipment.CanPrepare(c,NewTrainingEquipmentAction.Claim,TrainingClaimContact()),trainingEquipment.CanPrepare(c,NewTrainingEquipmentAction.Equip,false),trainingEquipment.CanPrepare(c,NewTrainingEquipmentAction.Unequip,false),trainingEquipment.CanConfirm(c),trainingEquipment.PromptAction,
   ()=>{if(Current()&&c is not null&&trainingEquipment.Read(c) is{} request)SendTrainingEquipment(request);},
   action=>{if(Current()&&c is not null&&trainingEquipment.Prepare(c,action,TrainingClaimContact(),NewTrainingEquipmentProtocol.TrainingNpcEntity) is{} request)SendTrainingEquipment(request);},
   ()=>{if(Current()&&c is not null&&trainingEquipment.Confirm(c,own) is{} request)SendTrainingEquipment(request);},()=>{if(Current())CloseTrainingEquipment();},CanReturnTrainingEquipmentToInventory(c),()=>{if(Current())ReturnTrainingEquipmentToInventory();});
 }
}
