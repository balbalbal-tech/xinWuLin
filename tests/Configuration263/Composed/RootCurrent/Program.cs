using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Packet=Jianxia2.Shared.Packet;
if(args.Length==5&&args[0]=="--cold")
{
 string coldRoot=args[1],coldMaps=args[2],coldSave=args[3],expected=args[4];
 var clockCold=new TestClock();var coldOptions=FixturePreparation.Options(coldRoot,coldMaps,coldSave);
 var cold=new BusinessServer(new(Path.Combine(coldRoot,"server-business/ModernLua/data/npc-learning"),coldSave,coldMaps,0,AdventureNavigationPath:Path.Combine(coldRoot,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileBootstrap:coldOptions,ConfiguredWeaponCombatAdmissionPath:Path.Combine(coldSave,"NEW-admission.json")),clockCold);
 try{string hash=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(cold.Store.State,BusinessStore.Json))).ToLowerInvariant();
 if(hash!=expected)throw new InvalidDataException("distinct_process_cold_state");BusinessStore.Validate(cold.Store.State);
 Console.WriteLine("PASS distinct-process actual Host current world56 exact complete state");
 uint coldId=cold.Store.State.AdventurePlayers.Keys.Single();var coldSaved=cold.Store.State.MobileMetricRecords[coldId];
 var coldOwners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();cold.BeforeMobilePlayerPublishForTest=(r,h)=>coldOwners[uint.Parse(h.Input.CharacterId)]=(r,h);
 using var coldClient=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableMultiCornerPath:true,enableBladeRootEndurance:true){EnableConfiguredWeaponCombat=true};
 void ColdCheck(bool value,string label){if(!value)throw new InvalidDataException("cold_tcp_"+label);Console.WriteLine("PASS distinct-process actual TCP "+label);}
 void ColdUntil(Func<bool> done){long limit=Environment.TickCount64+30000;while(true){cold.PollMobileBootstrapOnce();coldClient.Pump();if(done())return;if(coldClient.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected||Environment.TickCount64>limit)throw new InvalidDataException("cold_tcp_wait:"+coldClient.Phase+":"+coldClient.Failure);Thread.Sleep(1);}}
 T ColdCall<T>(ushort op,Versioned request)where T:Versioned{string rid=coldClient.SendControl(op,request);T? result=null;ColdUntil(()=>{while(coldClient.ControlReplies.TryDequeue(out var r))if(r.RequestId==rid)result=(T)r.Value;return result is not null;});return result!;}
 cold.StartAsync().GetAwaiter().GetResult();ColdCheck(coldClient.ConnectAsync("127.0.0.1",cold.Port).GetAwaiter().GetResult(),"connects");
 var coldAuth=ColdCall<AuthResult>(Op.AuthLogin,new AuthRequest{Username=Environment.GetEnvironmentVariable("CURRENT_TEST_USERNAME")??throw new InvalidDataException("private_username_missing"),Password=Environment.GetEnvironmentVariable("CURRENT_TEST_PASSWORD")??throw new InvalidDataException("private_password_missing")});
 ColdCheck(coldAuth.Success&&coldAuth.PlayerRootCatalogVersion==46&&coldAuth.RootMedicineSelectedVersion==3,"current_auth_catalog46_medicine3");
 var coldSelected=ColdCall<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=coldId});ColdCheck(coldSelected.Success&&coldSelected.ConfiguredEquipment is{Items.Count:2}&&coldSelected.ConfiguredEquipment.Items.All(i=>i.SourceBinding is not null&&coldAuth.ConfiguredSourceOffer!.Bindings.Any(b=>b.Binding==i.SourceBinding&&b.DefinitionSha256==i.DefinitionSha256)),"selected_two_exact_offered_sources");
 ColdUntil(()=>coldClient.Phase==MobileBootstrapPhase.Loading);ColdCheck(coldClient.CompleteMapLoad(coldClient.ScopeEpoch),"actual45");ColdUntil(()=>coldClient.Phase==MobileBootstrapPhase.InMap&&coldClient.EquipmentState is not null&&coldClient.BladeRootEnduranceState is{Saved:true,ActionCatalogVersion:46});
 var live=coldOwners[coldId];var liveResources=live.Registry.CaptureMetric(live.Handle).Resources;ColdCheck(coldClient.Presentation.CurrentHp==coldSaved.Resources.Hp&&coldClient.Presentation.CurrentMp==coldSaved.Resources.Mp&&liveResources.Hp==coldSaved.Resources.Hp&&liveResources.Mp==coldSaved.Resources.Mp,"exact_saved_HP_MP_native_and_client");
 ColdCheck(coldClient.EquipmentState!.Items.Count(i=>i.TypeId==900005)==2&&coldClient.EquipmentState.Items.All(i=>i.Guid!=MobileRootMedicineV3Contract.Wire(coldId))&&cold.Store.State.MobileTumoWeapons![coldId].Version==5,"weapon10_12_owner5_no_medicine11");
 ColdCheck(coldClient.TryRequestRootMedicineState(),"medicine_state_request");ColdUntil(()=>!coldClient.RootMedicine.Pending&&coldClient.RootMedicine.State is MobileMedicineLoadState.Ready or MobileMedicineLoadState.Error);ColdCheck(coldClient.RootMedicine.Value is{ExecutionOwnerVersion:3,ConfiguredUsed:1,CanSupplyConfigured:false},"medicine3_lifetime_exhausted");coldClient.Disconnect();
 }finally{cold.DisposeAsync().AsTask().GetAwaiter().GetResult();}return;
}
if(args.Length!=3)throw new ArgumentException("final-source-root maps fresh-output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"configured-equipment-combat-current46");
if(Directory.Exists(output))throw new IOException("fresh_output_required");Directory.CreateDirectory(output);
string Json<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
string Hash(string value)=>ConfiguredWeaponCatalog.Hash(value);
string file=Path.Combine(save,"business-world.json");
int checks=0;uint id=0;long ms=0;int stepMilliseconds=5;bool advance=true;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
var clock=new TestClock();var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
string username="cross"+Guid.NewGuid().ToString("N")[..10],password=Guid.NewGuid().ToString("N");
File.WriteAllText(Path.Combine(output,"PRIVATE_LOGIN.json"),JsonSerializer.Serialize(new{Username=username,Password=password}));
string? admission=null;const string key="gs-0-3-10005-base-blade-v1";
var enabled=ConfiguredWeaponSourceRegistry.Shipping.EnabledSources;Check(enabled.Count<=1,"isolated deployment has at most one selected NEW source");
string sourceSha=enabled.SingleOrDefault()??MobileWeaponSourceTemplates.SourceSha256;bool newSource=sourceSha!=MobileWeaponSourceTemplates.SourceSha256;
string medIndex=Path.Combine(ConfiguredMedicineCatalog.DirectoryPath,"configured-supply.v3.json");var medConfig=JsonNode.Parse(File.ReadAllBytes(medIndex))!;medConfig["Enabled"]=true;File.WriteAllText(medIndex,medConfig.ToJsonString());
Check(ConfiguredMedicineCatalog.Active().Execution.Percent==66,"deployment medicine exact original full-row66 configured policy");
var options=FixturePreparation.Options(root,maps,save);MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootEndurance:true);
BusinessServer Host(){var h=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileBootstrap:options,ConfiguredWeaponCombatAdmissionPath:admission),clock);h.BeforeMobilePlayerPublishForTest=(r,p)=>owners[uint.Parse(p.Input.CharacterId)]=(r,p);return h;}
var host=Host();
MobileBootstrapClient Client(bool combat)=>new(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableMultiCornerPath:true,enableBladeRootEndurance:true,monotonicMilliseconds:()=>ms){EnableConfiguredWeaponCombat=combat};
var client=Client(false);
BladeRootWireProbe? wire=null;
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(host)!;
int Mp(){lock(Gate()){var o=owners[id];return o.Registry.CaptureMetric(o.Handle).Resources.Mp;}}
int Hp(){lock(Gate()){var o=owners[id];return o.Registry.CaptureMetric(o.Handle).Resources.Hp;}}
var errors=new System.Collections.Concurrent.ConcurrentQueue<string>();
EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> observe=(_,e)=>{string c=e.Exception.Message;if(e.Exception is InvalidDataException or InvalidOperationException&&c.Length<140&&c.All(x=>char.IsAsciiLetterOrDigit(x)||x=='_')){while(errors.Count>=24)errors.TryDequeue(out var ignored);errors.Enqueue(c);}};
AppDomain.CurrentDomain.FirstChanceException+=observe;
void Until(Func<bool> done,string label,int seconds=60)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true){if(advance){clock.Advance(stepMilliseconds);ms+=stepMilliseconds;}host.PollMobileBootstrapOnce();client.Pump();if(advance)client.AdvanceRepeated(stepMilliseconds/1000.0);if(done())return;
 if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected||Environment.TickCount64>until){Console.WriteLine("SAFE_DIAGNOSTICS "+JsonSerializer.Serialize(new{Label=label,Phase=client.Phase.ToString(),client.Failure,Root=client.BladeRootEnduranceError,Medicine=client.RootMedicine.Error,Supply=client.RootWeaponSupply.Error,Advance=advance,Ms=ms,Local=client.RepeatedPath?.Motion.Position,LocalMoving=client.RepeatedPath?.Motion.Moving,client.MovementWritesCompleted,Announcements=client.SystemAnnouncements.TakeLast(8),Metric=id!=0&&owners.TryGetValue(id,out var o)?(object)o.Registry.CaptureMetric(o.Handle).State:null,Queue=id!=0&&owners.TryGetValue(id,out var q)?(object)q.Registry.InspectMetricQueue(q.Handle):null,Errors=errors.ToArray(),Events=wire?.Observations.TakeLast(25).Select(x=>(x.Upload?"C":"S")+x.Packet.Opcode)}));throw new Exception(label);}
 Thread.Sleep(1);}
}
T Call<T>(ushort op,Versioned value)where T:Versioned{string rid=client.SendControl(op,value);T? result=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==rid)result=(T)r.Value;return result is not null;},"control"+op);return result!;}
void Enter(bool select=true,bool fence=true)
{
 if(select)Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"actual select current owner");
 Until(()=>client.Phase==MobileBootstrapPhase.Loading,"map44");Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45");
 Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null&&client.EquipmentState is not null,"map82 inventory56");
 client.RepeatedPath!.SetNavigation(NavigationMesh.Load(Path.Combine(root,client.EnteredMap!.InstanceGuid.MapId==8?MobileMapDefinition.Resolve(8).NavigationRelativePath:"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz")));
 Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted&&client.BladeRootEnduranceState is{Saved:true,Status:not("loading" or "save_pending")},"current saved root state");
 Check(client.BladeRootEnduranceState!.ActionCatalogVersion==46,"actual current catalog46 state");
 if(fence){Until(()=>!client.NativeClock.Pending,"native clock idle");long pong=client.NativeClock.PongCount;ms+=1001;clock.Advance(1001);Until(()=>client.NativeClock.PongCount>pong,"native clock fence");}
}
AuthResult Connect(bool register=false)
{
 wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"real loopback TCP connects");
 var a=Call<AuthResult>(register?Op.AuthRegister:Op.AuthLogin,new AuthRequest{Username=username,Password=password});
 Check(a.Success&&a.PlayerRootCatalogVersion==46&&a.RootMedicineSelectedVersion==3,"real Auth exact catalog46 medicine3");return a;
}
void Disconnect(){client.Disconnect();wire?.Dispose();wire=null;host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
void Walk(float x,float z,bool portal=false)
{
 var routeWatch=System.Diagnostics.Stopwatch.StartNew();var routeCpu=System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime;
 ulong token;lock(Gate()){var o=owners[id];token=o.Registry.InspectMetricQueue(o.Handle).LastToken;}
 long lastDiagnostic=0;
 bool NativeIdle(){lock(Gate()){var o=owners[id];var q=o.Registry.InspectMetricQueue(o.Handle);var metric=o.Registry.CaptureMetric(o.Handle).State;bool ready=o.Registry.IsMetricSpatialTransferReady(o.Handle);if(Environment.TickCount64-lastDiagnostic>5000){lastDiagnostic=Environment.TickCount64;Console.WriteLine("SAFE_ROUTE "+JsonSerializer.Serialize(new{Map=client.EnteredMap!.InstanceGuid.MapId,TargetX=x,TargetZ=z,BeforeToken=token,q.LastToken,q.PendingCount,q.RouteToken,metric.Moving,metric.Position,Ready=ready,Local=client.RepeatedPath!.Motion.Position,LocalMoving=client.RepeatedPath.Motion.Moving,client.MovementWritesCompleted}));}return q.LastToken>=token+2&&q.PendingCount==0&&q.RouteToken is null&&!metric.Moving&&ready;}}
 bool Arrived(){if(portal&&client.Phase==MobileBootstrapPhase.Loading)return true;bool native=NativeIdle();return !portal&&client.MovementWritesCompleted&&!client.RepeatedPath!.Motion.Moving&&native;}
 stepMilliseconds=56;Check(client.RequestRepeatedPath(new(x,0,z)),"actual47 route");try{Until(Arrived,"actual49 native route stop/FIFO idle",180);}finally{stepMilliseconds=5;Console.WriteLine("SAFE_ROUTE_TIMING "+JsonSerializer.Serialize(new{WallSeconds=routeWatch.Elapsed.TotalSeconds,CpuSeconds=(System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime-routeCpu).TotalSeconds,WallBudgetSeconds=180,SimulationStepMs=56,NativeFifoGateUnchanged=true}));}if(portal)Enter(false);
}
void Medicine(Func<bool> action,string label){Check(action(),label+" submitted");Until(()=>!client.RootMedicine.Pending&&client.RootMedicine.State is MobileMedicineLoadState.Ready or MobileMedicineLoadState.Error,label);Check(client.RootMedicine.State==MobileMedicineLoadState.Ready,label+" accepted:"+client.RootMedicine.Error);}
New_OrdinaryObject Target()=>client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28732,10))??throw new Exception("target_missing");
ConfiguredWeaponGrantApproval Approval()=>newSource?ConfiguredWeaponGrantApproval.AuthorizeSource(id,host.Store.State.AdventurePlayers[id].CharacterGeneration,key,sourceSha,new HashSet<uint>{id},new HashSet<string>{key},new HashSet<string>{sourceSha},2):ConfiguredWeaponGrantApproval.Authorize(id,host.Store.State.AdventurePlayers[id].CharacterGeneration,key,new HashSet<uint>{id},new HashSet<string>{key},2);
ConfiguredWeaponReceiptV2 Grant(string tag){long now=Math.Max(clock.GetUtcNow().ToUnixTimeMilliseconds(),MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(host.Store.State,id)+1);return host.Store.CommitConfiguredWeaponGrant(Approval(),Hash(tag),Hash(tag+"-request"),now,()=>{});}
void Equip(uint type)
{
 var eq=client.EquipmentState!;var item=eq.Items.First(i=>i.TypeId==type&&i.Storage==1);
 Check(client.RequestEquipment(eq,item),"actual98 equip type"+type);Until(()=>!eq.Busy&&eq.Items.Any(i=>i.Guid==item.Guid&&i.Storage==0)&&client.BladeRootEnduranceState?.Weapon?.Type==type,"actual106/99/417 equipment type"+type);
}
StoredMobileTumoCast CastFist(int display,int expectedSource,int cost)
{
 Until(()=>client.CanCastBladeRootEndurance(Target(),display),"legal glove cast ready "+expectedSource);
 advance=false;int before=Mp(),count=host.Store.State.MobileTumoCasts![id].Casts.Count,start=wire!.Observations.Count;
 Check(client.TryCastBladeRootEndurance(Target(),display),"real187 fist "+expectedSource);
 Until(()=>host.Store.State.MobileTumoCasts![id].Casts.Count==count+1&&client.Presentation.CurrentMp==Mp()&&Mp()==host.Store.State.MobileTumoCasts[id].Casts[^1].MpAfter,"exact accepted debit85");
 var c=host.Store.State.MobileTumoCasts![id].Casts[^1];Check(c.SourceSkillId==expectedSource&&c.ManaCost==cost&&c.MpAfter==before-cost,"original source "+expectedSource+" exact cost"+cost);
 Check(host.Store.State.MobileTumoWeapons![id].Version==5,"glove cast retains owner5");advance=true;
 Until(()=>host.Store.State.MobileTumoCasts![id].Casts[^1].Status=="resolved"&&!client.BladeRootEndurancePending,"fist resolves current source");c=host.Store.State.MobileTumoCasts![id].Casts[^1];
 var p=wire.Observations.Skip(start).Where(x=>!x.Upload).Select(x=>x.Packet).ToArray();Check(p.Any(x=>x.Opcode==176)&&p.Any(x=>x.Opcode==197),"fist actual hurt176 stop197");
 Console.WriteLine("SAFE_FIST "+JsonSerializer.Serialize(new{c.SourceSkillId,c.ManaCost,c.MpBefore,c.MpAfter,Damage=c.RootImpact!.Trace.Damage,Owner=host.Store.State.MobileTumoWeapons![id].Version}));return c;
}
try
{
 host.StartAsync().GetAwaiter().GetResult();Connect(true);
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="五路配置验证",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"fresh real create2002 no imported save");id=created.CharacterId;
 Check(host.Store.State.MobileTumoWorld!.Version==56&&host.Store.State.MobileTumoCasts![id].Casts.Count==0,"fresh world56 no migration");Enter();
 Medicine(client.TryRequestRootMedicineState,"fresh medicine view");Medicine(client.TrySupplyRootMedicine,"actual original four-stack medicine supply");
 var supplier=host.CaptureOrdinaryCreature(25,MobileRootWeaponSupplyContract.Supplier);Walk(supplier.Position.X,supplier.Position.Z);
 Check(client.TryOpenRootWeaponSupply(MobileRootWeaponSupplyContract.Supplier),"actual supply menu request");Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value is{CanGrant:true},"supplier contact verified");
 Check(client.TryGrantRootWeapons(),"actual root8/9 grant");Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value is{HasExtension:true},"actual root8/9 committed");
 Check(host.Store.State.AdventurePlayers[id].Inventory.NextInstanceId==10,"reserved original IDs advance global allocator10");Disconnect();
 // New role only: explicit private resource precondition, no prior gameplay/history migration.
 var initial=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(file),BusinessStore.Json)!;var metric=initial.MobileMetricRecords[id];initial.MobileMetricRecords[id]=metric with{Resources=metric.Resources with{Hp=1,Mp=110}};initial.AdventurePlayers[id].Hp=1;BusinessStore.Validate(initial);File.WriteAllBytes(file,JsonSerializer.SerializeToUtf8Bytes(initial,BusinessStore.Json));Console.WriteLine("FIXTURE_PRECONDITION current fresh role HP1 MP110; no imported history or schema rewrite");
 admission=Path.Combine(save,"NEW-admission.json");File.WriteAllText(admission,JsonSerializer.Serialize(new ConfiguredCombatAdmissionDocument(1,true,save,[username],[id],[key],[sourceSha])));
 client.Dispose();client=Client(true);host=Host();var granted=Grant("cross-weapon10");Check(granted.Instance.SourceInstanceId==10&&granted.Instance.SourceSha256==sourceSha,"trusted durable grant10 exact selected full source");
 string beforeReplay=Json(host.Store.State);byte[] disk=File.ReadAllBytes(file);var repeated=Grant("cross-weapon10");Check(Json(repeated)==Json(granted)&&beforeReplay==Json(host.Store.State)&&disk.SequenceEqual(File.ReadAllBytes(file)),"exact trusted grant replay no duplicate item or disk write");
 host.StartAsync().GetAwaiter().GetResult();var auth=Connect();var selected=Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id});Check(selected.Success&&selected.ConfiguredEquipment?.Items.Single().SourceBinding==granted.SourceBinding,"actual select source binding equals grant");Enter(false);SourceOfferChecks.Run(client,auth,selected.ConfiguredEquipment!,Check);
 var offered=ConfiguredWeaponSourceOffers.Validate(auth.ConfiguredSourceOffer);if(newSource)Check(offered.Bindings.Any(b=>b.Binding==granted.SourceBinding&&b.TemplateKey==granted.TemplateKey&&b.DefinitionSha256==granted.DefinitionSha256),"actual auth offer exact selected source and row");
 Equip(900005);Check(host.Store.State.AdventurePlayers[id].Inventory.Equipment[2]==10,"actual inventory equips granted10");
 Medicine(client.TryRequestRootMedicineState,"mixed owner medicine view");Medicine(client.TrySupplyConfiguredRootMedicine,"actual configured medicine grant");var med=host.Store.State.MobileMetricRecords[id].RootMedicine!.ConfiguredV3!.Grant;
 Check(med.Item.SourceInstanceId==11&&host.Store.State.AdventurePlayers[id].Inventory.NextInstanceId==12,"medicine11 shares global allocator after weapon10");
 advance=false;int beforeHp=Hp();Medicine(()=>client.TryUseRootMedicine(med.Item),"actual configured medicine66 use");var use=host.Store.State.MobileMetricRecords[id].RootMedicine!.ConfiguredV3!.Uses.Single();int expected=Math.Min(105,beforeHp+105*66/100);
 Check(use.Execution!.Percent==66&&use.HpBefore==beforeHp&&use.HpAfter==expected&&Hp()==expected&&client.Presentation.CurrentHp==expected,"actual66 effect receipt native Registry client85 and saved HP agree");
 Check(!host.Store.State.AdventurePlayers[id].Inventory.Items.ContainsKey(11)&&host.Store.State.AdventurePlayers[id].Inventory.NextInstanceId==12,"exhausted medicine removed without allocator reuse");
 string MedicineEffects(OnlineState value)=>Json(new{value.AdventurePlayers[id].Inventory,Medicine=value.MobileMetricRecords[id].RootMedicine,Weapons=value.MobileTumoWeapons![id],value.MobileMetricRecords[id].Resources.Hp,value.MobileMetricRecords[id].Resources.Mp});
 foreach(string action in new[]{"configured-supply","use"})
 {
  var packet=wire!.Observations.Last(x=>x.Upload&&x.Packet.Opcode==MobileRootMedicineContract.Request&&x.Packet.Json<MobileRootMedicineRequest>().Action==action).Packet;string requestId=packet.Json<MobileRootMedicineRequest>().RequestId;
  string stateBeforeRepeat=Json(host.Store.State);byte[] diskBeforeRepeat=File.ReadAllBytes(file);string effectsBefore=MedicineEffects(host.Store.State),diskEffectsBefore=MedicineEffects(JsonSerializer.Deserialize<OnlineState>(diskBeforeRepeat,BusinessStore.Json)!);int observation=wire.Observations.Count;
  client.Connection.SendPacketAsync(packet).GetAwaiter().GetResult();Until(()=>wire.Observations.Skip(observation).Any(x=>!x.Upload&&x.Packet.Opcode==MobileRootMedicineContract.Reply&&x.Packet.Json<MobileRootMedicineReply>().RequestId==requestId),"actual2967 repeat "+action);
  var reply=wire.Observations.Skip(observation).First(x=>!x.Upload&&x.Packet.Opcode==MobileRootMedicineContract.Reply&&x.Packet.Json<MobileRootMedicineReply>().RequestId==requestId).Packet.Json<MobileRootMedicineReply>();
  if(stateBeforeRepeat!=Json(host.Store.State)){File.WriteAllText(Path.Combine(output,"private-before-replay-"+action+".json"),stateBeforeRepeat);File.WriteAllText(Path.Combine(output,"private-after-replay-"+action+".json"),Json(host.Store.State));}
  Console.WriteLine("SAFE_MEDICINE_REPLAY "+JsonSerializer.Serialize(new{Action=action,reply.Accepted,reply.WasReplay,reply.Code,SameState=stateBeforeRepeat==Json(host.Store.State),SameDisk=diskBeforeRepeat.SequenceEqual(File.ReadAllBytes(file)),Phase=client.Phase.ToString(),client.Failure}));
  Check(reply.Accepted&&reply.WasReplay&&effectsBefore==MedicineEffects(host.Store.State)&&diskEffectsBefore==MedicineEffects(JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(file),BusinessStore.Json)!)&&Hp()==expected,"real duplicate medicine "+action+" no regrant heal or inventory reuse; native tick counters independent");
 }
 string consumed=Json(host.Store.State);byte[] consumedDisk=File.ReadAllBytes(file);Check(!client.TrySupplyConfiguredRootMedicine()&&!client.TryUseRootMedicine(med.Item)&&Json(host.Store.State)==consumed&&consumedDisk.SequenceEqual(File.ReadAllBytes(file)),"consumed medicine and lifetime resupply rejected without mutation");advance=true;
 var portal=MobileWalkPortal.ForMap(25);Walk((float)portal.X,(float)portal.Z,true);Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28732,10)) is not null,"current target82");var target=host.CaptureOrdinaryCreature(8,28732);Walk(target.Position.X,target.Position.Z);
 Until(()=>client.CanCastBladeRootBasicAttack(Target()),"configured GS3 ready:"+client.BladeRootBasicAttackUnavailableReason(Target()));
 int count=host.Store.State.MobileTumoCasts![id].Casts.Count,start=wire!.Observations.Count;Check(client.TryCastBladeRootBasicAttack(Target()),"actual187 configured GS3");
 Until(()=>host.Store.State.MobileTumoCasts![id].Casts.Count==count+1&&host.Store.State.MobileTumoCasts[id].Casts[^1].Status!="pending","GS3 current46 collision");var cast=host.Store.State.MobileTumoCasts![id].Casts[^1];
 Check(cast.Status=="resolved"&&cast.ConfiguredAttack?.Source.SourceInstanceId==10&&cast.RootImpact?.Trace.PhysicalAttack?.Snapshot.SourceInstanceId==10&&host.Store.State.MobileTumoWeapons![id].Version==5,"real GS3 damage source10 with persistent owner5");
 Check(cast.RootImpact!.Trace.Contract==ConfiguredWeaponCombatContract.Sha256&&host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp==cast.RootImpact.Trace.HpAfter,"real live target HP equals NEW source receipt");
 Console.WriteLine("SAFE_COMBAT "+JsonSerializer.Serialize(new{Catalog=46,World=56,Owner=host.Store.State.MobileTumoWeapons![id].Version,cast.SourceSkillId,cast.ConfiguredAttack!.Source.SourceInstanceId,cast.ConfiguredAttack.SourceSha256,cast.ConfiguredAttack.RowSha256,cast.ConfiguredAttack.DefinitionSha256,cast.ConfiguredAttack.Source.PhysicalPacked,cast.RootImpact.Trace.Damage,cast.RootImpact.Trace.HpAfter,cast.RootImpact.Trace.Outcome}));
 var replay=wire.Observations.Skip(start).Last(x=>x.Upload&&x.Packet.Opcode==187).Packet;advance=false;string ledgers=Json(new{Weapons=host.Store.State.MobileTumoWeapons[id],Casts=host.Store.State.MobileTumoCasts[id],Rng=host.Store.State.MobileBladeRootCombats![id]});long hp=host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp;long seq=client.BladeRootEnduranceState!.StateSequence;
 client.Connection.SendPacketAsync(replay).GetAwaiter().GetResult();Until(()=>client.BladeRootEnduranceState!.StateSequence>seq,"exact187 replay state reply");Check(hp==host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp&&ledgers==Json(new{Weapons=host.Store.State.MobileTumoWeapons[id],Casts=host.Store.State.MobileTumoCasts[id],Rng=host.Store.State.MobileBladeRootCombats![id]}),"real duplicate187 no damage RNG debit or receipt");advance=true;
 Equip(1005);CastFist(11793,107,4);CastFist(11798,110,5);
 // A receiver-only tail boundary uses a real captured state, no injected production shortcut.
 var captured=wire.Observations.Last(x=>!x.Upload&&x.Packet.Opcode==2961&&x.Packet.Json<MobileTumoDemoState>() is{Saved:true,RootImpact:null}).Packet.Json<MobileTumoDemoState>() with{RequestId=""};
 string leave=client.SendControl(Op.CharacterLeave,new EmptyRequest());Check(client.Phase==MobileBootstrapPhase.Leaving,"real leave enters retired boundary");
 const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;var drain=typeof(MobileBootstrapClient).GetMethod("TryDrainRetiredTumoPacket",flags)!;
 bool Drain(MobileTumoDemoState st)=>(bool)drain.Invoke(client,[new Packet(MobileTumoDemoOp.State,WireJson.Encode(st))])!;
 Check(Drain(captured),"captured exact current46 retired state drains");Check(!Drain(captured with{MovementSession=new('f',32)}),"other old session tail rejected");Check(!Drain(captured with{Definitions=captured.Definitions.Select(d=>d.SourceSkillId==107?d with{ManaCost=d.ManaCost+1}:d).ToArray()}),"forged retired definition rejected");
 ActionResult? left=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==leave)left=(ActionResult)r.Value;return left is not null;},"leave completes");Check(left!.Success,"actual leave completes");Disconnect();
 host=Host();var next=Grant("cross-weapon12");Check(next.Instance.SourceInstanceId==12&&host.Store.State.AdventurePlayers[id].Inventory.NextInstanceId==13&&host.Store.State.MobileTumoWeapons![id].Version==5,"grant after consumed medicine uses12 never11 and preserves owner5");
 string quotaState=Json(host.Store.State);byte[] quotaDisk=File.ReadAllBytes(file);bool quotaDenied=false;try{Grant("cross-weapon-over-quota");}catch(InvalidOperationException e)when(e.Message=="configured_grant_quota_or_clock"){quotaDenied=true;}
 Check(quotaDenied&&quotaState==Json(host.Store.State)&&quotaDisk.SequenceEqual(File.ReadAllBytes(file)),"trusted grant quota exhausted refuses third weapon without allocator or disk mutation");
 BusinessStore.Validate(host.Store.State);var s=host.Store.State;string all=Json(s);int finalHp=s.MobileMetricRecords[id].Resources.Hp,finalMp=s.MobileMetricRecords[id].Resources.Mp;string finalLedgers=Json(new{s.MobileTumoWeapons,s.MobileTumoCasts,s.MobileBladeRootCombats});host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 var pi=new System.Diagnostics.ProcessStartInfo(Environment.ProcessPath!){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};foreach(string a in new[]{Assembly.GetExecutingAssembly().Location,"--cold",root,maps,save,Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(all))).ToLowerInvariant()})pi.ArgumentList.Add(a);
 pi.Environment["CURRENT_TEST_USERNAME"]=username;pi.Environment["CURRENT_TEST_PASSWORD"]=password;
 using(var process=System.Diagnostics.Process.Start(pi)!){string stdout=process.StandardOutput.ReadToEnd(),stderr=process.StandardError.ReadToEnd();process.WaitForExit();Console.Write(stdout);Console.WriteLine("COLD_PROCESS_EXIT "+process.ExitCode);Check(process.ExitCode==0&&stdout.Contains("PASS distinct-process actual TCP medicine3_lifetime_exhausted"),"distinct process current full cold read:"+stderr);}
 var afterColdProcess=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(file),BusinessStore.Json)!;
 Check(finalLedgers==Json(new{afterColdProcess.MobileTumoWeapons,afterColdProcess.MobileTumoCasts,afterColdProcess.MobileBladeRootCombats})&&MedicineEffects(s)==MedicineEffects(afterColdProcess),"distinct process TCP changes no combat medicine inventory or HP/MP effects");
 all=Json(afterColdProcess);host=Host();Check(all==Json(host.Store.State),"actual Host cold-open exact child-final disk state; login counters not pre-login snapshot");advance=false;host.StartAsync().GetAwaiter().GetResult();auth=Connect();Enter(fence:false);
 Check(client.Presentation.CurrentHp==finalHp&&client.Presentation.CurrentMp==finalMp&&Hp()==finalHp&&Mp()==finalMp,"cold TCP Registry and client preserve exact HP/MP");
 Check(host.Store.State.MobileTumoWeapons![id].Version==5&&client.EquipmentState!.Items.Count(i=>i.TypeId==900005)==2&&client.EquipmentState.Items.All(i=>i.Guid!=MobileRootMedicineV3Contract.Wire(id)),"cold actual inventory keeps weapon10/12 excludes consumed medicine11");
 Check(finalLedgers==Json(new{host.Store.State.MobileTumoWeapons,host.Store.State.MobileTumoCasts,host.Store.State.MobileBladeRootCombats})&&!wire!.Observations.Any(x=>x.Upload&&x.Packet.Opcode==187||!x.Upload&&x.Packet.Opcode==176),"cold session no spontaneous recast damage or RNG replay");
 Check(!Drain(captured),"old-session retired tail rejected in new current session");
 Medicine(client.TryRequestRootMedicineState,"cold configured medicine lifetime view");Check(client.RootMedicine.Value is{ExecutionOwnerVersion:3,ConfiguredUsed:1,CanSupplyConfigured:false},"cold medicine owner3 lifetime exhausted remains");
 File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{Result="PASS",Checks=checks,Catalog=46,World=56,WeaponOwner=5,MedicineOwner=3,Source=sourceSha,Damage=cast.RootImpact.Trace.Damage,MedicineBefore=beforeHp,MedicineAfter=expected,FinalHp=finalHp,FinalMp=finalMp,NextInstance=13,GuiTested=false},new JsonSerializerOptions{WriteIndented=true}));
 Console.WriteLine("FINALPASS RootCurrent "+checks+" current46/world56 sourceV3 owner5 medicine3 actual TCP and direct Store boundaries; no GUI claim");
}
finally{AppDomain.CurrentDomain.FirstChanceException-=observe;client.Dispose();wire?.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
