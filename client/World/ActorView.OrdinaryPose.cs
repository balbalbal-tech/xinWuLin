using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;
public partial class ActorView
{
 private NewOrdinaryMonsterPoseOwner? _ordinaryPoseOwner;
 private long _ordinaryPoseLife,_ordinaryPoseRevision;
 internal bool ApplyOrdinaryMonsterPose(NewOrdinaryMonsterPoseOwner owner,long poseRevision,
  NewOrdinaryMonsterPoseRow pose,NewConfiguredEntityPresentation source,Vector3 rendered)
 {
  if(source.EntityId!=EntityId||pose.EntityId!=EntityId||source.Role!="Monster"||!source.CombatEnabled||
   source.ClientMapId!=owner.MapId||source.Generation!=pose.Generation||!source.Alive||
   NewConfiguredPresentationPolicy.IsConfiguredStaticWoodstake(source)||
   _configuredNpcIdleWasBound||_configuredNpcIdleOwner is not null||_npcFacingOwner is not null||
   !NativePresentation||Dead||!Visible||!IsVisibleInTree()||!IsInsideTree()||IsQueuedForDeletion()||
   _predictedMotion is not null||_snapshotMotion is not null||_newConfiguredCombatLife!=pose.Generation||
   _overheadHealth?.State is not{HasValue:true} hp||hp.EntityId!=EntityId||hp.Generation!=pose.Generation||
   hp.Revision!=pose.TargetRevision||hp.Hp<=0||!GodotObject.IsInstanceValid(_facing)||!IsAncestorOf(_facing)||!rendered.IsFinite()||!double.IsFinite(pose.Heading)||
   !(HasConfiguredRetainedBody()||AllowsConfiguredWulaiFallback())||poseRevision<1)return false;
  if(NewOrdinaryMonsterPoseClientState.SameOwner(_ordinaryPoseOwner,owner)&&
   _ordinaryPoseLife==pose.Generation&&poseRevision<_ordinaryPoseRevision)return false;
  _ordinaryPoseOwner=owner;_ordinaryPoseLife=pose.Generation;_ordinaryPoseRevision=poseRevision;
  if(pose.Moving||Position!=rendered)WakeConfiguredIdleAnimation();
  // Snap only already admitted server coordinates. Do not fabricate a straight-line nav segment.
  UpdateState(rendered,pose.Moving,false,snap:true);SetSourceHeading((float)pose.Heading);
  SetMeta("ordinary_pose_paused",false);SetMeta("ordinary_pose_revision",poseRevision);SetMeta("ordinary_pose_health_revision",pose.TargetRevision);
  return true;
 }
 internal bool PauseOrdinaryMonsterPose(NewOrdinaryMonsterPoseOwner owner)
 {
  // This is deliberately NOT a replay of the old health revision. A newer admitted HP
  // snapshot invalidates old pose, but cannot make cancellation of its run owner fail.
  if(!NewOrdinaryMonsterPoseClientState.SameOwner(_ordinaryPoseOwner,owner))return false;
  _moving=false;
  if(!Dead&&!_trainingPlayback&&!SourceSkillHoldsAnimation&&_actionTime<=0)Play("idle");
  SetMeta("ordinary_pose_paused",true);return true;
 }
}
