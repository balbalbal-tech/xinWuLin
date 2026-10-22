using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using PacketReader=Jianxia2.MobileWorldProtocol.PacketReader;
if(args.Length is not(3 or 4))throw new ArgumentException("root original-maps fresh-private-output [comma-separated-source-ids]");
int[] requestedSources=args.Length==4?args[3].Split(',').Select(int.Parse).ToArray():[107,110,24,2359,2360,27,25,28,31];
if(requestedSources.Length==0||requestedSources.Distinct().Count()!=requestedSources.Length||requestedSources.Any(i=>!MobileSkillRuntimeConfiguration.Current.Rows.Any(r=>r.SourceSkillId==i)))throw new ArgumentException("unknown or duplicate configured root selection");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh-output-required");Directory.CreateDirectory(output);
var options=FixturePreparation.Options(root,maps,save);MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootEndurance:true);
bool legacy=false;int expectedCatalog=46,expectedWorld=56;
int checks=0;uint id=0;long ms=0;bool advance=true;int stepMilliseconds=5;var clock=new TestClock();
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
var pendingFiles=new Dictionary<int,string>();
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer Host(){var h=FixturePreparation.Host(root,maps,save,clock);h.BeforeMobilePlayerPublishForTest=(r,p)=>owners[uint.Parse(p.Input.CharacterId)]=(r,p);return h;}
var host=Host();
// Observe, never alter, the existing native SourceReturned heartbeat. MP may
// naturally recover during a cast; account for that exact source delta rather
// than weaken the no-second-debit check to a >= comparison.
bool trackNativeMana=false,negativeNativeMana=false;int nativeManaDelta=0,nativeHeartbeatCount=0;
NewMobileMetricSnapshot? nativeManaBefore=null;var nativeManaChanges=new List<object>();
void FlushNativeMana()
{
 lock(Gate())
 {
  if(nativeManaBefore is not{} before)return;
  var result=host.MobileLastMetricHeartbeatResult??throw new Exception("native heartbeat result absent");
  if(result.Heartbeat.BoundaryPc!=0x5aaec4||result.Heartbeat.Disposition.ToString()!="SourceReturned")throw new Exception("only actual SourceReturned can account for native MP delta");
  int delta=result.Snapshot.Resources.Mp-before.Resources.Mp;nativeManaDelta+=delta;nativeHeartbeatCount++;negativeNativeMana|=delta<0;
  if(delta!=0)nativeManaChanges.Add(new{BoundaryPc=result.Heartbeat.BoundaryPc,Before=before.Resources,After=result.Snapshot.Resources,Delta=delta});
  nativeManaBefore=null;
 }
}
host.BeforeMobileMetricHeartbeatForTest=character=>
{
 if(!trackNativeMana)return;if(character!=id)throw new Exception("unexpected observed mana owner");
 FlushNativeMana();var o=owners[id];nativeManaBefore=o.Registry.CaptureMetric(o.Handle);
};
if(legacy)
{
 Check(host.Store.State.Characters.Count==0&&host.Store.State.MobileTumoCasts!.Count==0,"legacy fixture initial empty world only");
 var initial=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(host.Store.State,BusinessStore.Json),BusinessStore.Json)!;
 initial.MobileTumoWorld=initial.MobileTumoWorld! with{Version=53,Sha256=MobileBladeRootCombatPolicy.V2EnduranceHash};
 host.DisposeAsync().AsTask().GetAwaiter().GetResult();File.WriteAllBytes(Path.Combine(save,"business-world.json"),JsonSerializer.SerializeToUtf8Bytes(initial,BusinessStore.Json));host=Host();
}
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableMultiCornerPath:true,enableBladeRootEndurance:true,monotonicMilliseconds:()=>ms);
BladeRootWireProbe? wire=null;string username="cost"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
var errors=new System.Collections.Concurrent.ConcurrentQueue<string>();
EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> observe=(_,e)=>{var c=e.Exception.Message;if(e.Exception is InvalidDataException or InvalidOperationException&&c.Length<120&&c.All(x=>char.IsAsciiLetterOrDigit(x)||x=='_')){while(errors.Count>=16)errors.TryDequeue(out var ignored);errors.Enqueue(c);}};
AppDomain.CurrentDomain.FirstChanceException+=observe;
void Until(Func<bool> done,string label,int seconds=80)
{
 long stop=Environment.TickCount64+seconds*1000;
 while(true){if(advance){clock.Advance(stepMilliseconds);ms+=stepMilliseconds;}host.PollMobileBootstrapOnce();FlushNativeMana();client.Pump();if(advance)client.AdvanceRepeated(stepMilliseconds/1000.0);if(done())return;
 if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected||Environment.TickCount64>stop){Console.WriteLine("SAFE_DIAGNOSTICS "+JsonSerializer.Serialize(new{Label=label,Phase=client.Phase.ToString(),client.Failure,Errors=errors.ToArray(),Events=wire?.Observations.TakeLast(20).Select(x=>(x.Upload?"C":"S")+x.Packet.Opcode)}));throw new Exception(label);}
 Thread.Sleep(1);}
}
T Call<T>(ushort op,Versioned request)where T:Versioned{var rid=client.SendControl(op,request);T? r=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var p))if(p.RequestId==rid)r=(T)p.Value;return r is not null;},"control"+op);return r!;}
void Enter(bool select)
{
 if(select)Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"actual selection");
 Until(()=>client.Phase==MobileBootstrapPhase.Loading,"map44");Check(client.CompleteMapLoad(client.ScopeEpoch),"map45");
 Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null&&client.EquipmentState is not null,"map82 and inventory56");
 client.RepeatedPath!.SetNavigation(NavigationMesh.Load(Path.Combine(root,client.EnteredMap!.InstanceGuid.MapId==8?MobileMapDefinition.Resolve(8).NavigationRelativePath:"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz")));
 Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted&&client.BladeRootEnduranceState is{Saved:true,Status:not("loading" or "save_pending")},"ready saved state");
 Check(client.BladeRootEnduranceState!.ActionCatalogVersion==expectedCatalog,$"authenticated catalog{expectedCatalog} survives map scope");
}
void Walk(float x,float z,bool portal=false)
{
 ulong token;lock(Gate()){var o=owners[id];token=o.Registry.InspectMetricQueue(o.Handle).LastToken;}
 bool NativeIdle(){lock(Gate()){var o=owners[id];var q=o.Registry.InspectMetricQueue(o.Handle);var metric=o.Registry.CaptureMetric(o.Handle).State;return q.LastToken>=token+2&&q.PendingCount==0&&q.RouteToken is null&&!metric.Moving&&o.Registry.IsMetricSpatialTransferReady(o.Handle);}}
 bool Arrived(){if(portal&&client.Phase==MobileBootstrapPhase.Loading)return true;return !portal&&client.MovementWritesCompleted&&!client.RepeatedPath!.Motion.Moving&&NativeIdle();}
 stepMilliseconds=56;Check(client.RequestRepeatedPath(new(x,0,z)),"actual47 path");try{Until(Arrived,"actual native route stop FIFO idle",90);}finally{stepMilliseconds=5;}if(portal)Enter(false);
}
New_OrdinaryObject Target()=>client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28732,10))??throw new Exception("target absent");
bool SourceIdle(){lock(Gate()){var o=owners[id];var q=o.Registry.InspectMetricQueue(o.Handle);return q.PendingCount==0&&q.RouteToken is null&&!o.Registry.CaptureMetric(o.Handle).State.Moving&&o.Registry.IsMetricSpatialTransferReady(o.Handle);}}
int Mp(){lock(Gate()){var o=owners[id];return o.Registry.CaptureMetric(o.Handle).Resources.Mp;}}
StoredMobileTumoCast Cast(int display)
{
 if(Mp()<BladeRootEnduranceDefinitions.Find(display,expectedCatalog)!.ManaCost)throw new InvalidOperationException("NATURAL_MISS_REQUIRES_FRESH_CHARACTER_NO_REFILL");
 Until(()=>client.CanCastBladeRootEndurance(Target(),display),"configured root ready");
 advance=false;var qiBefore=MobileAggregatedQiRecoveryStorePolicy.View(host.Store.State,id);int gasBefore=host.Store.State.MobileTumoCasts![id].Gas!.Value;int before=host.Store.State.MobileMetricRecords[id].Resources.Mp,count=host.Store.State.MobileTumoCasts![id].Casts.Count,start=wire!.Observations.Count;
 File.WriteAllBytes(Path.Combine(output,"before-"+display+"-"+(count+1)+".json"),File.ReadAllBytes(Path.Combine(save,"business-world.json")));
 Check(client.TryCastBladeRootEndurance(Target(),display),"real187 configured root");
 Until(()=>host.Store.State.MobileTumoCasts![id].Casts.Count==count+1&&Mp()==host.Store.State.MobileTumoCasts[id].Casts[^1].MpAfter&&client.Presentation.CurrentMp==Mp(),"durable debit and85");
 var accepted=host.Store.State.MobileTumoCasts![id].Casts[^1];var qiAccepted=MobileAggregatedQiRecoveryStorePolicy.View(host.Store.State,id);var d=BladeRootEnduranceDefinitions.Find(display,expectedCatalog)!;
 Check(accepted.ManaCost==d.ManaCost&&accepted.MpAfter==before-d.ManaCost&&accepted.Requirement==d.Requirement,"startup source definition exact typed debit");
 var cost=MobileSkillCostDomains.RequireCost(d);
 Check(accepted.GasCost==(cost.ConsumerKind=="gas"?cost.Amount:0)&&host.Store.State.MobileTumoCasts[id].Gas==gasBefore-(cost.ConsumerKind=="gas"?cost.Amount:0),"exact independent gas debit or no gas change");
 if(cost.ConsumerKind=="aggregated_qi")Check(qiAccepted.Current==(qiBefore.Current??MobileAggregatedQiRecoveryContract.Initial)-cost.Amount&&host.Store.State.MobileAggregatedQiRecovery![id].Receipts.Last().RequestedDelta==-cost.Amount,"exact configured Qi owner accepted debit");
 if(cost.ConsumerKind!="mp")Check(accepted.MpAfter==before,"non-MP never charged MP");
 Check(accepted.Status=="pending"&&accepted.RootImpact is null,"actual durable pre-impact crash window");
 pendingFiles[d.SourceSkillId]=Path.Combine(output,"pending-"+d.SourceSkillId+"-"+accepted.Serial+".json");File.WriteAllBytes(pendingFiles[d.SourceSkillId],File.ReadAllBytes(Path.Combine(save,"business-world.json")));
 lock(Gate()){nativeManaDelta=0;nativeHeartbeatCount=0;negativeNativeMana=false;nativeManaBefore=null;nativeManaChanges.Clear();trackNativeMana=true;}
 advance=true;Until(()=>host.Store.State.MobileTumoCasts![id].Casts[^1].Status=="resolved"&&!client.BladeRootEndurancePending&&wire.Observations.Skip(start).Any(x=>!x.Upload&&x.Packet.Opcode==197&&MobileWorldCodec.DecodeSpellStop(new(x.Packet.Opcode,x.Packet.Payload)).SpellSerial==accepted.Serial),"resolved impact and stop");
 var c=host.Store.State.MobileTumoCasts![id].Casts[^1];
 lock(Gate()){FlushNativeMana();trackNativeMana=false;}
 Check(!negativeNativeMana&&Mp()==accepted.MpAfter+nativeManaDelta&&host.Store.State.MobileMetricRecords[id].Resources.Mp==Mp()&&c.MpAfter==accepted.MpAfter,"primary and existing followups no second debit, exact native recovery accounted");
 Console.WriteLine("SAFE_NATIVE_MANA "+JsonSerializer.Serialize(new{Source=d.SourceSkillId,AcceptedAfter=accepted.MpAfter,Final=Mp(),NativeDelta=nativeManaDelta,NativeHeartbeats=nativeHeartbeatCount,Changes=nativeManaChanges}));
 if(MobileAggregatedQiRecoveryContract.IsGainDefinition(d.DefinitionId))
 {
  var qiAfter=MobileAggregatedQiRecoveryStorePolicy.View(host.Store.State,id);
  Check(c.AggregatedQiRecovery is{PrimaryPlayerRevisionBefore:not null,PrimaryGainSourceSkill:not null}&&qiAfter.Current==Math.Min(MobileAggregatedQiRecoveryContract.Capacity,qiAccepted.Current!.Value+1)&&qiAfter.Revision==qiAccepted.Revision+1,"existing MP parent's exact once primary Qi gain preserved");
 }
 var packets=wire.Observations.Skip(start).Where(x=>!x.Upload).Select(x=>x.Packet).ToArray();
 var phases=packets.Where(p=>p.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Where(p=>p.Opcode!=176||MobileWorldCodec.DecodeUnitHurt(new(p.Opcode,p.Payload)) is var h&&h.Attacker==client.HeroGuid&&h.Target==ObjGuid.Create(28732,10)&&h.SpellId==display).Select(p=>p.Opcode).ToArray();
 Console.WriteLine("SAFE_PHASES "+JsonSerializer.Serialize(new{Source=d.SourceSkillId,Phases=phases,OtherHurt=packets.Count(p=>p.Opcode==176)-phases.Count(x=>x==176)}));
 int expectedImpacts=MobileBladeRootCombatContract.ExpectedImpactCount(d);
 Check(phases.SequenceEqual(new ushort[]{188,193,194,195}.Concat(Enumerable.Repeat((ushort)176,expectedImpacts)).Append((ushort)197)),"real FIFO exact skill attacker target and complete impact count");
 var witnesses=packets.Where(p=>p.Opcode==2961).Select(p=>p.Json<MobileTumoDemoState>().RootImpact).Where(x=>x?.CastSerial==c.Serial).Select(x=>x!).GroupBy(x=>x.Ordinal).Select(g=>g.Last()).OrderBy(x=>x.Ordinal).ToArray();
 var impacts=MobileBladeRootCombatPolicy.Impacts(c);
 Check(witnesses.Length==expectedImpacts&&impacts.Count==expectedImpacts&&witnesses.Select((w,i)=>w.DefinitionId==c.DefinitionId&&w.Ordinal==i+1&&w.Damage==impacts[i].Trace.Damage&&MobileBladeRootEnduranceContract.IsWitnessShapeValid(w)).All(x=>x),"complete trusted new identity witnesses including original followup plan");
 var clone=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(host.Store.State,BusinessStore.Json),BusinessStore.Json)!;
 string prior=JsonSerializer.Serialize(clone,BusinessStore.Json);
 var replay=MobileTumoDemoPolicy.StageAccept(clone,id,clone.AdventurePlayers[id].CharacterGeneration,c.OperationId,c.RequestHash,c.Serial,c.AcceptedMs,c.MpBefore,c.MaxMp,c.TargetCreation,d,c.TargetSessionEpoch,c.TargetUid);
 Check(replay==clone.MobileTumoCasts![id].Casts[^1]&&prior==JsonSerializer.Serialize(clone,BusinessStore.Json),"exact durable replay no second debit");
 BusinessStore.Validate(clone);Console.WriteLine("SAFE_CAST "+JsonSerializer.Serialize(new{Source=c.SourceSkillId,Cost=cost.Amount,Owner=cost.ConsumerKind,GasBefore=gasBefore,GasAfter=host.Store.State.MobileTumoCasts![id].Gas,QiBefore=qiBefore.Current,QiAfter=MobileAggregatedQiRecoveryStorePolicy.View(host.Store.State,id).Current,Before=c.MpBefore,After=c.MpAfter,Damage=witnesses.Sum(w=>w.Damage),Impacts=witnesses.Length,World=expectedWorld,Catalog=expectedCatalog}));return c;
}
 void Equip(uint type)
 {
  Until(()=>!client.BladeRootEndurancePending&&client.EquipmentState is{Active:true,Busy:false}&&client.MovementWritesCompleted&&SourceIdle(),"equipment idle after actual supplier state refresh");
  if(client.BladeRootEnduranceState?.Weapon is{Approved:true,BagSlot:-1} equipped&&equipped.Type==type&&client.EquipmentState!.Items.Any(i=>i.TypeId==type&&i.Storage==0&&i.Slot==10))return;
  var item=client.EquipmentState!.Items.Single(i=>i.TypeId==type);Check(client.RequestEquipment(client.EquipmentState,item),"actual equipment request "+type);
  Until(()=>!client.EquipmentState!.Busy&&client.BladeRootEnduranceState?.Weapon?.Type==type,"authoritative equipment ownership "+type);
 }
void RefillGas()
{
 bool supplied=false;
 for(int attempt=0;attempt<8&&!supplied;attempt++)
 {
  Until(()=>client.CanRefillBladeTestGas,"explicit existing K supply ready");int count=host.Store.State.MobileTumoCasts![id].GasSupplies?.Count??0;
  Check(client.TryRefillBladeTestGas(),"actual2962 configured gas refill request");Until(()=>!client.BladeTestGasRefillPending,"K reply");
  supplied=(host.Store.State.MobileTumoCasts![id].GasSupplies?.Count??0)==count+1;
  if(!supplied)Check(client.BladeTestGasRefillError==MobileBladeGasSupplyContract.StaleError,"only explicit stale supply retried");
 }
 Check(supplied&&host.Store.State.MobileTumoCasts![id].Gas==10,"existing K refill supplies gas without balance injection");
 var r=host.Store.State.MobileTumoCasts![id].GasSupplies!.Last();Check(r.GasAdded==10-r.GasBefore.Current&&r.GasAfter.Revision==r.GasBefore.Revision+1,"exact supplied gas amount and revision");
 Console.WriteLine("SAFE_ACTUAL_GAS_SUPPLY "+JsonSerializer.Serialize(r));
}
void EnsureResources(MobileBladeActionDefinition d)
{
 if(d.Requirement!.CostKind=="gas"&&host.Store.State.MobileTumoCasts![id].Gas<d.Requirement.Amount)RefillGas();
 if(d.Requirement.CostKind=="aggregated_qi")
 {
  while((MobileAggregatedQiRecoveryStorePolicy.View(host.Store.State,id).Current??MobileAggregatedQiRecoveryContract.Initial)<d.Requirement.Amount)
  {Equip(1001);_=Cast(11926);}
 }
 Equip(d.Requirement.WeaponType);
}
StoredMobileTumoCast PositiveCast(int display)
{
 for(int attempt=1;attempt<=5;attempt++)
 {
  EnsureResources(BladeRootEnduranceDefinitions.Find(display,expectedCatalog)!);var cast=Cast(display);if(MobileBladeRootCombatPolicy.Impacts(cast).Sum(x=>x.Trace.Damage)>0){Check(true,"actual positive damage observed source "+cast.SourceSkillId+" attempt "+attempt);return cast;}
 }
 throw new Exception("five actual casts had no positive damage; preserve natural RNG evidence");
}
void RetirementReceiverChecks()
{
 var captured=wire!.Observations.Last(x=>!x.Upload&&x.Packet.Opcode==2961&&x.Packet.Json<MobileTumoDemoState>() is{Saved:true,RootImpact:null}).Packet.Json<MobileTumoDemoState>() with{RequestId=""};
 const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
 var method=typeof(MobileBootstrapClient).GetMethod("TryDrainRetiredTumoPacket",flags)!;
 var prefix=typeof(MobileBootstrapClient).GetField("_tumoRetiredPrefix",flags)!;
 var auth=typeof(MobileBootstrapClient).GetField("_acceptedRootCatalogVersion",flags)!;
 string request=client.SendControl(Op.CharacterLeave,new EmptyRequest());
 Check(client.Phase==MobileBootstrapPhase.Leaving&&prefix.GetValue(client) is not null,"actual leave captures retired session role catalog");
 object held=prefix.GetValue(client)!;var type=held.GetType();
 object Copy(int catalog,long? connection=null){var copy=type.GetMethod("<Clone>$")!.Invoke(held,null)!;type.GetProperty("RootCatalogVersion")!.SetValue(copy,catalog);if(connection is{} c)type.GetProperty("Connection")!.SetValue(copy,c);return copy;}
 bool Drain(MobileTumoDemoState state)=>(bool)method.Invoke(client,[new Jianxia2.Shared.Packet(MobileTumoDemoOp.State,WireJson.Encode(state))])!;
 MobileTumoDemoState For(int catalog){var defs=BladeRootEnduranceDefinitions.For(catalog).ToArray();var ids=captured.Definitions.Select((d,i)=>(d.DefinitionId,New:defs[i].DefinitionId)).ToDictionary(x=>x.DefinitionId,x=>x.New);return captured with{ActionCatalogVersion=catalog,Definitions=defs,Cooldowns=captured.Cooldowns?.Select(c=>ids.TryGetValue(c.DefinitionId,out var mapped)?c with{DefinitionId=mapped}:c).ToArray()};}
 Check(Drain(captured),"actual captured retired tail accepted");
 foreach(int catalog in new[]{expectedCatalog})
 {
  auth.SetValue(client,catalog);prefix.SetValue(client,Copy(catalog));var state=For(catalog);
  Check(Drain(state),"receiver-only valid accepted catalog tail "+catalog);
  Check(!Drain(For(catalog==46?45:46)),"retired cross catalog denied "+catalog);
  foreach(int source in requestedSources)
  {
   Check(!Drain(state with{Definitions=state.Definitions.Select(d=>d.SourceSkillId==source?d with{ManaCost=d.ManaCost+1}:d).ToArray()}),"retired cost forgery denied "+source);
   Check(!Drain(state with{Definitions=state.Definitions.Select(d=>d.SourceSkillId==source?BladeRootCombatDefinitions.All.Single(other=>other.SourceSkillId==source):d).ToArray()}),"retired wrong-world definition denied "+source);
  }
  Check(!Drain(state with{MovementSession=new('f',32)}),"retired other movement session denied "+catalog);
  prefix.SetValue(client,Copy(catalog,client.ConnectionGeneration-1));Check(!Drain(state),"retired old connection denied even same catalog "+catalog);
 }
 auth.SetValue(client,expectedCatalog);prefix.SetValue(client,held);
 ActionResult? reply=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==request)reply=(ActionResult)r.Value;return reply is not null;},"actual leave after receiver negatives");Check(reply!.Success,"actual leave completed without auth catalog reset");
}

try
{
 host.StartAsync().GetAwaiter().GetResult();
 if(!legacy)
 {
  byte[] unchanged=File.ReadAllBytes(Path.Combine(save,"business-world.json"));using var old=new GameConnection();
  Check(old.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old45 TCP control connection");
  old.SendAsync(Op.AuthRegister,new AuthRequest{RequestId="old45",Username=username,Password=password,MultiCornerPath=true,BladeRootEndurance=true,PlayerRootCatalogVersion=46,SkillCostConfigurationSha256=new string('A',64)}).GetAwaiter().GetResult();
  AuthResult? rejected=null;var received=new List<ushort>();long until=Environment.TickCount64+15000;
  while(rejected is null&&Environment.TickCount64<until){host.PollMobileBootstrapOnce();while(old.Incoming.TryDequeue(out var p)){received.Add(p.Opcode);if(p.Opcode==Op.AuthResult)rejected=p.Json<AuthResult>();}Thread.Sleep(1);}
  Console.WriteLine("SAFE_OLD_AUTH "+JsonSerializer.Serialize(new{Success=rejected?.Success,Error=rejected?.Error,Opcodes=received}));
  Check(rejected is{Success:false}&&rejected.Error=="skill_cost_authentication_identity","mismatched config controlled rejection before registration");
  Check(host.Store.State.Accounts.Count==0&&unchanged.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json")))&&!received.Any(op=>op is 82 or 2961),"mismatched config receives no state or save mutation");
 }
 wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"fresh TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.PlayerRootCatalogVersion==expectedCatalog&&host.Store.State.Characters.Count==0,"fresh register46 no imported history");
 var create=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="配置拳测试",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(create.Accepted&&create.Saved,"actual normal creation2002");id=create.CharacterId;
 Check(host.Store.State.MobileTumoWorld!.Version==expectedWorld&&host.Store.State.MobileTumoCasts![id].Casts.Count==0,"fresh world56 no migration");Enter(true);
 var planned=requestedSources.Select(source=>BladeRootEnduranceDefinitions.All.Single(d=>d.SourceSkillId==source)).ToArray();
 if(planned.Any(d=>d.Requirement!.WeaponType is 1009 or 1006))
 {
  var supplier=host.CaptureOrdinaryCreature(25,24849);Walk(supplier.Position.X-1,supplier.Position.Z);
  Check(client.TryOpenRootWeaponSupply(24849),"actual existing NPC24849 contact for stick/spear");
  Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value is{CanGrant:true},"actual supplier permission");
  Check(client.TryGrantRootWeapons(),"actual explicit atomic stick/spear grant");
  Until(()=>!client.RootWeaponSupply.Pending&&client.EquipmentState!.Items.Count==5,"actual supplier inventory102 pair");
 }
 Equip(planned[0].Requirement!.WeaponType);
 var portal=MobileWalkPortal.ForMap(25);Walk((float)portal.X,(float)portal.Z,true);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28732,10)) is not null,"target82");var target=host.CaptureOrdinaryCreature(8,28732);Walk(target.Position.X,target.Position.Z);
 foreach(var d in planned)
 {
  if(d.Requirement!.CostKind=="aggregated_qi")
  {
   Equip(1001);var gain=Cast(11926);
   Check(gain.SourceSkillId==2458&&gain.AggregatedQiRecovery is{PrimaryGainSourceSkill:2481},"actual existing Yangyan primary supplies Qi before configured consumer");
   Console.WriteLine("SAFE_ACTUAL_QI_SUPPLY parent=2458 nativeGain=2481 consumer="+d.SourceSkillId);
  }
  Equip(d.Requirement.WeaponType);_=PositiveCast(d.DisplaySkillId);
  if(d.Requirement.CostKind=="gas")RefillGas();
  if(d.SourceSkillId==110)File.WriteAllBytes(Path.Combine(output,"fists-resolved.json"),File.ReadAllBytes(Path.Combine(save,"business-world.json")));
 }
 File.WriteAllBytes(Path.Combine(output,"completed-resolved.json"),File.ReadAllBytes(Path.Combine(save,"business-world.json")));
 BusinessStore.Validate(host.Store.State);RetirementReceiverChecks();
 string receipts=JsonSerializer.Serialize(host.Store.State.MobileTumoCasts![id],BusinessStore.Json),rng=JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![id],BusinessStore.Json);
 byte[] beforeResume=File.ReadAllBytes(Path.Combine(save,"business-world.json"));
 using(var badResume=new GameConnection())
 {
  Check(badResume.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"resume negative TCP");
  badResume.SendAsync(Op.AuthResume,new ResumeRequest{RequestId="wrong-config-resume",Token=auth.Token,MultiCornerPath=true,BladeRootEndurance=true,PlayerRootCatalogVersion=46,SkillCostConfigurationSha256=new string('A',64)}).GetAwaiter().GetResult();
  AuthResult? rejected=null;long stop=Environment.TickCount64+15000;
  while(rejected is null&&Environment.TickCount64<stop){host.PollMobileBootstrapOnce();while(badResume.Incoming.TryDequeue(out var p))if(p.Opcode==Op.AuthResult)rejected=p.Json<AuthResult>();Thread.Sleep(1);}
  Check(rejected is{Success:false,Error:"skill_cost_authentication_identity"},"resume content mismatch rejected before transfer");
  Check(beforeResume.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json"))),"failed resume no durable mutation");
 }
 client.Disconnect();wire.Dispose();wire=new(host.Port);
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"current content resume TCP");
 var resumed=Call<AuthResult>(Op.AuthResume,new ResumeRequest{Token=auth.Token});
 Check(resumed.Success&&resumed.SkillCostConfigurationSha256==MobileSkillCostDomains.SourceDigest,"resume commits exact current content identity");
 Check(beforeResume.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json")))&&receipts==JsonSerializer.Serialize(host.Store.State.MobileTumoCasts![id],BusinessStore.Json),"resume preserves complete paid receipts");
 client.Disconnect();wire.Dispose();wire=null;host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 host=Host();Check(receipts==JsonSerializer.Serialize(host.Store.State.MobileTumoCasts![id],BusinessStore.Json)&&rng==JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![id],BusinessStore.Json),"independent cold Host validates exact receipts RNG snapshots");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"cold TCP reconnect");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,$"cold authenticate{expectedCatalog}");Enter(true);
 Check(receipts==JsonSerializer.Serialize(host.Store.State.MobileTumoCasts![id],BusinessStore.Json)&&!wire.Observations.Any(x=>x.Upload&&x.Packet.Opcode==187||!x.Upload&&x.Packet.Opcode==176),"cold login no replayed debit damage or hurt");
 foreach(int source in requestedSources)
 {
  client.Disconnect();wire.Dispose();wire=null;host.DisposeAsync().AsTask().GetAwaiter().GetResult();
  save=Path.Combine(output,"crash-"+source,"save");Directory.CreateDirectory(save);File.Copy(pendingFiles[source],Path.Combine(save,"business-world.json"));
  var crash=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(save,"business-world.json")),BusinessStore.Json)!;
  string qiBeforeCold=JsonSerializer.Serialize(crash.MobileAggregatedQiRecovery,BusinessStore.Json);
  var pending=crash.MobileTumoCasts![id].Casts[^1];var beforeRng=crash.MobileBladeRootCombats![id];int paidMp=crash.MobileMetricRecords[id].Resources.Mp;
  Check(pending.Status=="pending"&&pending.SourceSkillId==source&&pending.RootImpact is null&&paidMp==pending.MpAfter,"unmodified actual pre-impact persisted snapshot "+source);
  host=Host();Check(host.Store.State.MobileMetricRecords[id].Resources.Mp==paidMp,"pending cold construction no second debit or refund "+source);
  host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"pending cold TCP reconnect "+source);
  Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"pending cold current authenticate "+source);Enter(true);
  Until(()=>host.Store.State.MobileTumoCasts![id].Casts[^1].Status!="pending","cold orphan termination");
  var ended=host.Store.State.MobileTumoCasts![id].Casts[^1];var afterRng=host.Store.State.MobileBladeRootCombats![id];
  Check(ended.Status=="cancelled"&&ended.RootImpact is null&&ended.ManaCost==pending.ManaCost&&ended.MpAfter==pending.MpAfter&&host.Store.State.MobileMetricRecords[id].Resources.Mp==paidMp,"cold pending cancels without refund second charge or impact "+source);
  Check(qiBeforeCold==JsonSerializer.Serialize(host.Store.State.MobileAggregatedQiRecovery,BusinessStore.Json),"cold pending preserves exact Qi owner without late gain "+source);
  Check(beforeRng.ProbabilitySeed==afterRng.ProbabilitySeed&&beforeRng.DrawCount==afterRng.DrawCount&&beforeRng.ExternalSeed==afterRng.ExternalSeed&&beforeRng.ExternalDrawCount==afterRng.ExternalDrawCount&&!wire.Observations.Any(x=>x.Upload&&x.Packet.Opcode==187||!x.Upload&&x.Packet.Opcode==176&&MobileWorldCodec.DecodeUnitHurt(new(x.Packet.Opcode,x.Packet.Payload)).Attacker.Uid==id),"cold pending no RNG damage or outgoing recast "+source);
 }
 Console.WriteLine("FINALPASS RuntimeSkillConfigurationTcp "+checks);
}
finally{AppDomain.CurrentDomain.FirstChanceException-=observe;client.Disconnect();wire?.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
