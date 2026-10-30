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
 static int count;static void Check(string n,bool v){if(!v)throw new Exception(n);Console.WriteLine($"PASS {++count} {n}");}
 static void Reject(string n,Action a){try{a();}catch(Exception e)when(e is InvalidOperationException or InvalidDataException){Check(n,true);return;}throw new Exception("accepted "+n);}
 static void Main(string[] args)
 {
  var config=Path.GetFullPath(Path.Combine(args[0],"config/new-configured-world"));var directory=Path.GetFullPath(args[1]);Check("fresh fixture only",!Directory.Exists(directory));
  var startup=NewDefaultGenericQuestStartup.Load(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));var binding=startup.Binding;
  byte[] Windows(string file)=>new byte[]{0xef,0xbb,0xbf}.Concat(System.Text.Encoding.UTF8.GetBytes(System.Text.Json.JsonSerializer.Serialize(System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(config,file))),new System.Text.Json.JsonSerializerOptions{WriteIndented=true}).Replace("\n","\r\n"))).ToArray();
  var windows=NewKillTaskBindingInput.Compile(Windows("talk-kill-source-deployment.v1.json"),File.ReadAllBytes(Path.Combine(config,"npc-readonly-source.v1.json.gz")),Windows("talk-family-source-dialogue.v1.json"),Windows("talk-kill-source-dialogue.v1.json"));
  Check("BOM CRLF formatted source has same semantic binding",windows.Identity==startup.Identity&&windows.DeploymentIdentity==binding.Deployment.Sha256);
  var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));
  var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),semanticIdentity:true);var npc=binding.Get(1204).Publisher;
  var position=new QuestWorldPosition(1,1,0,npc.X,npc.Y,npc.Z);using var store=S.FreshCombatQuestStore.CreateOrdinaryGeneric(directory,policy,position,registry,binding.Deployment,S.OrdinaryGenericFreshCreationPolicy.Create(2));
  long connection=1;var owner=store.BindAuthenticatedOwner(store.Read().CharacterId);var gate=new object();C.WorldCombatCore? core=null;S.MapJournal? journal=null;NewConfiguredPopulationSession? actors=null;
  void Enter(uint map,double x,double z)
  {
   var before=store.Read();position=new((int)map,before.Position.MapEpoch+1,before.Position.Revision+1,x,0,z);
   var geometry=new Geometry();var next=store.PrepareMapEntry(owner,before,()=>new(before.CharacterId,connection,position,store.Read().PlayerLife!.Hp>0),geometry);
   var scoped=C.CombatMapRegistry.ForMap(registry,map);
   var nextCore=before.Maps.ContainsKey(map)?C.WorldCombatCore.RestoreCommitted(scoped,before.CharacterId,position.MapEpoch,next,geometry):C.WorldCombatCore.CreateFresh(scoped,scoped.Monsters.Values.Select(r=>new C.RuntimeMonsterObservation(r,1,true)).ToArray(),position.MapEpoch,before.CharacterId,next,geometry);
   core?.Dispose();journal?.Dispose();actors?.Dispose();core=nextCore;journal=next;actors=NewConfiguredPopulationSession.Create(population,map,position.MapEpoch);
  }
  Enter(1,npc.X,npc.Z);
  var character=store.Read().CharacterId;
  using var coordinator=new NewDefaultGenericQuestCoordinator(gate,store,owner,binding,startup.KillBinding,()=>new(character,connection,position,true,actors!.Snapshot()),(_,_,_)=>true,new Clock());
  // Callback reads only held Host state, never reenters Store.
  Reject("before complete ACK no read",()=>coordinator.Read());
  var first=coordinator.CompleteRosterAcknowledgement(journal!)!;var initial=first.Read();Check("one Core genesis committed actual root",initial.Generic.CharacterId==store.Read().CharacterId&&store.Read().GenericRoot is not null);
  Reject("duplicate ACK rejected",()=>coordinator.CompleteRosterAcknowledgement(journal!));
  coordinator.BeginRoster();Enter(25,0,0);var other=coordinator.CompleteRosterAcknowledgement(journal!)!;Check("same Core cross map25 admitted",other.Read().World.MapId==25);using var otherSession=new NewTalkFamilySession(gate,binding,other,new Clock());Check("actual Session admits proven current-map prior commit",!otherSession.Faulted);var killView=(INewKillTaskBackend)other;using var crossKill=new NewKillTaskSession(gate,startup.KillBinding,killView,new Clock());Check("Kill Session proven cross-map view",!crossKill.Faulted);Reject("legacy Kill backend stays same-map strict",()=>new NewKillTaskSession(gate,startup.KillBinding,new StrictKill(killView),new Clock()));var ko=killView.Read();Reject("Kill future epoch proof rejected",()=>((INewKillTaskCommittedMapView)other).AdmitsPriorCommittedScope(ko with{World=ko.World with{Epoch=ko.World.Epoch+1}}));Reject("Kill altered generic projection rejected",()=>((INewKillTaskCommittedMapView)other).AdmitsPriorCommittedScope(ko with{Generic=ko.Generic with{Revision=ko.Generic.Revision+1}}));Reject("legacy strict backend does not admit prior map",()=>new NewTalkFamilySession(gate,binding,new StrictBackend(other),new Clock()));var otherObservation=other.Read();Reject("future live scope cannot be forged",()=>((INewTalkFamilyCommittedMapView)other).AdmitsPriorCommittedScope(otherObservation with{World=otherObservation.World with{Epoch=otherObservation.World.Epoch+1}}));Reject("altered Generic commit projection cannot prove scope",()=>((INewTalkFamilyCommittedMapView)other).AdmitsPriorCommittedScope(otherObservation with{Generic=otherObservation.Generic with{Revision=otherObservation.Generic.Revision+1}}));Reject("old map view read retired",()=>first.Read());
  coordinator.BeginRoster();Enter(1,npc.X,npc.Z);var current=coordinator.CompleteRosterAcknowledgement(journal!)!;using var returnedSession=new NewTalkFamilySession(gate,binding,current,new Clock());var observed=current.Read();Check("same connection returns map1",observed.World.Connection==1&&observed.World.MapId==1&&observed.World.Epoch>initial.World.Epoch);
  Reject("retired view cannot prove committed scope",()=>((INewTalkFamilyCommittedMapView)other).AdmitsPriorCommittedScope(otherObservation));
  var cap=current.Prepare(observed,1204,G.ActionKind.Accept,npc.Identity);first.CancelContact();other.CancelContact();var accepted=current.Confirm(observed,cap);Check("old view Cancel cannot retire new exact capability",accepted.Status=="Applied"&&accepted.Acknowledged!.Generic.Quests.Single(q=>q.QuestId==1204).Phase==G.QuestPhase.Active);
  var beforeDeath=store.Read();store.DamageOrdinaryPlayer(owner,beforeDeath,beforeDeath.PlayerLife!.LifeSequence,beforeDeath.PlayerLife.HealthRevision,100);Reject("actual HP0 forbids view even live callback true",()=>current.Read());
  coordinator.BeginRoster();Enter(1,npc.X,npc.Z);var deadRoot=store.Read();Check("dead entry ACK has no capability view",coordinator.CompleteRosterAcknowledgement(journal!) is null);Check("dead ACK no root publication",ReferenceEquals(deadRoot,store.Read()));
  coordinator.Dispose();owner=store.BindAuthenticatedOwner(character);connection=2;Enter(1,npc.X,npc.Z);
  using var reconnected=new NewDefaultGenericQuestCoordinator(gate,store,owner,binding,startup.KillBinding,()=>new(character,connection,position,true,actors!.Snapshot()),(_,_,_)=>true,new Clock());
  var reconnectDead=store.Read();Check("dead reconnect first ACK defers first Attach",reconnected.CompleteRosterAcknowledgement(journal!) is null&&ReferenceEquals(reconnectDead,store.Read()));
  reconnected.BeginRoster();Enter(1,npc.X,npc.Z);var deadEntry=store.Read();var life=deadEntry.PlayerLife!;
  store.ReviveOrdinaryPlayer(owner,deadEntry,life.LifeSequence,life.HealthRevision,life.DeathNonce!,position);
  var resumed=reconnected.CompleteRosterAcknowledgement(journal!)!;Check("alive revive ACK performs one new-connection RootResume",resumed.Read().World.Connection==2&&store.Read().GenericRoot!.Transaction.Kind=="RootResume"&&store.Read().PlayerLife!.Hp==100);
  Check("accepted quest preserved after dead reconnect revive",resumed.Read().Generic.Quests.Single(q=>q.QuestId==1204).Phase==G.QuestPhase.Active);
  core?.Dispose();journal?.Dispose();actors?.Dispose();Console.WriteLine($"PASS TOTAL {count} PURE_ACTUAL_STORE_COORDINATOR_PERMISSIVE_NAV_NOT_TCP");
 }
 sealed class StrictKill(INewKillTaskBackend inner):INewKillTaskBackend
 {public NewKillTaskObservation Read()=>inner.Read();public bool IsCurrentNpcContact(NewKillTaskObservation o,NewKillTaskNpc n,long g)=>inner.IsCurrentNpcContact(o,n,g);public object Prepare(NewKillTaskObservation o,uint q,G.ActionKind a,G.NpcIdentity n)=>inner.Prepare(o,q,a,n);public NewKillTaskCommit Confirm(NewKillTaskObservation o,object c)=>inner.Confirm(o,c);public void CancelContact()=>inner.CancelContact();}
 sealed class StrictBackend(INewTalkFamilyBackend inner):INewTalkFamilyBackend
 {public NewTalkFamilyObservation Read()=>inner.Read();public bool IsCurrentNpcContact(NewTalkFamilyObservation o,NewTalkFamilyNpc n,long g)=>inner.IsCurrentNpcContact(o,n,g);public object Prepare(NewTalkFamilyObservation o,uint q,G.ActionKind a,G.NpcIdentity n)=>inner.Prepare(o,q,a,n);public NewTalkFamilyCommit Confirm(NewTalkFamilyObservation o,object c)=>inner.Confirm(o,c);public void CancelContact()=>inner.CancelContact();}
 sealed class Clock:G.IMonotonicClock{public long Milliseconds=>Environment.TickCount64;}
 sealed class Geometry:C.IServerHitGeometry,C.IServerOrdinaryMovementGeometry{public bool Admits(C.HitSegment s)=>true;public bool AdmitsOrdinaryStep(C.HitSegment s)=>true;}
}
