using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
var cases=new List<string>();void Check(bool ok,string name){if(!ok)throw new Exception(name);cases.Add(name);}
var s=new CombatSkillState{RequestId="request",CharacterId=1,Generation=1,Revision=2,PlayerRevision=3,Enabled=true,IsolatedQaProfile=true,ContactAuthority="new-isolated-qa-contact-no-original-npc-placement",Saved=true,Provenance="OracleFixture",SharedFrame=180,Hp=36,MaxHp=100,Experience=4910000,Cash=4955000,PlayerLevel=53,Sect=10,Route=30,Learned=[new(1223,1,1),new(1228,1,1)],PassiveActive=true,EffectsEnabled=true,PointContribution=25,PercentContribution=1,LastHealFrame=180,LastHealBefore=10,LastHealAfter=36,Quote=new(2,41,90000,45000,700,false,true,"")};
bool State(CombatSkillState v)=>CombatSkillEnvelope.TryState(new(CombatSkillOp.State,WireJson.Encode(v)),out _);
bool JsonState(string j)=>CombatSkillEnvelope.TryState(new(CombatSkillOp.State,Encoding.UTF8.GetBytes(j)),out _);
Check(State(s),"valid server state");Check(State(s with{Quote=new(0,53,0,0,700,false,false,"combat_skill_at_maximum")}),"terminal max-level quote");Check(!State(s with{Quote=new(0,53,1,0,700,false,true,"")}),"terminal quote cannot learn or debit");var baseline=JsonNode.Parse(WireJson.Encode(s))!.AsObject();
foreach(string branch in new[]{"","quote","learned.0"})
{
 JsonObject Locate(JsonObject root){JsonNode n=root;foreach(string p in branch.Split('.',StringSplitOptions.RemoveEmptyEntries))n=int.TryParse(p,out int i)?n[i]!:n[p]!;return n.AsObject();}
 foreach(string f in Locate(baseline).Select(p=>p.Key).ToArray()){var copy=baseline.DeepClone().AsObject();Locate(copy).Remove(f);Check(!JsonState(copy.ToJsonString()),"missing "+branch+"."+f);}
 var extra=baseline.DeepClone().AsObject();Locate(extra)["unknownAuthority"]=1;Check(!JsonState(extra.ToJsonString()),"unknown "+branch);
}
Check(!JsonState(baseline.ToJsonString().Replace("\"version\":1","\"version\":1,\"version\":1")),"duplicate version");
foreach(string j in new[]{"null","[]","{}","{","false"})Check(!JsonState(j),"malformed "+j);
Check(!State(s with{Version=2}),"wrong version");Check(!State(s with{Generation=0}),"zero generation");Check(!State(s with{CharacterId=0}),"zero character");
Check(!State(s with{Hp=101}),"over max hp");Check(!State(s with{Cash=-1}),"negative cash");Check(!State(s with{Learned=[new(1228,1,1),new(1228,1,1)]}),"duplicate learned");
Check(State(s with{GlobalRandomSeed=123}),"QA diagnostic seed");Check(!State(s with{Enabled=false,IsolatedQaProfile=false,GlobalRandomSeed=123}),"no ordinary seed leak");
Check(!State(s with{ContactAuthority="fake NPC"}),"foreign authority");Check(!State(s with{LastHealFrame=181}),"future heal frame");
Check(CombatSkillEnvelope.Follows(s,s,1,1),"identical revision");Check(CombatSkillEnvelope.Follows(s with{SharedFrame=181,GlobalRandomSeed=123},s,1,1),"clock advances independent of player");
Check(!CombatSkillEnvelope.Follows(s,s,2,1),"foreign owner");Check(!CombatSkillEnvelope.Follows(s,s,1,2),"foreign generation");
Check(!CombatSkillEnvelope.Follows(s with{Revision=1},s,1,1),"stale combat");Check(!CombatSkillEnvelope.Follows(s with{PlayerRevision=2},s,1,1),"stale player");
Check(!CombatSkillEnvelope.Follows(s with{SharedFrame=179},s,1,1),"stale shared frame");Check(!CombatSkillEnvelope.Follows(s with{Hp=99},s,1,1),"same revision hp change");
Check(CombatSkillEnvelope.Follows(s with{PlayerRevision=4,Experience=5000000,Cash=5000000},s,1,1),"independent story rewards");
Check(!CombatSkillEnvelope.Follows(s with{PlayerRevision=4,Learned=[]},s,1,1),"independent player update cannot alter learned");
var r=new CombatSkillReply{RequestId="learn",RequestOpcode=CombatSkillOp.LearnOrUpgrade,Accepted=true,Saved=true,State=s with{RequestId=""},Effects=[new("LearnSkill",0,1,"")]};
bool Reply(CombatSkillReply v)=>CombatSkillEnvelope.TryReply(new(CombatSkillOp.Reply,WireJson.Encode(v)),out _);
Check(Reply(r),"accepted reply");Check(!Reply(r with{RequestId=""}),"reply requires id");Check(!Reply(r with{RequestOpcode=CombatSkillOp.Changed}),"reply wrong opcode");Check(!Reply(r with{State=null}),"accepted requires state");
Check(!Reply(r with{State=s}),"nested state cannot claim request");Check(Reply(r with{Accepted=false,State=null,Effects=[],Code="disabled"}),"disabled denial");
var rr=JsonNode.Parse(WireJson.Encode(r))!.AsObject();foreach(string f in rr.Select(p=>p.Key).ToArray()){var c=rr.DeepClone().AsObject();c.Remove(f);Check(!CombatSkillEnvelope.TryReply(new(CombatSkillOp.Reply,Encoding.UTF8.GetBytes(c.ToJsonString())),out _),"reply missing "+f);}
string report=JsonSerializer.Serialize(new{success=true,count=cases.Count,cases,scope="Production combat envelope only; rendered controller and actual host separately verified"},new JsonSerializerOptions{WriteIndented=true});if(args.Length>0)File.WriteAllText(args[0],report);Console.WriteLine("PASS "+cases.Count);
