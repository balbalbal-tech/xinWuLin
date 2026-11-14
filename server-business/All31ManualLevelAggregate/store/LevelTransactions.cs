using G=XinWuLin.GenericNewQuest;
using System.Collections.Immutable;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewManualLevel;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
namespace XinWuLin.All31ManualLevel.Persistence;
public sealed record LevelUpgradeReceipt(string OperationId,string CharacterId,int FromLevel,int ToLevel,long Cost,long EarnedBefore,long SpentBefore,long CommittedAtStoreRevision,string BeforeAggregateSha256,string RewardLedgerSha256,string SourceTableSha256,string PolicyVersion,GuideWorldFence World,string Sha256);
public sealed record LevelProgress(int DerivedLevel,ImmutableArray<LevelUpgradeReceipt> Receipts) {
 public static LevelProgress Fresh=>new(1,ImmutableArray<LevelUpgradeReceipt>.Empty);
 [JsonIgnore]public long Spent=>Receipts.Aggregate(0L,(n,r)=>checked(n+r.Cost));
}
public sealed class LevelUpgradeAuthorization {
 // Read-only quote from the same source-cost capability used by Confirm.
 public long QuotedExperienceCost=>Cost;
 internal readonly string AggregateSha;internal readonly long Revision;internal readonly GuideWorldFence World;internal readonly long Issued;internal readonly int Level;internal readonly long Cost;
 internal LevelUpgradeAuthorization(CombatQuestSnapshot s,GuideWorldFence world,long issued,long cost){AggregateSha=s.AggregateSha256;Revision=s.StoreRevision;World=world;Issued=issued;Level=s.DerivedLevel;Cost=cost;}
}
public sealed partial class FreshCombatQuestStore {
 private static readonly Lazy<LevelTable> Levels=new(()=>{using var stream=typeof(FreshCombatQuestStore).Assembly.GetManifestResourceStream("level-table.bin")??throw new InvalidDataException("level_table_resource");using var bytes=new MemoryStream();stream.CopyTo(bytes);return LevelTable.Load(bytes.ToArray(),LevelTable.PolicyVersion);});
 public const int LevelCapabilityLifetimeMilliseconds=10_000;
 public LevelUpgradeAuthorization PrepareLevelUpgrade(AggregateLease owner,CombatQuestSnapshot expected,GuideWorldFence world) {
  lock(gate){RequireLease(owner);CheckExpected(expected);levelOperationBusy=true;try{CheckLevelWorld(world);long cost=Levels.Value.Cost(current.DerivedLevel);if(current.AvailableExperience<cost)throw Conflict("insufficient_durable_available_experience");levelAuthorization=null;return levelAuthorization=new(current,world,submitClock.GetTimestamp(),cost);}finally{levelOperationBusy=false;}}
 }
 public void CancelLevelUpgrade(AggregateLease owner){lock(gate){RequireLease(owner);levelAuthorization=null;}}
 public CombatQuestSnapshot ConfirmLevelUpgrade(AggregateLease owner,CombatQuestSnapshot expected,LevelUpgradeAuthorization authorization,GuideWorldFence world) {
  lock(gate){RequireLease(owner);var issued=levelAuthorization;levelAuthorization=null;if(authorization is null||!ReferenceEquals(issued,authorization))throw Conflict("level_capability_foreign_retired");CheckExpected(expected);levelOperationBusy=true;
   try{CheckLevelWorld(world);double elapsed=submitClock.GetElapsedTime(authorization.Issued,submitClock.GetTimestamp()).TotalMilliseconds;
    if(!double.IsFinite(elapsed)||elapsed<0||elapsed>=LevelCapabilityLifetimeMilliseconds||authorization.World!=world||authorization.AggregateSha!=current.AggregateSha256||authorization.Revision!=current.StoreRevision||authorization.Level!=current.DerivedLevel||authorization.Cost!=Levels.Value.Cost(current.DerivedLevel)||current.AvailableExperience<authorization.Cost)throw Conflict("level_capability_scope_expired_or_balance");
    var receipt=new LevelUpgradeReceipt(Guid.NewGuid().ToString("N"),current.CharacterId,current.DerivedLevel,current.DerivedLevel+1,authorization.Cost,current.TotalExperience,current.SpentExperience,current.StoreRevision+1,current.AggregateSha256,RewardLedgerHash(current,IsGenericProfile),SelectedLevelSource(IsGenericProfile),LevelTable.PolicyVersion,world,"");receipt=receipt with{Sha256=NewCombatPolicy.Hash(receipt)};
    var progress=new LevelProgress(receipt.ToLevel,current.LevelProgress.Receipts.Add(receipt));
    return Commit(current.Position,current.Inventory,current.Quest,current.Combat,current.KillQuest,levelProgress:progress);
   }finally{levelOperationBusy=false;}
  }
 }
 private void CheckLevelWorld(GuideWorldFence world){if(current.PlayerLife?.Hp==0)throw Conflict("ordinary_player_dead_level_capability");if(world is null||!world.Alive||world.ConnectionGeneration<1||world.ConnectionGeneration!=current.ConnectionGeneration||leaseConnectionGeneration!=current.ConnectionGeneration||world.Position!=current.Position)throw Conflict("level_world_owner_scope");}
 private static string RewardLedgerHash(CombatQuestSnapshot s,bool generic=false)=>s.KillExperience is{} xp?NewCombatPolicy.Hash(new{Domain="NEW-ordinary-kill25-manual-level-earned-v1",s.CharacterId,Quest1201Checkpoint=s.Quest.CheckpointSha256,Quest1201Experience=s.Quest.Experience,Quest1202=s.KillQuest.RewardReceipt,Quest1203=s.GuideQuest.RewardReceipt,Generic=s.GenericRoot?.Transaction.After.Rewards,KillExperience=xp,TotalEarned=s.TotalExperience}):s.ReviewedGuides1267 is{TotalEarned:>0}?NewCombatPolicy.Hash(new{Domain="NEW-combined-reviewed-guide-manual-level-earned-v1",s.CharacterId,Quest1201Checkpoint=s.Quest.CheckpointSha256,Quest1201Experience=s.Quest.Experience,Quest1202=s.KillQuest.RewardReceipt,Quest1203=s.GuideQuest.RewardReceipt,Generic=s.GenericRoot?.Transaction.After.Rewards,Reviewed=s.ReviewedGuides1267.Transactions[^1].Transaction.After.Rewards,TotalEarned=s.TotalExperience}):generic?NewCombatPolicy.Hash(new{Domain="NEW-generic-root-manual-level-earned-v1",s.CharacterId,Quest1201Checkpoint=s.Quest.CheckpointSha256,Quest1201Experience=s.Quest.Experience,Quest1202=s.KillQuest.RewardReceipt,Quest1203=s.GuideQuest.RewardReceipt,Generic=s.GenericRoot?.Transaction.After.Rewards,TotalEarned=s.TotalExperience}):NewCombatPolicy.Hash(new{Domain="NEW-manual-level-earned-from-durable-quest-receipts",s.CharacterId,Quest1201Checkpoint=s.Quest.CheckpointSha256,Quest1201Experience=s.Quest.Experience,Quest1202=s.KillQuest.RewardReceipt,Quest1203=s.GuideQuest.RewardReceipt,TotalEarned=s.TotalExperience});
 private static void ValidateLevelProgress(LevelProgress progress,long earned,long revision,string character,bool generic=false) {
  if(progress is null||progress.Receipts.IsDefault||progress.Receipts.Length>119||progress.DerivedLevel!=progress.Receipts.Length+1||progress.DerivedLevel>120)throw Conflict("level_progress_shape");
  int level=1;long spent=0,previousRevision=-1;var ids=new HashSet<string>();
  foreach(var r in progress.Receipts){if(r is null||!Id(r.OperationId)||!ids.Add(r.OperationId)||r.CharacterId!=character||r.FromLevel!=level||r.ToLevel!=level+1||r.Cost!=Levels.Value.Cost(level)||r.EarnedBefore<r.SpentBefore+r.Cost||r.EarnedBefore>earned||r.SpentBefore!=spent||r.CommittedAtStoreRevision<=previousRevision||r.CommittedAtStoreRevision>revision||r.CommittedAtStoreRevision<1||!Hash(r.BeforeAggregateSha256)||!Hash(r.RewardLedgerSha256)||r.SourceTableSha256!=SelectedLevelSource(generic)||r.PolicyVersion!=LevelTable.PolicyVersion||r.Sha256!=NewCombatPolicy.Hash(r with{Sha256=""})||r.World is null||!r.World.Alive||r.World.ConnectionGeneration<1)throw Conflict("level_receipt_chain");ValidatePosition(r.World.Position);level++;spent=checked(spent+r.Cost);previousRevision=r.CommittedAtStoreRevision;}
  if(spent>earned||earned<0)throw Conflict("level_negative_available");
 }
 private static string PreservedStateHash(Aggregate a){var node=System.Text.Json.JsonSerializer.SerializeToNode(a,Json)!.AsObject();node.Remove("storeRevision");node.Remove("levelProgress");return Codec.Hash(System.Text.Encoding.UTF8.GetBytes(node.ToJsonString(Json)));}
 private static void ValidateLevelHistory(string directory,Marker marker,PinnedPolicy policy,All31Registry registry,CombatQuestSnapshot latest,PrototypeRuntimePolicy? prototypePolicy=null,G.Deployment? genericDeployment=null,MapScopedRuntimePolicySet? mapPolicies=null,Func<byte[],CommitRecord,CombatQuestSnapshot>? decodeRecovered=null) {
  // Validate every committed aggregate, including ordinary movement revisions. Receipt-only
  // validation misses profile/source drift and a latest ledger shortened to a valid prefix.
  var previous=LevelProgress.Fresh;
  for(long i=0;i<=latest.StoreRevision;i++) {
   var record=Parse<CommitRecord>(ReadFile(directory,CommitName(i),4096));
   var raw=ReadFile(directory,record.AggregateFile,MaximumAggregateBytes);
   if(Codec.Hash(raw)!=record.AggregateSha256)throw Conflict("history_payload_hash");
   var snapshot=(decodeRecovered is null?DecodeAggregate(raw,marker,record,policy,registry,directory,prototypePolicy:prototypePolicy,genericDeployment:genericDeployment,mapPolicies:mapPolicies):decodeRecovered(raw,record));
   var progress=snapshot.LevelProgress;
   if(progress.Receipts.Length==previous.Receipts.Length) {
    if(NewCombatPolicy.Hash(progress)!=NewCombatPolicy.Hash(previous))throw Conflict("level_history_rewrite");
   } else {
    if(i==0||progress.Receipts.Length!=previous.Receipts.Length+1||
       progress.Receipts[^1].CommittedAtStoreRevision!=i||
       NewCombatPolicy.Hash(progress.Receipts.RemoveAt(progress.Receipts.Length-1))!=NewCombatPolicy.Hash(previous.Receipts))
      throw Conflict("level_history_lost_or_injected_receipt");
   }
   previous=progress;
  }
  foreach(var r in latest.LevelProgress.Receipts){var beforeRecord=Parse<CommitRecord>(ReadFile(directory,CommitName(r.CommittedAtStoreRevision-1),4096));var afterRecord=Parse<CommitRecord>(ReadFile(directory,CommitName(r.CommittedAtStoreRevision),4096));
   var beforeBytes=ReadFile(directory,beforeRecord.AggregateFile,MaximumAggregateBytes);var afterBytes=ReadFile(directory,afterRecord.AggregateFile,MaximumAggregateBytes);
   if(Codec.Hash(beforeBytes)!=r.BeforeAggregateSha256||beforeRecord.AggregateSha256!=r.BeforeAggregateSha256||Codec.Hash(afterBytes)!=afterRecord.AggregateSha256)throw Conflict("level_historical_state_hash");
   var before=(decodeRecovered is null?DecodeAggregate(beforeBytes,marker,beforeRecord,policy,registry,directory,prototypePolicy:prototypePolicy,genericDeployment:genericDeployment,mapPolicies:mapPolicies):decodeRecovered(beforeBytes,beforeRecord));var after=(decodeRecovered is null?DecodeAggregate(afterBytes,marker,afterRecord,policy,registry,directory,prototypePolicy:prototypePolicy,genericDeployment:genericDeployment,mapPolicies:mapPolicies):decodeRecovered(afterBytes,afterRecord));
   if(before.DerivedLevel!=r.FromLevel||after.DerivedLevel!=r.ToLevel||before.TotalExperience!=r.EarnedBefore||before.SpentExperience!=r.SpentBefore||RewardLedgerHash(before,genericDeployment is not null)!=r.RewardLedgerSha256||before.Position!=r.World.Position||before.ConnectionGeneration!=r.World.ConnectionGeneration||NewCombatPolicy.Hash(after.LevelProgress.Receipts)!=NewCombatPolicy.Hash(before.LevelProgress.Receipts.Add(r))||PreservedStateHash(Parse<Aggregate>(beforeBytes))!=PreservedStateHash(Parse<Aggregate>(afterBytes)))throw Conflict("level_requires_actual_single_cas_history");
  }
 }
}
