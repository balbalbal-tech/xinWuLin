using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using GsFoundation.PlayerBaseAttributes;
using GsFoundation.EquipmentAttackSource;
using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost.ActiveSkills;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length is not(6 or 7))throw new ArgumentException("source maps fresh-output growth-root experience-root starter-root [prior-validated-equipment-save]");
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
MobileBootstrapClient NewClient(bool equipmentCombat)=>new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatDensity:true,enableCombatLuohanTiming:true,enableIronSpear:true,enableWeaponSupply:true,enableWeaponInstance:true,enableEquipmentCombat:equipmentCombat);
var client=NewClient(true);
BusinessServer NewHost()=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatDensity:true,EnableCombatLuohanTiming:true,EnableIronSpear:true,EnableWeaponSupply:true,EnableWeaponInstance:true,EnableEquipmentCombat:true)),clock);
var host=NewHost();
string username="practice"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
void Until(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Yield();}}
// Drain real TCP at the current controlled server time; do not advance gameplay merely to receive its packets.
void UntilTransport(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+client.CombatPractice.Error);Thread.Yield();}}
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
void Spear(Func<bool> request,string label){Check(request(),label+" submitted");Until(()=>client.IronSpear.State is MobileIronSpearLoadState.Ready or MobileIronSpearLoadState.Error,"supply response");Check(client.IronSpear.State==MobileIronSpearLoadState.Ready&&client.IronSpear.Value is{Saved:true},label+" saved:"+client.IronSpear.Error);}
void Equip(uint type){var equipment=client.EquipmentState!;int before=client.ObservedOpcodes.Count;Check(client.RequestEquipment(equipment,equipment.Items.Single(x=>x.TypeId==type)),"actual98 equip "+type);Until(()=>!equipment.Busy,"106/99/417");Fence();Check(client.ObservedOpcodes.Skip(before).Where(x=>x is 106 or 99 or 417).SequenceEqual(new ushort[]{106,99,417}),"real equipment packet FIFO "+type);}
MobileEquipmentInspection? Query(uint? expectedType,string label)
{
 // A frozen clock can still have accepted frames pending: source Breathe advances exactly one frame per poll.
 // Finish those original frames before measuring the read; never disable/normalize their idle persistence.
 var unsettled=host.MobileBootstrapDiagnostics;
 UntilTransport(()=>host.MobileBootstrapDiagnostics.Rejected>unsettled.Rejected,"original clock caught up before read");
 var framesBefore=host.MobileBootstrapDiagnostics;
 Console.WriteLine($"BASELINE_SETTLED {label}: accepted={unsettled.Accepted}->{framesBefore.Accepted}, rejected={unsettled.Rejected}->{framesBefore.Rejected}");
 string stateBefore=JsonSerializer.Serialize(host.Store.State,BusinessStore.Json);
 string diskBefore=File.ReadAllText(Path.Combine(save,"business-world.json"));
 Check(client.TryRequestEquipmentInspection(),label+" actual2430 submitted");
 Check(!client.TryRequestEquipmentInspection(),label+" repeat request not duplicated");
 UntilTransport(()=>client.CombatPractice.State is MobileCombatPracticeLoadState.Ready or MobileCombatPracticeLoadState.Error,"actual2431 inspection");
 string stateAfter=JsonSerializer.Serialize(host.Store.State,BusinessStore.Json);
 string diskAfter=File.ReadAllText(Path.Combine(save,"business-world.json"));
 var framesAfter=host.MobileBootstrapDiagnostics;
 string diagnostic=Path.Combine(output,"inspection-"+label.Replace(' ','-'));
 File.WriteAllText(diagnostic+"-state-before.json",stateBefore);File.WriteAllText(diagnostic+"-state-after.json",stateAfter);
 File.WriteAllText(diagnostic+"-disk-before.json",diskBefore);File.WriteAllText(diagnostic+"-disk-after.json",diskAfter);
 Console.WriteLine($"QUERY_DIAGNOSTIC {label}: accepted={framesBefore.Accepted}->{framesAfter.Accepted}, rejected={framesBefore.Rejected}->{framesAfter.Rejected}, stateEqual={stateBefore==stateAfter}, diskEqual={diskBefore==diskAfter}");
 Check(framesAfter.Accepted==framesBefore.Accepted,label+" no accepted gameplay frame inside frozen-time query");
 Check(stateAfter==stateBefore&&diskAfter==diskBefore,label+" read-only whole state and disk unchanged");
 var value=client.EquipmentInspection;
 var expected=MobileEquipmentCombatPolicy.InspectKnown(host.Store.State,character,clock.GetUtcNow().ToUnixTimeMilliseconds());
 Check(value==expected,label+" actual consumer equals shared authoritative projection");
 Check(expectedType is null?value is null:value is not null&&(value.Weapon?.Type??0)==expectedType,label+" Known or omitted current instance");
 if(value?.Weapon is {} weapon)
 {
  var item=host.Store.State.MobileWeaponInstances![weapon.Guid];
  var physical=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.DecodePair(item.PhysicalPacked);
  var magic=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.DecodePair(item.MagicPacked);
  Check(weapon.Serial==item.Serial&&weapon.Type==item.Type&&weapon.Durability==item.CurrentDurability&&
   weapon.Physical==new MobileEquipmentAttackRange(physical.Minimum,physical.Maximum)&&weapon.Magic==new MobileEquipmentAttackRange(magic.Minimum,magic.Maximum),label+" original persisted instance pair, not template");
 }
 Check(host.Store.State.MobileMetricRecords[character].PracticeSkill is null,label+" no learning, cast, sample or RNG created");
 Console.WriteLine("INSPECTION "+label+" "+JsonSerializer.Serialize(value));return value;
}
try
{
 if(args.Length==7)
 {
  string priorBytes=File.ReadAllText(args[6]);var prior=JsonSerializer.Deserialize<OnlineState>(priorBytes,BusinessStore.Json)!;
  string before=JsonSerializer.Serialize(prior,BusinessStore.Json);MobilePracticeSkillPolicy.Validate(prior);
  Check(JsonSerializer.Serialize(prior,BusinessStore.Json)==before&&File.ReadAllText(args[6])==priorBytes,"prior actual damage receipts replay through shared projection without mutation");
  Console.WriteLine("PRIOR_RECEIPT_SHA256 "+Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(priorBytes))).ToLowerInvariant());
 }
 else Console.WriteLine("SKIP prior damage receipt replay: optional supplied save absent; not counted as pass");
 Check(!Encoding.UTF8.GetString(WireJson.Encode(new OrdinaryCombatState())).Contains("equipmentInspection",StringComparison.OrdinalIgnoreCase),"legacy optional field absent, not zero-filled");
 Check(!MobileEquipmentInspectionText.Format(null).Contains("当前物攻：0"),"unknown formatting never fabricates zero attack");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual local TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.EquipmentCombatAccepted,"actual new profile capability");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="属性只读测试",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual select");Enter();
 Query(null,"level1 unknown");
 WalkTo(74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"level2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var timerDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<timerDue)clock.SetUtc(timerDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 var naked=Query(0,"naked")!;Check(naked.Physical==new MobileEquipmentAttackRange(5,5)&&naked.Magic==new MobileEquipmentAttackRange(10,10),"known five10 empty source projection");
 Spear(client.TryRequestIronSpearState,"supply state");Spear(client.TryOpenIronSpear,"contact spear");Spear(client.TryClaimIronSpear,"spear claim");Spear(client.TryOpenIronSpear,"contact bow");Spear(()=>client.TryClaimWeaponSupply(1008),"bow claim");
 Check(client.EquipmentInspection is null,"inventory addition retires prior inspection");
 Equip(1006);var spear=Query(1006,"iron spear")!;
 Check(spear.Physical!=naked.Physical&&spear.Magic==naked.Magic,"live physical changes and magic remains source Type1");
 Check(MobileEquipmentInspectionText.Format(spear).Contains("武器实例物攻："+spear.Weapon!.Physical.Minimum+"–"+spear.Weapon.Physical.Maximum),"formatter uses actual server pair");
 Equip(1008);Check(client.EquipmentInspection is null,"equip immediately retires prior projection");Query(1008,"bamboo bow");
 // The read is queued, then the local inventory revision changes before its response.
 Check(client.TryRequestEquipmentInspection(),"inflight read queued");Equip(1006);
 UntilTransport(()=>client.CombatPractice.State is MobileCombatPracticeLoadState.Ready or MobileCombatPracticeLoadState.Error,"inflight read reply");
 Check(client.EquipmentInspection is null,"late pre-swap response cannot restore old inspection");Query(1006,"refreshed spear");
 Check(client.TryRequestEquipmentInspection(),"dismissal read queued");client.DismissEquipmentInspection();
 UntilTransport(()=>client.CombatPractice.State is MobileCombatPracticeLoadState.Ready or MobileCombatPracticeLoadState.Error,"dismissed read reply");
 Check(client.EquipmentInspection is null,"dismissed response never restores display");
 Equip(1001);Query(null,"old appearance-only weapon unknown");Equip(1006);Query(1006,"before reconnect");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"real leave");client.Disconnect();Check(client.EquipmentInspection is null,"leave/connection retires display");
 Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual reconnect TCP");
 Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"actual reconnect login");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual reselect");Enter();
 Check(client.EquipmentInspection is null,"new scope does not resurrect cached values");Query(1006,"new scope fresh query");
 Console.WriteLine($"FINALPASS {checks} finite actual read-only inspection checks; no damage casts, RNG generation, original bag attribute encoding or visual validation");
}
finally{client.Disconnect();client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
