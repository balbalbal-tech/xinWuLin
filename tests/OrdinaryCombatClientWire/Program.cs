using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
var checks=new List<string>();void Check(bool ok,string name){if(!ok)throw new Exception(name);checks.Add(name);}
string session=new('a',OrdinaryCombatContract.MovementSessionHexLength),token=new('b',OrdinaryCombatContract.TokenHexLength);
var active=new ActiveSkillState{CharacterId=1,Generation=1,Revision=1,PlayerRevision=2,Enabled=true,IsolatedQaProfile=false,Saved=true,
 CompatibilityPolicy=ActiveSkillVisualAdapter.OrdinaryContract,Provenance="explicit synthetic wire fixture",Hp=100,MaxHp=100,Gas=10,MaxGas=10,
 SkillId=35,SkillLevel=1,NextCastSequence=1,MovementSession=session,PositionRevision=2,Target=new(3500000001,1,1,10001,120,120,"alive",new(1,0,2),0,0,0)};
var empty=new OrdinaryCombatState{RequestId="read",CharacterId=1,Generation=1,ActorRevision=1,PlayerRevision=1,Enabled=true,Saved=true,
 PolicyId=OrdinaryCombatEnvelope.Policy,CombatNamespace=OrdinaryCombatEnvelope.Namespace,MovementSession=session,PositionRevision=1};
var owned=empty with{ActorRevision=2,PlayerRevision=2,PositionRevision=2,Learned=[new(35,1,1)],Combat=active};
bool State(OrdinaryCombatState s)=>OrdinaryCombatEnvelope.TryRead(new(OrdinaryCombatOp.State,WireJson.Encode(s)),out _,out _);
bool JsonState(string s)=>OrdinaryCombatEnvelope.TryRead(new(OrdinaryCombatOp.State,Encoding.UTF8.GetBytes(s)),out _,out _);
Check(State(empty)&&!OrdinaryCombatEnvelope.Owned(empty),"unlearned snapshot is valid but grants nothing");
Check(State(owned)&&OrdinaryCombatEnvelope.Owned(owned),"only saved separate combat namespace owns GS35 L1");
Check(State(owned with{Saved=false})&&!OrdinaryCombatEnvelope.Owned(owned with{Saved=false}),"unsaved snapshot cannot display owned actionable skill");
Check(State(empty with{CanLearn=true,LearningToken=token,ContactExpiresUnixMs=100}),"64-hex server contact token");
Check(!State(empty with{CanLearn=true}),"no implicit lesson capability");
Check(!State(empty with{CanLearn=true,LearningToken=token,ContactExpiresUnixMs=100,Saved=false}),"unsaved learning blocked");
Check(!State(owned with{CombatNamespace="gs-life"}),"life namespace cannot own combat skill");
Check(!State(owned with{PolicyId="isolated-qa"}),"QA policy cannot masquerade as ordinary lesson");
foreach(int id in new[]{1,3,33,34,177,178,1228})Check(!State(owned with{Learned=[new(id,1,1)]}),"foreign learned ID "+id);
Check(!State(owned with{Learned=[new(35,1,1),new(35,1,1)]}),"duplicate ownership rejected");
Check(!State(owned with{Learned=[new(35,2,2)]}),"client cannot manufacture level upgrade");
Check(!State(owned with{Learned=[]})&&!State(owned with{Combat=null}),"ownership and active state must agree");
Check(!State(owned with{Combat=active with{IsolatedQaProfile=true}}),"isolated active state cannot back ordinary ownership");
Check(!State(owned with{Combat=active with{MovementSession=new('c',OrdinaryCombatContract.MovementSessionHexLength)}}),"cross-session combat rejected");
Check(!State(owned with{Combat=active with{PositionRevision=1}}),"cross-position combat rejected");
Check(!State(owned with{Combat=active with{CharacterId=2}}),"cross-actor combat rejected");
Check(!State(owned with{Combat=active with{Generation=2}}),"cross-generation combat rejected");
Check(ActiveSkillEnvelope.Valid(active),"finite ordinary 214x shape admitted separately");
Check(!ActiveSkillEnvelope.Valid(active with{MovementSession=""}),"ordinary active shape requires explicit movement authority");
Check(ActiveSkillEnvelope.Valid(active with{IsolatedQaProfile=true,MovementSession="",PositionRevision=0,CompatibilityPolicy=ActiveSkillVisualAdapter.WholeContract}),"existing isolated 214x remains valid");
Check(!ActiveSkillEnvelope.Follows(active with{PositionRevision=1},active,1,1),"stale position rejected");
Check(!ActiveSkillEnvelope.Follows(active with{IsolatedQaProfile=true},active,1,1),"same context cannot switch authority kind");
Check(!OrdinaryCombatEnvelope.Follows(owned,owned,2,1,session,2),"foreign owner fence");
Check(!OrdinaryCombatEnvelope.Follows(owned,owned,1,2,session,2),"foreign generation fence");
Check(!OrdinaryCombatEnvelope.Follows(owned,owned,1,1,new('c',OrdinaryCombatContract.MovementSessionHexLength),2),"foreign movement session fence");
Check(!OrdinaryCombatEnvelope.Follows(owned,owned,1,1,session,1),"stale position fence");
Check(!OrdinaryCombatEnvelope.Follows(owned with{ActorRevision=1},owned,1,1,session,2),"older actor revision fence");
Check(!OrdinaryCombatEnvelope.Follows(owned with{PlayerRevision=1},owned,1,1,session,2),"older player revision fence");
var baseline=JsonNode.Parse(WireJson.Encode(owned))!.AsObject();
foreach(string branch in new[]{"","learned.0","combat","combat.target"})
{
 JsonObject Locate(JsonObject root){JsonNode n=root;foreach(string p in branch.Split('.',StringSplitOptions.RemoveEmptyEntries))n=int.TryParse(p,out int i)?n[i]!:n[p]!;return n.AsObject();}
 foreach(string f in Locate(baseline).Select(p=>p.Key).Where(f=>branch!="combat"||f!="rabbitTargets").ToArray()){var copy=baseline.DeepClone().AsObject();Locate(copy).Remove(f);Check(!JsonState(copy.ToJsonString()),"missing "+branch+"."+f);}
 var extra=baseline.DeepClone().AsObject();Locate(extra)["grantAllSkills"]=true;Check(!JsonState(extra.ToJsonString()),"unknown field "+branch);
}
Check(!JsonState(Encoding.UTF8.GetString(WireJson.Encode(owned)).Replace("\"version\":1","\"version\":1,\"version\":1")),"duplicate fields rejected");
foreach(string malformed in new[]{"null","[]","{}","{","false"})Check(!JsonState(malformed),"malformed "+malformed);
long clock=100;var cd=new ActiveSkillCooldown(()=>clock);Check(!cd.Ready,"no authority no cast");Check(cd.Observe(active with{ServerTimeMs=100,CooldownUntilMs=2100}),"server cooldown projection");clock+=1999;Check(cd.RemainingMs==1&&!cd.Ready,"one millisecond still locked");clock++;Check(cd.Ready,"expiry only allows explicit next input");cd.Clear();Check(!cd.Ready,"retirement clears cooldown ownership");
string report=JsonSerializer.Serialize(new{passed=true,count=checks.Count,checks,scope="Pure production envelope and cooldown; synthetic data only. No host or rendered claim."},new JsonSerializerOptions{WriteIndented=true});if(args.Length>0)File.WriteAllText(args[0],report);Console.WriteLine("ORDINARY_COMBAT_CLIENT_WIRE_PASS "+checks.Count);
