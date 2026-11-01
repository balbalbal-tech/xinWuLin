using Godot;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewConfiguredSourceCharacterView? characterView;
 private CanvasLayer characterCanvas=null!;
 private bool CharacterOpen=>characterView?.IsOpen==true;
 private NewConfiguredCharacterReadSnapshot? CurrentCharacterSnapshot
 {
  get
  {
   if(exiting||!connection.Connected||!ready||!combatJoined||guideServerGeneration<=0||position is not{} p||
    mountedEpoch!=p.MapEpoch||travelSent||!PlayerHealthAllowsAction||!TalkFamilyWorldAdmitted||manualLevel.DisplayState is not{} ledger)return null;
   var lease=connection.CaptureReceiveLease();if(!lease.CanDrain)return null;
   // DisplayState has already checked the authenticated character/server owner,
   // map/epoch and non-future world revision. Never read character names from the
   // local Join request: this protocol has not returned an authoritative name.
   if(ledger.Scope.Connection!=guideServerGeneration||ledger.Scope.MapId!=p.ClientMapId||ledger.Scope.MapEpoch!=p.MapEpoch||ledger.Scope.WorldRevision>p.Revision)return null;
   int? hp=null,maxHp=null;
   if(OrdinaryPlayerLifeEnabled&&CurrentOrdinaryPlayerLifeDisplay is{} life&&life.Scope.CharacterId==ledger.Scope.CharacterId)
   {hp=life.Hp;maxHp=life.MaxHp;}
   else if(PlayerHealthEnabled&&HasPlayerHealthRosterAck&&playerHealth.WorldAdmitted&&playerHealth.State is{} field&&
    field.Scope.ConnectionGeneration==fieldAiServerGeneration&&field.Scope.MapId==p.ClientMapId&&field.Scope.MapEpoch==p.MapEpoch&&
    field.Scope.InstanceId==all31Client.InstanceId&&field.WorldRevision<=p.Revision)
   {hp=field.Hp;maxHp=field.MaxHp;}
   NewCharacterTrainingDamageRead? damage=null;
   if(trainingEquipmentNegotiated&&TrainingEquipmentContext is{} equipmentContext&&equipmentContext.Owner.CharacterId==ledger.Scope.CharacterId&&
    !trainingEquipment.OutcomeUnknown&&!trainingEquipment.Faulted&&!trainingEquipment.ConfirmPending&&trainingAppearance.ConfirmedFor(equipmentContext) is{} equipment)
    damage=new(equipment.OwnedQuantity,equipment.Equipped,equipment.BaseDamage,equipment.SourceWeaponMinimum,equipment.SourceWeaponMaximum,equipment.DamagePolicySha256);
   // Career is creation identity only, never inferred from model, task mask or local choice.
   int? career=CurrentLobbyCharacter is{} admitted&&admitted.CharacterId==ledger.Scope.CharacterId?admitted.Career:null;
   var snapshot=new NewConfiguredCharacterReadSnapshot(new(connection,generation,lease.Generation,ledger.Scope.CharacterId,
    guideServerGeneration,p.ClientMapId,p.MapEpoch),ledger.DerivedLevel,ledger.Earned,ledger.Spent,ledger.Available,hp,maxHp,damage,trainingEquipmentNegotiated,career);
   return snapshot.Valid?snapshot:null;
  }
 }
 private void OpenCharacter()
 {
  if(!SourceHudVisible||CurrentCharacterSnapshot is not{} snapshot)return;
  CancelClickAttack();CancelNpcApproach();ClearBasicAttackSelection();queuedMove=null;pendingPortal=null;
  // Opening this read-only view is not a stop/commit request. A server-accepted
  // path may finish, but no old follow-up attack, NPC open or portal is resumed.
  CloseNpc();worldMap.Close();
  if(characterView is null){characterView=new(){Name="ConfiguredSourceCharacter"};characterCanvas.AddChild(characterView);}
  var equipmentEntry=TrainingEquipmentContext;
  bool CanEquipment()=>CharacterOpen&&NewCharacterEquipmentEntry.CanOpen(snapshot.Owner,CurrentCharacterSnapshot,equipmentEntry,TrainingEquipmentContext,
   trainingEquipmentAuthenticated,trainingEquipment.OutcomeUnknown,trainingEquipment.MutationPending,trainingEquipment.Faulted,commandRevision is not null||queuedMove is not null);
  characterView.Open(snapshot,CanEquipment,()=>
  {
   if(!CanEquipment())return;
   CloseCharacter();OpenTrainingEquipment();
  });RefreshBasicAttackBar();RefreshSourceHud();
 }
 private void CloseCharacter()=>characterView?.Close();
}
