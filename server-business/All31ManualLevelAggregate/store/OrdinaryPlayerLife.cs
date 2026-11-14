using System.Text.Json.Nodes;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31SourceMonsters;
namespace XinWuLin.All31ManualLevel.Persistence;

/// <summary>NEW temporary ordinary-player policy, not a recovered original HP formula.</summary>
public sealed record OrdinaryPlayerLife(long LifeSequence,long HealthRevision,int Hp,int MaxHp,string? DeathNonce)
{
 public static OrdinaryPlayerLife Fresh=>new(1,1,100,100,null);
}
public sealed partial class FreshCombatQuestStore
{
 public const string OrdinaryPlayerLifeProfile="NEW-all31-ordinary-player-life-pose-fresh-v2";
 private static int SchemaFor(string profile,bool generic)=>profile==KillExperienceProfile?KillExperienceSchema:profile==OrdinaryGroundProfile?OrdinaryGroundSchema:profile==Default1267Profile?Default1267Schema:profile==CombinedGuideRebindProfile?18:profile==GsFreshBootstrapProfile?17:profile==CombinedGuideEquipmentProfile?16:profile==MultiPartEquipmentProfile?15:profile==TrainingDamageProfile?14:profile==TrainingEquipmentProfile?13:profile==OrdinaryPlayerLifeProfile?(generic?12:11):generic?8:5;
 public static FreshCombatQuestStore CreateOrdinaryPlayerLife(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,TimeProvider? clock=null)=>CreateInternal(directory,policy,position,registry,clock,false,ordinaryLife:true);
 public static FreshCombatQuestStore OpenOrdinaryPlayerLife(string directory,PinnedPolicy policy,All31Registry registry,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)=>OpenInternal(directory,policy,registry,faults,clock,false,ordinaryLife:true);
 private OrdinaryPlayerLife RequirePlayerLife(AggregateLease owner,CombatQuestSnapshot expected,long life,long health)
 {
  RequireLease(owner);CheckExpected(expected);var value=current.PlayerLife??throw Conflict("ordinary_player_life_profile_required");
  if(value.LifeSequence!=life||value.HealthRevision!=health)throw Conflict("ordinary_player_life_cas");return value;
 }
 /// <summary>Server authority only. Never expose damage amount as a client command.</summary>
 public CombatQuestSnapshot DamageOrdinaryPlayer(AggregateLease owner,CombatQuestSnapshot expected,long expectedLife,long expectedHealth,int damage)
 {
  lock(gate)
  {
   var before=RequirePlayerLife(owner,expected,expectedLife,expectedHealth);
   if(before.Hp<=0||damage<=0||damage>before.MaxHp)throw Conflict("ordinary_player_damage_shape");
   int hp=Math.Max(0,before.Hp-damage);
   var after=before with{Hp=hp,HealthRevision=checked(before.HealthRevision+1),DeathNonce=hp==0?DeathNonceFor(current):null};
   return Commit(current.Position,current.Inventory,current.Quest,current.Combat,current.KillQuest,playerLife:after);
  }
 }
 /// <summary>After an actual dead map-entry commit. No position setter, healing-on-join, or sidecar.</summary>
 public CombatQuestSnapshot ReviveOrdinaryPlayer(AggregateLease owner,CombatQuestSnapshot expected,long expectedLife,long expectedHealth,string deathNonce,QuestWorldPosition trustedEntry)
 {
  lock(gate)
  {
   var before=RequirePlayerLife(owner,expected,expectedLife,expectedHealth);
   if(before.Hp!=0||before.DeathNonce!=deathNonce||trustedEntry!=current.Position||activeMapJournal is null||!activeMapJournal.Entered||activeMapJournal.Retired||!ReferenceEquals(activeMapJournal.Owner,owner))throw Conflict("ordinary_player_revive_scope");
   RequireDeadEntryAfterDeath(root,marker,current);
   var after=new OrdinaryPlayerLife(checked(before.LifeSequence+1),checked(before.HealthRevision+1),before.MaxHp,before.MaxHp,null);
   return Commit(current.Position,current.Inventory,current.Quest,current.Combat,current.KillQuest,playerLife:after);
  }
 }
 private static string DeathNonceFor(CombatQuestSnapshot before)=>Codec.Hash(Bytes(new{before.CharacterId,before.StoreRevision,before.AggregateSha256,Life=before.PlayerLife!.LifeSequence,Health=before.PlayerLife.HealthRevision}));
 private static string DeathNonceFor(Aggregate before)=>Codec.Hash(Bytes(new{before.CharacterId,before.StoreRevision,AggregateSha256=Codec.Hash(Bytes(before)),Life=before.PlayerLife!.LifeSequence,Health=before.PlayerLife.HealthRevision}));
 private static void ValidatePlayerLifeShape(OrdinaryPlayerLife? value,string profile)
 {
  if(!IsOrdinaryLifeProfile(profile)){if(value is not null)throw Conflict("ordinary_player_life_foreign_profile");return;}
  if(value is null||value.LifeSequence<1||value.HealthRevision<value.LifeSequence||value.MaxHp!=100||value.Hp<0||value.Hp>value.MaxHp||(value.Hp==0?!Hash(value.DeathNonce!):value.DeathNonce is not null))throw Conflict("ordinary_player_life_shape");
 }
 private static string LifePreservedHash(Aggregate a)
 {
  var n=JsonNode.Parse(Bytes(a))!.AsObject();n.Remove("storeRevision");n.Remove("playerLife");return Codec.Hash(System.Text.Encoding.UTF8.GetBytes(n.ToJsonString()));
 }
 private static void ValidatePlayerLifeTransition(Aggregate? before,Aggregate after)
 {
  ValidatePlayerLifeShape(after.PlayerLife,after.Profile);if(!IsOrdinaryLifeProfile(after.Profile))return;
  var a=after.PlayerLife!;
  if(before is null){if(after.StoreRevision!=0||a!=OrdinaryPlayerLife.Fresh)throw Conflict("ordinary_player_life_genesis");return;}
  var b=before.PlayerLife??throw Conflict("ordinary_player_life_missing_predecessor");
  if(after.StoreRevision!=before.StoreRevision+1)throw Conflict("ordinary_player_life_root_sequence");
  if(a==b)return;
  if(a.HealthRevision!=checked(b.HealthRevision+1)||LifePreservedHash(before)!=LifePreservedHash(after))throw Conflict("ordinary_player_life_atomic_preservation");
  if(b.Hp>0)
  {
   if(a.LifeSequence!=b.LifeSequence||a.Hp>=b.Hp||a.DeathNonce!=(a.Hp==0?DeathNonceFor(before):null))throw Conflict("ordinary_player_damage_transition");
  }
  else if(a.LifeSequence!=checked(b.LifeSequence+1)||a.Hp!=a.MaxHp||a.DeathNonce is not null)throw Conflict("ordinary_player_revive_transition");
 }
 private static void ValidatePlayerLifeHistory(string directory,Marker marker)
 {
  if(!IsOrdinaryLifeProfile(marker.Profile))return;
  Aggregate? previous=null;long deathEpoch=-1;
  foreach(var path in Directory.EnumerateFiles(directory).Where(p=>CommitPattern.IsMatch(Path.GetFileName(p))).Order(StringComparer.Ordinal))
  {
   var record=Parse<CommitRecord>(ReadFile(directory,Path.GetFileName(path),4096));var bytes=ReadFile(directory,record.AggregateFile,MaximumAggregateBytes);
   if(Codec.Hash(bytes)!=record.AggregateSha256)throw Conflict("ordinary_player_life_history_hash");var a=Parse<Aggregate>(bytes);
   if(a.StoreRevision!=record.Sequence||a.Profile!=marker.Profile||a.SchemaVersion!=SchemaFor(marker.Profile,marker.GenericDeploymentSha256 is not null)||a.CharacterId!=marker.CharacterId)throw Conflict("ordinary_player_life_history_scope");
   ValidatePlayerLifeTransition(previous,a);ValidateOrdinaryPoseHistoryTransition(directory,previous,a);
   if(previous?.PlayerLife?.Hp==0&&a.PlayerLife==previous.PlayerLife)ValidateDeadWorldTransition(directory,previous,a);
   if(previous?.PlayerLife?.Hp>0&&a.PlayerLife!.Hp==0)deathEpoch=a.Position.MapEpoch;
   if(previous?.PlayerLife?.Hp==0&&a.PlayerLife!.Hp>0&&a.Position.MapEpoch<=deathEpoch)throw Conflict("ordinary_player_revive_requires_dead_entry");
   previous=a;
  }
 }
 private static void ValidateDeadWorldTransition(string directory,Aggregate before,Aggregate after)
 {
  static string Preserved(Aggregate value)
  {
   var n=JsonNode.Parse(Bytes(value))!.AsObject();foreach(var k in new[]{"storeRevision","position","connectionGeneration","mapHashes","ordinaryPoses"})n.Remove(k);
   n["killQuest"]!.AsObject().Remove("combatTransactions");return n.ToJsonString();
  }
  if(Preserved(before)!=Preserved(after)||after.Position.MapId!=before.Position.MapId)throw Conflict("ordinary_dead_world_preservation");
  if(before.MapHashes.Keys.Any(k=>!after.MapHashes.ContainsKey(k))||after.MapHashes.Keys.Any(k=>!before.MapHashes.ContainsKey(k)&&k!=(uint)after.Position.MapId))throw Conflict("ordinary_dead_partition_keys");
  var changed=after.MapHashes.Where(p=>!before.MapHashes.TryGetValue(p.Key,out var h)||h!=p.Value).ToArray();
  if(changed.Length!=1||changed[0].Key!=(uint)after.Position.MapId)throw Conflict("ordinary_dead_map_only");
  var bytes=ReadFile(directory,"map-"+changed[0].Value+".json",MaximumAggregateBytes);
  if(Codec.Hash(bytes)!=changed[0].Value)throw Conflict("ordinary_dead_map_hash");
  var mutation=Parse<XinWuLin.All31Combat.CombatMutation>(bytes);
  if(after.KillQuest.CombatTransactions.Length!=before.KillQuest.CombatTransactions.Length+1||!after.KillQuest.CombatTransactions.Take(before.KillQuest.CombatTransactions.Length).SequenceEqual(before.KillQuest.CombatTransactions)||after.KillQuest.CombatTransactions[^1]!=mutation.TransactionId)throw Conflict("ordinary_dead_transaction_prefix");
  if(mutation.Kind is not ("Genesis" or "Resume" or "Respawn"))throw Conflict("ordinary_dead_attack_history");
  if(mutation.Kind=="Respawn"?(after.Position!=before.Position||after.ConnectionGeneration!=before.ConnectionGeneration):(after.Position.MapEpoch<=before.Position.MapEpoch||after.Position.Revision<=before.Position.Revision))throw Conflict("ordinary_dead_entry_history");
 }
 private static void RequireDeadEntryAfterDeath(string directory,Marker marker,CombatQuestSnapshot current)
 {
  for(long i=current.StoreRevision;i>=0;i--)
  {
   var r=Parse<CommitRecord>(ReadFile(directory,CommitName(i),4096));var bytes=ReadFile(directory,r.AggregateFile,MaximumAggregateBytes);
   if(Codec.Hash(bytes)!=r.AggregateSha256)throw Conflict("ordinary_player_death_history_hash");var a=Parse<Aggregate>(bytes);
   if(a.PlayerLife?.DeathNonce!=current.PlayerLife!.DeathNonce)
   {
    if(a.PlayerLife?.Hp<=0||current.Position.MapEpoch<=a.Position.MapEpoch)throw Conflict("ordinary_player_revive_requires_dead_entry");return;
   }
  }
  throw Conflict("ordinary_player_death_history_missing");
 }
}
