using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private string? RequestedTrainingEquipmentMode=>options is{OrdinaryLobbyEnabled:true,ManualLevelEnabled:true,All31CombatEnabled:true,FieldAiEnabled:false}?NewTrainingEquipmentProtocol.ModeFor(options.Default1267):null;
 private void BeginLobbyGameplay(NewNamedLobbyHandoff handoff)
 {
  if(!LobbyCurrent||lobbyWire is null||lobbyLease is null||lobbyJoining is not null)throw new InvalidDataException("lobby_gameplay_handoff_owner");
  var activeOptions=options??throw new InvalidDataException("lobby_options_retired");
  if(activeOptions.Default1267 is{} intended&&!NewDefault1267Agreement.Shape(intended))throw new InvalidDataException("default1267_client_agreement_shape");
  var normal=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"local","新侠客",catalogHash,"",npcSource?.IdentitySha256,activeOptions.QuestPolicy is null?null:NewConfiguredQuest1201Protocol.PolicySha256,AnyCombat?ExpectedCombatMode:null,AnyCombat?ExpectedCombatRegistry:null,activeOptions.GuideEnabled?NewConfiguredGuide1203Protocol.Mode:null,activeOptions.GuideEnabled?NewConfiguredGuide1203Protocol.PolicyId:null,activeOptions.ManualLevelEnabled?NewConfiguredManualLevelProtocol.Mode:null){Default1267=activeOptions.Default1267,ObservedPreparedStrikeMode=RequestedObservedPreparedStrikeMode,RecordedQuestLogMode=RequestedRecordedQuestLogMode,TrainingEquipmentMode=RequestedTrainingEquipmentMode,OrdinaryWarningMode=RequestedOrdinaryWarningMode,OrdinaryMotionMode=BeginOrdinaryMotionRequest(),DefaultGenericBindingIdentity=DefaultGenericOwnedIdentity,InventoryReadMode=activeOptions.InventoryReadEnabled?NewConfiguredInventoryRead.Mode:null,GenericTalkMode=activeOptions.KillTaskEnabled?NewConfiguredKillTask.Mode:SourceTalkFamilyEnabled?NewConfiguredTalkFamily.Mode:activeOptions.GenericTalkEnabled?NewGenericTalk1204Protocol.Mode:null,GenericTalkBindingIdentity=activeOptions.KillTaskEnabled?killTaskInput?.Composite.Identity:SourceTalkFamilyEnabled?talkFamilyBinding?.Identity:genericTalkBinding?.Identity,PlayerHealthMode=activeOptions.PlayerHealthEnabled?ExpectedPlayerHealthMode:null,PlayerHealthTransferEnabled=PlayerHealthTransferRequested?true:null,NpcStatusMode=activeOptions.NpcStatusEnabled?NewNpcQuestStatusProtocol.Profile:null,FieldAiMode=activeOptions.FieldAiEnabled?(activeOptions.FieldAiV4Enabled?NewConfiguredMapScopedFieldPresentation.Mode:activeOptions.FieldAiV3Enabled?NewConfiguredFieldPresentationV3.Mode:activeOptions.FieldAiV2Enabled?NewConfiguredFieldPresentationV2.Mode:NewConfiguredFieldAiProtocol.Mode):null,FieldAiPolicyIdentity=activeOptions.FieldAiV4Enabled?fieldAiV4Bundle!.Identity:activeOptions.FieldAiV3Enabled?fieldAiV3Policy!.Identity:activeOptions.FieldAiV2Enabled?fieldAiV2Policy!.Identity:null};
  var request=lobbyWire.ConsumeGameplayJoin(lobbyLease,handoff,normal)??throw new InvalidDataException("lobby_gameplay_handoff_consumed");
  lobbyJoining=handoff;lobbyFlights[0]=combatClock.GetTimestamp();
  status.Text="已选中真实角色 "+handoff.Character.Name+"；正在核验世界入场。";
  _=SendLobbyObserved(lobbyTransport!,lobbyGeneration,lobbyReceiveGeneration,lobbyLease,NewConfiguredWorldContract.JoinRequest,JsonSerializer.SerializeToUtf8Bytes(request,NewConfiguredWorldContract.Json));
 }
}
