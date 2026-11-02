using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
int count=0;void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine($"PASS {++count}: {label}");}
void Reject(Action a,string label){bool rejected=false;try{a();}catch(InvalidDataException){rejected=true;}Check(rejected,label);}
string root=Path.GetFullPath(args.Single());byte[] Read(string p)=>File.ReadAllBytes(Path.Combine(root,p));string cfg="qa-current/careers-v2-candidate/config/new-configured-world/";
var binding=NewGuide1206BindingInput.Compile(Read("next-guide1209-shared/overlay/config/new-configured-world/ordinary-guide1206-1209-source-deployment.v2.json"),Read(cfg+"npc-readonly-source.v1.json.gz"),Read(cfg+"talk-family-source-dialogue.v1.json"),Read(cfg+"talk-kill-source-dialogue.v1.json"));
string H(char x)=>new(x,64);
NewConfiguredEntityState Actor(NewTalkFamilyDisplayNpc n)=>new(new(n.EntityId,n.SpawnId,n.MapId,n.PrototypeId,0,n.Name,"Npc",n.X,n.Y,n.Z,n.Heading,"synthetic-source-identity-test",false,null,null,null,null,"creature_spawn",n.SourceSha256),1,true);
foreach(uint id in new uint[]{1206,1209})
{
 var d=binding.RequireGuide(id);Check(ReferenceEquals(NewReviewedGuideClientSelection.Resolve(binding,id,d.SourceSha256),d),$"{id} selected exactsource definition");Check(NewReviewedGuideClientSelection.Resolve(binding,id,H('0')) is null,$"{id} forgedsource fails");Check(NewReviewedGuideClientSelection.Resolve(binding,id,binding.RequireGuide(id==1206?1209u:1206u).SourceSha256) is null,$"{id} crossguide SHA fails");
 var actor=Actor(d.Publisher);var transport=new object();NewGuide1206ClientContext? ctx=new(transport,1,"synthetic-owner",2,new(1,1000001,3,4,actor.Entity.X,actor.Entity.Z),true);long now=0;
 NewGuide1206ClientState NewState(){var x=new NewGuide1206ClientState(()=>ctx,_=>actor,()=>now);x.Bind(binding,true,binding.Identity);return x;}
 NewGuide1206Snapshot Snap(string phase,int progress=0,long xp=270,string receipt="")=>new(id,phase,progress,xp,xp,1,id==1209?3:2,receipt);
 NewGuide1206Reply Reply(NewGuide1206Request q,string status,NewGuide1206Scope scope,NewGuide1206Snapshot snap,NewGuide1206Capability? cap=null,NewGuide1206Page? page=null)=>new(1,NewConfiguredGuide1206.Mode,binding.Identity,id,q.RequestId,status,"synthetic",scope,snap,cap,page,status=="Committed");
 NewGuide1206Page Page(int index){var x=d.BeforePages[index];return new(id,new string('d',32),0,x.GroupId,x.DialogueId,index,7,x.Text,x.TextSha256,H((char)('1'+index)),10000);}
 var state=NewState();var inspect=state.Inspect(id,actor)!;Check(inspect is not null,$"{id} source publisher Inspect admitted");var scope=inspect!.Scope with{RootRevision=10,RootSha256=H('a')};Check(state.Receive(Reply(inspect,"Capability",scope,Snap("NotAccepted"),new(id,"Accept",H('b'),10000))),$"{id} actual scopedAccept capability admitted");var execute=state.Execute()!;Check(execute.Action=="Accept"&&state.Acknowledge() is null,$"{id} Execute only starts conversation");
 Check(state.Receive(Reply(execute,"Page",scope,Snap("NotAccepted"),page:Page(0))),$"{id} page0 admitted");
 for(int index=0;index<7;index++)
 {
  Check(state.Snapshot!.Phase=="NotAccepted"&&state.Page!.Index==index,$"{id} page{index} not accepted early");var ack=state.Acknowledge()!;Check(ack.PageIndex==index&&ack.GroupId==d.BeforePages[index].GroupId&&ack.DialogueId==d.BeforePages[index].DialogueId,$"{id} own page{index} ACK binds exactsource");
  if(index<6)Check(state.Receive(Reply(ack,"Page",scope,Snap("NotAccepted"),page:Page(index+1))),$"{id} next page{index+1}");
  else Check(state.Receive(Reply(ack,"Committed",scope with{RootRevision=11,RootSha256=H('c')},Snap("Active"))),$"{id} only seventhACK commits Active with zero reward");
 }
 Check(state.Snapshot is{Phase:"Active",RootExperience:270}&&state.Execute() is null,$"{id} Accepted no autoSubmit or reward");
 // Cross-quest identical prose/page hash is not sufficient to transfer an ACK/page.
 var bad=NewState();var qi=bad.Inspect(id,actor)!;var bs=qi.Scope with{RootRevision=10,RootSha256=H('a')};bad.Receive(Reply(qi,"Capability",bs,Snap("NotAccepted"),new(id,"Accept",H('b'),10000)));var qe=bad.Execute()!;var other=binding.RequireGuide(id==1206?1209u:1206u).BeforePages[0];
 Reject(()=>bad.Receive(Reply(qe,"Page",bs,Snap("NotAccepted"),page:Page(0) with{GroupId=other.GroupId,DialogueId=other.DialogueId})), $"{id} otherguide same-text sourcepage rejected");
 var stale=NewState();var qs=stale.Inspect(id,actor)!;ctx=ctx! with{TransportGeneration=2};Check(!stale.Receive(Reply(qs,"Snapshot",qs.Scope with{RootRevision=10,RootSha256=H('a')},Snap("Active")))&&!stale.IsOpen,$"{id} stale receivegeneration retires");ctx=ctx with{TransportGeneration=1};
 var moved=NewState();moved.Inspect(id,actor);ctx=ctx with{Position=ctx.Position with{Revision=5}};moved.Tick();Check(!moved.IsOpen,$"{id} changedworldrevision retires capability");ctx=ctx with{Position=ctx.Position with{Revision=4}};
 var sent=new List<NewGuide1206Request>();NewSourceTaskTrackerSnapshot? tracked=null;var coordinator=new NewGuide1206ClientCoordinator(()=>ctx,_=>actor,sent.Add,()=>now);coordinator.Bind(binding,true,binding.Identity);coordinator.InspectionConfirmed+=(row,npc)=>tracked=row;coordinator.Activate(id,actor);var request=sent.Single();coordinator.Receive(Reply(request,"Snapshot",request.Scope with{RootRevision=10,RootSha256=H('a')},Snap("Active")));Check(tracked?.QuestId==id&&tracked.DefinitionSourceSha256==d.SourceSha256,$"{id} tracker sourceSHA exported only after actualInspect");
 Check(!NewConfiguredGuideDestinationPlan.TryCreate(null,binding,id,d.SourceSha256,ctx.Position,out _),$"{id} no synthetic native path");
}
Check(NewReviewedGuideClientSelection.Resolve(binding,1210,H('a')) is null,"unknown guide rejected");
// Actual journal/navigation reducers: fixedsix source and independent selected1209 row.
var owner=new NewRecordedQuestLogOwner("synthetic-owner",2,1,3,4,3);var context=new NewRecordedQuestJournalContext(new object(),1,1,owner);
var definitions=binding.FourTaskPresentation.TalkInput.Definitions.Select(x=>new NewRecordedQuestJournalDefinition(x.QuestId,x.Title,x.SourceSha256)).Concat(binding.FourTaskPresentation.KillDefinitions.Select(x=>new NewRecordedQuestJournalDefinition(x.QuestId,x.Title,x.SourceSha256))).Concat(binding.GuideDefinitions.Select(x=>new NewRecordedQuestJournalDefinition(x.QuestId,x.Title,x.SourceSha256))).ToArray();
var journal=new NewRecordedQuestJournalClientState();journal.Activate(context,NewRecordedQuestLogProtocol.Mode,binding.DeploymentIdentity,definitions);Check(journal.IsOpen,"sixsource journal admitted");Reject(()=>new NewRecordedQuestJournalClientState().Activate(context,NewRecordedQuestLogProtocol.Mode,binding.DeploymentIdentity,definitions.Where(x=>x.QuestId!=1209)),"oldfive source cannot enter newsixfresh domain");
foreach(uint id in new uint[]{1206,1209})
{
 var d=binding.RequireGuide(id);var row=new NewRecordedQuestLogRow(id,"Guide","Accepted",0,1,d.SourceSha256,false,"synthetic");var initial=new NewRecordedQuestLogReply(1,NewRecordedQuestLogProtocol.Mode,1,1,true,"observed-recorded-quests",new(owner,10,H('a'),binding.DeploymentIdentity),[row]);var nav=new NewRecordedTaskNavigationIntent();Check(nav.Start(context,initial,d.SourceSha256,binding.DeploymentIdentity,"",id)&&nav.GuideLandmark,$"{id} actualselected landmark not firstdefinition");var read=new NewRecordedQuestLogRequest(1,NewRecordedQuestLogProtocol.Mode,2,2,owner);Check(nav.BindRead(read),$"{id} hiddenfresh read bound");Check(nav.ObserveGuideArrival(initial with{RequestId=2,ViewGeneration=2,Rows=[row with{Category="AwaitingSubmit",Progress=1}]})=="Ready",$"{id} own journal Ready observation only");Check(nav.ObserveGuideArrival(initial with{RequestId=2,ViewGeneration=2,Rows=[row with{QuestId=id==1206?1209u:1206u,Category="AwaitingSubmit",Progress=1}]}) is null,$"{id} otherguide arrival cannot cross select");nav.Cancel();Check(!nav.Active,$"{id} cancel retainsno continuation");
}
foreach(uint id in new uint[]{1204,1205,1206,1207,1208,1209})
{
 string primitive=id is 1204 or 1207?"Talk":id is 1205 or 1208?"Kill":"Guide";int target=primitive=="Kill"?3:1;
 var ready=new NewRecordedQuestLogRow(id,primitive,"AwaitingSubmit",target,target,H('a'),false,"synthetic");Check(NewRecordedTaskNavigationIntent.Row(ready,H('a')),$"{id} original Ready verifier navigation retained");Check(!NewRecordedTaskNavigationIntent.Row(ready with{DefinitionSourceSha256=H('b')},H('a')),$"{id} changedsource rejected");
 var active=ready with{Category="Accepted",Progress=0};Check(NewRecordedTaskNavigationIntent.Row(active,H('a'))==(id!=1207),$"{id} original supported Active navigation unchanged");
}
var npcSource=NewConfiguredNpcSourceCatalog.Compile(Read(cfg+"npc-readonly-source.v1.json.gz"));
foreach(var npc in new[]{binding.RequireGuide(1209).Publisher,binding.RequireGuide(1209).Verifier})foreach(string phase in new[]{"NotAccepted","Accepted","AwaitingSubmit","Completed"})
{
 var page=npcSource.Page(npc.EntityId,"",0);var menu=new NewConfiguredNpcReadResult(1,npcSource.IdentitySha256,1,3,4,1,npc.EntityId,npc.SpawnId,npc.PrototypeId,1,"synthetic-menu",30,"NPC",npc.SourceSha256,page.Kind,"",page.Title,page.Lines,page.Choices,0,page.Pages);
 var rows=new List<NewNpcQuestStatusRow>();bool service=false;for(int n=0;n<page.Pages;n++)foreach(var choice in npcSource.Page(npc.EntityId,"",n).Choices){if(choice.Kind=="Function"){service=true;continue;}var parts=choice.Key.Split(':');uint id=uint.Parse(parts[1]);rows.Add(new(id,parts[2],id==1209?phase:"UnsupportedOrUnknown","synthetic stored phase"));}if(service)rows.Add(new(0,"service","ServiceReadOnly","readonly"));Check(rows.Any(x=>x.QuestId==1209),"actual1209 sourceNPC association exists");
 var state=new NewNpcQuestStatusClientState();state.Join(true,NewNpcQuestStatusProtocol.Profile);var q=state.Begin(1,menu)!;var reply=new NewNpcQuestStatusReply(1,NewNpcQuestStatusProtocol.Profile,q.RequestId,1,true,"observed-stored-phase-only",2,1,3,4,10,H('a'),npc.EntityId,npc.SpawnId,npc.PrototypeId,1,npcSource.IdentitySha256,npc.SourceSha256,rows.ToArray());var position=new NewConfiguredWorldPosition(1,1000001,3,4,npc.X,npc.Z);
 Check(state.Accept(reply,1,2,position,menu,npcSource),"actual1209 NPC status phase admitted "+phase);Check(!state.Accept(reply,1,2,position,menu,npcSource),"1209 duplicate status rejected");
 var q2=state.Begin(1,menu)!;Check(!state.Accept(reply with{RequestId=q2.RequestId,DerivedRows=rows.Select(x=>x.QuestId==1209?x with{ExecutionEnabled=true}:x).ToArray()},1,2,position,menu,npcSource),"1209 status never task execution");
 var q3=state.Begin(1,menu)!;Check(!state.Accept(reply with{RequestId=q3.RequestId,RowSha=H('0')},1,2,position,menu,npcSource),"1209 wrong NPC sourceSHA denied");
}
foreach(var file in Directory.GetFiles(Path.Combine(root,"next-guide1209-client/overlay/client"),"*.cs",SearchOption.AllDirectories))
{
 var tree=Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree.ParseText(File.ReadAllText(file),new Microsoft.CodeAnalysis.CSharp.CSharpParseOptions(Microsoft.CodeAnalysis.CSharp.LanguageVersion.CSharp12));
 var errors=tree.GetDiagnostics().Where(x=>x.Severity==Microsoft.CodeAnalysis.DiagnosticSeverity.Error).ToArray();Check(errors.Length==0,"CSharp syntax "+Path.GetFileName(file)+string.Join(";",errors.Select(x=>x.ToString())));
}
Console.WriteLine($"CLIENT_GUIDE1209_SYNTHETIC_PASS {count}; not Main, not persisted-role admission");
