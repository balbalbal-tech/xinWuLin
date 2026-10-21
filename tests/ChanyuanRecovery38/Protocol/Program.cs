using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
int checks=0;void Check(bool ok,string reason){if(!ok)throw new Exception(reason);checks++;}
var q=new MobileChanyuanLearningRequest{RequestId="actual-typed-shape",CharacterId=1,Generation=1,MovementSession=new('A',32),MapId=25,Action="state",ExpectedEquipmentRevision=1,ExpectedPlayerRevision=1,ExpectedActorRevision=1};
Check(MobileChanyuanLearningContract.Request(2432,q),"state shape");
Check(MobileChanyuanLearningContract.Request(2432,q with{Action="open",ExpectedStateSequence=1}),"open shape");
var learned=q with{Action="learn",ExpectedStateSequence=1,ContactToken=new('a',64)};
Check(MobileChanyuanLearningContract.Request(2433,learned),"learn shape");
Check(!MobileChanyuanLearningContract.Request(2432,learned),"never confuse existing op schemas");
Check(!MobileChanyuanLearningContract.Request(187,q),"no active cast");
Check(!MobileChanyuanLearningContract.Request(2433,q),"no state as learn");
foreach(var bad in new[]{q with{PolicyId="legacy"},q with{PolicyVersion=2},q with{CapabilitySha256=new('0',64)},q with{SkillId=35},q with{SkillId=36},q with{TargetSourceUid=28732},q with{MapId=8},q with{Generation=0},q with{ExpectedEquipmentRevision=0},q with{Action="supply"}})
 Check(!MobileChanyuanLearningContract.Request(2432,bad),"exact identity rejects mutation");
Check(MobileChanyuanLearningContract.OperationId(q)==MobileChanyuanLearningContract.OperationId(q with{Action="open"}),"same scoped request id conflicts not second operation");
Check(MobileChanyuanLearningContract.RequestHash(q)!=MobileChanyuanLearningContract.RequestHash(q with{Action="open"}),"payload mutation hash differs");
var s=new MobileChanyuanLearningState{Sequence=1,EquipmentRevision=1,PlayerRevision=1,ActorRevision=1,MetricRevision=0,Status="unlearned"};
Check(MobileChanyuanLearningContract.ValidState(s),"unlearned no contact");
Check(MobileChanyuanLearningContract.ValidState(s with{CanLearn=true,ContactToken=new('A',64),ContactExpiresMs=1,TeacherCreation=1}),"exact current contact");
Check(!MobileChanyuanLearningContract.ValidState(s with{CanLearn=true}),"no contact no learn");
Check(!MobileChanyuanLearningContract.ValidState(s with{CollectedMs=1}),"unlearned no bank");
Check(!MobileChanyuanLearningContract.ValidState(s with{Learned=true,CompletedWindows=257}),"bounded receipt count");
var r=new MobileChanyuanLearningReply{RequestId=q.RequestId,RequestOpcode=2432,Action="state",CharacterId=1,Generation=1,MovementSession=q.MovementSession,MapId=25,Accepted=true,Saved=true,State=s};
Check(MobileChanyuanLearningContract.ValidReply(r),"typed reply");
Check(!MobileChanyuanLearningContract.ValidReply(r with{Saved=false}),"no accepted unpublished");
Check(!MobileChanyuanLearningContract.ValidReply(r with{State=null}),"no missing owner state");
Check(!MobileChanyuanLearningContract.ValidReply(r with{PolicyVersion=2}),"wrong version");
foreach(object value in new object[]{q,s,r})
{
 var tree=JsonNode.Parse(WireJson.Encode((object)value))!.AsObject();
 foreach(var key in tree.Select(x=>x.Key).ToArray())
 {
  if(key is "version" or "requestId")continue; // Checked by the existing framed control boundary, not redeclared here.
  var copy=JsonNode.Parse(tree.ToJsonString())!.AsObject();copy.Remove(key);bool rejected=false;
  try{_=JsonSerializer.Deserialize(copy.ToJsonString(),value.GetType(),WireJson.Options);}catch(JsonException){rejected=true;}
  Check(rejected,"required field "+value.GetType().Name+"."+key);
 }
 var unknown=JsonNode.Parse(tree.ToJsonString())!.AsObject();unknown["legacyDamage"]=99;bool denied=false;
 try{_=JsonSerializer.Deserialize(unknown.ToJsonString(),value.GetType(),WireJson.Options);}catch(JsonException){denied=true;}
 Check(denied,"unknown field denied");
}
foreach(ushort op in new[]{Op.AuthRegister,Op.AuthLogin,Op.AuthResume})
{
 Check(MobileChanyuanLearningContract.Capability(MobileChanyuanContract.PolicyId,1,MobileChanyuanLearningContract.CapabilitySha256),"exact cap contract "+op);
 Check(!MobileChanyuanLearningContract.Capability(null,0,null),"omitted cap contract "+op);
 Check(!MobileChanyuanLearningContract.Capability(MobileChanyuanContract.PolicyId,1,new('0',64)),"wrong hash cap contract "+op);
}
Console.WriteLine($"CHANYUAN_PROTOCOL_FINALPASS {checks}; pure schema contract only, no Auth handler/TCP claim");
