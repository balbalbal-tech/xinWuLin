using System.Collections.Immutable;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
namespace XinWuLin.All31ManualLevel.Persistence;
public sealed record TrustedCombatContext(string CharacterId,long ConnectionGeneration,QuestWorldPosition Position,bool Alive);
/// <summary>Server-only owned context. Construct via PrepareMapEntry; never deserialize.</summary>
public sealed class MapJournal:ICombatJournalRecovery,IDisposable
{
 internal readonly FreshCombatQuestStore Store;internal readonly AggregateLease Owner;internal readonly CombatQuestSnapshot Expected;internal readonly Func<TrustedCombatContext> Context;internal readonly IServerHitGeometry Geometry;internal readonly TrustedCombatContext Entry;internal bool Entered,Retired;
 internal MapJournal(FreshCombatQuestStore s,AggregateLease owner,CombatQuestSnapshot expected,Func<TrustedCombatContext> context,IServerHitGeometry geometry,TrustedCombatContext entry){Store=s;Owner=owner;Expected=expected;Context=context;Geometry=geometry;Entry=entry;}
 public JournalAcknowledgement Commit(CombatMutation proposal)=>Store.CommitMap(this,proposal);
 public CombatMutation ReadCurrent()=>Store.ReadMap(this);
 public void Dispose()=>Store.RetireMap(this);
}
public sealed partial class FreshCombatQuestStore
{
 private MapJournal? activeMapJournal;private long leaseConnectionGeneration;
 public MapJournal PrepareMapEntry(AggregateLease owner,CombatQuestSnapshot expected,Func<TrustedCombatContext> context,IServerHitGeometry geometry)
 {lock(gate){RequireLease(owner);CheckExpected(expected);ArgumentNullException.ThrowIfNull(context);ArgumentNullException.ThrowIfNull(geometry);var c=context();ValidateContext(c);if(leaseConnectionGeneration==0?c.ConnectionGeneration<=current.ConnectionGeneration:c.ConnectionGeneration!=leaseConnectionGeneration)throw Conflict("connection_generation_must_advance_on_rebind");if(c.Position.Revision<=current.Position.Revision||c.Position.MapEpoch<=current.Position.MapEpoch)throw Conflict("entry_requires_new_world_revision_epoch");return new(this,owner,expected,context,geometry,c);}}
 private void ValidateContext(TrustedCombatContext c){if(c is null||c.CharacterId!=current.CharacterId||c.ConnectionGeneration<1||!c.Alive)throw Conflict("context_owner_alive");ValidatePosition(c.Position);}
 internal void RetireMap(MapJournal j){lock(gate){j.Retired=true;if(ReferenceEquals(j,activeMapJournal))activeMapJournal=null;}}
 internal CombatMutation ReadMap(MapJournal j){lock(gate){RequireLease(j.Owner);if(j.Retired||j.Entered&&!ReferenceEquals(j,activeMapJournal))throw Conflict("retired_map_session");var c=j.Context();ValidateContext(c);if(c.ConnectionGeneration!=j.Entry.ConnectionGeneration||c.Position.MapId!=j.Entry.Position.MapId||c.Position.MapEpoch!=j.Entry.Position.MapEpoch)throw Conflict("map_context_changed");if(!j.Entered){CheckExpected(j.Expected);if(c!=j.Entry)throw Conflict("entry_context_changed");}else if(c.Position!=current.Position)throw Conflict("active_world_changed");return current.Maps.GetValueOrDefault((uint)c.Position.MapId)??throw Conflict("map_has_no_committed_genesis");}}
 internal JournalAcknowledgement CommitMap(MapJournal j,CombatMutation p)
 {lock(gate){try{return CommitMapChecked(j,p);}catch(QuestStoreConflictException){return new(JournalStatus.Rejected,"","");}catch{j.Retired=true;return new(JournalStatus.OutcomeUnknown,"","");}}}
 private JournalAcknowledgement CommitMapChecked(MapJournal j,CombatMutation p)
 {
  RequireLease(j.Owner);if(p is null||p.After is null)throw Conflict("null_mutation");if(j.Retired||j.Entered&&!ReferenceEquals(j,activeMapJournal))throw Conflict("retired_map_session");var context=j.Context();ValidateContext(context);if(context.ConnectionGeneration!=j.Entry.ConnectionGeneration||context.Position.MapId!=j.Entry.Position.MapId||context.Position.MapEpoch!=j.Entry.Position.MapEpoch)throw Conflict("map_session_fence");
  if(!j.Entered){CheckExpected(j.Expected);if(context!=j.Entry||p.Kind is not ("Genesis" or "Resume"))throw Conflict("entry_atomic_genesis_or_resume");}else if(context.Position!=current.Position||p.Kind is "Genesis" or "Resume")throw Conflict("active_map_fence");
  if(p is null||p.ObservedAtMilliseconds<0||p.ObservedAtMilliseconds>NewCombatPolicy.MaximumLogicalMilliseconds||!Id(p.TransactionId)||p.MutationSha256!=NewCombatPolicy.Hash(p with{MutationSha256=""})||p.AfterCheckpoint!=NewCombatPolicy.Hash(p.After)||current.KillQuest.CombatTransactions.Contains(p.TransactionId,StringComparer.Ordinal))throw Conflict("mutation_hash_or_replay");
  if(p.After.MapId!=context.Position.MapId||p.After.MapEpoch!=context.Position.MapEpoch||p.After.CharacterId!=current.CharacterId)throw Conflict("mutation_world_scope");
  var before=current.Maps.GetValueOrDefault(p.After.MapId);ValidateCombatState(p.After,registry,current.CharacterId,context.Position);ValidateDelta(before?.After,p,before?.ObservedAtMilliseconds??0);
  if(p.Kind=="Damage")
  {
   var target=p.After.Targets.Single(x=>x.Identity.EntityId==p.EntityId);var expected=current;bool admitted=j.Geometry.Admits(new(p.After.MapId,p.After.MapEpoch,context.Position.X,context.Position.Z,target.Identity.X,target.Identity.Z));
   if(!admitted||j.Context()!=context||current!=expected||j.Retired||!ReferenceEquals(j,activeMapJournal))throw Conflict("geometry_or_context_changed");
  }
  var progress=current.KillQuest with{CombatTransactions=current.KillQuest.CombatTransactions.Add(p.TransactionId),LastCombatMutation=p};
  if(p.DeathId is not null)
  {
   var t=p.After.Targets.Single(x=>x.Identity.EntityId==p.EntityId);if(progress.Deaths.Any(x=>x.DeathId==p.DeathId))throw Conflict("death_replay");bool eligible=p.After.MapId==1&&t.Identity.PrototypeId==1087&&progress.Phase==KillQuestPhase.Active&&progress.Count<3&&progress.AcceptedAtStoreRevision is long accepted&&accepted<=current.StoreRevision&&current.Quest.Phase==QuestPhase.Completed;
   var d=new ConsumedDeath(p.DeathId,p.After.MapId,p.After.InstanceId,t.Identity.EntityId,t.Identity.SpawnId,t.Generation,t.Identity.BinarySpawnRowSha256,t.Identity.CanonicalDecodedSpawnSha256,p.MutationSha256,p.After.Revision,current.StoreRevision+1,eligible,eligible?progress.AcceptedAtStoreRevision!.Value:-1);int count=progress.Count+(eligible?1:0);progress=progress with{Deaths=progress.Deaths.Add(d),Count=count,Phase=eligible&&count==3?KillQuestPhase.Ready:progress.Phase};
  }
  Commit(context.Position,current.Inventory,current.Quest,p.After,progress,maps:current.Maps.SetItem(p.After.MapId,p),connectionGeneration:context.ConnectionGeneration);leaseConnectionGeneration=context.ConnectionGeneration;
  if(activeMapJournal is not null&&!ReferenceEquals(activeMapJournal,j))activeMapJournal.Retired=true;activeMapJournal=j;j.Entered=true;
  return new(JournalStatus.Committed,p.MutationSha256,p.AfterCheckpoint);
 }
 private static void ValidateReceiptShape(CombatMutation p)
 {
  var a=p.After;
  if(p.Kind=="Genesis"){if(p.BeforeCheckpoint!=""||p.BeforeRevision!=0||a.Revision!=0||p.ObservedAtMilliseconds!=0)throw Conflict("saved_genesis_shape");}
  else if(!Hash(p.BeforeCheckpoint)||p.BeforeRevision!=a.Revision-1||p.BeforeRevision<0)throw Conflict("saved_before_shape");
  if(p.Kind=="Damage")
  {
   var t=a.Targets.SingleOrDefault(x=>x.Identity.EntityId==p.EntityId);if(t is null||p.Damage!=25||a.LastAcceptedAttackAtMilliseconds!=p.ObservedAtMilliseconds||t.Hp>=100)throw Conflict("saved_damage_shape");
   if(t.Hp==0){if(p.KillerCharacterId!=a.CharacterId||p.DeathId!=$"{a.InstanceId}:{t.Identity.EntityId}:{t.Generation}"||t.DiedAtMilliseconds!=p.ObservedAtMilliseconds)throw Conflict("saved_death_shape");}else if(p.KillerCharacterId is not null||p.DeathId is not null)throw Conflict("saved_nonlethal_shape");
  }
  else if(p.EntityId is not null||p.Damage!=0||p.KillerCharacterId is not null||p.DeathId is not null)throw Conflict("saved_non_damage_shape");
  if(p.Kind=="Respawn"&&!a.Targets.Any(t=>t.Generation>1&&t.Hp==100))throw Conflict("saved_respawn_shape");
 }
 private static void ValidatePartitions(ImmutableSortedDictionary<uint,CombatMutation> maps,CombatSnapshot? active,QuestWorldPosition position,All31Registry registry,string character,ImmutableSortedDictionary<uint,CombatMutation>? previous=null)
 {
  if(maps is null||maps.Count>31||maps.Values.Select(x=>x.After.MapEpoch).Distinct().Count()!=maps.Count||maps.Values.Select(x=>x.After.InstanceId).Distinct(StringComparer.Ordinal).Count()!=maps.Count)throw Conflict("map_partition_shape");
  foreach(var pair in maps){var p=pair.Value;if(previous is not null&&previous.TryGetValue(pair.Key,out var old)&&ReferenceEquals(p,old))continue;if(p is null||p.After.MapId!=pair.Key||p.ObservedAtMilliseconds<Math.Max(0,p.After.LastAcceptedAttackAtMilliseconds)||p.ObservedAtMilliseconds>NewCombatPolicy.MaximumLogicalMilliseconds||p.AfterCheckpoint!=NewCombatPolicy.Hash(p.After)||p.MutationSha256!=NewCombatPolicy.Hash(p with{MutationSha256=""})||!Id(p.TransactionId)||p.Kind is not ("Genesis" or "Resume" or "Damage" or "Respawn"))throw Conflict("map_partition_receipt");ValidateCombatState(p.After,registry,character,position);ValidateReceiptShape(p);}
  if(active is null?maps.Count!=0:!maps.TryGetValue((uint)position.MapId,out var saved)||active.MapEpoch!=position.MapEpoch||!ReferenceEquals(active,saved.After))throw Conflict("active_map_projection");
 }
}
