using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("source-root original-maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
int checks=0;void Check(bool b,string s){if(!b)throw new Exception(s);checks++;Console.WriteLine("PASS "+s);}
string clientAssembly=typeof(MobileBootstrapClient).Assembly.GetName().Name!,clientAssemblySha=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(typeof(MobileBootstrapClient).Assembly.Location)));
#if FINAL_CLIENT_DLL
Check(clientAssembly=="Jianxia2.Client"&&clientAssemblySha==Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll")))),"actual full Client DLL identity matches final build");
#endif
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true","--mobile-registered-skill-targets","true"];
var options=MobileBootstrapLaunch.Parse(cli)!;MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootEndurance:true);
var clock=new TestClock();var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
var nativeImpacts=new Dictionary<(uint Character,uint Serial),(Dictionary<uint,long> Before,Dictionary<uint,long> After)>();
var nativeCosts=new Dictionary<(uint Character,uint Serial),long>();
var nativeBefore=new Dictionary<(uint Character,uint Serial),Dictionary<uint,long>>();
BusinessServer NewHost(string? directory=null){var h=new BusinessServer(new(business,directory??save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options),clock);h.BeforeMobilePlayerPublishForTest=(r,v)=>owners[uint.Parse(v.Input.CharacterId)]=(r,v);
 h.RegisteredTargetObservationForTest=(phase,owner,uid)=>{
  var receipt=h.Store.State.MobileTumoCasts![owner].Casts.Last();var key=(owner,receipt.Serial);
  if(phase=="accepted"){var o=owners[owner];nativeCosts.Add(key,o.Registry.CaptureMetric(o.Handle).Resources.Mp);return;}
  var maps=(MobileOrdinaryMapEntries)typeof(BusinessServer).GetField("_mobileOrdinaryMaps",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(h)!;
  var snapshot=MobileConfiguredSpawnCatalog.Monsters.ToDictionary(d=>d.RuntimeUid,d=>(long)maps.Find(8,d.RuntimeUid)!.Creature.Capture().ResourceState.Hp);
  if(phase=="before-impact")nativeBefore.Add(key,snapshot);
  else nativeImpacts.Add(key,(nativeBefore[key],snapshot));
 };return h;}
AppDomain.CurrentDomain.FirstChanceException+=(_,e)=>{var m=e.Exception.Message;if(e.Exception is InvalidDataException or InvalidOperationException && m.Length<180&&m.All(c=>char.IsAsciiLetterOrDigit(c)||c is '_' or ':' or '-'))Console.WriteLine("SYMBOLIC "+m);};
var host=NewHost();MobileBootstrapClient NewClient()=>new(requireGodotPresentation:true,monotonicMilliseconds:()=>clock.Milliseconds,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true,enableRegisteredSkillTargets:true);
var primary=NewClient();var observer=NewClient();var client=primary;uint character=0,primaryId=0;uint targetUid=630100;
object Field(string n)=>typeof(BusinessServer).GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
object Gate()=>Field("_gate");MobileOrdinaryMapEntry Entry(uint uid){lock(Gate())return((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")).Find(8,uid)!;}
long Hp(uint uid){lock(Gate())return Entry(uid).Creature.Capture().ResourceState.Hp;}
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual(){lock(Gate()){var o=owners[character];return(o.Registry.CaptureMetric(o.Handle).State,o.Registry.InspectMetricQueue(o.Handle),o.Registry.IsMetricSpatialTransferReady(o.Handle));}}
bool Idle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
bool freezeTime=false;
void Step(){if(!freezeTime)clock.Advance(50);host.PollMobileBootstrapOnce();primary.Pump();observer.Pump();primary.AdvanceRepeated(freezeTime?0:.050);observer.AdvanceRepeated(freezeTime?0:.050);}
void Until(Func<bool> ready,string label,int seconds=45){long deadline=Environment.TickCount64+seconds*1000;while(true){Step();if(primary.Phase==MobileBootstrapPhase.Failed||observer.Phase==MobileBootstrapPhase.Failed||Environment.TickCount64>deadline)throw new Exception(label+":"+client.Phase+":"+primary.Failure+":"+observer.Failure+":"+client.BladeRootEnduranceError+":"+host.MobileAdmissionDiagnostics);if(ready())return;Thread.Sleep(1);}}
T Call<T>(ushort op,Versioned q)where T:Versioned{string id=client.SendControl(op,q);T? result=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)result=(T)r.Value;return result is not null;},"control"+op);if(result is ActionResult{Success:false} failure)Console.WriteLine("ACTION_DENIED "+op+" "+failure.Error+" "+host.MobileAdmissionDiagnostics);return result!;}
void Enter(){Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null&&client.EquipmentState is not null,"82/56");client.RepeatedPath!.SetNavigation(NavigationMesh.Load(client.EnteredMap!.InstanceGuid.MapId==8?west:east));Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted&&client.BladeRootEnduranceState is{Saved:true,Status:not("loading" or "save_pending")},"57+root state");}
void Walk(float x,float z,bool portal=false){var path=client.RepeatedPath!;ulong token=checked(Actual().Queue.LastToken+1);Check(client.RequestRepeatedPath(new(x,0,z)),"actual47 route");if(portal){Until(()=>client.Phase==MobileBootstrapPhase.Loading,"portal43/44");return;}Until(()=>client.MovementWritesCompleted&&Actual().Queue.LastToken>=token,"route accepted");Until(()=>!path.Motion.Moving&&client.MovementWritesCompleted&&Actual().Queue.LastToken>token&&Idle(),"actual49 idle");}
void Refresh(){long seq=client.BladeRootEnduranceState?.StateSequence??0;Check(client.RequestBladeRootEnduranceState(),"read-only root state request");Until(()=>client.BladeRootEnduranceState!.StateSequence>seq&&!client.BladeRootEndurancePending,"root state reply");}
New_OrdinaryObject Target()=>client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(targetUid,10))??throw new Exception("unknown target");
void Equip(uint type){if(client.EquipmentState!.Items.Any(i=>i.TypeId==type&&i.Storage==0))return;Check(client.RequestEquipment(client.EquipmentState,client.EquipmentState.Items.Single(i=>i.TypeId==type)),"actual98 equip "+type);Until(()=>!client.EquipmentState.Busy&&client.BladeRootEnduranceState is{Weapon:{Approved:true} w}&&w.Type==type,"equipment current "+type);}
void Approach(uint uid){targetUid=uid;var d=MobileConfiguredSpawnCatalog.Find(uid)!;Walk((float)d.X+.5f,(float)d.Z);Refresh();Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} candidate&&client.IsBladeRootEnduranceTarget(candidate),"current registered target");}
RegisteredTargetRef Ref(uint uid)=>client.BladeRootEnduranceState!.RegisteredTargets!.Single(r=>r.Uid==uid);
bool Dead(uint uid){lock(Gate())return Entry(uid).Creature.Capture().IsDead;}
void ReadyLife(uint uid){if(!Dead(uid)&&Hp(uid)>0)return;var old=Entry(uid).CreationIdentity;Until(()=>!ReferenceEquals(Entry(uid).CreationIdentity,old)&&Hp(uid)==144,"native540 replacement");Refresh();}
StoredMobileTumoCasts Ledger(){lock(Gate())return host.Store.State.MobileTumoCasts![character];}
BladeRootWireProbe? wire=null,observerWire=null;
void DenyRaw(MobileSpellCastRequest request,string label){Until(()=>client.CanCastBladeRootBasicAttack(Target()),"negative probe ready");freezeTime=true;var before=JsonSerializer.Serialize(Ledger(),BusinessStore.Json);long[] hp=MobileConfiguredSpawnCatalog.Monsters.Select(d=>Hp(d.RuntimeUid)).ToArray();int count=Ledger().Casts.Count;wire!.Next187=packet=>{var current=MobileWorldCodec.DecodeSpellCastRequest(new(packet.Opcode,packet.Payload));var p=MobileWorldCodec.EncodeSpellCastRequest(request with{SpellSerial=current.SpellSerial,SpeedEpoch=current.SpeedEpoch,Position=current.Position,Direction=current.Direction});return new(p.Opcode,p.Payload);};long seq=client.BladeRootEnduranceState!.StateSequence;Check(client.TryCastBladeRootBasicAttack(Target()),"actual negative187");Until(()=>client.BladeRootEnduranceState is{} deniedState&&deniedState.StateSequence>seq&&!client.BladeRootEndurancePending,"rejected state");Check(Ledger().Casts.Count==count&&JsonSerializer.Serialize(Ledger(),BusinessStore.Json)==before&&hp.SequenceEqual(MobileConfiguredSpawnCatalog.Monsters.Select(d=>Hp(d.RuntimeUid))),label);freezeTime=false;}
string user="registered"+Guid.NewGuid().ToString("N")[..10],password=Guid.NewGuid().ToString("N");
var receipts=new List<object>();
try{
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);observerWire=new(host.Port);
 Check(primary.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"primary TCP");
 foreach(string? capability in new string?[]{null,new string('0',64)}){
  string accounts=JsonSerializer.Serialize(host.Store.State.Accounts,BusinessStore.Json),saveFile=Path.Combine(save,"business-world.json");byte[] authDisk=File.Exists(saveFile)?File.ReadAllBytes(saveFile):[];
  wire.NextAuth=p=>new(p.Opcode,WireJson.Encode(p.Json<AuthRequest>() with{RegisteredSkillTargetsSha256=capability}));
  var rejected=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=user,Password=password});
  Check(!rejected.Success&&rejected.Error=="registered_targets_capability_mismatch","missing/wrong registered capability denied before registration");
  Check(accounts==JsonSerializer.Serialize(host.Store.State.Accounts,BusinessStore.Json)&&authDisk.SequenceEqual(File.Exists(saveFile)?File.ReadAllBytes(saveFile):[]),"auth rejection no account or durable mutation");
 }
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=user,Password=password});Check(auth.Success&&auth.RegisteredSkillTargetsSha256==RegisteredSkillTargets.Sha256&&!auth.BladeRootEnduranceCampAccepted&&auth.ConfiguredPopulationDigest==MobileConfiguredSpawnCatalog.Digest,"bilateral NEW capability no old29");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="技能注册主角",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=1});Check(created.Accepted&&created.Saved,"actual fresh source creation");primaryId=character=created.CharacterId;Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"select primary");Enter();Equip(1001);var portal=MobileWalkPortal.ForMap(25);Walk((float)portal.X,(float)portal.Z,true);Enter();Refresh();
 Console.WriteLine("ROSTER "+client.BladeRootEnduranceState?.RegisteredTargets?.Length+" scalar="+client.BladeRootEnduranceState?.TargetUid+" hp="+client.BladeRootEnduranceState?.TargetHealth?.MaxHp);
 Until(()=>client.BladeRootEnduranceState?.RegisteredTargets?.Length==24,"all current24 refs");
 Check(client.BladeRootEnduranceState!.RegisteredTargets is{Length:24}&&client.BladeRootEnduranceState.TargetUid==0&&client.BladeRootEnduranceState.TargetHealth==RegisteredSkillTargets.Health,"24 actual references source144 no global target");
 Check(((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")).ForMap(8).Count(e=>e.Role==MobileConfiguredSpawnRole.CombatMonster)==24&&((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")).Find(8,28732) is null,"exact24 native roots no legacy target/camp");
 client=observer;Check(client.ConnectAsync("127.0.0.1",observerWire.Port).GetAwaiter().GetResult(),"observer TCP");Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="observer"+Guid.NewGuid().ToString("N")[..10],Password=Guid.NewGuid().ToString("N")}).Success,"observer auth");var other=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="技能观察角色",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=1});Check(other.Accepted&&other.Saved,"observer fresh source character");character=other.CharacterId;Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"observer select");Enter();Walk((float)portal.X,(float)portal.Z,true);Enter();Refresh();
 Until(()=>client.BladeRootEnduranceState?.RegisteredTargets?.Length==24,"observer all current24 refs");
 Check(client.BladeRootEnduranceState!.RegisteredTargets!.Length==24,"observer identical24 directory");client=primary;character=primaryId;
 Jianxia2.Shared.Packet? firstWire=null;
 foreach(int display in new[]{11017,11793,11798})foreach(uint uid in new uint[]{630100,630101}){
 for(int positiveTry=0;;positiveTry++){
  ReadyLife(uid);Equip(display==11017?1001u:1005u);Approach(uid);var initialRef=Ref(uid);long before=Hp(uid),otherHp=Hp(uid==630100?630101u:630100u);int count=Ledger().Casts.Count,up=wire.Observations.Count,down=observerWire.Observations.Count;long observerEvents=observer.BladeObserverEvents.LastOrDefault()?.Sequence??0;
  Until(()=>display==11017?client.CanCastBladeRootBasicAttack(Target()):client.CanCastBladeRootEndurance(Target(),display),"cast ready "+display);
  Check(display==11017?client.TryCastBladeRootBasicAttack(Target()):client.TryCastBladeRootEndurance(Target(),display),"actual187 "+display+" target "+uid);
  Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts.Last().Status!="pending","native cast terminal");var cast=Ledger().Casts.Last();
  Check(cast.Status=="resolved"&&cast.RootImpact is not null,"resolved real root "+display+":"+cast.Reason);var impact=cast.RootImpact!.Trace;
  Console.WriteLine($"IMPACT {display}/{uid} before={before} native={Hp(uid)} trace={impact.HpBefore}->{impact.HpAfter} damage={impact.Damage} ref={cast.RegisteredTarget==initialRef} health={cast.TargetHealth==RegisteredSkillTargets.Health}");
  Check(cast.RegisteredTarget==initialRef&&cast.TargetUid==uid&&cast.TargetHealth==RegisteredSkillTargets.Health&&nativeImpacts.TryGetValue((character,cast.Serial),out var native)&&impact.HpBefore==native.Before[uid]&&impact.HpAfter==native.After[uid]&&impact.Damage==native.Before[uid]-native.After[uid],"native source HP exact receipt "+display+"/"+uid);
  Check(cast.MpBefore-cast.MpAfter==cast.ManaCost&&nativeCosts[(character,cast.Serial)]==cast.MpAfter&&nativeImpacts[(character,cast.Serial)].Before.All(p=>p.Key==uid||p.Value==nativeImpacts[(character,cast.Serial)].After[p.Key]),"server exact cost and other target unchanged "+display+"/"+uid);
  Until(()=>observerWire.Observations.Skip(down).Any(o=>!o.Upload&&o.Packet.Opcode==2965)&&observer.BladeObserverEvents.Any(e=>e.Sequence>observerEvents&&e.Kind==MobileTumoDemoEventKind.Hurt),"observer actual validated witness/hurt");
  var pub=observerWire.Observations.Skip(down).First(o=>!o.Upload&&o.Packet.Opcode==2965).Packet.Json<MobileBladeObserverImpact>();Check(pub.Witness!.RegisteredTarget==initialRef&&pub.Witness.Damage==impact.Damage,"observer witness exact creation ref "+display+"/"+uid);
  var packet=wire.Observations.Skip(up).Last(o=>o.Upload&&o.Packet.Opcode==187).Packet;firstWire??=packet;
  freezeTime=true;string ledger=JsonSerializer.Serialize(Ledger(),BusinessStore.Json),rng=JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![character],BusinessStore.Json);long hp=Hp(uid),seq=client.BladeRootEnduranceState!.StateSequence;wire.ReplayAsync(packet).GetAwaiter().GetResult();Until(()=>client.BladeRootEnduranceState!.StateSequence>seq,"duplicate reply");Check(JsonSerializer.Serialize(Ledger(),BusinessStore.Json)==ledger&&JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats[character],BusinessStore.Json)==rng&&Hp(uid)==hp,"duplicate no cost damage RNG replay "+display+"/"+uid);freezeTime=false;
  receipts.Add(new{display,uid,cast.Serial,cast.ManaCost,impact.Damage,impact.HpBefore,impact.HpAfter,NativeMpAtAcceptance=nativeCosts[(character,cast.Serial)],OtherNativeHpUnchanged=true,reference=initialRef});
  if(impact.Damage>0){Check(true,"positive native damage proven "+display+"/"+uid);break;}
  Check(positiveTry<5,"bounded actual miss retry budget");
 }
 }
 ReadyLife(630100);ReadyLife(630101);Equip(1001);
 // Put B at a fresh source life by real combat only. A 30s lifecycle wait must
 // not confuse B's independent native regeneration with damage/reset by A.
 if(Hp(630101)<144){Approach(630101);int freshBTries=0;while(!Dead(630101)){Until(()=>client.CanCastBladeRootBasicAttack(Target()),"B fresh-life kill ready");int n=Ledger().Casts.Count;Check(client.TryCastBladeRootBasicAttack(Target()),"real GS3 prepares fresh B");Until(()=>Ledger().Casts.Count>n&&Ledger().Casts.Last().Status!="pending","B native kill root terminal");if(++freshBTries>80)throw new Exception("B finite fresh-life cap");}ReadyLife(630101);}
 Approach(630100);var frozen=MobileWorldCodec.DecodeSpellCastRequest(new(firstWire!.Opcode,firstWire.Payload));
 var current=Ref(630100);var pos=Target().Snapshot().Body.Locatable.Position;var self=client.RepeatedPath!.Motion.Position;
 MobileSpellCastRequest Fresh(NewRegisteredTargetReference r,uint uid=630100)=>frozen with{SpellSerial=uint.MaxValue-10,Target=ObjGuid.Create(uid,10),TargetPosition=pos,Position=self,RegisteredTarget=r};
 var wr=new NewRegisteredTargetReference(current.Uid,current.WorldEpoch,current.WorldInstance,current.CreationGeneration,current.PopulationDigest,current.HealthDomainId);
 DenyRaw(Fresh(wr with{CreationGeneration=wr.CreationGeneration+1}),"forged creation refused without mutation");
 DenyRaw(Fresh(wr with{WorldEpoch=new string('a',32)}),"foreign epoch refused without mutation");
 DenyRaw(Fresh(wr with{WorldInstance=wr.WorldInstance+1}),"foreign instance refused without mutation");
 DenyRaw(Fresh(wr with{Uid=24834},24834),"noncombat merchant cannot attack");
 DenyRaw(Fresh(wr with{Uid=630999},630999),"arbitrary UID cannot attack");
 DenyRaw(Fresh(wr) with{RegisteredTarget=null},"missing registered reference cannot fall back to UID");
 DenyRaw(Fresh(wr) with{SpellId=1038,RegisteredTarget=null},"non-enabled root cannot bypass UI through187");
 var far=Ref(630101);var farObject=client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(630101,10))!;
 DenyRaw(Fresh(new(far.Uid,far.WorldEpoch,far.WorldInstance,far.CreationGeneration,far.PopulationDigest,far.HealthDomainId),far.Uid) with{TargetPosition=farObject.Snapshot().Body.Locatable.Position},"valid registered B still requires actual range");
 freezeTime=true;string conflictLedger=JsonSerializer.Serialize(Ledger(),BusinessStore.Json);long[] conflictHp=MobileConfiguredSpawnCatalog.Monsters.Select(d=>Hp(d.RuntimeUid)).ToArray();long conflictSeq=client.BladeRootEnduranceState!.StateSequence;
 var changedReplay=MobileWorldCodec.EncodeSpellCastRequest(frozen with{Target=ObjGuid.Create(far.Uid,10),RegisteredTarget=new(far.Uid,far.WorldEpoch,far.WorldInstance,far.CreationGeneration,far.PopulationDigest,far.HealthDomainId)});
 wire.ReplayAsync(new(changedReplay.Opcode,changedReplay.Payload)).GetAwaiter().GetResult();Until(()=>client.BladeRootEnduranceState!.StateSequence>conflictSeq,"changed duplicate response");Check(JsonSerializer.Serialize(Ledger(),BusinessStore.Json)==conflictLedger&&conflictHp.SequenceEqual(MobileConfiguredSpawnCatalog.Monsters.Select(d=>Hp(d.RuntimeUid))),"same cast serial changed target cannot damage or recharge");freezeTime=false;
 Check(!client.CanCastBladeRootEndurance(Target(),1038),"unrestored roots remain unavailable");
 var oldLife=Entry(630100).CreationIdentity;var oldRef=Ref(630100);long killOtherHp=Hp(630101);int attempts=0;
 while(!Dead(630100)){Until(()=>client.CanCastBladeRootBasicAttack(Target()),"GS3 kill ready");int n=Ledger().Casts.Count;Check(client.TryCastBladeRootBasicAttack(Target()),"GS3 native kill attempt");Until(()=>Ledger().Casts.Count>n&&Ledger().Casts.Last().Status!="pending","kill root complete");if(++attempts>80)throw new Exception("GS3 finite kill cap");}
 Check(Dead(630100)&&Hp(630100)==1&&Hp(630101)==killOtherHp,"A source death bit and HP1 tombstone independent of B");
 Until(()=>Entry(630100).Creature.InspectRuntime().Action==6,"source death phase enters native respawn wait");var wait=host.InspectMobileCombatRespawnWait(630100);Check(wait.DelayFrames==540&&wait.Runtime.Duration>wait.Runtime.LastFrame&&wait.Runtime.Duration-wait.Runtime.LastFrame<=540,"native source540 lifecycle timer");long due=wait.Runtime.Duration;while(Entry(630100).Creature.InspectRuntime().LastFrame<due){Step();Check(ReferenceEquals(Entry(630100).CreationIdentity,oldLife),"old life not replaced before deadline");Thread.Sleep(1);}Check(ReferenceEquals(Entry(630100).CreationIdentity,oldLife),"old life retained at exact deadline");Until(()=>!ReferenceEquals(Entry(630100).CreationIdentity,oldLife),"after native deadline rebuilt");Check(Hp(630100)==144&&Hp(630101)==killOtherHp,"source540 recreated fresh A without resetting B");Refresh();Until(()=>client.BladeRootEnduranceState?.RegisteredTargets?.Any(r=>r.Uid==630100)==true&&client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(630100,10)) is{} newborn&&client.IsBladeRootEnduranceTarget(newborn),"actual82 and registered ref after native replacement");var freshRef=Ref(630100);Check(freshRef.CreationGeneration>oldRef.CreationGeneration&&freshRef.WorldEpoch==oldRef.WorldEpoch,"respawn new generation same world");
 DenyRaw(Fresh(new(oldRef.Uid,oldRef.WorldEpoch,oldRef.WorldInstance,oldRef.CreationGeneration,oldRef.PopulationDigest,oldRef.HealthDomainId)),"old cast tail cannot hit new same-UID life");
 freezeTime=true;long freshHp=Hp(630100),seq2=client.BladeRootEnduranceState!.StateSequence;wire.ReplayAsync(firstWire).GetAwaiter().GetResult();Until(()=>client.BladeRootEnduranceState!.StateSequence>seq2,"old duplicate receipt reply");Check(Hp(630100)==freshHp,"old accepted packet duplicate cannot damage newborn");freezeTime=false;
 // Actual movement then portal retirement cancels a paid primary before195.
 Equip(1005);Approach(630100);Until(()=>client.CanCastBladeRootEndurance(Target(),11793),"paid cancellation ready");
 int cancelCount=Ledger().Casts.Count;long cancelHp=Hp(630100);Check(client.TryCastBladeRootEndurance(Target(),11793),"paid pending before map exit");Until(()=>Ledger().Casts.Count==cancelCount+1,"paid cast accepted");var paid=Ledger().Casts.Last();Check(paid.Status=="pending"&&paid.MpBefore-paid.MpAfter==paid.ManaCost,"paid admission before cancellation");
 var back=MobileWalkPortal.ForMap(8);Walk((float)back.X,(float)back.Z,true);Enter();Check(client.EnteredMap!.InstanceGuid.MapId==25&&Ledger().Casts.Last().Status=="cancelled"&&Ledger().Casts.Last().RootImpact is null&&Hp(630100)==cancelHp&&host.Store.State.MobileMetricRecords[character].Resources.Mp==paid.MpAfter,"actual47 then43/44 map cancellation no refund/no impact");
 Walk((float)portal.X,(float)portal.Z,true);Enter();Approach(630100);Until(()=>client.CanCastBladeRootEndurance(Target(),11798),"cold pending ready");
 int pendingCount=Ledger().Casts.Count;Check(client.TryCastBladeRootEndurance(Target(),11798),"actual paid cast before cold snapshot");Until(()=>Ledger().Casts.Count==pendingCount+1,"cold pending accepted");var coldPending=Ledger().Casts.Last();Check(coldPending.Status=="pending"&&coldPending.RootImpact is null,"snapshot contains accepted unexecuted primary");
 string coldSave=Path.Combine(output,"cold-save");Directory.CreateDirectory(coldSave);foreach(string f in Directory.GetFiles(save).Where(f=>!f.EndsWith(".lock",StringComparison.Ordinal)))File.Copy(f,Path.Combine(coldSave,Path.GetFileName(f)));
 string epoch=freshRef.WorldEpoch;long mp=host.Store.State.MobileMetricRecords[character].Resources.Mp;var disk=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(save,"business-world.json")),BusinessStore.Json)!;BusinessStore.Validate(disk);Check(disk.Mode==RegisteredSkillTargets.Mode&&disk.RegisteredSkillTargetsSha256==RegisteredSkillTargets.Sha256,"durable exact new capability mode");
 primary.Disconnect();observer.Disconnect();for(int i=0;i<10;i++)Step();host.DisposeAsync().AsTask().GetAwaiter().GetResult();host=NewHost(coldSave);host.StartAsync().GetAwaiter().GetResult();primary.Dispose();wire.Dispose();wire=new(host.Port);primary=NewClient();client=primary;Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"cold TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=user,Password=password}).Success,"cold capability auth");Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"cold select");Enter();Refresh();Until(()=>client.BladeRootEnduranceState?.RegisteredTargets?.Length==24,"cold actual24 new refs");Check(Ref(630100).WorldEpoch!=epoch&&MobileConfiguredSpawnCatalog.Monsters.All(d=>Hp(d.RuntimeUid)==144)&&host.Store.State.MobileMetricRecords[character].Resources.Mp==mp&&owners[character].Registry.CaptureMetric(owners[character].Handle).Resources.Mp==mp,"cold new life epoch/native144 preserves paid mana");Check(Ledger().Casts.Last().Serial==coldPending.Serial&&Ledger().Casts.Last().Status=="cancelled"&&Ledger().Casts.Last().MpAfter==coldPending.MpAfter&&Ledger().Casts.Last().RootImpact is null,"real pending cold recovery terminal no refund/recharge/hit");
 Equip(1001);Approach(630100);DenyRaw(Fresh(new(oldRef.Uid,oldRef.WorldEpoch,oldRef.WorldInstance,oldRef.CreationGeneration,oldRef.PopulationDigest,oldRef.HealthDomainId)),"pre-cold world reference cannot hit cold newborn");
 File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{checks,mode=RegisteredSkillTargets.Mode,capability=RegisteredSkillTargets.Sha256,receipts,clientAssembly,clientAssemblySha,nativeDeathTombstoneHp=1,respawnNativeFrames=540,oldLife=oldRef,newLife=freshRef,coldEpochBefore=epoch,coldEpochAfter=Ref(630100).WorldEpoch,gui=false},new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine("PASS TOTAL "+checks);
}finally{primary.Disconnect();observer.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();primary.Dispose();observer.Dispose();wire?.Dispose();observerWire?.Dispose();}
internal sealed class TestClock:TimeProvider{
 long ticks,utc=new DateTimeOffset(2026,10,22,0,0,0,TimeSpan.Zero).ToUnixTimeMilliseconds();public long Milliseconds=>Interlocked.Read(ref ticks)/TimeSpan.TicksPerMillisecond;
 public override long TimestampFrequency=>TimeSpan.TicksPerSecond;public override long GetTimestamp()=>Interlocked.Read(ref ticks);public override DateTimeOffset GetUtcNow()=>DateTimeOffset.FromUnixTimeMilliseconds(Interlocked.Read(ref utc));
 internal void Advance(long ms){Interlocked.Add(ref ticks,ms*TimeSpan.TicksPerMillisecond);Interlocked.Add(ref utc,ms);}public override ITimer CreateTimer(TimerCallback c,object? s,TimeSpan d,TimeSpan p)=>new InertTimer();sealed class InertTimer:ITimer{public bool Change(TimeSpan d,TimeSpan p)=>true;public void Dispose(){}public ValueTask DisposeAsync()=>ValueTask.CompletedTask;}}
