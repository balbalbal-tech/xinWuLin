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
 Check(MobileWeaponSupplyCatalog.Version==6&&MobileWeaponSupplyCatalog.StorageVersion==1&&MobileWeaponSupplyCatalog.Entries.Count==8,"wire6 storage1 eight persistent ordinals");
 Check(Enumerable.Range(1,8).All(o=>MobileWeaponSupplyCatalog.WireGuid(1,o)==(0x70000001u|((uint)o<<24))),"old partitions retained and ordinal7/8 unique");
 foreach(var (entry,appearance,third,model,resource,durability,physical,magic,icon,key,x,y,w,h,left,top,right,bottom,stand,run) in new[]{
  (MobileWeaponSupplyCatalog.BlackIronClaw,CombatTestEquipmentAppearance.BlackIronClaw,12,4218u,"wea_claw_3",70,(13,27),(17,33),30663,"UI_Item_1:wea_zhua_001a0",309,1619,80,86,18,19,22,15,"z_stand2_m1","z_walk_m1"),
  (MobileWeaponSupplyCatalog.NoviceDagger,CombatTestEquipmentAppearance.NoviceDagger,15,4542u,"wea_sword_23",50,(60,120),(0,0),30672,"UI_Item:wea_dagger_01aa0",124,124,120,118,0,0,0,2,"renxia_stand2_m1","renxia_walk_m1")})
 {
  bool claw=entry.Type==1013;
  Check(entry.Ordinal==(claw?7:8)&&entry.Type==(claw?1013u:1015u)&&entry.Genre==0&&entry.Detail==(claw?11:14)&&entry.Particular==(claw?1:10016),"exact source tuple ordinal "+entry.Ordinal);
  Check(!appearance.HasNoHandheldModel&&appearance.Model==model&&appearance.HandType==3&&appearance.Resource==resource&&appearance.SourceSockets.SequenceEqual(new[]{"$youshou","$zuoshou"})&&CombatTestEquipmentAppearance.Registered(appearance),"original mobile hand3 exact two sockets "+entry.Type);
  Check(OrdinaryPlayerEquipmentAppearance.Select([new(){Slot=10,Item=new(){TypeId=entry.Type,Count=1}}],true).Weapon==appearance&&OrdinaryPlayerEquipmentAppearance.Select([]).Weapon is null,"exact equipped projection and unequip "+entry.Type);
  var sprite=CombatTestItemIconCatalog.FindMobile(entry.Type);
  Check(sprite is not null&&sprite.IconId==icon&&sprite.IconKey==key&&sprite.X==x&&sprite.Y==y&&sprite.Width==w&&sprite.Height==h&&sprite.Left==left&&sprite.Top==top&&sprite.Right==right&&sprite.Bottom==bottom,"exact original icon bounds "+entry.Type);
  var idle=SourceEquippedLocomotion.Select(1,third,false);var walk=SourceEquippedLocomotion.Select(1,third,true,true);var running=SourceEquippedLocomotion.Select(1,third,true);
  Check(SourceEquippedLocomotion.ThirdClass(entry.Type)==third&&idle.SourceClip==stand&&idle.Index==10000+third*100&&walk.SourceClip=="z_move_m1"&&walk.Index==10002+third*100&&running.SourceClip==run&&running.Index==10003+third*100,"source original stand Walk2 run rows "+entry.Type);
  var template=MobileWeaponInstancePolicy.Resolve(entry.Type);
  Check(template.Ordinal==entry.Ordinal&&template.Genre==entry.Genre&&template.Detail==entry.Detail&&template.Particular==entry.Particular&&template.Fields.MaximumDurability==durability&&template.Fields.PhysicalPacked==GsFoundation.EquipmentAttackSource.EquipmentAttackSource.PackPair(new(physical.Item1,physical.Item2))&&template.Fields.MagicPacked==GsFoundation.EquipmentAttackSource.EquipmentAttackSource.PackPair(new(magic.Item1,magic.Item2)),"exact GS durability and attack fields; dagger50 differs from mobile70 "+entry.Type);
 }
 Check(MobileBootstrapClient.TestSupplyPlan(false,false,true,true).SequenceEqual(new[]{MobileTestSupplyKind.IronSpear,MobileTestSupplyKind.BambooBow,MobileTestSupplyKind.WaterFireStick,MobileTestSupplyKind.JudgePen,MobileTestSupplyKind.WillowDualBlade,MobileTestSupplyKind.FlyingFishHand,MobileTestSupplyKind.WillowDart,MobileTestSupplyKind.BlackIronClaw,MobileTestSupplyKind.NoviceDagger}),"same one-click coordinator extends by two source rows");
 host.StartAsync().GetAwaiter().GetResult();
 using(var old=new GameConnection())
 {
  Check(old.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old catalog5 real TCP");
  old.SendAsync(Op.AuthRegister,new AuthRequest{RequestId="catalog5",Username=username,Password=password,WeaponSupplyVersion=5}).GetAwaiter().GetResult();AuthResult? refusal=null;
  Until(()=>{while(old.Incoming.TryDequeue(out var packet))if(packet.Opcode==Op.AuthResult)refusal=packet.Json<AuthResult>();return refusal is not null;},"old catalog5 refusal");
  Check(refusal is {Success:false,Error:"mobile_weapon_supply_version"},"wire5 explicitly refused before unsupported item");
 }
 Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"current TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.WeaponInstanceAccepted&&auth.WeaponSupplyAcceptedVersion==6,"actual wire6 instance auth");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="爪匕首补给测试",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"fresh NEW practice role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"select");Enter();
 string oldSix=JsonSerializer.Serialize(host.Store.State.MobileEquipmentPreviews[character].Items),resources=Resources();
 WalkTo(74.4160003662f,79.4822998047f);Spear(client.TryRequestIronSpearState,"current supply");Spear(client.TryOpenIronSpear,"actual elder contact");Spear(()=>client.TryClaimWeaponSupply(1013),"ordinal7 black iron claw may be first claim");
 var hand=MobileWeaponSupplyPolicy.Find(host.Store.State,character,1013)!;var instance=host.Store.State.MobileWeaponInstances![hand.Guid];
 Check(hand.Ordinal==7&&hand.Guid==MobileWeaponSupplyCatalog.WireGuid(character,7)&&instance.Type==1013&&instance.Grant==hand.Grant&&instance.MaximumDurability==70&&MobileWeaponSupplyPolicy.Find(host.Store.State,character) is {Version:1,Items.Count:1},"first claw uses stable identity same storage1 and authoritative instance");
 string handBefore=JsonSerializer.Serialize(instance,BusinessStore.Json);
 Check(client.TryBeginTestSupply(),"existing weapon coordinator begins");Until(()=>{client.AdvanceTestSupply();return client.TestSupply.Status!=MobileTestPreparationStatus.Running;},"current nine weapons");
 Check(client.TestSupply.Status==MobileTestPreparationStatus.Completed&&client.TestSupply.Confirmed.Count==9&&client.TestSupply.Confirmed.Any(s=>s.StartsWith("黑铁爪已领，跳过")),"old services plus dagger complete and claw skips true prior grant: "+client.TestSupply.Error);
 Check(client.EquipmentState!.Items.Count==15&&new uint[]{1006,1008,1009,1011,1002,1005,1007,1013,1015}.All(type=>client.EquipmentState.Items.Count(i=>i.TypeId==type)==1)&&client.EquipmentState.Items.Where(i=>i.Storage==1).All(i=>i.Slot is not(6 or 7)),"fifteen actual equipment items and original medicine reserved cells");
 MobileWeaponSupplyPolicy.ValidateWireIdentifiers(host.Store.State);MobileWeaponInstancePolicy.Validate(host.Store.State);Check(true,"whole real identity set and all nine rebuilt instances valid");
 Check(JsonSerializer.Serialize(host.Store.State.MobileWeaponInstances![hand.Guid],BusinessStore.Json)==handBefore&&JsonSerializer.Serialize(host.Store.State.MobileEquipmentPreviews[character].Items)==oldSix&&Resources()==resources,"old six resources and first claw seed inputs unchanged");
 string granted=Ledger();int creates=client.ObservedOpcodes.Count(x=>x==102);
 Check(!client.TryClaimWeaponSupply(1013)&&Ledger()==granted&&client.ObservedOpcodes.Count(x=>x==102)==creates,"already claimed claw cannot issue or resample");
 var equipment=client.EquipmentState!;
 foreach(uint type in new uint[]{1013,1015})
 {
  int packets=client.ObservedOpcodes.Count;
  Check(client.RequestEquipment(equipment,equipment.Items.Single(i=>i.TypeId==type)),"actual98 original hand3 equip "+type);Until(()=>!equipment.Busy,"real equipment reply");Fence();
  Check(equipment.Items.Single(i=>i.TypeId==type) is {Storage:0,Slot:10}&&equipment.HasEquippedWeapon==true&&MobileEquipmentExchangePolicy.CurrentWeapon(host.Store.State,character)?.TypeId==type&&client.ObservedOpcodes.Skip(packets).Where(x=>x is 106 or 99 or 417).SequenceEqual(new ushort[]{106,99,417})&&Ledger()==granted,"real slot10 remains weapon for unchanged Basic gate and preserves instance "+type);
 }
 client.Disconnect();DisposeHost();host=NewHost();
 Check(Ledger()==granted&&MobileEquipmentExchangePolicy.CurrentWeapon(host.Store.State,character)?.TypeId==1015&&host.Store.State.MobileWeaponInstances![MobileWeaponSupplyPolicy.Find(host.Store.State,character,1015)!.Guid].MaximumDurability==50,"cold held dagger and all prior identities exact");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"cold TCP");Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"cold selection");Enter();Spear(client.TryRequestIronSpearState,"cold current catalog");
 Check(client.EquipmentState!.Items.Single(i=>i.TypeId==1015) is {Storage:0,Slot:10}&&client.IronSpear.Value!.Supplies!.Single(s=>s.Type==1015).Claimed&&Ledger()==granted,"cold82 plus2933 agree with persisted held dagger");
 Console.WriteLine($"FINALPASS {checks} bounded claw-dagger checks; NEW practice equipment admission, no original sect gate or new skill damage claim");
}
finally{client.Disconnect();DisposeHost();}
