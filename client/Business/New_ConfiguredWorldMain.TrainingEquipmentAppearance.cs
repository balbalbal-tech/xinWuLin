using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private readonly NewTrainingEquipmentAppearanceState trainingAppearance=new();
 private ActorView? trainingAppearanceActor;
 private long trainingAppearanceBinding=-1,trainingAppearanceFailed=-1;
 private bool trainingAppearanceWasConfirmPending;
 private void RetireTrainingEquipmentAppearance(string reason)
 {
  if(trainingAppearanceActor is{} previous&&GodotObject.IsInstanceValid(previous))previous.RetireNewTrainingWeapon(trainingAppearance.Generation,reason);
  trainingAppearanceActor=null;trainingAppearanceBinding=-1;
 }
 private void RefreshTrainingEquipmentAppearance(NewTrainingEquipmentClientContext? current)
 {
  ActorView? live=hero is{} h&&GodotObject.IsInstanceValid(h)&&h.IsInsideTree()&&!h.IsQueuedForDeletion()?h:null;
  long oldGeneration=trainingAppearance.Generation;
  trainingAppearance.Bind(current,live,trainingEquipment.OutcomeUnknown||trainingEquipment.Faulted,trainingEquipment.ConfirmPending,trainingEquipment.VerifiedSnapshot?.Sequence??0);
  bool entryChanged=oldGeneration!=trainingAppearance.Generation;
  if(entryChanged){RetireTrainingEquipmentAppearance("entry_unconfirmed");trainingEquipment.RetireBackgroundReads();trainingAppearanceFailed=-1;}
  bool observed=trainingEquipment.VerifiedSnapshot is{} proof&&trainingAppearance.Observe(proof);
  if(trainingAppearanceWasConfirmPending&&!trainingEquipment.ConfirmPending&&!observed&&!trainingEquipment.OutcomeUnknown&&!trainingEquipment.Faulted&&!trainingAppearance.Locked)
   trainingAppearance.RequestSettledRefresh(); // One explicit known-settlement read, never a mutation replay.
  trainingAppearanceWasConfirmPending=trainingEquipment.ConfirmPending;
  if(trainingAppearance.NeedsRead&&!trainingEquipment.MutationPending&&!trainingEquipment.IsOpen&&current is not null&&trainingEquipmentAuthenticated&&trainingEquipment.ReadBackground(current) is{} read)
  {trainingAppearance.MarkReadStarted();SendTrainingEquipment(read);}
  if(!trainingAppearance.Equipped||live is null)
  {RetireTrainingEquipmentAppearance(trainingEquipment.OutcomeUnknown?"outcome_unknown":"not_equipped_or_unconfirmed");return;}
  long visualGeneration=trainingAppearance.Generation;
  if(ReferenceEquals(trainingAppearanceActor,live)&&trainingAppearanceBinding==visualGeneration&&live.NewTrainingWeaponAttachmentCount==1)return;
  if(trainingAppearanceFailed==visualGeneration)return; // Bounded resource failure, not a per-frame load loop.
  RetireTrainingEquipmentAppearance("replace_confirmed_binding");
  try
  {
   live.ShowNewTrainingWeapon(visualGeneration);
   if(!ReferenceEquals(live,hero)||trainingAppearance.Generation!=visualGeneration||!trainingAppearance.Equipped){live.RetireNewTrainingWeapon(visualGeneration,"owner_changed");return;}
   trainingAppearanceActor=live;trainingAppearanceBinding=visualGeneration;
  }
  catch(Exception e)when(e is IOException or InvalidDataException or InvalidOperationException)
  {live.RetireNewTrainingWeapon(visualGeneration,"source_unavailable_not_substituted");trainingAppearanceFailed=visualGeneration;status.Text="训练武器外观未就绪（持有/装备不变）："+e.Message;}
 }
}
