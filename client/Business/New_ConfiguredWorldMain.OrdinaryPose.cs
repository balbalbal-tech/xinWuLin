using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private readonly NewOrdinaryMonsterPoseClientState ordinaryPose=new();
 private NewOrdinaryMonsterPoseOwner? ordinaryPoseOwner;
 private readonly Dictionary<uint,ActorView> ordinaryPoseActors=[];
 private bool ordinaryPoseNegotiated;
 private object? ordinaryPoseTransport;
 private int ordinaryPoseLocalGeneration,ordinaryPoseReceiveGeneration;
 private void AdmitOrdinaryPoseJoin(NewConfiguredWorldJoinResult join)
 {
  ClearOrdinaryPoseMap();ordinaryPoseNegotiated=false;ordinaryPoseTransport=null;
  if(join.OrdinaryPoseMode is null)return;
  if(join.OrdinaryPoseMode!=NewConfiguredOrdinaryPoseProtocol.Mode||options?.ManualLevelEnabled!=true||
   options.All31CombatEnabled!=true||options.FieldAiEnabled||!OrdinaryPlayerLifeEnabled||
   ordinaryLifeCharacter.Length==0||ordinaryLifeServerGeneration!=guideServerGeneration||
   join.OrdinaryReactionCharacterId!=ordinaryLifeCharacter)throw new InvalidDataException("ordinary_pose_join_owner");
  var lease=connection.CaptureReceiveLease();if(!lease.CanDrain)throw new InvalidDataException("ordinary_pose_receive_retired");
  ordinaryPoseNegotiated=true;ordinaryPoseTransport=connection;ordinaryPoseLocalGeneration=generation;ordinaryPoseReceiveGeneration=lease.Generation;
 }
 private NewOrdinaryMonsterPoseOwner? CurrentOrdinaryPoseOwner
 {
  get
  {
   if(!ordinaryPoseNegotiated||!OrdinaryLifeOwnerCurrent||!ReferenceEquals(ordinaryPoseTransport,connection)||
    ordinaryPoseLocalGeneration!=generation||!connection.IsReceiveGeneration(ordinaryPoseReceiveGeneration)||
    !ready||!combatJoined||travelSent||position is not{} p||mountedEpoch!=p.MapEpoch||
    all31Scope?.ConnectionGeneration!=generation||all31Scope.MapEpoch!=p.MapEpoch||!all31Client.HasPublished||
    all31MapRegistry is null||all31MapRegistry.MapId!=p.ClientMapId)return null;
   return new(connection,generation,ordinaryPoseReceiveGeneration,ordinaryLifeCharacter,ordinaryLifeServerGeneration,
    p.ClientMapId,checked((uint)p.RuntimeMapId),p.MapEpoch,all31Client.InstanceId);
  }
 }
 private void ObserveOrdinaryPoseHealth()
 {
  if(CurrentOrdinaryPoseOwner is not{} owner||position is null||all31MapRegistry is null)return;
  if(!NewOrdinaryMonsterPoseClientState.SameOwner(ordinaryPoseOwner,owner))
  {ClearOrdinaryPoseMap();ordinaryPose.Bind(owner,all31MapRegistry.Candidates.Keys);ordinaryPoseOwner=owner;}
  if(!ordinaryPose.ObserveHealth(owner,position.Revision,all31Client.PublishedRevision,all31Client.PublishedCheckpoint,
   all31Client.Published.Values.ToArray()))throw new InvalidDataException("ordinary_pose_health_owner");
  ObserveOrdinarySegmentHealth(owner);
  // Existing health application also stops locomotion on duplicate full health.
  // Reapply only a still-fresh same-root pose, without refreshing its receive lease.
  if(map is not null&&presentation is not null)foreach(var hp in all31Client.Published.Values)
   if(ordinaryPose.TryPose(owner,hp.EntityId,hp.Generation,hp.TargetRevision,FieldAiNow,out var pose,out _)&&pose is not null)
    ApplyOrdinaryPoseRow(owner,pose);
  TickOrdinaryPose();
 }
 private void ApplyOrdinaryPoseRow(NewOrdinaryMonsterPoseOwner owner,NewOrdinaryMonsterPoseRow pose)
 {
  if(map is null||presentation is null)return;
  if(TryApplyOrdinarySegmentView(owner,pose))return;
  var rendered=map.RenderActorPosition(new Vec3((float)pose.X,(float)pose.Y,(float)pose.Z));
  var actor=presentation.ApplyOrdinaryPose(owner,ordinaryPose.PoseRevision,pose,rendered);
  if(actor is not null)ordinaryPoseActors[pose.EntityId]=actor;
  // Never discard a previous moving owner just because newer health rejected the old row.
  else if(ordinaryPoseActors.TryGetValue(pose.EntityId,out var old)&&GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())old.PauseOrdinaryMonsterPose(owner);
 }
 private void AcceptOrdinaryPose(NewOrdinaryMonsterPosePage page)
 {
  if(!ordinaryPoseNegotiated)throw new InvalidDataException("ordinary_pose_without_negotiation");
  if(CurrentOrdinaryPoseOwner is not{} owner||!NewOrdinaryMonsterPoseClientState.SameOwner(owner,ordinaryPoseOwner)||
   position is null||map is null||presentation is null)return;
  var batch=ordinaryPose.Accept(owner,position.Revision,page,FieldAiNow);if(batch is null){TickOrdinaryPose();return;}
  AcceptOrdinarySegmentBatch(owner,page,batch);
  foreach(var pose in batch)ApplyOrdinaryPoseRow(owner,pose);
  TickOrdinaryPose();
 }
 private void TickOrdinaryPose()
 {
  if(ordinaryPoseOwner is not{} owner)return;
  bool current=PlayerHealthAllowsAction&&NewOrdinaryMonsterPoseClientState.SameOwner(owner,CurrentOrdinaryPoseOwner);
  foreach(var pair in ordinaryPoseActors.ToArray())
  {
   if(!GodotObject.IsInstanceValid(pair.Value)||pair.Value.IsQueuedForDeletion()){ordinaryPoseActors.Remove(pair.Key);continue;}
   if(!current||!all31Client.Published.TryGetValue(pair.Key,out var hp)||
    !ordinaryPose.TryPose(owner,pair.Key,hp.Generation,hp.TargetRevision,FieldAiNow,out _,out _))
    pair.Value.PauseOrdinaryMonsterPose(owner);
  }
 }
 private void ClearOrdinaryPoseMap()
 {
  ClearOrdinarySegmentReplay();
  if(ordinaryPoseOwner is{} owner)foreach(var actor in ordinaryPoseActors.Values)
   if(GodotObject.IsInstanceValid(actor)&&!actor.IsQueuedForDeletion())actor.PauseOrdinaryMonsterPose(owner);
  ordinaryPoseActors.Clear();ordinaryPose.Clear();ordinaryPoseOwner=null;
 }
 private bool RuntimeAttackPose(uint entity,out long? revision)
 {
  if(!ordinaryPoseNegotiated)return FieldAiAttackPose(entity,out revision);
  revision=null;
  if(CurrentOrdinaryPoseOwner is not{} owner||!all31Client.Published.TryGetValue(entity,out var hp)||
   !ordinaryPose.TryPose(owner,entity,hp.Generation,hp.TargetRevision,FieldAiNow,out _,out long current))return false;
  revision=current;return true;
 }
 private bool OrdinaryClickAttackPosition(uint entity,NewConfiguredAll31HealthRow hp,out double x,out double z)
 {
  x=z=0;if(CurrentOrdinaryPoseOwner is not{} owner||
   !ordinaryPose.TryPose(owner,entity,hp.Generation,hp.TargetRevision,FieldAiNow,out var pose,out _)||pose is null)return false;
  x=pose.X;z=pose.Z;return true;
 }
}
