using System.Collections.Immutable;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
namespace XinWuLin.All31ManualLevel.Persistence;

public sealed partial class FreshCombatQuestStore
{
 public static string CombatPolicySha256=>NewCombatPolicy.Hash(new{NewCombatPolicy.Id,NewCombatPolicy.MaximumHp,NewCombatPolicy.Damage,NewCombatPolicy.CooldownMilliseconds,NewCombatPolicy.RespawnMilliseconds,NewCombatPolicy.MaximumMutations,NewCombatPolicy.MaximumLogicalMilliseconds,NewCombatPolicy.Range,Quest1202SourceSha256,Quest1202Experience=200,KillCount=3,SubmitCapabilityLifetimeMilliseconds,MaximumStoreBytes,MaximumCommitCount,Layout="immutable-map-payload-single-aggregate-manifest-v1",ClockPolicy="inactive-and-offline-paused-no-wallclock-credit",Registry=All31Registry.FileSha256});
 public const string Quest1202SourceSha256="3c348b913aeaed6515a4acb0a2e1e22351818414515c154c48ea239ad22575e6";
 public AggregateLease BindAuthenticatedOwner(string characterId)
 {lock(gate){Ready();if(marker.Profile==GsFreshBootstrapProfile)throw Conflict("gs_fresh_no_runtime_owner_capability");if(characterId!=current.CharacterId)throw Conflict("owner_identity");RetireOrdinaryTargetWatch();submitAuthorization=null;guideAuthorization=null;levelAuthorization=null;activeMapJournal=null;genericCapability=null;genericGuideCapability=null;genericSession=null;leaseConnectionGeneration=0;return activeLease=new();}}
 private void RequireLease(AggregateLease value){Ready();if(value is null||!ReferenceEquals(value,activeLease))throw Conflict("retired_or_foreign_owner");}
 public CombatQuestSnapshot UpdateWorld(AggregateLease owner,CombatQuestSnapshot expected,QuestWorldPosition position)
 {lock(gate){RequireLease(owner);if(position.MapId!=current.Position.MapId||position.MapEpoch!=current.Position.MapEpoch)throw Conflict("world_resume_requires_atomic_commit");return TrustedUpdateWorld(expected,position,current.Inventory);}}
 public CombatQuestSnapshot ActivateQuest1202(AggregateLease owner,CombatQuestSnapshot expected,TrustedQuest1202Activation activation)
 {
  lock(gate)
  {
   RequireLease(owner);CheckExpected(expected);
   if(activation is null||!Id(activation.OperationId)||activation.SourceQuestSha256!=Quest1202SourceSha256||activation.Npc!=policy.Verifier||activation.NpcGeneration<1||activation.MapEpoch!=current.Position.MapEpoch||current.Position.MapId!=1)throw Conflict("quest1202_source_contact_scope");
   if(current.Quest.Phase!=QuestPhase.Completed||current.KillQuest.Phase!=KillQuestPhase.NotAccepted)throw Conflict("quest1202_actual_prerequisite_or_phase");
   double dx=current.Position.X-activation.Npc.Position.X,dz=current.Position.Z-activation.Npc.Position.Z;
   if(dx*dx+dz*dz>2.25)throw Conflict("quest1202_contact");
   // NEW evaluated zero-sentinel/career rule inherited from frozen1201 seed. No client eligibility flags.
   if(current.DerivedLevel<1||current.Quest.Genesis.CareerEnum!=1||current.Inventory.Count>=4096)throw Conflict("quest1202_seed_eligibility");
   var progress=current.KillQuest with{Phase=KillQuestPhase.Active,Count=0,AcceptedAtStoreRevision=current.StoreRevision+1,AcceptanceId=activation.OperationId};
   return Commit(current.Position,current.Inventory,current.Quest,current.Combat,progress);
  }
 }
 private static void ValidateCombatState(CombatSnapshot? state,All31Registry registry,string characterId,QuestWorldPosition position,bool field=false,PrototypeRuntimePolicy? prototypePolicy=null,bool trainingDamage=false)
 {
  if(state is null)return;
  var map=prototypePolicy is not null?CombatMapRegistry.ForRuntimePrototypeFieldMap(registry,prototypePolicy):field?CombatMapRegistry.ForRuntimeFieldMap(registry,state.MapId):CombatMapRegistry.ForMap(registry,state.MapId);
  if(state.MapId!=map.MapId||state.PolicyId!=map.PolicyId||!Id(state.InstanceId)||state.RuntimeMapId!=map.RuntimeMapId||state.RegistrySha256!=All31Registry.FileSha256||state.MapSubsetSha256!=map.SubsetSha256||state.MapEpoch<1||state.MapEpoch>position.MapEpoch||state.CharacterId!=characterId||state.Revision is <0 or >4096||state.LastAcceptedAttackAtMilliseconds < -1||state.LastAcceptedAttackAtMilliseconds>NewCombatPolicy.MaximumLogicalMilliseconds||state.Targets.IsDefault||state.Targets.Length!=map.Monsters.Count)throw Conflict("combat_snapshot_scope");
  uint last=0;long hits=0,maxRespawns=0;
  foreach(var t in state.Targets)
  {
   if(t is null||t.Identity is null||!map.Monsters.TryGetValue(t.Identity.EntityId,out var source)||t.Identity!=source||t.Identity.EntityId<=last||t.Generation<1||t.Generation>state.Revision+1||t.Revision<1||t.Revision<t.Generation||t.Revision>state.Revision+1||(!t.Identity.Respawn&&t.Generation!=1)||t.Hp is <0 or >100||(t.Hp==0?t.DiedAtMilliseconds is null or <0||t.DiedAtMilliseconds>state.LastAcceptedAttackAtMilliseconds:t.DiedAtMilliseconds is not null))throw Conflict("combat_snapshot_source_life");
   long priorLives=t.Generation-1,currentHits=(100-t.Hp)/25;if(!trainingDamage&&(t.Hp%25!=0||t.Revision!=1+priorLives*5+currentHits))throw Conflict("combat_life_history");hits+=trainingDamage?t.Revision-t.Generation:priorLives*4+currentHits;maxRespawns=Math.Max(maxRespawns,priorLives);last=t.Identity.EntityId;
  }
  if(hits+maxRespawns>state.Revision||(hits==0)!=(state.LastAcceptedAttackAtMilliseconds==-1))throw Conflict("combat_global_history");
 }
 private void ValidateDelta(CombatSnapshot? before,CombatMutation p,long priorObserved)
 {
  var a=p.After;
  ValidateLiveDamageBinding(p);
  if(!(UsesOrdinaryTargetPoses?OrdinaryRuntimeCombatPolicy.HitShapeValid(p):(PolicyForMap(p.After.MapId)?.HitShapeValid(p)??FieldRuntimeCombatPolicy.HitShapeValid(p,IsRuntimeFieldProfile))))throw Conflict("runtime_hit_shape");
  if(before is null)
  {
   if(p.Kind!="Genesis"||p.BeforeCheckpoint!=""||p.BeforeRevision!=0||a.Revision!=0||a.LastAcceptedAttackAtMilliseconds!=-1||p.Damage!=0||p.EntityId is not null||p.KillerCharacterId is not null||p.DeathId is not null||p.ObservedAtMilliseconds!=0||a.Targets.Any(t=>t.Generation!=1||t.Revision!=1||t.Hp!=100||t.DiedAtMilliseconds is not null))throw Conflict("combat_fresh_genesis_only");return;
  }
  if(p.Kind=="Genesis"||p.BeforeCheckpoint!=NewCombatPolicy.Hash(before)||p.BeforeRevision!=before.Revision||a.Revision!=before.Revision+1||a.InstanceId!=before.InstanceId||(p.Kind=="Resume"?a.MapEpoch<=before.MapEpoch:a.MapEpoch!=before.MapEpoch)||a.CharacterId!=before.CharacterId||a.MapId!=before.MapId||a.RuntimeMapId!=before.RuntimeMapId||a.RegistrySha256!=before.RegistrySha256||a.MapSubsetSha256!=before.MapSubsetSha256||p.ObservedAtMilliseconds<Math.Max(0,before.LastAcceptedAttackAtMilliseconds)||p.ObservedAtMilliseconds<priorObserved)throw Conflict("combat_before_cas_instance_clock");
  var changed=Enumerable.Range(0,a.Targets.Length).Where(i=>before.Targets[i]!=a.Targets[i]).ToArray();
  if(p.Kind=="Resume")
  {
   if(changed.Length!=0||p.EntityId is not null||p.Damage!=0||p.DeathId is not null||p.KillerCharacterId is not null||a.LastAcceptedAttackAtMilliseconds!=before.LastAcceptedAttackAtMilliseconds||p.ObservedAtMilliseconds!=priorObserved)throw Conflict("combat_resume_preserves_life_clock");
  }
  else if(p.Kind=="Damage")
  {
   if(changed.Length!=1||p.EntityId!=a.Targets[changed[0]].Identity.EntityId)throw Conflict("combat_damage_target");
   var old=before.Targets[changed[0]];var next=a.Targets[changed[0]];
   int damage=Math.Min(old.Hp,IsTrainingDamageProfile?p.DamageBinding!.BaseDamage:NewCombatPolicy.Damage);int hp=old.Hp-damage;
   if(old.Hp<=0||p.Damage!=damage||next!=old with{Hp=hp,Revision=old.Revision+1,DiedAtMilliseconds=hp==0?p.ObservedAtMilliseconds:null}||a.LastAcceptedAttackAtMilliseconds!=p.ObservedAtMilliseconds||before.LastAcceptedAttackAtMilliseconds>=0&&p.ObservedAtMilliseconds-before.LastAcceptedAttackAtMilliseconds<750)throw Conflict("combat_damage_delta_or_cooldown");
   double tx=old.Identity.X,tz=old.Identity.Z;
   if(HasRuntimeTargetPoses||UsesOrdinaryTargetPoses){var h=p.RuntimeHit!;if(h.OwnerWorldRevision!=current.Position.Revision||h.OwnerX!=current.Position.X||h.OwnerZ!=current.Position.Z)throw Conflict("runtime_owner_not_durable_pose");tx=h.Target.X;tz=h.Target.Z;}
   double dx=current.Position.X-tx,dz=current.Position.Z-tz;if(dx*dx+dz*dz>2.25)throw Conflict("combat_stored_range");
   string? death=hp==0?$"{before.InstanceId}:{old.Identity.EntityId}:{old.Generation}":null;
   if(p.DeathId!=death||p.KillerCharacterId!=(hp==0?current.CharacterId:null))throw Conflict("combat_death_zero_crossing");
  }
  else if(p.Kind=="Respawn")
  {
   if(changed.Length==0||p.EntityId is not null||p.Damage!=0||p.DeathId is not null||p.KillerCharacterId is not null||a.LastAcceptedAttackAtMilliseconds!=before.LastAcceptedAttackAtMilliseconds)throw Conflict("combat_respawn_shape");
   for(int i=0;i<a.Targets.Length;i++)
   {
    var old=before.Targets[i];bool due=old.Hp==0&&old.Identity.Respawn&&old.DiedAtMilliseconds is long died&&p.ObservedAtMilliseconds-died>=30_000;
    var wanted=due?old with{Hp=100,Generation=old.Generation+1,Revision=old.Revision+1,DiedAtMilliseconds=null}:old;
    if(a.Targets[i]!=wanted)throw Conflict("combat_respawn_exact_due_set");
   }
  }
  else throw Conflict("combat_mutation_kind");
 }
 private static void ValidateKillQuest(KillQuestProgress q,CombatSnapshot? combat,QuestState predecessor,long storeRevision,PinnedPolicy policy,ImmutableSortedDictionary<uint,CombatMutation> maps)
 {
  if(q is null||!Enum.IsDefined(q.Phase)||q.Count is <0 or >3||q.Deaths.IsDefault||q.CombatTransactions.IsDefault||q.Deaths.Length>MaximumCommitCount||q.CombatTransactions.Length>MaximumCommitCount||q.CombatTransactions.Length>storeRevision||q.CombatTransactions.Any(x=>!Id(x))||q.CombatTransactions.Distinct(StringComparer.Ordinal).Count()!=q.CombatTransactions.Length)throw Conflict("kill_ledger_shape");
  if(q.Phase==KillQuestPhase.NotAccepted&&(q.Count!=0||q.AcceptanceId is not null||q.AcceptedAtStoreRevision is not null)||q.Phase!=KillQuestPhase.NotAccepted&&(!Id(q.AcceptanceId!)||q.AcceptedAtStoreRevision is null or <1||q.AcceptedAtStoreRevision>storeRevision||predecessor.Phase!=QuestPhase.Completed)||(q.Phase is KillQuestPhase.Ready or KillQuestPhase.Completed)!=(q.Count==3))throw Conflict("kill_phase_prerequisite");
  if(q.Phase==KillQuestPhase.Completed)
  {
   var reward=q.RewardReceipt;if(reward is null||!Id(reward.OperationId)||reward.SourceQuestSha256!=Quest1202SourceSha256||reward.AcceptanceId!=q.AcceptanceId||reward.CommittedAtStoreRevision<1||reward.CommittedAtStoreRevision>storeRevision||!Hash(reward.BeforeAggregateSha256)||reward.PredecessorCheckpointSha256!=predecessor.CheckpointSha256||reward.DeathLedgerSha256!=NewCombatPolicy.Hash(q.Deaths.Where(x=>x.Credited).ToImmutableArray())||reward.Verifier!=policy.Verifier||reward.NpcGeneration<1||reward.Position.MapId!=1||reward.Position.MapEpoch<1||!reward.Position.Point.IsFinite||reward.CompletedKillCount!=3||reward.ExperienceDelta!=200||reward.Sha256!=NewCombatPolicy.Hash(reward with{Sha256=""}))throw Conflict("quest1202_reward_receipt");
   double dx=reward.Position.X-reward.Verifier.Position.X,dz=reward.Position.Z-reward.Verifier.Position.Z;if(dx*dx+dz*dz>2.25)throw Conflict("quest1202_reward_contact");
  }
  else if(q.RewardReceipt is not null)throw Conflict("quest1202_reward_before_completed");
  if(combat is null?(q.LastCombatMutation is not null):(q.LastCombatMutation is null||q.LastCombatMutation.Kind is not ("Genesis" or "Damage" or "Respawn" or "Resume")||q.LastCombatMutation.ObservedAtMilliseconds>NewCombatPolicy.MaximumLogicalMilliseconds||!ReferenceEquals(q.LastCombatMutation.After,combat)||!ReferenceEquals(q.LastCombatMutation,maps[combat.MapId])||!q.CombatTransactions.Contains(q.LastCombatMutation.TransactionId)||q.LastCombatMutation.ObservedAtMilliseconds<Math.Max(0,combat.LastAcceptedAttackAtMilliseconds)))throw Conflict("combat_recovery_receipt_identity");
  if(maps.Values.Sum(p=>p.After.Revision+1)!=q.CombatTransactions.Length||maps.Values.Any(p=>!q.CombatTransactions.Contains(p.TransactionId))||maps.Values.Sum(p=>p.After.Targets.Sum(t=>t.Generation-1+(t.Hp==0?1:0)))!=q.Deaths.Length)throw Conflict("partition_transaction_and_death_ledger_completeness");
  if(q.Deaths.Select(x=>x.DeathId).Distinct(StringComparer.Ordinal).Count()!=q.Deaths.Length||q.Deaths.Count(x=>x.Credited)!=q.Count||combat is null&&(q.Deaths.Length!=0||q.CombatTransactions.Length!=0))throw Conflict("kill_ledger_counts");
  foreach(var d in q.Deaths)
  {
   var partition=maps.GetValueOrDefault(d.MapId)?.After;
   if(partition is null||d.CombatInstanceId!=partition.InstanceId||d.DeathId!=$"{d.CombatInstanceId}:{d.EntityId}:{d.Generation}"||d.Generation<1||d.CombatRevision<1||d.CombatRevision>partition.Revision||d.RecordedAtStoreRevision<1||d.RecordedAtStoreRevision>storeRevision||!Hash(d.MutationSha256)||d.Credited&&(d.MapId!=1||d.AcceptedAtStoreRevision!=q.AcceptedAtStoreRevision||d.AcceptedAtStoreRevision>=d.RecordedAtStoreRevision||q.Phase==KillQuestPhase.NotAccepted)||!d.Credited&&d.AcceptedAtStoreRevision!=-1)throw Conflict("kill_receipt_scope");
   var target=partition.Targets.SingleOrDefault(x=>x.Identity.EntityId==d.EntityId);if(target is null||target.Identity.SpawnId!=d.SpawnId||target.Identity.BinarySpawnRowSha256!=d.BinarySpawnRowSha256||target.Identity.CanonicalDecodedSpawnSha256!=d.CanonicalDecodedSpawnSha256||target.Generation<d.Generation||d.Credited&&target.Identity.PrototypeId!=1087)throw Conflict("kill_receipt_source");
  }
 }
 private static QuestStoreConflictException Conflict(string reason)=>new(reason);
}
