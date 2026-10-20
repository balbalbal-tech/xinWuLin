using System.Diagnostics;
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
using Jianxia2.Server.GS.IdleContinuation;
using Jianxia2.Server.GS.HeartbeatMaintenance;
using Jianxia2.Shared;
if(args.Length is <3 or >6)throw new ArgumentException("source-root original-maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0,targetUid=28732;
EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> observedError=(_,e)=>
{
 if(e.Exception is InvalidDataException or InvalidOperationException or ProtocolException&&(e.Exception.Message.StartsWith("mobile_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("support_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("root_medicine_",StringComparison.Ordinal)))
 {Console.WriteLine("OBSERVED_EXCEPTION "+e.Exception.Message+" "+e.Exception.StackTrace);}
};
AppDomain.CurrentDomain.FirstChanceException+=observedError;


void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
var projection=options.Projection;MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootEndurance:true);
string activeSave=save;
var pendingCopies=new Dictionary<string,(string Path,long Sequence,string Qi,string Rng,int Mp,int Gas,int Impacts)>();
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost()
{var value=new BusinessServer(new(business,activeSave,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);return value;}
var host=NewHost();BladeRootWireProbe? wire=null;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true);
long lastPump=Stopwatch.GetTimestamp();string username="blade"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return(owner.Registry.CaptureMetric(owner.Handle).State,owner.Registry.InspectMetricQueue(owner.Handle),owner.Registry.IsMetricSpatialTransferReady(owner.Handle));}}
bool ActualIdle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
void Until(Func<bool> done,string label,int seconds=20)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;client.Pump();client.AdvanceRepeated(dt);
  if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected||Environment.TickCount64>until)
   throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+client.BladeRootEnduranceError+":"+host.MobileAdmissionDiagnostics+":"+host.MobileBootstrapDiagnostics);
  if(done())return;Thread.Sleep(2);
 }
}
T Call<T>(ushort op,Versioned request)where T:Versioned
{string id=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)value=(T)reply.Value;return value is not null;},"control"+op);return value!;}
void Enter(bool select)
{
 if(select)Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual role selection");
 Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45");
 Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null&&client.EquipmentState is not null,"82/56");
 client.RepeatedPath!.SetNavigation(NavigationMesh.Load(client.EnteredMap!.InstanceGuid.MapId==8?west:east));
 Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted&&client.BladeRootEnduranceState is {Saved:true,Status:not ("loading" or "save_pending")},"57 accepted/current saved non-loading2961");
}
void Refresh(){long before=client.BladeRootEnduranceState?.StateSequence??0;Check(client.RequestBladeRootEnduranceState(),"read-only2960");Until(()=>client.BladeRootEnduranceState?.StateSequence>before&&!client.BladeRootEndurancePending,"new2961");}
void WalkTo(float x,float z,bool portal=false)
{
 var path=client.RepeatedPath!;uint map=client.EnteredMap!.InstanceGuid.MapId;string navFile=map==8?west:east;
 var nav=NavigationMesh.Load(navFile);var metricNav=MetricNavigation.Load(navFile,MobileMapDefinition.Resolve(map,true));var before=Actual();
 var route=nav.FindPath(new(path.Motion.Position.X,0,path.Motion.Position.Z),new(x,0,z))??throw new Exception("whole route unavailable");
 Check(ActualIdle()&&metricNav.TryAcceptPath(before.State.Position,new(x,z),route.Select(p=>new MetricPoint(p.X,p.Z)).ToArray(),out _,out _),"whole47 actual-origin navigation");
 ulong walkToken=checked(before.Queue.LastToken+1);var old=owners[character];bool portalReady=false;
 if(portal)host.BeforeBoundedPortalCommitForTest=()=>portalReady=old.Registry.IsMetricSpatialTransferReady(old.Handle)&&old.Registry.InspectMetricQueue(old.Handle).PendingCount==0;
 Check(client.RequestRepeatedPath(new(x,0,z)),"one actual47 whole path");
 if(portal){Until(()=>client.Phase==MobileBootstrapPhase.Loading,"portal43/44",65);host.BeforeBoundedPortalCommitForTest=null;Check(portalReady,"real portal idle/FIFO gate");return;}
 Until(()=>client.MovementWritesCompleted&&Actual().Queue.LastToken>=walkToken,"47 accepted",65);
 Until(()=>!path.Motion.Moving&&client.MovementWritesCompleted&&Actual().Queue.LastToken>walkToken&&ActualIdle(),"actual49 stop token and completed current",65);
 Console.WriteLine($"ROUTE map={map} points={route.Count} actual={Actual().State.Position} local={path.Motion.Position} remaining={MetricPoint.Distance(Actual().State.Position,new(x,z)):R}");
}
StoredMobileTumoCasts Ledger(){lock(Gate())return host.Store.State.MobileTumoCasts![character];}
New_OrdinaryObject Target()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10))??throw new Exception("known Enemy absent");
void Equip(uint type)
{
 var equipment=client.EquipmentState!;long seq=client.BladeRootEnduranceState!.StateSequence;
 if(equipment.Items.SingleOrDefault(i=>i.Storage==0&&i.Slot==10)?.TypeId==type)return;
 Check(client.RequestEquipment(equipment,equipment.Items.Single(i=>i.TypeId==type)),"actual98 equip "+type);
 Until(()=>!equipment.Busy&&client.BladeRootEnduranceState is{Weapon:{Approved:true} w}&&w.Type==type&&client.BladeRootEnduranceState.StateSequence>seq,"actual equipment qualification "+type);
}
NewMobileResourceState Resources(){lock(Gate()){var o=owners[character];return o.Registry.CaptureMetric(o.Handle).Resources;}}
string Json(object value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
BladeRootWireProbe.Observation[] Since(int n)=>wire!.Observations.Skip(n).ToArray();
uint RawSerial()
{
 // Negative-request driver only: production preflight correctly forbids these
 // requests. Register the issued serial in client bookkeeping so a legitimate
 // rejection188 is not treated as an unsolicited future serial. No Host state,
 // clock, resources, settlement or incoming frame is substituted.
 var field=typeof(MobileBootstrapClient).GetField("_tumoSerial",BindingFlags.Instance|BindingFlags.NonPublic)!;
 uint serial=checked((uint)field.GetValue(client)!+1);field.SetValue(client,serial);return serial;
}
void CaptureWire(string label)
{
 if(wire is null)return;Directory.CreateDirectory(output);
 File.WriteAllLines(Path.Combine(output,label+"-wire.jsonl"),wire.Observations.Where(p=>p.Packet.Opcode is 187 or 188 or 193 or 194 or 195 or 176 or 197 or 47 or 49 or 98 or 100 or 2961 or 417 or 2967 or 2968 or 2969)
  .Select(p=>JsonSerializer.Serialize(new{p.Upload,p.Timestamp,p.Packet.Opcode,payloadBase64=Convert.ToBase64String(p.Packet.Payload)})));
}
Jianxia2.Shared.Packet RawRequest(int display)
{
 var motion=client.RepeatedPath!.Motion;var position=Target().Snapshot().Body.Locatable.Position;
 Check(MobileTargetCastDirection.TryResolve(motion.Position,position,motion.Direction,out var direction),"raw request has legal direction");
 uint epoch=(uint)typeof(MobileBootstrapClient).GetField("_combatSpeedEpoch",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(client)!;
 var p=MobileWorldCodec.EncodeSpellCastRequest(new(display,RawSerial(),Target().Guid,position,epoch,motion.Position,direction));return new(p.Opcode,p.Payload);
}
void Send(Jianxia2.Shared.Packet p)=>client.Connection.SendPacketAsync(p).GetAwaiter().GetResult();
bool PlayerPacket(Jianxia2.Shared.Packet p)=>p.Opcode!=176||MobileWorldCodec.DecodeUnitHurt(new(176,p.Payload)).Attacker==client.HeroGuid;
void RejectWire(int display,string expected)
{
 Refresh();var before=Json(Ledger());var rng=Json(host.Store.State.MobileBladeRootCombats![character]);var mp=Resources().Mp;int begin=wire!.Observations.Count;
 Send(RawRequest(display));
 Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>().Code==expected),"real187 denial "+expected);
 Check(Since(begin).Count(p=>!p.Upload&&p.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload)).Error!=0)==1,"one rejected188 "+expected);
 Check(!Since(begin).Any(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 193 or 194 or 195 or 176 or 197)&&Json(Ledger())==before&&Json(host.Store.State.MobileBladeRootCombats![character])==rng&&Resources().Mp==mp,"denial no stages, damage, debit, history or RNG "+expected);
 Refresh();
}
void Replay(Jianxia2.Shared.Packet request)
{
 var before=Json(Ledger());var rng=Json(host.Store.State.MobileBladeRootCombats![character]);int mp=Resources().Mp;int begin=wire!.Observations.Count;
 Send(request);Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2961),"captured187 replay reply");
 Check(Json(Ledger())==before&&Json(host.Store.State.MobileBladeRootCombats![character])==rng&&Resources().Mp==mp&&!Since(begin).Any(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197),"real captured replay no extra debit, RNG or public stages");
}
StoredAggregatedQiOwner? Qi()=>host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character);
StoredMobileTumoCast Cast(int display,int cancelAt=0)
{
 Equip(1001);Refresh();Until(()=>client.CanCastBladeRootEndurance(Target(),display),"ready current root "+display,15);
 bool ly=display==11931;int gs=ly?1056:2458;
 int count=Ledger().Casts.Count,begin=wire!.Observations.Count,mp=Resources().Mp,gas=Ledger().Gas!.Value;
 var qi=Qi();int qiBefore=qi?.Current??1;long qiRevision=qi?.Revision??0;
 ulong cancelToken=Actual().Queue.LastToken+1;
 Check(client.TryCastBladeRootEndurance(Target(),display),"actual187 "+display);
 if(cancelAt>0)
 {
  Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts[^1].Status=="pending"&&
   Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload)).Error==0)&&
   (cancelAt==1||Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==176&&PlayerPacket(p.Packet))),"accepted or first impact before actual47");
  lock(Gate())
  {
   var pending=Ledger().Casts[^1];string key=display+"-"+cancelAt;string copy=Path.Combine(output,"private-pending-"+key);Directory.CreateDirectory(copy);
   Check(pending.Status=="pending"&&MobileBladeRootCombatPolicy.Impacts(pending).Count==(cancelAt==1?0:1),"capture exact real pending prefix "+key);
   foreach(string file in new[]{"business-world.json","mobile-bootstrap-save.json"})File.Copy(Path.Combine(activeSave,file),Path.Combine(copy,file));
   pendingCopies.Add(key,(copy,pending.Sequence,Json(Qi()!),Json(host.Store.State.MobileBladeRootCombats![character]),Resources().Mp,Ledger().Gas!.Value,MobileBladeRootCombatPolicy.Impacts(pending).Count));
  }
  var pos=client.RepeatedPath!.Motion.Position;
  Check(client.RequestRepeatedPath(new(pos.X+.2f,0,pos.Z)),"actual47 cancellation "+display);
 }
 Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts[^1].Status!="pending"&&!client.BladeRootEndurancePending,"current root terminal "+display,15);
 var receipt=Ledger().Casts[^1];Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==197&&MobileWorldCodec.DecodeSpellStop(new(197,p.Packet.Payload)).SpellSerial==receipt.Serial),"wire197 flushed");
 var observed=Since(begin);var packets=observed.Where(p=>!p.Upload&&PlayerPacket(p.Packet)).Select(p=>p.Packet).ToArray();
 var impacts=MobileBladeRootCombatPolicy.Impacts(receipt);
 Check(observed.Count(p=>p.Upload&&p.Packet.Opcode==187)==1,"one actual uploaded187");
 var request=observed.Single(p=>p.Upload&&p.Packet.Opcode==187).Packet;
 var response=MobileWorldCodec.DecodeSpellCastResponse(new(188,packets.Single(p=>p.Opcode==188).Payload));
 Check(response.Error==0&&response.SpellSerial==receipt.Serial&&response.InstanceId!=0&&receipt.SourceSkillId==gs&&receipt.DisplaySkillId==display,"accepted188 source identity");
 Check(receipt.DefinitionId==(ly?MobileAggregatedQiRootContract.LieyangDefinitionId:MobileAggregatedQiRootContract.YangyanDefinitionId)&&receipt.AggregatedQi is not null,"new definition and persisted resource stamp");
 Check(receipt.Requirement!.WeaponType==1001&&receipt.MpBefore==mp&&receipt.MpAfter==mp-(ly?0:1)&&Resources().Mp==receipt.MpAfter&&Ledger().Gas==gas,"exact MP cost with unchanged independent Shaolin Gas");
 int expectedQi=ly?qiBefore-1:impacts.Count>0?Math.Min(3,qiBefore+1):qiBefore;
 long expectedRevision=qiRevision+(ly||impacts.Count>0?1:0);
 Check(Qi()!.Current==expectedQi&&Qi()!.Revision==expectedRevision&&client.AggregatedQi?.Current==expectedQi&&client.AggregatedQi?.Revision==expectedRevision,"durable and public qi match exact commit outcome");
 Check(Ledger().PlayerSkillBatch2PolicyId is null&&Ledger().PlayerSkillExtensionPolicyId is null,"new activation does not reinterpret old19/20 marker");
 var stop=MobileWorldCodec.DecodeSpellStop(new(197,packets.Single(p=>p.Opcode==197).Payload));
 Check(stop.SpellSerial==receipt.Serial&&stop.InstanceId==response.InstanceId&&stop.IsCanceled==(cancelAt>0),"real197 exact root terminal");
 int expectedHits=cancelAt==1?0:cancelAt==2?1:ly?2:1;
 Check(impacts.Count==expectedHits&&packets.Count(p=>p.Opcode==176)==expectedHits&&packets.Count(p=>p.Opcode==195)==(expectedHits>0?1:0),"one195 and source-plan actual176 count");
 var seq=packets.Where(p=>p.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Opcode).ToArray();
 var expected=new List<ushort>{188,193,194};if(expectedHits>0){expected.Add(195);expected.AddRange(Enumerable.Repeat((ushort)176,expectedHits));}expected.Add(197);
 Check(seq.SequenceEqual(expected),"ordered real stage and impact sequence");
 var hurts=packets.Where(p=>p.Opcode==176).Select(p=>MobileWorldCodec.DecodeUnitHurt(new(176,p.Payload))).ToArray();
 var witnesses=packets.Where(p=>p.Opcode==2961).Select(p=>p.Json<MobileTumoDemoState>().RootImpact).OfType<MobileBladeRootImpactWitness>().ToArray();
 Check(witnesses.Length==expectedHits&&witnesses.Select(w=>w.Ordinal).SequenceEqual(Enumerable.Range(1,expectedHits)),"each actual176 has ordered witness");
 for(int i=0;i<expectedHits;i++)
 {
  var impact=impacts[i];var trace=impact.Trace;var hurt=hurts[i];
  Check(trace.SourceSkillId==(ly?(i==0?1056:1069):2458)&&trace.DisplaySkillId==display&&hurt.SpellId==display&&hurt.Target==Target().Guid&&hurt.Attacker==client.HeroGuid&&hurt.Damage==trace.Damage&&hurt.FinalHp==trace.HpAfter,"public wire bound to source ordinal "+(i+1));
  Check(trace.HpBefore-trace.HpAfter==trace.Damage&&witnesses[i].Damage==trace.Damage&&witnesses[i].HpAfter==trace.HpAfter,"independent HP conservation ordinal "+(i+1));
  if(i>0)Check(trace.SeedBefore==impacts[i-1].Trace.SeedAfter&&trace.PhysicalAttack!.ExternalSeedBefore==impacts[i-1].Trace.PhysicalAttack!.ExternalSeedAfter,"continuous two RNG streams");
 }
 if(expectedHits>0)Check(host.CaptureOrdinaryCreature(8,targetUid).ResourceState.Hp==impacts[^1].Trace.HpAfter,"actual live NPC HP equals durable final trace");
 if(ly&&expectedHits>0)Check(receipt.LieyangTwo!.Impacts.Select(i=>i.ElapsedFromAcceptanceMs).Zip(new[]{333,599}).All(p=>p.First>=p.Second),"NEW monotonic schedule never earlier than333/599");
 if(cancelAt>0)
 {
  Check(receipt.Status=="cancelled","movement cancelled without refund");
  Until(()=>Actual().Queue.LastToken>cancelToken&&ActualIdle()&&client.RepeatedPath is{ActiveOperation:null,CanClick:true,Motion.Moving:false}&&client.MovementWritesCompleted,"real stop after cancellation");
  long end=Environment.TickCount64+1100;Until(()=>Environment.TickCount64>=end,"observe beyond complete schedule");
  long terminal=observed.Single(p=>!p.Upload&&p.Packet.Opcode==197).Timestamp;
  Check(!Since(begin).Any(p=>!p.Upload&&p.Timestamp>terminal&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 195 or 176),"no delayed second after cancelled197");
 }
 else Check(receipt.Status=="resolved","complete source plan resolved");
 Replay(request);return receipt;
}
void RejectOldHandshake(int version)
{
 using var old=new GameConnection();Check(old.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"legacy handshake TCP "+version);
 old.SendAsync(Op.AuthRegister,new AuthRequest{RequestId="catalog-"+version,Username="old"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N"),BladeRootEndurance=true,MultiCornerPath=true,PlayerRootCatalogVersion=version}).GetAwaiter().GetResult();
 AuthResult? result=null;long until=Environment.TickCount64+10000;while(result is null&&Environment.TickCount64<until){while(old.Incoming.TryDequeue(out var p))if(p.Opcode==Op.AuthResult)result=p.Json<AuthResult>();Thread.Sleep(2);}
 Check(result is{Success:false}&&result.Error==MobilePlayerRootExtensionContract.UpgradeError&&host.Store.State.Accounts.Count==0,"legacy catalog rejected before account creation "+version);
}
void RetireEnemyEngagement()
{
 // Ordinary leave/select retires the live enemy encounter, not the durable
 // role ledger. This keeps the skill fixture independent of medicine CAS.
 string gasBefore=Json(new{Ledger().Gas,Ledger().GasRevision,Ledger().Casts,Ledger().PlayerSkillExtensionPolicyId,Ledger().PlayerSkillExtensionSha256});
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"ordinary leave retires enemy engagement without healing");Enter(true);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} t&&client.IsBladeRootEnduranceTarget(t),"same authoritative target known in next selection");
 Check(Json(new{Ledger().Gas,Ledger().GasRevision,Ledger().Casts,Ledger().PlayerSkillExtensionPolicyId,Ledger().PlayerSkillExtensionSha256})==gasBefore,"same role gas, accepted casts and activation unchanged by ordinary reselection");
}
void NewCharacter()
{
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="新技"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"ordinary fresh character creation");character=created.CharacterId;
 Check(Ledger().PlayerSkillExtensionPolicyId is null&&Ledger().PlayerSkillExtensionSha256 is null&&Ledger().PlayerSkillBatch2PolicyId is null&&Ledger().Gas==10&&ResourcesForStored().Mp==100,"fresh grants unchanged and no extension activation");
 Enter(true);Check(client.BladeRootEnduranceState!.ActionCatalogVersion==23&&client.BladeRootEnduranceState.Definitions!.Take(13).Select(d=>d.DefinitionId).SequenceEqual(BladeRootEnduranceDefinitions.Catalog18All.Select(d=>d.DefinitionId)),"wire catalog retains frozen13 prefix");
 Equip(1001);var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} t&&client.IsBladeRootEnduranceTarget(t),"same known target");var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 StoredMobileMetricResources ResourcesForStored()=>host.Store.State.MobileMetricRecords[character].Resources;
}
try
{
 Check(BladeRootEnduranceDefinitions.Catalog18All.Count==13&&BladeRootCombatDefinitions.Catalog18All.Count==13,"frozen old13 definition counts");
 Check(MobileBladeRootCombatPolicy.EnduranceHash=="00ce7a640820db434bd09332f1230f08bb7cf5e86a09aa69cfe3daab1ee52105"&&Json(BladeRootEnduranceDefinitions.All.Take(13).ToArray())==Json(BladeRootEnduranceDefinitions.Catalog18All),"independently frozen historical world50 hash and all13 exact runtime definitions unchanged");
 Console.WriteLine("LEGACY_HASHES "+Json(new{MobileBladeRootCombatPolicy.Hash,MobileBladeRootCombatPolicy.FieldHash,MobileBladeRootCombatPolicy.EnduranceHash,definitions=BladeRootEnduranceDefinitions.Catalog18All}));
 host.StartAsync().GetAwaiter().GetResult();RejectOldHandshake(0);RejectOldHandshake(18);RejectOldHandshake(19);RejectOldHandshake(20);RejectOldHandshake(21);RejectOldHandshake(22);
 wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"actual loopback TCP via transparent observer");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.PlayerRootCatalogVersion==23,"ordinary authenticated candidate catalog23 register");NewCharacter();
 Equip(1005);RejectWire(11926,MobileLuohanRootContract.WeaponRequiredError);RejectWire(11931,MobileLuohanRootContract.WeaponRequiredError);
 Check(Qi() is null&&client.AggregatedQi is{Activated:false,Current:null,Revision:null},"wrong equipment cannot activate or grant qi");
 var first=Cast(11931);Check(Qi() is{Current:0,Revision:1},"first1056 activates and consumes initial1 atomically");
 Until(()=>client.BladeCooldownFor(11931).RemainingMs==0,"lieyang cooldown passed");RejectWire(11931,MobileAggregatedQiRootContract.InsufficientError);
 RetireEnemyEngagement();var primary=Cast(11926);Check(Qi()!.Current==1&&primary.RootImpact is not null,"yangyan primary gains once");
 RetireEnemyEngagement();Cast(11931,1);Check(Qi()!.Current==0,"preprimary cancelled lieyang still costs1");
 RetireEnemyEngagement();Cast(11926,1);Check(Qi()!.Current==0,"preprimary cancelled yangyan cannot gain");
 RetireEnemyEngagement();Cast(11926);RetireEnemyEngagement();Cast(11931,2);Check(Qi()!.Current==0,"cancel after first preserves cost and prevents second");
 Check(Ledger().Casts.Count==6&&Ledger().Gas==10&&Resources().Mp==97,"six ordinary casts exact MP3 and no Shaolin Gas mutation");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"ordinary leave before cold");
 var exact=Json(host.Store.State);CaptureWire("pre-cold");client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;host=NewHost();
 Check(Json(host.Store.State)==exact,"cold restart whole state, extension activation, resources, RNG and receipts unchanged");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"cold actual TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold ordinary login");Enter(true);Refresh();
 Check(!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 176 or 188 or 193 or 194 or 195 or 197),"cold does not replay accepted or cancelled stages");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"cold leave");CaptureWire("cold");client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;
 foreach(var (key,pending) in pendingCopies)
 {
  activeSave=pending.Path;host=NewHost();Check(Json(Qi()!)==pending.Qi,"cold pending constructor retains exact qi owner "+key);
  host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"cold pending actual TCP "+key);
  Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold pending ordinary login "+key);Enter(true);Refresh();
  Until(()=>Ledger().Casts.Single(c=>c.Sequence==pending.Sequence).Status=="cancelled","cold current-less plan explicitly cancelled "+key);
  var c=Ledger().Casts.Single(c=>c.Sequence==pending.Sequence);
  Check(c.Reason=="interrupted_scope_or_cold_load"&&MobileBladeRootCombatPolicy.Impacts(c).Count==pending.Impacts,"cold retains exact already committed source prefix "+key);
  Check(Json(Qi()!)==pending.Qi&&Resources().Mp==pending.Mp&&Ledger().Gas==pending.Gas&&Json(host.Store.State.MobileBladeRootCombats![character])==pending.Rng,"cold no refill refund gain or RNG redraw "+key);
  long until=Environment.TickCount64+1800;Until(()=>Environment.TickCount64>=until,"observe past cold pending stop "+key);
  Check(!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 176 or 188 or 193 or 194 or 195 or 197)&&Json(Qi()!)==pending.Qi,"cold pending emits zero replayed stages or delayed qi "+key);
  Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"cold pending ordinary leave "+key);CaptureWire("cold-pending-"+key);client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;
 }
 for(int i=3;i<args.Length;i++)
 {
  string old=Path.GetFullPath(args[i]);string file=Path.Combine(old,"business-world.json"),marker=Path.Combine(old,"mobile-bootstrap-save.json");var a=File.ReadAllBytes(file);var b=File.ReadAllBytes(marker);var before=JsonSerializer.Deserialize<OnlineState>(a,BusinessStore.Json)!;
  Check(before.MobileTumoWorld!.Sha256==MobileBladeRootCombatPolicy.EnduranceHash&&before.MobileTumoCasts!.Values.All(l=>l.PlayerSkillBatch2PolicyId is null)&&before.Characters.Count>0,"historical fixture has no batch2 activation "+i);
  using var hold=new HostDisposer(new BusinessServer(new(business,old,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options)));
  Check(Json(hold.Host.Store.State)==Json(before),"historical cold entire semantic state unchanged "+i);hold.Host.DisposeAsync().AsTask().GetAwaiter().GetResult();
  Check(a.SequenceEqual(File.ReadAllBytes(file))&&b.SequenceEqual(File.ReadAllBytes(marker)),"historical save and marker byte-for-byte unchanged "+i);
 }
 File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,checks,sourceSkills=new[]{2458,1056,1069},displaySkills=new[]{11926,11931},qiPolicy=MobileAggregatedQiRootContract.PolicyId,secondaryDispatched=true,procDispatched=false,actualPendingCopies=pendingCopies.Count,coldPendingPrefixRetained=true,transport="actual BusinessServer loopback TCP and production client; transparent packet observation",testSubstitutes="none for production state, clock, resource, arithmetic or transport; reflection used to inspect live owner/speed and advance client issued-serial bookkeeping for negative requests bypassing local preflight; Host and incoming frames are never substituted",damageOracle="HP conservation and actual committed target/wire agreement; not independent mathematical fidelity proof",originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
 File.WriteAllText(Path.Combine(output,"private-resume.json"),JsonSerializer.Serialize(new{username,password,character,save,syntheticCloudTestOnly=true}));
 Console.WriteLine($"FINALPASS AGGREGATED_QI_TCP {checks} real TCP qi and source1056/1069 double impact");
}
catch(Exception ex)
{
 Directory.CreateDirectory(output);CaptureWire("failure");File.WriteAllText(Path.Combine(output,"failure.txt"),ex.ToString());
 Console.WriteLine("FAILURE_STATE "+Json(new{phase=client.Phase.ToString(),client.Failure,client.BladeRootEnduranceError,state=client.BladeRootEnduranceState,medicine=client.RootMedicine,casts=character==0?null:Ledger()}));throw;
}
finally{AppDomain.CurrentDomain.FirstChanceException-=observedError;client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}
internal sealed class HostDisposer(BusinessServer host):IDisposable {public BusinessServer Host=>host;public void Dispose()=>host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
