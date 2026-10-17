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
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatFuhu:true,enableCombatMedicine:true,enableCombatHpMedicine:true,enableCombatMedicineShortcut:true,enableCombatHpMedicineShortcut:true,enableCombatRetaliation:true);
BusinessServer NewHost()=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatFuhu:true,EnableCombatMedicine:true,EnableCombatHpMedicine:true,EnableCombatMedicineShortcut:true,EnableCombatHpMedicineShortcut:true,EnableCombatRetaliation:true)),clock);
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
void Story(Func<bool> request,ushort op){Check(request(),"actual261 request");Until(()=>client.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"2107");Check(client.Starter261.Reply is{Accepted:true,Saved:true} r&&r.RequestOpcode==op,"actual261 saved");}
void Practice(Func<bool> request,string label){Check(request(),label+" submitted");Until(()=>client.CombatPractice.State is MobileCombatPracticeLoadState.Ready or MobileCombatPracticeLoadState.Error,"practice response");Check(client.CombatPractice.State==MobileCombatPracticeLoadState.Ready&&client.CombatPractice.Lesson is{Saved:true},label+" saved:"+client.CombatPractice.Error);}
void Medicine(Func<bool> request,string label){Check(request(),label+" submitted");Until(()=>client.Medicine.State is MobileMedicineLoadState.Ready or MobileMedicineLoadState.Error,"medicine response:"+label);Check(client.Medicine.State==MobileMedicineLoadState.Ready&&client.Medicine.Value is{Saved:true},label+" saved:"+client.Medicine.Error);}
void Shortcut(Func<bool> request,string label)
{
 long before=client.MedicineShortcut.Sequence;Check(request(),label+" submitted original433");
 Until(()=>client.MedicineShortcut.Sequence>before&&client.MedicineShortcut.State==MobileMedicineShortcutLoadState.Ready,"matching original434:"+label);
 Check(client.MedicineShortcut.Slots.Count==33&&client.MedicineShortcut.Slots.Where((_,i)=>i!=30&&i!=31).All(x=>x is null),label+" complete33 preserves other31");
}
StoredMobileMedicineShortcut HpShortcutOwner()=>host.Store.State.MobileMetricRecords[character].HpMedicineShortcut??throw new Exception("HP shortcut owner missing");
StoredMobileHpMedicine HpMedicineOwner()=>host.Store.State.MobileMetricRecords[character].HpMedicine??throw new Exception("HP medicine owner missing");
StoredMobileMedicine MedicineOwner()=>host.Store.State.MobileMetricRecords[character].Medicine??throw new Exception("medicine owner missing");
StoredMobilePracticeSkill Skill()=>host.Store.State.MobileMetricRecords[character].PracticeSkill??throw new Exception("actual practice owner missing");
try
{
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual local TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"actual auth");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="练习甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual selection");Enter();WalkTo(74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(host.Store.State.AdventurePlayers[character].Experience==10,"earned original261 EXP10");Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"level2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var timerDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<timerDue)clock.SetUtc(timerDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState,"practice state");Practice(client.TryOpenCombatPractice,"practice open");Practice(client.TryLearnCombatPractice,"practice learn");Check(Skill().Learning.ActualLevel==2&&Skill().Learning.SkillId==35&&Skill().Learning.SkillLevel==1&&Skill().Gas==10,"actual level2 GS35L1 practice owner Gas10");
 int learnedGas=Skill().Gas;uint learnedProbability=Skill().ProbabilitySeed,learnedBytes=Skill().ByteSeed;int learnedCasts=Skill().Casts.Count;
 Practice(()=>client.TryOpenCombatPractice(46),"Fuhu real open46");Practice(()=>client.TryLearnCombatPractice(46),"Fuhu real learn46");
 Check(Skill().FuhuLearning is {SkillId:46,SkillLevel:1,ActualLevel:2},"actual durable L2 FuhuL1 learning receipt");
 Check(Skill().Gas==learnedGas&&Skill().ProbabilitySeed==learnedProbability&&Skill().ByteSeed==learnedBytes&&Skill().Casts.Count==learnedCasts,"Fuhu learning preserves Gas RNG cast sequence");
 Check(client.CombatPractice.Lesson!.Learned.Select(x=>x.Id).Order().SequenceEqual(new[]{35,46}),"actual learned35 and46 state without Second capability");
 Check(client.Presentation.CurrentMp==100&&client.Presentation.CurrentMaxMp==100,"actual cold82 mana100");
 Medicine(client.TryRequestMedicineState,"teacher medicine state");Medicine(client.TryOpenMedicine,"actual teacher HP medicine contact");Medicine(client.TryClaimHpMedicine,"actual HP grant99 first");
 Check(client.Medicine.HpItem is{SourceInstanceId:1,SourceGeneration:1,Storage:1,Slot:7,Count:99,DisplayTypeId:34501,CanEquip:false},"actual HP102 independent source-bound inventory");
 Check(HpMedicineOwner().Grant.InventorySlot==1&&HpMedicineOwner().Uses.Count==0,"HP grant independent durable receipt");
 Until(()=>client.MedicineShortcut.State==MobileMedicineShortcutLoadState.Ready,"HP-first original434 initialization");
 Check(host.Store.State.MobileMetricRecords[character].MedicineShortcut is null&&HpShortcutOwner().InstanceId==1&&client.MedicineShortcut.Slots.All(x=>x is null),"HP-first independent shortcut owner without MP grant");
 Shortcut(client.TryBindHpMedicineShortcut,"NEW HP31 manual binding");
 Check(client.MedicineShortcut.Slots[31]==34501&&client.MedicineShortcut.Slots[30] is null,"actual HP31 type and MP30 untouched");
 string hpShortcutBeforeMp=JsonSerializer.Serialize(HpShortcutOwner());
 Medicine(client.TryRequestMedicineState,"refresh contact after HP shortcut save");
 Medicine(client.TryOpenMedicine,"actual teacher MP medicine contact");Medicine(client.TryClaimMedicine,"actual MP grant99 second");
 Check(client.Medicine.Item is{SourceInstanceId:2,SourceGeneration:1,Storage:1,Slot:6,Count:99,DisplayTypeId:34511,CanEquip:false},"real102 medicine separate source-bound inventory");
 Check(client.EquipmentState!.Items.Count==6&&client.EquipmentState.Items.All(x=>x.Slot!=6||x.Storage!=1),"unchanged six-item equipment domain");
 Check(MedicineOwner().Grant.Quantity==99&&MedicineOwner().Grant.InventorySlot==0&&MedicineOwner().Grant.WireSlot==6&&MedicineOwner().Uses.Count==0,"actual one-time grant ledger and original source cell");
 Check(JsonSerializer.Serialize(HpShortcutOwner())==hpShortcutBeforeMp,"MP grant and own initialization preserve HP shortcut ledger");
 Shortcut(client.TryBindMedicineShortcut,"preserved MP30 manual binding");
 Check(client.MedicineShortcut.Slots[30]==34511&&client.MedicineShortcut.Slots[31]==34501,"single434 composes independent MP30 HP31 owners");
 Check(JsonSerializer.Serialize(HpShortcutOwner())==hpShortcutBeforeMp,"MP binding preserves entire HP shortcut owner");
 string mpShortcutBeforeClear=JsonSerializer.Serialize(host.Store.State.MobileMetricRecords[character].MedicineShortcut);
 Shortcut(client.TryClearHpMedicineShortcut,"explicit HP31 clear");
 Check(client.MedicineShortcut.Slots[31] is null&&client.MedicineShortcut.Slots[30]==34511&&HpShortcutOwner().InstanceId==1,
     "HP clear preserves independent grant identity and MP30 binding");
 Shortcut(client.TryBindHpMedicineShortcut,"HP31 rebind actual live inventory");
 Check(JsonSerializer.Serialize(host.Store.State.MobileMetricRecords[character].MedicineShortcut)==mpShortcutBeforeClear,
     "HP clear and rebind preserve complete MP shortcut ledger");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual west map");
 Practice(client.TryRequestCombatPracticeState,"west practice state");var guid=ObjGuid.Create(28732,10);Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual target82");var scope=client.OrdinaryScope!;var target=scope.Registry.FindController(guid)!;var identity=target.CreationIdentity;
 var body=target.Snapshot().Body;Check(body.Unit.CharPrototypeId==1183&&body.Locatable.ModelId==4058&&body.Values64[3]==144&&body.Values64[4]==144,"actual target configuration and HP144");
 WalkTo(34.0999984741f,52.2999992371f,1);
 ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target,46),"actual Fuhu ready");
 int castCount=Skill().Casts.Count;long hp=host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp;int events=client.CombatPracticeEvents.Count;
 var heroCreation=client.Presentation.Hero;var attributes=client.HeroAttributes!;var manaUpdates=new List<long>();
 attributes.PropertyChanged+=index=>{if(index==1005)manaUpdates.Add(checked((long)attributes.ReadRaw(5)));};
 uint byteBefore=Skill().ByteSeed;int gasBefore=Skill().Gas;
 Check(client.TryCastCombatPractice(target,46),"actual187 Fuhu root46");
 Until(()=>Skill().Casts.Count==castCount+1&&Skill().Casts[^1].Status!="pending","actual Fuhu source resolution");
 var receipt=Skill().Casts[^1];Check(receipt.RootSkill==46&&receipt.Sequence==castCount+1,"durable exact root46 and sequence");
 Check(receipt.Impacts.Count==1&&receipt.Impacts[0].StageSkill==46&&receipt.GasAfter==receipt.GasBefore&&Skill().Gas==gasBefore,"one real Fuhu impact and unchanged Gas");
 uint expectedBytes=byteBefore;
 for(int i=0;i<3;i++){uint c=(expectedBytes>>16)&255;expectedBytes=(expectedBytes&0xffff)|((c==255?1:c+1)<<16);}
 Check(Skill().ByteSeed==expectedBytes,"root zero-probability prefix consumes exact three actor byte draws");
 Check(receipt.RootSub is {} sub&&sub.SeedBefore==byteBefore&&sub.SeedAfter==expectedBytes&&sub.Probability==0&&sub.SecondDraw.HasValue&&sub.SelectedSkill==46,"actual root sub-selection receipt retains zero branch three draws");
 Check(receipt.Mana is {MpBefore:100,MaxMp:100,MpAfter:92,Cost:8},"durable root exact real MP8 receipt");
 Check(receipt.Impacts[0].ResolvedMs>=receipt.AcceptedMs+633,"explicit NEW633ms timing floor");
 Until(()=>client.CombatPracticeEvents.Skip(events).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)==1,"Fuhu hurt wire");
 Check(client.CombatPracticeEvents.Skip(events).Where(e=>e.Kind is MobileCombatPracticeEventKind.Cast or MobileCombatPracticeEventKind.Hurt).All(e=>e.SkillId==11046),"actual Fuhu display11046");
 Check(receipt.Impacts[0].HpAfter==hp-receipt.Impacts[0].Damage,"source exact damage equation");
 Until(()=>manaUpdates.Contains(92),"actual85 mana debit8 observed before any source regeneration");
 Check(client.Presentation.CurrentMaxMp==100&&ReferenceEquals(heroCreation,client.Presentation.Hero),"MP overlay preserves actual Hero creation and max");
 if(receipt.Impacts[0].HpAfter==0)Until(()=>target.Snapshot().Body.Unit.IsDead,"actual Fuhu death171");
 else Until(()=>target.Snapshot().Body.Values64[3]==receipt.Impacts[0].HpAfter,"actual Fuhu sampled85");
 Medicine(client.TryRequestMedicineState,"actual postcast medicine state");
 Check(client.CanUseMedicine&&client.Presentation.CurrentMp is <100,"real depleted MP permits use");
 var beforeUse=client.Medicine.Value!;int usesBefore=MedicineOwner().Uses.Count;var medicineUpdates=new List<long>();
 attributes.PropertyChanged+=index=>{if(index==1005)medicineUpdates.Add(checked((long)attributes.ReadRaw(5)));};
 Check(client.TryUseMedicine()&&client.Medicine.UsePending,"actual raw88 single pending use");
 Until(()=>!client.Medicine.UsePending&&client.Medicine.State is MobileMedicineLoadState.Ready or MobileMedicineLoadState.Error,"real2904 use completion");
 Check(client.Medicine.State==MobileMedicineLoadState.Ready&&client.Medicine.Item is{Count:98},"actual109 absolute98 before successful2904");
 Check(client.Medicine.Value!.UseAttemptSequence==beforeUse.UseAttemptSequence+1&&client.Medicine.Value!.LastUseSequence==beforeUse.LastUseSequence+1,"actual attempt and durable use sequences");
 var use=MedicineOwner().Uses.Single();
 Check(MedicineOwner().Uses.Count==usesBefore+1&&use.QuantityBefore==99&&use.QuantityAfter==98&&use.MpBefore<100&&use.MaxMp==100&&use.MpAfter==Math.Min(100,use.MpBefore+60),"real persisted medicine60percent clamp and one dose");
 Check(client.Presentation.CurrentMp==100&&medicineUpdates.Contains(100),"actual85 restores MP, no local heal");
 Check(!client.CanUseMedicine&&!client.TryUseMedicine(),"full actual MP facade refuses unnecessary use");
 string medicineLedger=JsonSerializer.Serialize(MedicineOwner());long actorRevision=host.Store.State.Gameplay.Actors[character].Revision;
 long attempt=client.Medicine.Value!.UseAttemptSequence;int replies=client.ObservedOpcodes.Count(x=>x==MobileMedicineOp.Reply);
 var fullRequest=MobileWorldCodec.EncodeItemUse(new(1,6,1));
 client.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(fullRequest.Opcode,fullRequest.Payload)).GetAwaiter().GetResult();
 Until(()=>client.ObservedOpcodes.Count(x=>x==MobileMedicineOp.Reply)>replies,"actual full MP business refusal2904");Fence();
 Medicine(client.TryRequestMedicineState,"state after raw full MP refusal");
 Check(client.Medicine.Value!.UseAttemptSequence==attempt+1&&client.Medicine.Value!.LastUseSequence==1&&client.Medicine.Item is{Count:98},"rejected legal88 attempt does not consume inventory");
 Check(JsonSerializer.Serialize(MedicineOwner())==medicineLedger&&host.Store.State.Gameplay.Actors[character].Revision==actorRevision,"full MP refusal preserves actual medicine ledger and actor revision");

 // If the actual Fuhu retaliation missed (or source regeneration filled HP),
 // spend only the already-earned original35 Gas budget. No HP or RNG injection.
 while(host.Store.State.MobileMetricRecords[character].Resources.Hp==100&&Skill().Gas>0)
 {
  if(host.CaptureOrdinaryCreature(8,28732).IsDead)
  {
   var old=target;Until(()=>scope.Registry.FindController(guid) is {} live&&!ReferenceEquals(live.CreationIdentity,old.CreationIdentity),"natural automatic target recreation");
   target=scope.Registry.FindController(guid)!;
  }
  ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target),"real35 ready for source701");
  int before=Skill().Casts.Count;Check(client.TryCastCombatPractice(target),"actual187 for natural701");
  Until(()=>Skill().Casts.Count==before+1&&Skill().Casts[^1].Status!="pending","actual35 source terminal");
  for(int i=0;i<3;i++){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();}
 }
 Check(host.Store.State.MobileMetricRecords[character].Retaliations?.Any(r=>r.AppliedDamage>0&&r.Trace.SkillId==701&&r.Trace.SkillLevel==2)==true,
     "actual701 caused real player loss without injection");
 Medicine(client.TryRequestMedicineState,"HP state after actual701");
 Check(client.CanUseHpMedicine&&client.Presentation.CurrentHp is >0 and <100,"actual own85 missing HP admits medicine");
 string mpBeforeHp=JsonSerializer.Serialize(MedicineOwner());var beforeHpState=client.Medicine.Value!;
 var hpUpdates=new List<long>();attributes.PropertyChanged+=index=>{if(index==1003)hpUpdates.Add(checked((long)attributes.ReadRaw(3)));};
 string mpShortcutBeforeHp=JsonSerializer.Serialize(host.Store.State.MobileMetricRecords[character].MedicineShortcut);
 Check(client.TryUseHpMedicineShortcut()&&client.MedicineShortcut.UseIntentPending,"HP shortcut owns actual2900 refresh then one88 slot7");
 Until(()=>!client.MedicineShortcut.UseIntentPending&&!client.Medicine.UsePending&&client.Medicine.HpItem is {Count:98}&&client.Medicine.State==MobileMedicineLoadState.Ready,"HP shortcut original88 completion");
 Check(JsonSerializer.Serialize(host.Store.State.MobileMetricRecords[character].MedicineShortcut)==mpShortcutBeforeHp,"HP shortcut use preserves complete MP shortcut ledger");
 Check(client.Medicine.State==MobileMedicineLoadState.Ready&&client.Medicine.HpItem is{Count:98}&&client.Medicine.Item is{Count:98},"HP109 and independent MP stock coexist");
 var hpUse=HpMedicineOwner().Uses.Single();
 Check(hpUse.HpBefore is >0 and <100&&hpUse.MaxHp==100&&hpUse.HpAfter==Math.Min(100,hpUse.HpBefore+60)&&hpUse.QuantityBefore==99&&hpUse.QuantityAfter==98,
     "exact source HP60 clamp and one real inventory decrement");
 Check(hpUse.AppliedCooldown==0&&hpUse.CooldownUntilMs==hpUse.AcceptedMs,"positive3240 skipped by exact nonPK override0 source branch");
 Check(client.Presentation.CurrentHp==hpUse.HpAfter&&hpUpdates.Contains(hpUse.HpAfter)&&host.Store.State.AdventurePlayers[character].Hp==hpUse.HpAfter&&
     host.Store.State.MobileMetricRecords[character].Resources.Hp==hpUse.HpAfter,"actual runtime durable mirrors and owner85 health agree");
 Check(JsonSerializer.Serialize(MedicineOwner())==mpBeforeHp&&client.Medicine.Value!.LastUseSequence==beforeHpState.LastUseSequence&&
     client.Medicine.Value!.HpLastUseSequence==beforeHpState.HpLastUseSequence+1,"HP use preserves complete MP ledger and separate sequence");
 Check(client.Presentation.CurrentHp==100&&!client.CanUseHpMedicine&&!client.TryUseHpMedicine(),"full HP facade rejects no-op");
 string hpMedicineLedger=JsonSerializer.Serialize(HpMedicineOwner());
 string hpShortcutLedger=JsonSerializer.Serialize(HpShortcutOwner());
 int hpReplies=client.ObservedOpcodes.Count(x=>x==MobileMedicineOp.Reply);
 var fullHpRequest=MobileWorldCodec.EncodeItemUse(new(1,7,1));
 client.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(fullHpRequest.Opcode,fullHpRequest.Payload)).GetAwaiter().GetResult();
 Until(()=>client.ObservedOpcodes.Count(x=>x==MobileMedicineOp.Reply)>hpReplies,"actual full HP raw88 rejection");
 Medicine(client.TryRequestMedicineState,"state after full HP rejection");
 Check(JsonSerializer.Serialize(HpMedicineOwner())==hpMedicineLedger&&client.Medicine.HpItem is{Count:98}&&client.Medicine.Value!.HpLastUseSequence==1,
     "full HP rejection leaves source quantity and HP ledger unchanged");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");Until(()=>!scope.Registry.Active,"actual scope retirement");Check(!scope.Current(target),"old creation retired");Check(client.Medicine.Item is null&&client.Medicine.State==MobileMedicineLoadState.Unknown,"role retirement makes medicine unknown");
 string ledger=JsonSerializer.Serialize(Skill());int savedMp=host.Store.State.MobileMetricRecords[character].Resources.Mp;
 client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();host=NewHost();
 Check(JsonSerializer.Serialize(Skill())==ledger&&host.Store.State.MobileMetricRecords[character].Resources.Mp==savedMp,"cold load actual Fuhu ledger and MP");
 Check(JsonSerializer.Serialize(MedicineOwner())==medicineLedger,"cold load real MP medicine grant/use ledger");
 Check(JsonSerializer.Serialize(HpMedicineOwner())==hpMedicineLedger,"cold load independent real HP grant/use ledger");
 Check(JsonSerializer.Serialize(HpShortcutOwner())==hpShortcutLedger,"cold load independent HP shortcut owner and grant identity");
 host.StartAsync().GetAwaiter().GetResult();
 using(var legacy=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
     enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,
     enableCombatPractice:true,enableCombatFuhu:true,enableCombatMedicine:true,enableCombatHpMedicine:true,enableCombatMedicineShortcut:true,enableCombatRetaliation:true))
 {
  Check(legacy.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual HP46-compatible TCP without HP shortcut capability");
  T LegacyCall<T>(ushort op,Versioned request)where T:Versioned
  {
   string id=legacy.SendControl(op,request);long end=Environment.TickCount64+15000;
   while(true)
   {
    clock.Advance(56);host.PollMobileBootstrapOnce();legacy.Pump();
    while(legacy.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)return (T)reply.Value;
    if(Environment.TickCount64>end)throw new TimeoutException("legacy HP shortcut admission:"+legacy.Failure);
    Thread.Yield();
   }
  }
  var legacyAuth=LegacyCall<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});
  Check(legacyAuth.Success&&legacyAuth.CombatHpMedicineAccepted&&legacyAuth.CombatMedicineShortcutAccepted&&!legacyAuth.CombatHpMedicineShortcutAccepted,
      "old HP medicine and MP shortcut capabilities do not imply HP shortcut acceptance");
  Check(!LegacyCall<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,
      "persistent HP shortcut owner explicitly rejects unnegotiated old peer admission");
  Check(JsonSerializer.Serialize(HpShortcutOwner())==hpShortcutLedger,"old peer refusal preserves persisted HP shortcut owner");
  legacy.Disconnect();
 }
 Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual cold TCP");
 Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"actual cold authentication");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual cold role selection");Enter();
 Practice(client.TryRequestCombatPracticeState,"cold actual Fuhu learned state");
 Check(client.CombatPractice.Lesson!.Learned.Select(x=>x.Id).Order().SequenceEqual(new[]{35,46}),"cold wire keeps actual independent Fuhu learning");
 Check(client.Presentation.CurrentMp==host.Store.State.MobileMetricRecords[character].Resources.Mp,"cold82 current actual MP");
 Medicine(client.TryRequestMedicineState,"cold medicine state");
 Check(client.Medicine.Item is{Count:98,SourceInstanceId:2,SourceGeneration:1}&&client.Medicine.Value!.LastUseSequence==1&&client.Medicine.Value!.UseAttemptSequence==0,"cold82 and new connection state bind actual98 and durable use1");
 Check(client.Medicine.HpItem is{Count:98,SourceInstanceId:1,SourceGeneration:1}&&client.Medicine.Value!.HpLastUseSequence==1,"cold82 retains actual HP stock and durable sequence");
 Check(client.MedicineShortcut.State==MobileMedicineShortcutLoadState.Ready&&client.MedicineShortcut.Slots.Count==33&&client.MedicineShortcut.Slots[30]==34511&&client.MedicineShortcut.Slots[31]==34501,"cold original434 preserves both exact drug bindings");
 Console.WriteLine($"FINALPASS {checks} actual HP shortcut/coexisting MP checks; original GS never executed");
}
finally{client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
