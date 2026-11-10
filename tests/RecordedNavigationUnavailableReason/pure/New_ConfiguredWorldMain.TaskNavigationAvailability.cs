using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 // NEW explanation only: evaluated in the same order as the original boolean gate.
 // This result is not a capability. Explicit navigation still rechecks this gate.
 enum RecordedTaskNavigationBlockReason {None,OwnerUnavailable,RecordUnconfirmed,TaskUncertain,EquipmentUnsettled,InteractionBusy,MovementPending,SourceUnconfirmed}
 RecordedTaskNavigationBlockReason RecordedTaskNavigationReadiness(NewRecordedQuestLogReply reply,NewRecordedQuestLogRow row)
 {
  if(RecordedQuestJournalContext is not{} owner)return RecordedTaskNavigationBlockReason.OwnerUnavailable;
  if(!ReferenceEquals(recordedQuestLog.Display(owner),reply)||!reply.Rows.Contains(row)||recordedQuestLog.Pending)return RecordedTaskNavigationBlockReason.RecordUnconfirmed;
  if(DefaultGenericMutationUnknown)return RecordedTaskNavigationBlockReason.TaskUncertain;
  if(trainingEquipment.OutcomeUnknown||trainingEquipment.MutationPending||trainingEquipment.Faulted)return RecordedTaskNavigationBlockReason.EquipmentUnsettled;
  if(GenericTalkOpen||questClient.IsOpen||quest1202.IsOpen||guide1203.IsOpen||manualLevel.IsOpen||npcClient.Pending is not null)return RecordedTaskNavigationBlockReason.InteractionBusy;
  if(commandRevision is not null||queuedMove is not null)return RecordedTaskNavigationBlockReason.MovementPending;
  if(defaultGuide1206Binding is null)return RecordedTaskNavigationBlockReason.SourceUnconfirmed;
  if(!(ResolveRecordedTaskNavigationTarget(row,out _) is not null||IsRecordedGuideLandmark(row)||IsRecordedKillTarget(row))||reply.Scope?.DeploymentSha256!=defaultGuide1206Binding.DeploymentIdentity)return RecordedTaskNavigationBlockReason.SourceUnconfirmed;
  return RecordedTaskNavigationBlockReason.None;
 }
 bool CanNavigateRecordedTask(NewRecordedQuestLogReply reply,NewRecordedQuestLogRow row)=>RecordedTaskNavigationReadiness(reply,row)==RecordedTaskNavigationBlockReason.None;
 string RecordedTaskNavigationUnavailableReason(NewRecordedQuestLogReply reply,NewRecordedQuestLogRow row)=>RecordedTaskNavigationReadiness(reply,row) switch
 {
  RecordedTaskNavigationBlockReason.None=>"",
  RecordedTaskNavigationBlockReason.OwnerUnavailable=>"当前角色或连接尚未确认，请显式重新打开日志。",
  RecordedTaskNavigationBlockReason.RecordUnconfirmed=>"任务记录仍在读取或已变化，请等待确认后再显式选择。",
  RecordedTaskNavigationBlockReason.TaskUncertain=>"上次任务操作结果未确认，请显式重连核对；不会自动重试。",
  RecordedTaskNavigationBlockReason.EquipmentUnsettled=>"装备操作仍待确认或对账，当前不启动任务导航。",
  RecordedTaskNavigationBlockReason.InteractionBusy=>"当前NPC或任务交互尚未结束，请先关闭或完成当前交互。",
  RecordedTaskNavigationBlockReason.MovementPending=>"当前移动请求尚未完成，请等待停止后再显式前往。",
  _=>"当前任务来源目标尚未核验，或记录已完成/未知；不开放导航。"
 };
}
