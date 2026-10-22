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

if(args.Length is not(3 or 4))throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);int reward=10;const bool merchant=true;bool extra=args.Length==4&&args[3] is "extra-config-item" or "extra-config-growth";bool growth=args.Length==4&&args[3]=="extra-config-growth";long growthCost=0;
if(Directory.Exists(output))throw new IOException("fresh independent original262 proof required");
Directory.CreateDirectory(output);int checks=0;uint aId=0;StarterStoryMenu? priorSession=null;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
foreach(var assembly in new[]{typeof(MobileBootstrapClient).Assembly,typeof(MobileTaskFlowContract).Assembly,typeof(BusinessServer).Assembly}){
 string file=assembly.Location;VerifySymbols(file,Path.ChangeExtension(file,".pdb"));
 Console.WriteLine("CURRENT_RUNTIME_ASSEMBLY "+assembly.GetName().Name+" "+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(file))).ToLowerInvariant()+" "+file);
}
string resources=Path.Combine(output,"configured-resources");
void CopyTree(string source,string target){Directory.CreateDirectory(target);foreach(string file in Directory.GetFiles(source))File.Copy(file,Path.Combine(target,Path.GetFileName(file)));foreach(string directory in Directory.GetDirectories(source))CopyTree(directory,Path.Combine(target,Path.GetFileName(directory)));}
CopyTree(Path.Combine(root,"server-business/Online/StarterStory/Resources"),resources);
string bindingPath=Path.Combine(resources,"task-runtime-bindings.json");var bindings=JsonNode.Parse(File.ReadAllText(bindingPath))!.AsObject();var merchantBinding=bindings["npcRoles"]!.AsArray().Single(x=>x!["key"]!.GetValue<string>()=="weapons")!;if(!merchantBinding["enabledForMobile"]!.GetValue<bool>()){merchantBinding["enabledForMobile"]=true;File.WriteAllText(bindingPath,bindings.ToJsonString());}
Check(File.ReadAllBytes(bindingPath).AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(root,"server-business/Online/StarterStory/Resources/task-runtime-bindings.json"))),"shipping role bindings remain byte-exact in fresh test configuration");
if(extra)
{
 string itemRoot=Path.Combine(resources,"source-item-grants");CopyTree(Path.Combine(root,"server-business/Online/SourceItems/Resources"),itemRoot);
 string policyPath=Path.Combine(itemRoot,"source-item-capabilities.json");var policy=JsonNode.Parse(File.ReadAllText(policyPath))!.AsObject();var extraGrant=policy["grants"]![0]!.DeepClone();extraGrant["key"]!["particular"]=10001;extraGrant["physicalLine"]=974;extraGrant["rowSha256"]="eb32240f671276ab79fa118e6fb7a8f9bf3267c733ac1404fc0a90842192103e";policy["grants"]!.AsArray().Add(extraGrant);File.WriteAllText(policyPath,policy.ToJsonString());File.WriteAllText(Path.Combine(itemRoot,"source-item-capabilities.sha256"),Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(policyPath))).ToLowerInvariant());
 var preliminary=StarterStoryMobileV2Catalog.Load(resources,2);var main=preliminary.Story.SourceAdmission!.Tables["main"].Single(x=>x.Id==262).Cells.ToArray();main[0]="TEST ONLY NEW extra source item";main[1]="250";main[3]="武器店老板";main[5]="";main[6]="";main[7]="";main[8]="90001&90002";
 var exp=preliminary.Story.SourceAdmission.Tables["prize"].Single(x=>x.Id==243).Cells.ToArray();exp[0]="90001";exp[2]="23";
 var item=preliminary.Story.SourceAdmission.Tables["prize"].Single(x=>x.Id==244).Cells.ToArray();item[0]="90002";item[2]="0,0,10001,1,1,-1,-1,-1,-1,-1,-1";item[3]="飞鱼手";
 File.WriteAllText(Path.Combine(resources,"task-content-overrides.json"),JsonSerializer.Serialize(new{schemaVersion=1,classification="NEW-reconstruction-content-not-original-GS",tables=new{main=new[]{main},prize=new[]{exp,item}}}));
}
var catalog=StarterStoryMobileV2Catalog.Load(resources,2);
Check(catalog.Story.SourceAdmission!.Admissions.Count==1272&&catalog.Capability(262)==""&&catalog.Capability(261)=="","full source original261 and262 executable with explicit NEW bridges");
Check(catalog.Story.Definitions[262].SourceOrigin=="original-gs-pinned"&&catalog.Story.Definitions[262].Name=="拜见武器店老板","original262 row not NEW task fixture");
Check(catalog.Capability(263)!="","original263 Equip remains explicitly denied");
File.WriteAllText(Path.Combine(output,"full-source-admission.json"),JsonSerializer.Serialize(new{catalog.Identity,catalog.SourceIdentity,originalBinaryExecuted=false,rawCounts=catalog.Story.SourceAdmission!.Tables.ToDictionary(p=>p.Key,p=>p.Value.Count),typed=catalog.Story.Definitions.Keys.Order().ToArray(),executable=catalog.Story.Definitions.Keys.Where(id=>catalog.Capability(id)=="").Order().ToArray(),rows=catalog.Story.SourceAdmission.Admissions.Select(x=>new{x.Id,x.Origin,typed=x.Definition is not null,x.Diagnostics,runtimeCode=catalog.Capability(x.Id)}).ToArray()},new JsonSerializerOptions{WriteIndented=true}));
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
 Check(a.Starter261.Reply!.State!.Tasks.Count==(extra?4:3)&&a.Starter261.Reply.Menu!.Tasks.Any(x=>x.TaskId==262&&x.Name=="拜见武器店老板"),"real state and menu contain original task262");
 Story(a,()=>a.TryChooseTaskFlow(261,false));Story(a,()=>a.TryChooseTaskFlow(261,true));
 Check(host.Store.State.AdventurePlayers[aId].Experience==10,"original261 remains original reward10");
 long variableBefore=host.Store.State.AdventurePlayers[aId].Tasks[3359];
 Story(a,()=>a.TryChooseTaskFlow(262,false));
 Check(host.Store.State.AdventurePlayers[aId].Tasks[3359]==variableBefore+1,"original accept Tv3359 increments instead of sets");
 if(merchant){
   var oldSession=a.Starter261.Reply!.Menu!;
   Walk(a,aId,54.6072998047f,47.7476997375f);
   var target=a.OrdinaryScope!.Registry.FindController(ObjGuid.Create(24834,10))!;
   File.WriteAllBytes(Path.Combine(output,"merchant82.bin"),MobileWorldCodec.EncodeCreateObject(target.Snapshot(),a.EnteredMap!.HeroGuid).Payload);
   File.WriteAllText(Path.Combine(output,"merchant-snapshot.json"),JsonSerializer.Serialize(new{origin="actual-current-TCP-admitted-snapshot-reencoded82",hero=a.EnteredMap.HeroGuid.Raw,instance=a.EnteredMap.InstanceGuid.Raw}));
   Check(a.IsTaskFlowNpc(target)&&a.TrySelectTaskFlowNpc(target),"NEW merchant actual selected NPC binding");
   Story(a,a.TryRequestStarter261State);Story(a,a.TryOpenStarter261);
   Check(a.Starter261.Reply!.Menu is{NpcKey:"weapons",SourceSpawnId:24834,SourceEntryId:1438},"actual merchant role menu no task-ID branch");
   // Drain already-issued movement persistence before isolating the denied command.
   for(int i=0;i<40;i++){host.PollMobileBootstrapOnce();a.Pump();Thread.Sleep(1);}
   var beforeWrong=JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId]);
   var wrong=new MobileTaskFlowRequest{TaskFlowVersion=MobileTaskFlowContract.Version,CatalogIdentity=catalog.Identity,NpcKey="weapons",TaskId=262,Session=oldSession.Session,ExpectedRevision=oldSession.Revision};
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
 try{Check(a.TryChooseTaskFlow(262,true),"configured reward actual request with storage fault");Until(()=>a.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"fault reply",frozen:true);}finally{host.Store.BeforeReplace=null;}
 Check(injected&&a.Starter261.Reply is{Accepted:false}&&disk.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json")))&&memory==JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId]),"storage failure rolls back whole EXP flags history and disk");
 Story(a,()=>a.TryChooseTaskFlow(262,true));
 var player=host.Store.State.AdventurePlayers[aId];
 Check(player.Experience==20&&player.MobileTaskFlow!.Receipts.Last().ExperienceAward==10,"original finish EXP10 committed after261 EXP10");
 var item=player.Inventory.Items.Single().Value;
 Check(item.InstanceId==10&&item.Genre==0&&item.Detail==0&&item.Particular==10015&&item.Name=="侠少护腕"&&item.Quantity==1&&item.Weight==35&&item.EquipmentSlot==0&&player.Inventory.Equipment.Count==0&&player.Inventory.BagSlots[0]==10&&player.Inventory.NextInstanceId==11,"real grant-only inventory owns exact original tuple instance10 no autoequip");
 Check(player.MobileTaskFlow!.Receipts.Last().ItemGrants.Single().InstanceId==10,"task finish receipt owns same item atomically");
 Check(a.Starter261.Reply!.State is{Items.Count:1,TaskItemReceipts.Count:1,FreeCells:63,CurrentWeight:35}&&a.Starter261.Reply.State.Items[0].Name=="侠少护腕","actual client validated real inventory and receipt");
 Check(!a.TryChooseTaskFlow(263,false),"client cannot accept unsupported original263 equip task");
 Until(()=>a.HeroAttributes?.ReadRaw(22)==(ulong)(10+reward),"real attribute85 configured award");
 Check(!a.TryChooseTaskFlow(262,true)&&player.Experience==10+reward,"completed task has no duplicate award");
 for(int i=0;i<40;i++){host.PollMobileBootstrapOnce();a.Pump();Thread.Sleep(1);}
 var duplicateMenu=a.Starter261.Reply!.Menu!;string beforeDuplicate=JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId]);
 var duplicateSending=typeof(MobileBootstrapClient).GetField("_starter261Sending",BindingFlags.NonPublic|BindingFlags.Instance)!;
 Jianxia2.Shared.StarterStoryReply duplicateReply;
 duplicateSending.SetValue(a,true);try{duplicateReply=Call<Jianxia2.Shared.StarterStoryReply>(a,StarterStoryOp.Finish,new MobileTaskFlowRequest{TaskFlowVersion=MobileTaskFlowContract.Version,CatalogIdentity=catalog.Identity,NpcKey=duplicateMenu.NpcKey,TaskId=262,Session=duplicateMenu.Session,ExpectedRevision=duplicateMenu.Revision},true);}finally{duplicateSending.SetValue(a,false);}
 Console.WriteLine("DUPLICATE_FINISH_DIAGNOSTIC accepted="+duplicateReply.Accepted+" code="+duplicateReply.Code);
 Check(!duplicateReply.Accepted&&duplicateReply.Code=="starter_task_completed"&&beforeDuplicate==JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId]),"actual repeated finish packet cannot double award");

 if(extra)
 {
   Story(a,()=>a.TryChooseTaskFlow(250,false));Story(a,()=>a.TryChooseTaskFlow(250,true));reward+=23;
   player=host.Store.State.AdventurePlayers[aId];var configuredItem=player.Inventory.Items[11];
   Check(player.Experience==43&&configuredItem.Particular==10001&&configuredItem.Name=="飞鱼手"&&configuredItem.Weight==35&&configuredItem.EquipmentSlot==0&&player.Inventory.NextInstanceId==12,"configuration-only new task and new source item commit through common allocator no C# row branch");
   Check(a.Starter261.Reply!.State is{Items.Count:2,TaskItemReceipts.Count:2,CurrentWeight:70,FreeCells:62},"actual client authenticates two config-derived item definitions");
 }
 if(growth){growthCost=a.NextLevelExperienceCost??throw new Exception("current growth cost absent");string inventoryBefore=JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId].Inventory);Check(a.TryRequestManualLevelUp(),"real manual growth after inventory grants admitted");Until(()=>a.Presentation.CurrentLevel==2,"manual level2 current attribute");var grown=host.Store.State.AdventurePlayers[aId];Check(a.Presentation.CurrentLevel==2&&grown.Experience==10+reward-growthCost&&inventoryBefore==JsonSerializer.Serialize(grown.Inventory),"joint task reward and manual-growth history preserves actual inventory");}
 priorSession=a.Starter261.Reply!.Menu;
 Check(a.TaskFlowDomain==catalog.ExperienceDomain,"configuration-derived exact experience domain");
}finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
var coldClock=new TestClock();coldClock.SetUtc(clock.GetUtcNow());
var cold=new BusinessServer(options,coldClock);
try{
 var player=cold.Store.State.AdventurePlayers[aId];
 Check(player.Experience==10+reward-growthCost&&player.MobileTaskFlow!.Receipts.Count==(extra?6:4)&&MobileTaskFlowPolicy.Complete(player,262),"current cold reopen replays original reward inventory flags");
 Check(player.Inventory.Items.Count==(extra?2:1)&&player.Inventory.Items[10].Particular==10015&&player.Inventory.NextInstanceId==(extra?12:11)&&player.Inventory.Equipment.Count==0,"cold inventory ownership and allocator unchanged");
 cold.StartAsync().GetAwaiter().GetResult();using var reconnect=Client();Check(reconnect.ConnectAsync("127.0.0.1",cold.Port).GetAwaiter().GetResult(),"current client real cold TCP");
 bool coldFrozen=false;
 void ColdUntil(Func<bool> done){long end=Environment.TickCount64+26200;while(!done()){if(!coldFrozen)coldClock.Advance(56);cold.PollMobileBootstrapOnce();reconnect.Pump();if(reconnect.Phase==MobileBootstrapPhase.Failed||Environment.TickCount64>end)throw new Exception("cold "+reconnect.Failure);Thread.Sleep(1);}}
 T ColdCall<T>(ushort op,Versioned request)where T:Versioned{string id=reconnect.SendControl(op,request);T? value=null;ColdUntil(()=>{while(reconnect.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;});return value!;}
 Check(ColdCall<AuthResult>(Op.AuthLogin,new AuthRequest{Username=user,Password=password}).Success,"cold authentication current config identity");
 Check(ColdCall<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=aId}).Success,"cold select");
 ColdUntil(()=>reconnect.Phase==MobileBootstrapPhase.Loading);Check(reconnect.CompleteMapLoad(reconnect.ScopeEpoch),"cold map load");ColdUntil(()=>reconnect.Phase==MobileBootstrapPhase.InMap&&reconnect.HeroAttributes is not null);
 Check(reconnect.HeroAttributes!.ReadRaw(22)==(ulong)(10+reward-growthCost),"current client cold projection exact balance");
 reconnect.RepeatedPath!.SetNavigation(NavigationMesh.Load(east));ColdUntil(()=>reconnect.RepeatedPath.CanClick&&reconnect.MovementWritesCompleted);
 ColdUntil(()=>reconnect.OrdinaryScope?.Registry.FindController(ObjGuid.Create(24834,10)) is not null);
 var coldMerchant=reconnect.OrdinaryScope!.Registry.FindController(ObjGuid.Create(24834,10))!;
 Check(reconnect.TrySelectTaskFlowNpc(coldMerchant),"cold actual merchant selected");
 Check(reconnect.TryRequestStarter261State(),"cold task state request");ColdUntil(()=>reconnect.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error);
 Check(reconnect.Starter261.Reply is{Accepted:true,State:not null}&&reconnect.Starter261.Reply.State.Items.Count==(extra?2:1)&&reconnect.Starter261.Reply.State.TaskItemReceipts!.Count==(extra?2:1),"cold current client validates full grant receipt");
 Check(reconnect.TryOpenStarter261(),"cold actual task session");ColdUntil(()=>reconnect.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error);
 coldFrozen=true;for(int i=0;i<40;i++){cold.PollMobileBootstrapOnce();reconnect.Pump();Thread.Sleep(1);}
 string beforeStale=JsonSerializer.Serialize(cold.Store.State.AdventurePlayers[aId]);var staleSending=typeof(MobileBootstrapClient).GetField("_starter261Sending",BindingFlags.Instance|BindingFlags.NonPublic)!;
 Jianxia2.Shared.StarterStoryReply stale;
 staleSending.SetValue(reconnect,true);try{stale=ColdCall<Jianxia2.Shared.StarterStoryReply>(StarterStoryOp.Finish,new MobileTaskFlowRequest{TaskFlowVersion=MobileTaskFlowContract.Version,CatalogIdentity=catalog.Identity,NpcKey="weapons",TaskId=262,Session=priorSession!.Session,ExpectedRevision=priorSession.Revision});}finally{staleSending.SetValue(reconnect,false);}
 Console.WriteLine("COLD_STALE_DIAGNOSTIC accepted="+stale.Accepted+" code="+stale.Code+" memoryUnchanged="+(beforeStale==JsonSerializer.Serialize(cold.Store.State.AdventurePlayers[aId])));
 var beforeNode=JsonNode.Parse(beforeStale)!.AsObject();var afterNode=JsonSerializer.SerializeToNode(cold.Store.State.AdventurePlayers[aId])!.AsObject();foreach(var key in beforeNode.Select(p=>p.Key))if(beforeNode[key]?.ToJsonString()!=afterNode[key]?.ToJsonString())Console.WriteLine("COLD_STALE_DIFF "+key+" before="+beforeNode[key]?.ToJsonString()+" after="+afterNode[key]?.ToJsonString());
 Check(!stale.Accepted&&stale.Code=="starter_session_stale"&&beforeStale==JsonSerializer.Serialize(cold.Store.State.AdventurePlayers[aId]),"previous connection session cannot duplicate item or reward");

}finally{cold.DisposeAsync().AsTask().GetAwaiter().GetResult();}

byte[] stable=File.ReadAllBytes(Path.Combine(save,"business-world.json"));
var corruptions=new (string Name,Action<JsonObject> Edit)[]{
 ("allocator-gap",p=>p["Inventory"]!["NextInstanceId"]=99),
 ("forged-name",p=>p["Inventory"]!["Items"]!["10"]!["Name"]="伪造物品"),
 ("forged-slot",p=>p["Inventory"]!["Items"]!["10"]!["EquipmentSlot"]=1),
 ("missing-grant",p=>p["MobileTaskFlow"]!["Receipts"]![3]!["ItemGrants"]!.AsArray().Clear()),
 ("wrong-generation",p=>p["MobileTaskFlow"]!["Receipts"]![3]!["ItemGrants"]![0]!["Context"]!["OwnerGeneration"]=2),
 ("wrong-task-source",p=>p["MobileTaskFlow"]!["Receipts"]![3]!["ItemGrants"]![0]!["Context"]!["TaskDefinitionIdentity"]=new string('0',64)),
 ("forged-exp",p=>p["Experience"]=200),
 ("receipt-reorder",p=>p["MobileTaskFlow"]!["Receipts"]![3]!["Sequence"]=2),
 ("backdated-receipt",p=>p["MobileTaskFlow"]!["Receipts"]![3]!["AcceptedMs"]=0),
 ("wrong-definition",p=>p["Inventory"]!["Items"]!["10"]!["SourceCatalogSha256"]=new string('0',64))};
foreach(var test in corruptions)
{
 string copy=Path.Combine(output,"negative-current-"+test.Name);CopyTree(save,copy);
 var world=JsonNode.Parse(stable)!.AsObject();test.Edit(world["AdventurePlayers"]![aId.ToString()]!.AsObject());byte[] altered=System.Text.Encoding.UTF8.GetBytes(world.ToJsonString());File.WriteAllBytes(Path.Combine(copy,"business-world.json"),altered);
 bool denied=false;try{var invalid=new BusinessServer(options with{SaveDirectory=copy},coldClock);invalid.DisposeAsync().AsTask().GetAwaiter().GetResult();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){denied=true;Console.WriteLine("DENIAL "+test.Name+" "+e.GetType().Name+" "+e.Message);}
 Check(denied&&altered.SequenceEqual(File.ReadAllBytes(Path.Combine(copy,"business-world.json"))),"current cold state rejects "+test.Name+" without reset or mutation");
}
Check(stable.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json"))),"negative tests never modify original current evidence world");
File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{passed=true,checks,reward,merchant,extra,catalog=catalog.Identity,sourceAdmission=catalog.Story.SourceAdmission!.Identity,original262Enabled=true}));Console.WriteLine("FINALPASS "+checks);
