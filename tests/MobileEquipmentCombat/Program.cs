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
void Practice(Func<bool> request,string label){Check(request(),label+" submitted");Until(()=>client.CombatPractice.State is MobileCombatPracticeLoadState.Ready or MobileCombatPracticeLoadState.Error,"practice response");Check(client.CombatPractice.State==MobileCombatPracticeLoadState.Ready&&client.CombatPractice.Lesson is{Saved:true},label+" saved:"+client.CombatPractice.Error);}
StoredMobilePracticeSkill Skill()=>host.Store.State.MobileMetricRecords[character].PracticeSkill??throw new Exception("actual practice owner missing");
void Spear(Func<bool> request,string label){Check(request(),label+" submitted");Until(()=>client.IronSpear.State is MobileIronSpearLoadState.Ready or MobileIronSpearLoadState.Error,"supply response");Check(client.IronSpear.State==MobileIronSpearLoadState.Ready&&client.IronSpear.Value is{Saved:true},label+" saved:"+client.IronSpear.Error);}
void Equip(uint type){var equipment=client.EquipmentState!;int before=client.ObservedOpcodes.Count;Check(client.RequestEquipment(equipment,equipment.Items.Single(x=>x.TypeId==type)),"actual98 equip "+type);Until(()=>!equipment.Busy,"106/99/417");Fence();Check(client.ObservedOpcodes.Skip(before).Where(x=>x is 106 or 99 or 417).SequenceEqual(new ushort[]{106,99,417}),"real equipment packet FIFO "+type);}
void Reject(Action action,string code,string label){try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){Check(e.Message==code,label+":"+e.Message);return;}throw new Exception(label);}
OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(JsonSerializer.Serialize(host.Store.State,BusinessStore.Json),BusinessStore.Json)!;
void SourceBranches()
{
 byte[] table=Convert.FromBase64String(File.ReadAllText(Path.Combine(root,"server/GS/WalkStep/Resources/skills.gbk.base64")));
 Check(Convert.ToHexString(SHA256.HashData(table)).ToLowerInvariant()=="6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5","pinned full original skills bytes");
 Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var lines=Encoding.GetEncoding(936).GetString(table).Split('\n');var columns=lines[0].TrimEnd('\r').Split('\t');
 int id=Array.IndexOf(columns,"ID"),type=Array.IndexOf(columns,"Type"),damage=Array.IndexOf(columns,"DamageType");
 Check(id>=0&&type>=0&&damage>=0,"original header fields located by name");
 foreach(int skill in new[]{35,177,178}){var row=lines.Skip(1).Select(x=>x.TrimEnd('\r').Split('\t')).Single(x=>x.Length>damage&&x[id]==skill.ToString());Check(row[type]=="1"&&row[damage]=="1","original magic Type/DamageType "+skill);}
 var domain=ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
 var attributes=new ProjectedFiveAttributes(10,10,10,10,10);
 var naked=SourceAttack.Project(new(5,0,attributes,new(true,0,false,0,0,0,0,0),0),domain);
 foreach(var spec in new[]{(Detail:6,Maximum:30,Durability:70),(Detail:4,Maximum:24,Durability:50)})
 {
  var armed=SourceAttack.Project(new(5,0,attributes,new(true,1,true,spec.Detail,checked((ushort)spec.Durability),1,(spec.Maximum<<16)|10,0),0),domain);
  Check(naked.Magic==armed.Magic&&naked.Physical!=armed.Physical,"physical-only item changes Type0 projection but not Type1 "+spec.Detail);
  int draws=0;int Rand(){draws++;return 7;}uint Lcg(uint limit)=>7%limit;
  var magic=SourceAttack.Sample(armed,domain,1,0,Rand,Lcg);Check(magic.Values.Attack==10&&magic.Values.Weapon==0&&draws==0&&magic.ProbabilityLcgDraws==2,"Type1 equal endpoints preserve two probability draws and no external draw "+spec.Detail);
  var physical=SourceAttack.Sample(armed,domain,0,0,Rand,Lcg);Check(physical.Values.Attack>=15&&physical.Values.Weapon>=10&&draws==2,"Type0 samples actor plus independent weapon "+spec.Detail);
  foreach(int skill in new[]{35,177,178})
  {
   var unarmed=LuohanSource.ResolveEquipment(LuohanSource.Row(skill,1),MobileEquipmentCombatPolicy.Profile,144,1,()=>SourceAttack.Sample(naked,domain,1,0,()=>7,Lcg).Values);
   var equipped=LuohanSource.ResolveEquipment(LuohanSource.Row(skill,1),MobileEquipmentCombatPolicy.Profile,144,1,()=>SourceAttack.Sample(armed,domain,1,0,()=>7,Lcg).Values);
   Check(unarmed==equipped,"GS"+skill+" same magic outcome under same source probability input "+spec.Detail);
  }
 }
}

try
{
 SourceBranches();
 Reject(()=>new MobileBootstrapClient(enableEquipmentCombat:true,enableCombatBasicAttack:true),"mobile_equipment_combat_basic_attack_incompatible","client constructor rejects mixed profiles before setup");
 string forbiddenSave=Path.Combine(output,"forbidden-mixed-profile-save");
 Reject(()=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),forbiddenSave,args[1],0,MobileBootstrap:new(projection,EnableEquipmentCombat:true,EnableCombatBasicAttack:true)),clock),"mobile_equipment_combat_basic_attack_incompatible","Host options reject mixed profiles before store");
 Check(!Directory.Exists(forbiddenSave),"incompatible profile rejection creates no save directory");
 Check(!new MobileBootstrapOptions(projection).EnableEquipmentCombat,"Host default false");
 Check(!MobileEquipmentCombatLaunchOptions.Parse([],true,true),"client absent false");
 Check(!Encoding.UTF8.GetString(WireJson.Encode(new AuthRequest())).Contains("equipmentCombat",StringComparison.OrdinalIgnoreCase),"old auth omits new capability");
 Reject(()=>MobileEquipmentCombatLaunchOptions.Parse(["--mobile-equipment-combat","true"],false,true),"mobile_equipment_combat_requires_weapon_instance_practice","client dependency");
 Reject(()=>MobileEquipmentCombatLaunchOptions.Parse(["--mobile-equipment-combat","true","--mobile-combat-basic-attack","true"],true,true),"mobile_equipment_combat_basic_attack_incompatible","explicit incompatible Basic raw flags");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual local TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.EquipmentCombatAccepted&&auth.WeaponInstanceAccepted,"actual paired new capability");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="原属性测试甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual select");Enter();
 Check(host.Store.State.MobileEquipmentCombatWorld==MobileEquipmentCombatPolicy.CreateWorld()||host.Store.State.MobileEquipmentCombatWorld?.PackedFiveHex==MobileEquipmentCombatPolicy.CreateWorld().PackedFiveHex,"explicit NEW packed five10 stored");
 Check(MobileEquipmentExchangePolicy.CurrentWeapon(host.Store.State,character) is null,"fresh authoritative wire10 empty");
 WalkTo(74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"level2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var timerDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<timerDue)clock.SetUtc(timerDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState,"practice state");Practice(client.TryOpenCombatPractice,"practice open");Practice(client.TryLearnCombatPractice,"practice learn");
 Check(Skill().Policy==MobileEquipmentCombatPolicy.Id&&Skill().EquipmentCombatRng is not null,"real learning records new profile and two explicit streams");
 Check(!client.TryOpenCombatPractice(46)&&!client.TryOpenCombatPractice(38),"other skills explicitly unavailable");
 Spear(client.TryRequestIronSpearState,"supply state");Spear(client.TryOpenIronSpear,"actual contact");Spear(client.TryClaimIronSpear,"spear claim");Spear(client.TryOpenIronSpear,"fresh bow contact");Spear(()=>client.TryClaimWeaponSupply(1008),"bow claim");
 var instances=host.Store.State.MobileWeaponInstances!;Check(instances.Count==2&&instances.Values.All(x=>x.MagicPacked==0),"actual source-generated spear/bow physical-only instances");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Practice(client.TryRequestCombatPracticeState,"west practice state");
 var guid=ObjGuid.Create(28732,10);Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual target82");var target=client.OrdinaryScope!.Registry.FindController(guid)!;
 WalkTo(35.7f,53.6f);
 var receipts=new List<MobileEquipmentCombatImpact>();
 foreach(uint weapon in new uint[]{0,1006,1008})
 {
  if(weapon!=0)Equip(weapon);
  ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target,35),"actual35 ready");
  int count=Skill().Casts.Count,events=client.CombatPracticeEvents.Count;
  Check(client.TryCastCombatPractice(target,35),"actual187 with weapon "+weapon);
  Until(()=>Skill().Casts.Count==count+1&&Skill().Casts[^1].Status!="pending","actual whole source impacts");
  // Root.Target is the actual accepted HP, which may include source regeneration before acceptance.
  // Capture terminal HP before any further clock advance for transport/FIFO fencing.
  var cast=Skill().Casts[^1];long terminalHp=host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp;
  Check(cast.Impacts.Count==2&&cast.EquipmentCombatWeapon?.Type==weapon,"real two-stage root owns exact weapon "+weapon);
  Check(terminalHp==cast.Target.Hp-cast.Impacts.Sum(x=>x.Damage),"authoritative same-frame HP matches whole persisted damage "+weapon);
  int priorHp=cast.Target.Hp;foreach(var impact in cast.Impacts){Check(impact.TargetBefore.Hp==priorHp&&impact.HpAfter==priorHp-impact.Damage,"actual impact HP continuity "+weapon);priorHp=impact.HpAfter;}
  UntilTransport(()=>client.CombatPractice.Lesson?.Combat?.PendingCastId==""&&client.CombatPracticeEvents.Skip(events).Count(x=>x.Kind==MobileCombatPracticeEventKind.Hurt)==2,"real176 and terminal Changed transport");
  Check(client.CombatPracticeEvents.Skip(events).Count(x=>x.Kind==MobileCombatPracticeEventKind.Hurt)==2,"real176 consumer per original impact "+weapon);
  Console.WriteLine("ACTUAL_HP weapon="+weapon+" accepted="+cast.Target.Hp+" terminal="+terminalHp);
  Fence();
  foreach(var impact in cast.Impacts)
  {
   var receipt=impact.EquipmentCombat??throw new Exception("missing actual source receipt");receipts.Add(receipt);
   Check(receipt.Magic.Minimum==10&&receipt.Magic.Maximum==10&&receipt.ExternalDraws==0,"live Type1 fixed magic with no external draw "+weapon);
   Check(impact.Trace.Damage is null?receipt.SampledAttack is null&&receipt.ProbabilityDraws==0:receipt.SampledAttack==10&&receipt.SampledWeapon==0&&receipt.ProbabilityDraws==2,"actual hit/miss governs lazy source sample "+weapon);
   Check(impact.Trace.Damage is null||impact.Trace.Damage.SampledWeapon==0,"raw zero retained in damage trace "+weapon);
  }
  Console.WriteLine("SOURCE_OUTCOME weapon="+weapon+" damages="+string.Join(',',cast.Impacts.Select(x=>x.Damage))+" physical="+JsonSerializer.Serialize(cast.Impacts[0].EquipmentCombat!.Physical)+" magic="+JsonSerializer.Serialize(cast.Impacts[0].EquipmentCombat!.Magic));
 }
 Check(receipts.Any(x=>x.SampledAttack.HasValue),"finite three actual casts contain a real source sample");
 Check(receipts.Where(x=>x.Weapon.Guid!=0).All(x=>x.Physical!=receipts[0].Physical)&&receipts.All(x=>x.Magic==receipts[0].Magic),"actual equipped physical projection changes while magic stays equal");
 MobilePracticeSkillPolicy.Validate(host.Store.State);Check(true,"all actual receipts replay and two streams balance");
 var mixed=Clone();mixed.MobileMetricRecords[character]=mixed.MobileMetricRecords[character] with{BasicAttack=new StoredMobileBasicAttack("synthetic-invalid-mixed-domain","fixture","fixture",1,1,1,1,1,[])};
 Reject(()=>MobileEquipmentCombatPolicy.ValidateWorld(mixed),"mobile_equipment_combat_basic_ledger_incompatible","synthetic mixed Basic ledger rejected before replay");
 var tampered=Clone();tampered.MobileMetricRecords[character]=tampered.MobileMetricRecords[character] with{PracticeSkill=Skill() with{EquipmentCombatRng=Skill().EquipmentCombatRng! with{ProbabilityDraws=999}}};
 Reject(()=>MobilePracticeSkillPolicy.Validate(tampered),"mobile_practice_resource_balance","tampered independent stream ledger refused");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"real leave");
 string ledger=JsonSerializer.Serialize(Skill(),BusinessStore.Json);client.Disconnect();client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();host=NewHost();
 Check(JsonSerializer.Serialize(Skill(),BusinessStore.Json)==ledger,"cold restart exact source samples and seed continuity");
 client=NewClient(false);host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old-peer actual TCP");
 var old=Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});Check(old.Success&&!old.EquipmentCombatAccepted,"old peer receives no new capability");
 int before82=client.ObservedOpcodes.Count(x=>x==82);var denied=Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character});
 Check(!denied.Success&&denied.Error=="mobile_equipment_combat_capability_required"&&client.ObservedOpcodes.Count(x=>x==82)==before82,"old peer rejected before world82");
 var nonfresh=Clone();nonfresh.MobileEquipmentCombatWorld=null;
 Reject(()=>MobileEquipmentCombatPolicy.RequireCapability(nonfresh,true),"mobile_equipment_combat_fresh_save_required","nonfresh profile never receives fabricated bases");
 Reject(()=>MobileEquipmentCombatPolicy.RequireCapability(Clone(),false),"mobile_equipment_combat_capability_required_for_save","new profile cannot silently revert to fixed100");
 Console.WriteLine($"FINALPASS {checks} source branches plus finite actual naked/spear/bow GS35 and cold admission checks; no BasicAttack or visual validation");
}
finally{client.Disconnect();client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
