using System.Collections.Immutable;
using G=XinWuLin.GenericNewQuest;
using XinWuLin.NewQuest1201;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
namespace XinWuLin.All31ManualLevel.Persistence;
public sealed partial class FreshCombatQuestStore
{
 private sealed class RootDeathHistory(ImmutableArray<G.ConfirmedDeath> entries):G.IRootDeathHistory
 {
  internal readonly ImmutableArray<G.ConfirmedDeath> Entries=entries;
  public void RequireCommitted(G.ConfirmedDeath death){if(death is null||!Entries.Contains(death))throw Conflict("generic_death_not_in_durable_root");}
 }
 private static RootDeathHistory ReadRootDeathHistory(string directory,ImmutableArray<ConsumedDeath> receipts,long revision,string character,All31Registry registry,IEnumerable<G.ConfirmedDeath>? required=null)
 {
  var list=ImmutableArray.CreateBuilder<G.ConfirmedDeath>();
  foreach(var receipt in receipts.Where(r=>required is null||required.Any(d=>d.DeathId==r.DeathId)).OrderBy(d=>d.RecordedAtStoreRevision)){
   if(receipt.RecordedAtStoreRevision<=0||receipt.RecordedAtStoreRevision>revision)throw Conflict("generic_death_sequence");
   Aggregate ReadAt(long at){var r=Parse<CommitRecord>(ReadFile(directory,CommitName(at),4096));var raw=ReadFile(directory,r.AggregateFile,MaximumAggregateBytes);if(r.Sequence!=at||Codec.Hash(raw)!=r.AggregateSha256)throw Conflict("generic_death_history_commit");var a=Parse<Aggregate>(raw);if(a.StoreRevision!=at||a.CharacterId!=character)throw Conflict("generic_death_history_owner");return a;}
   CombatMutation Map(Aggregate a){if(!a.MapHashes.TryGetValue(receipt.MapId,out string? sha)||!Hash(sha))throw Conflict("generic_death_history_map");var raw=ReadFile(directory,"map-"+sha+".json",MaximumAggregateBytes);if(Codec.Hash(raw)!=sha)throw Conflict("generic_death_history_map_hash");var m=Parse<CombatMutation>(raw);if(m.MutationSha256!=NewCombatPolicy.Hash(m with{MutationSha256=""})||m.AfterCheckpoint!=NewCombatPolicy.Hash(m.After))throw Conflict("generic_death_history_mutation_hash");return m;}
   var saved=ReadAt(receipt.RecordedAtStoreRevision);var previous=ReadAt(receipt.RecordedAtStoreRevision-1);var m=Map(saved);var before=Map(previous);var target=m.After.Targets.SingleOrDefault(t=>t.Identity.EntityId==receipt.EntityId);
   if(!saved.KillQuest.Deaths.Contains(receipt)||previous.KillQuest.Deaths.Any(d=>d.DeathId==receipt.DeathId)||m.Kind!="Damage"||m.DeathId!=receipt.DeathId||m.KillerCharacterId!=character||m.After.CharacterId!=character||m.MutationSha256!=receipt.MutationSha256||m.After.InstanceId!=receipt.CombatInstanceId||m.After.Revision!=receipt.CombatRevision||m.After.MapId!=receipt.MapId||m.After.MapEpoch!=saved.Position.MapEpoch||saved.Position.MapId!=receipt.MapId||target is null||target.Hp!=0||target.Generation!=receipt.Generation||target.Identity.SpawnId!=receipt.SpawnId||target.Identity.BinarySpawnRowSha256!=receipt.BinarySpawnRowSha256||target.Identity.CanonicalDecodedSpawnSha256!=receipt.CanonicalDecodedSpawnSha256||!CombatMapRegistry.ForMap(registry,receipt.MapId).Monsters.TryGetValue(receipt.EntityId,out var source)||source!=target.Identity)throw Conflict("generic_death_history_source");
   var old=before.After;var after=m.After;
   if(m.BeforeCheckpoint!=NewCombatPolicy.Hash(old)||m.BeforeRevision!=old.Revision||after.Revision!=old.Revision+1||after.InstanceId!=old.InstanceId||after.MapEpoch!=old.MapEpoch||after.CharacterId!=old.CharacterId||after.MapId!=old.MapId||after.RuntimeMapId!=old.RuntimeMapId||after.RegistrySha256!=old.RegistrySha256||after.MapSubsetSha256!=old.MapSubsetSha256||after.PolicyId!=old.PolicyId||after.Targets.Length!=old.Targets.Length||m.ObservedAtMilliseconds<before.ObservedAtMilliseconds||m.ObservedAtMilliseconds<Math.Max(0,old.LastAcceptedAttackAtMilliseconds))throw Conflict("generic_death_history_before_cas");
   var changed=Enumerable.Range(0,after.Targets.Length).Where(i=>after.Targets[i]!=old.Targets[i]).ToArray();if(changed.Length!=1||after.Targets[changed[0]].Identity.EntityId!=receipt.EntityId)throw Conflict("generic_death_history_target_delta");
   var was=old.Targets[changed[0]];int baseDamage=HasTrainingDamageProfile(saved.Profile)?ValidateHistoricalDamageBinding(previous,m):NewCombatPolicy.Damage;int damage=Math.Min(was.Hp,baseDamage);
   if(was.Hp<=0||was.Hp>baseDamage||m.Damage!=damage||target!=was with{Hp=0,Revision=was.Revision+1,DiedAtMilliseconds=m.ObservedAtMilliseconds}||after.LastAcceptedAttackAtMilliseconds!=m.ObservedAtMilliseconds||old.LastAcceptedAttackAtMilliseconds>=0&&m.ObservedAtMilliseconds-old.LastAcceptedAttackAtMilliseconds<750||previous.Position!=saved.Position)throw Conflict("generic_death_history_zero_crossing");
   if(IsOrdinaryLifeProfile(saved.Profile))
   {
    // Ordinary kills are validated against the exact historical owner/target pose root,
    // never the target source position or a current-epoch visual observation.
    if(previous.Profile!=saved.Profile||previous.SchemaVersion!=SchemaFor(saved.Profile,true)||saved.SchemaVersion!=SchemaFor(saved.Profile,true))throw Conflict("generic_ordinary_death_history_profile");
    ValidateOrdinaryPoseShape(previous.OrdinaryPoses??throw Conflict("generic_ordinary_death_history_pose"),previous.Profile,old);
    ValidateOrdinaryHitHistory(directory,previous,saved);
    ValidateReceiptShape(m,false,ordinary:true,trainingDamage:HasTrainingDamageProfile(saved.Profile));
   }
   else
   {
    if(m.RuntimeHit is not null)throw Conflict("generic_death_history_before_cas");
    double dx=previous.Position.X-was.Identity.X,dz=previous.Position.Z-was.Identity.Z;if(dx*dx+dz*dz>2.25)throw Conflict("generic_death_history_range");ValidateReceiptShape(m,false);
   }
   list.Add(new(receipt.DeathId,character,receipt.MapId,m.After.MapEpoch,receipt.RecordedAtStoreRevision,new(target.Identity.EntityId,target.Identity.SpawnId,target.Identity.PrototypeId,receipt.MapId,target.Identity.CanonicalDecodedSpawnSha256)));
  }
  if(list.Select(d=>d.DeathId).Distinct(StringComparer.Ordinal).Count()!=list.Count||list.Select(d=>d.ServerSequence).Distinct().Count()!=list.Count)throw Conflict("generic_death_duplicate_history");return new(list.ToImmutable());
 }
 public CombatQuestSnapshot ReconcileGenericCommittedDeaths(AggregateLease owner,CombatQuestSnapshot expected)
 {
  lock(gate){RequireLease(owner);CheckExpected(expected);var session=RequireGeneric(owner);genericCapability=null;levelOperationBusy=true;try{ReconcileGenericDeaths(session);return current;}finally{levelOperationBusy=false;}}
 }
 private void ReconcileGenericDeaths(GenericSession session)
 {
  if(genericDeployment is null||!genericDeployment.QuestIds.Any(id=>genericDeployment.Get(id).Primitive=="Kill"))return;
  foreach(var death in ReadRootDeathHistory(root,current.KillQuest.Deaths,current.StoreRevision,current.CharacterId,registry).Entries){
   var state=session.Core!.ReadAcknowledged();if(state.Deaths.Any(d=>d.DeathId==death.DeathId))continue;
   var quest=state.Quests.FirstOrDefault(q=>q.Phase==G.QuestPhase.Active&&genericDeployment.Get(q.QuestId).Primitive=="Kill"&&death.ServerSequence>q.AcceptedDeathFloor&&genericDeployment.Get(q.QuestId).KillTargets.Contains(death.Identity));if(quest is null)continue;
   session.Expected=current;var result=session.Core.CreditCommittedRootDeath(quest.QuestId,death);if(result.Status!="Applied"){if(result.Status=="OutcomeUnknown"){IsFaulted=true;session.OutcomeUnknown=true;}throw Conflict("generic_death_reconcile_not_acknowledged");}
  }
 }
}
