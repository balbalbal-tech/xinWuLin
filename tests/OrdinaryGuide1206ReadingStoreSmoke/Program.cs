using System.Text.Json;
using System.Text.Json.Nodes;
using S=XinWuLin.All31ManualLevel.Persistence;
using C=XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
static class Program
{
 static readonly List<string> Names=[];
 static void Check(string name,bool value){if(!value)throw new Exception(name);Names.Add(name);Console.WriteLine($"PASS {Names.Count} {name}");}
 static void Reject(string name,Action action){try{action();}catch(Exception e)when(e is InvalidOperationException or InvalidDataException){Check(name,true);return;}throw new Exception("accepted:"+name);}
 static string Preserved(byte[] bytes){var n=JsonNode.Parse(bytes)!.AsObject();n.Remove("storeRevision");n.Remove("ordinaryPoses");return n.ToJsonString();}
 static XinWuLin.GenericNewQuest.Deployment Deployment=null!;
 static S.OrdinaryGenericFreshCreationPolicy Creation=null!;
 sealed class QuestWorld(Fixture f):XinWuLin.GenericNewQuest.ITrustedWorld,XinWuLin.GenericNewQuest.IMonotonicClock
 {
  public long Milliseconds{get;set;}=1000;
  XinWuLin.GenericNewQuest.WorldContext cached=null!;
  public void Refresh(){var r=f.Store.Read();cached=new(r.CharacterId,r.ConnectionGeneration,(uint)r.Position.MapId,r.Position.MapEpoch,r.Position.Revision,r.DerivedLevel,r.Quest.Genesis.CareerEnum,r.Quest.Genesis.Sect,0,0,r.PlayerLife!.Hp>0);}
  public XinWuLin.GenericNewQuest.WorldContext Read()=>cached;
  public bool IsContact(XinWuLin.GenericNewQuest.NpcIdentity n)=>n.MapId==f.Position.MapId;
 }
 static void Main(string[] args)
 {
  string config=args[0],dir=args[1];Check("fresh directory",!Directory.Exists(dir));
  var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));var bytes=File.ReadAllBytes(args[2]);using var doc=JsonDocument.Parse(bytes);Deployment=XinWuLin.GenericNewQuest.Deployment.Load(bytes,XinWuLin.GenericNewQuest.Policy.HashText(System.Text.Encoding.UTF8.GetString(bytes)),doc.RootElement.GetProperty("registrySha256").GetString()!);Creation=S.OrdinaryGenericFreshCreationPolicy.Create(2);
  void Act(Fixture f,QuestWorld w,uint id,XinWuLin.GenericNewQuest.ActionKind a,XinWuLin.GenericNewQuest.NpcIdentity npc){w.Refresh();var r=f.Store.Read();var cap=f.Store.PrepareGeneric(f.Lease,r,id,a,npc);Check("source action "+id+" "+a,f.Store.ConfirmGeneric(f.Lease,r,cap).Status=="Applied");}
  using(var f=new Fixture(dir,policy,registry,1)){
   var w=new QuestWorld(f);w.Refresh();f.Store.AttachGeneric(f.Lease,f.Store.Read(),w,w);var talk=Deployment.Get(1204);var kill=Deployment.Get(1205);
   Reject("Guide1206 cannot bypass1205 prerequisite",()=>f.Store.PrepareGeneric(f.Lease,f.Store.Read(),1206,XinWuLin.GenericNewQuest.ActionKind.Accept,Deployment.Get(1206).Publishers[0]));
   Act(f,w,1204,XinWuLin.GenericNewQuest.ActionKind.Accept,talk.Publishers[0]);Act(f,w,1204,XinWuLin.GenericNewQuest.ActionKind.Talk,talk.TalkTargets[0]);Act(f,w,1204,XinWuLin.GenericNewQuest.ActionKind.Submit,talk.Verifiers[0]);Check("actual70 prerequisite",f.Store.Read().TotalExperience==70);
   var ids=kill.KillTargets.Take(4).Select(t=>checked((uint)t.EntityId)).ToArray();f.Kill(ids[0]);w.Refresh();f.Store.ReconcileGenericCommittedDeaths(f.Lease,f.Store.Read());Check("preaccept ordinary runtime death no credit",f.Store.Read().GenericRoot!.Transaction.After.Deaths.Length==0);
   long floor=f.Store.Read().StoreRevision;Act(f,w,1205,XinWuLin.GenericNewQuest.ActionKind.Accept,kill.Publishers[0]);Check("accept exact before root floor",f.Store.Read().GenericRoot!.Transaction.After.Quests.Single(q=>q.QuestId==1205).AcceptedDeathFloor==floor);
   f.Kill(ids[1]);w.Refresh();f.Store.ReconcileGenericCommittedDeaths(f.Lease,f.Store.Read());Check("moved runtime death once",f.Store.Read().GenericRoot!.Transaction.After.Deaths.Length==1);
   var stable=f.Store.Read().AggregateSha256;w.Refresh();f.Store.ReconcileGenericCommittedDeaths(f.Lease,f.Store.Read());Check("repeat reconcile no root",f.Store.Read().AggregateSha256==stable);
   f.Clock.Advance(30001);f.Core.Tick(f.Position.MapEpoch);f.Kill(ids[1]);Check("same entity actual generation2 new lethal",f.Target.Generation==2&&f.Target.Hp==0);f.Kill(ids[2]);Check("two committed deaths pending not fabricated progress",f.Store.Read().GenericRoot!.Transaction.After.Deaths.Length==1&&f.Store.Read().KillQuest.Deaths.Length==4);
   var living=f.Store.Read();f.Store.DamageOrdinaryPlayer(f.Lease,living,living.PlayerLife!.LifeSequence,living.PlayerLife.HealthRevision,100);w.Refresh();var dead=f.Store.Read();Reject("dead pending reconciliation rejected",()=>f.Store.ReconcileGenericCommittedDeaths(f.Lease,dead));Check("dead no fabricated credit or root",f.Store.Read().AggregateSha256==dead.AggregateSha256);
  }
  using(var f=new Fixture(dir,policy,registry,1,true)){
   Check("cold open preserves pending floor and one credit",f.Store.Read().GenericRoot!.Transaction.After.Deaths.Length==1&&f.Store.Read().PlayerLife!.Hp==0);var w=new QuestWorld(f);w.Refresh();Reject("dead reconnect defers first attach",()=>f.Store.AttachGeneric(f.Lease,f.Store.Read(),w,w));var dead=f.Store.Read();f.Store.ReviveOrdinaryPlayer(f.Lease,dead,dead.PlayerLife!.LifeSequence,dead.PlayerLife.HealthRevision,dead.PlayerLife.DeathNonce!,f.Position);w.Refresh();f.Store.AttachGeneric(f.Lease,f.Store.Read(),w,w);var r=f.Store.Read();var g=r.GenericRoot!.Transaction.After;Check("new connection replays exactly two missed runtime deaths",g.Deaths.Length==3&&g.Quests.Single(q=>q.QuestId==1205).Progress==3);Check("sameentity generation1 and2 distinct credits",g.Deaths.Select(d=>d.Evidence.DeathId).Distinct().Count()==3&&g.Deaths.GroupBy(d=>d.Evidence.Identity.EntityId).Any(v=>v.Count()==2));Check("preaccept death still excluded",g.Deaths.All(d=>d.Evidence.ServerSequence>g.Quests.Single(q=>q.QuestId==1205).AcceptedDeathFloor));
   Act(f,w,1205,XinWuLin.GenericNewQuest.ActionKind.Submit,Deployment.Get(1205).Verifiers[0]);Check("single200 total270 HP100",f.Store.Read().TotalExperience==270&&f.Store.Read().PlayerLife!.Hp==100);
   var hash=f.Store.Read().AggregateSha256;w.Refresh();f.Store.ReconcileGenericCommittedDeaths(f.Lease,f.Store.Read());Check("completed replay unchanged",f.Store.Read().AggregateSha256==hash);
  }
  using(var opened=S.FreshCombatQuestStore.OpenOrdinaryGeneric(dir,policy,registry,Deployment,Creation)){Check("final cold dual history exact270",opened.Read().TotalExperience==270&&opened.Read().GenericRoot!.Transaction.After.Deaths.Length==3);}
  HistoricalNegativeChecks(dir);
  using(var f=new Fixture(dir,policy,registry,1,true)){
   var w=new QuestWorld(f);w.Refresh();f.Store.AttachGeneric(f.Lease,f.Store.Read(),w,w);var guide=Deployment.Get(1206);var target=guide.Guide!;
   f.MoveOwner(target.X,target.Z);w.Refresh();var initial=f.Store.Read();
   Reject("at source target without accepted instance rejected",()=>f.Store.PrepareGenericGuideVisit(f.Lease,initial,1206));
   Check("initial at target no root progress reward",f.Store.Read().AggregateSha256==initial.AggregateSha256&&initial.GenericRoot!.Transaction.After.GuideVisits.Length==0&&initial.TotalExperience==270&&!initial.GenericRoot.Transaction.After.Quests.Any(q=>q.QuestId==1206));
   var accept=f.Store.PrepareGeneric(f.Lease,initial,1206,XinWuLin.GenericNewQuest.ActionKind.Accept,guide.Publishers[0]);
   f.Store.CancelGeneric(f.Lease);
   Reject("cancelled Accept proof cannot create instance",()=>f.Store.ConfirmGeneric(f.Lease,initial,accept));
   Check("cancelled Accept exact root unchanged",f.Store.Read().AggregateSha256==initial.AggregateSha256);
   Reject("cancelled Accept cannot authorize Guide visit",()=>f.Store.PrepareGenericGuideVisit(f.Lease,initial,1206));
   var readingBefore=f.Store.Read();
   f.MoveOwner(target.X+.2,target.Z);f.MoveOwner(target.X,target.Z);w.Refresh();
   Reject("reading original snapshot refuses return same coordinates",()=>f.Store.PrepareGeneric(f.Lease,readingBefore,1206,XinWuLin.GenericNewQuest.ActionKind.Accept,guide.Publishers[0]));
   readingBefore=f.Store.Read();f.Store.DamageOrdinaryPlayer(f.Lease,readingBefore,readingBefore.PlayerLife!.LifeSequence,readingBefore.PlayerLife.HealthRevision,5);w.Refresh();
   Reject("reading original snapshot refuses HP change without pose change",()=>f.Store.PrepareGeneric(f.Lease,readingBefore,1206,XinWuLin.GenericNewQuest.ActionKind.Accept,guide.Publishers[0]));
   Check("HP mutation did not move pose",f.Store.Read().Position==readingBefore.Position);
   var lifeDir=dir+"-reading-life";Directory.CreateDirectory(lifeDir);foreach(var source in Directory.GetFiles(dir,"*.json"))File.Copy(source,Path.Combine(lifeDir,Path.GetFileName(source)));
   S.CombatQuestSnapshot beforeDeath;
   using(var lf=new Fixture(lifeDir,policy,registry,1,true)){var lw=new QuestWorld(lf);lw.Refresh();lf.Store.AttachGeneric(lf.Lease,lf.Store.Read(),lw,lw);beforeDeath=lf.Store.Read();lf.Store.DamageOrdinaryPlayer(lf.Lease,beforeDeath,beforeDeath.PlayerLife!.LifeSequence,beforeDeath.PlayerLife.HealthRevision,100);lw.Refresh();Reject("reading dead current snapshot cannot Prepare",()=>lf.Store.PrepareGeneric(lf.Lease,lf.Store.Read(),1206,XinWuLin.GenericNewQuest.ActionKind.Accept,guide.Publishers[0]));}
   using(var lf=new Fixture(lifeDir,policy,registry,1,true)){var lw=new QuestWorld(lf);var deadLife=lf.Store.Read();lf.Store.ReviveOrdinaryPlayer(lf.Lease,deadLife,deadLife.PlayerLife!.LifeSequence,deadLife.PlayerLife.HealthRevision,deadLife.PlayerLife.DeathNonce!,lf.Position);lw.Refresh();lf.Store.AttachGeneric(lf.Lease,lf.Store.Read(),lw,lw);Reject("reading original snapshot refuses death then actual dead entry revive",()=>lf.Store.PrepareGeneric(lf.Lease,beforeDeath,1206,XinWuLin.GenericNewQuest.ActionKind.Accept,guide.Publishers[0]));}
   var shortBefore=f.Store.Read();var shortCap=f.Store.PrepareGeneric(f.Lease,shortBefore,1206,XinWuLin.GenericNewQuest.ActionKind.Accept,guide.Publishers[0]);w.Milliseconds+=10000;
   Reject("mutation capability still expires at exact10seconds",()=>f.Store.ConfirmGeneric(f.Lease,shortBefore,shortCap));
   Check("expired short capability no Accept or root",f.Store.Read().AggregateSha256==shortBefore.AggregateSha256&&!f.Store.Read().GenericRoot!.Transaction.After.Quests.Any(q=>q.QuestId==1206));
   w.Milliseconds+=20000;var freshShort=f.Store.PrepareGeneric(f.Lease,shortBefore,1206,XinWuLin.GenericNewQuest.ActionKind.Accept,guide.Publishers[0]);
   Check("same exact unchanged root may Prepare fresh short cap after read delay",f.Store.Read().AggregateSha256==shortBefore.AggregateSha256);
   f.Store.CancelGeneric(f.Lease);Reject("cancel fresh final capability cannot autoaccept",()=>f.Store.ConfirmGeneric(f.Lease,shortBefore,freshShort));
   Act(f,w,1206,XinWuLin.GenericNewQuest.ActionKind.Accept,guide.Publishers[0]);
   var active=JsonSerializer.Serialize(f.Store.Read().GenericRoot!.Transaction.After);
   f.MoveOwner(target.X+5,target.Z);w.Refresh();var outside=f.Store.Read();
   Reject("active outside source radius rejected",()=>f.Store.PrepareGenericGuideVisit(f.Lease,outside,1206));
   Check("outside refusal exact root unchanged",f.Store.Read().AggregateSha256==outside.AggregateSha256);
   f.MoveOwner(target.X,target.Z);w.Refresh();var crossing=f.Store.Read();var crossingProof=f.Store.PrepareGenericGuideVisit(f.Lease,crossing,1206);
   Check("active arrival and prepare do not complete",JsonSerializer.Serialize(crossing.GenericRoot!.Transaction.After)==active&&crossing.TotalExperience==270&&crossing.GenericRoot.Transaction.After.GuideVisits.Length==0);
   f.MoveOwner(target.X-5,target.Z);w.Refresh();
   f.MoveOwner(target.X,target.Z);w.Refresh();var returned=f.Store.Read();
   Reject("return to identical coordinates cannot revive prior proof",()=>f.Store.ConfirmGenericGuideVisit(f.Lease,returned,crossingProof));
   Check("active traversal no Guide transaction or XP",f.Store.Read().AggregateSha256==returned.AggregateSha256&&JsonSerializer.Serialize(returned.GenericRoot!.Transaction.After)==active&&returned.TotalExperience==270&&returned.GenericRoot.Transaction.After.Quests.Single(q=>q.QuestId==1206).Phase==XinWuLin.GenericNewQuest.QuestPhase.Active);
   f.MoveOwner(target.X+5,target.Z);w.Refresh();
   Check("Guide Accept grants zeroXP",f.Store.Read().TotalExperience==270);
   w.Refresh();Reject("remote guide proof rejected",()=>f.Store.PrepareGenericGuideVisit(f.Lease,f.Store.Read(),1206));
   f.MoveOwner(target.X,target.Z);w.Refresh();var at=f.Store.Read();var cap=f.Store.PrepareGenericGuideVisit(f.Lease,at,1206);
   f.MoveOwner(target.X+.1,target.Z);w.Refresh();Reject("same contact changed exact root retires proof",()=>f.Store.ConfirmGenericGuideVisit(f.Lease,f.Store.Read(),cap));
   var next=f.Store.Read();cap=f.Store.PrepareGenericGuideVisit(f.Lease,next,1206);f.Store.CancelGenericGuideVisit(f.Lease);Reject("cancelled visit single use",()=>f.Store.ConfirmGenericGuideVisit(f.Lease,next,cap));
   cap=f.Store.PrepareGenericGuideVisit(f.Lease,next,1206);var before=next;var result=f.Store.ConfirmGenericGuideVisit(f.Lease,next,cap);Check("actual same root guide visit applied",result.Status=="Applied");
   var after=f.Store.Read();var completed=after.GenericRoot!.Transaction.After.GuideVisits.Single();
   var historyType=typeof(S.FreshCombatQuestStore).GetNestedType("HistoricalGuideAuthority",System.Reflection.BindingFlags.NonPublic)!;
   var historical=(XinWuLin.GenericNewQuest.IGuideRootProofAuthority)Activator.CreateInstance(historyType,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public,null,[Deployment,before],null)!;
   historical.RequireDirectPreviousRoot(completed.Observation);historical.RequireActiveInstance(completed.Observation,1206,completed.InstanceId,completed.QuestSourceIdentity,completed.Target);Check("historical exact direct previous proof accepts",true);
   Reject("historical different root hash rejected",()=>historical.RequireDirectPreviousRoot(completed.Observation with{AggregateSha256=new string('a',64)}));
   Reject("historical earlier root revision rejected",()=>historical.RequireDirectPreviousRoot(completed.Observation with{StoreRevision=before.StoreRevision-1}));
   Reject("historical changed3D pose rejected",()=>historical.RequireDirectPreviousRoot(completed.Observation with{Y=completed.Observation.Y+.01}));
   Reject("historical foreign instance rejected",()=>historical.RequireActiveInstance(completed.Observation,1206,new string('a',32),completed.QuestSourceIdentity,completed.Target));
   Reject("historical altered source target rejected",()=>historical.RequireActiveInstance(completed.Observation,1206,completed.InstanceId,completed.QuestSourceIdentity,completed.Target with{X=completed.Target.X+.01}));
   Check("visit exact preceding root",completed.Observation.StoreRevision==before.StoreRevision&&completed.Observation.AggregateSha256==before.AggregateSha256&&completed.Observation.X==before.Position.X&&completed.Observation.Y==before.Position.Y&&completed.Observation.Z==before.Position.Z);
   Check("visit progress1 Ready but zero reward",after.GenericRoot.Transaction.After.Quests.Single(q=>q.QuestId==1206).Phase==XinWuLin.GenericNewQuest.QuestPhase.Ready&&after.TotalExperience==270);
   Reject("duplicate consumed visit rejected",()=>f.Store.ConfirmGenericGuideVisit(f.Lease,after,cap));
   var missing=after.AggregateSha256;w.Refresh();Reject("Ready cannot visit again",()=>f.Store.PrepareGenericGuideVisit(f.Lease,after,1206));Check("duplicate refusal no root publication",f.Store.Read().AggregateSha256==missing);
  }
  using(var f=new Fixture(dir,policy,registry,1,true)){
   var w=new QuestWorld(f);w.Refresh();Check("cold open preserves Guide ready and270",f.Store.Read().GenericRoot!.Transaction.After.Quests.Single(q=>q.QuestId==1206).Phase==XinWuLin.GenericNewQuest.QuestPhase.Ready&&f.Store.Read().TotalExperience==270);f.Store.AttachGeneric(f.Lease,f.Store.Read(),w,w);
   Act(f,w,1206,XinWuLin.GenericNewQuest.ActionKind.Submit,Deployment.Get(1206).Verifiers[0]);Check("source submit650 once total920",f.Store.Read().TotalExperience==920&&f.Store.Read().GenericRoot!.Transaction.After.Rewards.Single(r=>r.QuestId==1206).Experience==650);
   w.Refresh();Reject("duplicate submit rejected",()=>f.Store.PrepareGeneric(f.Lease,f.Store.Read(),1206,XinWuLin.GenericNewQuest.ActionKind.Submit,Deployment.Get(1206).Verifiers[0]));
  }
  using(var opened=S.FreshCombatQuestStore.OpenOrdinaryGeneric(dir,policy,registry,Deployment,Creation)){Check("cold complete root920 oneGuideReceipt",opened.Read().TotalExperience==920&&opened.Read().GenericRoot!.Transaction.After.GuideVisits.Length==1);}
  var oldBytes=File.ReadAllBytes(args[3]);using var oldJson=JsonDocument.Parse(oldBytes);var oldDeployment=XinWuLin.GenericNewQuest.Deployment.Load(oldBytes,XinWuLin.GenericNewQuest.Policy.HashText(System.Text.Encoding.UTF8.GetString(oldBytes)),oldJson.RootElement.GetProperty("registrySha256").GetString()!);
  string oldDir=dir+"-old-profile";using(var oldStore=S.FreshCombatQuestStore.CreateOrdinaryGeneric(oldDir,policy,new(1,1,0,0,0,0),registry,oldDeployment,Creation)){}
  Reject("new deployment rejects old root no migration",()=>{using var rejected=S.FreshCombatQuestStore.OpenOrdinaryGeneric(oldDir,policy,registry,Deployment,Creation);});
  Console.WriteLine($"PASS TOTAL {Names.Count} PURE_ACTUAL_STORE_SOURCE1204_1205_1206_FAKE_CONTACT_GEOMETRY_CLOCK_NOT_TCP");
 }
 static void HistoricalNegativeChecks(string dir)
 {
  var type=typeof(S.FreshCombatQuestStore);var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static;
  var json=(JsonSerializerOptions)type.GetField("Json",flags)!.GetValue(null)!;var aggregate=type.GetNestedType("Aggregate",System.Reflection.BindingFlags.NonPublic)!;
  JsonObject At(long revision){var c=JsonNode.Parse(File.ReadAllBytes(Path.Combine(dir,$"commit-{revision:D16}.json")))!;return JsonNode.Parse(File.ReadAllBytes(Path.Combine(dir,c["aggregateFile"]!.GetValue<string>())))!.AsObject();}
  var last=At(Directory.GetFiles(dir,"commit-*.json").Length-1);long death=last["killQuest"]!["deaths"]![1]!["recordedAtStoreRevision"]!.GetValue<long>();var before=At(death-1);var after=At(death);
  object Parse(JsonObject o)=>JsonSerializer.Deserialize(o.ToJsonString(),aggregate,json)!;
  void Verify(JsonObject a,JsonObject b)=>type.GetMethod("ValidateOrdinaryHitHistory",flags)!.Invoke(null,[dir,Parse(a),Parse(b)]);
  void Bad(string name,Action a){try{a();}catch(System.Reflection.TargetInvocationException e)when(e.InnerException is InvalidOperationException or InvalidDataException){Check(name,true);return;}throw new Exception("negative accepted "+name);}
  Verify(before,after);Check("actual historical runtime pose proof accepts unchanged pair",true);
  var changed=(JsonObject)before.DeepClone();changed["ordinaryPoses"]!["poseRevision"]=changed["ordinaryPoses"]!["poseRevision"]!.GetValue<long>()+1;Bad("history wrong pose revision rejected",()=>Verify(changed,after));
  changed=(JsonObject)before.DeepClone();changed["ordinaryPoses"]!["entries"]![1]!["x"]=changed["ordinaryPoses"]!["entries"]![1]!["x"]!.GetValue<double>()+.1;Bad("history wrong target coordinate rejected",()=>Verify(changed,after));
  changed=(JsonObject)before.DeepClone();changed["playerLife"]!["hp"]=0;Bad("history dead attacker rejected",()=>Verify(changed,after));
  changed=(JsonObject)before.DeepClone();changed["position"]!["x"]=changed["position"]!["x"]!.GetValue<double>()+.1;Bad("history different owner position rejected",()=>Verify(changed,after));
  string map=after["mapHashes"]!["1"]!.GetValue<string>();var mutation=JsonSerializer.Deserialize<C.CombatMutation>(File.ReadAllBytes(Path.Combine(dir,"map-"+map+".json")),json)!;
  void Receipt(C.CombatMutation m,bool ordinary)=>type.GetMethod("ValidateReceiptShape",flags)!.Invoke(null,[m,false,null,ordinary]);
  Bad("ordinary missing runtime evidence rejected",()=>Receipt(mutation with{RuntimeHit=null},true));
  Bad("ordinary foreign runtime policy rejected",()=>Receipt(mutation with{RuntimeHit=mutation.RuntimeHit! with{PolicyId="foreign"}},true));
  Bad("legacy static receipt still rejects runtime evidence",()=>Receipt(mutation,false));
 }
 sealed class Clock:TimeProvider {long now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>now;public void Advance(long value)=>now+=value;}
 sealed class Geometry:C.IServerHitGeometry,C.IServerOrdinaryMovementGeometry {public bool Hit=true,Movement=true;public Action? HitCallback;public bool Admits(C.HitSegment segment){var call=HitCallback;HitCallback=null;call?.Invoke();return Hit;}public bool AdmitsOrdinaryStep(C.HitSegment step)=>Movement;}
 sealed class Fault(QuestStoreFaultPoint target):IQuestStoreFaultInjector {public bool Armed;public void Hit(QuestStoreFaultPoint point){if(Armed&&point==target){Armed=false;throw new IOException("controlled pose publication fault");}}}
 sealed class Fixture:IDisposable
 {
  public readonly S.FreshCombatQuestStore Store;public readonly S.AggregateLease Lease;public readonly S.MapJournal Journal;public readonly C.WorldCombatCore Core;public readonly C.WorldCombatCore.OwnerHandle Owner;public readonly Geometry Geometry=new();public readonly Clock Clock=new();public QuestWorldPosition Position;uint id;long sequence;
  public Fixture(string directory,PinnedPolicy policy,All31Registry registry,uint map,bool open=false,IQuestStoreFaultInjector? fault=null)
  {
   var registryMap=C.CombatMapRegistry.ForMap(registry,map);var row=registryMap.Monsters.Values.OrderBy(r=>r.EntityId).First(r=>r.Respawn&&r.PrototypeId==1087);id=row.EntityId;
   Store=open?S.FreshCombatQuestStore.OpenOrdinaryGeneric(directory,policy,registry,Deployment,Creation,fault):S.FreshCombatQuestStore.CreateOrdinaryGeneric(directory,policy,new((int)map,1,0,row.X,row.Y,row.Z),registry,Deployment,Creation);
   var before=Store.Read();Lease=Store.BindAuthenticatedOwner(before.CharacterId);Position=new((int)map,before.Position.MapEpoch+1,before.Position.Revision+1,row.X,row.Y,row.Z);
   Journal=Store.PrepareMapEntry(Lease,before,()=>new(before.CharacterId,before.ConnectionGeneration+1,Position,Store.Read().PlayerLife!.Hp>0),Geometry);
   Core=open?C.WorldCombatCore.RestoreCommitted(registryMap,before.CharacterId,Position.MapEpoch,Journal,Geometry,Clock):C.WorldCombatCore.CreateFresh(registryMap,registryMap.Monsters.Values.Select(r=>new C.RuntimeMonsterObservation(r,1,true)).ToArray(),Position.MapEpoch,before.CharacterId,Journal,Geometry,Clock);
   Owner=Core.BindAuthenticatedOwner(before.CharacterId);Core.UpdateOwner(Owner,map,Position.MapEpoch,Position.Revision,Position.X,Position.Z,Store.Read().PlayerLife!.Hp>0);
  }
  public void Select(uint value){id=value;var t=Target;MoveOwner(t.Identity.X,t.Identity.Z);}
  public void Kill(uint value){Select(value);Move(.4);for(int i=0;i<4;i++){Clock.Advance(800);var o=Hit();if(o.Code!="Committed")throw new Exception("hit "+o.Code);}}
  public C.TargetState Target=>Core.Snapshot().Targets.Single(t=>t.Identity.EntityId==id);
  public S.OrdinaryTargetPose Pose=>Store.ReadOrdinaryPose(Store.Read(),Target);
  public C.AttackIntent Intent()=>new(++sequence,(uint)Position.MapId,Position.MapEpoch,Position.Revision,id,Target.Generation,Target.Revision);
  public C.AttackOutcome Hit()=>Core.AttackAtRuntimePose(Owner,Intent(),Store.Read().OrdinaryPoses!.PoseRevision);
  public void Put(S.OrdinaryTargetPose pose){var s=Store.Read();Store.CommitOrdinaryPoses(Lease,Journal,s,s.OrdinaryPoses!.PoseRevision,[pose]);}
  public S.OrdinaryTargetPose Move(double dx){var p=Pose with{X=Pose.X+dx,Moving=true};Put(p);return p;}
  public void MoveOwner(double x,double z){Position=Position with{Revision=Position.Revision+1,X=x,Z=z};Store.UpdateWorld(Lease,Store.Read(),Position);Core.UpdateOwner(Owner,(uint)Position.MapId,Position.MapEpoch,Position.Revision,x,z,true);}
  public void Dispose(){Core.Dispose();Journal.Dispose();Store.Dispose();}
 }
}
