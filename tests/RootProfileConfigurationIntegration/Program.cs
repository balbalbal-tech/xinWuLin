using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileMetric;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Packet=Jianxia2.Shared.Packet;
if(args.Length==5&&args[0]=="--failed-recovery"){ColdHostChecks.RunFailedRecovery(args[1],args[2],args[3],args[4]);return;}
if(args.Length==5&&args[0]=="--cold"){ColdHostChecks.Run(args[1],args[2],args[3],args[4]);return;}
if(args.Length!=4)throw new ArgumentException("source-root maps readonly-generated-fixture-directory fresh-private-output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),fixture=Path.GetFullPath(args[2]),output=Path.GetFullPath(args[3]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh-output-required");Directory.CreateDirectory(save);
var exceptions=new System.Collections.Concurrent.ConcurrentQueue<string>();
EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> observe=(_,e)=>
{
 string code=e.Exception.Message;
 if(e.Exception is InvalidDataException or InvalidOperationException or OverflowException && code.Length is >0 and <=160 && code.All(c=>char.IsAsciiLetterOrDigit(c)||c=='_'))
 {while(exceptions.Count>=24)exceptions.TryDequeue(out var ignored);exceptions.Enqueue(e.Exception.GetType().Name+":"+code);}
};
AppDomain.CurrentDomain.FirstChanceException+=observe;
int checks=0;void Check(bool v,string label){if(!v)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string file=Path.Combine(save,"business-world.json"),sourceFile=Path.Combine(fixture,"business-world.json");byte[] original=File.ReadAllBytes(sourceFile);
var state=FixturePreparation.Prepare(original,out uint id,out string password);string username=state.Characters[id].Account;
string legacyCasts=JsonSerializer.Serialize(state.MobileTumoCasts![id].Casts,BusinessStore.Json),legacyMedicine=JsonSerializer.Serialize(state.MobileMetricRecords[id].RootMedicine,BusinessStore.Json),legacyExtension=JsonSerializer.Serialize(state.MobileTumoWeapons![id].RootWeaponExtension,BusinessStore.Json);
File.WriteAllBytes(file,JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json));File.Copy(Path.Combine(fixture,"mobile-bootstrap-save.json"),Path.Combine(save,"mobile-bootstrap-save.json"));
byte[] oldIndex=FixturePreparation.InstallNewMedicineFixture();var clock=new TestClock();clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(state,id)+10000));
long ms=0;bool advance=true;var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer Host(){var h=FixturePreparation.Host(root,maps,save,clock);h.BeforeMobilePlayerPublishForTest=(r,p)=>owners[uint.Parse(p.Input.CharacterId)]=(r,p);return h;}
MobileBootstrapClient Client()=>new(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableMultiCornerPath:true,enableBladeRootEndurance:true,monotonicMilliseconds:()=>ms);
BusinessServer host=Host();MobileBootstrapClient client=Client();BladeRootWireProbe? wire=null;
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
void Until(Func<bool> done,string label,bool pump=true,int seconds=25)
{
 long deadline=Environment.TickCount64+seconds*1000;
 while(true)
 {
  if(advance){clock.Advance(5);ms+=5;}host.PollMobileBootstrapOnce();
  if(pump){client.Pump();if(advance)client.AdvanceRepeated(0.005);}
  if(done())return;
  if((pump&&client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)||Environment.TickCount64>deadline)
  {
   Console.WriteLine("SAFE_DIAGNOSTICS "+JsonSerializer.Serialize(new{Phase=client.Phase.ToString(),client.Failure,Close=client.Connection.CloseReason,SymbolicExceptions=exceptions.ToArray(),Cast=host.Store.State.MobileTumoCasts![id].Casts.Select(c=>new{c.Status,c.DisplaySkillId,c.ManaCost,c.MpBefore,c.MpAfter}).ToArray(),Opcodes=wire?.Observations.TakeLast(35).Select(x=>(x.Upload?"C":"S")+x.Packet.Opcode).ToArray(),host.Store.WholeTransitionUnpublished}));
   throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+client.BladeRootEnduranceError+":"+host.MobileAdmissionDiagnostics.LastFailure);
  }
  Thread.Sleep(1);
 }
}
T Call<T>(ushort op,Versioned request)where T:Versioned
{string rid=client.SendControl(op,request);T? result=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==rid)result=(T)r.Value;return result is not null;},"control-"+op);return result!;}
void Enter(bool configured)
{
 wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"real loopback TCP connected");
 var auth=Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.PlayerRootCatalogVersion==45&&auth.RootMedicineSelectedVersion==2&&auth.ConfiguredEquipmentSha256==ConfiguredEquipmentManifest.Sha256,"real AuthResult agrees catalog45 medicine2 configured capability");
 var selected=Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id});Check(selected.Success,"real CharacterSelect accepted");
 Check(configured?selected.ConfiguredEquipment?.Items.Count==1:selected.ConfiguredEquipment is null,"selection view matches actual configured ledger presence");
 Until(()=>client.Phase==MobileBootstrapPhase.Loading,"map44");Check(client.CompleteMapLoad(client.ScopeEpoch),"real map45 submitted");
 Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.EquipmentState is not null&&client.RepeatedPath is not null,"world82 inventory56");
 client.RepeatedPath!.SetNavigation(NavigationMesh.Load(Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath)));
 Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted&&client.BladeRootEnduranceState is{Saved:true,Status:not("loading" or "save_pending"),TargetKnown:true},"current root state target");
 Check(client.EnteredMap!.InstanceGuid.MapId==8&&client.BladeRootEnduranceState!.ActionCatalogVersion==45,"actual map8 supported root catalog45");
 Until(()=>!client.NativeClock.Pending,"clock idle");long pong=client.NativeClock.PongCount;clock.Advance(1001);ms+=1001;Until(()=>client.NativeClock.PongCount>pong,"clock fence");
 Check(client.EquipmentState!.Items.Count==(configured?6:5),"actual inventory includes exact legacy1/2/3/8/9 and optional configured instance");
}
New_OrdinaryObject Target()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28732,10))??throw new InvalidDataException("target_absent");
void Approach()
{
 if(client.BladeTargetLocallyInRange(Target())==true)return;
 var target=host.CaptureOrdinaryCreature(8,28732);Check(client.RequestRepeatedPath(new(target.Position.X,0,target.Position.Z)),"real47 approach submitted");
 Until(()=>client.MovementWritesCompleted&&!client.RepeatedPath!.Motion.Moving&&client.BladeTargetLocallyInRange(Target())==true,"actual47/49 approach idle",seconds:80);
}
int RuntimeMp(){lock(Gate()){var o=owners[id];return o.Registry.CaptureMetric(o.Handle).Resources.Mp;}}
StoredMobileTumoCast Cast(string label)
{
 Approach();Until(()=>client.CanCastBladeRootEndurance(Target(),11036),label+" cast ready");
 // Observe the debit transaction before advancing native frames that may regenerate resources.
 advance=false;
 int before=host.Store.State.MobileMetricRecords[id].Resources.Mp,count=host.Store.State.MobileTumoCasts![id].Casts.Count;int observations=wire!.Observations.Count;
 Check(client.TryCastBladeRootEndurance(Target(),11036),label+" real187 sent through public client");
 Until(()=>host.Store.State.MobileTumoCasts![id].Casts.Count==count+1&&RuntimeMp()==host.Store.State.MobileTumoCasts[id].Casts[^1].MpAfter&&client.Presentation.CurrentMp==host.Store.State.MobileTumoCasts[id].Casts[^1].MpAfter,label+" accepted debit and actual85 before advancing native frames");
 var accepted=host.Store.State.MobileTumoCasts![id].Casts[^1];
 Check(accepted.MpBefore==before&&RuntimeMp()==accepted.MpAfter&&client.Presentation.CurrentMp==accepted.MpAfter&&host.Store.State.MobileMetricRecords[id].Resources.Mp==accepted.MpAfter,label+" exact accepted debit live Registry client85 and save agree");
 advance=true;
 Until(()=>host.Store.State.MobileTumoCasts![id].Casts[^1].Status=="resolved"&&!client.BladeRootEndurancePending,label+" resolved wire stages");
 var receipt=host.Store.State.MobileTumoCasts![id].Casts[^1];var definition=BladeRootEnduranceDefinitions.Find(11036,true)!;
 Check(receipt.SourceSkillId==24&&receipt.ManaCost==definition.ManaCost&&receipt.MpBefore==before&&receipt.MpAfter==before-definition.ManaCost&&MobileBladeManaV2Contract.IsV2(receipt.DefinitionId),label+" authoritative v2 cost receipt");
 Console.WriteLine("SAFE_MP "+JsonSerializer.Serialize(new{Stage=label,Before=before,ReceiptAfter=receipt.MpAfter,Registry=RuntimeMp(),Client85=client.Presentation.CurrentMp,Save=host.Store.State.MobileMetricRecords[id].Resources.Mp}));
 Check(RuntimeMp()==client.Presentation.CurrentMp&&RuntimeMp()==host.Store.State.MobileMetricRecords[id].Resources.Mp,label+" post-resolution live Registry client85 save agree including native recovery");
 var observed=wire.Observations.Skip(observations).ToArray();Check(observed.Any(x=>x.Upload&&x.Packet.Opcode==187)&&observed.Any(x=>!x.Upload&&x.Packet.Opcode==188)&&observed.Any(x=>!x.Upload&&x.Packet.Opcode==197),label+" observed actual TCP request acceptance stop");
 var downstream=observed.Where(x=>!x.Upload).Select(x=>x.Packet).ToArray();
 Check(downstream.Where(p=>p.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Opcode).SequenceEqual(new ushort[]{188,193,194,195,176,197}),label+" actual FIFO acceptance chant channel cast hurt stop");
 var mana85=downstream.Where(p=>p.Opcode==85&&new PacketReader(p.Payload).Guid()==client.HeroGuid)
  .Select(p=>AttributeCodec.Decode(new(p.Opcode,p.Payload),ObjectPropertyType.Hero)).SelectMany(u=>u.Values.Where(v=>v.Index==5).Select(v=>v.AsSigned64())).ToArray();
 Check(mana85.Contains(receipt.MpAfter)&&mana85.Last()==RuntimeMp(),label+" real85 sequence contains exact debit then current authoritative mana");
 var heartbeat=host.MobileLastMetricHeartbeatResult;
 Check(RuntimeMp()==receipt.MpAfter||heartbeat is{Heartbeat.Disposition:FiniteHeartbeatDisposition.SourceReturned,Heartbeat.BoundaryPc:0x5aaec4}&&heartbeat.Snapshot.Resources.Mp==RuntimeMp(),label+" any subsequent mana recovery is from accepted source heartbeat snapshot");
 var witness=downstream.Where(p=>p.Opcode==2961).Select(p=>p.Json<MobileTumoDemoState>().RootImpact).Single(x=>x is not null)!;
 Check(witness.DefinitionId==receipt.DefinitionId&&witness.Damage==receipt.RootImpact!.Trace.Damage&&witness.HpAfter==receipt.RootImpact.Trace.HpAfter&&MobileBladeRootEnduranceContract.IsWitnessShapeValid(witness),label+" exact cost-v2 committed witness consumed across true TCP");
 return receipt;
}
void AssertLegacyLedgers()
{
 var s=host.Store.State;var med=s.MobileMetricRecords[id].RootMedicine!;
 Check(JsonSerializer.Serialize(s.MobileTumoCasts![id].Casts.Take(1),BusinessStore.Json)==legacyCasts,"preexisting legacy skill receipt unchanged");
 Check(JsonSerializer.Serialize(med with{Version=1,Revision=med.ExecutionV2!.LegacyRevision,ExecutionV2=null},BusinessStore.Json)==legacyMedicine,"medicine v1 history reconstructs byte-identical canonical record");
 Check(JsonSerializer.Serialize(s.MobileTumoWeapons![id].RootWeaponExtension,BusinessStore.Json)==legacyExtension,"old8/9 extension receipt unchanged");
 Check(MobileTumoEquipmentPolicy.LegacyInstances(s,id).Select(i=>i.SourceInstanceId).SequenceEqual(new long[]{1,2,3,8,9}),"validated legacy supply projection keeps exact1/2/3/8/9 despite configured item");
 Check(med.Uses.Count==2&&med.ExecutionV2!.Uses.Count==1&&MobileRootMedicinePolicy.HpUsed(s,id)==1&&MobileRootMedicinePolicy.MpUsed(s,id)==2,"mixed medicine ledgers retain single finite quota");
 BusinessStore.Validate(s);
}
try
{
 Check(MobileMedicineDefinitionRegistry.Active().Select(d=>d.Percent).SequenceEqual(new[]{61,62}),"trusted NEW full-row medicine configuration61/62 active only in test output");
 host.StartAsync().GetAwaiter().GetResult();Enter(false);var first=Cast("before configured grant");
 Check(client.TryRequestRootMedicineState(),"v2 medicine state TCP requested");Until(()=>!client.RootMedicine.Pending&&client.RootMedicine.State==MobileMedicineLoadState.Ready,"medicine initial state");
 var mp=client.RootMedicine.Value!.Items.Single(x=>x.SourceInstanceId==6);int beforeMedicine=RuntimeMp();
 Check(client.TryUseRootMedicine(mp),"v2 medicine real authorization/use submitted");Until(()=>!client.RootMedicine.Pending&&client.RootMedicine.State is MobileMedicineLoadState.Ready or MobileMedicineLoadState.Error,"medicine actual transaction");
 Check(client.RootMedicine.State==MobileMedicineLoadState.Ready,"v2 medicine execution succeeded:"+client.RootMedicine.Error);
 var use=host.Store.State.MobileMetricRecords[id].RootMedicine!.ExecutionV2!.Uses.Single();int expected=Math.Min(110,beforeMedicine+68);
 Check(use.Execution!.Percent==62&&use.MpBefore==beforeMedicine&&use.MpAfter==expected&&expected!=Math.Min(110,beforeMedicine+66),"configured62 percent actual recovery differs from old60 percent");
 Check(RuntimeMp()==expected&&client.Presentation.CurrentMp==expected&&host.Store.State.MobileMetricRecords[id].Resources.Mp==expected,"v2 medicine live Registry client85 receipt save agree");AssertLegacyLedgers();
 client.Dispose();wire!.Dispose();wire=null;host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 host=Host();string priorGrant=FixturePreparation.Canonical(host.Store.State);var s=host.Store.State;int generation=s.AdventurePlayers[id].CharacterGeneration;
 const string key="gs-0-3-10005-base-blade-v1";var approval=ConfiguredWeaponGrantApproval.Authorize(id,generation,key,new HashSet<uint>{id},new HashSet<string>{key},1);
 string op=ConfiguredWeaponCatalog.Hash("NEW-cross-root-configured-grant"),request=ConfiguredWeaponCatalog.Hash("NEW-cross-root-configured-request");
 long grantedAt=Math.Max(clock.GetUtcNow().ToUnixTimeMilliseconds(),MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(s,id)+1);
 var granted=host.Store.CommitConfiguredWeaponGrant(approval,op,request,grantedAt,()=>{});
 Check(FixturePreparation.Canonical(s)!=priorGrant&&granted.Instance.SourceInstanceId==10&&s.AdventurePlayers[id].Inventory.NextInstanceId==11&&s.ConfiguredWeaponNextWireV2==0x90000002u,"actual Store durable grant allocates disjoint instance10 and wire counter");
 Check(ConfiguredWeaponProjection.EquippedBaseContribution(s,id)==(0,0)&&s.AdventurePlayers[id].Inventory.Equipment[2]==1,"new item in bag contributes no base attributes and old blade stays equipped");
 var all=MobileRootWeaponExtensionPolicy.CompleteIdentifiers(MobileWeaponSupplyPolicy.AllIdentifiers(s),MobileRootWeaponExtensionPolicy.AllMedicineGrantIdentities(s));
 Check(all.Select(x=>x.Guid).Distinct().Count()==all.Count()&&all.Select(x=>x.Serial).Distinct().Count()==all.Count(),"configured weapon identifiers do not collide with old weapons or medicine grants");AssertLegacyLedgers();
 client=Client();host.StartAsync().GetAwaiter().GetResult();Enter(true);var second=Cast("configured item in bag");
 Packet captured=wire!.Observations.Last(x=>x.Upload&&x.Packet.Opcode==187).Packet;
 Check(client.EquipmentState!.Items.Single(x=>x.TypeId==900005).Storage==1,"actual TCP inventory contains NEW configured item in bag");
 var equipment=client.EquipmentState!;var currentWire=wire!;
 Check(client.RequestEquipment(equipment,equipment.Items.Single(x=>x.TypeId==900005)),"actual98 requests configured item equip");
 Until(()=>!equipment.Busy&&equipment.Items.Single(x=>x.TypeId==900005).Storage==0&&client.BladeRootEnduranceState?.Weapon?.Type==900005,"actual106/99/417 configured equip");
 Check(ConfiguredWeaponPolicy.IsEquipped(s,id)&&s.AdventurePlayers[id].Inventory.Equipment[2]==10,"actual server inventory selected configured instance10");
 var contribution=ConfiguredWeaponProjection.EquippedBaseContribution(s,id);Check(contribution.PhysicalPacked==granted.Instance.PhysicalPacked&&contribution.MagicPacked==granted.Instance.MagicPacked,"configured equipped GS base contribution reads actual new instance");
 Check(!client.TryCastBladeRootEndurance(Target(),11036),"public client refuses new cast with combat-unsupported configured weapon");
 // Exact old TCP operation replay while the new item is equipped must only publish current state.
 advance=false;string prior=FixturePreparation.Canonical(s);byte[] disk=File.ReadAllBytes(file);int runtimeMp=RuntimeMp();long sequence=client.BladeRootEnduranceState!.StateSequence;
 client.Connection.SendPacketAsync(captured).GetAwaiter().GetResult();Until(()=>client.BladeRootEnduranceState!.StateSequence>sequence,"exact187 historical replay while configured equipped");
 Check(FixturePreparation.Canonical(s)==prior&&disk.SequenceEqual(File.ReadAllBytes(file))&&RuntimeMp()==runtimeMp&&equipment.Items.Single(x=>x.Storage==0).TypeId==900005,"real TCP exact replay neither debits nor overwrites current configured equipment");
 var historical=s.MobileTumoCasts![id].Casts.First();var replay=MobileTumoDemoPolicy.StageAccept(s,id,generation,historical.OperationId,historical.RequestHash,historical.Serial,historical.AcceptedMs,historical.MpBefore,historical.MaxMp,historical.TargetCreation,MobileTumoDemoPolicy.DefinitionFor(s,historical),historical.TargetSessionEpoch,historical.TargetUid);
 Check(replay==historical&&FixturePreparation.Canonical(s)==prior,"direct Store preexisting historical receipt replay leaves current state unchanged");
 bool denied=false;try{ConfiguredWeaponPolicy.RequireLegacyCombat(s,id);}catch(InvalidOperationException e)when(e.Message=="configured_equipment_combat_unsupported"){denied=true;}Check(denied,"direct Store explicitly refuses configured-weapon combat contract");
 // A hostile fresh request is sent as real187, bypassing only client UX preflight, not server guards.
 var newCast=MobileWorldCodec.DecodeSpellCastRequest(new(captured.Opcode,captured.Payload)) with{SpellSerial=uint.MaxValue-1};var packet=MobileWorldCodec.EncodeSpellCastRequest(newCast);int start=currentWire.Observations.Count;
 client.Connection.SendPacketAsync(new(packet.Opcode,packet.Payload)).GetAwaiter().GetResult();
 Until(()=>currentWire.Observations.Skip(start).Any(x=>!x.Upload&&x.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,x.Packet.Payload)).SpellSerial==newCast.SpellSerial),"real187 unsupported fresh cast rejection",pump:false);
 var denial=currentWire.Observations.Skip(start).First(x=>!x.Upload&&x.Packet.Opcode==188);Check(MobileWorldCodec.DecodeSpellCastResponse(new(188,denial.Packet.Payload)) is{Error:1,InstanceId:0},"actual188 rejects unsupported fresh cast before acceptance");
 Check(FixturePreparation.Canonical(s)==prior&&disk.SequenceEqual(File.ReadAllBytes(file))&&RuntimeMp()==runtimeMp,"unsupported real TCP cast leaves whole state disk MP and ledger unchanged");AssertLegacyLedgers();
 string finalHash=FixturePreparation.Hash(s);int finalMp=s.MobileMetricRecords[id].Resources.Mp;long nextInstance=s.AdventurePlayers[id].Inventory.NextInstanceId;uint? nextWire=s.ConfiguredWeaponNextWireV2;
 client.Dispose();wire!.Dispose();wire=null;host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 host=Host();Check(FixturePreparation.Hash(host.Store.State)==finalHash,"same-process actual Host cold-open preserves complete final state");host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 var child=new System.Diagnostics.ProcessStartInfo(Environment.ProcessPath!){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
 foreach(string a in new[]{Assembly.GetExecutingAssembly().Location,"--cold",root,maps,save,finalHash})child.ArgumentList.Add(a);
 using(var process=System.Diagnostics.Process.Start(child)!)
 {string stdout=process.StandardOutput.ReadToEnd(),stderr=process.StandardError.ReadToEnd();process.WaitForExit();Console.Write(stdout);Console.WriteLine("COLD_PROCESS_EXIT "+process.ExitCode);if(process.ExitCode!=0)throw new Exception("cold-process-failed:"+stderr);Check(stdout.Contains("PASS distinct-process actual Host"),"distinct OS process cold-read verified");}
 Check(original.SequenceEqual(File.ReadAllBytes(sourceFile)),"read-only original synthetic fixture unchanged");
 Console.WriteLine(JsonSerializer.Serialize(new{Result="PASS",Checks=checks,Catalog=45,WorldVersion=53,MedicineVersion=2,EquipmentVersion=4,FinalMp=finalMp,NextInstance=nextInstance,NextWire=nextWire,OriginalFixtureSha256=Convert.ToHexString(SHA256.HashData(original)),ExecutableSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Assembly.GetExecutingAssembly().Location))),HostSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(BusinessServer).Assembly.Location)))}));
 Console.WriteLine($"FINALPASS RootProfileConfigurationIntegration {checks}; actual TCP cast medicine select equip replay refusal; direct Store trusted grant and historical replay; distinct-process cold Host; no NPC-health/task-flow mixture or GUI claim");
}
finally
{
 client.Dispose();wire?.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 File.WriteAllBytes(Path.Combine(MobileMedicineDefinitionRegistry.DirectoryPath,"execution-profiles.v2.json"),oldIndex);
 AppDomain.CurrentDomain.FirstChanceException-=observe;
}
