using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewFirstTaskSourceHudView? firstTaskSourceView;
 private NewFirstTaskSourceDisplay? firstTaskSourceDisplay;
 private NewTalkFamilyBindingInput? firstTaskSourceBinding;
 private readonly Dictionary<int,NewFirstTaskSource?> firstTaskSources=[];
 private Action<NewFirstTaskSourceDisplay>? firstTaskMapAction;
 private Action<NewFirstTaskSourceDisplay,bool>? firstTaskSelectionAction;
 private readonly Dictionary<(int Career,uint Quest),NewFirstTaskSource> knownTaskSources=[];
 private NewFirstTaskSourceDisplay? selectedTaskSource;
 private long firstTaskSelectionRevision;
 private void CreateFirstTaskSource(CanvasLayer canvas)
 {firstTaskSourceView=new();canvas.AddChild(firstTaskSourceView);firstTaskMapAction=OpenFirstTaskSourceMap;firstTaskSelectionAction=SelectKnownTaskSource;}
 private NewFirstTaskSourceOwner? CurrentFirstTaskSourceOwner()
 {
  if(!SourceHudVisible||!PlayerHealthAllowsAction||!defaultGenericNegotiated||defaultGenericBinding is not{} binding||
   CurrentLobbyCharacter is not{} character||DefaultGenericContext is not{CanInteract:true} context||
   character.CharacterId!=context.CharacterId||character.Career is not(1 or 2 or 3)||character.Career==1&&options?.QuestPolicy is null)return null;
  return new(context.Transport,generation,context.TransportGeneration,context.ConnectionGeneration,character.CharacterId,character.Career,binding,context.Position.MapEpoch);
 }
 private void RefreshFirstTaskSource()
 {
  if(firstTaskSourceView is null||firstTaskMapAction is null)return;
  var owner=CurrentFirstTaskSourceOwner();
  if(owner is null){firstTaskSourceDisplay=null;selectedTaskSource=null;firstTaskSourceView.Present(null,firstTaskMapAction,firstTaskSelectionAction);return;}
  if(!ReferenceEquals(firstTaskSourceBinding,defaultGenericBinding)){firstTaskSourceBinding=defaultGenericBinding;firstTaskSources.Clear();knownTaskSources.Clear();selectedTaskSource=null;}
  if(!firstTaskSources.TryGetValue(owner.Career,out var source))
  {
   try{source=NewFirstTaskSource.Read(firstTaskSourceBinding,owner.Career);}
   catch(Exception error)when(error is System.Text.Json.JsonException or InvalidDataException or InvalidOperationException or KeyNotFoundException or FormatException or OverflowException){source=null;}
   firstTaskSources[owner.Career]=source;
  }
  if(source is not null)
  {
   knownTaskSources[(source.Career,source.QuestId)]=source;
   if(selectedTaskSource is{} selected&&selected.Owner.Same(owner))source=selected.Source;
   else selectedTaskSource=null;
  }
  if(source is null)firstTaskSourceDisplay=null;
  else if(firstTaskSourceDisplay is not{} old||!old.Owner.Same(owner)||!ReferenceEquals(old.Source,source))firstTaskSourceDisplay=new(owner,source);
  firstTaskSourceView.Present(firstTaskSourceDisplay,firstTaskMapAction,firstTaskSelectionAction);
 }
 private void SelectKnownTaskSource(NewFirstTaskSourceDisplay shown,bool next)
 {
  if(!ReferenceEquals(firstTaskSourceDisplay,shown)||!shown.Owner.Same(CurrentFirstTaskSourceOwner())||!ReferenceEquals(firstTaskSourceBinding,defaultGenericBinding))return;
  NewFirstTaskSource? source=null;
  try{source=next?NewFirstTaskSource.ReadKnownNext(firstTaskSourceBinding,shown.Source):firstTaskSources.GetValueOrDefault(shown.Owner.Career);}
  catch(Exception error)when(error is System.Text.Json.JsonException or InvalidDataException or InvalidOperationException or KeyNotFoundException or FormatException or OverflowException){source=null;}
  if(source is null)return;
  knownTaskSources[(source.Career,source.QuestId)]=source;
  firstTaskSelectionRevision++;
  selectedTaskSource=new(shown.Owner,source);firstTaskSourceDisplay=selectedTaskSource;
  firstTaskSourceView?.Present(firstTaskSourceDisplay,firstTaskMapAction!,firstTaskSelectionAction);
 }
 private void OpenFirstTaskSourceMap(NewFirstTaskSourceDisplay shown)
 {
  if(!ReferenceEquals(firstTaskSourceDisplay,shown)||!shown.Owner.Same(CurrentFirstTaskSourceOwner())||!ReferenceEquals(firstTaskSourceBinding,defaultGenericBinding))return;
  if(worldMapRuntimeCatalog is not{} catalog||position is not{} at||ordinaryLife.State is not{} life)return;
  var owner=shown.Owner;var source=shown.Source;var lifeScope=life.Scope;long lifeSequence=life.LifeSequence;
  long selectionRevision=firstTaskSelectionRevision;
  bool OwnerCurrent()=>selectionRevision==firstTaskSelectionRevision&&FirstTaskMapOwnerCurrent(owner,source,catalog,at.ClientMapId,lifeScope,lifeSequence);
  if(!worldMap.TryCaptureSourcePointIntent(catalog,at.MapEpoch,source.MapId,source.SpawnId,source.EntityId,
      source.PrototypeId,source.NpcSourceSha256,OwnerCurrent,out var intent)||intent is null)return;
  // Preserve the old explicit source-map entry's cancellation behavior; no walk is issued.
  CancelClickAttack();CloseNpc();worldMap.TryOpenSourcePoint(intent);
 }
 // Do not use SourceHudVisible or context.CanInteract here: only their map-closed
 // condition is excluded. All initial-click gates above remain unchanged.
 private bool FirstTaskMapOwnerCurrent(NewFirstTaskSourceOwner owner,NewFirstTaskSource source,WorldMapCatalog catalog,
     uint currentMap,NewOrdinaryPlayerLifeScope lifeScope,long lifeSequence)
 {
  if(!ReferenceEquals(worldMapRuntimeCatalog,catalog)||!ReferenceEquals(firstTaskSourceBinding,defaultGenericBinding)||
     !knownTaskSources.TryGetValue((owner.Career,source.QuestId),out var currentSource)||!ReferenceEquals(currentSource,source)||
     !PlayerHealthAllowsAction||!defaultGenericNegotiated||defaultGenericBinding is not{} binding||
     CurrentLobbyCharacter is not{} character||DefaultGenericContext is not{} context||
     character.CharacterId!=context.CharacterId||character.Career is not(1 or 2 or 3)||character.Career==1&&options?.QuestPolicy is null||
     context.Position.ClientMapId!=currentMap||ordinaryLife.State is not{} life||life.Scope!=lifeScope||life.LifeSequence!=lifeSequence||
     !owner.Same(new(context.Transport,generation,context.TransportGeneration,context.ConnectionGeneration,character.CharacterId,character.Career,binding,context.Position.MapEpoch)))return false;
  // Same SourceHudVisible exclusions, except !worldMap.IsOpen (this flow opens it).
  if(RecordedQuestJournalOpen||TrainingEquipmentOpen||CharacterOpen||InventoryOpen||exiting||!connection.Connected||!ready||
     position is not{} p||mountedEpoch!=p.MapEpoch||travelSent||npcView.IsOpen||manualLevel.IsOpen||questClient.IsOpen||
     quest1202.IsOpen||guide1203.IsOpen||GenericTalkOpen)return false;
  // Same DefaultGenericContext allowed conditions, except !worldMap.IsOpen.
  var lease=connection.CaptureReceiveLease();
  return !DefaultGenericMutationUnknown&&lease.CanDrain&&lease.Generation==owner.ReceiveGeneration&&ready&&mountedEpoch==p.MapEpoch&&!travelSent&&ordinaryLife.CanAct&&all31Client.HasPublished&&all31Client.Ready&&
    all31Scope?.ConnectionGeneration==generation&&all31Scope.MapId==p.ClientMapId&&all31Scope.MapEpoch==p.MapEpoch&&commandRevision is null&&queuedMove is null&&
    !RecordedQuestJournalOpen&&!TrainingEquipmentOpen&&!CharacterOpen&&!npcView.IsOpen&&npcClient.Pending is null&&!questClient.IsOpen&&!quest1202.IsOpen&&!guide1203.IsOpen&&!manualLevel.IsOpen&&
    genericTalk?.IsOpen!=true&&talkFamilyView?.IsOpen!=true&&killTaskView?.IsOpen!=true;
 }

}
