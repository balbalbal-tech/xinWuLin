using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

public sealed partial class NewConfiguredManualLevelCombatSession
{
 readonly NewConfiguredOrdinaryProximityAcquisition ordinaryProximity=new();
 sealed record OrdinaryReturn(uint Entity,long Generation,long Life,NewConfiguredOrdinaryReturnRoute.Scope Scope,NewConfiguredOrdinaryReturnRoute Route);
 OrdinaryReturn? ordinaryReturn,ordinaryReturnStop;
 void CancelOrdinaryReturn(long now,bool stop=false)
 {
  if(ordinaryReturn is not{} active)return;
  ordinaryProximity.Retire(active.Entity,active.Generation,active.Life,now);if(stop)ordinaryReturnStop=active;ordinaryReturn=null;
 }
 // NEW limited manual-hit return. Only the already-enabled default proximity source family;
 // no extra acquisition, healing, offline movement or general Field-profile return permission.
 bool EligibleOrdinaryHitReturn(XinWuLin.All31Combat.TargetState? target)=>save.OrdinaryProximityPolicy is not null&&target is not null&&
  target.Identity.MapId==NewConfiguredOrdinaryProximityPolicy.Map&&target.Identity.PrototypeId==NewConfiguredOrdinaryProximityPolicy.Prototype&&
  target.Identity.ModelId==NewConfiguredOrdinaryProximityPolicy.Model&&NewConfiguredOrdinaryReactionSource.Eligible(target.Identity);
 bool TryBeginOrdinaryReturn(OrdinaryRetaliator entry,XinWuLin.All31Combat.TargetState target,long now,double playerX,double playerZ)
 {
  if(save.OrdinaryProximityPolicy is null||!entry.ReturnEligible||(!entry.Proximity&&!EligibleOrdinaryHitReturn(target))||retaliators.Count!=1||ordinaryReturn is not null)return false;
  var id=target.Identity;if(id.MapId!=NewConfiguredOrdinaryProximityPolicy.Map||id.PrototypeId!=NewConfiguredOrdinaryProximityPolicy.Prototype||id.ModelId!=NewConfiguredOrdinaryProximityPolicy.Model)return false;
  double dx=playerX-id.X,dz=playerZ-id.Z;if(dx*dx+dz*dz<=NewConfiguredOrdinaryChasePolicy.Leash*NewConfiguredOrdinaryChasePolicy.Leash)return false;
  var p=position();var snapshot=core.Snapshot();
  var scope=new NewConfiguredOrdinaryReturnRoute.Scope(save.ConnectionGeneration,p.ClientMapId,p.MapEpoch,snapshot.InstanceId,entry.EntityId,entry.Generation,entry.PlayerLife);
  RetireOrdinary(entry.EntityId,now);
  ordinaryReturn=new(entry.EntityId,entry.Generation,entry.PlayerLife,scope,new(scope,id.X,id.Z,now));return true;
 }
 void AppendOrdinaryReturnStop(CombatQuestSnapshot root,List<OrdinaryTargetPose> updates)
 {
  if(ordinaryReturnStop is not{} pending)return;ordinaryReturnStop=null;
  var p=position();var snapshot=core.Snapshot();var player=root.PlayerLife;
  var current=new NewConfiguredOrdinaryReturnRoute.Scope(save.ConnectionGeneration,p.ClientMapId,p.MapEpoch,snapshot.InstanceId,pending.Entity,pending.Generation,player?.LifeSequence??0);
  var target=snapshot.Targets.SingleOrDefault(t=>t.Identity.EntityId==pending.Entity);
  if(current!=pending.Scope||player is not{Hp:>0}||target is null||target.Hp<=0||target.Generation!=pending.Generation||retaliators.ContainsKey(pending.Entity))return;
  var pose=save.Aggregate.ReadOrdinaryPose(root,target);
  if(pose.Moving)updates.Add(pose with{Moving=false});
 }
 void AppendOrdinaryReturnPose(long now,CombatQuestSnapshot root,List<OrdinaryTargetPose> updates)
 {
  if(ordinaryReturn is not{} active)return;
  var player=root.PlayerLife;var p=position();var snapshot=core.Snapshot();
  var target=snapshot.Targets.SingleOrDefault(t=>t.Identity.EntityId==active.Entity);
  // Scope changes never write a stale stop to a new life/generation.
  if(player is not{Hp:>0}||target is null||target.Hp<=0||target.Generation!=active.Generation||player.LifeSequence!=active.Life)
  {CancelOrdinaryReturn(now);return;}
  if(retaliators.Count!=0){CancelOrdinaryReturn(now,stop:true);return;}
  var scope=new NewConfiguredOrdinaryReturnRoute.Scope(save.ConnectionGeneration,p.ClientMapId,p.MapEpoch,snapshot.InstanceId,active.Entity,active.Generation,active.Life);
  if(scope!=active.Scope){CancelOrdinaryReturn(now);return;}
  var pose=save.Aggregate.ReadOrdinaryPose(root,target);
  var step=active.Route.Next(scope,now,pose.X,pose.Z,pose.Heading,
   (x,z,tx,tz)=>catalog.ContainsSegment(p.ClientMapId,x,z,tx,tz),
   (x,z,tx,tz)=>catalog.FindAuthoritativePath(p.ClientMapId,x,z,tx,tz)?.Select(q=>new NewConfiguredOrdinaryReturnRoute.Point(q.X,q.Z)).ToArray());
  OrdinaryTargetPose next=pose with{Moving=false};bool terminal=step.Terminal!=NewConfiguredOrdinaryReturnRoute.End.None;
  if(step.NeedsNavigation)
  {
   if(catalog.TryResolveMovementStep(p.ClientMapId,pose.X,pose.Z,step.X,step.Z,out var resolved)&&
      Math.Sqrt((resolved.X-pose.X)*(resolved.X-pose.X)+(resolved.Z-pose.Z)*(resolved.Z-pose.Z))<=.400001&&
      Math.Sqrt((resolved.X-step.X)*(resolved.X-step.X)+(resolved.Z-step.Z)*(resolved.Z-step.Z))<=NewConfiguredOrdinaryReturnRoute.HomeTolerance&&
      (step.Terminal!=NewConfiguredOrdinaryReturnRoute.End.Arrived||Math.Sqrt((resolved.X-target.Identity.X)*(resolved.X-target.Identity.X)+(resolved.Z-target.Identity.Z)*(resolved.Z-target.Identity.Z))<=NewConfiguredOrdinaryReturnRoute.HomeTolerance))
    next=pose with{X=resolved.X,Y=catalog.RequirePlayable(p.ClientMapId).ExperimentalNavigation is null?pose.Y:resolved.Y,Z=resolved.Z,Heading=step.Heading,Moving=step.Moving};
   else terminal=true;
  }
  else if(!terminal)next=pose;
  if(next!=pose){if(updates.Any(q=>q.EntityId==active.Entity))throw new InvalidOperationException("NEW_return_duplicate_pose");updates.Add(next);}
  if(terminal)CancelOrdinaryReturn(now); // terminal-time 2s backoff, not departure time
 }

 void TryAcquireOrdinaryProximity(long now)
 {
  if(save.OrdinaryProximityPolicy is null||ordinaryReturn is not null||ordinaryReturnStop is not null)return;
  var p=position();var root=save.Aggregate.Read();var player=root.PlayerLife;var s=core.Snapshot();
  if(player is not{Hp:>0}||p.ClientMapId!=NewConfiguredOrdinaryProximityPolicy.Map||!catalog.Contains(p.ClientMapId,p.X,p.Z))return;
  var scope=new NewConfiguredOrdinaryProximityAcquisition.Scope(save.ConnectionGeneration,p.ClientMapId,p.MapEpoch,s.InstanceId,player.LifeSequence);
  var selected=ordinaryProximity.Select(scope,now,retaliators.Count!=0,p.X,p.Z,()=>s.Targets
   .Where(t=>t.Identity.MapId==NewConfiguredOrdinaryProximityPolicy.Map&&t.Identity.PrototypeId==NewConfiguredOrdinaryProximityPolicy.Prototype&&t.Identity.ModelId==NewConfiguredOrdinaryProximityPolicy.Model)
   .Select(t=>{var pose=save.Aggregate.ReadOrdinaryPose(root,t);return new NewConfiguredOrdinaryProximityAcquisition.Candidate(t.Identity.EntityId,t.Generation,player.LifeSequence,t.Identity.MapId,t.Identity.PrototypeId,t.Identity.ModelId,t.Hp>0,NewConfiguredOrdinaryReactionSource.Eligible(t.Identity),pose.X,pose.Z,t.Identity.X,t.Identity.Z);}).ToArray(),
   (x,z,tx,tz)=>catalog.ContainsSegment(p.ClientMapId,x,z,tx,tz));
  if(selected is null)return;
  // Same host gate, no async/callback re-entry: bind only the actual current owned journal.
  // No health, XP, quest or pose mutation occurs at acquisition.
  _=TalkFamilyOwnedJournal;
  if(retaliators.Count!=0||save.Aggregate.Read()!=root||position()!=p||core.Snapshot()!=s)throw new InvalidOperationException("NEW_ordinary_proximity_scope_changed");
  retaliators.Add(selected.Entity,new(selected.Entity,selected.Generation,selected.Life,checked(now+NewConfiguredOrdinaryRetaliationPolicy.Current.FirstDelayMilliseconds),checked(now+OrdinaryChaseTickMilliseconds),true));
 }
}
