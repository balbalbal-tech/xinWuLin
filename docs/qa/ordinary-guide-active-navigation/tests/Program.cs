using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
var checks=new List<string>();void Check(bool value,string label){if(!value)throw new Exception(label);checks.Add(label);}
string H(char c)=>new(c,64);
var clock=new Clock();var transport=new object();var owner=new NewRecordedQuestLogOwner("synthetic-navigation-only",7,3,9,100,2);var ctx=new NewRecordedQuestJournalContext(transport,3,4,owner);
var definitions=Enumerable.Range(1204,5).Select(i=>new NewRecordedQuestJournalDefinition((uint)i,"Synthetic definition "+i,H('a'))).ToArray();
NewRecordedQuestLogRow Row()=>new(1204,"Talk","Accepted",0,1,H('a'),false,"Synthetic stored fact, no actual quest history");
NewRecordedQuestLogReply Reply(NewRecordedQuestLogRequest q,NewRecordedQuestLogRow[]? rows=null,long rev=8,string? hash=null)=>new(1,NewRecordedQuestLogProtocol.Mode,q.RequestId,q.ViewGeneration,true,"observed-recorded-quests",new(q.Owner,rev,hash??H('c'),H('b')),rows??[Row()]);
NewRecordedQuestLogRequest Q(NewRecordedQuestJournalContext c,long id=1,long view=1)=>new(1,NewRecordedQuestLogProtocol.Mode,id,view,c.Owner);
NewRecordedTaskNavigationIntent Started(){var n=new NewRecordedTaskNavigationIntent(clock);Check(n.Start(ctx,Reply(Q(ctx)),H('a'),H('b'),"NEW-guide:3:1"),"explicit valid 1204 Active starts");return n;}
var destination=ctx with{Owner=owner with{MapId=1,MapEpoch=10,WorldRevision=102}};
{
 var n=Started();Check(n.Stage==NewRecordedTaskNavigationIntent.Phase.GuideApproach,"cross map starts guide approach");Check(!n.BeginTravel(new(8,100,"NEW-guide:3:1")),"wrong travel epoch refused");Check(!n.BeginTravel(new(9,99,"NEW-guide:3:1")),"old travel revision refused");Check(!n.BeginTravel(new(9,100,"NEW-guide:3:25")),"wrong portal refused");Check(n.BeginTravel(new(9,101,"NEW-guide:3:1")),"travel begins before awaited warning");Check(n.Stage==NewRecordedTaskNavigationIntent.Phase.TravelStarted,"started is not send success");Check(!n.Dispatch(new(9,102,"NEW-guide:3:1")),"changed request revision cannot dispatch");Check(n.Dispatch(new(9,101,"NEW-guide:3:1")),"one exact travel send attempted");Check(!n.Dispatch(new(9,101,"NEW-guide:3:1")),"travel never replayed");Check(n.Arrive(destination),"exact next epoch destination admitted");var q=Q(destination,2,3);Check(n.BindRead(q),"fresh destination read bound");Check(!n.BindRead(q),"second read binding refused");Check(n.AcceptRead(Reply(q)),"same source phase fresh read permits NPC approach");Check(n.Stage==NewRecordedTaskNavigationIntent.Phase.NpcApproach,"arrival grants only approach state not task action");Check(n.Tick(destination with{Owner=destination.Owner with{WorldRevision=110}}),"ordinary walking revision preserves intent");n.Cancel();Check(!n.Active&&!n.Tick(destination),"explicit cancel retires");
}
{
 var n=Started();Check(!n.Dispatch(new(9,101,"NEW-guide:3:1")),"cannot attempt send before BeginTravel");n.BeginTravel(new(9,101,"NEW-guide:3:1"));long generation=n.Generation;n.Cancel();Check(n.Generation>generation,"cancel invalidates awaited generation");Check(!n.Dispatch(new(9,101,"NEW-guide:3:1"))&&!n.Active,"warning await cancellation cannot resurrect navigation");Check(!n.Arrive(destination)&&!n.Active,"late committed Travel cannot resurrect cancelled continuation");
 var unattempted=Started();unattempted.BeginTravel(new(9,101,"NEW-guide:3:1"));Check(!unattempted.Arrive(destination)&&!unattempted.Active,"started but not attempted cannot claim arrival");
 var timed=Started();timed.BeginTravel(new(9,101,"NEW-guide:3:1"));clock.Now=60000;Check(!timed.Tick(ctx)&&!timed.Dispatch(new(9,101,"NEW-guide:3:1")),"deadline while awaited warning retires continuation");clock.Now=0;
}
foreach(var row in new[]{Row() with{QuestId=1207},Row() with{Category="Completed",Progress=1,RewardReceiptVerified=true},Row() with{Primitive="Kill"},Row() with{DefinitionSourceSha256=H('d')},Row() with{ExecutionEnabled=true}}){var n=new NewRecordedTaskNavigationIntent(clock);Check(!n.Start(ctx,Reply(Q(ctx),[row]),H('a'),H('b'),"NEW-guide:3:1"),"unsupported or changed row cannot start");}
{
 var n=new NewRecordedTaskNavigationIntent(clock);Check(!n.Start(ctx,Reply(Q(ctx),[]),H('a'),H('b'),"NEW-guide:3:1"),"empty journal no invented Available");Check(!n.Start(ctx,Reply(Q(ctx),[Row(),Row()]),H('a'),H('b'),"NEW-guide:3:1"),"duplicate target not selected");Check(!n.Start(ctx,Reply(Q(ctx)),H('a'),H('b'),""),"cross map requires actual portal");var local=ctx with{Owner=owner with{MapId=1}};Check(n.Start(local,Reply(Q(local)),H('a'),H('b'),""),"same map still requires fresh read");Check(n.Stage==NewRecordedTaskNavigationIntent.Phase.AwaitEntry&&!n.Dispatch(new(9,100,"x")),"same map cannot dispatch travel");
}
foreach(var changed in new[]{ctx with{Transport=new object()},ctx with{LocalGeneration=4},ctx with{ReceiveGeneration=5},ctx with{Owner=owner with{CharacterId="other-synthetic"}},ctx with{Owner=owner with{ConnectionGeneration=8}},ctx with{Owner=owner with{LifeSequence=3}},ctx with{Owner=owner with{MapEpoch=10}},ctx with{Owner=owner with{MapId=1}},ctx with{Owner=owner with{WorldRevision=99}}}){var n=Started();Check(!n.Tick(changed)&&!n.Active,"unexpected lifecycle retires intent");}
foreach(var bad in new[]{destination with{Owner=destination.Owner with{MapId=25}},destination with{Owner=destination.Owner with{MapEpoch=11}},destination with{Owner=destination.Owner with{LifeSequence=3}},destination with{Owner=destination.Owner with{ConnectionGeneration=8}},destination with{Owner=destination.Owner with{WorldRevision=101}}}){var n=Started();n.BeginTravel(new(9,101,"NEW-guide:3:1"));n.Dispatch(new(9,101,"NEW-guide:3:1"));Check(!n.Arrive(bad)&&!n.Active,"unexpected arrival cancels without route retry");}
foreach(string bad in new[]{"phase","source","deployment","request","view","owner"}){var n=Started();n.BeginTravel(new(9,101,"NEW-guide:3:1"));n.Dispatch(new(9,101,"NEW-guide:3:1"));n.Arrive(destination);var q=Q(destination,2,3);n.BindRead(q);var r=Reply(q);r=bad switch{"phase"=>r with{Rows=[Row() with{Category="AwaitingSubmit",Progress=1}]},"source"=>r with{Rows=[Row() with{DefinitionSourceSha256=H('d')}]},"deployment"=>r with{Scope=r.Scope! with{DeploymentSha256=H('d')}},"request"=>r with{RequestId=1},"view"=>r with{ViewGeneration=2},_=>r with{Scope=r.Scope! with{Owner=owner}}};Check(!n.AcceptRead(r)&&!n.Active,"fresh reply mismatch cancels "+bad);}
{
 clock.Now=0;var n=Started();clock.Now=59000;Check(n.Tick(ctx),"deadline before60s");n.BeginTravel(new(9,101,"NEW-guide:3:1"));n.Dispatch(new(9,101,"NEW-guide:3:1"));n.Arrive(destination);var q=Q(destination);n.BindRead(q);n.AcceptRead(Reply(q));clock.Now=60000;Check(!n.Tick(destination)&&!n.Active,"60s total deadline not reset by travel or read");clock.Now=0;
}
{
 var s=new NewRecordedQuestJournalClientState(clock);var ingress=new NewRecordedQuestJournalIngress(transport,3,4);
 bool Receive(NewRecordedQuestLogReply r)=>s.Receive(ingress,ctx,true,NewRecordedQuestLogProtocol.EncodeReply(r));
 s.Activate(ctx,NewRecordedQuestLogProtocol.Mode,H('b'),definitions);var first=s.Read(ctx)!;Check(s.IsOpen&&s.HasContext&&s.Pending,"visible first flight");
 s.Activate(ctx,NewRecordedQuestLogProtocol.Mode,H('b'),definitions,false);var hidden=s.Read(ctx)!;Check(!s.IsOpen&&s.HasContext&&s.Pending,"hidden pending is context not modal");Check(hidden.RequestId>first.RequestId&&hidden.ViewGeneration>first.ViewGeneration,"hidden uses shared increasing sequence and view");Check(s.Read(ctx) is null,"hidden one flight only");Check(!Receive(Reply(first))&&s.Pending&&!s.IsOpen,"old visible reply cannot consume hidden request or pop page");Check(Receive(Reply(hidden))&&!s.IsOpen&&s.Display(ctx) is not null,"hidden accepted facts remain hidden");
 s.Activate(ctx,NewRecordedQuestLogProtocol.Mode,H('b'),definitions);var last=s.Read(ctx)!;Check(last.RequestId>hidden.RequestId&&last.ViewGeneration>hidden.ViewGeneration,"return visible sequence strictly increases");Check(!Receive(Reply(hidden))&&s.Pending,"old hidden reply cannot consume visible request");Check(Receive(Reply(last))&&s.IsOpen,"fresh visible reply succeeds");
 s.Activate(ctx,NewRecordedQuestLogProtocol.Mode,H('b'),definitions,false);var closed=s.Read(ctx)!;s.Close();Check(!Receive(Reply(closed))&&!s.HasContext&&!s.IsOpen&&!s.Pending,"close retires hidden flight and ignores late packet");
 s.Activate(ctx,NewRecordedQuestLogProtocol.Mode,H('b'),definitions,false);var floor=s.Read(ctx)!;bool rejected=false;try{Receive(Reply(floor,rev:7,hash:H('d')));}catch(InvalidDataException){rejected=true;}Check(rejected&&s.Status=="Faulted"&&!s.HasContext,"hidden shares same-entry confirmed root floor");
}
// All five Ready cases are synthetic facts, not actual career eligibility or task execution.
NewRecordedQuestLogRow Ready(uint id)=>new(id,id is 1205 or 1208?"Kill":id==1206?"Guide":"Talk","AwaitingSubmit",id is 1205 or 1208?3:1,id is 1205 or 1208?3:1,H('a'),false,"Synthetic ready fact; no execution permission");
foreach(uint id in new uint[]{1204,1205,1206,1207,1208})
{
 var n=new NewRecordedTaskNavigationIntent(clock);var chosen=Ready(id);Check(NewRecordedTaskNavigationIntent.Row(chosen,H('a')),"ready shape supported "+id);Check(n.Start(ctx,Reply(Q(ctx),[chosen]),H('a'),H('b'),"NEW-guide:3:1",id),"explicit selected Ready starts "+id);Check(n.SelectedFact==chosen,"selected fact retained "+id);Check(n.BeginTravel(new(9,101,"NEW-guide:3:1"))&&n.Dispatch(new(9,101,"NEW-guide:3:1"))&&n.Arrive(destination),"Ready uses same one-hop lifecycle "+id);var q=Q(destination,4,5);Check(n.BindRead(q)&&n.AcceptRead(Reply(q,[chosen])),"same Ready fact permits stop-only approach "+id);n.Cancel();Check(n.SelectedFact is null,"cancel clears held fact "+id);
 foreach(var bad in new[]{chosen with{Progress=0},chosen with{TargetCount=9},chosen with{Category="Completed",RewardReceiptVerified=true},chosen with{RewardReceiptVerified=true},chosen with{ExecutionEnabled=true},chosen with{DefinitionSourceSha256=H('d')}}){var reject=new NewRecordedTaskNavigationIntent(clock);Check(!reject.Start(ctx,Reply(Q(ctx),[bad]),H('a'),H('b'),"NEW-guide:3:1",id),"malformed Ready cannot start "+id);}
 if(id is not(1204 or 1206)){var reject=new NewRecordedTaskNavigationIntent(clock);Check(!reject.Start(ctx,Reply(Q(ctx),[chosen with{Category="Accepted",Progress=0}]),H('a'),H('b'),"NEW-guide:3:1",id),"other Active excluded "+id);}
 foreach(string change in new[]{"completed","progress","source","missing","other-quest"})
 {
  var reject=new NewRecordedTaskNavigationIntent(clock);var local=destination;reject.Start(local,Reply(Q(local),[chosen]),H('a'),H('b'),"",id);var rq=Q(local,7,8);reject.BindRead(rq);
  var altered=change switch{"completed"=>new[]{chosen with{Category="Completed",RewardReceiptVerified=true}},"progress"=>new[]{chosen with{Progress=0}},"source"=>new[]{chosen with{DefinitionSourceSha256=H('d')}},"missing"=>Array.Empty<NewRecordedQuestLogRow>(),_=>new[]{Ready(id==1204?1205u:1204u)}};
  Check(!reject.AcceptRead(Reply(rq,altered))&&!reject.Active,"fresh Ready fact change retires "+id+change);
 }
}
{
 var mixed=new[]{Row(),Ready(1205),Ready(1206),Ready(1207),Ready(1208)};var n=new NewRecordedTaskNavigationIntent(clock);
 Check(n.Start(destination,Reply(Q(destination),mixed),H('a'),H('b'),"",1208)&&n.SelectedFact?.QuestId==1208,"mixed batch selects explicit quest not first eligible");var q=Q(destination,9,9);n.BindRead(q);Check(!n.AcceptRead(Reply(q,[Row(),Ready(1205)])),"other eligible batch records cannot substitute selected quest");
 Check(!n.Start(ctx,Reply(Q(ctx),mixed),H('a'),H('b'),"NEW-guide:3:1",1209),"unsupported selected quest rejected");
 Check(!n.Start(ctx,Reply(Q(ctx),[Row(),Ready(1205),Ready(1208) with{Progress=0}]),H('a'),H('b'),"NEW-guide:3:1",1208),"invalid selected Ready cannot borrow another valid batch record");
 Check(!n.Start(ctx,Reply(Q(ctx),[Ready(1205)]),H('a'),H('b'),"NEW-guide:3:1"),"default selection never silently picks different ready quest");
}
NewRecordedQuestLogRow GuideActive()=>Ready(1206) with{Category="Accepted",Progress=0};
NewRecordedTaskNavigationIntent GuideStart()
{
 var n=new NewRecordedTaskNavigationIntent(clock);Check(n.Start(destination,Reply(Q(destination),[GuideActive()]),H('a'),H('b'),"",1206),"explicit GuideActive starts");Check(n.GuideLandmark,"GuideActive uses landmark not verifier");return n;
}
foreach(string terminal in new[]{"Ready","Active"})
{
 var n=GuideStart();Check(!n.BeginLandmark(),"cannot approach before fresh Active confirmation");var before=Q(destination,10,10);Check(n.BindRead(before)&&n.AcceptRead(Reply(before,[GuideActive()])),"Guide pre-route fresh Active exact");Check(n.BeginLandmark(),"Guide landmark phase explicit");Check(!n.BeginLandmark(),"landmark approach not replayed");var final=Q(destination with{Owner=destination.Owner with{WorldRevision=120}},11,11);Check(n.BindArrivalRead(final),"settled arrival gets one new Read");Check(!n.BindArrivalRead(final),"no automatic repeated arrival Read");var r=Reply(final,[terminal=="Ready"?Ready(1206):GuideActive()]);Check(n.ObserveGuideArrival(r)==terminal,"terminal observed natural "+terminal+" without mutation");Check(n.SelectedFact!.Category=="Accepted"&&!n.SelectedFact.ExecutionEnabled,"observation never changes selected fact or grants operation");n.Cancel();Check(!n.Active&&n.ObserveGuideArrival(r) is null&&!n.BindArrivalRead(final),"caller terminal retirement cannot retry or revive");
}
foreach(string bad in new[]{"request","view","life","connection","epoch","map","deployment","source","quest","phase","progress","receipt","execution","duplicate"})
{
 var n=GuideStart();var q=Q(destination,10,10);n.BindRead(q);n.AcceptRead(Reply(q,[GuideActive()]));n.BeginLandmark();var arrival=Q(destination,11,11);n.BindArrivalRead(arrival);var r=Reply(arrival,[Ready(1206)]);
 r=bad switch{
 "request"=>r with{RequestId=10},"view"=>r with{ViewGeneration=10},
 "life"=>r with{Scope=r.Scope! with{Owner=destination.Owner with{LifeSequence=3}}},
 "connection"=>r with{Scope=r.Scope! with{Owner=destination.Owner with{ConnectionGeneration=8}}},
 "epoch"=>r with{Scope=r.Scope! with{Owner=destination.Owner with{MapEpoch=11}}},
 "map"=>r with{Scope=r.Scope! with{Owner=destination.Owner with{MapId=2}}},
 "deployment"=>r with{Scope=r.Scope! with{DeploymentSha256=H('d')}},
 "source"=>r with{Rows=[Ready(1206) with{DefinitionSourceSha256=H('d')}]},
 "quest"=>r with{Rows=[Ready(1204)]},
 "phase"=>r with{Rows=[Ready(1206) with{Category="Completed"}]},
 "progress"=>r with{Rows=[Ready(1206) with{Progress=0}]},
 "receipt"=>r with{Rows=[Ready(1206) with{RewardReceiptVerified=true}]},
 "execution"=>r with{ExecutionEnabled=true},_=>r with{Rows=[Ready(1206),Ready(1206)]}};
 Check(n.ObserveGuideArrival(r) is null,"invalid arrival has no confirmed outcome "+bad);n.Cancel();Check(!n.Active,"invalid arrival terminal caller cancels "+bad);
}
{
 var n=GuideStart();var q=Q(destination,10,10);n.BindRead(q);Check(n.ObserveGuideArrival(Reply(q,[Ready(1206)]))=="Ready","already-at-landmark natural Ready can terminate initial fresh observation");Check(!n.AcceptRead(Reply(q,[Ready(1206)])),"natural Ready does not silently satisfy pre-route held Active fact");
 var other=Started();Check(!other.GuideLandmark&&!other.BeginLandmark()&&other.ObserveGuideArrival(Reply(Q(ctx),[Ready(1206)])) is null,"nonGuide cannot acquire landmark branch");
 var ready=new NewRecordedTaskNavigationIntent(clock);ready.Start(destination,Reply(Q(destination),[Ready(1206)]),H('a'),H('b'),"",1206);Check(!ready.GuideLandmark&&!ready.BeginLandmark(),"Guide Ready stays verifier route not landmark");
 var dup=new NewRecordedTaskNavigationIntent(clock);Check(!dup.Start(destination,Reply(Q(destination),[GuideActive(),Ready(1206)]),H('a'),H('b'),"",1206),"duplicate selected phase rows fail closed before Single");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks=checks.Count,scope="Linked production intent and journal state with final Shared codec; synthetic identities and facts only; no Host/Main/Store, no task operations",labels=checks}));
sealed class Clock:TimeProvider{public long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
