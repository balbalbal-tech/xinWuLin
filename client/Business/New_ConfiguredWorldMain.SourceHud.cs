using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewConfiguredSourceHudView? sourceHud;
 private bool SourceHudVisible=>!default1267State.IsOpen&&!RecordedQuestJournalOpen&&!TrainingEquipmentOpen&&!CharacterOpen&&!InventoryOpen&&!exiting&&connection.Connected&&ready&&position is{} p&&mountedEpoch==p.MapEpoch&&!travelSent&&
  !worldMap.IsOpen&&!npcView.IsOpen&&!manualLevel.IsOpen&&!questClient.IsOpen&&!quest1202.IsOpen&&!guide1203.IsOpen&&!GenericTalkOpen;
 private void CreateSourceHud(CanvasLayer canvas)
 {
  // Transitional NEW ordinary-attack control stays functional while original
  // equipped-skill wire is absent; move it away from retained bag/skill icons.
  if(basicAttackBar is not null){basicAttackBar.AnchorLeft=basicAttackBar.AnchorRight=1;basicAttackBar.OffsetLeft=-222;basicAttackBar.OffsetRight=-12;}
  sourceHud=new(){Name="ConfiguredOriginalSourceHud"};canvas.AddChild(sourceHud);
  sourceHud.Configure(OpenSourceHudWorldMap,()=>{if(SourceHudVisible)manualLevel.OpenFromSourceHud();},OpenInventory,OpenCharacter,OpenRecordedQuestJournal);
  manualLevel.UseSourceHudEntry();characterCanvas=canvas;CreateFirstTaskSource(canvas);
 }
 private void OpenSourceHudWorldMap()
 {if(SourceHudVisible&&PlayerHealthAllowsAction){CancelClickAttack();CloseNpc();worldMap.Toggle();}}
 private void RefreshSourceHud()
 {
  RefreshRecordedQuestJournal();if(sourceHud is null)return;
  characterView?.Present(CurrentCharacterSnapshot);
  bool visible=SourceHudVisible;
  NewPlayerHealthState? hp=null;
  if(visible&&PlayerHealthEnabled&&HasPlayerHealthRosterAck&&playerHealth.WorldAdmitted&&playerHealth.State is{} h&&position is{} at&&
   h.Scope.ConnectionGeneration==fieldAiServerGeneration&&h.Scope.MapId==at.ClientMapId&&h.Scope.MapEpoch==at.MapEpoch&&
   h.Scope.InstanceId==all31Client.InstanceId&&h.WorldRevision<=at.Revision)hp=h;
  sourceHud.Present(visible,hp,visible?manualLevel.DisplayState:null,visible&&PlayerHealthAllowsAction,visible&&ManualOpenAllowed(),visible&&InventoryOwner is not null,visible&&CurrentCharacterSnapshot is not null,visible&&RecordedQuestJournalContext is not null);
  if(OrdinaryPlayerLifeEnabled)sourceHud.PresentOrdinaryHealth(visible?CurrentOrdinaryPlayerLifeDisplay:null);
  sourceHud.PresentConfirmedName(visible?CurrentLobbyCharacterName:null);
  sourceHud.PresentTarget(CurrentTargetHud(visible));RefreshFirstTaskSource();
 }
}
