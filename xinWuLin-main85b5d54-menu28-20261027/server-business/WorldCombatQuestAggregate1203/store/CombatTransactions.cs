using System.Collections.Immutable;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.NewWorldCombat;
namespace XinWuLin.NewWorldGuide1203.Aggregate;

public sealed partial class FreshCombatQuestStore
{
 public static string CombatPolicySha256=>NewCombatPolicy.Hash(new{NewCombatPolicy.Id,NewCombatPolicy.MaximumHp,NewCombatPolicy.Damage,NewCombatPolicy.CooldownMilliseconds,NewCombatPolicy.RespawnMilliseconds,NewCombatPolicy.MaximumMutations,NewCombatPolicy.MaximumLogicalMilliseconds,NewCombatPolicy.Range,Quest1202SourceSha256,Quest1202Experience=200,KillCount=3,SubmitCapabilityLifetimeMilliseconds});
 public const string Quest1202SourceSha256="3c348b913aeaed6515a4acb0a2e1e22351818414515c154c48ea239ad22575e6";
 public AggregateLease BindAuthenticatedOwner(string characterId)
 {lock(gate){Ready();if(characterId!=current.CharacterId)throw Conflict("owner_identity");submitAuthorization=null;guideAuthorization=null;return activeLease=new();}}
 private void RequireLease(AggregateLease value){Ready();if(value is null||!ReferenceEquals(value,activeLease))throw Conflict("retired_or_foreign_owner");}
 public CombatQuestSnapshot UpdateWorld(AggregateLease owner,CombatQuestSnapshot expected,QuestWorldPosition position)
 {lock(gate){RequireLease(owner);if(current.Combat is not null&&position.MapId==1&&position.MapEpoch!=current.Combat.MapEpoch)throw Conflict("world_resume_requires_atomic_commit");return TrustedUpdateWorld(expected,position,current.Inventory);}}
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
   if(current.Quest.Genesis.Level<1||current.Quest.Genesis.CareerEnum!=1||current.Inventory.Count>=4096)throw Conflict("quest1202_seed_eligibility");
   var progress=current.KillQuest with{Phase=KillQuestPhase.Active,Count=0,AcceptedAtStoreRevision=current.StoreRevision+1,AcceptanceId=activation.OperationId};
   return Commit(current.Position,current.Inventory,current.Quest,current.Combat,progress);
  }
 }
 public CombatCommitResult CommitCombat(AggregateLease owner,CombatQuestSnapshot expected,CombatMutation proposal)
 {lock(gate){if(proposal?.Kind=="Resume")throw Conflict("resume_requires_trusted_world_candidate");return CommitCombatCore(owner,expected,proposal!,null);}}
 public CombatCommitResult CommitResume(AggregateLease owner,CombatQuestSnapshot expected,QuestWorldPosition resumedWorld,CombatMutation proposal)
 {
  lock(gate)
  {
   RequireLease(owner);CheckExpected(expected);ValidatePosition(resumedWorld);
   if(proposal?.Kind!="Resume"||current.Combat is null||resumedWorld.MapId!=1||resumedWorld.MapEpoch<current.Position.MapEpoch||resumedWorld.MapEpoch<current.Combat.MapEpoch||resumedWorld.Revision<=current.Position.Revision)throw Conflict("resume_trusted_world_scope");
   return CommitCombatCore(owner,expected,proposal,resumedWorld);
  }
 }
 private CombatCommitResult CommitCombatCore(AggregateLease owner,CombatQuestSnapshot expected,CombatMutation proposal,QuestWorldPosition? resumedWorld)
 {
  lock(gate)
  {
   RequireLease(owner);CheckExpected(expected);
   if(proposal is null||proposal.ObservedAtMilliseconds<0||proposal.ObservedAtMilliseconds>NewCombatPolicy.MaximumLogicalMilliseconds||!Id(proposal.TransactionId)||proposal.MutationSha256!=NewCombatPolicy.Hash(proposal with{MutationSha256=""})||proposal.AfterCheckpoint!=NewCombatPolicy.Hash(proposal.After))throw Conflict("combat_mutation_hash");
   if(current.KillQuest.CombatTransactions.Contains(proposal.TransactionId,StringComparer.Ordinal))throw Conflict("combat_transaction_replay");
   var committedWorld=resumedWorld??current.Position;
   if(committedWorld.MapId!=1||committedWorld.MapEpoch!=proposal.After.MapEpoch||current.CharacterId!=proposal.After.CharacterId)throw Conflict("combat_current_world_owner_fence");
   ValidateCombatState(proposal.After,registry,current.CharacterId,committedWorld);
   var before=current.Combat;ValidateDelta(before,proposal);
   var progress=current.KillQuest with{CombatTransactions=current.KillQuest.CombatTransactions.Add(proposal.TransactionId),LastCombatMutation=proposal};
   if(proposal.DeathId is not null)
   {
    var target=proposal.After.Targets.Single(x=>x.Identity.EntityId==proposal.EntityId);
    if(progress.Deaths.Any(x=>x.DeathId==proposal.DeathId))throw Conflict("combat_death_replay");
    bool eligible=progress.Phase==KillQuestPhase.Active&&progress.Count<3&&progress.AcceptedAtStoreRevision is long accepted&&accepted<=current.StoreRevision&&current.Quest.Phase==QuestPhase.Completed;
    var death=new ConsumedDeath(proposal.DeathId,proposal.After.InstanceId,target.Identity.EntityId,target.Identity.SpawnId,target.Generation,target.Identity.BinarySpawnRowSha256,target.Identity.CanonicalDecodedSpawnSha256,proposal.MutationSha256,proposal.After.Revision,current.StoreRevision+1,eligible,eligible?progress.AcceptedAtStoreRevision!.Value:-1);
    int count=progress.Count+(eligible?1:0);progress=progress with{Deaths=progress.Deaths.Add(death),Count=count,Phase=eligible&&count==3?KillQuestPhase.Ready:progress.Phase};
   }
   // Decode creates independent immutable graphs before publication. No external callback is made during I/O.
   var next=Commit(committedWorld,current.Inventory,current.Quest,proposal.After,progress);
   return new(next,new(JournalStatus.Committed,proposal.MutationSha256,proposal.AfterCheckpoint));
  }
 }
 private static void ValidateCombatState(CombatSnapshot? state,VerifiedMonsterRegistry registry,string characterId,QuestWorldPosition position)
 {
  if(state is null)return;
  if(state.PolicyId!=NewCombatPolicy.Id||!Id(state.InstanceId)||state.MapId!=1||state.RuntimeMapId!=NewCombatPolicy.RuntimeMapId||state.MapEpoch<1||state.MapEpoch>position.MapEpoch||state.CharacterId!=characterId||state.Revision is <0 or >4096||state.LastAcceptedAttackAtMilliseconds < -1||state.LastAcceptedAttackAtMilliseconds>NewCombatPolicy.MaximumLogicalMilliseconds||state.Targets.IsDefault||state.Targets.Length!=210)throw Conflict("combat_snapshot_scope");
  uint last=0;
  foreach(var t in state.Targets)
  {
   if(t is null||t.Identity is null||!registry.Monsters.TryGetValue(t.Identity.EntityId,out var source)||t.Identity!=source||t.Identity.EntityId<=last||t.Generation<1||t.Generation>state.Revision+1||t.Revision<1||t.Revision>state.Revision+1||t.Hp is <0 or >100||(t.Hp==0?t.DiedAtMilliseconds is null or <0||t.DiedAtMilliseconds>state.LastAcceptedAttackAtMilliseconds:t.DiedAtMilliseconds is not null))throw Conflict("combat_snapshot_source_life");
   last=t.Identity.EntityId;
  }
 }
 private void ValidateDelta(CombatSnapshot? before,CombatMutation p)
 {
  var a=p.After;
  if(before is null)
  {
   if(p.Kind!="Genesis"||p.BeforeCheckpoint!=""||p.BeforeRevision!=0||a.Revision!=0||a.LastAcceptedAttackAtMilliseconds!=-1||p.Damage!=0||p.EntityId is not null||p.KillerCharacterId is not null||p.DeathId is not null||p.ObservedAtMilliseconds!=0||a.Targets.Any(t=>t.Generation!=1||t.Revision!=1||t.Hp!=100||t.DiedAtMilliseconds is not null))throw Conflict("combat_fresh_genesis_only");return;
  }
  if(p.Kind=="Genesis"||p.BeforeCheckpoint!=NewCombatPolicy.Hash(before)||p.BeforeRevision!=before.Revision||a.Revision!=before.Revision+1||a.InstanceId!=before.InstanceId||(p.Kind=="Resume"?a.MapEpoch<before.MapEpoch:a.MapEpoch!=before.MapEpoch)||a.CharacterId!=before.CharacterId||p.ObservedAtMilliseconds<Math.Max(0,before.LastAcceptedAttackAtMilliseconds)||p.ObservedAtMilliseconds<(current.LastCombatMutation?.ObservedAtMilliseconds??0))throw Conflict("combat_before_cas_instance_clock");
  var changed=Enumerable.Range(0,210).Where(i=>before.Targets[i]!=a.Targets[i]).ToArray();
  if(p.Kind=="Resume")
  {
   if(changed.Length!=0||p.EntityId is not null||p.Damage!=0||p.DeathId is not null||p.KillerCharacterId is not null||a.LastAcceptedAttackAtMilliseconds!=before.LastAcceptedAttackAtMilliseconds||p.ObservedAtMilliseconds!=current.LastCombatMutation?.ObservedAtMilliseconds)throw Conflict("combat_resume_preserves_life_clock");
  }
  else if(p.Kind=="Damage")
  {
   if(changed.Length!=1||p.EntityId!=a.Targets[changed[0]].Identity.EntityId)throw Conflict("combat_damage_target");
   var old=before.Targets[changed[0]];var next=a.Targets[changed[0]];
   int damage=Math.Min(old.Hp,NewCombatPolicy.Damage);int hp=old.Hp-damage;
   if(old.Hp<=0||p.Damage!=damage||next!=old with{Hp=hp,Revision=old.Revision+1,DiedAtMilliseconds=hp==0?p.ObservedAtMilliseconds:null}||a.LastAcceptedAttackAtMilliseconds!=p.ObservedAtMilliseconds||before.LastAcceptedAttackAtMilliseconds>=0&&p.ObservedAtMilliseconds-before.LastAcceptedAttackAtMilliseconds<750)throw Conflict("combat_damage_delta_or_cooldown");
   double dx=current.Position.X-old.Identity.X,dz=current.Position.Z-old.Identity.Z;if(dx*dx+dz*dz>2.25)throw Conflict("combat_stored_range");
   string? death=hp==0?$"{before.InstanceId}:{old.Identity.EntityId}:{old.Generation}":null;
   if(p.DeathId!=death||p.KillerCharacterId!=(hp==0?current.CharacterId:null))throw Conflict("combat_death_zero_crossing");
  }
  else if(p.Kind=="Respawn")
  {
   if(changed.Length==0||p.EntityId is not null||p.Damage!=0||p.DeathId is not null||p.KillerCharacterId is not null||a.LastAcceptedAttackAtMilliseconds!=before.LastAcceptedAttackAtMilliseconds)throw Conflict("combat_respawn_shape");
   for(int i=0;i<210;i++)
   {
    var old=before.Targets[i];bool due=old.Hp==0&&old.Identity.Respawn&&old.DiedAtMilliseconds is long died&&p.ObservedAtMilliseconds-died>=30_000;
    var wanted=due?old with{Hp=100,Generation=old.Generation+1,Revision=old.Revision+1,DiedAtMilliseconds=null}:old;
    if(a.Targets[i]!=wanted)throw Conflict("combat_respawn_exact_due_set");
   }
  }
  else throw Conflict("combat_mutation_kind");
 }
 private static void ValidateKillQuest(KillQuestProgress q,CombatSnapshot? combat,QuestState predecessor,long storeRevision,PinnedPolicy policy)
 {
  if(q is null||!Enum.IsDefined(q.Phase)||q.Count is <0 or >3||q.Deaths.IsDefault||q.CombatTransactions.IsDefault||q.Deaths.Length>4096||q.CombatTransactions.Length>4096||q.CombatTransactions.Length>storeRevision||q.CombatTransactions.Any(x=>!Id(x))||q.CombatTransactions.Distinct(StringComparer.Ordinal).Count()!=q.CombatTransactions.Length)throw Conflict("kill_ledger_shape");
  if(q.Phase==KillQuestPhase.NotAccepted&&(q.Count!=0||q.AcceptanceId is not null||q.AcceptedAtStoreRevision is not null)||q.Phase!=KillQuestPhase.NotAccepted&&(!Id(q.AcceptanceId!)||q.AcceptedAtStoreRevision is null or <1||q.AcceptedAtStoreRevision>storeRevision||predecessor.Phase!=QuestPhase.Completed)||(q.Phase is KillQuestPhase.Ready or KillQuestPhase.Completed)!=(q.Count==3))throw Conflict("kill_phase_prerequisite");
  if(q.Phase==KillQuestPhase.Completed)
  {
   var reward=q.RewardReceipt;if(reward is null||!Id(reward.OperationId)||reward.SourceQuestSha256!=Quest1202SourceSha256||reward.AcceptanceId!=q.AcceptanceId||reward.CommittedAtStoreRevision<1||reward.CommittedAtStoreRevision>storeRevision||!Hash(reward.BeforeAggregateSha256)||reward.PredecessorCheckpointSha256!=predecessor.CheckpointSha256||reward.DeathLedgerSha256!=NewCombatPolicy.Hash(q.Deaths.Where(x=>x.Credited).ToImmutableArray())||reward.Verifier!=policy.Verifier||reward.NpcGeneration<1||reward.Position.MapId!=1||reward.Position.MapEpoch<1||!reward.Position.Point.IsFinite||reward.CompletedKillCount!=3||reward.ExperienceDelta!=200||reward.Sha256!=NewCombatPolicy.Hash(reward with{Sha256=""}))throw Conflict("quest1202_reward_receipt");
   double dx=reward.Position.X-reward.Verifier.Position.X,dz=reward.Position.Z-reward.Verifier.Position.Z;if(dx*dx+dz*dz>2.25)throw Conflict("quest1202_reward_contact");
  }
  else if(q.RewardReceipt is not null)throw Conflict("quest1202_reward_before_completed");
  if(combat is null?(q.LastCombatMutation is not null):(q.LastCombatMutation is null||q.LastCombatMutation.Kind is not ("Genesis" or "Damage" or "Respawn" or "Resume")||q.LastCombatMutation.ObservedAtMilliseconds>NewCombatPolicy.MaximumLogicalMilliseconds||q.LastCombatMutation.AfterCheckpoint!=NewCombatPolicy.Hash(combat)||NewCombatPolicy.Hash(q.LastCombatMutation.After)!=NewCombatPolicy.Hash(combat)||q.LastCombatMutation.MutationSha256!=NewCombatPolicy.Hash(q.LastCombatMutation with{MutationSha256=""})||!q.CombatTransactions.Contains(q.LastCombatMutation.TransactionId)||q.LastCombatMutation.ObservedAtMilliseconds<Math.Max(0,combat.LastAcceptedAttackAtMilliseconds)))throw Conflict("combat_recovery_receipt_identity");
  if(q.Deaths.Select(x=>x.DeathId).Distinct(StringComparer.Ordinal).Count()!=q.Deaths.Length||q.Deaths.Count(x=>x.Credited)!=q.Count||combat is null&&(q.Deaths.Length!=0||q.CombatTransactions.Length!=0))throw Conflict("kill_ledger_counts");
  foreach(var d in q.Deaths)
  {
   if(combat is null||d.CombatInstanceId!=combat.InstanceId||d.DeathId!=$"{d.CombatInstanceId}:{d.EntityId}:{d.Generation}"||d.Generation<1||d.CombatRevision<1||d.CombatRevision>combat.Revision||d.RecordedAtStoreRevision<1||d.RecordedAtStoreRevision>storeRevision||!Hash(d.MutationSha256)||d.Credited&&(d.AcceptedAtStoreRevision!=q.AcceptedAtStoreRevision||d.AcceptedAtStoreRevision>=d.RecordedAtStoreRevision||q.Phase==KillQuestPhase.NotAccepted)||!d.Credited&&d.AcceptedAtStoreRevision!=-1)throw Conflict("kill_receipt_scope");
   var target=combat.Targets.SingleOrDefault(x=>x.Identity.EntityId==d.EntityId);if(target is null||target.Identity.SpawnId!=d.SpawnId||target.Identity.BinarySpawnRowSha256!=d.BinarySpawnRowSha256||target.Identity.CanonicalDecodedSpawnSha256!=d.CanonicalDecodedSpawnSha256||target.Generation<d.Generation)throw Conflict("kill_receipt_source");
  }
 }
 private static QuestStoreConflictException Conflict(string reason)=>new(reason);
}
