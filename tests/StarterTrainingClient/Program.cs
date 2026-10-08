using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.Client.Business;

var cases=new List<string>();
void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);cases.Add(name);}
const long now=1700000000000;
var state=new StarterTrainingState{CharacterId=4,CharacterGeneration=2,Revision=30,MovementSession=new string('a',32),PositionRevision=30,Session=new string('b',64),SessionExpiresUnixMs=now+120000,
    PolicyId=StarterTrainingEnvelope.Policy,SourceCatalogSha256=StarterTrainingEnvelope.Catalog,Adopted=true,QuestAccepted=true,KillCount=0,RequiredKills=3,AttackDamage=10,AttackCooldownMs=700,AttackRange=1.5,ServerUnixMs=now,
    Targets=Enumerable.Range(1,3).Select(id=>new StarterTrainingTarget(id,1,"新手练功木桩",100,10025,StarterTrainingEnvelope.Anchors[id-1],30,30,false)).ToArray()};
var reply=new StarterTrainingReply{RequestId="owned-request",RequestOpcode=StarterTrainingOp.StateRequest,Enabled=true,Accepted=true,Saved=true,State=state};
bool Valid(StarterTrainingReply r)=>StarterTrainingEnvelope.TryReply(new(StarterTrainingOp.Reply,WireJson.Encode(r)),out _);
bool JsonValid(string json)=>StarterTrainingEnvelope.TryReply(new(StarterTrainingOp.Reply,Encoding.UTF8.GetBytes(json)),out _);
Check(Valid(reply),"valid owned training state");
var baseline=JsonNode.Parse(WireJson.Encode(reply))!.AsObject();
foreach(string branch in new[]{"","state","state.targets.0","state.targets.0.position"})
{
    JsonObject At(JsonObject root){JsonNode node=root;foreach(string p in branch.Split('.',StringSplitOptions.RemoveEmptyEntries))node=int.TryParse(p,out int index)?node[index]!:node[p]!;return node.AsObject();}
    foreach(string field in At(baseline).Select(k=>k.Key).ToArray())
    {var copy=baseline.DeepClone().AsObject();At(copy).Remove(field);Check(!JsonValid(copy.ToJsonString()),"missing "+branch+"."+field);}
    var unknown=baseline.DeepClone().AsObject();At(unknown)["authority"]=1;Check(!JsonValid(unknown.ToJsonString()),"unknown "+branch);
    foreach(string field in At(baseline).Select(k=>k.Key).ToArray())
    {string fragment=JsonSerializer.Serialize(field)+":";string json=baseline.ToJsonString();int start=json.IndexOf(fragment,StringComparison.Ordinal);if(start<0)continue;string duplicate=json.Insert(start,fragment+"null,");Check(!JsonValid(duplicate),"duplicate "+branch+"."+field);}
}
foreach(var bad in new[]{
    state with{CharacterId=0},state with{CharacterGeneration=0},state with{Revision=0},state with{PositionRevision=0},state with{MovementSession="foreign"},state with{PolicyId="original-skill"},state with{SourceCatalogSha256=new string('0',64)},
    state with{Session="short"},state with{SessionExpiresUnixMs=now},state with{RequiredKills=4},state with{AttackDamage=20},state with{AttackCooldownMs=600},state with{AttackRange=2},state with{KillCount=1},state with{TriggerCompleted=true},
    state with{Adopted=false},state with{QuestCompleted=true},state with{Targets=state.Targets.Take(2).ToArray()},state with{Targets=[state.Targets[0],state.Targets[0],state.Targets[2]]},
    state with{Targets=state.Targets.Select(t=>t.TargetId==1?t with{Hp=31}:t).ToArray()},state with{Targets=state.Targets.Select(t=>t.TargetId==1?t with{Name="练功木桩"}:t).ToArray()},
    state with{Targets=state.Targets.Select(t=>t.TargetId==1?t with{Position=new(64,0,79)}:t).ToArray()},state with{Targets=state.Targets.Select(t=>t.TargetId==1?t with{Generation=2}:t).ToArray()},
    state with{Targets=state.Targets.Select(t=>t.TargetId==1?t with{DeathCredited=true}:t).ToArray()},state with{NextAttackUnixMs=now+300001}
})Check(!Valid(reply with{State=bad}),"reject invalid state "+cases.Count);
Check(Valid(reply with{State=state with{ServerUnixMs=now-1000,NextAttackUnixMs=now+700}}),"bounded server clock rollback remains readable");
Check(!Valid(reply with{State=state with{ServerUnixMs=long.MaxValue,SessionExpiresUnixMs=long.MaxValue}}),"overflow extreme context rejected");
var hit=state with{Revision=31,PositionRevision=31,NextAttackUnixMs=now+700,Targets=state.Targets.Select(t=>t.TargetId==1?t with{Hp=20}:t).ToArray()};
Check(StarterTrainingEnvelope.Follows(hit,state,4,2),"canonical successful hit advances");
Check(!StarterTrainingEnvelope.Follows(hit with{Revision=30,PositionRevision=30},state,4,2),"same revision divergent HP rejected");
Check(!StarterTrainingEnvelope.Follows(state with{Revision=32,PositionRevision=32,NextAttackUnixMs=now+700},hit,4,2),"higher revision cannot respawn HP");
Check(!StarterTrainingEnvelope.Follows(hit with{Revision=32,PositionRevision=32,NextAttackUnixMs=0},hit,4,2),"higher revision cannot reset cooldown");
Check(!StarterTrainingEnvelope.Follows(hit,state,5,2),"wrong owner rejected");Check(!StarterTrainingEnvelope.Follows(hit,state,4,3),"wrong generation rejected");
Check(StarterTrainingEnvelope.Follows(state with{Session=new string('c',64),ServerUnixMs=now+1000,SessionExpiresUnixMs=now+121000},state,4,2),"same authority fresh purpose token accepted");
var dead=state with{Revision=40,PositionRevision=40,KillCount=3,TriggerCompleted=true,Targets=state.Targets.Select(t=>t with{Hp=0,DeathCredited=true}).ToArray()};
Check(Valid(reply with{State=dead}),"three committed deaths state");
Check(!StarterTrainingEnvelope.Follows(state with{Revision=41,PositionRevision=41},dead,4,2),"higher revision cannot reset kill credit");
var completed=dead with{QuestAccepted=false,QuestCompleted=true,Session="",SessionExpiresUnixMs=0};Check(Valid(reply with{State=completed}),"completed state retains three dead identities");
Check(!StarterTrainingEnvelope.Follows(dead with{Revision=41,PositionRevision=41},completed,4,2),"completed cannot become accepted again");
Check(!StarterTrainingEnvelope.TryReply(new(StarterTrainingOp.Changed,WireJson.Encode(reply)),out _),"Changed cannot carry request ownership");
Check(StarterTrainingEnvelope.TryReply(new(StarterTrainingOp.Changed,WireJson.Encode(reply with{RequestId="",RequestOpcode=StarterTrainingOp.Changed})),out _),"bounded Changed shape");
foreach(string gender in new[]{"male","female"})
{
    string hash=gender=="male"?StarterStoryEnvelope.CityCatalog:StarterStoryEnvelope.FemaleCityCatalog;
    var route=new (int Id,string From,string To)[]{(261,"yesou","yesou"),(262,"yesou","weapons"),(263,"weapons","weapons"),(gender=="male"?264:265,"weapons",gender=="male"?"mens-clothing":"womens-clothing"),(gender=="male"?266:267,gender=="male"?"mens-clothing":"womens-clothing","accessories"),(268,"accessories","medicine"),(269,"medicine","general-store"),(270,"general-store","yesou"),(271,"yesou","city-guard"),(272,"city-guard","martial-teacher"),(273,"martial-teacher","martial-teacher")};
    var tasks=route.Select(t=>new StarterStoryTaskState(t.Id,"任务"+t.Id,t.From,t.To,t.Id==273,t.Id!=273,t.Id!=273,false,false,"","",[],[])).ToArray();
    var story=new StarterStoryState(4,2,30,1,310,200,60,37,1000,11,0,tasks,[],1,hash,gender=="male"?"new-original-citytour264-272-unopened-rewards-v1":"new-original-female-citytour265-272-unopened-rewards-v2",1,2)
    {StarterTraining=new(StarterTrainingEnvelope.Policy,StarterTrainingEnvelope.Catalog,true,0,3,false,1)};
    var storyReply=new StarterStoryReply{RequestId="owned",RequestOpcode=StarterStoryOp.StateRequest,Enabled=true,Accepted=true,Saved=true,SwitchPolicy="new-explicit-starter261-273-enable-v1",State=story};
    bool Story(StarterStoryReply r)=>StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply,WireJson.Encode(r)),out _);
    Check(Story(storyReply),gender+" training extension retains source city branch");
    Check(!Story(storyReply with{SwitchPolicy="new-explicit-starter261-272-enable-v1"}),gender+" extension requires explicit switch");
    Check(!Story(storyReply with{State=story with{StarterTraining=null}}),gender+" eleven tasks require summary");
    Check(!Story(storyReply with{State=story with{Tasks=tasks.Select(t=>t.TaskId==272?t with{Completed=false}:t).ToArray()}}),gender+" training cannot bypass genuine272");
    Check(!Story(storyReply with{State=story with{StarterTraining=story.StarterTraining! with{MainTaskNew11B=0}}}),gender+" training metric bound to adoption");
}
string report=JsonSerializer.Serialize(new{success=true,count=cases.Count,cases,scope="Pure production envelopes; rendered TCP acceptance is separate"},new JsonSerializerOptions{WriteIndented=true});
if(args.Length==1)File.WriteAllText(args[0],report+"\n");Console.WriteLine(report);
