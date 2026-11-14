using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
static class Checks
{
 static void Require(bool ok,string name){if(!ok)throw new Exception(name);}
 static void Main()
 {
  var main=new NewConfiguredWorldMain();var binding=main.defaultGuide1206Binding!;
  string sha=NewReviewedGuideTaskPolicy.Require(1206).SourceSha256;
  var guide=new NewRecordedQuestLogRow(1206,"Accepted","Guide",0,1,sha);
  binding.GuideDefinitions=[new(1206,sha,new(2,1,1,"bound",-34.8,0,-10.7))];
  var proof=new NewRecordedQuestLogReply(new("deployment"),[guide]);main.recordedQuestLog.Snapshot=proof;
  Require(main.Describe(proof,guide).Contains("NEW绑定任务地点：地图 1 · 地标 2 · X -34.8 / Z -10.7"),"bound guide fields");
  binding.GuideDefinitions=[binding.GuideDefinitions[0],binding.GuideDefinitions[0]];Require(main.Describe(proof,guide)=="","ambiguous guide hidden");
  binding.GuideDefinitions=[];Require(main.Describe(proof,guide)=="","missing guide hidden");
  var kill=new NewRecordedQuestLogRow(1205,"Accepted","Kill",1,3,"killsha");binding.FourTaskPresentation.KillDefinitions=[new(1205,"killsha",1087)];proof=new(new("deployment"),[kill]);main.recordedQuestLog.Snapshot=proof;
  string text=main.Describe(proof,kill);Require(text.Contains("模板：1087")&&text.Contains("尚未选择实时目标")&&!text.Contains(" · X "),"kill template without fake point");
  binding.FourTaskPresentation.KillDefinitions=[binding.FourTaskPresentation.KillDefinitions[0],binding.FourTaskPresentation.KillDefinitions[0]];Require(main.Describe(proof,kill)=="","ambiguous kill hidden");binding.FourTaskPresentation.KillDefinitions=[new(1205,"killsha",1087)];
  var done=kill with{Category="Completed"};proof=new(new("deployment"),[done]);main.recordedQuestLog.Snapshot=proof;Require(main.Describe(proof,done)=="","completed not kill target");
  proof=new(new("wrong"),[kill]);main.recordedQuestLog.Snapshot=proof;Require(main.Describe(proof,kill)=="","deployment hidden");
  proof=new(new("deployment"),[kill]);main.recordedQuestLog.Snapshot=proof;main.NpcTarget=new("核过NPC",1,1,2);Require(main.Describe(proof,kill).StartsWith("来源目的地：核过NPC"),"existing NPC branch remains first");
  Console.WriteLine("PASS 8 target-description groups; real guide selector/policy and exact navigation predicates, explicit state/binding/NPC facades; no engine or network.");
 }
}
