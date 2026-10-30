using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using S=XinWuLin.All31ManualLevel.Persistence;
using C=XinWuLin.All31Combat;
using G=XinWuLin.GenericNewQuest;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
static class Program
{
 static int checks;static void Check(string n,bool v){if(!v)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}
 static void Main(string[] args)
 {
  string cfg=Path.GetFullPath(Path.Combine(args[0],"config/new-configured-world")),dir=Path.GetFullPath(args[1]);Check("fresh only",!Directory.Exists(dir));
  var source=NewDefaultGenericQuestStartup.Load(cfg,Path.Combine(cfg,"npc-readonly-source.v1.json.gz"));var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(cfg,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(cfg,"all31-monster-registry.v1.json"));var population=NewConfiguredPopulationCatalog.Load(Path.Combine(cfg,"population.packed.v1.json"),true);var q=source.Binding.Get(1204);var k=source.KillBinding.Get(1205);var geometry=new Geometry();var clock=new Clock();
  var position=new QuestWorldPosition(1,1,0,q.Publisher.X,0,q.Publisher.Z);using var store=S.FreshCombatQuestStore.CreateOrdinaryGeneric(dir,policy,position,registry,source.Binding.Deployment,S.OrdinaryGenericFreshCreationPolicy.Create(2));var owner=store.BindAuthenticatedOwner(store.Read().CharacterId);string character=store.Read().CharacterId;S.MapJournal journal=null!;C.WorldCombatCore core=null!;C.WorldCombatCore.OwnerHandle coreOwner=null!;NewConfiguredPopulationSession actors=null!;long seq=0;
  void Enter(){var s=store.Read();position=position with{MapEpoch=s.Position.MapEpoch+1,Revision=s.Position.Revision+1};var next=store.PrepareMapEntry(owner,s,()=>new(character,1,position,store.Read().PlayerLife!.Hp>0),geometry);var map=C.CombatMapRegistry.ForMap(registry,1);var nc=s.Maps.ContainsKey(1)?C.WorldCombatCore.RestoreCommitted(map,character,position.MapEpoch,next,geometry,clock):C.WorldCombatCore.CreateFresh(map,map.Monsters.Values.Select(x=>new C.RuntimeMonsterObservation(x,1,true)).ToArray(),position.MapEpoch,character,next,geometry,clock);core?.Dispose();journal?.Dispose();actors?.Dispose();journal=next;core=nc;coreOwner=core.BindAuthenticatedOwner(character);core.UpdateOwner(coreOwner,1,position.MapEpoch,position.Revision,position.X,position.Z,store.Read().PlayerLife!.Hp>0);actors=NewConfiguredPopulationSession.Create(population,1,position.MapEpoch);}
  void Move(double x,double z){position=position with{Revision=position.Revision+1,X=x,Z=z};store.UpdateWorld(owner,store.Read(),position);core.UpdateOwner(coreOwner,1,position.MapEpoch,position.Revision,x,z,store.Read().PlayerLife!.Hp>0);}
  Enter();using var coordinator=new NewDefaultGenericQuestCoordinator(new object(),store,owner,source.Binding,source.KillBinding,()=>new(character,1,position,true,actors.Snapshot()),(_,_,_)=>true,clock);var view=coordinator.CompleteRosterAcknowledgement(journal)!;
  void Talk(G.ActionKind a,NewTalkFamilyNpc npc){Move(npc.X,npc.Z);var before=view.Read();var c=view.Prepare(before,1204,a,npc.Identity);Check("actual source1204 "+a,view.Confirm(before,c).Status=="Applied");}
  Talk(G.ActionKind.Accept,q.Publisher);Talk(G.ActionKind.Talk,q.Verifier);Talk(G.ActionKind.Submit,q.Verifier);Check("unique source70",store.Read().TotalExperience==70);
  Move(k.Publisher.X,k.Publisher.Z);var kv=(INewKillTaskBackend)view;var observed=kv.Read();var cap=kv.Prepare(observed,1205,G.ActionKind.Accept,k.Publisher.Identity);Check("actual1205 Accept",kv.Confirm(observed,cap).Status=="Applied");
  uint id=checked((uint)k.Quest.KillTargets[0].EntityId);var target=core.Snapshot().Targets.Single(x=>x.Identity.EntityId==id);Move(target.Identity.X,target.Identity.Z);var root=store.Read();var pose=store.ReadOrdinaryPose(root,target);store.CommitOrdinaryPoses(owner,journal,root,root.OrdinaryPoses!.PoseRevision,[pose with{X=pose.X+.4,Moving=true}]);
  for(int i=0;i<4;i++){clock.Advance(800);target=core.Snapshot().Targets.Single(x=>x.Identity.EntityId==id);var result=core.AttackAtRuntimePose(coreOwner,new(++seq,1,position.MapEpoch,position.Revision,id,target.Generation,target.Revision),store.Read().OrdinaryPoses!.PoseRevision);Check("real Core RuntimeHit "+i,result.Code=="Committed");}
  Check("durable death pending generic credit",store.Read().KillQuest.Deaths.Length==1&&store.Read().GenericRoot!.Transaction.After.Quests.Single(x=>x.QuestId==1205).Progress==0);
  var alive=store.Read();store.DamageOrdinaryPlayer(owner,alive,alive.PlayerLife!.LifeSequence,alive.PlayerLife.HealthRevision,100);var dead=store.Read();coordinator.ReconcileCommittedDeaths();Check("dead coordinator deferred no fakeAlive",ReferenceEquals(dead,store.Read()));
  coordinator.BeginRoster();Enter();var entry=store.Read();var life=entry.PlayerLife!;store.ReviveOrdinaryPlayer(owner,entry,life.LifeSequence,life.HealthRevision,life.DeathNonce!,position);var beforeAck=store.Read();var renewed=coordinator.CompleteRosterAcknowledgement(journal)!;var after=renewed.Read();
  Check("same connection already attached Core aliveACK fills missed death",after.Generic.Quests.Single(x=>x.QuestId==1205).Progress==1&&store.Read().StoreRevision==beforeAck.StoreRevision+1&&store.Read().GenericRoot!.Transaction.Kind=="RootDeath");
  Check("no second Attach or RootResume",after.World.Connection==1&&after.Generic.Quests.Single(x=>x.QuestId==1204).Phase==G.QuestPhase.Completed&&store.Read().TotalExperience==70&&store.Read().PlayerLife!.LifeSequence==2);
  var stable=store.Read();coordinator.ReconcileCommittedDeaths();Check("duplicate reconcile no root or progress",ReferenceEquals(stable,store.Read()));core.Dispose();journal.Dispose();actors.Dispose();Console.WriteLine($"PASS TOTAL {checks} PURE_ACTUAL_STORE_CORE_SAME_CONNECTION_ALIVE_ACK_PERMISSIVE_GEOMETRY_FAKE_CLOCK");
 }
 sealed class Clock:TimeProvider,G.IMonotonicClock{long now;public long Milliseconds=>now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>now;public void Advance(long ms)=>now+=ms;}
 sealed class Geometry:C.IServerHitGeometry,C.IServerOrdinaryMovementGeometry{public bool Admits(C.HitSegment s)=>true;public bool AdmitsOrdinaryStep(C.HitSegment s)=>true;}
}
