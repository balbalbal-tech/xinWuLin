namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 void CloseRecordedQuestJournal(bool cancelNavigation=true){if(cancelNavigation)CancelRecordedTaskNavigation();recordedQuestLog.Close();recordedQuestLogView?.Retire();}
 void RefreshRecordedQuestJournal()
 {
  recordedQuestLog.Tick(RecordedQuestJournalContext);
  if(!recordedQuestLog.IsOpen){recordedQuestLogView?.Retire();return;}
  if(recordedQuestLog.Status is "Unavailable" or "TimedOut")
  {string readStatus=recordedQuestLog.Status,code=recordedQuestLog.Code;CloseRecordedQuestJournal();status.Text=(readStatus=="TimedOut"?"任务日志读取超时":"任务日志读取未确认")+"，不代表没有任务；已关闭本页，请稍后显式重开。"+code;return;}
  try{recordedQuestLogView?.Present(recordedQuestLog.Status,recordedQuestLog.Display(RecordedQuestJournalContext),!recordedQuestLog.Pending&&RecordedQuestJournalContext is not null);}
  catch(Exception e)when(e is IOException or InvalidDataException or System.Text.Json.JsonException){CloseRecordedQuestJournal();status.Text="任务日志资源未就绪，世界保留："+e.Message;}
 }
}
