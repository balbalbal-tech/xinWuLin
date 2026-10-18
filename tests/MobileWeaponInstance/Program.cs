using System.Text.Json;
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
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatMedicine:true,enableCombatHpMedicine:true,enableIronSpear:true,enableWeaponSupply:true,enableWeaponInstance:true);
BusinessServer NewHost(bool instance=true)=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatMedicine:true,EnableCombatHpMedicine:true,EnableIronSpear:true,EnableWeaponSupply:true,EnableWeaponInstance:instance)),clock);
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
void Reject(Action action,string code,string label){bool caught=false;try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){caught=e.Message==code;}Check(caught,label);}
OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(JsonSerializer.Serialize(host.Store.State,BusinessStore.Json),BusinessStore.Json)!;
void DisposeHost()
{try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}catch(InvalidOperationException e)when(host.UnpublishedRecoveryRequired&&e.Message=="ordinary_unpublished_snapshot_shutdown"){Console.WriteLine("EXPECTED unpublished snapshot shutdown");}}
T Other<T>(MobileBootstrapClient other,ushort opcode,Versioned request)where T:Versioned
{
 string id=other.SendControl(opcode,request);T? reply=null;long end=Environment.TickCount64+15000;
 while(reply is null){clock.Advance(56);host.PollMobileBootstrapOnce();other.Pump();client.Pump();while(other.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)reply=(T)r.Value;if(Environment.TickCount64>end)throw new TimeoutException("other:"+other.Failure);Thread.Yield();}return reply;
}
string Ledger()=>JsonSerializer.Serialize(host.Store.State.MobileWeaponInstances,BusinessStore.Json);
string Resources(){var r=host.Store.State.MobileMetricRecords[character].Resources;return JsonSerializer.Serialize(new{r.Hp,r.MaxHp,r.Mp,r.MaxMp,r.Third,r.MaxThird});}
void ReadReject(OnlineState state,bool enabled,string error,string label)
{
 string audit=Path.Combine(output,"audit-"+label);Directory.CreateDirectory(audit);string file=Path.Combine(audit,"business-world.json");
 byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json);File.WriteAllBytes(file,bytes);
 Reject(()=>{using var refused=new BusinessStore(audit,weaponSupplyEnabled:true,weaponInstanceEnabled:enabled);},error,label);
 Check(File.ReadAllBytes(file).SequenceEqual(bytes),label+" leaves save bytes unchanged");
}
try
{
 Check(!new MobileBootstrapOptions(projection).EnableWeaponInstance,"server new capability default false");
 Check(!System.Text.Encoding.UTF8.GetString(WireJson.Encode(new AuthRequest())).Contains("WeaponInstance",StringComparison.OrdinalIgnoreCase),"old auth absent capability");
 Check(!MobileWeaponInstanceLaunchOptions.Parse([],true),"client flag absent false");
 Reject(()=>MobileWeaponInstanceLaunchOptions.Parse(["--mobile-weapon-instance","true"],false),"mobile_weapon_instance_requires_weapon_supply","client dependency");
 Reject(()=>MobileWeaponInstanceLaunchOptions.Parse(["--mobile-weapon-instance","TRUE"],true),"mobile_weapon_instance_boolean_required","client strict bool");
 Reject(()=>MobileWeaponInstancePolicy.TimeSeconds(-1),"mobile_weapon_instance_time_domain","negative epoch rejected");
 Reject(()=>MobileWeaponInstancePolicy.TimeSeconds(((long)uint.MaxValue+1)*1000),"mobile_weapon_instance_time_domain","time does not wrap");
 Check(MobileWeaponInstancePolicy.TimeSeconds((long)uint.MaxValue*1000+999)==uint.MaxValue,"last native second represented");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.WeaponInstanceAccepted&&auth.WeaponSupplyAcceptedVersion==MobileWeaponSupplyCatalog.Version,"paired supply plus instance auth");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="实例持久甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"fresh actual role");character=created.CharacterId;
 Check(host.Store.State.MobileWeaponInstances is null,"no instance until a real claim");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"select");Enter();
 Check(client.EquipmentState!.Items.Count==6,"original six in actual82");
 string originalItems=JsonSerializer.Serialize(host.Store.State.MobileEquipmentPreviews[character].Items),resources=Resources();
 WalkTo(74.4160003662f,79.4822998047f);
 Spear(client.TryRequestIronSpearState,"state");Spear(client.TryOpenIronSpear,"actual elder contact");Spear(client.TryClaimIronSpear,"actual default spear claim");
 var spear=MobileIronSpearPolicy.Find(host.Store.State,character)!;var instance=host.Store.State.MobileWeaponInstances![spear.Guid];
 Check(instance.Guid==spear.Guid&&instance.Serial==spear.Serial&&instance.Grant==spear.Grant&&instance.Particular==97&&instance.Detail==6,"same actual identity and receipt");
 Check(instance.CreationTime==MobileWeaponInstancePolicy.TimeSeconds(spear.Grant.AcceptedMs)&&instance.MaximumDurability==70&&instance.CurrentDurability==70,"explicit server time and template durability");
 MobileWeaponInstancePolicy.Validate(host.Store.State);Check(true,"real random seed cold arithmetic validated");
 string one=Ledger();Check(!client.TryClaimIronSpear()&&Ledger()==one,"duplicate claim cannot reroll committed input");
 var replay=Clone();Reject(()=>MobileWeaponInstancePolicy.StageClaim(replay,character,1006,spear.Grant,new(instance.ItemSeed,instance.CreationTime)),"mobile_weapon_instance_already_owned","committed policy replay cannot replace input");
 Check(Ledger()==one,"replay leaves authoritative seed and receipt exact");
 var equipment=client.EquipmentState!;int beforeEquip=client.ObservedOpcodes.Count;
 Check(client.RequestEquipment(equipment,equipment.Items.Single(i=>i.TypeId==1006)),"actual98 spear equip");Until(()=>!equipment.Busy,"106/99/417");Fence();
 Check(client.ObservedOpcodes.Skip(beforeEquip).Where(x=>x is 106 or 99 or 417).SequenceEqual(new ushort[]{106,99,417})&&Ledger()==one,"equip preserves source instances and real packet order");
 Check(Resources()==resources&&JsonSerializer.Serialize(host.Store.State.MobileEquipmentPreviews[character].Items)==originalItems,"no resource or original six mutation");
 Spear(client.TryOpenIronSpear,"bow contact before fault");int creates=client.ObservedOpcodes.Count(x=>x==102);
 bool beforeReached=false;string beforeStack="";host.Store.BeforeReplace=()=>{if(!host.Store.HasPreparedWholeHold)return;beforeReached=true;beforeStack=Environment.StackTrace;host.Store.BeforeReplace=null;throw new IOException("injected_before_instance_claim_replace");};
 Check(client.TryClaimWeaponSupply(1008),"real bow claim enters before-replace fault");Until(()=>client.IronSpear.State==MobileIronSpearLoadState.Error,"failed claim reply");host.Store.BeforeReplace=null;
 Check(beforeReached&&beforeStack.Contains("CommitMobileEquipmentExchange",StringComparison.Ordinal),"fault reached actual combined grant transaction");
 Check(client.IronSpear.Error=="injected_before_instance_claim_replace"&&host.Store.State.MobileWeaponSupplies is null&&Ledger()==one&&client.ObservedOpcodes.Count(x=>x==102)==creates,"pre-replace fault commits neither item nor instance nor102");
 Spear(client.TryRequestIronSpearState,"state after uncommitted fault");Spear(client.TryOpenIronSpear,"new bow contact");
 host.Store.AfterWholeTransitionReplace=()=>throw new IOException("injected_after_instance_claim_replace");
 Check(client.TryClaimWeaponSupply(1008),"real bow claim enters after-replace fault");Until(()=>host.Store.WholeTransitionUnpublished,"unpublished whole state");
 Check(host.Store.State.MobileWeaponSupplies is null&&Ledger()==one&&client.ObservedOpcodes.Count(x=>x==102)==creates,"post-replace fault publishes neither item nor instance nor102");
 var disk=JsonSerializer.Deserialize<OnlineState>(File.ReadAllText(Path.Combine(save,"business-world.json")),BusinessStore.Json)!;
 Check(disk.MobileWeaponInstances!.Count==2&&MobileWeaponSupplyPolicy.Find(disk,character,1008) is not null,"durable replacement contains both grant and instance");
 MobileWeaponInstancePolicy.Validate(disk);string durable=JsonSerializer.Serialize(disk.MobileWeaponInstances,BusinessStore.Json);
 client.Disconnect();DisposeHost();Reject(()=>NewHost(false),"mobile_weapon_instance_capability_required_for_save","off host refuses instance save");
 host=NewHost();Check(Ledger()==durable,"cold recovery keeps exact seed/time/pairs and grant");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"cold TCP");
 Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).WeaponInstanceAccepted,"cold paired auth");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"cold selection");Enter();Spear(client.TryRequestIronSpearState,"cold supply view");
 Check(client.EquipmentState!.Items.Count==8&&client.EquipmentState.Items.Single(i=>i.TypeId==1006).Storage==0&&Ledger()==durable,"cold82 restores both actual items without resampling");
 var oldAppearance=Clone();oldAppearance.MobileWeaponInstances=null;
 ReadReject(oldAppearance,true,"mobile_weapon_instance_fresh_supply_save_required","old-appearance-not-backfilled");
 var missing=Clone();missing.MobileWeaponInstances!.Remove(spear.Guid);ReadReject(missing,true,"mobile_weapon_instance_membership","missing-instance");
 var badPair=Clone();badPair.MobileWeaponInstances![spear.Guid]=instance with{PhysicalPacked=instance.PhysicalPacked+1};ReadReject(badPair,true,"mobile_weapon_instance_rebuild_mismatch","wrong-generated-pair");
 var badOwner=Clone();badOwner.MobileWeaponInstances![spear.Guid]=instance with{Serial=instance.Serial+1};ReadReject(badOwner,true,"mobile_weapon_instance_identity_or_source","wrong-serial");
 var unknown=Clone();unknown.MobileWeaponInstances![spear.Guid]=instance with{Version=2};ReadReject(unknown,true,"mobile_weapon_instance_identity_or_source","unknown-policy-version");
 // Explicit zero is valid source input; a missing required field is not zero.
 var zero=Clone();var t=MobileWeaponInstancePolicy.Resolve(1006);var generated=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(t.Fields,0,instance.CreationTime);
 zero.MobileWeaponInstances![spear.Guid]=instance with{ItemSeed=0,PhysicalPacked=generated.PhysicalPacked,MagicPacked=generated.MagicPacked,Series=generated.Series};
 MobileWeaponInstancePolicy.Validate(zero);Check(true,"explicit seed0 valid without fallback");
 string json=JsonSerializer.Serialize(instance,BusinessStore.Json);var node=System.Text.Json.Nodes.JsonNode.Parse(json)!.AsObject();node.Remove("ItemSeed");bool required=false;
 try{_=JsonSerializer.Deserialize<StoredMobileWeaponInstance>(node.ToJsonString(),BusinessStore.Json);}catch(JsonException){required=true;}Check(required,"missing seed rejected rather than default zero");
 using(var old=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatMedicine:true,enableCombatHpMedicine:true,enableIronSpear:true,enableWeaponSupply:true))
 {
  Check(old.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old supply peer TCP");
  var oldAuth=Other<AuthResult>(old,Op.AuthRegister,new AuthRequest{Username="old"+Guid.NewGuid().ToString("N")[..12],Password=password});Check(oldAuth.Success&&!oldAuth.WeaponInstanceAccepted,"no inferred instance capability");
  var role=Other<AdventureCreateResult>(old,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="实例持久乙",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
  var denied=Other<ActionResult>(old,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=role.CharacterId});Check(!denied.Success&&denied.Error=="mobile_weapon_instance_capability_required"&&!old.ObservedOpcodes.Contains((ushort)82),"old peer rejected before82");
 }
 Check(Ledger()==durable,"all cold reads and rejection cases leave committed instances exact");
 Console.WriteLine($"FINALPASS {checks} actual weapon-instance atomic claim and cold reconstruction checks; fixed damage unchanged");
}
finally{client.Disconnect();DisposeHost();}
