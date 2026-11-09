using System.Text;
using System.Text.Json.Nodes;
using XinWuLin.GenericNewQuest;
int checks=0;
void Check(string n,bool b){if(!b)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}
var stage=Path.GetFullPath(args[0]);
var baseline=JsonNode.Parse(File.ReadAllText(Path.Combine(stage,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json")))!;
Deployment Load(JsonNode n){string json=n.ToJsonString();return Deployment.Load(Encoding.UTF8.GetBytes(json),Policy.HashText(json),n["registrySha256"]!.GetValue<string>());}
void Reject(string name,Action<JsonNode> change){var n=baseline.DeepClone();change(n);try{Load(n);}catch(InvalidDataException){Check(name,true);return;}throw new Exception("accepted "+name);}
JsonNode Item(JsonNode n,int i=0)=>n["quests"]![i]!;
void Source(JsonNode n,string key,JsonNode? value,int i=0){var item=Item(n,i);var s=JsonNode.Parse(item["sourceJson"]!.GetValue<string>())!;s[key]=value;string text=s.ToJsonString();item["sourceJson"]=text;item["sourceSha256"]=Policy.HashText(text);}
var d=Load(baseline);Check("independent exact three-task policy",d.PolicyVersion==ReviewedGuide1267Admission.Version&&d.QuestIds.SequenceEqual(new uint[]{1267,1268,1269}));
var review=JsonNode.Parse(File.ReadAllText(Path.Combine(stage,"docs/qa/task-guide1267-source-review/source-review.json")))!;
foreach(var id in d.QuestIds){var q=d.Get(id);var t=review["tasks"]![(int)id-1267]!;var row=t["landmarkSource"]!["row"]!;
 Check($"source{id} identity and public level3 gate",q.SourceSha256==t["sourceFieldsCanonicalSha256"]!.GetValue<string>()&&q.MinLevel==3&&q.MaxLevel==0&&q.CareerMask==0&&q.Sect==0&&q.Gender==0&&q.Camp==0);
 Check($"source{id} exact predecessor",q.Prerequisites.SequenceEqual(id==1267?Array.Empty<uint>():new[]{id-1}));
 Check($"source{id} original650 reward only",q.Primitive=="Guide"&&q.Experience==650&&q.TargetCount==1&&q.KillTargets.IsEmpty&&q.TalkTargets.IsEmpty);
 Check($"source{id} exact binary-derived 3D landmark",q.Guide==new GuideSourceTarget(row["Id"]!.GetValue<uint>(),1,1,t["landmarkSource"]!["canonicalDecodedRowSha256"]!.GetValue<string>(),row["x"]!.GetValue<double>(),row["y"]!.GetValue<double>(),row["z"]!.GetValue<double>()));
}
Reject("missing task",n=>n["quests"]!.AsArray().RemoveAt(2));
Reject("foreign policy",n=>n["policyVersion"]="unknown");
Reject("source hash mutation",n=>Item(n)["sourceSha256"]=new string('0',64));
Reject("forged reward even with rehashed source",n=>Source(n,"questRewardCheques",JsonNode.Parse("[{\"chequeType\":1,\"chequeValue\":999,\"isExtra\":false,\"chance\":0.0}]")));
Reject("forged level even with rehashed source",n=>Source(n,"questReqMinLv",1));
Reject("invented career restriction",n=>Source(n,"questReqCareer",4));
Reject("removed predecessor",n=>Source(n,"questReqQuests",null,1));
Reject("invented first prerequisite",n=>Source(n,"questReqQuests",JsonNode.Parse("[1206]")));
Reject("changed dialogue group",n=>Source(n,"questBeforeDialogues",JsonNode.Parse("[1206100]")));
Reject("source target substituted",n=>Source(n,"questConditions",JsonNode.Parse("[{\"conditionType\":8,\"conditionIds\":[2],\"conditionNum\":1,\"conditionArgs\":[1],\"conditionFlags\":[true,false],\"forNavInfo\":{\"objType\":1,\"objID\":2}}]")));
foreach(string field in new[]{"EntityId","PrototypeId","MapId"})Reject("forged publisher "+field,n=>Item(n)["publishers"]![0]![field]=999);
Reject("swapped NPC roles",n=>{var item=Item(n);var old=item["publishers"]!.DeepClone();item["publishers"]=item["verifiers"]!.DeepClone();item["verifiers"]=old;});
foreach(string field in new[]{"X","Y","Z","LandmarkId","MapId","MapType"})Reject("forged landmark "+field,n=>Item(n)["guideTarget"]![field]=999);
Reject("forged landmark identity",n=>Item(n)["guideTarget"]!["SourceIdentity"]=new string('0',64));
Reject("forged NPC identity",n=>Item(n)["verifiers"]![0]!["SourceSha256"]=new string('0',64));
Reject("rebound registry",n=>{n["registrySha256"]=new string('1',64);foreach(var q in n["quests"]!.AsArray())q!["reviewRegistrySha256"]=new string('1',64);});
Reject("cannot import new chain under legacy policy",n=>{n["policyVersion"]=Policy.Guides1206And1209Version;foreach(var q in n["quests"]!.AsArray())q!["reviewPolicyVersion"]=Policy.Guides1206And1209Version;});
var legacy=JsonNode.Parse(File.ReadAllText(Path.Combine(stage,"config/new-configured-world/ordinary-guide1206-1209-source-deployment.v2.json")))!;
var old=Load(legacy);ReviewedGuideDeployment.Require(old);Check("unchanged six-task admission still succeeds",old.QuestIds.SequenceEqual(new uint[]{1204,1205,1206,1207,1208,1209}));
try{ReviewedGuideDeployment.Require(d);throw new Exception("new candidate admitted to old recovery");}catch(InvalidDataException){Check("old recovery contract refuses admission-only chain",true);}
Console.WriteLine($"PASS TOTAL {checks} REAL_CORE_SOURCE_ADMISSION_ONLY_NO_HOST_STORE_OR_TCP");
