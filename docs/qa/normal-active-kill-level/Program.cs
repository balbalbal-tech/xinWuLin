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
  public long Milliseconds=>1000;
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
   Act(f,w,1204,XinWuLin.GenericNewQuest.ActionKind.Accept,talk.Publishers[0]);Act(f,w,1204,XinWuLin.GenericNewQuest.ActionKind.Talk,talk.TalkTargets[0]);Act(f,w,1204,XinWuLin.GenericNewQuest.ActionKind.Submit,talk.Verifiers[0]);Check("actual70 prerequisite",f.Store.Read().TotalExperience==70);
   var ids=kill.KillTargets.Take(4).Select(t=>checked((uint)t.EntityId)).ToArray();f.Kill(ids[0]);w.Refresh();f.Store.ReconcileGenericCommittedDeaths(f.Lease,f.Store.Read());Check("preaccept ordinary runtime death no credit",f.Store.Read().GenericRoot!.Transaction.After.Deaths.Length==0);
   long floor=f.Store.Read().StoreRevision;Act(f,w,1205,XinWuLin.GenericNewQuest.ActionKind.Accept,kill.Publishers[0]);Check("accept exact before root floor",f.Store.Read().GenericRoot!.Transaction.After.Quests.Single(q=>q.QuestId==1205).AcceptedDeathFloor==floor);
   var beforeUpgrade=f.Store.Read();var oldGeneric=JsonSerializer.Serialize(beforeUpgrade.GenericRoot);var levelWorld=new S.GuideWorldFence(beforeUpgrade.Position,beforeUpgrade.ConnectionGeneration,true);var upgrade=f.Store.PrepareLevelUpgrade(f.Lease,beforeUpgrade,levelWorld);var upgraded=f.Store.ConfirmLevelUpgrade(f.Lease,beforeUpgrade,upgrade,levelWorld);
   Check("active1205 true70 upgrades2 cost10 available60",upgraded.TotalExperience==70&&upgraded.DerivedLevel==2&&upgraded.SpentExperience==10&&upgraded.AvailableExperience==60);
   Check("upgrade retains active generic snapshot oldlevel1",oldGeneric==JsonSerializer.Serialize(upgraded.GenericRoot)&&upgraded.GenericRoot!.Transaction.After.World.Level==1);
   f.Kill(ids[1]);w.Refresh();f.Store.ReconcileGenericCommittedDeaths(f.Lease,f.Store.Read());Check("moved runtime death once",f.Store.Read().GenericRoot!.Transaction.After.Deaths.Length==1);Check("sameconnection RootDeath advances actualworldlevel2",f.Store.Read().GenericRoot!.Transaction.After.World.Level==2&&f.Store.Read().SpentExperience==10);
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
  using(var end=S.FreshCombatQuestStore.OpenOrdinaryGeneric(dir,policy,registry,Deployment,Creation)){Check("active upgrade preserved across deaths revive reward coldopen",end.Read().DerivedLevel==2&&end.Read().SpentExperience==10&&end.Read().AvailableExperience==260);}
  HistoricalNegativeChecks(dir);
  Console.WriteLine($"PASS TOTAL {Names.Count} PURE_ACTIVE1205_LEVEL_INTERLEAVE_REAL_RECEIPTS_FAKE_GEOMETRY_CLOCK_NOT_TCP");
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
   Journal=Store.PrepareMapEntry(Lease,before,()=>new(before.CharacterId,open?2:1,Position,Store.Read().PlayerLife!.Hp>0),Geometry);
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
