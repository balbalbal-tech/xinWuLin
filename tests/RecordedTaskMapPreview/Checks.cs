using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
static class Checks
{
 static void Main()
 {
  var owner=new NewRecordedQuestLogOwner("char",1,1,1,1,1);
  var row=new NewRecordedQuestLogRow(1204,"Talk","Accepted",0,1,new string('a',64),false,"confirmed",false);
  var scope=new NewRecordedQuestLogScope(owner,1,new string('b',64),new string('c',64));
  var reply=new NewRecordedQuestLogReply(1,NewRecordedQuestLogProtocol.Mode,1,1,true,"observed-recorded-quests",scope,new[]{row},false);
  NewConfiguredWorldMain Make()=>new(){RecordedQuestJournalContext=new(new object(),1,1,owner),Target=new(1,13421,100013421,1003,new string('d',64))};
  var m=Make();m.recordedQuestLog.Reply=reply;m.Preview(reply,row);
  if(m.worldMap.Opened!=1||m.recordedQuestLog.IsOpen||m.worldMap.Last?.Current()!=true)throw new Exception("handoff");
  m.recordedQuestLog.ViewGeneration++;if(m.worldMap.Last.Current())throw new Exception("reopen_retirement");
  var changed=Make();changed.recordedQuestLog.Reply=reply;changed.Closing=()=>changed.RecordedQuestJournalContext=null;changed.Preview(reply,row);if(changed.worldMap.Opened!=0)throw new Exception("owner_changed_on_close");
  var stale=Make();stale.recordedQuestLog.Reply=reply;stale.Preview(reply with{RequestId=2},row);if(stale.worldMap.Captured!=0)throw new Exception("old_reply");
  var complete=Make();var done=row with{Category="Completed"};var final=reply with{Rows=new[]{done}};complete.recordedQuestLog.Reply=final;complete.Preview(final,done);if(complete.worldMap.Captured!=0)throw new Exception("completed");
  Console.WriteLine("Actual Main preview adapter with explicit outer fakes: handoff/owner/reopen/old-record/completed guards passed. No map/native execution.");
 }
}
