using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Trusted Host observation, never deserialized from a client. Authentication and
// final roster receipt come from Host; actual Store/map lease is checked here too.
internal sealed class NewDefaultGenericQuestCoordinator:INewTalkFamilyBackend,G.ITrustedWorld,IDisposable
{
 private readonly object gate;private readonly FreshCombatQuestStore store;private readonly AggregateLease owner;private MapJournal? journal;private readonly NewTalkFamilyBinding binding;private readonly NewKillTaskBinding killBinding;private readonly NewGuide1206Binding? guideBinding;
 private readonly Func<NewTalkFamilyLiveWorld> live;private readonly Func<uint,double,double,bool> nativeContains;private readonly G.IMonotonicClock clock;
 private readonly string character;private readonly long connection;private long epoch,viewGeneration;private uint map;
 private CombatQuestSnapshot? held;private bool attached,disposed,inStoreCall;private long acknowledgedEpoch;private GenericRootCapability? capability;private NewTalkFamilyNpc? preparedNpc;private long preparedGeneration;
 internal NewDefaultGenericQuestCoordinator(object hostGate,FreshCombatQuestStore actualStore,AggregateLease actualLease,NewTalkFamilyBinding source,NewKillTaskBinding killSource,Func<NewTalkFamilyLiveWorld> trustedWorld,Func<uint,double,double,bool> trustedNativeContains,G.IMonotonicClock time,NewGuide1206Binding? guideSource=null)
 {
  gate=hostGate;store=actualStore;owner=actualLease;binding=source;killBinding=killSource;guideBinding=guideSource;if(!ReferenceEquals(binding.Deployment,killBinding.Deployment)||guideBinding is not null&&!ReferenceEquals(binding.Deployment,guideBinding.Deployment))throw Bad("one_composite_deployment");live=trustedWorld;nativeContains=trustedNativeContains;clock=time;
  lock(gate){held=store.Read();character=held.CharacterId;connection=held.ConnectionGeneration;}
 }
 // The Core belongs to this connection, not a map. Only this method may
 // attach it, and only after the actual complete roster ACK and a live root.
 internal INewTalkFamilyBackend? CompleteRosterAcknowledgement(MapJournal actualJournal)
 {
  lock(gate)
  {
   CheckOutside();if(acknowledgedEpoch!=0)throw Bad("repeat_roster_ACK");
   held=store.Read();journal=actualJournal;map=checked((uint)held.Position.MapId);epoch=held.Position.MapEpoch;
   RequireActualMapOwner();acknowledgedEpoch=epoch;viewGeneration=checked(viewGeneration+1);
   if(held.PlayerLife is not {Hp:>0})return null; // normal dead reconnect, no fabricated Alive.
   _=HeldWorld();
   if(!attached)
   {
    try{inStoreCall=true;store.AttachGeneric(owner,held,this,clock);attached=true;}
    catch{acknowledgedEpoch=0;throw;}
    finally{inStoreCall=false;}
   }
   held=store.Read();ReconcileCommittedDeaths();held=store.Read();_=Capture();return new View(this,viewGeneration);
  }
 }
 internal void BeginRoster()
 {lock(gate){CheckOutside();CancelContact();acknowledgedEpoch=0;viewGeneration=checked(viewGeneration+1);journal=null;}}
 // Reconciliation is explicit after the real combat root commit, never from a
 // client kill notification or from Inspect. Generic Core consumes root history.
 internal void ReconcileCommittedDeaths()
 {lock(gate){CheckOutside();if(!attached||acknowledgedEpoch==0)return;held=store.Read();if(held.PlayerLife is not {Hp:>0}){CancelContact();return;}RequireActualMapOwner();_=HeldWorld();try{inStoreCall=true;store.ReconcileGenericCommittedDeaths(owner,held);}finally{inStoreCall=false;}}}
 internal bool TryCommittedGuideVisit()
 {
  lock(gate)
  {
   CheckOutside();if(guideBinding is null||!attached||acknowledgedEpoch==0)return false;
   held=store.Read();if(held.PlayerLife is not {Hp:>0})return false;
   // Review-bound definitions, never an arbitrary client quest ID. Immutable careers
   // make these two source chains mutually exclusive; ambiguity fails closed.
   var candidates=held.GenericRoot?.Transaction.After.Quests.Where(x=>guideBinding.Contains(x.QuestId)&&x.Phase==G.QuestPhase.Active&&x.Progress==0).ToArray();
   if(candidates is null||candidates.Length==0)return false;
   if(candidates.Length!=1)throw Bad("multiple_active_reviewed_guides");
   var active=candidates[0];uint questId=active.QuestId;
   RequireActualMapOwner();_=HeldWorld();var target=guideBinding.Get(questId).Quest.Guide!;var p=held.Position;
   double dx=p.X-target.X,dy=p.Y-target.Y,dz=p.Z-target.Z;if(p.MapId!=target.MapId||dx*dx+dy*dy+dz*dz>2.25)return false;
   G.OperationResult result;try{inStoreCall=true;var cap=store.PrepareGenericGuideVisit(owner,held,questId);result=store.ConfirmGenericGuideVisit(owner,held,cap);}finally{inStoreCall=false;}
   if(result.Status!="Applied"||store.IsFaulted)throw Bad("guide_visit_not_acknowledged");
   held=store.Read();if(held.GenericRoot?.Transaction.After.Quests.Single(x=>x.QuestId==questId).Phase!=G.QuestPhase.Ready)throw Bad("guide_visit_readback");return true;
  }
 }
 private sealed class View(NewDefaultGenericQuestCoordinator owner,long generation):INewTalkFamilyBackend,INewTalkFamilyCommittedMapView,INewKillTaskBackend,INewKillTaskCommittedMapView
 {
  private void Current(){if(owner.disposed||generation!=owner.viewGeneration||owner.acknowledgedEpoch==0)throw Bad("retired_map_view");}
  public bool AdmitsPriorCommittedScope(NewTalkFamilyObservation observed)
  {
   lock(owner.gate)
   {
    Current();owner.CheckOutside();owner.Match(observed); // exact persisted current root, not a display projection.
    var before=observed.Generic.World;var after=observed.World;
    return before.CharacterId==after.CharacterId&&before.Connection==after.Connection&&after.Epoch>before.Epoch&&after.Level>=before.Level&&after.Career==before.Career&&after.Sect==before.Sect&&after.Gender==before.Gender&&after.Camp==before.Camp;
   }
  }
  bool INewKillTaskCommittedMapView.AdmitsPriorCommittedScope(NewKillTaskObservation o)=>AdmitsPriorCommittedScope(Talk(o));
  NewKillTaskObservation INewKillTaskBackend.Read()=>Kill(Read());
  bool INewKillTaskBackend.IsCurrentNpcContact(NewKillTaskObservation o,NewKillTaskNpc n,long g)=>IsCurrentNpcContact(Talk(o),Npc(n),g);
  object INewKillTaskBackend.Prepare(NewKillTaskObservation o,uint q,G.ActionKind a,G.NpcIdentity n){lock(owner.gate){Current();return owner.PrepareKill(Talk(o),q,a,n);}}
  NewKillTaskCommit INewKillTaskBackend.Confirm(NewKillTaskObservation o,object c){var r=Confirm(Talk(o),c);return new(r.Status,r.Acknowledged is null?null:Kill(r.Acknowledged),r.ReceiptId,r.PersistenceAcknowledged);}
  public NewTalkFamilyObservation Read(){lock(owner.gate){Current();return owner.Read();}}
  public bool IsCurrentNpcContact(NewTalkFamilyObservation o,NewTalkFamilyNpc n,long g){lock(owner.gate){Current();return owner.IsCurrentNpcContact(o,n,g);}}
  public object Prepare(NewTalkFamilyObservation o,uint q,G.ActionKind a,G.NpcIdentity n){lock(owner.gate){Current();return owner.Prepare(o,q,a,n);}}
  public NewTalkFamilyCommit Confirm(NewTalkFamilyObservation o,object c){lock(owner.gate){Current();return owner.Confirm(o,c);}}
  public void CancelContact(){lock(owner.gate){if(!owner.disposed&&generation==owner.viewGeneration&&owner.acknowledgedEpoch!=0)owner.CancelContact();}}
 }
 public NewTalkFamilyObservation Read(){lock(gate){CheckOutside();if(!attached)throw Bad("final_roster_ACK_required");return Capture();}}
 private NewTalkFamilyObservation Capture()
 {
  held=store.Read();RequireActualMapOwner();var context=HeldWorld();var before=held;
  if(before.GenericRoot is null)throw Bad("same_root_generic_partition_missing");
  var after=store.Read();RequireActualMapOwner();if(!ReferenceEquals(before,after))throw Bad("root_changed_during_observation");
  return new(context,before.GenericRoot.Transaction.After,before.StoreRevision,before.AggregateSha256,before.AvailableExperience,true,true);
 }
 public bool IsCurrentNpcContact(NewTalkFamilyObservation observed,NewTalkFamilyNpc source,long generation)
 {lock(gate){CheckOutside();Match(observed);return Contact(source,generation);}}
 public object Prepare(NewTalkFamilyObservation observed,uint questId,G.ActionKind action,G.NpcIdentity npc)
 {
  lock(gate)
  {
   return PrepareBound(observed,questId,action,guideBinding is not null&&guideBinding.Contains(questId)?guideBinding.RequireSourceNpc(questId,npc):binding.RequireSourceNpc(questId,npc));
  }
 }
 private object PrepareKill(NewTalkFamilyObservation observed,uint questId,G.ActionKind action,G.NpcIdentity npc)
 {if(action is not(G.ActionKind.Accept or G.ActionKind.Submit))throw Bad("kill_action");return PrepareBound(observed,questId,action,Npc(killBinding.RequireSourceNpc(questId,npc)));}
 private object PrepareBound(NewTalkFamilyObservation observed,uint questId,G.ActionKind action,NewTalkFamilyNpc n)
 {
  lock(gate)
  {
   CheckOutside();Match(observed);var current=CurrentNpc(n);if(current is null||!Contact(n,current.Generation))throw Bad("contact");
   preparedNpc=n;preparedGeneration=current.Generation;capability=null;
   try{inStoreCall=true;return capability=store.PrepareGeneric(owner,held!,questId,action,n.Identity);}
   catch{preparedNpc=null;preparedGeneration=0;throw;}
   finally{inStoreCall=false;}
  }
 }
 public NewTalkFamilyCommit Confirm(NewTalkFamilyObservation observed,object exactPreparedCapability)
 {
  lock(gate)
  {
   CheckOutside();var cap=capability;capability=null;
   try
   {
    Match(observed);if(cap is null||!ReferenceEquals(cap,exactPreparedCapability)||preparedNpc is null||!Contact(preparedNpc,preparedGeneration))throw Bad("opaque_capability_or_contact");
    G.OperationResult result;try{inStoreCall=true;result=store.ConfirmGeneric(owner,held!,cap);}finally{inStoreCall=false;}
    if(result.Status!="Applied"||store.IsFaulted)return new(result.Status,null,result.ReceiptId,false);
    var after=Capture();if(result.Acknowledged is null||G.Policy.Hash(result.Acknowledged)!=G.Policy.Hash(after.Generic))throw Bad("acknowledged_root_readback");
    return new("Applied",after,result.ReceiptId,true);
   }
   finally{preparedNpc=null;preparedGeneration=0;}
  }
 }
 private void Match(NewTalkFamilyObservation supplied)
 {var now=Capture();if(supplied.World!=now.World||supplied.RootRevision!=now.RootRevision||supplied.RootSha256!=now.RootSha256||supplied.RootExperience!=now.RootExperience||G.Policy.Hash(supplied.Generic)!=G.Policy.Hash(now.Generic))throw Bad("full_root_compare_and_swap");}
 G.WorldContext G.ITrustedWorld.Read()=>HeldWorld();
 bool G.ITrustedWorld.IsContact(G.NpcIdentity npc)=>preparedNpc is{} p&&p.Identity==npc&&Contact(p,preparedGeneration);
 private G.WorldContext HeldWorld(bool requireAcknowledgement=true)
 {
  // Deliberately no Store.Read/IsCurrentMapOwner here: called within Store's
  // guarded Core callbacks. Store independently checks exact map owner/current
  // root before and after this held-world callback, preventing reentrant writes.
  var s=held??throw Bad("held_root_missing");var w=live();
  if(disposed||s.PlayerLife is not {Hp:>0}||!w.Alive||w.CharacterId!=character||w.Connection!=connection||s.CharacterId!=character||s.ConnectionGeneration!=connection||w.Position!=s.Position||w.Position.MapId!=map||w.Position.MapEpoch!=epoch||w.Population.ClientMapId!=map||w.Population.MapEpoch!=epoch||w.Population.Entities is null||w.Population.Entities.Length>NewConfiguredPopulationContract.MaximumEntitiesPerMap||(requireAcknowledgement&&acknowledgedEpoch!=epoch)||!nativeContains(map,w.Position.X,w.Position.Z))throw Bad($"live_native_root_fence:d={disposed};hp={s.PlayerLife?.Hp};live={w.Alive};ch={w.CharacterId==character&&s.CharacterId==character};conn={w.Connection==connection&&s.ConnectionGeneration==connection};pose={w.Position==s.Position};map={w.Position.MapId==map&&w.Population.ClientMapId==map};ep={w.Position.MapEpoch==epoch&&w.Population.MapEpoch==epoch};ack={acknowledgedEpoch==epoch};nav={nativeContains(map,w.Position.X,w.Position.Z)}");
  return new(character,connection,map,epoch,s.Position.Revision,s.DerivedLevel,s.Quest.Genesis.CareerEnum,s.Quest.Genesis.Sect,0,0,true);
 }
 private NewConfiguredEntityState? CurrentNpc(NewTalkFamilyNpc source)
 {
  _=HeldWorld();var w=live();var candidates=w.Population.Entities.Where(x=>x.Entity.EntityId==source.Identity.EntityId).ToArray();if(candidates.Length!=1)return null;var row=candidates[0];var e=row.Entity;
  binding.NpcSource.RequireEntity(e);
  if(!row.Alive||row.Generation<1||!e.IsNpc||e.EntityId!=source.Identity.EntityId||e.SourceId!=source.Identity.SpawnId||e.PrototypeId!=source.Identity.PrototypeId||e.ClientMapId!=source.Identity.MapId||e.SourceRecordSha256!=source.Identity.SourceSha256||e.Name!=source.Name||e.X!=source.X||e.Y!=source.Y||e.Z!=source.Z)return null;
  return row;
 }
 private bool Contact(NewTalkFamilyNpc source,long generation)
 {var row=CurrentNpc(source);if(row is null||row.Generation!=generation)return false;var w=live();if(w.Position!=held!.Position||w.Population.ClientMapId!=map||w.Population.MapEpoch!=epoch||!w.Alive)return false;double x=w.Position.X-row.Entity.X,z=w.Position.Z-row.Entity.Z;return x*x+z*z<=1.5*1.5;}
 private void RequireActualMapOwner()
 {if(journal is null||!store.IsCurrentMapOwner(owner,journal,character,connection,map,epoch))throw Bad("actual_store_map_owner_retired");}
 private void CheckOutside(){if(disposed||inStoreCall)throw Bad("disposed_or_reentrant");}
 public void CancelContact()
 {lock(gate){if(disposed)return;CheckOutside();capability=null;preparedNpc=null;preparedGeneration=0;if(!attached||store.IsFaulted)return;if(journal is not null&&store.IsCurrentMapOwner(owner,journal,character,connection,map,epoch))store.CancelGeneric(owner);}}
 public void Dispose(){lock(gate){if(disposed)return;CancelContact();disposed=true;acknowledgedEpoch=0;}}
 private static NewTalkFamilyObservation Talk(NewKillTaskObservation o)=>new(o.World,o.Generic,o.RootRevision,o.RootSha256,o.RootExperience,o.OwnerCurrent,o.CompleteRosterAcknowledged);
 private static NewKillTaskObservation Kill(NewTalkFamilyObservation o)=>new(o.World,o.Generic,o.RootRevision,o.RootSha256,o.RootExperience,o.OwnerCurrent,o.CompleteRosterAcknowledged);
 private static NewTalkFamilyNpc Npc(NewKillTaskNpc n)=>new(n.Identity,n.Name,n.X,n.Y,n.Z);
 private static InvalidOperationException Bad(string name)=>new("default_generic_store_"+name);
}
