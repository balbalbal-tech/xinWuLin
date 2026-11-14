using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
static class Checks {
 static void Require(bool ok,string name){if(!ok)throw new Exception(name);}
 static void Main(){
 var main=new NewConfiguredWorldMain();var binding=main.defaultGuide1206Binding!;
 binding.FourTaskPresentation.TalkInput.Definitions=[new(1204,"source",123)];binding.FourTaskPresentation.KillDefinitions=[new(1205,"source",234)];binding.GuideDefinitions=[new(1206,"source",345)];
 NewRecordedQuestLogRow Row(uint id,string primitive,string source="source")=>new(id,"Accepted",primitive,0,1,"recorded",source);
 string Describe(NewRecordedQuestLogRow row){var reply=new NewRecordedQuestLogReply(new("deployment",1),[row]);main.recordedQuestLog.Snapshot=reply;return main.Describe(reply,row);}
 Require(Describe(Row(1204,"Talk")).Contains("123"),"talk");Require(Describe(Row(1205,"Kill")).Contains("234"),"kill");Require(Describe(Row(1206,"Guide")).Contains("345"),"guide");
 Require(Describe(Row(1204,"Talk","wrong"))==""&&Describe(Row(9999,"Talk"))==""&&Describe(Row(1204,"Guide"))=="","source_id_family");
 binding.FourTaskPresentation.TalkInput.Definitions=[new(1204,"source",123),new(1204,"source",123)];Require(Describe(Row(1204,"Talk"))=="","ambiguous");binding.FourTaskPresentation.TalkInput.Definitions=[new(1204,"source",-1)];Require(Describe(Row(1204,"Talk"))=="","negative");
 var row=Row(1206,"Guide");var reply=new NewRecordedQuestLogReply(new("wrong",1),[row]);main.recordedQuestLog.Snapshot=reply;Require(main.Describe(reply,row)=="","deployment");
 reply=new(new("deployment",1),[row]);main.recordedQuestLog.Snapshot=reply;main.recordedQuestLog.Pending=true;Require(main.Describe(reply,row)=="","pending");main.recordedQuestLog.Pending=false;Require(main.Describe(reply with{},row)=="","old_reply");main.RecordedQuestJournalContext=null;Require(main.Describe(reply,row)=="","owner");
 Console.WriteLine("PASS reward families and identity/ambiguity guards; binding/state facades only; no engine/network.");
 }
}
