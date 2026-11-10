using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private bool SourceHudVisible=>!RecordedQuestJournalOpen&&!TrainingEquipmentOpen&&!CharacterOpen&&!InventoryOpen&&!exiting&&connection.Connected&&ready&&position is{} p&&mountedEpoch==p.MapEpoch&&!travelSent&&
  !worldMap.IsOpen&&!npcView.IsOpen&&!manualLevel.IsOpen&&!questClient.IsOpen&&!quest1202.IsOpen&&!guide1203.IsOpen&&!GenericTalkOpen;
 private NewTalkFamilyClientContext? DefaultGenericContext
 {
  get
  {
   if(!defaultGenericNegotiated||defaultGenericBinding is null||!connection.Connected||!combatJoined||guideServerGeneration<=0||position is not{} p||
    !OrdinaryLifeWorldCurrent||ordinaryLife.State is not{} life||manualLevel.AuthenticatedCharacterId is not{} character||character!=life.Scope.CharacterId||life.Scope.ConnectionGeneration!=guideServerGeneration)return null;
   var lease=connection.CaptureReceiveLease();
   bool allowed=!DefaultGenericMutationUnknown&&lease.CanDrain&&ready&&mountedEpoch==p.MapEpoch&&!travelSent&&ordinaryLife.CanAct&&all31Client.HasPublished&&all31Client.Ready&&
    all31Scope?.ConnectionGeneration==generation&&all31Scope.MapId==p.ClientMapId&&all31Scope.MapEpoch==p.MapEpoch&&commandRevision is null&&queuedMove is null&&
    !RecordedQuestJournalOpen&&!TrainingEquipmentOpen&&!CharacterOpen&&!worldMap.IsOpen&&!npcView.IsOpen&&npcClient.Pending is null&&!questClient.IsOpen&&!quest1202.IsOpen&&!guide1203.IsOpen&&!manualLevel.IsOpen&&
    genericTalk?.IsOpen!=true&&talkFamilyView?.IsOpen!=true&&killTaskView?.IsOpen!=true;
   return new(connection,lease.Generation,character,guideServerGeneration,p,allowed)
   {PlayerDisplayName=CurrentLobbyCharacter is{} named&&named.CharacterId==character?named.Name:null};
  }
 }
 private NewCharacterDirectoryRow? CurrentLobbyCharacter=>LobbyCurrent&&lobbyWire?.EnteredWorld==true&&lobbyAdmittedCharacter is{} row&&ordinaryLifeCharacter==row.CharacterId?row:null;
 private bool LobbyCurrent=>!gracefulExitStarted&&options?.OrdinaryLobbyEnabled==true&&lobbyLease is not null&&ReferenceEquals(connection,lobbyTransport)&&generation==lobbyGeneration&&connection.Connected&&connection.IsReceiveGeneration(lobbyReceiveGeneration)&&!exiting; private bool OrdinaryLifeOwnerCurrent
 {get{var lease=connection.CaptureReceiveLease();return !exiting&&connection.Connected&&lease.CanDrain&&ordinaryLife.Matches(generation,connection,lease.Generation);}}
 private bool OrdinaryLifeWorldCurrent=>OrdinaryLifeOwnerCurrent&&ready&&position is{} p&&mountedEpoch==p.MapEpoch&&
  all31Scope?.ConnectionGeneration==generation&&all31Scope.MapEpoch==p.MapEpoch&&all31Client.HasPublished&&
  ordinaryLifeAckEpoch==p.MapEpoch&&ordinaryLifeAckCount>0&&ordinaryLifeAckPages.Count==ordinaryLifeAckCount&&
  ordinaryLife.State is{} s&&s.Scope.MapId==p.ClientMapId&&s.Scope.RuntimeMapId==p.RuntimeMapId&&s.Scope.MapEpoch==p.MapEpoch&&
  s.Scope.InstanceId==all31Client.InstanceId&&s.WorldRevision<=p.Revision;

}
