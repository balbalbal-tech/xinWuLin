using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.IO.Compression;
using System.Security.Cryptography;
using Jianxia2.Shared.ConfiguredWorld;
int count=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine($"PASS {++count}: {name}");}
void Reject(Action a,string name){bool rejected=false;try{a();}catch(InvalidDataException){rejected=true;}Check(rejected,name);}
string root=args.Length==1?Path.GetFullPath(args[0]):throw new Exception("workspace root argument required");
byte[] Read(string relative)=>File.ReadAllBytes(Path.Combine(root,relative));
string cfg="qa-current/careers-v2-candidate/config/new-configured-world/";
byte[] full=Read("next-guide1209-shared/overlay/config/new-configured-world/ordinary-guide1206-1209-source-deployment.v2.json"),npc=Read(cfg+"npc-readonly-source.v1.json.gz"),talk=Read(cfg+"talk-family-source-dialogue.v1.json"),kill=Read(cfg+"talk-kill-source-dialogue.v1.json");
NewGuide1206BindingInput Compile(byte[] x,byte[]? n=null)=>NewGuide1206BindingInput.Compile(x,n??npc,talk,kill);
var binding=Compile(full);
Check(binding.GuideDefinitions.Select(x=>x.QuestId).SequenceEqual(new uint[]{1206,1209}),"two exact guides sorted");
Check(NewGuide1206Policy.Version=="NEW-generic-TalkKillGuides1206-1209-fresh-v2-20261102","new exact policy");
using(var doc=JsonDocument.Parse(binding.DeploymentJson)){Check(doc.RootElement.GetProperty("quests").GetArrayLength()==6,"six exact tasks");}
Check(binding.RequireGuide(1206).SourceSha256=="7188589c3923643a31c4b1eedae0aca9ee1d7b95a29c613fda63dd17b8568df2","old1206 source unchanged");
Check(binding.RequireGuide(1209).SourceSha256=="d52ceef62f08534ed9461e85b65efb075a338b2b6ff79bdc10fe48a9bda3fced","new1209 source exact");
foreach(uint id in new uint[]{1206,1209}){
 var d=binding.RequireGuide(id);var policy=NewReviewedGuideTaskPolicy.Require(id);
 Check(d.CareerMask==(id==1206?4:8),$"career {id}");Check(d.Experience==650,$"reward {id}");Check(d.Publisher.SpawnId==policy.PublisherSpawnId&&d.Publisher.PrototypeId==policy.PublisherPrototypeId&&d.Publisher.MapId==1,$"publisher {id}");Check(d.Verifier.SpawnId==13548&&d.Verifier.MapId==1,$"verifier {id}");Check(d.Target==NewGuide1206Policy.Target,$"exact target {id}");Check(d.BeforePages.Length==7,$"seven pages {id}");
 for(int i=0;i<7;i++){var page=d.BeforePages[i];Check(page.QuestId==id&&NewReviewedGuideTaskPolicy.PageIdentity(id,page.GroupId,page.DialogueId,i,7),$"page own ID {id}/{i}");Check(page.TextSha256==NewReviewedGuideTaskPolicy.RequirePageTextSha256(id,i),$"page fixed text {id}/{i}");}
}
foreach(uint id in new uint[]{0,1204,1205,1207,1208,1210,uint.MaxValue})Reject(()=>binding.RequireGuide(id),"unknown guide "+id);
Reject(()=>Compile(Read(cfg+"ordinary-guide1206-source-deployment.v1.json")),"old5 policy not silently imported");
byte[] Mutate(Action<JsonNode> a){var n=JsonNode.Parse(full)!;a(n);return Encoding.UTF8.GetBytes(n.ToJsonString());}
JsonObject Row(JsonNode n,uint id)=>n["quests"]!.AsArray().Select(x=>x!.AsObject()).Single(x=>JsonNode.Parse(x["sourceJson"]!.GetValue<string>())!["questTypeID"]!.GetValue<uint>()==id);
Reject(()=>Compile(Mutate(n=>n["quests"]!.AsArray().RemoveAt(5))),"missing1209");
Reject(()=>Compile(Mutate(n=>n["quests"]!.AsArray().Add(Row(n,1209).DeepClone()))),"duplicate1209");
Reject(()=>Compile(Mutate(n=>Row(n,1209)["publishers"]![0]!["SpawnId"]=13421)),"other guide publisher");
Reject(()=>Compile(Mutate(n=>Row(n,1209)["guideTarget"]!["MapId"]=2)),"landmark id not map id");
Reject(()=>Compile(Mutate(n=>Row(n,1209)["sourceSha256"]=new string('0',64))),"claimed source SHA mismatch");
foreach(var pair in new[]{("questReqCareer",4),("questTypeID",1212)})Reject(()=>Compile(Mutate(n=>{var row=Row(n,1209);var q=JsonNode.Parse(row["sourceJson"]!.GetValue<string>())!;q[pair.Item1]=pair.Item2;row["sourceJson"]=q.ToJsonString();row["sourceSha256"]=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(q.ToJsonString()))).ToLowerInvariant();})),"source mutation "+pair.Item1);
byte[] AlterNpc(Action<JsonNode> a){using var z=new GZipStream(new MemoryStream(npc),CompressionMode.Decompress);using var ms=new MemoryStream();z.CopyTo(ms);var n=JsonNode.Parse(ms.ToArray())!;a(n);using var output=new MemoryStream();using(var gz=new GZipStream(output,CompressionLevel.SmallestSize,true)){gz.Write(Encoding.UTF8.GetBytes(n.ToJsonString()));}return output.ToArray();}
Reject(()=>Compile(full,AlterNpc(n=>{var pub=n["npcs"]!.AsArray().Single(x=>x!["spawnId"]!.GetValue<uint>()==13422)!;var ch=pub["choices"]!.AsArray().Single(x=>x!["key"]!.GetValue<string>()=="quest:1209:publisher")!;var g=ch["dialogueGroups"]!.AsArray().Single(x=>x!["timing"]!.GetValue<string>()=="before"&&x["phase"]!.GetValue<string>()=="Accept"&&x["index"]!.GetValue<int>()==0)!;g["lines"]![0]!["dialogueId"]=1206100;})),"same text other-task page cannot substitute");
string h=new('a',64),token=new('b',64),delivery=new('c',32);NewGuide1206Scope Scope(uint id)=>new(id,"synthetic-owner",1,1,1,1,100013422,13422,1004,1,h,0,h);
foreach(uint id in new uint[]{1206,1209}){
 var req=new NewGuide1206Request(1,NewConfiguredGuide1206.Mode,binding.Identity,id,1,NewGuide1206Operation.Inspect,Scope(id));
 Check(NewConfiguredGuide1206.RequestShape(req),$"inspect {id}");Check(!NewConfiguredGuide1206.RequestShape(req with{Scope=Scope(id==1206?1209u:1206u)}),$"crossquest scope {id}");Check(!NewConfiguredGuide1206.RequestShape(req with{Mode="NEW-configured-source-guide1206-fresh-v1"}),$"old mode rejected {id}");
 var def=binding.RequireGuide(id);for(int i=0;i<7;i++){var p=def.BeforePages[i];var ack=req with{Operation=NewGuide1206Operation.Acknowledge,Action="Accept",DeliveryId=delivery,GroupId=p.GroupId,DialogueId=p.DialogueId,PageIndex=i,CompletionNonce=token};Check(NewConfiguredGuide1206.RequestShape(ack),$"ACK shape {id}/{i}");Check(!NewConfiguredGuide1206.RequestShape(ack with{GroupId=id==1206?1209100u:1206100u}),$"ACK wrong group {id}/{i}");var page=new NewGuide1206Page(id,delivery,0,p.GroupId,p.DialogueId,i,7,p.Text,p.TextSha256,token,10000);var reply=new NewGuide1206Reply(1,NewConfiguredGuide1206.Mode,binding.Identity,id,1,"Page","source-page",Scope(id),new(id,"NotAccepted",0,0,0,1,id==1206?2:3,""),Page:page);Check(NewConfiguredGuide1206.ReplyShape(reply),$"page reply {id}/{i}");Check(!NewConfiguredGuide1206.ReplyShape(reply with{Page=page with{QuestId=id==1206?1209u:1206u}}),$"reply other quest {id}/{i}");}
}
Check(NewRecordedQuestLogProtocol.MaximumRows==6,"six journal bound");
foreach(uint id in new uint[]{1204,1205,1206,1207,1208,1209}){string primitive=id is 1204 or 1207?"Talk":id is 1205 or 1208?"Kill":"Guide";Check(NewRecordedQuestLogProtocol.RowShape(new(id,primitive,"Accepted",0,primitive=="Kill"?3:1,h,false,"recorded",false)),"journal exact "+id);}
Check(!NewRecordedQuestLogProtocol.RowShape(new(1210,"Talk","Accepted",0,1,h,false,"unknown",false)),"journal no1210");
Check(!NewRecordedQuestLogProtocol.RowShape(new(1209,"Guide","Completed",1,1,h,false,"unproven",false)),"no unproven reward");
Console.WriteLine($"TOTAL_PASS={count}");
