using System.Text.Json;
using System.Collections.Immutable;
using G=XinWuLin.GenericNewQuest;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
namespace XinWuLin.All31ManualLevel.Persistence;

// The only generic persisted state is inside the complete root aggregate. No
// independent journal, XP balance file, or second publication point exists.
public sealed record GenericRootProgress(long RootRevision,string BeforeRootSha256,G.QuestTransaction Transaction);
public sealed class GenericRootCapability
{
 internal GenericRootCapability(G.ContactEvidence evidence,string root,long revision,AggregateLease owner){Evidence=evidence;Root=root;Revision=revision;Owner=owner;}
 internal readonly G.ContactEvidence Evidence;internal readonly string Root;internal readonly long Revision;internal readonly AggregateLease Owner;
}
public sealed partial class FreshCombatQuestStore
{
 private static void RequireGenericRootDeployment(G.Deployment deployment)
 {if(deployment.QuestIds.Any(id=>deployment.Get(id).Primitive=="Guide")){if(!deployment.QuestIds.SequenceEqual(new uint[]{1204,1205,1206,1207,1208})||deployment.Get(1206).Primitive!="Guide"||deployment.Get(1206).Guide is null||deployment.Get(1206).Experience!=650)throw new InvalidDataException("generic_guide_deployment");}else G.KillRootRecoveryRules.RequireDeployment(deployment);if(deployment.QuestIds.Any(id=>id is 1201 or 1202 or 1203))throw new InvalidDataException("generic_reserved_legacy_slot");}
 private GenericSession? genericSession;private GenericRootCapability? genericCapability;
 public CombatQuestSnapshot AttachGeneric(AggregateLease owner,CombatQuestSnapshot expected,G.ITrustedWorld trustedWorld,G.IMonotonicClock clock)
 {
  lock(gate){RequireLease(owner);CheckExpected(expected);if(genericDeployment is null)throw Conflict("generic_profile_not_enabled");if(current.PlayerLife?.Hp==0)throw Conflict("generic_dead_owner");_=RequireGenericMapOwner(owner);
   if(genericSession?.Core is not null)throw Conflict("generic_session_already_attached");
   genericCapability=null;genericGuideCapability=null;genericSession=null;levelOperationBusy=true;
   try {var session=new GenericSession(this,owner,current,trustedWorld);genericSession=session;
    session.Core=current.GenericRoot is null?new G.QuestEngine(genericDeployment,session,session,clock,session):G.QuestEngine.RestoreFromRoot(genericDeployment,session,session,clock,session);
    ReconcileGenericDeaths(session);return current;
   }catch{if(genericSession is {OutcomeUnknown:true} or {PublicationAttempted:true})IsFaulted=true;genericSession=null;throw;}finally{levelOperationBusy=false;}
  }
 }
 public GenericRootCapability PrepareGeneric(AggregateLease owner,CombatQuestSnapshot expected,uint quest,G.ActionKind action,G.NpcIdentity npc)
 {
  lock(gate){RequireLease(owner);CheckExpected(expected);if(current.PlayerLife?.Hp==0)throw Conflict("generic_dead_owner");var s=RequireGeneric(owner);genericCapability=null;genericGuideCapability=null;levelOperationBusy=true;
   try{s.Expected=current;var cap=s.Core!.Prepare(quest,action,npc);return genericCapability=new(cap,current.AggregateSha256,current.StoreRevision,owner);}finally{levelOperationBusy=false;}}
 }
 public G.OperationResult ConfirmGeneric(AggregateLease owner,CombatQuestSnapshot expected,GenericRootCapability capability)
 {
  lock(gate){RequireLease(owner);var cap=genericCapability;genericCapability=null;genericGuideCapability=null;
   if(cap is null||!ReferenceEquals(cap,capability)||!ReferenceEquals(owner,cap.Owner))throw Conflict("generic_capability_foreign_retired");
   CheckExpected(expected);if(current.PlayerLife?.Hp==0)throw Conflict("generic_dead_owner");if(cap.Root!=current.AggregateSha256||cap.Revision!=current.StoreRevision)throw Conflict("generic_full_root_cas");var s=RequireGeneric(owner);levelOperationBusy=true;
   try{s.Expected=current;var result=s.Core!.Confirm(cap.Evidence);if(result.Status=="OutcomeUnknown"){IsFaulted=true;s.OutcomeUnknown=true;}return result;}finally{levelOperationBusy=false;}}
 }
 public void CancelGeneric(AggregateLease owner){lock(gate){RequireLease(owner);genericCapability=null;genericGuideCapability=null;RequireGeneric(owner).Core!.CancelContact();}}
 private MapJournal RequireGenericMapOwner(AggregateLease owner)
 {var map=activeMapJournal;if(current.ConnectionGeneration<1||leaseConnectionGeneration!=current.ConnectionGeneration||map is null||map.Retired||!map.Entered||!ReferenceEquals(map.Owner,owner)||!ReferenceEquals(map.Store,this)||map.Entry.CharacterId!=current.CharacterId||map.Entry.ConnectionGeneration!=current.ConnectionGeneration||map.Entry.Position.MapId!=current.Position.MapId||map.Entry.Position.MapEpoch!=current.Position.MapEpoch)throw Conflict("generic_requires_actual_map_owner");return map;}
 private GenericSession RequireGeneric(AggregateLease owner){var s=genericSession;if(s is null||s.Core is null||!ReferenceEquals(s.Owner,owner))throw Conflict("generic_session_not_attached");return s;}
 private static G.WorldContext Projection(CombatQuestSnapshot s)=>new(s.CharacterId,s.ConnectionGeneration,(uint)s.Position.MapId,s.Position.MapEpoch,s.Position.Revision,s.DerivedLevel,s.Quest.Genesis.CareerEnum,s.Quest.Genesis.Sect,0,0,s.PlayerLife?.Hp is null or >0);
 private sealed class NoDeaths:G.IConfirmedDeathReader {public long LatestSequence=>0;public bool TryRead(object value,out G.ConfirmedDeath? death){death=null;return false;}}
 private sealed class GenericSession(FreshCombatQuestStore store,AggregateLease owner,CombatQuestSnapshot expected,G.ITrustedWorld world):G.ITrustedWorld,G.IRootBoundQuestJournal,G.IConfirmedDeathReader,G.IRootDeathHistory,G.IGuideRootProofAuthority
 {
  public long LatestSequence{get{Owned();return store.genericDeployment!.QuestIds.Any(id=>store.genericDeployment.Get(id).Primitive=="Kill")?store.current.StoreRevision:0;}}
  public bool TryRead(object value,out G.ConfirmedDeath? death){Owned();death=null;return false;}
  public void RequireCommitted(G.ConfirmedDeath death){Owned();store.CheckExpected(Expected);ReadRootDeathHistory(store.root,store.current.KillQuest.Deaths,store.current.StoreRevision,store.current.CharacterId,store.registry).RequireCommitted(death);}
  internal readonly AggregateLease Owner=owner;internal CombatQuestSnapshot Expected=expected;internal G.QuestEngine? Core;internal bool OutcomeUnknown;internal bool PublicationAttempted;
  private void Owned(){if(store.disposed||store.IsFaulted||!ReferenceEquals(store.activeLease,Owner)||!ReferenceEquals(store.genericSession,this)||store.leaseConnectionGeneration!=store.current.ConnectionGeneration)throw Conflict("root_generic_owner_retired");_=store.RequireGenericMapOwner(Owner);}
  public G.WorldContext Read(){Owned();var before=store.current;var map=store.activeMapJournal;var c=world.Read();Owned();if(!ReferenceEquals(map,store.activeMapJournal)||!ReferenceEquals(before,store.current)||c!=Projection(store.current))throw Conflict("generic_world_not_root_authority");return c;}
  public bool IsContact(G.NpcIdentity npc){Owned();var before=store.current;var map=store.activeMapJournal;bool value=world.IsContact(npc);Owned();if(!ReferenceEquals(map,store.activeMapJournal)||!ReferenceEquals(before,store.current))throw Conflict("generic_contact_reentered_root");return value;}
  public G.Aggregate ReadRecovered(string deploymentSha){Owned();store.CheckExpected(Expected);if(deploymentSha!=store.genericDeployment!.Sha256)throw Conflict("generic_recovery_deployment");return store.current.GenericRoot?.Transaction.After??throw Conflict("generic_no_recovered_partition");}
  public void ValidateRootResume(G.Aggregate recovered,G.WorldContext current){Owned();store.CheckExpected(Expected);if(G.Policy.Hash(recovered)!=G.Policy.Hash(store.current.GenericRoot?.Transaction.After)||current!=Projection(store.current))throw Conflict("root_resume_not_validated_snapshot");G.RootRecoveryRules.ResumeScope(recovered.World,current);}
  public G.GuideRootObservation ReadCurrent(){Owned();store.CheckExpected(Expected);_=Read();return GuideObservation(store.current);}
  public void RequireActiveInstance(G.GuideRootObservation root,uint quest,string instance,string source,G.GuideSourceTarget target)
  {Owned();store.CheckExpected(Expected);ValidateGuideActive(store.genericDeployment!,store.current,root,quest,instance,source,target);}
  public void RequireDirectPreviousRoot(G.GuideRootObservation expected)
  {if(ReadCurrent()!=expected)throw Conflict("guide_exact_previous_root_required");}
  public G.JournalAck Commit(G.QuestTransaction tx)
  {
   try {Owned();store.CheckExpected(Expected);var before=store.current;var projected=Read();
    ValidateGenericAcceptedDeathFloor(store.genericDeployment!,tx,before.StoreRevision);
    G.RootRecoveryRules.Transition(store.genericDeployment!,before.GenericRoot?.Transaction.After,tx,projected,this,this);
    var next=new GenericRootProgress(checked(before.StoreRevision+1),before.AggregateSha256,tx);
    PublicationAttempted=true;store.Commit(before.Position,before.Inventory,before.Quest,before.Combat,before.KillQuest,genericRoot:next);
    Expected=store.current;return new(G.CommitStatus.Applied,tx.TransactionSha256,tx.AfterSha256);
   }catch(QuestStoreConflictException){return new(G.CommitStatus.Rejected,"","");}
   catch{OutcomeUnknown=true;store.IsFaulted=true;return new(G.CommitStatus.OutcomeUnknown,"","");}
  }
 }
 private static void ValidateGenericAcceptedDeathFloor(G.Deployment deployment,G.QuestTransaction transaction,long beforeRootRevision)
 {
  if(transaction.Kind!="Accept")return;
  long expected=deployment.QuestIds.Any(id=>deployment.Get(id).Primitive=="Kill")?beforeRootRevision:0;
  if(transaction.After.Quests.IsDefaultOrEmpty||transaction.After.Quests[^1].AcceptedDeathFloor!=expected)throw Conflict("generic_accept_death_floor_not_root_revision");
 }
 private static void ValidateGenericSnapshot(GenericRootProgress? p,long revision,string character,G.Deployment deployment,G.IRootDeathHistory history)
 {
  if(p is null)return;var tx=p.Transaction;
  if(p.RootRevision is <1||p.RootRevision>revision||!Hash(p.BeforeRootSha256)||tx is null||tx.After.CharacterId!=character||tx.AfterSha256!=G.Policy.Hash(tx.After)||tx.TransactionSha256!=G.Policy.Hash(tx with{TransactionSha256=""}))throw Conflict("generic_root_snapshot_shape");
  if(deployment.QuestIds.Any(id=>deployment.Get(id).Primitive=="Guide"))G.GuideRootRecovery.Snapshot(deployment,tx.After,history);else if(deployment.QuestIds.Any(id=>deployment.Get(id).Primitive=="Kill"))G.KillRootRecoveryRules.Snapshot(deployment,tx.After,history);else G.RecoveryRules.Snapshot(deployment,tx.After);
 }
 private static string GenericPreservedHash(Aggregate a){var n=JsonSerializer.SerializeToNode(a,Json)!.AsObject();n.Remove("storeRevision");n.Remove("genericRoot");return Codec.Hash(System.Text.Encoding.UTF8.GetBytes(n.ToJsonString(Json)));}
 private static void ValidateGenericHistory(string directory,Marker marker,PinnedPolicy policy,All31Registry registry,CombatQuestSnapshot latest,PrototypeRuntimePolicy? prototypePolicy,G.Deployment deployment,Func<byte[],CommitRecord,CombatQuestSnapshot>? decodeRecovered=null)
 {
  CombatQuestSnapshot? previous=null;Aggregate? previousWire=null;
  for(long i=0;i<=latest.StoreRevision;i++){
   var r=Parse<CommitRecord>(ReadFile(directory,CommitName(i),4096));var raw=ReadFile(directory,r.AggregateFile,MaximumAggregateBytes);if(Codec.Hash(raw)!=r.AggregateSha256)throw Conflict("generic_root_history_hash");
   var a=Parse<Aggregate>(raw);var now=(decodeRecovered is null?DecodeAggregate(raw,marker,r,policy,registry,directory,prototypePolicy:prototypePolicy,genericDeployment:deployment):decodeRecovered(raw,r));var g=now.GenericRoot;
   if(previous is null){if(g is not null)throw Conflict("generic_root_genesis_must_be_empty");}
   else if(G.Policy.Hash(g)!=G.Policy.Hash(previous.GenericRoot)){
    if(g is null||g.RootRevision!=i||g.BeforeRootSha256!=previous.AggregateSha256||GenericPreservedHash(a)!=GenericPreservedHash(previousWire!))throw Conflict("generic_requires_single_root_cas");
    ValidateGenericAcceptedDeathFloor(deployment,g.Transaction,previous.StoreRevision);
    G.RootRecoveryRules.Transition(deployment,previous.GenericRoot?.Transaction.After,g.Transaction,Projection(previous),ReadRootDeathHistory(directory,previous.KillQuest.Deaths,previous.StoreRevision,previous.CharacterId,registry),new HistoricalGuideAuthority(deployment,previous));
   }
   previous=now;previousWire=a;
  }
 }
}
