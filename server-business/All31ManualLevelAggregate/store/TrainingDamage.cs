using System.Collections.Immutable;
using System.Text.Json.Nodes;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31SourceMonsters;
using XinWuLin.All31Combat;
using G=XinWuLin.GenericNewQuest;
namespace XinWuLin.All31ManualLevel.Persistence;

public sealed partial class FreshCombatQuestStore
{
 public const string TrainingDamageProfile="NEW-all31-ordinary-instance-damage-fresh-v3";
 public static string TrainingDamagePolicySha256=>NewTrainingDamagePolicy.Sha256;
 public static string TrainingDamageCombatPolicySha256=>NewCombatPolicy.Hash(new{OrdinaryPoseCombatPolicySha256,TrainingDamagePolicySha256,Proof="same-predecessor-root-equipment-v1",Recovery="adjacent-root-exact-delta-v1"});
 private static bool HasTrainingDamageProfile(string profile)=>profile is KillExperienceProfile or TrainingDamageProfile or Default1267Profile or OrdinaryGroundProfile;
 public bool IsTrainingDamageProfile=>HasTrainingDamageProfile(marker.Profile);
 private static bool HasTrainingEquipmentProfile(string profile)=>profile is KillExperienceProfile or OrdinaryGroundProfile or Default1267Profile or TrainingEquipmentProfile or TrainingDamageProfile;
 public int CurrentTrainingBaseDamage {get{lock(gate){Ready();if(!IsTrainingDamageProfile)throw Conflict("training_damage_profile");return TrainingBaseDamage(current.Equipment,current.Inventory);}}}
 public XinWuLin.All31Combat.InstanceSource.AttackPair CurrentTrainingAttackRange {get{lock(gate){Ready();if(!IsTrainingDamageProfile)throw Conflict("training_damage_profile");_=TrainingBaseDamage(current.Equipment,current.Inventory);return current.Equipment!.Equipped?NewOwnedTrainingWeaponPolicy.Attack(current.Equipment.Instance!):new(25,25);}}}
 public static FreshCombatQuestStore CreateTrainingDamageGeneric(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,G.Deployment deployment,OrdinaryGenericFreshCreationPolicy creation,TimeProvider? clock=null)
 {ArgumentNullException.ThrowIfNull(creation);RequireGenericRootDeployment(deployment);return CreateInternal(directory,policy,position,registry,clock,false,deployment:deployment,ordinaryLife:true,ordinaryCreation:creation,trainingEquipment:true,trainingDamage:true);}
 public static FreshCombatQuestStore OpenTrainingDamageGeneric(string directory,PinnedPolicy policy,All31Registry registry,G.Deployment deployment,OrdinaryGenericFreshCreationPolicy creation,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
 {ArgumentNullException.ThrowIfNull(creation);RequireGenericRootDeployment(deployment);return OpenInternal(directory,policy,registry,faults,clock,false,deployment:deployment,ordinaryLife:true,ordinaryCreation:creation,trainingEquipment:true,trainingDamage:true);}
 private static int TrainingBaseDamage(TrainingEquipmentState? equipment,ImmutableSortedDictionary<string,int> inventory)
 {
  if(equipment is null)throw Conflict("training_damage_equipment_missing");
  if(equipment.WeaponItemKey is null)return NewTrainingDamagePolicy.UnarmedDamage;
  if(equipment.WeaponItemKey!=TrainingWeaponItemKey||equipment.ClaimReceipt is null||inventory.GetValueOrDefault(TrainingWeaponItemKey)!=1)throw Conflict("training_damage_owned_reservation");
  return NewOwnedTrainingWeaponPolicy.Attack(equipment.Instance??throw Conflict("training_damage_instance_missing")).Minimum;
 }
 internal TrainingDamageBinding CaptureDamageBinding(MapJournal journal,RuntimeTargetPoseQuery query)
 {
  lock(gate)
  {
   RequireLease(journal.Owner);
   if(!IsTrainingDamageProfile||!ReferenceEquals(journal.Store,this)||!ReferenceEquals(journal,activeMapJournal)||journal.Retired||!journal.Entered||!ReferenceEquals(query.Owner,journal.RuntimeCore))throw Conflict("training_damage_owned_journal");
   _=CaptureOrdinaryPose(journal,query); // exact owned core/source/life/epoch/revision, not a DTO authority
   var context=journal.Context();ValidateContext(context);
   if(context.Position!=current.Position||context.ConnectionGeneration!=current.ConnectionGeneration||context.CharacterId!=current.CharacterId||current.PlayerLife?.Hp is not >0)throw Conflict("training_damage_current_root_owner");
   _=TrainingBaseDamage(current.Equipment,current.Inventory);
   return NewTrainingDamagePolicy.Capture(current.StoreRevision,current.AggregateSha256,Codec.Hash(Bytes(current.Equipment)),current.Equipment!.Equipped?current.Equipment.Instance:null,query.Target);
  }
 }
 private static bool SameSourceDamageBinding(TrainingDamageBinding binding,TrainingEquipmentState? equipment,ImmutableSortedDictionary<string,int> inventory,TargetState target)
 {
  _=TrainingBaseDamage(equipment,inventory);
  var expected=NewTrainingDamagePolicy.Capture(binding.BeforeStoreRevision,binding.BeforeAggregateSha256,binding.EquipmentSha256,equipment!.Equipped?equipment.Instance:null,target);
  return NewCombatPolicy.Hash(binding)==NewCombatPolicy.Hash(expected);
 }
 private void ValidateLiveDamageBinding(CombatMutation p)
 {
  if(!NewTrainingDamagePolicy.MutationShape(p,IsTrainingDamageProfile))throw Conflict("training_damage_profile_proof");
  if(!IsTrainingDamageProfile||p.Kind!="Damage")return;
  var b=p.DamageBinding!;
  if(b.BeforeStoreRevision!=current.StoreRevision||b.BeforeAggregateSha256!=current.AggregateSha256||b.EquipmentSha256!=Codec.Hash(Bytes(current.Equipment))||!SameSourceDamageBinding(b,current.Equipment,current.Inventory,current.Combat!.Targets.Single(t=>t.Identity.EntityId==p.EntityId)))throw Conflict("training_damage_root_cas");
 }
 private static int ValidateHistoricalDamageBinding(Aggregate before,CombatMutation p)
 {
  if(!HasTrainingDamageProfile(before.Profile)||before.SchemaVersion!=SchemaFor(before.Profile,true)||p.Kind!="Damage"||!NewTrainingDamagePolicy.MutationShape(p,true))throw Conflict("training_damage_history_profile");
  ValidateEquipmentShape(before);var b=p.DamageBinding!;
  if(b.BeforeStoreRevision!=before.StoreRevision||b.BeforeAggregateSha256!=Codec.Hash(Bytes(before))||b.EquipmentSha256!=Codec.Hash(Bytes(before.Equipment))||!SameSourceDamageBinding(b,before.Equipment,before.Inventory,p.After.Targets.Single(t=>t.Identity.EntityId==p.EntityId) with{Hp=checked(p.After.Targets.Single(t=>t.Identity.EntityId==p.EntityId).Hp+p.Damage),Revision=p.After.Targets.Single(t=>t.Identity.EntityId==p.EntityId).Revision-1,DiedAtMilliseconds=null}))throw Conflict("training_damage_history_same_root");
  return b.BaseDamage;
 }
 private static string DamagePreservedHash(Aggregate a)
 {
  var n=JsonNode.Parse(Bytes(a))!.AsObject();foreach(var key in new[]{"storeRevision","mapHashes","killQuest","ordinaryPoses"})n.Remove(key);
  if(a.Profile==KillExperienceProfile)n.Remove("killExperience"); // Exact same-commit XP transition/history is validated separately.
  if(a.Profile==OrdinaryGroundProfile)n.Remove("ground"); // Only schema23; ValidateGroundTransition/History prove exact death/receipt/inventory changes.
  return Codec.Hash(System.Text.Encoding.UTF8.GetBytes(n.ToJsonString()));
 }
 // One ordered fold, never HP division. Every changed map is validated against its immediate predecessor.
 private static void ValidateTrainingDamageHistory(string directory,Marker marker,All31Registry registry,PinnedPolicy policy)
 {
  if(!HasTrainingDamageProfile(marker.Profile))return;
  Aggregate? before=null;var maps=new Dictionary<uint,CombatMutation>();long sequence=0;string previousQuestCheckpoint="";
  foreach(var path in Directory.EnumerateFiles(directory).Where(p=>CommitPattern.IsMatch(Path.GetFileName(p))).Order(StringComparer.Ordinal))
  {
   var record=Parse<CommitRecord>(ReadFile(directory,Path.GetFileName(path),4096));var raw=ReadFile(directory,record.AggregateFile,MaximumAggregateBytes);
   if(record.Sequence!=sequence++||Codec.Hash(raw)!=record.AggregateSha256)throw Conflict("training_damage_history_root_hash");var after=Parse<Aggregate>(raw);
   if(after.Profile!=marker.Profile||after.SchemaVersion!=SchemaFor(marker.Profile,true)||after.StoreRevision!=record.Sequence||after.CharacterId!=marker.CharacterId)throw Conflict("training_damage_history_root_scope");
   ValidateEquipmentShape(after);
   if(before is null){if(after.StoreRevision!=0||after.MapHashes.Count!=0)throw Conflict("training_damage_history_genesis");before=after;previousQuestCheckpoint=record.QuestCheckpointSha256;continue;}
   if(before.MapHashes.Keys.Except(after.MapHashes.Keys).Any())throw Conflict("training_damage_history_map_removed");
   var changed=after.MapHashes.Where(x=>before.MapHashes.GetValueOrDefault(x.Key)!=x.Value).ToArray();
   if(changed.Length>1)throw Conflict("training_damage_history_multi_map");
   foreach(var pair in changed)
   {
    var p=ReadOrdinaryHistoryMap(directory,pair.Value);var old=maps.GetValueOrDefault(pair.Key);
    if(p.After.MapId!=pair.Key||p.After.MapId!=after.Position.MapId||p.After.MapEpoch!=after.Position.MapEpoch||p.MutationSha256!=NewCombatPolicy.Hash(p with{MutationSha256=""})||p.AfterCheckpoint!=NewCombatPolicy.Hash(p.After)||!Id(p.TransactionId))throw Conflict("training_damage_history_map_hash");
    ValidateCombatState(p.After,registry,after.CharacterId,after.Position,trainingDamage:true);ValidateReceiptShape(p,false,ordinary:true,trainingDamage:true);
    ValidateTrainingMapDelta(before,after,old,p);
    if(after.KillQuest.CombatTransactions.Length!=before.KillQuest.CombatTransactions.Length+1||!after.KillQuest.CombatTransactions.Take(before.KillQuest.CombatTransactions.Length).SequenceEqual(before.KillQuest.CombatTransactions)||after.KillQuest.CombatTransactions[^1]!=p.TransactionId||before.KillQuest.CombatTransactions.Contains(p.TransactionId))throw Conflict("training_damage_history_transaction_prefix");
    var progress=before.KillQuest with{CombatTransactions=before.KillQuest.CombatTransactions.Add(p.TransactionId),LastCombatMutation=p};
    if(p.DeathId is not null)
    {
     if(progress.Deaths.Any(x=>x.DeathId==p.DeathId))throw Conflict("training_damage_history_death_replay");
     var predecessorQuest=QuestModel.Restore(policy,System.Text.Encoding.UTF8.GetBytes(before.QuestSnapshot.GetRawText()),previousQuestCheckpoint);
     var t=p.After.Targets.Single(x=>x.Identity.EntityId==p.EntityId);bool eligible=p.After.MapId==1&&t.Identity.PrototypeId==1087&&progress.Phase==KillQuestPhase.Active&&progress.Count<3&&progress.AcceptedAtStoreRevision is long accepted&&accepted<=before.StoreRevision&&predecessorQuest.Phase==QuestPhase.Completed;
     var death=new ConsumedDeath(p.DeathId,p.After.MapId,p.After.InstanceId,t.Identity.EntityId,t.Identity.SpawnId,t.Generation,t.Identity.BinarySpawnRowSha256,t.Identity.CanonicalDecodedSpawnSha256,p.MutationSha256,p.After.Revision,after.StoreRevision,eligible,eligible?progress.AcceptedAtStoreRevision!.Value:-1);
     int count=progress.Count+(eligible?1:0);progress=progress with{Deaths=progress.Deaths.Add(death),Count=count,Phase=eligible&&count==3?KillQuestPhase.Ready:progress.Phase};
    }
    if(!Bytes(progress).AsSpan().SequenceEqual(Bytes(after.KillQuest)))throw Conflict("training_damage_history_exact_death_ledger");
    maps[pair.Key]=p;
   }
   if(changed.Length==0&&(!after.KillQuest.CombatTransactions.SequenceEqual(before.KillQuest.CombatTransactions)||!Bytes(after.KillQuest.Deaths).AsSpan().SequenceEqual(Bytes(before.KillQuest.Deaths))))throw Conflict("training_damage_history_combat_ledger_without_map");
   // LastCombatMutation is JsonIgnore and reconstructed from the unchanged content-addressed active map, never a writable root DTO.
   before=after;previousQuestCheckpoint=record.QuestCheckpointSha256;
  }
 }
 private static void ValidateTrainingMapDelta(Aggregate before,Aggregate after,CombatMutation? old,CombatMutation p)
 {
  var a=p.After;
  if(old is null)
  {
   if(p.Kind!="Genesis"||a.Revision!=0||a.LastAcceptedAttackAtMilliseconds!=-1||a.Targets.Any(t=>t.Generation!=1||t.Revision!=1||t.Hp!=100||t.DiedAtMilliseconds is not null))throw Conflict("training_damage_history_map_genesis");return;
  }
  var b=old.After;
  if(p.Kind=="Genesis"||p.BeforeCheckpoint!=old.AfterCheckpoint||p.BeforeRevision!=b.Revision||a.Revision!=b.Revision+1||a.InstanceId!=b.InstanceId||a.PolicyId!=b.PolicyId||a.CharacterId!=b.CharacterId||a.MapId!=b.MapId||a.RuntimeMapId!=b.RuntimeMapId||a.RegistrySha256!=b.RegistrySha256||a.MapSubsetSha256!=b.MapSubsetSha256||a.Targets.Length!=b.Targets.Length||p.ObservedAtMilliseconds<old.ObservedAtMilliseconds||(p.Kind=="Resume"?a.MapEpoch<=b.MapEpoch:a.MapEpoch!=b.MapEpoch))throw Conflict("training_damage_history_before_map_cas");
  var changes=Enumerable.Range(0,b.Targets.Length).Where(i=>a.Targets[i]!=b.Targets[i]).ToArray();
  if(p.Kind=="Resume")
  {if(changes.Length!=0||a.LastAcceptedAttackAtMilliseconds!=b.LastAcceptedAttackAtMilliseconds||p.ObservedAtMilliseconds!=old.ObservedAtMilliseconds)throw Conflict("training_damage_history_resume");return;}
  if(before.Position!=after.Position)throw Conflict("training_damage_history_combat_pose");
  if(p.Kind=="Damage")
  {
   if(changes.Length!=1||before.PlayerLife?.Hp is not >0||DamagePreservedHash(before)!=DamagePreservedHash(after))throw Conflict("training_damage_history_atomic_fields");
   var target=b.Targets[changes[0]];int basis=ValidateHistoricalDamageBinding(before,p),damage=Math.Min(target.Hp,basis),hp=target.Hp-damage;
   if(target.Hp<=0||p.EntityId!=target.Identity.EntityId||p.Damage!=damage||a.Targets[changes[0]]!=target with{Hp=hp,Revision=target.Revision+1,DiedAtMilliseconds=hp==0?p.ObservedAtMilliseconds:null}||a.LastAcceptedAttackAtMilliseconds!=p.ObservedAtMilliseconds||b.LastAcceptedAttackAtMilliseconds>=0&&p.ObservedAtMilliseconds-b.LastAcceptedAttackAtMilliseconds<750||p.DeathId!=(hp==0?$"{b.InstanceId}:{target.Identity.EntityId}:{target.Generation}":null)||p.KillerCharacterId!=(hp==0?before.CharacterId:null))throw Conflict("training_damage_history_exact_delta");
   var hit=p.RuntimeHit??throw Conflict("training_damage_history_pose_missing");double dx=before.Position.X-hit.Target.X,dz=before.Position.Z-hit.Target.Z;if(dx*dx+dz*dz>2.25)throw Conflict("training_damage_history_range");
  }
  else if(p.Kind=="Respawn")
  {
   if(changes.Length==0||a.LastAcceptedAttackAtMilliseconds!=b.LastAcceptedAttackAtMilliseconds)throw Conflict("training_damage_history_respawn_shape");
   for(int i=0;i<b.Targets.Length;i++){var t=b.Targets[i];bool due=t.Hp==0&&t.Identity.Respawn&&t.DiedAtMilliseconds is long died&&p.ObservedAtMilliseconds-died>=30_000;var wanted=due?t with{Hp=100,Generation=t.Generation+1,Revision=t.Revision+1,DiedAtMilliseconds=null}:t;if(a.Targets[i]!=wanted)throw Conflict("training_damage_history_exact_respawn");}
  }
  else throw Conflict("training_damage_history_kind");
 }
}
