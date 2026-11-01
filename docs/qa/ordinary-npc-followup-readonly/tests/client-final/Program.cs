using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
var source=NewConfiguredNpcSourceCatalog.Load(Path.GetFullPath("qa-current/npc1204-candidate/config/new-configured-world/npc-readonly-source.v1.json.gz"));
int checks=0;
void Check(bool v,string n){if(!v)throw new Exception(n);checks++;Console.WriteLine("PASS "+n);}
NewConfiguredNpcReadResult Menu(bool verifier=false){var e=verifier?100013421u:100013154u;var p=source.Page(e,"",0);return new(1,source.IdentitySha256,1,4,72,1,e,verifier?13421u:13154u,verifier?1003u:1001u,1,"test-only-token",30,"NPC",verifier?"5b0f13baf1c6ff6fd3c7534e6d85d0a3616033a5b3e2a76fde0ed018deb5d762":"e4a721ee756ebbbe4444f0d496f7a4e59c93f8d9a99ad733511f894650228a17",p.Kind,"",p.Title,p.Lines,p.Choices,0,p.Pages);}
NewNpcQuestStatusRow[] Rows(NewConfiguredNpcReadResult m,string category){var rows=new List<NewNpcQuestStatusRow>();bool service=false;for(int i=0;i<m.Pages;i++)foreach(var c in source.Page(m.EntityId,"",i).Choices){if(c.Kind=="Function"){service=true;continue;}var parts=c.Key.Split(':');uint id=uint.Parse(parts[1]);rows.Add(new(id,parts[2],id==1204?category:"UnsupportedOrUnknown",id==1204?"已存状态："+category:"未知"));}if(service)rows.Add(new(0,"service","ServiceReadOnly","只读"));return rows.ToArray();}
var world=new NewConfiguredWorldPosition(1,1000001,4,72,0,0);
(NewNpcQuestStatusClientState,NewConfiguredNpcReadResult,NewNpcQuestStatusReply) Setup(string category="Accepted",bool verifier=false){var m=Menu(verifier);var s=new NewNpcQuestStatusClientState();s.Join(true,NewNpcQuestStatusProtocol.Profile);var p=s.Begin(7,m)!;var r=new NewNpcQuestStatusReply(1,NewNpcQuestStatusProtocol.Profile,p.RequestId,7,true,"observed-stored-phase-only",9,1,4,72,74,new string('a',64),m.EntityId,m.SourceSpawnId,m.PrototypeId,1,m.SourceSha256,m.SourceRecordSha256,Rows(m,category));return(s,m,r);}
bool Accept(NewNpcQuestStatusClientState s,NewConfiguredNpcReadResult m,NewNpcQuestStatusReply r)=>s.Accept(r,7,9,world,m,source);
foreach(var role in new[]{false,true})foreach(var phase in new[]{"Accepted","AwaitingSubmit","Completed"}){var(s,m,r)=Setup(phase,role);Check(Accept(s,m,r),$"1204 {role} {phase} admitted");var model=new NewConfiguredNpcReadModel();model.Show(m,statusReasons:string.Join("\n",r.DerivedRows.Select(x=>x.Reason)));Check(model.Body.Contains("已存状态："+phase),"actual Body model status");Check(model.Rows.Single(x=>x.Name=="NewNpcReadExecutionDisabled").Enabled==false,"execution disabled model");Check(!Accept(s,m,r),"duplicate consumed");}
void Reject(string name,Func<NewNpcQuestStatusReply,NewNpcQuestStatusReply> change,bool verifier=false){var(s,m,r)=Setup(verifier:verifier);Check(!Accept(s,m,change(r)),name);}
Reject("wrong connection",r=>r with{Connection=10});Reject("wrong map",r=>r with{Map=3});Reject("wrong epoch",r=>r with{Epoch=5});Reject("wrong world",r=>r with{WorldRevision=73});Reject("wrong request",r=>r with{RequestId=99});Reject("wrong view",r=>r with{ViewGeneration=8});Reject("wrong entity",r=>r with{Entity=r.Entity+1});Reject("wrong spawn",r=>r with{Spawn=r.Spawn+1});Reject("wrong prototype",r=>r with{Prototype=r.Prototype+1});Reject("wrong life",r=>r with{Generation=2});Reject("wrong source",r=>r with{SourceSha=new string('b',64)});Reject("wrong row",r=>r with{RowSha=new string('b',64)});Reject("execution true",r=>r with{ExecutionEnabled=true});Reject("row execution true",r=>r with{DerivedRows=r.DerivedRows.Select(x=>x.QuestId==1204?x with{ExecutionEnabled=true}:x).ToArray()});Reject("wrong role",r=>r with{DerivedRows=r.DerivedRows.Select(x=>x.QuestId==1204?x with{Role="verifier"}:x).ToArray()});Reject("undeclared quest",r=>r with{DerivedRows=r.DerivedRows.Append(new(9999,"publisher","Accepted","bad")).ToArray()});
{var(s,m,r)=Setup();s.Close();Check(!Accept(s,m,r),"closed late denied");}
{var(s,m,r)=Setup();s.Invalidate();Check(!Accept(s,m,r),"owner invalidation denied");}
{var(s,m,r)=Setup();Check(!s.Accept(r,7,9,world,null,source),"missing menu denied");Check(!Accept(s,m with{SourceRecordSha256=new string('c',64)},r),"replaced menu denied");}
{var(s,m,r)=Setup();Check(!Accept(s,m,r with{DerivedRows=r.DerivedRows.Select(x=>x.QuestId==1204?x with{QuestId=1205}:x).ToArray()}),"undeclared replacement denied");}
// Additional real source1207 bindings. Keep original46 tests unchanged above.
(NewNpcQuestStatusClientState,NewConfiguredNpcReadResult,NewNpcQuestStatusReply) Setup7(bool verifier,string phase){
 var m=Menu();
 if(verifier){var page=source.Page(100013422,"",0);m=m with{EntityId=100013422,SourceSpawnId=13422,PrototypeId=1004,SourceRecordSha256="dca16f42426c2d869d30af10d40f00f0456e2fb669eda83ba31ed2915cb09b65",Kind=page.Kind,Title=page.Title,Lines=page.Lines,Choices=page.Choices,Pages=page.Pages};}
 var state=new NewNpcQuestStatusClientState();state.Join(true,NewNpcQuestStatusProtocol.Profile);var request=state.Begin(7,m)!;
 var rows=Rows(m,"UnsupportedOrUnknown").Select(x=>x.QuestId==1207?x with{Category=phase,Reason="1207存档观察："+phase}:x).ToArray();
 var r=new NewNpcQuestStatusReply(1,NewNpcQuestStatusProtocol.Profile,request.RequestId,7,true,"observed-stored-phase-only",9,1,4,72,74,new string('a',64),m.EntityId,m.SourceSpawnId,m.PrototypeId,1,m.SourceSha256,m.SourceRecordSha256,rows);return(state,m,r);
}
foreach(bool verifier in new[]{false,true})foreach(string phase in new[]{"Accepted","AwaitingSubmit","Completed","UnsupportedOrUnknown"}){
 var(s,m,r)=Setup7(verifier,phase);Check(Accept(s,m,r),$"1207 source role {verifier} {phase}");var model=new NewConfiguredNpcReadModel();model.Show(m,statusReasons:string.Join("\n",r.DerivedRows.Select(x=>x.Reason)));Check(model.Body.Contains("1207存档观察："+phase),"1207 actual Body model");Check(!model.Rows.Single(x=>x.Name=="NewNpcReadExecutionDisabled").Enabled,"1207 no execution");Check(!Accept(s,m,r),"1207 duplicate denied");
}
void Reject7(string name,Func<NewNpcQuestStatusReply,NewNpcQuestStatusReply> change,bool verifier=false){var(s,m,r)=Setup7(verifier,"Accepted");Check(!Accept(s,m,change(r)),name);}
Reject7("1207 wrong connection",r=>r with{Connection=10});Reject7("1207 wrong map",r=>r with{Map=3});Reject7("1207 wrong epoch",r=>r with{Epoch=5});Reject7("1207 wrong revision",r=>r with{WorldRevision=73});Reject7("1207 wrong view",r=>r with{ViewGeneration=8});Reject7("1207 wrong generation",r=>r with{Generation=2});Reject7("1207 wrong source",r=>r with{SourceSha=new string('b',64)});Reject7("1207 wrong row",r=>r with{RowSha=new string('b',64)});Reject7("1207 execution true",r=>r with{ExecutionEnabled=true});Reject7("1207 row execution true",r=>r with{DerivedRows=r.DerivedRows.Select(x=>x.QuestId==1207?x with{ExecutionEnabled=true}:x).ToArray()});Reject7("1207 wrong source role",r=>r with{DerivedRows=r.DerivedRows.Select(x=>x.QuestId==1207?x with{Role="verifier"}:x).ToArray()});

{var(s,m,r)=Setup7(false,"Accepted");s.Close();Check(!Accept(s,m,r),"1207 close late denied");}
{var(s,m,r)=Setup7(false,"Accepted");s.Invalidate();Check(!Accept(s,m,r),"1207 owner invalidated denied");}
{var(s,m,r)=Setup7(false,"Accepted");Check(!Accept(s,Menu(true),r),"1207 menu replaced denied");}
// Synthetic kill status text only: production receipt/progress projection is Host-tested separately.
foreach(uint id in new uint[]{1205,1208})foreach(var pair in new[]{("Accepted","0/3"),("Accepted","1/3"),("Accepted","2/3"),("AwaitingSubmit","3/3"),("Completed","3/3")}){
 var(s,m,r)=id==1205?Setup(verifier:true):Setup7(true,"UnsupportedOrUnknown");
 var changed=r with{DerivedRows=r.DerivedRows.Select(x=>x.QuestId==id?x with{Category=pair.Item1,Reason=$"已确认击杀进度 {pair.Item2}；仅存档观察"}:x).ToArray()};
 Check(changed.DerivedRows.Count(x=>x.QuestId==id)==2,"actual kill publisher/verifier source bindings");Check(Accept(s,m,changed),$"kill{id} {pair.Item1} {pair.Item2} admitted");var model=new NewConfiguredNpcReadModel();model.Show(m,statusReasons:string.Join("\n",changed.DerivedRows.Select(x=>x.Reason)));Check(model.Body.Contains($"已确认击杀进度 {pair.Item2}；仅存档观察"),"kill progress reason preserved in actual Body model");Check(!model.Rows.Single(x=>x.Name=="NewNpcReadExecutionDisabled").Enabled,"kill no execution");
}
Reject("1205 row execution denied",r=>r with{DerivedRows=r.DerivedRows.Select(x=>x.QuestId==1205?x with{Category="Accepted",ExecutionEnabled=true}:x).ToArray()},true);
Reject7("1208 row execution denied",r=>r with{DerivedRows=r.DerivedRows.Select(x=>x.QuestId==1208?x with{Category="Accepted",ExecutionEnabled=true}:x).ToArray()},true);

Reject("unassociated1208 replacement denied",r=>r with{DerivedRows=r.DerivedRows.Select(x=>x.QuestId==1205?x with{QuestId=1208,Category="Accepted"}:x).ToArray()},true);
// Guide1206 statuses are synthetic; no Visit or player/world eligibility is invented here.
(NewNpcQuestStatusClientState,NewConfiguredNpcReadResult,NewNpcQuestStatusReply) Setup6(bool verifier,string phase){
 var m=Menu(true);
 if(verifier){var page=source.Page(100013548,"",0);m=m with{EntityId=100013548,SourceSpawnId=13548,PrototypeId=1067,SourceRecordSha256="67b43b9122fb5dc96479ac8d2cf5a0bc1ae2c7ff412d29c4f8134e122554dc94",Kind=page.Kind,Title=page.Title,Lines=page.Lines,Choices=page.Choices,Pages=page.Pages};}
 var state=new NewNpcQuestStatusClientState();state.Join(true,NewNpcQuestStatusProtocol.Profile);var request=state.Begin(7,m)!;var rows=Rows(m,"UnsupportedOrUnknown").Select(x=>x.QuestId==1206?x with{Category=phase,Reason="1206存档观察："+phase}:x).ToArray();
 return(state,m,new(1,NewNpcQuestStatusProtocol.Profile,request.RequestId,7,true,"observed-stored-phase-only",9,1,4,72,74,new string('a',64),m.EntityId,m.SourceSpawnId,m.PrototypeId,1,m.SourceSha256,m.SourceRecordSha256,rows));
}
foreach(bool verifier in new[]{false,true})foreach(string phase in new[]{"Accepted","AwaitingSubmit","Completed","UnsupportedOrUnknown"}){
 var(s,m,r)=Setup6(verifier,phase);Check(Accept(s,m,r),"1206 actualsource role "+verifier+phase);var model=new NewConfiguredNpcReadModel();model.Show(m,statusReasons:string.Join("\n",r.DerivedRows.Select(x=>x.Reason)));Check(model.Body.Contains("1206存档观察："+phase),"1206 actualBody model exactReason");Check(!model.Rows.Single(x=>x.Name=="NewNpcReadExecutionDisabled").Enabled,"1206 execution disabled");Check(!Accept(s,m,r),"1206 duplicate rejected");
}
void Reject6(string name,Func<NewNpcQuestStatusReply,NewNpcQuestStatusReply> change,bool verifier=false){var(s,m,r)=Setup6(verifier,"Accepted");Check(!Accept(s,m,change(r)),name);}
Reject6("1206 wrong connection",r=>r with{Connection=10});Reject6("1206 wrong map",r=>r with{Map=3});Reject6("1206 wrong epoch",r=>r with{Epoch=5});Reject6("1206 wrong revision",r=>r with{WorldRevision=73});Reject6("1206 wrong view",r=>r with{ViewGeneration=8});Reject6("1206 wrong life",r=>r with{Generation=2});Reject6("1206 wrong source",r=>r with{SourceSha=new string('c',64)});Reject6("1206 wrong row",r=>r with{RowSha=new string('c',64)});Reject6("1206 row execution",r=>r with{DerivedRows=r.DerivedRows.Select(x=>x.QuestId==1206?x with{ExecutionEnabled=true}:x).ToArray()});Reject6("1206 reply execution",r=>r with{ExecutionEnabled=true});Reject6("1206 wrongrole",r=>r with{DerivedRows=r.DerivedRows.Select(x=>x.QuestId==1206?x with{Role="verifier"}:x).ToArray()});Reject6("1209 Known still rejected",r=>r with{DerivedRows=r.DerivedRows.Select(x=>x.QuestId==1209?x with{Category="Completed"}:x).ToArray()},true);
{var(s,m,r)=Setup6(true,"Completed");s.Close();Check(!Accept(s,m,r),"1206 closed late denied");}
{var(s,m,r)=Setup6(true,"Completed");s.Invalidate();Check(!Accept(s,m,r),"1206 owner invalidated denied");}
Console.WriteLine($"FINALPASS {checks}");
