using System.Text.Json;
using System.Security.Cryptography;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
int checks=0;void Check(bool b,string name){if(!b)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
if(args.SequenceEqual(new[]{"--pure"})){ClientPureChecks.Run(Check);Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,pureOnly=true}));return;}
if(args.Length==8&&args[0]=="--readonly-control"){ReadonlyControl.Run(args.Skip(1).ToArray(),Check);Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,readonlyActualControl=true,taskAdapter=false,listenerOpened=false,guiRun=false}));return;}
if(args.Length!=10)throw new ArgumentException("launch maps nav25 nav8 projection business fresh-output task-root growth-root experience-root");
if(Directory.Exists(args[6]))throw new IOException("fresh output required");Directory.CreateDirectory(args[6]);
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true};
var launch=JsonSerializer.Deserialize<SourceWorldLaunchConfiguration>(File.ReadAllBytes(args[0]),json)!;
var baseStartup=SourceWorldStartup.Load(args[0],args[1],args[2]);var pop=baseStartup.FixedPopulation!;
var tasks=StarterStoryMobileV2Catalog.Load(args[7],2);
SourceFixedTaskContactBinding Binding(string path,string role){var p=pop.Entries.Single(e=>e.RegionPath==path&&e.RecordIndex==0).Plan!;return new(role,p.OriginIdentitySha256,p.IdentitySha256,p.Template.IdentitySha256,p.ScriptRawHex,100,p.Region.VirtualPath,p.Region.Sha256,p.RecordIndex,p.RecordSha256,p.Template.Key,p.DisplayName);}
var contacts=new SourceFixedTaskContactConfiguration(1,SourceFixedTaskContactCatalog.Profile,pop.SourceInventorySha256,pop.IdentitySha256,tasks.Identity,
 [Binding(@"\maps\江南区\泉州\v_087\090_Region_S.dat","yesou"),Binding(@"\maps\江南区\泉州\v_093\086_Region_S.dat","weapons")],SourceFixedTaskContactCatalog.ExplicitInstances);
var adapterConfig=new SourceFixedTaskAdapterConfiguration(1,SourceFixedTaskContactCatalog.Profile,args[7],JsonSerializer.SerializeToElement(contacts,json));
launch=launch with{FixedTasks=adapterConfig};string configured=Path.Combine(args[6],"launch.json");File.WriteAllBytes(configured,JsonSerializer.SerializeToUtf8Bytes(launch,json));
File.WriteAllBytes(Path.Combine(args[6],"contact-example.json"),JsonSerializer.SerializeToUtf8Bytes(adapterConfig,json));
var startup=SourceWorldStartup.Load(configured,args[1],args[2]);Check(startup.FixedTaskContacts is not null&&!startup.FixedTaskContacts.ClaimsWholeMapUniqueness,"explicit partial source contacts compiled");
string save=Path.Combine(args[6],"save");
string[] flags=["--mobile-bootstrap-profile",SourceWorldWire.Profile,"--mobile-bootstrap-projection",args[4],"--mobile-source-world-config",configured,"--business-data",args[5],"--maps",args[1],"--data-dir",save,"--adventure-navigation",args[2],"--mobile-navigation",args[3],"--mobile-map","25","--mobile-source-fixed-tasks","1","--starter-story-data",args[7],"--ordinary-growth-data",args[8],"--ordinary-growth-experience-data",args[9]];
var options=MobileBootstrapLaunch.Parse(flags)!;Check(options.TaskFlowVersion==4&&options.EnableStarter261&&options.EnableManualLevelUp,"explicit closed launch tuple");
ClientPureChecks.Run(Check);
var clock=new TestClock();using var initialization=BusinessServer.CreateUninitialized(new(args[5],save,args[1],0,AdventureNavigationPath:args[2],StarterStoryRoot:args[7],OrdinaryGrowthRoot:args[8],OrdinaryGrowthExperienceRoot:args[9],MobileBootstrap:options),clock);
var host=initialization.Initialize();
try
{
 host.InitializeSourceFixedTaskCoreForOfflineTransportTest();Check(host.Port==0,"offline actual Host no listener");
 var fixedInput=launch.FixedPopulation!;var fixedCatalog=SourceVisualCatalog.LoadForFixedPopulation(File.ReadAllBytes(fixedInput.VisualCatalogPath),File.ReadAllBytes(fixedInput.VisualEvidencePath),fixedInput.VisualEvidenceSha256);
 var fixedConfig=new SourceFixedClientConfiguration(startup.FixedPublicContract!,fixedCatalog);
 var dynamicCatalog=SourceVisualCatalog.LoadForFixedWorldV2(File.ReadAllBytes(launch.VisualCatalogPath),File.ReadAllBytes(launch.VisualEvidencePath),launch.VisualEvidenceSha256!);
 var dynamicConfig=new SourceNpcClientConfiguration(startup.PublicContract,dynamicCatalog,fixedConfig);
 var identity=new SourceFixedTaskAdapterIdentity(1,SourceFixedTaskContactCatalog.Profile,startup.FixedTaskContacts!.Identity,tasks.Identity,startup.Identity,fixedConfig.Identity);
 using var client=new MobileBootstrapClient(monotonicMilliseconds:()=>clock.Milliseconds,unixMilliseconds:()=>clock.GetUtcNow().ToUnixTimeMilliseconds(),sourceWorldConfiguration:dynamicConfig,sourceFixedConfiguration:fixedConfig,enableStarter261:true,enableManualLevelUp:true,taskFlowVersion:4,fixedTaskAdapter:identity);
 var ui=new BusinessMain(client);
 var pair=BoundedDuplex.Pair();var tap=new TaskTap(pair.A);Task run=host.AttachOwnedStreamAsync(tap);client.AttachOwnedStream(pair.B);
 void PumpUntil(Func<bool> done,string name){long until=Environment.TickCount64+30000;while(!done()){clock.Advance(20);host.PollMobileBootstrapOnce();client.Pump();ui.Tick();if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)throw new Exception(name+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure);if(name.Contains("BusinessMain",StringComparison.Ordinal)&&client.Starter261 is{State:MobileStarter261LoadState.Error} failed)throw new Exception(name+":"+failed.Error);if(Environment.TickCount64>until)throw new Exception("timeout:"+name+":"+client.Phase+":"+client.Failure);Thread.Sleep(2);}}
 T Call<T>(ushort op,Versioned request){string id=client.SendControl(op,request);MobileControlReply? found=null;PumpUntil(()=>{while(client.ControlReplies.TryDequeue(out var reply)){if(reply.RequestId==id){found=reply;return true;}}return false;},"control "+op);return (T)(object)found!.Value;}
 var credentials=new AuthRequest{Username="tasks"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")};
 var registered=Call<AuthResult>(Op.AuthRegister,credentials);Check(registered.Success&&registered.FixedTaskAdapterAccepted?.Identity==identity,"actual independent adapter authentication");
 var creation=Call<AdventureCreationCatalog>(AdventureOp.CreationCatalogRequest,new EmptyRequest());var choice=creation.Choices.First();
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="原任务接线",AppearanceId=choice.AppearanceId,Gender=choice.Gender,PolicyId=creation.PolicyId,PolicyVersion=creation.PolicyVersion});Check(created.Accepted&&created.Saved,"fresh actual character");
 host.BeforeHandle=packet=>
 {
  if(packet.Opcode is <StarterStoryOp.StateRequest or >StarterStoryOp.Close)return;
  var p=host.Store.State.AdventurePlayers[created.CharacterId];var a=host.Store.State.Gameplay.Actors[created.CharacterId];
  var metric=host.Store.State.MobileMetricRecords[created.CharacterId];
  using var doc=JsonDocument.Parse(packet.Payload);
  long expected=doc.RootElement.TryGetProperty("expectedRevision",out var revision)?revision.GetInt64():0;
  string hash=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new{p.CharacterId,p.CharacterGeneration,p.Inventory,p.Tasks,p.MobileTaskFlow,p.Experience,p.OrdinaryGrowth,p.Hp,p.MaxHp,ActorLevel=a.Level,ActorRevision=a.Revision,a.Economy},BusinessStore.Json)));
  Console.WriteLine(JsonSerializer.Serialize(new{trace="source-task-before-handle",opcode=packet.Opcode,expectedRevision=expected,playerRevision=p.Revision,actorRevision=a.Revision,semanticFingerprint=hash,p.Experience,p.Position,metric.XBits,metric.ZBits,metricRevision=metric.Revision}));
 };
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"actual selection");PumpUntil(()=>client.Phase==MobileBootstrapPhase.Loading,"load44");Check(client.CompleteMapLoad(client.ScopeEpoch),"actual ready45");
 PumpUntil(()=>client.Phase==MobileBootstrapPhase.InMap&&client.SourceFixedRoster?.IsCommitted==true&&client.SourceWorldRoster?.IsCommitted==true,"committed source rosters");
 Check(client.SourceFixedRoster!.Entries.Count()==38,"true38 fixed instances");
 SourceFixedTaskTarget? currentTarget=null;
 New_OrdinaryObject? selectedEntry=null;
 object? installedPath=null;
 var navigation=NavigationMesh.Load(args[2]);
 void SelectAndWalk(string role)
 {
  ui.Close();PumpUntil(()=>client.Starter261.PendingOpcode is null,"prior panel close");
  var c=contacts.Bindings.Single(x=>x.NpcKey==role);var entry=client.SourceFixedRoster!.Entries.Single(e=>e.Instance.OriginIdentitySha256==c.OriginIdentitySha256);
  PumpUntil(()=>client.OrdinaryScope?.Registry.FindController(entry.Guid) is{Alive:true},"actual target82");
  if(!ReferenceEquals(installedPath,client.RepeatedPath)){client.RepeatedPath!.SetNavigation(navigation);installedPath=client.RepeatedPath;}
  var origin=client.RepeatedPath!.Motion.Position;
  if(Math.Pow(origin.X-entry.Instance.X,2)+Math.Pow(origin.Z-entry.Instance.Z,2)>4)
   Check(!client.TrySelectTaskFlowNpc(client.OrdinaryScope!.Registry.FindController(entry.Guid)!)&&client.SelectedFixedTaskTarget is null,"far failed selection retains no latent task target");
  var route=navigation.FindPath(new(origin.X,0,origin.Z),new(entry.Instance.X,0,entry.Instance.Z))??throw new Exception("actual target unreachable");
  Console.WriteLine($"ACTUAL_ROUTE {role}: {origin.X},{origin.Z} -> {entry.Instance.X},{entry.Instance.Z} corners={route.Count}");
  foreach(var point in route){Check(client.RequestRepeatedPath(new(point.X,0,point.Z)),"actual movement queued");for(int i=0;i<12;i++){clock.Advance(20);host.PollMobileBootstrapOnce();client.Pump();Thread.Sleep(2);}PumpUntil(()=>{client.AdvanceRepeated(.02);return client.RepeatedPath?.ActiveOperation is null;},"actual path");for(int i=0;i<4;i++){clock.Advance(20);host.PollMobileBootstrapOnce();client.Pump();Thread.Sleep(2);}}
  selectedEntry=client.OrdinaryScope!.Registry.FindController(entry.Guid)!;
  ui.Click(selectedEntry);
  PumpUntil(()=>ui.Open&&client.Starter261.Reply is{RequestOpcode:StarterStoryOp.Open,Accepted:true}&&client.Starter261.PendingOpcode is null,"actual BusinessMain settled click State then Open "+role);
  Check(client.IsSelectedTaskFlowNpc(selectedEntry),"BusinessMain selects exact source root "+role);
  currentTarget=new(identity,role,100,client.SourceFixedRoster.Instance.Raw,c.OriginIdentitySha256,c.TypedPlanIdentitySha256,c.TemplateIdentitySha256,entry.Guid.Raw,entry.Instance.Generation,client.SourceFixedRoster.WorldEpoch!,client.SourceFixedRoster.SelectionEpoch!.Value);
 }
 void AwaitTask(string label){PumpUntil(()=>client.Starter261.PendingOpcode is null,label);var r=client.Starter261.Reply;Check(r is{Accepted:true,Saved:true},label+":"+r?.Code);}
 void Open(){ui.Close();PumpUntil(()=>client.Starter261.PendingOpcode is null,"UI close reply");ui.Click(selectedEntry!);PumpUntil(()=>client.Starter261.Reply is{RequestOpcode:StarterStoryOp.Open,Accepted:true}&&client.Starter261.PendingOpcode is null,"UI reopened exact source");}
 void Choose(int id,bool finish){Check(ui.Choose(finish),$"UI task{id} queued {finish}");AwaitTask($"UI task{id} result {finish}");ui.Tick();Check(client.Starter261.Reply!.State!.Tasks.Single(t=>t.TaskId==id) is{} t&&(finish?t.Completed:t.Accepted),"UI chose intended actual task "+id);}
 SelectAndWalk("yesou");
 Check(ui.Open&&client.Starter261.Reply!.Menu is{SourceSpawnId:0,SourceEntryId:0,Target:not null},"actual BusinessMain task branch before readonly preview");
 Choose(261,false);Choose(261,true);Choose(262,false);
 SelectAndWalk("weapons");Choose(262,true);
 var item=client.Starter261.Reply!.State!.Items.Single(i=>i.Genre==0&&i.Detail==0&&i.Particular==10015);
 Check(item.EquipmentSlot==0,"real262 item starts in bag");
 var oldChoose=ui.CaptureChoose();
 Check(ui.Equip(item.InstanceId,true),"UI sends real task inventory equip");
 PumpUntil(()=>client.Starter261.Reply is{RequestOpcode:StarterStoryOp.Open,Accepted:true}&&client.Starter261.PendingOpcode is null,"UI equipment refresh State Open chain");
 Check(!oldChoose(false),"old UI render token cannot send after equipment refresh");
 Choose(263,false);Choose(263,true);
 Check(client.Starter261.Reply!.State!.Tasks.Where(t=>t.TaskId is>=261 and<=263).All(t=>t.Completed),"actual261263 chain through BusinessMain callbacks completed");
 Check(client.Starter261.Reply.State.TaskItemReceipts!.Count>0&&client.Starter261.Reply.State.TaskEquipmentReceipts!.Count>0,"real source item and equipment Store receipts");
 Check(!client.TryChooseTaskFlow(264,false),"client blocks unavailable264");
 Jianxia2.Shared.StarterStoryReply Raw(MobileTaskFlowRequest r,ushort opcode){while(tap.Replies.TryDequeue(out _)){}client.Connection.SendPacketAsync(new(opcode,WireJson.Encode(r))).GetAwaiter().GetResult();Jianxia2.Shared.StarterStoryReply? response=null;PumpUntil(()=>{while(tap.Replies.TryDequeue(out var v)){if(v.RequestId==r.RequestId){response=v;return true;}}return false;},"raw refusal");return response!;}
 var current=client.Starter261.Reply!;var valid=new MobileTaskFlowRequest{RequestId=Guid.NewGuid().ToString("N"),TaskFlowVersion=4,CatalogIdentity=tasks.Identity,NpcKey="weapons",Target=currentTarget,TaskId=263,Session=current.Menu!.Session,ExpectedRevision=current.Menu.Revision};
 Check(!Raw(valid,StarterStoryOp.Finish).Accepted,"duplicate Finish no grant");
 foreach(var bad in new[]{currentTarget! with{SelectionEpoch=currentTarget!.SelectionEpoch+1},currentTarget! with{WorldEpoch=Guid.NewGuid().ToString("N")},currentTarget! with{RootGeneration=currentTarget!.RootGeneration+1},currentTarget! with{OriginIdentitySha256=new string('0',64)}})
  Check(!Raw(valid with{RequestId=Guid.NewGuid().ToString("N"),Target=bad},StarterStoryOp.StateRequest).Accepted,"wrong target lease denied");
 foreach(int id in Enumerable.Range(264,4))Check(!Raw(valid with{RequestId=Guid.NewGuid().ToString("N"),TaskId=id},StarterStoryOp.Accept).Accepted,"future task denied "+id);
 var retiredClick=ui.CaptureChoose();ui.Close();Check(!ui.Open&&!retiredClick(false),"closed panel render token cannot mutate");
 Open();var oldTarget=client.SelectedFixedTaskTarget;Check(oldTarget is not null,"current exact target selected");
 var captured=ui.CaptureChoose();PumpUntil(()=>client.KeepalivePendingRequestId is null,"no keepalive outstanding before local expiry");clock.Advance(61000);ui.Tick();Check(!ui.Open&&!captured(false)&&client.SelectedFixedTaskTarget is null,"expired menu retires UI and target locally");
 Open();captured=ui.CaptureChoose();
 var oldMenu=client.Starter261.Reply!.Menu!;var oldEntry=selectedEntry!;var oldSourceTarget=client.SelectedFixedTaskTarget!;
 var oldSourceName=client.SourceFixedRoster!.Find(oldEntry.Guid)!.Instance.RecordDisplayName;
 client.Disconnect();ui.Tick();Check(!ui.Open&&!captured(false)&&!client.FixedTaskAdapterAccepted&&client.SelectedFixedTaskTarget is null,"disconnect clears capability selection and late UI callbacks");long until=Environment.TickCount64+5000;while(!run.IsCompleted&&Environment.TickCount64<until){clock.Advance(20);host.PollMobileBootstrapOnce();Thread.Sleep(2);}run.GetAwaiter().GetResult();
 // Resume the actual saved owner, get a new source roster/82 creation, and
 // exercise retained old UI and wire values rather than changing test getters.
 var resumePair=BoundedDuplex.Pair();tap=new TaskTap(resumePair.A);run=host.AttachOwnedStreamAsync(tap);client.AttachOwnedStream(resumePair.B);
 Check(Call<AuthResult>(Op.AuthResume,new ResumeRequest{Token=registered.Token}) is{Success:true},"actual resume renegotiates source task identity");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"actual reselect after owner retirement");
 PumpUntil(()=>client.Phase==MobileBootstrapPhase.Loading,"resumed load44");Check(client.CompleteMapLoad(client.ScopeEpoch),"resumed ready45");
 PumpUntil(()=>client.Phase==MobileBootstrapPhase.InMap&&client.SourceFixedRoster?.IsCommitted==true&&client.SourceWorldRoster?.IsCommitted==true,"resumed exact roster");
 ui.Click(oldEntry);ui.Tick();Check(!ui.Open&&client.Starter261.PendingOpcode is null&&!captured(false),"actual old creation click and old UI callback cannot target new owner");
 SelectAndWalk("weapons");
 Check(!ReferenceEquals(selectedEntry,oldEntry)&&client.SourceFixedRoster!.Find(selectedEntry!.Guid)!.Instance.RecordDisplayName==oldSourceName&&
       client.SelectedFixedTaskTarget!=oldSourceTarget&&client.SelectedFixedTaskTarget!.SelectionEpoch!=oldSourceTarget.SelectionEpoch,
       "same displayed source name re-enters with new real creation and roster selection lease");
 var resumedMenu=client.Starter261.Reply!.Menu!;var resumedTarget=client.SelectedFixedTaskTarget!;
 Check(!Raw(new MobileTaskFlowRequest{RequestId=Guid.NewGuid().ToString("N"),TaskFlowVersion=4,CatalogIdentity=tasks.Identity,NpcKey="weapons",Target=oldSourceTarget},StarterStoryOp.StateRequest).Accepted,
       "real old selection target rejected after resume despite same source name");
 Check(!Raw(new MobileTaskFlowRequest{RequestId=Guid.NewGuid().ToString("N"),TaskFlowVersion=4,CatalogIdentity=tasks.Identity,NpcKey="weapons",Target=resumedTarget,Session=oldMenu.Session,ExpectedRevision=resumedMenu.Revision,TaskId=263},StarterStoryOp.Finish).Accepted,
       "real previous owner menu cannot authorize current same-name target");
 Open();var once=client.Starter261.Reply!.Menu!;
 var closeOnce=new MobileTaskFlowRequest{RequestId=Guid.NewGuid().ToString("N"),TaskFlowVersion=4,CatalogIdentity=tasks.Identity,NpcKey="weapons",Target=client.SelectedFixedTaskTarget,Session=once.Session};
 Check(Raw(closeOnce,StarterStoryOp.Close).Accepted,"current real menu close consumes token");
 Check(!Raw(closeOnce with{RequestId=Guid.NewGuid().ToString("N")},StarterStoryOp.Close).Accepted,"same real menu cannot be consumed twice");
 ui.Close();client.Disconnect();ui.Tick();until=Environment.TickCount64+5000;while(!run.IsCompleted&&Environment.TickCount64<until){clock.Advance(20);host.PollMobileBootstrapOnce();Thread.Sleep(2);}run.GetAwaiter().GetResult();
 // A task-enabled save requires its existing growth capability even for a newly
 // created actor. Omitted negotiation is accepted only at authentication, not
 // permission to select or downgrade that actor into a legacy observer.
 using(var readOnly=new MobileBootstrapClient(monotonicMilliseconds:()=>clock.Milliseconds,unixMilliseconds:()=>clock.GetUtcNow().ToUnixTimeMilliseconds(),sourceWorldConfiguration:dynamicConfig,sourceFixedConfiguration:fixedConfig))
 {
  var readonlyUi=new BusinessMain(readOnly);var readonlyPair=BoundedDuplex.Pair();var readonlyRun=host.AttachOwnedStreamAsync(readonlyPair.A);readOnly.AttachOwnedStream(readonlyPair.B);
  void PumpReadonly(Func<bool> done,string label){long stop=Environment.TickCount64+30000;while(!done()){clock.Advance(20);host.PollMobileBootstrapOnce();readOnly.Pump();readonlyUi.Tick();if(readOnly.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)throw new Exception(label+":"+readOnly.Failure);if(Environment.TickCount64>stop)throw new Exception("readonly timeout:"+label);Thread.Sleep(2);}}
  T ReadonlyCall<T>(ushort op,Versioned request){string id=readOnly.SendControl(op,request);object? result=null;PumpReadonly(()=>{while(readOnly.ControlReplies.TryDequeue(out var r)){if(r.RequestId==id){result=r.Value;return true;}}return false;},"readonly control");return (T)result!;}
  var auth=ReadonlyCall<AuthResult>(Op.AuthRegister,new AuthRequest{Username="readonly"+Guid.NewGuid().ToString("N")[..10],Password=Guid.NewGuid().ToString("N")});
  Check(auth.Success&&auth.FixedTaskAdapterAccepted is null&&readOnly.AcceptedTaskFlowVersion==0&&!readOnly.FixedTaskAdapterAccepted,"omitted adapter authenticates without task capability");
  var cc=ReadonlyCall<AdventureCreationCatalog>(AdventureOp.CreationCatalogRequest,new EmptyRequest());var ch=cc.Choices.First();
  var actor=ReadonlyCall<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="只读任务对照",AppearanceId=ch.AppearanceId,Gender=ch.Gender,PolicyId=cc.PolicyId,PolicyVersion=cc.PolicyVersion});Check(actor.Accepted,"readonly real fresh character");
  var refusal=ReadonlyCall<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=actor.CharacterId});
  Check(!refusal.Success&&refusal.Error==MobileSelectionAdmission.Unsupported,"omitted adapter cannot select task-growth actor:"+refusal.Error);
  Check(!readOnly.TryRequestStarter261State()&&readOnly.Starter261.PendingOpcode is null,"mixed task Host never falls back into task requests");
  readOnly.Disconnect();long end=Environment.TickCount64+5000;while(!readonlyRun.IsCompleted&&Environment.TickCount64<end){clock.Advance(20);host.PollMobileBootstrapOnce();Thread.Sleep(2);}readonlyRun.GetAwaiter().GetResult();
 }
 using(var mismatch=new MobileBootstrapClient(monotonicMilliseconds:()=>clock.Milliseconds,sourceWorldConfiguration:dynamicConfig,sourceFixedConfiguration:fixedConfig,enableStarter261:true,enableManualLevelUp:true,taskFlowVersion:4,fixedTaskAdapter:identity with{ContactCatalogIdentity=new string('0',64)}))
 {
  var badPair=BoundedDuplex.Pair();var badRun=host.AttachOwnedStreamAsync(badPair.A);mismatch.AttachOwnedStream(badPair.B);string request=mismatch.SendControl(Op.AuthLogin,credentials);AuthResult? refused=null;
  long end=Environment.TickCount64+10000;while(refused is null&&Environment.TickCount64<end){clock.Advance(20);host.PollMobileBootstrapOnce();mismatch.Pump();while(mismatch.ControlReplies.TryDequeue(out var r))if(r.RequestId==request)refused=r.Value as AuthResult;Thread.Sleep(2);}
  Check(refused is{Success:false}&&!mismatch.FixedTaskAdapterAccepted&&!mismatch.TryRequestStarter261State(),"mismatched exact adapter catalog fails authentication without task fallback");
  mismatch.Disconnect();end=Environment.TickCount64+5000;while(!badRun.IsCompleted&&Environment.TickCount64<end){clock.Advance(20);host.PollMobileBootstrapOnce();Thread.Sleep(2);}badRun.GetAwaiter().GetResult();
 }
 Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,actualHostAndFacade=true,actualBusinessMainClickAndCallbacks=true,listenerOpened=false,guiRun=false,save,configuration=configured}));
}
finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}

static class ReadonlyControl
{
 internal static void Run(string[] args,Action<bool,string> Check)
 {
  if(Directory.Exists(args[6]))throw new IOException("fresh readonly output required");
  var json=new JsonSerializerOptions(JsonSerializerDefaults.Web);
  var launch=JsonSerializer.Deserialize<SourceWorldLaunchConfiguration>(File.ReadAllBytes(args[0]),json)!;
  var startup=SourceWorldStartup.Load(args[0],args[1],args[2]);
  Check(launch.FixedTasks is null&&startup.FixedTaskContacts is null&&startup.TextPreview is not null,"independent task-disabled readonly text baseline");
  string[] flags=["--mobile-bootstrap-profile",SourceWorldWire.Profile,"--mobile-bootstrap-projection",args[4],"--mobile-source-world-config",args[0],"--business-data",args[5],"--maps",args[1],"--data-dir",args[6],"--adventure-navigation",args[2],"--mobile-navigation",args[3],"--mobile-map","25"];
  var options=MobileBootstrapLaunch.Parse(flags)!;
  Check(options.TaskFlowVersion==0&&!options.EnableStarter261&&!options.EnableManualLevelUp,"default Host has no task or manual growth flags");
  var clock=new TestClock();using var initialization=BusinessServer.CreateUninitialized(new(args[5],args[6],args[1],0,AdventureNavigationPath:args[2],MobileBootstrap:options),clock);
  var host=initialization.Initialize();
  try
  {
   host.InitializeMobileCoreForOfflineTransportTest();Check(host.Port==0,"readonly existing text-only offline entry without listener");
   var fixedInput=launch.FixedPopulation!;var fixedCatalog=SourceVisualCatalog.LoadForFixedPopulation(File.ReadAllBytes(fixedInput.VisualCatalogPath),File.ReadAllBytes(fixedInput.VisualEvidencePath),fixedInput.VisualEvidenceSha256);
   var fixedConfig=new SourceFixedClientConfiguration(startup.FixedPublicContract!,fixedCatalog);
   var dynamicCatalog=SourceVisualCatalog.LoadForFixedWorldV2(File.ReadAllBytes(launch.VisualCatalogPath),File.ReadAllBytes(launch.VisualEvidencePath),launch.VisualEvidenceSha256!);
   var dynamicConfig=new SourceNpcClientConfiguration(startup.PublicContract,dynamicCatalog,fixedConfig);
   string yesouOrigin=startup.FixedPopulation!.Entries.Single(e=>e.RegionPath==@"\maps\江南区\泉州\v_087\090_Region_S.dat"&&e.RecordIndex==0).Plan!.OriginIdentitySha256;
   int taskRequests=0;host.BeforeHandle=p=>{if(p.Opcode is>=StarterStoryOp.StateRequest and<=StarterStoryOp.Close)taskRequests++;};
 using(var readOnly=new MobileBootstrapClient(monotonicMilliseconds:()=>clock.Milliseconds,unixMilliseconds:()=>clock.GetUtcNow().ToUnixTimeMilliseconds(),sourceWorldConfiguration:dynamicConfig,sourceFixedConfiguration:fixedConfig))
 {
  var readonlyUi=new BusinessMain(readOnly);var readonlyPair=BoundedDuplex.Pair();var readonlyRun=host.AttachOwnedStreamAsync(readonlyPair.A);readOnly.AttachOwnedStream(readonlyPair.B);
  void PumpReadonly(Func<bool> done,string label){long stop=Environment.TickCount64+30000;while(!done()){clock.Advance(20);host.PollMobileBootstrapOnce();readOnly.Pump();readonlyUi.Tick();if(readOnly.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)throw new Exception(label+":"+readOnly.Failure);if(Environment.TickCount64>stop)throw new Exception("readonly timeout:"+label);Thread.Sleep(2);}}
  T ReadonlyCall<T>(ushort op,Versioned request){string id=readOnly.SendControl(op,request);object? result=null;PumpReadonly(()=>{while(readOnly.ControlReplies.TryDequeue(out var r)){if(r.RequestId==id){result=r.Value;return true;}}return false;},"readonly control");return (T)result!;}
  var auth=ReadonlyCall<AuthResult>(Op.AuthRegister,new AuthRequest{Username="readonly"+Guid.NewGuid().ToString("N")[..10],Password=Guid.NewGuid().ToString("N")});
  Check(auth.Success&&auth.FixedTaskAdapterAccepted is null&&readOnly.AcceptedTaskFlowVersion==0&&!readOnly.FixedTaskAdapterAccepted,"omitted negotiation authenticates only readonly source");
  var cc=ReadonlyCall<AdventureCreationCatalog>(AdventureOp.CreationCatalogRequest,new EmptyRequest());var ch=cc.Choices.First();
  var actor=ReadonlyCall<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="只读任务对照",AppearanceId=ch.AppearanceId,Gender=ch.Gender,PolicyId=cc.PolicyId,PolicyVersion=cc.PolicyVersion});Check(actor.Accepted,"readonly real fresh character");
  Check(ReadonlyCall<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=actor.CharacterId}).Success,"readonly actual selection");PumpReadonly(()=>readOnly.Phase==MobileBootstrapPhase.Loading,"readonly load");Check(readOnly.CompleteMapLoad(readOnly.ScopeEpoch),"readonly ready");
  PumpReadonly(()=>readOnly.Phase==MobileBootstrapPhase.InMap&&readOnly.SourceFixedRoster?.IsCommitted==true&&readOnly.SourceWorldRoster?.IsCommitted==true,"readonly source rosters");
  var row=readOnly.SourceFixedRoster!.Entries.Single(r=>r.Instance.OriginIdentitySha256==yesouOrigin);
  PumpReadonly(()=>readOnly.OrdinaryScope!.Registry.FindController(row.Guid) is{Alive:true},"readonly actual NPC creation");
  var nav=NavigationMesh.Load(args[2]);readOnly.RepeatedPath!.SetNavigation(nav);var start=readOnly.RepeatedPath.Motion.Position;
  foreach(var point in nav.FindPath(new(start.X,0,start.Z),new(row.Instance.X,0,row.Instance.Z))??throw new Exception("readonly route"))
  {Check(readOnly.RequestRepeatedPath(new(point.X,0,point.Z)),"readonly genuine movement");for(int i=0;i<12;i++){clock.Advance(20);host.PollMobileBootstrapOnce();readOnly.Pump();Thread.Sleep(2);}PumpReadonly(()=>{readOnly.AdvanceRepeated(.02);return readOnly.RepeatedPath.ActiveOperation is null;},"readonly movement");for(int i=0;i<4;i++){clock.Advance(20);host.PollMobileBootstrapOnce();readOnly.Pump();Thread.Sleep(2);}}
  int before=taskRequests;
  readonlyUi.Click(readOnly.OrdinaryScope!.Registry.FindController(row.Guid)!);readonlyUi.Tick();
  for(int drain=0;drain<20;drain++){clock.Advance(20);host.PollMobileBootstrapOnce();readOnly.Pump();readonlyUi.Tick();Thread.Sleep(2);}
  Check(taskRequests==before,"actual readonly click delivers zero task wire requests");
  Check(!readonlyUi.Open&&readonlyUi.Notice.Contains("只读",StringComparison.Ordinal)&&readOnly.Starter261.PendingOpcode is null&&!readOnly.TryRequestStarter261State(),"actual fixed click without adapter remains readonly and sends no task intent");
  readOnly.Disconnect();long end=Environment.TickCount64+5000;while(!readonlyRun.IsCompleted&&Environment.TickCount64<end){clock.Advance(20);host.PollMobileBootstrapOnce();Thread.Sleep(2);}readonlyRun.GetAwaiter().GetResult();
 }

  }
  finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 }
}

sealed class TaskTap(Stream inner):Stream
{
 internal readonly ConcurrentQueue<Jianxia2.Shared.StarterStoryReply> Replies=new();
 public override bool CanRead=>inner.CanRead;public override bool CanWrite=>inner.CanWrite;public override bool CanSeek=>false;
 public override long Length=>throw new NotSupportedException();public override long Position{get=>throw new NotSupportedException();set=>throw new NotSupportedException();}
 public override ValueTask<int> ReadAsync(Memory<byte> b,CancellationToken token=default)=>inner.ReadAsync(b,token);
 public override async ValueTask WriteAsync(ReadOnlyMemory<byte> b,CancellationToken token=default){await inner.WriteAsync(b,token);if(b.Length>=4&&BinaryPrimitives.ReadUInt16LittleEndian(b.Span[2..])==StarterStoryOp.Reply){using var copy=new MemoryStream(b.ToArray());var frame=await FrameCodec.ReadAsync(copy,token)??throw new Exception("missing frame");if(Replies.Count>=128)throw new IOException("observation budget");Replies.Enqueue(WireJson.Decode<Jianxia2.Shared.StarterStoryReply>(frame.Payload));}}
 protected override void Dispose(bool disposing){if(disposing)inner.Dispose();base.Dispose(disposing);}public override int Read(byte[] b,int o,int c)=>inner.Read(b,o,c);public override void Write(byte[] b,int o,int c)=>WriteAsync(b.AsMemory(o,c)).AsTask().GetAwaiter().GetResult();public override void Flush()=>inner.Flush();public override long Seek(long o,SeekOrigin s)=>throw new NotSupportedException();public override void SetLength(long v)=>throw new NotSupportedException();
}

static class ClientPureChecks
{
 internal static void Run(Action<bool,string> check)
 {
  string h=new('1',64);string[] tuple=[MobileFixedTaskLaunchOptions.VersionFlag,"1",MobileFixedTaskLaunchOptions.ProfileFlag,SourceFixedTaskAdapterContract.Profile,MobileFixedTaskLaunchOptions.ContactFlag,h,MobileFixedTaskLaunchOptions.TaskFlag,h,MobileTaskFlowContract.LaunchOption,"4",MobileStarter261LaunchOptions.Flag,"true",MobileManualLevelUpLaunchOptions.Flag,"true",MobileSourceWorldLaunchOptions.ContractFlag,"/not-read-by-parser"];
  check(MobileFixedTaskLaunchOptions.Parse([],out var empty) is null&&empty.Length==0,"client default has no task adapter");
  var value=MobileFixedTaskLaunchOptions.Parse(tuple,out var filtered);check(value is{Version:1}&&filtered.SequenceEqual(new[]{MobileSourceWorldLaunchOptions.ContractFlag,"/not-read-by-parser"}),"closed opt-in tuple pure parse only");
  void Reject(string[] args,string label){try{MobileFixedTaskLaunchOptions.Parse(args,out _);throw new Exception("accepted:"+label);}catch(InvalidDataException){check(true,label);}}
  for(int i=0;i<14;i+=2)Reject(tuple.Where((_,index)=>index!=i&&index!=i+1).ToArray(),"partial tuple denied "+tuple[i]);
  foreach(string flag in new[]{MobileFixedTaskLaunchOptions.VersionFlag,MobileFixedTaskLaunchOptions.ContactFlag,MobileTaskFlowContract.LaunchOption})Reject(tuple.Concat(new[]{flag,"1"}).ToArray(),"duplicate denied "+flag);
  Reject(tuple.Concat(new[]{"--mobile-fixed-task-auto-by-name","yesou"}).ToArray(),"name lookup flag denied");
  Reject(tuple.Select(x=>x=="4"?"3":x).ToArray(),"old task schema denied");
  Reject(tuple.Select(x=>x=="true"?"false":x).ToArray(),"partial capability disabled denied");
  foreach(object dto in new object[]{new AuthRequest(),new ResumeRequest(),new AuthResult(),new MobileTaskFlowRequest(),new MobileTaskEquipmentRequest(),new Jianxia2.Shared.StarterStoryReply(),new StarterStoryMenu("legacy",1,1,1,"yesou","野叟",24849,1116,1,[]),new StarterStoryInventoryContext("legacy",1,1,1,1)})
  {string wire=System.Text.Encoding.UTF8.GetString(WireJson.Encode(dto));check(!wire.Contains("fixedTaskAdapter",StringComparison.Ordinal)&&!wire.Contains("\"target\"",StringComparison.Ordinal),"legacy JSON nullable fields omitted "+dto.GetType().Name);}
 }
}

// Headless boundary only. The production arrival, target routing, State→Open,
// token callbacks, expiry and panel retirement methods above compile unchanged.
// Rendering, raycasting and Godot native entrypoints are not claimed by this test.
namespace Godot
{
 public static class GD{public static void Print(object value){} }
 public static class Time{public static ulong GetTicksMsec()=>(ulong)Environment.TickCount64;}
}
namespace Jianxia2.Client.Business
{
 public partial class BusinessMain
 {
  private readonly MobileBootstrapClient _mobile;
  private readonly HarnessUi _ui=new();
  private bool _mobileStarter261Enabled=true;
  private bool _mobileExiting=false,_leaving=false,_logoutPending=false;
  private sealed record MobileNpcSelection(MobileBootstrapClient Owner,New_OrdinaryRenderScope Scope,New_OrdinaryObject Entry,object Creation);
  public BusinessMain(MobileBootstrapClient owner){_mobile=owner;}
  public bool Open=>_ui.MobileStarter261Open;
  public string Notice=>_ui.Notice;
  public void Click(New_OrdinaryObject entry)=>BeginMobileNpcApproach(new(_mobile,_mobile.OrdinaryScope!,entry,entry.CreationIdentity));
  public void Tick(){ProcessMobileNpcApproach();ProcessMobileStarter261();}
  public void Close()=>CloseMobileStarter261();
  public bool Choose(bool finish)=>_ui.Choose?.Invoke(finish)==true;
  public Func<bool,bool> CaptureChoose()=>_ui.Choose??(_=>false);
  public bool Equip(long id,bool equip)=>_ui.Equip?.Invoke(id,equip)==true;
  private bool MobileNpcSelectionCurrent(MobileNpcSelection s)=>!_ui.ModalOpen&&ReferenceEquals(_mobile,s.Owner)&&ReferenceEquals(s.Owner.OrdinaryScope,s.Scope)&&s.Scope.Current(s.Entry)&&ReferenceEquals(s.Entry.CreationIdentity,s.Creation);
  private static bool MobileFixedNpcTargetCurrent(MobileBootstrapClient owner,New_OrdinaryObject target)=>owner.SourceFixedAccepted&&owner.SourceFixedRoster?.Find(target.Guid) is{Current:true}&&owner.OrdinaryScope?.Current(target)==true&&target.Alive&&!target.Snapshot().Body.Unit.IsDead&&!target.Snapshot().Body.Unit.Move.IsMoving;
  private void ShowMobileNpcRequestFeedback(MobileBootstrapClient owner){}
  private void OpenMobileRootWeapons(MobileNpcSelection s)=>throw new Exception("unexpected legacy weapon route");
  private void OpenMobileFemaleEquipment(MobileNpcSelection s)=>throw new Exception("unexpected legacy female route");
  private void ProcessMobileTestPreparation(){} private void ProcessMobileTestSupply(){}
  private void OpenMobileCombatLesson(MobileNpcSelection s,int skill=0,bool inspectOnly=false)=>throw new Exception("unexpected combat route");
  private void OpenMobileMedicineClaim(MobileNpcSelection s)=>throw new Exception("unexpected medicine route");
  private void OpenMobileIronSpearClaim(MobileNpcSelection s)=>throw new Exception("unexpected iron spear route");
  private void OpenMobileTestPreparation(MobileNpcSelection s)=>throw new Exception("unexpected preparation route");
  private void OpenMobileTestSupply(MobileNpcSelection s)=>throw new Exception("unexpected supply route");
 }
 internal sealed class HarnessUi
 {
  internal bool ModalOpen=>MobileStarter261Open;
  internal bool MobileStarter261Open{get;private set;}
  private object? token;
  internal Func<bool,bool>? Choose;internal Func<long,bool,bool>? Equip;
  internal bool MobileStarter261Current(object value)=>MobileStarter261Open&&ReferenceEquals(token,value);
  internal void CloseMobileStarter261(){MobileStarter261Open=false;token=null;Choose=null;Equip=null;}
  internal string Notice="";
  internal void SetMobileBootstrapNotice(string text){Notice=text;} internal void SetAdventureNotice(string text,bool prominent=false){Notice=text;}
  internal void ShowMobileStarter261LocalError(string text){} internal void ShowMobileMapTravelGuide(){}
  internal void ShowMobileStarter261(MobileStarter261Snapshot snapshot,object value,string actor,Func<bool,bool> choose,Action close,Action? practice=null,Action? secondPractice=null,Action? fuhuPractice=null,Action? wenshuPractice=null,Action? medicine=null,Action? weituoPractice=null,Action? ironSpear=null,Action? daxumiPractice=null,bool weaponSupply=false,Action? equipmentInspection=null,Action? testPreparation=null,Action? testSupply=null,Action? mapGuide=null,Func<long,bool,bool>? equipItem=null,IReadOnlyList<SourceItemGrantCapability>? taskItemCapabilities=null)
  {MobileStarter261Open=true;token=value;Choose=choose;Equip=equipItem;}
 }
}
