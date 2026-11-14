using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
static class Checks
{
 static void Require(bool value,string name){if(!value)throw new Exception(name);}
 static void Main()
 {
  var main=new NewConfiguredWorldMain();var row=new NewRecordedQuestLogRow(1204,"Accepted","Talk",0,1,"");
  var proof=new NewRecordedQuestLogReply(new("deployment",1),[row]);main.recordedQuestLog.Snapshot=proof;
  var callback=main.BindDescription();
  Require(callback(proof,row).Contains("来源甲 · 地图 1 · X 12.25 / Z -7.5"),"name/source coordinates");
  main.recordedQuestLog.Pending=true;Require(callback(proof,row)=="","pending hidden");main.recordedQuestLog.Pending=false;
  var newer=new NewRecordedQuestLogReply(new("deployment",2),[row]);main.recordedQuestLog.Snapshot=newer;
  Require(callback(proof,row)=="","old proof hidden");main.Target=new("来源乙",1,88,99);
  Require(callback(newer,row).Contains("来源乙 · 地图 1 · X 88 / Z 99"),"callback resolves current snapshot and target");
  main.defaultGuide1206Binding=new("different");Require(callback(newer,row)=="","deployment mismatch hidden");
  main.defaultGuide1206Binding=new("deployment");main.Target=null;Require(callback(newer,row)=="","unresolved hidden");
  main.RecordedQuestJournalContext=null;Require(callback(newer,row)=="","retired owner hidden");
  Console.WriteLine("PASS 7 bounded description checks; business/source resolver facades, no Godot object construction or real transport.");
 }
}
