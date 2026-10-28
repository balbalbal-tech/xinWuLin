using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Trusted Host observation, never deserialized from a client. Authentication and
// final roster receipt come from Host; actual Store/map lease is checked here too.
internal sealed record NewTalkKillLiveWorld(string CharacterId,long Connection,QuestWorldPosition Position,bool Alive,NewConfiguredPopulationSnapshot Population);
internal sealed class NewTalkKillStoreBackend:INewKillTaskBackend,INewTalkFamilyBackend,G.ITrustedWorld,IDisposable
{
 private readonly object gate;private readonly FreshCombatQuestStore store;private readonly AggregateLease owner;private readonly MapJournal journal;private readonly NewKillTaskBinding binding;private readonly NewTalkFamilyBinding talkBinding;
 private readonly Func<NewTalkKillLiveWorld> live;private readonly Func<uint,double,double,bool> nativeContains;private readonly G.IMonotonicClock clock;
 private readonly string character;private readonly long connection,epoch;private readonly uint map;
 private CombatQuestSnapshot? held;private bool attached,disposed,inStoreCall;private long acknowledgedEpoch;private GenericRootCapability? capability;private NewKillTaskNpc? preparedNpc;private long preparedGeneration;
 internal NewTalkKillStoreBackend(object hostGate,FreshCombatQuestStore actualStore,AggregateLease actualLease,MapJournal actualJournal,NewKillTaskBinding source,NewTalkFamilyBinding talkSource,Func<NewTalkKillLiveWorld> trustedWorld,Func<uint,double,double,bool> trustedNativeContains,G.IMonotonicClock time)
 {
  gate=hostGate;store=actualStore;owner=actualLease;journal=actualJournal;binding=source;talkBinding=talkSource;if(!ReferenceEquals(binding.Deployment,talkBinding.Deployment))throw Bad("one_exact_composite_deployment");live=trustedWorld;nativeContains=trustedNativeContains;clock=time;
  lock(gate){held=store.Read();character=held.CharacterId;connection=held.ConnectionGeneration;map=checked((uint)held.Position.MapId);epoch=held.Position.MapEpoch;if(map!=1||store.IsRuntimeFieldProfile||store.RuntimePrototypePolicy is not null||store.RuntimeMapPolicies is not null)throw Bad("ordinary_map1_only_no_runtime_field");RequireActualMapOwner();_=HeldWorld(requireAcknowledgement:false);}
 }
 // Only Host's final complete roster ACK path may call this. It does not infer an
 // ACK from State delivery or from merely constructing a backend/Session.
 internal void CompleteRosterAcknowledgement()
 {
  lock(gate)
  {
   CheckOutside();if(attached)throw Bad("already_attached");held=store.Read();RequireActualMapOwner();_=HeldWorld(requireAcknowledgement:false);acknowledgedEpoch=epoch;
   try{inStoreCall=true;store.AttachGeneric(owner,held,this,clock);attached=true;}
   catch{acknowledgedEpoch=0;throw;}
   finally{inStoreCall=false;}
   held=store.Read();_=Capture();
  }
 }
 // Called only after actual ordinary Combat publication and ACK return, outside
 // the combat journal callback, in the same serialized owner loop. This adapter
 // is not admitted for FieldV4/runtime-pose profiles. Inspect/Read never call it.
 internal NewKillTaskObservation ReconcileCommittedDeaths()
 {
  lock(gate)
  {
   CheckOutside();if(!attached)throw Bad("final_roster_ACK_required");
   held=store.Read();RequireActualMapOwner();_=HeldWorld();
   try{inStoreCall=true;store.ReconcileGenericCommittedDeaths(owner,held);}
   finally{inStoreCall=false;}
   return Capture();
  }
 }
 public NewKillTaskObservation Read(){lock(gate){CheckOutside();if(!attached)throw Bad("final_roster_ACK_required");return Capture();}}
 private NewKillTaskObservation Capture()
 {
  held=store.Read();RequireActualMapOwner();var context=HeldWorld();var before=held;
  if(before.GenericRoot is null)throw Bad("same_root_generic_partition_missing");
  var after=store.Read();RequireActualMapOwner();if(!ReferenceEquals(before,after))throw Bad("root_changed_during_observation");
  return new(context,before.GenericRoot.Transaction.After,before.StoreRevision,before.AggregateSha256,before.AvailableExperience,true,true);
 }
 public bool IsCurrentNpcContact(NewKillTaskObservation observed,NewKillTaskNpc source,long generation)
 {lock(gate){CheckOutside();Match(observed);return Contact(source,generation);}}
 public object Prepare(NewKillTaskObservation observed,uint questId,G.ActionKind action,G.NpcIdentity npc)
 {
  lock(gate)
  {
   CheckOutside();if(action is not(G.ActionKind.Accept or G.ActionKind.Submit))throw Bad("only_accept_or_submit");Match(observed);var n=binding.RequireSourceNpc(questId,npc);var current=CurrentNpc(n);if(current is null||!Contact(n,current.Generation))throw Bad("contact");
   return PrepareSource(questId,action,n,current.Generation);
  }
 }
 private object PrepareSource(uint questId,G.ActionKind action,NewKillTaskNpc n,long generation)
 {
  preparedNpc=n;preparedGeneration=generation;capability=null;
  try{inStoreCall=true;return capability=store.PrepareGeneric(owner,held!,questId,action,n.Identity);}
  catch{preparedNpc=null;preparedGeneration=0;throw;}
  finally{inStoreCall=false;}
 }
 private static NewTalkFamilyObservation TalkObservation(NewKillTaskObservation o)=>new(o.World,o.Generic,o.RootRevision,o.RootSha256,o.RootExperience,o.OwnerCurrent,o.CompleteRosterAcknowledged);
 private static NewKillTaskObservation KillObservation(NewTalkFamilyObservation o)=>new(o.World,o.Generic,o.RootRevision,o.RootSha256,o.RootExperience,o.OwnerCurrent,o.CompleteRosterAcknowledged);
 private static NewKillTaskNpc KillNpc(NewTalkFamilyNpc n)=>new(n.Identity,n.Name,n.X,n.Y,n.Z);
 NewTalkFamilyObservation INewTalkFamilyBackend.Read()=>TalkObservation(Read());
 bool INewTalkFamilyBackend.IsCurrentNpcContact(NewTalkFamilyObservation observed,NewTalkFamilyNpc source,long generation)=>IsCurrentNpcContact(KillObservation(observed),KillNpc(source),generation);
 object INewTalkFamilyBackend.Prepare(NewTalkFamilyObservation observed,uint questId,G.ActionKind action,G.NpcIdentity npc)
 {
  lock(gate){CheckOutside();if(action is not(G.ActionKind.Accept or G.ActionKind.Talk or G.ActionKind.Submit))throw Bad("talk_operation");Match(KillObservation(observed));var n=KillNpc(talkBinding.RequireSourceNpc(questId,npc));var current=CurrentNpc(n);if(current is null||!Contact(n,current.Generation))throw Bad("contact");return PrepareSource(questId,action,n,current.Generation);}
 }
 NewTalkFamilyCommit INewTalkFamilyBackend.Confirm(NewTalkFamilyObservation observed,object exactPreparedCapability)
 {var result=Confirm(KillObservation(observed),exactPreparedCapability);return new(result.Status,result.Acknowledged is null?null:TalkObservation(result.Acknowledged),result.ReceiptId,result.PersistenceAcknowledged);}
 public NewKillTaskCommit Confirm(NewKillTaskObservation observed,object exactPreparedCapability)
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
 private void Match(NewKillTaskObservation supplied)
 {var now=Capture();if(supplied.World!=now.World||supplied.RootRevision!=now.RootRevision||supplied.RootSha256!=now.RootSha256||supplied.RootExperience!=now.RootExperience||G.Policy.Hash(supplied.Generic)!=G.Policy.Hash(now.Generic))throw Bad("full_root_compare_and_swap");}
 G.WorldContext G.ITrustedWorld.Read()=>HeldWorld();
 bool G.ITrustedWorld.IsContact(G.NpcIdentity npc)=>preparedNpc is{} p&&p.Identity==npc&&Contact(p,preparedGeneration);
 private G.WorldContext HeldWorld(bool requireAcknowledgement=true)
 {
  // Deliberately no Store.Read/IsCurrentMapOwner here: called within Store's
  // guarded Core callbacks. Store independently checks exact map owner/current
  // root before and after this held-world callback, preventing reentrant writes.
  var s=held??throw Bad("held_root_missing");var w=CheckedLive(requireAcknowledgement);
  return new(character,connection,map,epoch,s.Position.Revision,s.DerivedLevel,s.Quest.Genesis.CareerEnum,s.Quest.Genesis.Sect,0,0,true);
 }
 private NewTalkKillLiveWorld CheckedLive(bool requireAcknowledgement=true)
 {
  var s=held??throw Bad("held_root_missing");var w=live();
  if(disposed||!w.Alive||w.CharacterId!=character||w.Connection!=connection||s.CharacterId!=character||s.ConnectionGeneration!=connection||w.Position!=s.Position||w.Position.MapId!=map||w.Position.MapEpoch!=epoch||w.Population.ClientMapId!=map||w.Population.MapEpoch!=epoch||w.Population.Entities is null||w.Population.Entities.Length>NewConfiguredPopulationContract.MaximumEntitiesPerMap||(requireAcknowledgement&&acknowledgedEpoch!=epoch)||!nativeContains(map,w.Position.X,w.Position.Z))throw Bad("live_native_root_fence");
  return w;
 }
 private NewConfiguredEntityState? CurrentNpc(NewKillTaskNpc source)
 {
  return CurrentNpc(source,CheckedLive());
 }
 private static NewConfiguredEntityState? CurrentNpc(NewKillTaskNpc source,NewTalkKillLiveWorld w)
 {
  var candidates=w.Population.Entities.Where(x=>x.Entity.EntityId==source.Identity.EntityId).ToArray();if(candidates.Length!=1)return null;var row=candidates[0];var e=row.Entity;
  // Exact identity and owned source fields are checked against the immutable Kill binding below.
  if(!row.Alive||row.Generation<1||!e.IsNpc||e.EntityId!=source.Identity.EntityId||e.SourceId!=source.Identity.SpawnId||e.PrototypeId!=source.Identity.PrototypeId||e.ClientMapId!=source.Identity.MapId||e.SourceRecordSha256!=source.Identity.SourceSha256||e.Name!=source.Name||e.X!=source.X||e.Y!=source.Y||e.Z!=source.Z)return null;
  return row;
 }
 private bool Contact(NewKillTaskNpc source,long generation)
 {var row=CurrentNpc(source);if(row is null||row.Generation!=generation)return false;var w=CheckedLive();if(CurrentNpc(source,w)!=row)return false;if(w.Position!=held!.Position||w.Population.ClientMapId!=map||w.Population.MapEpoch!=epoch||!w.Alive)return false;double x=w.Position.X-row.Entity.X,z=w.Position.Z-row.Entity.Z;return x*x+z*z<=1.5*1.5;}
 private void RequireActualMapOwner()
 {if(!store.IsCurrentMapOwner(owner,journal,character,connection,map,epoch))throw Bad("actual_store_map_owner_retired");}
 private void CheckOutside(){if(disposed||inStoreCall)throw Bad("disposed_or_reentrant");}
 public void CancelContact()
 {lock(gate){capability=null;preparedNpc=null;preparedGeneration=0;if(disposed||inStoreCall||!attached||store.IsFaulted)return;if(store.IsCurrentMapOwner(owner,journal,character,connection,map,epoch))store.CancelGeneric(owner);}}
 public void Dispose(){lock(gate){if(disposed)return;CancelContact();disposed=true;acknowledgedEpoch=0;}}
 private static InvalidOperationException Bad(string name)=>new("kill_task_store_"+name);
}
