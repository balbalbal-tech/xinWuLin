using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
int checks=0;
void Check(bool b,string name){if(!b)throw new Exception(name);Console.WriteLine($"PASS {++checks} {name}");}
byte[] Read(string name)=>File.ReadAllBytes(Path.Combine(args[0],name));
var binding=NewGuide1206BindingInput.Compile(Read("ordinary-guide1206-1209-source-deployment.v2.json"),Read("npc-readonly-source.v1.json.gz"),Read("talk-family-source-dialogue.v1.json"),Read("talk-kill-source-dialogue.v1.json"));
var def=binding.FourTaskPresentation.TalkInput.Definitions.Single(x=>x.QuestId==1207);
Check(def.CareerMask==8&&def.Verifier is{EntityId:100013422,SpawnId:13422,PrototypeId:1004,MapId:1,SourceSha256:"dca16f42426c2d869d30af10d40f00f0456e2fb669eda83ba31ed2915cb09b65"},"canonical career3 source matches existing exact Main NPC resolver");
var row=new NewRecordedQuestLogRow(1207,"Talk","Accepted",0,1,def.SourceSha256,false,"fixture recorded accepted task");
Check(NewRecordedTaskNavigationIntent.Row(row,def.SourceSha256),"accepted source1207 can navigate to its task NPC");
foreach(var bad in new[]{row with{QuestId=1210},row with{Primitive="Kill"},row with{TargetCount=3},row with{Category="Completed"},row with{Progress=1},row with{RewardReceiptVerified=true},row with{ExecutionEnabled=true},row with{DefinitionSourceSha256=new string('f',64)}})
 Check(!NewRecordedTaskNavigationIntent.Row(bad,def.SourceSha256),"ineligible or foreign recorded row refused "+checks);
Check(NewRecordedTaskNavigationIntent.Row(row with{Category="AwaitingSubmit",Progress=1},def.SourceSha256),"existing1207 submission navigation preserved");
Check(NewRecordedTaskNavigationIntent.Row(row with{QuestId=1204},def.SourceSha256),"existing1204 accepted shape preserved");
var time=new Clock();var intent=new NewRecordedTaskNavigationIntent(time);var owner=new NewRecordedQuestJournalContext(new object(),1,1,new("fixture",2,1,3,4,1));
NewRecordedQuestLogReply Reply(NewRecordedQuestJournalContext o,NewRecordedQuestLogRow r)=>new(1,NewRecordedQuestLogProtocol.Mode,11,12,true,"observed",new(o.Owner,10,new string('a',64),binding.DeploymentIdentity),[r]);
var reply=Reply(owner,row);var read=new NewRecordedQuestLogRequest(1,NewRecordedQuestLogProtocol.Mode,11,12,owner.Owner);
Check(intent.Start(owner,reply,def.SourceSha256,binding.DeploymentIdentity,"",1207)&&intent.Stage==NewRecordedTaskNavigationIntent.Phase.AwaitEntry,"same-map click starts read-only navigation intent");
Check(intent.BindRead(read)&&intent.Stage==NewRecordedTaskNavigationIntent.Phase.FreshRead,"fresh journal read required before approach");
Check(intent.AcceptRead(reply)&&intent.Stage==NewRecordedTaskNavigationIntent.Phase.NpcApproach,"matching fresh1207 fact admits existing NPC approach");
Check(!intent.KillTarget&&!intent.GuideLandmark&&!intent.BeginKill()&&!intent.BeginLandmark(),"talk navigation grants no attack or guide action");
intent.Cancel();Check(!intent.Active,"explicit cancel retires continuation");
foreach(var bad in new[]{reply with{ExecutionEnabled=true},reply with{Accepted=false},reply with{Rows=[row,row]},reply with{Scope=reply.Scope! with{DeploymentSha256=new string('b',64)}}})
 Check(!intent.Start(owner,bad,def.SourceSha256,binding.DeploymentIdentity,"",1207),"untrusted or duplicate start refused "+checks);
Check(intent.Start(owner,reply,def.SourceSha256,binding.DeploymentIdentity,"",1207)&&intent.BindRead(read),"new explicit start binds read");
Check(!intent.AcceptRead(reply with{Rows=[row with{Category="AwaitingSubmit",Progress=1}]})&&!intent.Active,"changed task fact stops continuation, never submits");
foreach(var changed in new[]{owner with{Transport=new object()},owner with{ReceiveGeneration=2},owner with{Owner=owner.Owner with{LifeSequence=2}},owner with{Owner=owner.Owner with{MapEpoch=4}}})
 {Check(intent.Start(owner,reply,def.SourceSha256,binding.DeploymentIdentity,"",1207),"start lifecycle case "+checks);Check(!intent.Tick(changed)&&!intent.Active,"owner or life change cancels "+checks);}
var abroad=owner with{Owner=owner.Owner with{MapId=25}};var abroadReply=Reply(abroad,row);
Check(!intent.Start(abroad,abroadReply,def.SourceSha256,binding.DeploymentIdentity,"",1207),"cross-map requires existing portal");
Check(intent.Start(abroad,abroadReply,def.SourceSha256,binding.DeploymentIdentity,"NEW-guide:25:1",1207),"cross-map starts ordinary guide approach");
var travel=new NewConfiguredWorldTravelRequest(3,4,"NEW-guide:25:1");Check(intent.BeginTravel(travel)&&intent.Dispatch(travel),"existing travel intent order preserved");
var arrived=owner with{Owner=owner.Owner with{MapEpoch=4,WorldRevision=5}};Check(intent.Arrive(arrived)&&intent.Stage==NewRecordedTaskNavigationIntent.Phase.AwaitEntry,"arrival still requires new entry read");
Check(intent.BindRead(read with{Owner=arrived.Owner})&&intent.AcceptRead(Reply(arrived,row)),"fresh post-travel proof permits source NPC approach");
Check(intent.Start(owner,reply,def.SourceSha256,binding.DeploymentIdentity,"",1207),"deadline case starts");time.Now=60000;Check(!intent.Tick(owner)&&!intent.Active,"unchanged exact60-second deadline");
Check(typeof(NewRecordedTaskNavigationIntent).GetMethod("Tick", [typeof(NewRecordedQuestJournalContext)])?.ReturnType == typeof(bool), "original bool Tick CLR signature remains available");
void StopCase(long age, NewRecordedQuestJournalContext observed, NewRecordedTaskNavigationIntent.StopReason expected, string name)
{
    var clock = new Clock(); var current = new NewRecordedTaskNavigationIntent(clock);
    Check(current.Start(owner, reply, def.SourceSha256, binding.DeploymentIdentity, "", 1207), "reason fixture start: " + name);
    long before = current.Generation; clock.Now = age;
    bool active = current.Tick(observed, out var actual);
    bool keep = expected == NewRecordedTaskNavigationIntent.StopReason.None;
    Check(actual == expected && active == keep && current.Active == keep, "exact reason and original continuation outcome: " + name);
    Check(current.Generation == before + (keep ? 0 : 1), "same single cancellation generation: " + name);
    Check(keep || current.Owner is null && current.SelectedFact is null && current.Stage == NewRecordedTaskNavigationIntent.Phase.None, "stop removes continuation authority: " + name);
    var legacyClock = new Clock(); var legacy = new NewRecordedTaskNavigationIntent(legacyClock);
    if (!legacy.Start(owner, reply, def.SourceSha256, binding.DeploymentIdentity, "", 1207)) throw new Exception("legacy start");
    legacyClock.Now = age;
    Check(legacy.Tick(observed) == active && legacy.Active == current.Active, "old bool caller has identical outcome: " + name);
    if (!keep)
    {
        long stopped = current.Generation;
        Check(!current.Tick(observed, out var inactive) && inactive == NewRecordedTaskNavigationIntent.StopReason.NotActive && current.Generation == stopped, "already stopped does not cancel again: " + name);
    }
}
StopCase(0, owner, NewRecordedTaskNavigationIntent.StopReason.None, "start instant");
StopCase(59999, owner, NewRecordedTaskNavigationIntent.StopReason.None, "one millisecond before deadline");
StopCase(60000, owner, NewRecordedTaskNavigationIntent.StopReason.DeadlineExpired, "exact deadline");
StopCase(60001, owner, NewRecordedTaskNavigationIntent.StopReason.DeadlineExpired, "after deadline");
StopCase(-1, owner, NewRecordedTaskNavigationIntent.StopReason.ClockUnconfirmed, "backward monotonic time");
foreach (var changed in new[] { owner with { Transport = new object() }, owner with { LocalGeneration = 2 }, owner with { ReceiveGeneration = 2 }, owner with { Owner = owner.Owner with { CharacterId = "other" } }, owner with { Owner = owner.Owner with { ConnectionGeneration = 3 } }, owner with { Owner = owner.Owner with { LifeSequence = 2 } }, owner with { Owner = owner.Owner with { MapId = 25 } }, owner with { Owner = owner.Owner with { MapEpoch = 4 } }, owner with { Owner = owner.Owner with { WorldRevision = 3 } } })
    StopCase(1, changed, NewRecordedTaskNavigationIntent.StopReason.ScopeChanged, "scope component " + checks);
StopCase(1, owner with { Owner = owner.Owner with { WorldRevision = 5 } }, NewRecordedTaskNavigationIntent.StopReason.None, "newer world revision remains allowed");
StopCase(60000, owner with { Transport = new object() }, NewRecordedTaskNavigationIntent.StopReason.DeadlineExpired, "deadline precedes simultaneous foreign owner");
StopCase(-1, owner with { Transport = new object() }, NewRecordedTaskNavigationIntent.StopReason.ClockUnconfirmed, "clock precedes simultaneous foreign owner");
var dormant = new NewRecordedTaskNavigationIntent(new Clock());
Check(!dormant.Tick(owner, out var dormantReason) && dormantReason == NewRecordedTaskNavigationIntent.StopReason.NotActive && dormant.Generation == 0, "never-started reason has no side effects");
Console.WriteLine($"PASS TOTAL {checks} ACTUAL_CLIENT_SOURCE_CANONICAL1207_NO_HOST_NO_TCP_NO_GODOT_MAIN");
sealed class Clock:TimeProvider{public long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
