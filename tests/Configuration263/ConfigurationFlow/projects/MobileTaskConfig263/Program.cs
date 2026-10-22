using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
void VerifySymbols(string dll,string pdb)
{
 using var pe=new System.Reflection.PortableExecutable.PEReader(File.OpenRead(dll));
 var entry=pe.ReadDebugDirectory().Single(x=>x.Type==System.Reflection.PortableExecutable.DebugDirectoryEntryType.CodeView);
 var codeView=pe.ReadCodeViewDebugDirectoryData(entry);
 using var provider=System.Reflection.Metadata.MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(pdb));
 var id=new System.Reflection.Metadata.BlobContentId(provider.GetMetadataReader().DebugMetadataHeader!.Id);
 if(codeView.Guid!=id.Guid||entry.Stamp!=id.Stamp)throw new InvalidDataException("DLL_PDB_IDENTITY_MISMATCH "+Path.GetFileName(dll));
 Console.WriteLine("PDB_MATCH "+Path.GetFileName(dll)+" "+id.Guid+" "+id.Stamp+" "+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(pdb))).ToLowerInvariant());
}

if(args.Length is not(4 or 5))throw new ArgumentException("source maps fresh-output reward23-or29");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);int reward=int.Parse(args[3]);bool merchant=args.Length==5&&args[4]=="merchant";
if(reward is not(23 or 29)||Directory.Exists(output))throw new IOException("fresh independent config proof required");
Directory.CreateDirectory(output);int checks=0;uint aId=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
foreach(var assembly in new[]{typeof(MobileBootstrapClient).Assembly,typeof(MobileTaskFlowContract).Assembly,typeof(BusinessServer).Assembly}){
 string file=assembly.Location;VerifySymbols(file,Path.ChangeExtension(file,".pdb"));
 Console.WriteLine("CURRENT_RUNTIME_ASSEMBLY "+assembly.GetName().Name+" "+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(file))).ToLowerInvariant()+" "+file);
}
string resources=Path.Combine(output,"configured-resources");
void CopyTree(string source,string target){Directory.CreateDirectory(target);foreach(string file in Directory.GetFiles(source))File.Copy(file,Path.Combine(target,Path.GetFileName(file)));foreach(string directory in Directory.GetDirectories(source))CopyTree(directory,Path.Combine(target,Path.GetFileName(directory)));}
CopyTree(Path.Combine(root,"server-business/Online/StarterStory/Resources"),resources);
if(merchant){string bindingPath=Path.Combine(resources,"task-runtime-bindings.json");var bindings=JsonNode.Parse(File.ReadAllText(bindingPath))!.AsObject();bindings["npcRoles"]!.AsArray().Single(x=>x!["key"]!.GetValue<string>()=="weapons")!["enabledForMobile"]=true;File.WriteAllText(bindingPath,bindings.ToJsonString());}
var original=StarterStoryMobileV2Catalog.Load(resources,2);
var row=original.Story.SourceAdmission!.Tables["main"].Single(x=>x.Id==261).Cells.ToArray();
row[0]="TEST ONLY NEW config250";row[1]="250";row[5]="";row[6]="";row[7]="";row[8]="90001";if(merchant)row[4]="武器店老板";
var prize=original.Story.SourceAdmission.Tables["prize"].Single(x=>x.Id==243).Cells.ToArray();prize[0]="90001";prize[2]=reward.ToString();
File.WriteAllText(Path.Combine(resources,"task-content-overrides.json"),JsonSerializer.Serialize(new{schemaVersion=1,classification="NEW-reconstruction-content-not-original-GS",tables=new{main=new[]{row},prize=new[]{prize}}}));
var catalog=StarterStoryMobileV2Catalog.Load(resources,2);
Check(catalog.Story.SourceAdmission!.Admissions.Count==1272&&catalog.Capability(250)==""&&catalog.Capability(261)=="","full source plus configuration-only supported content");
Check(catalog.Story.Definitions[250].SourceOrigin=="NEW-reconstruction-content-not-original-GS"&&catalog.Story.Definitions[262].SourceOrigin=="original-gs-pinned","NEW task250 not substituted for original262");
Check(catalog.Capability(262)==""&&catalog.Capability(263)!="","current original262 executable and263 Equip remains denied");
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
MobileBootstrapClient Client()=>new(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:false,taskFlowVersion:MobileTaskFlowContract.Version);
using var a=Client();var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:Path.Combine(root,"server-business/ModernLua/data/mobile-growth/growth"),OrdinaryGrowthExperienceRoot:Path.Combine(root,"server-business/ModernLua/data/mobile-growth/experience"),StarterStoryRoot:resources,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableMultiCornerPath:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:false,TaskFlowVersion:MobileTaskFlowContract.Version,TaskExperienceRulesVersion:2));
var host=new BusinessServer(options,clock);
host.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);
object Field(string name)=>typeof(BusinessServer).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(host)!;
object Gate()=>Field("_gate");
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual(uint id)
{lock(Gate()){var o=owners[id];if(!o.Registry.IsLive(o.Handle))throw new Exception("actual handle retired");return(o.Registry.CaptureMetric(o.Handle).State,o.Registry.InspectMetricQueue(o.Handle),o.Registry.IsMetricSpatialTransferReady(o.Handle));}}
bool Idle(uint id){var x=Actual(id);return !x.State.Moving&&x.Queue.PendingCount==0&&x.Queue.RouteToken is null&&x.Ready;}
void Until(Func<bool> done,string label,bool frozen=false,int seconds=25)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  if(!frozen){clock.Advance(56);}host.PollMobileBootstrapOnce();a.Pump();
  if(!frozen){a.AdvanceRepeated(.056);}
  if(a.Phase==MobileBootstrapPhase.Failed||(aId!=0&&a.Phase==MobileBootstrapPhase.Disconnected)||Environment.TickCount64>until)
   throw new Exception(label+":A="+a.Phase+":"+a.Failure+":"+a.CombatPractice.Error+":host="+host.MobileAdmissionDiagnostics);
  if(done())return;Thread.Sleep(1);
 }
}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request,bool frozen=false)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op,frozen);return value!;}
void Enter(MobileBootstrapClient c)
{Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"actual45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"82/56");c.RepeatedPath!.SetNavigation(NavigationMesh.Load(c.EnteredMap!.InstanceGuid.MapId==8?west:east));Until(()=>c.RepeatedPath.CanClick&&c.MovementWritesCompleted,"actual57 ready");}
void Walk(MobileBootstrapClient c,uint id,float x,float z,bool portal=false)
{
 var path=c.RepeatedPath!;uint map=c.EnteredMap!.InstanceGuid.MapId;string file=map==8?west:east;
 var nav=NavigationMesh.Load(file);var metricNav=MetricNavigation.Load(file,MobileMapDefinition.Resolve(map,true));var before=Actual(id);
 var route=nav.FindPath(new(path.Motion.Position.X,0,path.Motion.Position.Z),new(x,0,z))??throw new Exception("navigation path absent");
 Check(Idle(id)&&metricNav.TryAcceptPath(before.State.Position,new(x,z),route.Select(p=>new MetricPoint(p.X,p.Z)).ToArray(),out _,out _),"whole47 validated from actual origin");
 ulong walkToken=checked(before.Queue.LastToken+1);var old=owners[id];bool portalReady=false;
 if(portal)host.BeforeBoundedPortalCommitForTest=()=>portalReady=old.Registry.IsMetricSpatialTransferReady(old.Handle)&&old.Registry.InspectMetricQueue(old.Handle).PendingCount==0;
 Check(c.RequestRepeatedPath(new(x,0,z)),"actual original47 whole route");
 if(portal){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"portal43/44",seconds:60);host.BeforeBoundedPortalCommitForTest=null;Check(portalReady,"actual portal idle/FIFO gate");return;}
 Until(()=>c.MovementWritesCompleted&&Actual(id).Queue.LastToken>=walkToken,"47 queued",seconds:60);
 Until(()=>!path.Motion.Moving&&c.MovementWritesCompleted&&Actual(id).Queue.LastToken>walkToken&&Idle(id),"original49 actual stop token/idle/empty FIFO",seconds:60);
 Console.WriteLine($"ROUTE actor={id} map={map} points={route.Count} actual={Actual(id).State.Position} local={path.Motion.Position} remaining={MetricPoint.Distance(Actual(id).State.Position,new(x,z)):R}");
}
void Story(MobileBootstrapClient c,Func<bool> request)
{Check(request(),"actual261 request");Until(()=>c.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"261 result");Check(c.Starter261.Reply is{Accepted:true,Saved:true},"261 saved");}

string user="config"+Guid.NewGuid().ToString("N")[..10],password=Guid.NewGuid().ToString("N");
try {
 host.StartAsync().GetAwaiter().GetResult();Check(a.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual current TCP");
 var auth=Call<AuthResult>(a,Op.AuthRegister,new AuthRequest{Username=user,Password=password});
 Check(auth.Success&&auth.TaskFlowCatalogIdentity==catalog.Identity&&auth.TaskFlowNpcRoles is{} contacts&&contacts.Count==(merchant?2:1)&&contacts[0].Key=="yesou","actual authenticated configured contact catalog");
 var created=Call<AdventureCreateResult>(a,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="配置二五零",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"fresh current task world role");aId=created.CharacterId;
 Check(Call<ActionResult>(a,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=aId}).Success,"actual select");Enter(a);
 Walk(a,aId,74.4160003662f,79.4822998047f);
 var yesou=a.OrdinaryScope!.Registry.FindController(ObjGuid.Create(24849,10))!;
 Check(a.TrySelectTaskFlowNpc(yesou),"configured contact binds actual selected controller");
 Story(a,a.TryRequestStarter261State);Story(a,a.TryOpenStarter261);
 Check(a.Starter261.Reply!.State!.Tasks.Count==4&&a.Starter261.Reply.Menu!.Tasks.Any(x=>x.TaskId==250&&x.Name==row[0]),"real state and menu contain configuration-only task250");
 Story(a,()=>a.TryChooseTaskFlow(261,false));Story(a,()=>a.TryChooseTaskFlow(261,true));
 Check(host.Store.State.AdventurePlayers[aId].Experience==10,"original261 remains original reward10");
 Story(a,()=>a.TryChooseTaskFlow(250,false));
 if(merchant){
   var oldSession=a.Starter261.Reply!.Menu!;
   Walk(a,aId,54.6072998047f,47.7476997375f);
   var target=a.OrdinaryScope!.Registry.FindController(ObjGuid.Create(24834,10))!;
   Check(a.IsTaskFlowNpc(target)&&a.TrySelectTaskFlowNpc(target),"NEW merchant actual selected NPC binding");
   Story(a,a.TryRequestStarter261State);Story(a,a.TryOpenStarter261);
   Check(a.Starter261.Reply!.Menu is{NpcKey:"weapons",SourceSpawnId:24834,SourceEntryId:1438},"actual merchant role menu no task-ID branch");
   // Drain already-issued movement persistence before isolating the denied command.
   for(int i=0;i<40;i++){host.PollMobileBootstrapOnce();a.Pump();Thread.Sleep(1);}
   var beforeWrong=JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId]);
   var wrong=new MobileTaskFlowRequest{TaskFlowVersion=MobileTaskFlowContract.Version,CatalogIdentity=catalog.Identity,NpcKey="weapons",TaskId=250,Session=oldSession.Session,ExpectedRevision=oldSession.Revision};
   var sending=typeof(MobileBootstrapClient).GetField("_starter261Sending",BindingFlags.NonPublic|BindingFlags.Instance)!;
   Jianxia2.Shared.StarterStoryReply rejected;
   sending.SetValue(a,true);try{rejected=Call<Jianxia2.Shared.StarterStoryReply>(a,StarterStoryOp.Finish,wrong,true);}finally{sending.SetValue(a,false);}
   Console.WriteLine("WRONG_CONTACT_DIAGNOSTIC accepted="+rejected.Accepted+" code="+rejected.Code+" memoryUnchanged="+(beforeWrong==JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId])));
   var wrongBefore=JsonNode.Parse(beforeWrong)!.AsObject();var wrongAfter=JsonNode.Parse(JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId]))!.AsObject();foreach(var key in wrongBefore.Select(x=>x.Key))if(wrongBefore[key]?.ToJsonString()!=wrongAfter[key]?.ToJsonString())Console.WriteLine("WRONG_CONTACT_DIFF "+key+" before="+wrongBefore[key]?.ToJsonString()+" after="+wrongAfter[key]?.ToJsonString());
   Check(!rejected.Accepted&&rejected.Code=="starter_session_stale"&&beforeWrong==JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId]),"wrong previous NPC session rejected without mutation");
   Story(a,a.TryRequestStarter261State);Story(a,a.TryOpenStarter261);
 }
 for(int i=0;i<40;i++){host.PollMobileBootstrapOnce();a.Pump();Thread.Sleep(1);}
 byte[] disk=File.ReadAllBytes(Path.Combine(save,"business-world.json"));string memory=JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId]);bool injected=false;
 host.Store.BeforeReplace=()=>{if(typeof(BusinessServer).GetField("_mobileGrowthLease",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(host)is not null){injected=true;throw new IOException("TEST_ONLY_configured_reward_storage_failure");}};
 try{Check(a.TryChooseTaskFlow(250,true),"configured reward actual request with storage fault");Until(()=>a.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"fault reply",frozen:true);}finally{host.Store.BeforeReplace=null;}
 Check(injected&&a.Starter261.Reply is{Accepted:false}&&disk.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json")))&&memory==JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId]),"storage failure rolls back whole EXP flags history and disk");
 Story(a,()=>a.TryChooseTaskFlow(250,true));
 var player=host.Store.State.AdventurePlayers[aId];
 Check(player.Experience==10+reward&&player.MobileTaskFlow!.Receipts.Last().ExperienceAward==reward,"configuration-only reward reaches real committed state");
 Until(()=>a.HeroAttributes?.ReadRaw(22)==(ulong)(10+reward),"real attribute85 configured award");
 Check(!a.TryChooseTaskFlow(250,true)&&player.Experience==10+reward,"completed task has no duplicate award");
 for(int i=0;i<40;i++){host.PollMobileBootstrapOnce();a.Pump();Thread.Sleep(1);}
 var duplicateMenu=a.Starter261.Reply!.Menu!;string beforeDuplicate=JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId]);
 var duplicateSending=typeof(MobileBootstrapClient).GetField("_starter261Sending",BindingFlags.NonPublic|BindingFlags.Instance)!;
 Jianxia2.Shared.StarterStoryReply duplicateReply;
 duplicateSending.SetValue(a,true);try{duplicateReply=Call<Jianxia2.Shared.StarterStoryReply>(a,StarterStoryOp.Finish,new MobileTaskFlowRequest{TaskFlowVersion=MobileTaskFlowContract.Version,CatalogIdentity=catalog.Identity,NpcKey=duplicateMenu.NpcKey,TaskId=250,Session=duplicateMenu.Session,ExpectedRevision=duplicateMenu.Revision},true);}finally{duplicateSending.SetValue(a,false);}
 Console.WriteLine("DUPLICATE_FINISH_DIAGNOSTIC accepted="+duplicateReply.Accepted+" code="+duplicateReply.Code);
 Check(!duplicateReply.Accepted&&duplicateReply.Code=="starter_task_completed"&&beforeDuplicate==JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId]),"actual repeated finish packet cannot double award");

 Check(a.TaskFlowDomain==catalog.ExperienceDomain&&a.TaskFlowDomain==new MobileTaskFlowExperienceDomain(1,20+reward),"configuration-derived exact experience domain");
}finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
var coldClock=new TestClock();coldClock.SetUtc(clock.GetUtcNow());
var cold=new BusinessServer(options,coldClock);
try{
 var player=cold.Store.State.AdventurePlayers[aId];
 Check(player.Experience==10+reward&&player.MobileTaskFlow!.Receipts.Count==4&&MobileTaskFlowPolicy.Complete(player,250),"current cold reopen replays configured rewards and flags");
 cold.StartAsync().GetAwaiter().GetResult();using var reconnect=Client();Check(reconnect.ConnectAsync("127.0.0.1",cold.Port).GetAwaiter().GetResult(),"current client real cold TCP");
 void ColdUntil(Func<bool> done){long end=Environment.TickCount64+25000;while(!done()){coldClock.Advance(56);cold.PollMobileBootstrapOnce();reconnect.Pump();if(reconnect.Phase==MobileBootstrapPhase.Failed||Environment.TickCount64>end)throw new Exception("cold "+reconnect.Failure);Thread.Sleep(1);}}
 T ColdCall<T>(ushort op,Versioned request)where T:Versioned{string id=reconnect.SendControl(op,request);T? value=null;ColdUntil(()=>{while(reconnect.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;});return value!;}
 Check(ColdCall<AuthResult>(Op.AuthLogin,new AuthRequest{Username=user,Password=password}).Success,"cold authentication current config identity");
 Check(ColdCall<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=aId}).Success,"cold select");
 ColdUntil(()=>reconnect.Phase==MobileBootstrapPhase.Loading);Check(reconnect.CompleteMapLoad(reconnect.ScopeEpoch),"cold map load");ColdUntil(()=>reconnect.Phase==MobileBootstrapPhase.InMap&&reconnect.HeroAttributes is not null);
 Check(reconnect.HeroAttributes!.ReadRaw(22)==(ulong)(10+reward),"current client cold projection exact balance");
 File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{passed=true,checks,reward,merchant,catalog=catalog.Identity,sourceAdmission=catalog.Story.SourceAdmission!.Identity,original262Enabled=true}));Console.WriteLine("FINALPASS "+checks);
}finally{cold.DisposeAsync().AsTask().GetAwaiter().GetResult();}
