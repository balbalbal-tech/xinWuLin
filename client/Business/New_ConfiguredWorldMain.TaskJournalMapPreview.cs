using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 long recordedTaskMapPreviewRevision;
 bool CanPreviewRecordedTaskMap(NewRecordedQuestLogReply reply,NewRecordedQuestLogRow row)
 {
  // Conservative reuse of the existing owner/source gate, never its movement action.
  return row.Category is "Accepted" or "AwaitingSubmit"&&CanNavigateRecordedTask(reply,row)&&
   ResolveRecordedTaskNavigationTarget(row,out _) is not null&&worldMapRuntimeCatalog is not null;
 }
 void PreviewRecordedTaskMap(NewRecordedQuestLogReply reply,NewRecordedQuestLogRow row)
 {
  if(!CanPreviewRecordedTaskMap(reply,row)||RecordedQuestJournalContext is not{} owner||
   ResolveRecordedTaskNavigationTarget(row,out _) is not{} target||worldMapRuntimeCatalog is not{} catalog||
   defaultGuide1206Binding is not{} binding)return;
  long token=++recordedTaskMapPreviewRevision,view=recordedQuestLog.ViewGeneration;
  bool retired=false;
  bool Current()
  {
   if(token!=recordedTaskMapPreviewRevision||!ReferenceEquals(catalog,worldMapRuntimeCatalog)||
    !ReferenceEquals(binding,defaultGuide1206Binding)||RecordedQuestJournalContext is not{} now||
    !NewRecordedQuestJournalClientState.SameEntry(owner,now)||now.Owner.WorldRevision<owner.Owner.WorldRevision)return false;
   // The accepted handoff retires exactly one journal generation. Reopening or
   // replacing the journal invalidates the deferred map callback, even on the same character.
   return retired?!recordedQuestLog.IsOpen&&recordedQuestLog.ViewGeneration==view+1:
    recordedQuestLog.IsOpen&&recordedQuestLog.ViewGeneration==view&&
    ReferenceEquals(recordedQuestLog.Display(now),reply)&&reply.Rows.Contains(row)&&!recordedQuestLog.Pending;
  }
  if(!worldMap.TryCaptureSourcePointIntent(catalog,owner.Owner.MapEpoch,target.MapId,target.SpawnId,
   target.EntityId,target.PrototypeId,target.SourceSha256,Current,out var intent)||intent is null)return;
  // No StartRecordedTaskNavigation, approach, Move, portal selection, task request or attack.
  CloseRecordedQuestJournal();retired=true;
  if(!Current())return;
  worldMap.TryOpenSourcePoint(intent);
 }
}
