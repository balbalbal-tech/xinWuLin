using System.Collections.Immutable;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
namespace XinWuLin.All31ManualLevel.Persistence;
public sealed record TrustedCombatContext(string CharacterId,long ConnectionGeneration,QuestWorldPosition Position,bool Alive);
// NEW in-memory evidence only; never a wire result or entry/gameplay permission.
public sealed record MapEntryCommitReceipt(TrustedCombatContext Entry,string Kind,uint RuntimeMapId,
 string CharacterId,uint MapId,long MapEpoch,string MutationSha256,string Checkpoint);
/// <summary>Server-only owned context. Construct via PrepareMapEntry; never deserialize.</summary>
public sealed class MapJournal:IRuntimePoseCombatJournal,IOrdinaryPoseCombatJournal,ITrainingDamageCombatJournal,IObservedAttackJournal,IDisposable
{
 internal readonly FreshCombatQuestStore Store;internal readonly AggregateLease Owner;internal readonly CombatQuestSnapshot Expected;internal readonly Func<TrustedCombatContext> Context;internal readonly IServerHitGeometry Geometry;internal readonly TrustedCombatContext Entry;internal bool Entered,Retired;
 public IServerRuntimeTargetPose? RuntimePoseSource{get;}
 public bool UsesOrdinaryTargetPoses=>Store.UsesOrdinaryTargetPoses;
 public bool UsesTrainingDamage=>Store.IsTrainingDamageProfile;
 public TrainingDamageBinding CaptureDamageBinding(RuntimeTargetPoseQuery query)=>Store.CaptureDamageBinding(this,query);
 public void BindOrdinaryCore(WorldCombatCore owner)=>Store.BindOrdinaryCore(this,owner);
 public RuntimeTargetPoseObservation CaptureOrdinaryPose(RuntimeTargetPoseQuery query)=>Store.CaptureOrdinaryPose(this,query);
 internal WorldCombatCore? RuntimeCore;internal readonly PrototypeRuntimePolicy? OwnedPrototypePolicy;
 public void BindRuntimeCore(WorldCombatCore owner)=>Store.BindRuntimeCore(this,owner);
 internal MapJournal(FreshCombatQuestStore s,AggregateLease owner,CombatQuestSnapshot expected,Func<TrustedCombatContext> context,IServerHitGeometry geometry,TrustedCombatContext entry,IServerRuntimeTargetPose? poses=null,PrototypeRuntimePolicy? prototypePolicy=null){OwnedPrototypePolicy=prototypePolicy;RuntimePoseSource=poses;Store=s;Owner=owner;Expected=expected;Context=context;Geometry=geometry;Entry=entry;}
 // Same journal object: preserve Core/Store exact reference ownership.
 public MapEntryCommitReceipt? EntryCommitReceipt {get;private set;}
 public JournalAcknowledgement Commit(CombatMutation proposal)
 {
  bool entryAttempt=!Entered&&!Retired;
  var ack=Store.CommitMap(this,proposal);
  // Only observation is protected. The original Store call/exception and ACK are unchanged.
  try
  {
   string expectedKind=Expected.Maps.ContainsKey((uint)Entry.Position.MapId)?"Resume":"Genesis";
   if(EntryCommitReceipt is null&&entryAttempt&&Entered&&!Retired&&proposal is not null&&proposal.After is not null&&
      proposal.Kind==expectedKind&&proposal.After.CharacterId==Entry.CharacterId&&
      proposal.After.MapId==Entry.Position.MapId&&proposal.After.MapEpoch==Entry.Position.MapEpoch&&
      ack is not null&&ack.Status==JournalStatus.Committed&&
      ack.MutationSha256==proposal.MutationSha256&&ack.Checkpoint==proposal.AfterCheckpoint)
    EntryCommitReceipt=new(Entry,proposal.Kind,proposal.After.RuntimeMapId,proposal.After.CharacterId,
     proposal.After.MapId,proposal.After.MapEpoch,ack.MutationSha256,ack.Checkpoint);
  }
  catch { /* A missing observation cannot change the real commit result. */ }
  return ack!; // Null-forgiving is compile-time only: preserve the original returned value.
 }
 public JournalAcknowledgement CommitObserved(WorldCombatCore core,ObservedAttackRequest original,ObservedAttackRequest settlement,CombatMutation mutation,ICombatCommitContext context)=>Store.CommitObservedMap(this,core,original,settlement,mutation,context);
 public CombatMutation ReadCurrent()=>Store.ReadMap(this);
 public void Dispose()=>Store.RetireMap(this);
}
public sealed partial class FreshCombatQuestStore
{
 private MapJournal? activeMapJournal;private long leaseConnectionGeneration;
 public MapJournal PrepareMapEntry(AggregateLease owner,CombatQuestSnapshot expected,Func<TrustedCombatContext> context,IServerHitGeometry geometry)=>PrepareMapEntryCore(owner,expected,context,geometry,null);
 public MapJournal PrepareRuntimeFieldMapEntry(AggregateLease owner,CombatQuestSnapshot expected,Func<TrustedCombatContext> context,IServerHitGeometry geometry,IServerRuntimeTargetPose poses)
 {ArgumentNullException.ThrowIfNull(poses);return PrepareMapEntryCore(owner,expected,context,geometry,poses);}
 private MapJournal PrepareMapEntryCore(AggregateLease owner,CombatQuestSnapshot expected,Func<TrustedCombatContext> context,IServerHitGeometry geometry,IServerRuntimeTargetPose? poses)
 {lock(gate){if(HasRuntimeTargetPoses!=(poses is not null))throw Conflict("field_pose_profile_binding");RequireLease(owner);CheckExpected(expected);ArgumentNullException.ThrowIfNull(context);ArgumentNullException.ThrowIfNull(geometry);var c=context();ValidateContext(c);if(leaseConnectionGeneration==0?c.ConnectionGeneration<=current.ConnectionGeneration:c.ConnectionGeneration!=leaseConnectionGeneration)throw Conflict("connection_generation_must_advance_on_rebind");if(c.Position.Revision<=current.Position.Revision||c.Position.MapEpoch<=current.Position.MapEpoch)throw Conflict("entry_requires_new_world_revision_epoch");if(current.PlayerLife?.Hp==0&&c.Position.MapId!=current.Position.MapId)throw Conflict("dead_entry_same_map_only");RequireFieldMap(c.Position.MapId,HasRuntimeTargetPoses,prototypePolicy,mapPolicies);return new(this,owner,expected,context,geometry,c,poses,PolicyForMap((uint)c.Position.MapId));}}
 internal void BindRuntimeCore(MapJournal journal,WorldCombatCore owner)
 {
  lock(gate)
  {
   RequireLease(journal.Owner);
   if(!HasRuntimeTargetPoses||!ReferenceEquals(owner.RuntimePrototypePolicy,journal.OwnedPrototypePolicy)||!ReferenceEquals(journal.Store,this)||journal.RuntimePoseSource is null||journal.RuntimeCore is not null||journal.Entered||journal.Retired||!owner.OwnsRuntimeBinding(journal,journal.RuntimePoseSource))throw Conflict("runtime_core_exact_owned_binding");
   CheckExpected(journal.Expected);journal.RuntimeCore=owner;
  }
 }
 public bool IsCurrentMapOwner(AggregateLease owner,MapJournal journal,string characterId,long connectionGeneration,uint mapId,long epoch)
 {
  lock(gate)
  {
   if(disposed||IsFaulted||levelOperationBusy||owner is null||journal is null||!ReferenceEquals(owner,activeLease)||
      !ReferenceEquals(journal.Store,this)||!ReferenceEquals(journal.Owner,owner)||!ReferenceEquals(journal,activeMapJournal)||!journal.Entered||journal.Retired)return false;
   return characterId==current.CharacterId&&journal.Entry.CharacterId==characterId&&connectionGeneration>0&&
     current.ConnectionGeneration==connectionGeneration&&leaseConnectionGeneration==connectionGeneration&&journal.Entry.ConnectionGeneration==connectionGeneration&&
     current.Position.MapId==mapId&&current.Position.MapEpoch==epoch&&journal.Entry.Position.MapId==mapId&&journal.Entry.Position.MapEpoch==epoch;
  }
 }
 private void ValidateContext(TrustedCombatContext c){if(c is null||c.CharacterId!=current.CharacterId||c.ConnectionGeneration<1||(current.PlayerLife is null?!c.Alive:c.Alive!=(current.PlayerLife.Hp>0)))throw Conflict("context_owner_alive");ValidatePosition(c.Position);}
 internal void RetireMap(MapJournal j){lock(gate){j.Retired=true;if(ReferenceEquals(j,activeMapJournal)){RetireOrdinaryTargetWatch();activeMapJournal=null;}}}
 internal CombatMutation ReadMap(MapJournal j){lock(gate){RequireLease(j.Owner);if(j.Retired||j.Entered&&!ReferenceEquals(j,activeMapJournal))throw Conflict("retired_map_session");var c=j.Context();ValidateContext(c);if(c.ConnectionGeneration!=j.Entry.ConnectionGeneration||c.Position.MapId!=j.Entry.Position.MapId||c.Position.MapEpoch!=j.Entry.Position.MapEpoch)throw Conflict("map_context_changed");if(!j.Entered){CheckExpected(j.Expected);if(c!=j.Entry)throw Conflict("entry_context_changed");}else if(c.Position!=current.Position)throw Conflict("active_world_changed");return current.Maps.GetValueOrDefault((uint)c.Position.MapId)??throw Conflict("map_has_no_committed_genesis");}}
 internal JournalAcknowledgement CommitMap(MapJournal j,CombatMutation p)
 {lock(gate){try{return CommitMapChecked(j,p);}catch(QuestStoreConflictException){return new(JournalStatus.Rejected,"","");}catch{RetireOrdinaryTargetWatch();j.Retired=true;return new(JournalStatus.OutcomeUnknown,"","");}}}
 private JournalAcknowledgement CommitMapChecked(MapJournal j,CombatMutation p,ObservedCommitInvocation? observedInvocation=null)
 {
  RequireLease(j.Owner);if(p is null||p.After is null)throw Conflict("null_mutation");if(j.Retired||j.Entered&&!ReferenceEquals(j,activeMapJournal))throw Conflict("retired_map_session");var context=j.Context();ValidateContext(context);if(context.ConnectionGeneration!=j.Entry.ConnectionGeneration||context.Position.MapId!=j.Entry.Position.MapId||context.Position.MapEpoch!=j.Entry.Position.MapEpoch)throw Conflict("map_session_fence");
  if(!j.Entered){CheckExpected(j.Expected);if(context!=j.Entry||p.Kind is not ("Genesis" or "Resume"))throw Conflict("entry_atomic_genesis_or_resume");}else if(context.Position!=current.Position||p.Kind is "Genesis" or "Resume")throw Conflict("active_map_fence");
  if(p is null||p.ObservedAtMilliseconds<0||p.ObservedAtMilliseconds>NewCombatPolicy.MaximumLogicalMilliseconds||!Id(p.TransactionId)||p.MutationSha256!=NewCombatPolicy.Hash(p with{MutationSha256=""})||p.AfterCheckpoint!=NewCombatPolicy.Hash(p.After)||current.KillQuest.CombatTransactions.Contains(p.TransactionId,StringComparer.Ordinal))throw Conflict("mutation_hash_or_replay");
  if(p.After.MapId!=context.Position.MapId||p.After.MapEpoch!=context.Position.MapEpoch||p.After.CharacterId!=current.CharacterId)throw Conflict("mutation_world_scope");
  var before=current.Maps.GetValueOrDefault(p.After.MapId);ValidateCombatState(p.After,registry,current.CharacterId,context.Position,IsRuntimeFieldProfile,j.OwnedPrototypePolicy,IsTrainingDamageProfile);ValidateDelta(before?.After,p,before?.ObservedAtMilliseconds??0);
  if(p.Kind=="Damage")
  {
   if(current.PlayerLife?.Hp==0||!context.Alive)throw Conflict("ordinary_player_dead_attack");
   var target=p.After.Targets.Single(x=>x.Identity.EntityId==p.EntityId);var expected=current;double tx=target.Identity.X,tz=target.Identity.Z;
   RuntimeTargetPoseQuery? query=null;
   if(UsesOrdinaryTargetPoses)
   {
    query=new(j.RuntimeCore??throw Conflict("ordinary_core_binding_missing"),p.After.InstanceId,p.After.MapId,p.After.MapEpoch,current.Combat!.Targets.Single(t=>t.Identity.EntityId==target.Identity.EntityId));
    var observed=CaptureOrdinaryPose(j,query);
    if(p.RuntimeHit is null||observed!=p.RuntimeHit.Target||p.RuntimeHit.OwnerWorldRevision!=context.Position.Revision||p.RuntimeHit.OwnerX!=context.Position.X||p.RuntimeHit.OwnerZ!=context.Position.Z)throw Conflict("ordinary_hit_pose_changed");
    tx=observed.X;tz=observed.Z;
   }
   if(HasRuntimeTargetPoses)
   {
    if(j.RuntimePoseSource is null||p.RuntimeHit is null)throw Conflict("runtime_hit_accessor_required");
    query=new(j.RuntimeCore??throw Conflict("runtime_core_binding_missing"),p.After.InstanceId,p.After.MapId,p.After.MapEpoch,target with{Revision=target.Revision-1});
    var observed=j.RuntimePoseSource.Capture(query);
    if(!(j.OwnedPrototypePolicy?.PoseValid(query,observed)??FieldRuntimeCombatPolicy.PoseValid(query,observed))||observed!=p.RuntimeHit.Target)throw Conflict("runtime_hit_pose_changed");tx=observed.X;tz=observed.Z;
   }
   bool admitted=j.Geometry.Admits(new(p.After.MapId,p.After.MapEpoch,context.Position.X,context.Position.Z,tx,tz));
   if(query is not null&&(UsesOrdinaryTargetPoses?CaptureOrdinaryPose(j,query):j.RuntimePoseSource!.Capture(query))!=p.RuntimeHit!.Target)throw Conflict("runtime_hit_pose_changed_after_geometry");
   RequireLease(j.Owner);
   if(!admitted||j.Context()!=context||current!=expected||j.Retired||!ReferenceEquals(j,activeMapJournal))throw Conflict("geometry_or_context_changed");
  }
  var progress=current.KillQuest with{CombatTransactions=current.KillQuest.CombatTransactions.Add(p.TransactionId),LastCombatMutation=p};
  if(p.DeathId is not null)
  {
   var t=p.After.Targets.Single(x=>x.Identity.EntityId==p.EntityId);if(progress.Deaths.Any(x=>x.DeathId==p.DeathId))throw Conflict("death_replay");bool eligible=p.After.MapId==1&&t.Identity.PrototypeId==1087&&progress.Phase==KillQuestPhase.Active&&progress.Count<3&&progress.AcceptedAtStoreRevision is long accepted&&accepted<=current.StoreRevision&&current.Quest.Phase==QuestPhase.Completed;
   var d=new ConsumedDeath(p.DeathId,p.After.MapId,p.After.InstanceId,t.Identity.EntityId,t.Identity.SpawnId,t.Generation,t.Identity.BinarySpawnRowSha256,t.Identity.CanonicalDecodedSpawnSha256,p.MutationSha256,p.After.Revision,current.StoreRevision+1,eligible,eligible?progress.AcceptedAtStoreRevision!.Value:-1);int count=progress.Count+(eligible?1:0);progress=progress with{Deaths=progress.Deaths.Add(d),Count=count,Phase=eligible&&count==3?KillQuestPhase.Ready:progress.Phase};
  }
  var killExperience=KillExperienceAfterCombat(p); // Reject candidate/capacity before consuming observed authority.
  var ground=GroundAfterCombat(p,progress); // Capacity must reject before observed authority is consumed or Core gets an ACK.
  if(observedInvocation is not null)ValidateAndConsumeObservedCommit(observedInvocation,j,p);
  Commit(context.Position,current.Inventory,current.Quest,p.After,progress,maps:current.Maps.SetItem(p.After.MapId,p),connectionGeneration:context.ConnectionGeneration,allowDead:p.Kind is "Genesis" or "Resume" or "Respawn",ordinaryPoses:OrdinaryPosesAfterCombat(p),ground:ground,killExperience:killExperience);leaseConnectionGeneration=context.ConnectionGeneration;
  if(activeMapJournal is not null&&!ReferenceEquals(activeMapJournal,j)){RetireOrdinaryTargetWatch();activeMapJournal.Retired=true;}activeMapJournal=j;j.Entered=true;
  return new(JournalStatus.Committed,p.MutationSha256,p.AfterCheckpoint);
 }
 private static void ValidateReceiptShape(CombatMutation p,bool field,PrototypeRuntimePolicy? prototypePolicy=null,bool ordinary=false,bool trainingDamage=false)
 {
  var a=p.After;if(!NewTrainingDamagePolicy.MutationShape(p,trainingDamage))throw Conflict("saved_training_damage_binding");if(!(ordinary?OrdinaryRuntimeCombatPolicy.HitShapeValid(p):(prototypePolicy?.HitShapeValid(p)??FieldRuntimeCombatPolicy.HitShapeValid(p,field))))throw Conflict("saved_runtime_hit_shape");
  if(p.Kind=="Genesis"){if(p.BeforeCheckpoint!=""||p.BeforeRevision!=0||a.Revision!=0||p.ObservedAtMilliseconds!=0)throw Conflict("saved_genesis_shape");}
  else if(!Hash(p.BeforeCheckpoint)||p.BeforeRevision!=a.Revision-1||p.BeforeRevision<0)throw Conflict("saved_before_shape");
  if(p.Kind=="Damage")
  {
   var t=a.Targets.SingleOrDefault(x=>x.Identity.EntityId==p.EntityId);if(t is null||(!trainingDamage&&p.Damage!=25)||a.LastAcceptedAttackAtMilliseconds!=p.ObservedAtMilliseconds||t.Hp>100||(t.Hp==100&&(!trainingDamage||p.DamageBinding?.Source?.Resolution.Outcome!=XinWuLin.SourceAlignedDamage.DamageOutcome.Miss)))throw Conflict("saved_damage_shape");
   if(t.Hp==0){if(p.KillerCharacterId!=a.CharacterId||p.DeathId!=$"{a.InstanceId}:{t.Identity.EntityId}:{t.Generation}"||t.DiedAtMilliseconds!=p.ObservedAtMilliseconds)throw Conflict("saved_death_shape");}else if(p.KillerCharacterId is not null||p.DeathId is not null)throw Conflict("saved_nonlethal_shape");
  }
  else if(p.EntityId is not null||p.Damage!=0||p.KillerCharacterId is not null||p.DeathId is not null)throw Conflict("saved_non_damage_shape");
  if(p.Kind=="Respawn"&&!a.Targets.Any(t=>t.Generation>1&&t.Hp==100))throw Conflict("saved_respawn_shape");
 }
 private static void ValidatePartitions(ImmutableSortedDictionary<uint,CombatMutation> maps,CombatSnapshot? active,QuestWorldPosition position,All31Registry registry,string character,ImmutableSortedDictionary<uint,CombatMutation>? previous=null,bool field=false,PrototypeRuntimePolicy? prototypePolicy=null,MapScopedRuntimePolicySet? mapPolicies=null,bool ordinary=false,bool trainingDamage=false)
 {
  if(maps is null||maps.Count>31||maps.Values.Select(x=>x.After.MapEpoch).Distinct().Count()!=maps.Count||maps.Values.Select(x=>x.After.InstanceId).Distinct(StringComparer.Ordinal).Count()!=maps.Count)throw Conflict("map_partition_shape");
  foreach(var pair in maps){var selectedPolicy=SelectMapPolicy(pair.Key,prototypePolicy,mapPolicies);var p=pair.Value;if(previous is not null&&previous.TryGetValue(pair.Key,out var old)&&ReferenceEquals(p,old))continue;if(p is null||p.After.MapId!=pair.Key||p.ObservedAtMilliseconds<Math.Max(0,p.After.LastAcceptedAttackAtMilliseconds)||p.ObservedAtMilliseconds>NewCombatPolicy.MaximumLogicalMilliseconds||p.AfterCheckpoint!=NewCombatPolicy.Hash(p.After)||p.MutationSha256!=NewCombatPolicy.Hash(p with{MutationSha256=""})||!Id(p.TransactionId)||p.Kind is not ("Genesis" or "Resume" or "Damage" or "Respawn"))throw Conflict("map_partition_receipt");ValidateCombatState(p.After,registry,character,position,field,selectedPolicy,trainingDamage);ValidateReceiptShape(p,field,selectedPolicy,ordinary,trainingDamage);}
  if(active is null?maps.Count!=0:!maps.TryGetValue((uint)position.MapId,out var saved)||active.MapEpoch!=position.MapEpoch||!ReferenceEquals(active,saved.After))throw Conflict("active_map_projection");
 }
}
