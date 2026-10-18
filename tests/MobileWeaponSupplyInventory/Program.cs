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
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatMedicine:true,enableCombatHpMedicine:true,enableIronSpear:true,enableWeaponSupply:true);
BusinessServer NewHost(bool supply=true)=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatMedicine:true,EnableCombatHpMedicine:true,EnableIronSpear:true,EnableWeaponSupply:supply)),clock);
var host=NewHost();
MobileBootstrapClient? observer=null;
string username="practice"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
void Until(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();observer?.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Yield();}}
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
void Story(Func<bool> request,ushort op){Check(request(),"actual261 request");Until(()=>client.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"2107");Check(client.Starter261.Reply is{Accepted:true,Saved:true} r&&r.RequestOpcode==op,"actual261 saved");}
void Practice(Func<bool> request,string label){Check(request(),label+" submitted");Until(()=>client.CombatPractice.State is MobileCombatPracticeLoadState.Ready or MobileCombatPracticeLoadState.Error,"practice response");Check(client.CombatPractice.State==MobileCombatPracticeLoadState.Ready&&client.CombatPractice.Lesson is{Saved:true},label+" saved:"+client.CombatPractice.Error);}
void Medicine(Func<bool> request,string label){Check(request(),label+" submitted");Until(()=>client.Medicine.State is MobileMedicineLoadState.Ready or MobileMedicineLoadState.Error,"medicine response:"+label);Check(client.Medicine.State==MobileMedicineLoadState.Ready&&client.Medicine.Value is{Saved:true},label+" saved:"+client.Medicine.Error);}
void Spear(Func<bool> request,string label){Check(request(),label+" submitted");Until(()=>client.IronSpear.State is MobileIronSpearLoadState.Ready or MobileIronSpearLoadState.Error,"iron spear response:"+label);Check(client.IronSpear.State==MobileIronSpearLoadState.Ready&&client.IronSpear.Value is{Saved:true},label+" saved:"+client.IronSpear.Error);}
void Reject(Action action,string code,string label){bool caught=false;try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){caught=e.Message==code;}Check(caught,label);}
string CombatAndMedicine(){var m=host.Store.State.MobileMetricRecords[character];return JsonSerializer.Serialize(new{m.Medicine,m.HpMedicine,m.PracticeSkill,m.Resources.Hp,m.Resources.MaxHp,m.Resources.Mp,m.Resources.MaxMp,m.Resources.Third,m.Resources.MaxThird});}
OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(JsonSerializer.Serialize(host.Store.State,BusinessStore.Json),BusinessStore.Json)!;
void DisposeHost()
{try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}catch(InvalidOperationException e)when(host.UnpublishedRecoveryRequired&&e.Message=="ordinary_unpublished_snapshot_shutdown"){Console.WriteLine("EXPECTED unpublished snapshot shutdown");}}
void Equip(uint type)
{
 var state=client.EquipmentState!;int start=client.ObservedOpcodes.Count;
 Check(client.RequestEquipment(state,state.Items.Single(x=>x.TypeId==type)),"actual98/100 type"+type);
 Until(()=>!state.Busy,"real106 ACK417");Fence();
 var events=client.ObservedOpcodes.Skip(start).Where(x=>x is 106 or 99 or 101 or 417).ToArray();
 Check(events.Length==3&&events[0]==106&&events[1] is 99 or 101&&events[2]==417,"strict106 ACK417 order");
 Check(state.Items.Count==8&&state.Items.Where(x=>x.Storage==1).All(x=>x.Slot is not(6 or 7)),"combined eight and reserved slots");
 MobileIronSpearPolicy.Validate(host.Store.State);MobileWeaponSupplyPolicy.Validate(host.Store.State);
}
T Other<T>(MobileBootstrapClient other,ushort opcode,Versioned request)where T:Versioned
{
 string id=other.SendControl(opcode,request);T? reply=null;long end=Environment.TickCount64+15000;
 while(reply is null){clock.Advance(56);host.PollMobileBootstrapOnce();other.Pump();client.Pump();while(other.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)reply=(T)r.Value;if(Environment.TickCount64>end)throw new TimeoutException("other:"+other.Failure);Thread.Yield();}return reply;
}
try
{
 Check(!new MobileBootstrapOptions(projection).EnableWeaponSupply,"server catalog option default false");
 Check(!System.Text.Encoding.UTF8.GetString(WireJson.Encode(new AuthRequest())).Contains("WeaponSupply",StringComparison.OrdinalIgnoreCase),"old auth omits catalog version0");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual local TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.IronSpearAccepted&&auth.WeaponSupplyAcceptedVersion==MobileWeaponSupplyCatalog.Version,"explicit paired auth");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="弓补给甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(host.Store.State.MobileIronSpears is null&&host.Store.State.MobileWeaponSupplies is null,"enabling capability creates no saved receipt");
 // Separate controlled copies only: the actual constructor must reject an
 // out-of-domain whole save before rewriting any byte, not just a GUID helper.
 foreach(bool badOwner in new[]{false,true})
 {
  var invalid=Clone();if(badOwner)invalid.Characters[MobileWeaponSupplyCatalog.CharacterLimitExclusive]=invalid.Characters[character];else invalid.NextCharacterId=MobileWeaponSupplyCatalog.CharacterLimitExclusive+1;
  string audit=Path.Combine(output,badOwner?"read-reject-owner":"read-reject-next");Directory.CreateDirectory(audit);
  string file=Path.Combine(audit,"business-world.json");byte[] before=JsonSerializer.SerializeToUtf8Bytes(invalid,BusinessStore.Json);File.WriteAllBytes(file,before);
  Reject(()=>{using var refused=new BusinessStore(audit,weaponSupplyEnabled:true);},"mobile_weapon_supply_character_domain",badOwner?"actual whole-save owner domain preflight":"actual whole-save next domain preflight");
  Check(File.ReadAllBytes(file).SequenceEqual(before),"domain rejection leaves original save bytes unchanged");
 }

 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual selection");Enter();
 Check(client.EquipmentState!.Items.Count==6,"initial82 unchanged six");
 string originalItems=JsonSerializer.Serialize(host.Store.State.MobileEquipmentPreviews[character].Items);
 WalkTo(74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(host.Store.State.AdventurePlayers[character].Experience==10,"earned original261 EXP10");Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"level2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var timerDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<timerDue)clock.SetUtc(timerDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState,"practice state");Practice(client.TryOpenCombatPractice,"practice open");Practice(client.TryLearnCombatPractice,"practice learn");
 Medicine(client.TryRequestMedicineState,"medicine state");Medicine(client.TryOpenMedicine,"HP contact");Medicine(client.TryClaimHpMedicine,"HP before spear");
 Spear(client.TryRequestIronSpearState,"iron state");Spear(client.TryOpenIronSpear,"actual teacher contact");
 int createdBefore=client.ObservedOpcodes.Count(x=>x==102);
 Spear(()=>client.TryClaimWeaponSupply(1008),"explicit catalog bow claim before spear");
 var bow=MobileWeaponSupplyPolicy.Find(host.Store.State,character,1008)!;
 Check(bow.Ordinal==1&&bow.Guid==MobileWeaponSupplyCatalog.WireGuid(character,1)&&bow.Serial==bow.Guid&&bow.BagSlot==8,"fixed ordinal1 and independent bow GUID/cell8");
 Check(client.ObservedOpcodes.Count(x=>x==102)==createdBefore+1&&client.EquipmentState.Items.Count==7&&client.EquipmentState.Items.Single(x=>x.TypeId==1008).Slot==8,"real102 creates only admitted bow");
 Check(!client.TryClaimWeaponSupply(1008),"claimed bow cannot resubmit");
 Spear(client.TryOpenIronSpear,"new contact for legacy request");Spear(client.TryClaimIronSpear,"absent requested type still claims published spear");
 var spear=MobileIronSpearPolicy.Find(host.Store.State,character)!;
 Check(spear.Guid==(0x40000000u|character)&&spear.Serial==spear.Guid&&spear.BagSlot==9&&spear.Revision==1,"published spear identity unchanged and combined freecell9");
 Check(client.ObservedOpcodes.Count(x=>x==102)==createdBefore+2&&client.EquipmentState.Items.Count==8,"exactly two actual102 supply creates");
 var duplicate=Clone();Reject(()=>MobileWeaponSupplyPolicy.StageClaim(duplicate,character,spear.Generation,1008,bow.Grant),"mobile_weapon_supply_already_owned","duplicate bow owner rejected");
 Medicine(client.TryOpenMedicine,"MP contact");Medicine(client.TryClaimMedicine,"MP after both weapons");
 Check(client.Medicine.Item is{Storage:1,Slot:6,Count:99}&&client.Medicine.HpItem is{Storage:1,Slot:7,Count:99},"both medicines retain real6/7 across new claims");
 Check(!MobileMedicineInventoryPolicy.GuidAvailable(host.Store.State,bow.Guid)&&!MobileIronSpearPolicy.GuidAvailable(host.Store.State,bow.Guid),"both published allocators see new bow GUID");
 var collision=Clone();collision.MobileEquipmentPreviews[character].Items[0]=collision.MobileEquipmentPreviews[character].Items[0] with{SerialNumber=bow.Guid};
 Reject(()=>MobileWeaponSupplyPolicy.ValidateWireIdentifiers(collision),"mobile_weapon_supply_wire_collision","new global validation sees preview Serial overlap");
 var initialBody=new HeroCreateBody{Player=new(){VisibleEquipment=MobileIronSpearPolicy.Equipped(host.Store.State,character)},Hero=new(){Inventory=new(){BagCapacity=64,Bag=MobileIronSpearPolicy.Bag(host.Store.State,character),Equipment=MobileIronSpearPolicy.Equipped(host.Store.State,character)}}};
 Reject(()=>new MobileEquipmentState(ObjGuid.Create(character,11),initialBody,allowIronSpear:true),"equipment_item_domain","published spear-only peer does not admit bow");
 var admitted=new MobileEquipmentState(ObjGuid.Create(character,11),initialBody,allowIronSpear:true,allowWeaponSupply:true);Check(admitted.Items.Count==8,"negotiated exact eight domain");
 var wrong=MobileWeaponSupplyPolicy.Prop(character,bow);wrong.Guid++;
 Reject(()=>admitted.ApplyCreate(new(1,new(){Slot=10,Item=wrong})),"equipment_weapon_supply_identity","wrong catalog GUID rejected");
 string medicine=CombatAndMedicine();
 Equip(1001);Equip(1008);
 Check(client.EquipmentState.Items.Single(x=>x.TypeId==1001).Slot==8&&client.EquipmentState.Items.Single(x=>x.TypeId==1008).Storage==0,"bow swaps legacy item into exact vacated cell8");
 Equip(1006);Check(client.EquipmentState.Items.Single(x=>x.TypeId==1008) is{Storage:1,Slot:9}&&client.EquipmentState.Items.Single(x=>x.TypeId==1006).Storage==0,"shared swapper exchanges both sidecar types");
 Equip(1010);Check(client.EquipmentState.Items.Single(x=>x.TypeId==1006) is{Storage:1,Slot:1},"legacy weapon displaces spear consistently");
 Equip(1008);Equip(1008);Check(client.EquipmentState.Items.Single(x=>x.TypeId==1008).Storage==1,"bow unequip actual empty cell");Equip(1008);
 Check(JsonSerializer.Serialize(host.Store.State.MobileEquipmentPreviews[character].Items)==originalItems,"all original six hash identities unchanged");
 Check(CombatAndMedicine()==medicine,"swaps do not change medicines or combat resources");
 var rejectedSlot=Clone();Reject(()=>MobileIronSpearPolicy.StageSwap(rejectedSlot,character,10,6,false),"mobile_equipment_target_bag","reserved MP cell rejected");
 rejectedSlot=Clone();Reject(()=>MobileIronSpearPolicy.StageSwap(rejectedSlot,character,10,7,false),"mobile_equipment_target_bag","reserved HP cell rejected");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");client.Disconnect();DisposeHost();
 Reject(()=>NewHost(false),"mobile_weapon_supply_capability_required_for_save","saved catalog fails closed in off profile");
 host=NewHost();host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"cold TCP");
 Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).IronSpearAccepted,"cold paired auth");Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"cold selection");Enter();
 Spear(client.TryRequestIronSpearState,"cold exact saved state");Check(client.EquipmentState!.Items.Count==8&&client.EquipmentState.Items.Single(x=>x.TypeId==1008).Storage==0,"cold82 restores held bow with matching appearance417 view");
 using(var old=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatMedicine:true,enableCombatHpMedicine:true,enableIronSpear:true))
 {
  Check(old.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old peer TCP");
  var oldAuth=Other<AuthResult>(old,Op.AuthRegister,new AuthRequest{Username="old"+Guid.NewGuid().ToString("N")[..12],Password=password});Check(oldAuth.Success&&oldAuth.IronSpearAccepted&&oldAuth.WeaponSupplyAcceptedVersion==0,"old peer no inferred capability");
  var oldRole=Other<AdventureCreateResult>(old,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="弓补给乙",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
  var denied=Other<ActionResult>(old,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=oldRole.CharacterId});Check(!denied.Success&&denied.Error=="mobile_weapon_supply_capability_required"&&!old.ObservedOpcodes.Contains((ushort)82),"old peer rejected before82");
 }
 observer=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatMedicine:true,enableCombatHpMedicine:true,enableIronSpear:true,enableWeaponSupply:true);
 Check(observer.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"new observer TCP");
 Check(Other<AuthResult>(observer,Op.AuthRegister,new AuthRequest{Username="view"+Guid.NewGuid().ToString("N")[..12],Password=password}).IronSpearAccepted,"observer negotiated spear domain");
 var observedRole=Other<AdventureCreateResult>(observer,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="弓补给丙",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(Other<ActionResult>(observer,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=observedRole.CharacterId}).Success,"observer selected");
 Until(()=>observer.Phase==MobileBootstrapPhase.Loading,"observer44");Check(observer.CompleteMapLoad(observer.ScopeEpoch),"observer45");
 Until(()=>observer.Phase==MobileBootstrapPhase.InMap&&observer.RemotePlayerScope?.Registry.FindController(ObjGuid.Create(character,11)) is not null,"observer real remote82");
 var remote=observer.RemotePlayerScope!.Registry.FindController(ObjGuid.Create(character,11))!;
 Check(((PlayerCreateBody)remote.Snapshot().Body).Player.VisibleEquipment.Any(x=>x.Item.TypeId==1008),"initial remote82 includes held bow");
 Equip(1006);Until(()=>((PlayerCreateBody)remote.Snapshot().Body).Player.VisibleEquipment.Any(x=>x.Item.TypeId==1006),"remote417 published spear");
 Equip(1008);Until(()=>((PlayerCreateBody)remote.Snapshot().Body).Player.VisibleEquipment.Any(x=>x.Item.TypeId==1008),"remote417 catalog bow");
 Check(observer.ObservedOpcodes.Count(x=>x==417)>=2,"same-map exact observer received real417 for both swaps");
 // Actual replace fault after a legal bow-to-spear exchange. No synthetic player/item seed.
 int beforeFault=client.ObservedOpcodes.Count;string beforePreview=JsonSerializer.Serialize(host.Store.State.MobileEquipmentPreviews[character]);string beforeSpear=JsonSerializer.Serialize(MobileIronSpearPolicy.Find(host.Store.State,character));string beforeSupply=JsonSerializer.Serialize(MobileWeaponSupplyPolicy.Find(host.Store.State,character));
 host.Store.AfterWholeTransitionReplace=()=>throw new IOException("injected_after_combined_weapon_whole_replace");
 var equipment=client.EquipmentState!;Check(client.RequestEquipment(equipment,equipment.Items.Single(x=>x.TypeId==1006)),"actual98 reaches injected replace fault");
 Until(()=>host.Store.WholeTransitionUnpublished,"whole replacement recovery latched");
 Check(JsonSerializer.Serialize(host.Store.State.MobileEquipmentPreviews[character])==beforePreview&&JsonSerializer.Serialize(MobileIronSpearPolicy.Find(host.Store.State,character))==beforeSpear&&JsonSerializer.Serialize(MobileWeaponSupplyPolicy.Find(host.Store.State,character))==beforeSupply,"fault publishes none of three sections into live memory");
 Check(!client.ObservedOpcodes.Skip(beforeFault).Any(x=>x is 106 or 99 or 417),"fault no success mutation ACK or appearance");
 client.Disconnect();DisposeHost();host=NewHost();
 Check(MobileIronSpearPolicy.Find(host.Store.State,character) is{BagSlot:-1}&&MobileWeaponSupplyPolicy.Find(host.Store.State,character,1008) is{BagSlot:>=0}&&MobileIronSpearPolicy.Equipped(host.Store.State,character).Any(x=>x.Item.TypeId==1006),"cold recovery loads all combined swap sections consistently");
 Check(JsonSerializer.Serialize(host.Store.State.MobileEquipmentPreviews[character].Items)==originalItems,"fault cold recovery retains exact original six identities");
 Console.WriteLine($"FINALPASS {checks} bounded weapon-catalog capability claim shared atomic exchange cold recovery checks; no visual assertion");
}
finally{observer?.Dispose();client.Disconnect();DisposeHost();}
