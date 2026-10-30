using System.Collections.Immutable;
using System.Text.Json.Nodes;
using XinWuLin.All31Combat;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
namespace XinWuLin.All31ManualLevel.Persistence;

/// <summary>NEW bounded runtime coordinates; the pinned MonsterRow is never rewritten.</summary>
public sealed record OrdinaryTargetPose(uint EntityId,long Generation,double X,double Y,double Z,double Heading,bool Moving);
/// <summary>Only active-map overrides. Missing entries mean source-spawn/idle for that current life.</summary>
public sealed record OrdinaryPosePartition(string InstanceId,uint MapId,long MapEpoch,long PoseRevision,ImmutableArray<OrdinaryTargetPose> Entries);
public sealed partial class FreshCombatQuestStore
{
 public static string OrdinaryPoseCombatPolicySha256=>NewCombatPolicy.Hash(new{Base=CombatPolicySha256,OrdinaryRuntimeCombatPolicy.Id,OrdinaryRuntimeCombatPolicy.MaximumLeash,OrdinaryRuntimeCombatPolicy.MaximumStep,OrdinaryRuntimeCombatPolicy.MaximumOverrides,OrdinaryRuntimeCombatPolicy.MaximumBatch,Layout="active-sparse-pose-in-same-aggregate-no-health-copy-v1",EntryReset="source-idle-new-epoch-no-heal",Death="freeze-coordinate-derived-idle"});
 public bool UsesOrdinaryTargetPoses=>marker.Profile==OrdinaryPlayerLifeProfile;
 internal void BindOrdinaryCore(MapJournal journal,WorldCombatCore owner)
 {
  lock(gate)
  {
   RequireLease(journal.Owner);CheckExpected(journal.Expected);
   if(!UsesOrdinaryTargetPoses||HasRuntimeTargetPoses||!ReferenceEquals(journal.Store,this)||journal.RuntimeCore is not null||journal.Entered||journal.Retired||!owner.OwnsOrdinaryBinding(journal))throw Conflict("ordinary_core_exact_owned_binding");
   journal.RuntimeCore=owner;
  }
 }
 private static OrdinaryTargetPose SourcePose(TargetState target)=>new(target.Identity.EntityId,target.Generation,target.Identity.X,target.Identity.Y,target.Identity.Z,target.Identity.Heading,false);
 private static OrdinaryTargetPose PoseFor(OrdinaryPosePartition partition,TargetState target)
 {
  var value=partition.Entries.FirstOrDefault(p=>p.EntityId==target.Identity.EntityId)??SourcePose(target);
  if(value.Generation!=target.Generation)throw Conflict("ordinary_pose_generation");return target.Hp==0?value with{Moving=false}:value;
 }
 public OrdinaryTargetPose ReadOrdinaryPose(CombatQuestSnapshot snapshot,TargetState target)
 {
  ArgumentNullException.ThrowIfNull(snapshot);ArgumentNullException.ThrowIfNull(target);
  var poses=snapshot.OrdinaryPoses??throw Conflict("ordinary_pose_partition_required");
  if(snapshot.Combat is null||poses.InstanceId!=snapshot.Combat.InstanceId||poses.MapId!=snapshot.Combat.MapId||poses.MapEpoch!=snapshot.Combat.MapEpoch||!snapshot.Combat.Targets.Contains(target))throw Conflict("ordinary_pose_read_scope");
  var pose=PoseFor(poses,target);return snapshot.PlayerLife?.Hp==0?pose with{Moving=false}:pose;
 }
 internal RuntimeTargetPoseObservation CaptureOrdinaryPose(MapJournal journal,RuntimeTargetPoseQuery query)
 {
  lock(gate)
  {
   RequireLease(journal.Owner);
   if(!UsesOrdinaryTargetPoses||!ReferenceEquals(journal,activeMapJournal)||journal.Retired||!journal.Entered||!ReferenceEquals(query.Owner,journal.RuntimeCore)||!query.Owner.OwnsOrdinaryBinding(journal))throw Conflict("ordinary_pose_owned_journal");
   var context=journal.Context();ValidateContext(context);
   if(context.Position!=current.Position||context.ConnectionGeneration!=current.ConnectionGeneration||context.ConnectionGeneration!=journal.Entry.ConnectionGeneration||context.Position.MapId!=journal.Entry.Position.MapId||context.Position.MapEpoch!=journal.Entry.Position.MapEpoch)throw Conflict("ordinary_pose_context");
   var combat=current.Combat??throw Conflict("ordinary_pose_combat_required");var target=combat.Targets.SingleOrDefault(t=>t.Identity.EntityId==query.Target.Identity.EntityId);
   if(query.InstanceId!=combat.InstanceId||query.MapId!=combat.MapId||query.MapEpoch!=combat.MapEpoch||target!=query.Target||target.Hp<=0)throw Conflict("ordinary_pose_life_scope");
   var p=ReadOrdinaryPose(current,target);return new(combat.InstanceId,combat.MapId,combat.MapEpoch,p.EntityId,p.Generation,target.Revision,current.OrdinaryPoses!.PoseRevision,p.X,p.Z);
  }
 }
 /// <summary>Trusted serialized Host only. This is not a client coordinate RPC.</summary>
 public CombatQuestSnapshot CommitOrdinaryPoses(AggregateLease owner,MapJournal journal,CombatQuestSnapshot expected,long expectedPoseRevision,IReadOnlyCollection<OrdinaryTargetPose> updates)
 {
  lock(gate)
  {
   RequireLease(owner);CheckExpected(expected);
   if(!UsesOrdinaryTargetPoses||HasRuntimeTargetPoses||current.PlayerLife?.Hp is not >0||journal is null||!ReferenceEquals(journal,activeMapJournal)||!ReferenceEquals(journal.Owner,owner)||journal.Retired||!journal.Entered||journal.RuntimeCore is null)throw Conflict("ordinary_pose_active_owner");
   var partition=current.OrdinaryPoses??throw Conflict("ordinary_pose_partition_required");var combat=current.Combat??throw Conflict("ordinary_pose_combat_required");
   if(partition.PoseRevision!=expectedPoseRevision||updates is null||updates.Count>OrdinaryRuntimeCombatPolicy.MaximumBatch)throw Conflict("ordinary_pose_revision_or_batch");
   var context=journal.Context();ValidateContext(context);
   if(context.Position!=current.Position||context.ConnectionGeneration!=current.ConnectionGeneration||context.ConnectionGeneration!=journal.Entry.ConnectionGeneration)throw Conflict("ordinary_pose_context");
   var entries=partition.Entries.ToDictionary(p=>p.EntityId);var seen=new HashSet<uint>();
   foreach(var p in updates)
   {
    if(p is null||!seen.Add(p.EntityId))throw Conflict("ordinary_pose_duplicate");
    var t=combat.Targets.SingleOrDefault(t=>t.Identity.EntityId==p.EntityId)??throw Conflict("ordinary_pose_unknown_target");
    if(t.Hp<=0||p.Generation!=t.Generation)throw Conflict("ordinary_pose_dead_or_generation");
    ValidateOrdinaryPoseValue(p,t);var before=PoseFor(partition,t);ValidateOrdinaryPoseStep(before,p);
    if(before==p)continue;
    bool admitted=journal.Geometry is IServerOrdinaryMovementGeometry movement&&movement.AdmitsOrdinaryStep(new(combat.MapId,combat.MapEpoch,before.X,before.Z,p.X,p.Z));
    RequireLease(owner);CheckExpected(expected);
    if(!admitted||journal.Context()!=context||journal.Retired||!ReferenceEquals(journal,activeMapJournal))throw Conflict("ordinary_pose_geometry_or_context_changed");
    if(p==SourcePose(t))entries.Remove(p.EntityId);else entries[p.EntityId]=p;
   }
   var next=partition with{PoseRevision=checked(partition.PoseRevision+1),Entries=entries.Values.OrderBy(p=>p.EntityId).ToImmutableArray()};
   if(next.Entries.SequenceEqual(partition.Entries))return current;
   ValidateOrdinaryPoseShape(next,marker.Profile,combat);
   return Commit(current.Position,current.Inventory,current.Quest,current.Combat,current.KillQuest,ordinaryPoses:next);
  }
 }
 private OrdinaryPosePartition? OrdinaryPosesAfterCombat(CombatMutation mutation)=>UsesOrdinaryTargetPoses?PosesAfterCombat(current.OrdinaryPoses,mutation):null;
 private static OrdinaryPosePartition PosesAfterCombat(OrdinaryPosePartition? before,CombatMutation mutation)
 {
  var combat=mutation.After;
  if(mutation.Kind is "Genesis" or "Resume")return new(combat.InstanceId,combat.MapId,combat.MapEpoch,1,ImmutableArray<OrdinaryTargetPose>.Empty);
  if(before is null||before.InstanceId!=combat.InstanceId||before.MapId!=combat.MapId||before.MapEpoch!=combat.MapEpoch)throw Conflict("ordinary_pose_combat_scope");
  if(mutation.Kind!="Respawn")return before;
  var lives=combat.Targets.ToDictionary(t=>t.Identity.EntityId,t=>t.Generation);
  return before with{PoseRevision=checked(before.PoseRevision+1),Entries=before.Entries.Where(p=>lives.TryGetValue(p.EntityId,out var generation)&&generation==p.Generation).ToImmutableArray()};
 }
 private static void ValidateOrdinaryPoseValue(OrdinaryTargetPose p,TargetState t)
 {
  if(p.EntityId!=t.Identity.EntityId||p.Generation!=t.Generation||!FieldRuntimeCombatPolicy.Finite(p.X)||!FieldRuntimeCombatPolicy.Finite(p.Y)||!FieldRuntimeCombatPolicy.Finite(p.Z)||!FieldRuntimeCombatPolicy.Finite(p.Heading)||Math.Abs(p.Y-t.Identity.Y)>16)throw Conflict("ordinary_pose_value");
  double dx=p.X-t.Identity.X,dz=p.Z-t.Identity.Z;if(dx*dx+dz*dz>OrdinaryRuntimeCombatPolicy.MaximumLeash*OrdinaryRuntimeCombatPolicy.MaximumLeash)throw Conflict("ordinary_pose_source_leash");
 }
 private static void ValidateOrdinaryPoseStep(OrdinaryTargetPose before,OrdinaryTargetPose after)
 {
  double dx=after.X-before.X,dz=after.Z-before.Z;
  if(after.Generation!=before.Generation||dx*dx+dz*dz>OrdinaryRuntimeCombatPolicy.MaximumStep*OrdinaryRuntimeCombatPolicy.MaximumStep||Math.Abs(after.Y-before.Y)>4)throw Conflict("ordinary_pose_step_bound");
 }
 private static void ValidateOrdinaryPoseShape(OrdinaryPosePartition? p,string profile,CombatSnapshot? combat)
 {
  if(profile!=OrdinaryPlayerLifeProfile){if(p is not null)throw Conflict("ordinary_pose_foreign_profile");return;}
  if(combat is null){if(p is not null)throw Conflict("ordinary_pose_before_genesis");return;}
  if(p is null||p.InstanceId!=combat.InstanceId||p.MapId!=combat.MapId||p.MapEpoch!=combat.MapEpoch||p.PoseRevision<1||p.Entries.IsDefault||p.Entries.Length>OrdinaryRuntimeCombatPolicy.MaximumOverrides)throw Conflict("ordinary_pose_partition_shape");
  uint last=0;foreach(var row in p.Entries)
  {
   if(row is null||row.EntityId<=last)throw Conflict("ordinary_pose_entry_order");
   var target=combat.Targets.SingleOrDefault(t=>t.Identity.EntityId==row.EntityId)??throw Conflict("ordinary_pose_entry_source");ValidateOrdinaryPoseValue(row,target);last=row.EntityId;
  }
 }
 private static string PosePreservedHash(Aggregate value)
 {
  var node=JsonNode.Parse(Bytes(value))!.AsObject();node.Remove("storeRevision");node.Remove("ordinaryPoses");return Codec.Hash(System.Text.Encoding.UTF8.GetBytes(node.ToJsonString()));
 }
 private static CombatMutation ReadOrdinaryHistoryMap(string directory,string hash)
 {
  var bytes=ReadFile(directory,"map-"+hash+".json",MaximumAggregateBytes);if(Codec.Hash(bytes)!=hash)throw Conflict("ordinary_pose_history_map_hash");return Parse<CombatMutation>(bytes);
 }
 private static void ValidateOrdinaryHitHistory(string directory,Aggregate before,Aggregate after)
 {
  uint map=(uint)after.Position.MapId;
  if(!after.MapHashes.TryGetValue(map,out var hash)||before.MapHashes.GetValueOrDefault(map)==hash)return;
  var mutation=ReadOrdinaryHistoryMap(directory,hash);if(mutation.Kind!="Damage")return;
  var poses=before.OrdinaryPoses??throw Conflict("ordinary_hit_history_pose_missing");
  if(before.PlayerLife?.Hp is not >0||before.Position!=after.Position||!before.MapHashes.TryGetValue(map,out var oldHash))throw Conflict("ordinary_hit_history_world");
  var previous=ReadOrdinaryHistoryMap(directory,oldHash);var combat=previous.After;
  var target=combat.Targets.SingleOrDefault(t=>t.Identity.EntityId==mutation.EntityId)??throw Conflict("ordinary_hit_history_target");
  if(target.Hp<=0||poses.MapId!=map||poses.MapEpoch!=combat.MapEpoch||poses.InstanceId!=combat.InstanceId||mutation.BeforeCheckpoint!=previous.AfterCheckpoint||mutation.BeforeRevision!=combat.Revision)throw Conflict("ordinary_hit_history_predecessor");
  var pose=PoseFor(poses,target);
  var expected=new RuntimeHitObservation(OrdinaryRuntimeCombatPolicy.Id,before.Position.Revision,before.Position.X,before.Position.Z,new(combat.InstanceId,combat.MapId,combat.MapEpoch,target.Identity.EntityId,target.Generation,target.Revision,poses.PoseRevision,pose.X,pose.Z));
  if(mutation.RuntimeHit!=expected)throw Conflict("ordinary_hit_history_same_root_pose");
 }
 private static void ValidateOrdinaryPoseHistoryTransition(string directory,Aggregate? before,Aggregate after)
 {
  if(after.Profile!=OrdinaryPlayerLifeProfile)return;
  if(before is null){if(after.OrdinaryPoses is not null)throw Conflict("ordinary_pose_genesis_history");return;}
  ValidateOrdinaryHitHistory(directory,before,after);
  if(Bytes(before.OrdinaryPoses).AsSpan().SequenceEqual(Bytes(after.OrdinaryPoses)))return;
  var next=after.OrdinaryPoses??throw Conflict("ordinary_pose_history_removed");
  if(!after.MapHashes.TryGetValue(next.MapId,out var hash))throw Conflict("ordinary_pose_history_map");
  var payload=ReadFile(directory,"map-"+hash+".json",MaximumAggregateBytes);if(Codec.Hash(payload)!=hash)throw Conflict("ordinary_pose_history_map_hash");
  var mutation=Parse<CombatMutation>(payload);ValidateOrdinaryPoseShape(next,after.Profile,mutation.After);
  if(!before.MapHashes.TryGetValue(next.MapId,out var oldHash)||hash!=oldHash)
  {
   if(mutation.Kind is "Genesis" or "Resume")
   {
    if(after.Position.MapEpoch<=before.Position.MapEpoch||after.Position.Revision<=before.Position.Revision)throw Conflict("ordinary_pose_reset_requires_new_entry");
   }
   else if(after.Position!=before.Position)throw Conflict("ordinary_pose_combat_world_changed");
   var required=PosesAfterCombat(before.OrdinaryPoses,mutation);
   if(!Bytes(required).AsSpan().SequenceEqual(Bytes(next)))throw Conflict("ordinary_pose_entry_respawn_reset");return;
  }
  var previous=before.OrdinaryPoses??throw Conflict("ordinary_pose_history_missing");
  if(before.PlayerLife?.Hp is not >0||next.InstanceId!=previous.InstanceId||next.MapId!=previous.MapId||next.MapEpoch!=previous.MapEpoch||next.PoseRevision!=checked(previous.PoseRevision+1)||PosePreservedHash(before)!=PosePreservedHash(after))throw Conflict("ordinary_pose_history_cas_preservation");
  var changed=previous.Entries.Select(p=>p.EntityId).Union(next.Entries.Select(p=>p.EntityId)).Where(id=>previous.Entries.FirstOrDefault(p=>p.EntityId==id)!=next.Entries.FirstOrDefault(p=>p.EntityId==id)).ToArray();
  if(changed.Length is <1 or >OrdinaryRuntimeCombatPolicy.MaximumBatch)throw Conflict("ordinary_pose_history_batch");
  foreach(uint id in changed)
  {
   var target=mutation.After.Targets.Single(t=>t.Identity.EntityId==id);if(target.Hp<=0)throw Conflict("ordinary_pose_history_dead_target");
   ValidateOrdinaryPoseStep(PoseFor(previous,target),PoseFor(next,target));
  }
 }
}
