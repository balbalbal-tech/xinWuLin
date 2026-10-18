using System.Text.Json;
using System.IO.Compression;
using System.Security.Cryptography;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length!=6)throw new ArgumentException("source maps fresh-output growth-root experience-root starter-root");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
Directory.CreateDirectory(output);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
int checks=0;long ms=0;uint character=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableIronSpear:true,enableWeaponSupply:true,enableWeaponInstance:true);
BusinessServer NewHost(bool instance=true)=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableIronSpear:true,EnableWeaponSupply:true,EnableWeaponInstance:instance)),clock);
var host=NewHost();

string username="practice"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
void Until(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Yield();}}
T Call<T>(ushort op,Versioned request)where T:Versioned{string id=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control");return value!;}
void Fence(){Until(()=>!client.NativeClock.Pending,"clock idle");long count=client.NativeClock.PongCount;ms+=1001;Until(()=>client.NativeClock.PongCount>count,"native3/4 FIFO");}
void Enter(){Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"82/56");client.RepeatedPath!.SetNavigation(NavigationMesh.Load(client.Presentation.Map!.InstanceGuid.MapId==8?west:east));Fence();}
void WalkTo(float x,float z,double trim=0)
{
 var path=client.RepeatedPath!;uint map=client.Presentation.Map!.InstanceGuid.MapId;var nav=NavigationMesh.Load(map==8?west:east);
 var start=path.Motion.Position;var route=(nav.FindPath(new(start.X,0,start.Z),nav.Closest(new(x,0,z)))??throw new Exception("actual navigation route missing")).ToList();
 double remaining=trim;while(remaining>0&&route.Count>0){var b=route[^1];var a=route.Count>1?route[^2]:new Vec3(start.X,0,start.Z);double n=Math.Sqrt(Math.Pow(b.X-a.X,2)+Math.Pow(b.Z-a.Z,2));if(n<=remaining){remaining-=n;route.RemoveAt(route.Count-1);continue;}float f=(float)((n-remaining)/n);route[^1]=new(a.X+(b.X-a.X)*f,0,a.Z+(b.Z-a.Z)*f);break;}
 foreach(var point in route){var current=path.Motion.Position;if(Math.Abs(current.X-point.X)<.001&&Math.Abs(current.Z-point.Z)<.001)continue;Check(client.RequestRepeatedPath(new(point.X,0,point.Z)),"actual47 route segment");Until(()=>client.MovementWritesCompleted,"47 writer completion");Fence();Until(()=>{client.AdvanceRepeated(.056);return !path.Motion.Moving&&client.MovementWritesCompleted;},"49 arrival");Fence();}
}
void Spear(Func<bool> request,string label){Check(request(),label+" submitted");Until(()=>client.IronSpear.State is MobileIronSpearLoadState.Ready or MobileIronSpearLoadState.Error,"iron spear response:"+label);Check(client.IronSpear.State==MobileIronSpearLoadState.Ready&&client.IronSpear.Value is{Saved:true},label+" saved:"+client.IronSpear.Error);}
void DisposeHost()
{try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}catch(InvalidOperationException e)when(host.UnpublishedRecoveryRequired&&e.Message=="ordinary_unpublished_snapshot_shutdown"){Console.WriteLine("EXPECTED unpublished snapshot shutdown");}}
string Ledger()=>JsonSerializer.Serialize(host.Store.State.MobileWeaponInstances,BusinessStore.Json);
string Resources(){var r=host.Store.State.MobileMetricRecords[character].Resources;return JsonSerializer.Serialize(new{r.Hp,r.MaxHp,r.Mp,r.MaxMp,r.Third,r.MaxThird});}

try
{
 var entry=MobileWeaponSupplyCatalog.WaterFireStick;var appearance=CombatTestEquipmentAppearance.WaterFireStick;
 Check(MobileWeaponSupplyCatalog.Version==6&&MobileWeaponSupplyCatalog.StorageVersion==1&&entry is {Ordinal:2,Type:1009,Genre:0,Detail:5,Particular:29,Name:"水火棍"}&&MobileWeaponSupplyCatalog.Entries.Count==8,"wire6 storage1 exact ordinal2 source tuple");
 Check(MobileWeaponSupplyCatalog.WireGuid(1,1)==0x71000001&&MobileWeaponSupplyCatalog.WireGuid(1,2)==0x72000001&&MobileWeaponSupplyCatalog.WireGuid(0x00ffffff,2)==0x72ffffff,"new partition distinct and old bow unchanged");
 Check(appearance is {UnityItem:1009,Model:4226,HandType:2,Resource:"wea_stick_4"}&&appearance.SourceSocket=="$youshou"&&CombatTestEquipmentAppearance.Registered(appearance),"exact source model and original right socket");
 var view=OrdinaryPlayerEquipmentAppearance.Select([new(){Slot=10,Item=new(){TypeId=1009,Count=1}}],true);
 Check(view.Weapon==appearance&&OrdinaryPlayerEquipmentAppearance.Select([]).Weapon is null&&OrdinaryPlayerEquipmentAppearance.Select([new(){Slot=10,Item=new(){TypeId=1009,Count=2}}]).Weapon is null,"real item projection and invalid quantity boundary");
 Check(CombatTestItemIconCatalog.FindMobile(1009) is {IconId:30649,IconKey:"UI_Item_1:wea_sta_003a0",X:1425,Y:354,Width:110,Height:116,Left:7,Top:1,Right:3,Bottom:3},"original atlas rectangle and padding");
 Check(SourceEquippedLocomotion.ThirdClass(1009)==6&&SourceEquippedLocomotion.Select(1,6,false).SourceClip=="gun_stand2_m1"&&SourceEquippedLocomotion.Select(1,6,true,true).SourceClip=="gun_move_m1"&&SourceEquippedLocomotion.Select(1,6,true).SourceClip=="gun_walk_m1"&&SourceEquippedLocomotion.Select(2,6,false).SourceClip=="","exact male0 2 3 states; female remains unverified");
 var bundlePath=Path.Combine(root,"client/LocomotionSource/stick-clips.json.gz");byte[] bytes=File.ReadAllBytes(bundlePath);
 using(var manifest=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"client/LocomotionSource/stick-manifest.json"))))
 using(var stream=new MemoryStream(bytes))using(var zip=new GZipStream(stream,CompressionMode.Decompress))using(var bundle=JsonDocument.Parse(zip))
 {
  var clips=bundle.RootElement.GetProperty("clips").EnumerateArray().ToArray();
  Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==manifest.RootElement.GetProperty("bundle").GetProperty("sha256").GetString()&&clips.Length==3,"exact deterministic three curve bundle");
  foreach(var (name,count,duration) in new[]{("gun_stand2_m1",129,2.8000002),("gun_move_m1",129,.9333334),("gun_walk_m1",123,.6333334)})
  {var clip=clips.Single(c=>c.GetProperty("name").GetString()==name);Check(clip.GetProperty("tracks").GetArrayLength()==count&&Math.Abs(clip.GetProperty("duration").GetDouble()-duration)<1e-9&&clip.GetProperty("rate").GetInt32()==30,name+" all original curves and extent retained");}
 }
 var template=MobileWeaponInstancePolicy.Resolve(1009);
 Check(template is {Ordinal:2,Genre:0,Detail:5,Particular:29}&&template.Fields.MaximumDurability==70&&template.Fields.PhysicalPacked==GsFoundation.EquipmentAttackSource.EquipmentAttackSource.PackPair(new(18,36)),"exact weapon table base values through existing instance producer");
 Check(MobileBootstrapClient.TestSupplyPlan(false,false,true,true).SequenceEqual(new[]{MobileTestSupplyKind.IronSpear,MobileTestSupplyKind.BambooBow,MobileTestSupplyKind.WaterFireStick,MobileTestSupplyKind.JudgePen,MobileTestSupplyKind.WillowDualBlade,MobileTestSupplyKind.FlyingFishHand,MobileTestSupplyKind.WillowDart,MobileTestSupplyKind.BlackIronClaw,MobileTestSupplyKind.NoviceDagger})&&MobileTestSupplyFeedback.AlreadyClaimed(MobileTestSupplyKind.WaterFireStick).StartsWith("水火棍已领，跳过"),"weapon-only one-click sequence and honest historical receipt");
 host.StartAsync().GetAwaiter().GetResult();
 using(var old=new GameConnection())
 {
  Check(old.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old catalog peer real TCP");
  old.SendAsync(Op.AuthRegister,new AuthRequest{RequestId="catalog1",Username=username,Password=password,WeaponSupplyVersion=1}).GetAwaiter().GetResult();AuthResult? refusal=null;
  Until(()=>{while(old.Incoming.TryDequeue(out var packet))if(packet.Opcode==Op.AuthResult)refusal=packet.Json<AuthResult>();return refusal is not null;},"old wire version refusal");
  Check(refusal is {Success:false,Error:"mobile_weapon_supply_version"}&&!old.Incoming.Any(p=>p.Opcode==82),"version1 peer explicitly refused before inventory");
 }
 Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"current TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.WeaponInstanceAccepted&&auth.WeaponSupplyAcceptedVersion==6,"actual exact wire6 plus instance negotiation");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="水火棍补给测试",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"fresh real role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"select");Enter();
 string oldSix=JsonSerializer.Serialize(host.Store.State.MobileEquipmentPreviews[character].Items),resources=Resources();
 WalkTo(74.4160003662f,79.4822998047f);Spear(client.TryRequestIronSpearState,"initial supply");Spear(client.TryOpenIronSpear,"actual contact");Spear(()=>client.TryClaimWeaponSupply(1008),"existing bow first");
 string bowRecord=JsonSerializer.Serialize(host.Store.State.MobileWeaponInstances![MobileWeaponSupplyCatalog.WireGuid(character,1)],BusinessStore.Json);
 Check(MobileWeaponSupplyPolicy.Find(host.Store.State,character) is {Version:1,Items.Count:1},"published bow remains storage version1 without migration");
 client.Disconnect();DisposeHost();host=NewHost();
 Check(JsonSerializer.Serialize(host.Store.State.MobileWeaponInstances![MobileWeaponSupplyCatalog.WireGuid(character,1)],BusinessStore.Json)==bowRecord&&MobileWeaponSupplyPolicy.Find(host.Store.State,character) is {Version:1,Items.Count:1},"cold old bow-only record retains exact seed time identity");
 Check(client.ConnectAsync("127.0.0.1",Start()).GetAwaiter().GetResult(),"cold bow TCP");
 Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).WeaponSupplyAcceptedVersion==6,"cold auth6");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"cold selection");Enter();
 Check(client.TryBeginTestSupply(),"current weapon-only coordinator begins");
 Until(()=>{client.AdvanceTestSupply();return client.TestSupply.Status!=MobileTestPreparationStatus.Running;},"four weapon supplies");
 Check(client.TestSupply.Status==MobileTestPreparationStatus.Completed&&client.TestSupply.Confirmed.Count==9&&client.TestSupply.Confirmed.Any(s=>s.StartsWith("竹木弓已领，跳过")),"bow skipped and spear stick acknowledged by actual existing services: "+client.TestSupply.Error);
 Check(client.EquipmentState!.Items.Count==15&&new uint[]{1006,1008,1009,1011,1002,1005,1007,1013,1015}.All(type=>client.EquipmentState.Items.Count(i=>i.TypeId==type)==1)&&client.EquipmentState.Items.Where(i=>i.Storage==1).All(i=>i.Slot is not(6 or 7)),"real inventory thirteen items with reserved medicine slots");
 var stick=MobileWeaponSupplyPolicy.Find(host.Store.State,character,1009)!;var instance=host.Store.State.MobileWeaponInstances![stick.Guid];
 Check(stick.Ordinal==2&&stick.Guid==MobileWeaponSupplyCatalog.WireGuid(character,2)&&instance.Type==1009&&instance.Grant==stick.Grant&&instance.MaximumDurability==70&&instance.CreationTime==MobileWeaponInstancePolicy.TimeSeconds(stick.Grant.AcceptedMs),"actual once grant identity and persisted instance inputs");
 MobileWeaponSupplyPolicy.ValidateWireIdentifiers(host.Store.State);MobileWeaponInstancePolicy.Validate(host.Store.State);Check(true,"all real GUID families and source rebuild validate together");
 Check(JsonSerializer.Serialize(host.Store.State.MobileWeaponInstances![MobileWeaponSupplyCatalog.WireGuid(character,1)],BusinessStore.Json)==bowRecord&&JsonSerializer.Serialize(host.Store.State.MobileEquipmentPreviews[character].Items)==oldSix&&Resources()==resources,"existing bow old six and vital resources unchanged");
 string granted=Ledger();int creates=client.ObservedOpcodes.Count(x=>x==102);
 Check(client.TryBeginTestSupply(),"explicit second request");Until(()=>{client.AdvanceTestSupply();return client.TestSupply.Status!=MobileTestPreparationStatus.Running;},"already claimed readings");
 Check(client.TestSupply.Status==MobileTestPreparationStatus.Completed&&client.TestSupply.Confirmed.All(x=>x.Contains("已领，跳过"))&&Ledger()==granted&&client.ObservedOpcodes.Count(x=>x==102)==creates,"repeat creates no item and cannot reroll any seed");
 var equipment=client.EquipmentState!;int packets=client.ObservedOpcodes.Count;
 Check(client.RequestEquipment(equipment,equipment.Items.Single(i=>i.TypeId==1009)),"actual98 stick equip");Until(()=>!equipment.Busy,"real equipment reply");Fence();
 Check(equipment.Items.Single(i=>i.TypeId==1009) is {Storage:0,Slot:10}&&client.ObservedOpcodes.Skip(packets).Where(x=>x is 106 or 99 or 417).SequenceEqual(new ushort[]{106,99,417})&&Ledger()==granted,"real slot10 equip and existing packet order preserve instance");
 client.Disconnect();DisposeHost();host=NewHost();
 Check(Ledger()==granted&&MobileEquipmentExchangePolicy.CurrentWeapon(host.Store.State,character)?.TypeId==1009,"cold stick keeps held location and exact instance ledger");
 Check(client.ConnectAsync("127.0.0.1",Start()).GetAwaiter().GetResult(),"cold equipped TCP");Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"cold held selection");Enter();Spear(client.TryRequestIronSpearState,"cold exact catalog");
 Check(client.EquipmentState!.Items.Single(i=>i.TypeId==1009) is {Storage:0,Slot:10}&&client.IronSpear.Value!.Supplies!.Single(s=>s.Type==1009).Claimed&&Ledger()==granted,"cold82 plus2933 agree with held saved1009");
 Console.WriteLine($"FINALPASS {checks} bounded water-fire stick checks; no skill cast damage or rendered-scene claim");
}
finally{client.Disconnect();DisposeHost();}
int Start(){host.StartAsync().GetAwaiter().GetResult();return host.Port;}
