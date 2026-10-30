using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 // Normal ordinary/native presentation; false remains an explicit legacy test control. No user BAT/CLI.
 [Export] public bool RequestOrdinaryMonsterReplay {get;set;}=true;
 private NewOrdinaryMonsterSegmentReplay? ordinarySegmentReplay;
 private NewOrdinaryMonsterPoseOwner? ordinarySegmentOwner;
 private bool ordinarySegmentNeedsBaseline;
 private bool OrdinarySegmentEligible=>RequestOrdinaryMonsterReplay&&ordinaryPoseNegotiated&&map is not null&&!map.UsesExperimentalPointRoad;
 private void ObserveOrdinarySegmentHealth(NewOrdinaryMonsterPoseOwner owner)
 {
  if(!OrdinarySegmentEligible)return;
  if(!NewOrdinaryMonsterPoseClientState.SameOwner(ordinarySegmentOwner,owner))
  {ClearOrdinarySegmentReplay();ordinarySegmentOwner=owner;ordinarySegmentReplay=new(owner);ordinarySegmentNeedsBaseline=true;}
  if(ordinaryPose.WaitingForFull){ordinarySegmentReplay?.Retire();ordinarySegmentNeedsBaseline=true;}
 }
 private void AcceptOrdinarySegmentBatch(NewOrdinaryMonsterPoseOwner owner,NewOrdinaryMonsterPosePage page,IReadOnlyList<NewOrdinaryMonsterPoseRow> batch)
 {
  if(!OrdinarySegmentEligible)return;
  ObserveOrdinarySegmentHealth(owner);
  if(OrdinaryPlayerLifeHeroDead){ordinarySegmentReplay?.Invalidate();return;}
  bool baseline=page.Full||ordinarySegmentNeedsBaseline;
  bool accepted=baseline
   ?ordinarySegmentReplay!.Full(owner,page.WorldRevision,page.CombatRevision,page.Checkpoint,page.PoseRevision,page.Full?batch:ordinaryPose.Published,FieldAiNow)
   :ordinarySegmentReplay!.Delta(owner,page.WorldRevision,page.CombatRevision,page.Checkpoint,page.BasePoseRevision,page.PoseRevision,batch,FieldAiNow,
     (a,b)=>map!.IsNativeOrdinarySegment(a.X,a.Z,b.X,b.Z));
  if(!accepted){ordinarySegmentReplay!.Retire();ordinarySegmentNeedsBaseline=true;SetMeta("ordinary_segment_display_retired",true);return;}
  ordinarySegmentNeedsBaseline=false;SetMeta("ordinary_segment_display_retired",false);
 }
 private bool TryApplyOrdinarySegmentView(NewOrdinaryMonsterPoseOwner owner,NewOrdinaryMonsterPoseRow pose)
 {
  if(!OrdinarySegmentEligible||!NewOrdinaryMonsterPoseClientState.SameOwner(ordinarySegmentOwner,owner)||map is null||presentation is null)return false;
  if(!PlayerHealthAllowsAction||OrdinaryPlayerLifeHeroDead||ordinarySegmentReplay is null||!ordinarySegmentReplay.TryView(pose.EntityId,out var view))
  {if(ordinaryPoseActors.TryGetValue(pose.EntityId,out var prior)&&GodotObject.IsInstanceValid(prior))prior.PauseOrdinaryMonsterPose(owner);return true;}
  var rendered=map.RenderActorPosition(new Vec3((float)view.Position.X,(float)view.Position.Y,(float)view.Position.Z));
  var actor=presentation.ApplyOrdinaryReplayPose(owner,ordinaryPose.PoseRevision,pose,rendered,view.Moving,view.Heading);
  if(actor is null){if(ordinaryPoseActors.TryGetValue(pose.EntityId,out var old)&&GodotObject.IsInstanceValid(old))old.PauseOrdinaryMonsterPose(owner);return true;}
  ordinaryPoseActors[pose.EntityId]=actor;return true;
 }
 private void TickOrdinarySegmentReplay(double delta)
 {
  if(ordinarySegmentReplay is null||ordinarySegmentOwner is not{} owner)return;
  if(OrdinaryPlayerLifeHeroDead){ordinarySegmentReplay.Invalidate();return;}
  if(!ReferenceEquals(owner.Transport,connection)||owner.LocalGeneration!=generation||!connection.Connected||!connection.IsReceiveGeneration(owner.ReceiveGeneration))
  {ClearOrdinarySegmentReplay();return;}
  if(!PlayerHealthAllowsAction||!NewOrdinaryMonsterPoseClientState.SameOwner(owner,CurrentOrdinaryPoseOwner)||ordinaryPose.WaitingForFull||!ordinaryPose.HasPublished)
  {ordinarySegmentReplay.Retire();ordinarySegmentNeedsBaseline=true;return;}
  ordinarySegmentReplay.Advance(delta,FieldAiNow);
  foreach(var pair in ordinaryPoseActors.ToArray())
   if(all31Client.Published.TryGetValue(pair.Key,out var hp)&&ordinaryPose.TryPose(owner,pair.Key,hp.Generation,hp.TargetRevision,FieldAiNow,out var pose,out _)&&pose is not null)
    TryApplyOrdinarySegmentView(owner,pose);
 }
 private void RetireOrdinarySegmentForReaction(NewConfiguredOrdinaryReaction reaction,NewConfiguredAll31HealthRow hp)
 {
  if(ordinarySegmentReplay is null)return;
  // Health/root replacement already retires ALL tracks until its new complete full.
  // Only this additional applied reaction may suspend one current-root entity.
  if(!ordinarySegmentNeedsBaseline&&CurrentOrdinaryPoseOwner is{} owner&&ordinarySegmentReplay.RetireEntity(owner,reaction,hp))return;
  ordinarySegmentReplay.Retire();ordinarySegmentNeedsBaseline=true;
 }
 private void ClearOrdinarySegmentReplay(){ordinarySegmentReplay?.Invalidate();ordinarySegmentReplay=null;ordinarySegmentOwner=null;ordinarySegmentNeedsBaseline=false;}
}
