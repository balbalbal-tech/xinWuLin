using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

public sealed partial class NewConfiguredManualLevelCombatSession
{
 readonly NewConfiguredOrdinaryProximityAcquisition ordinaryProximity=new();
 void TryAcquireOrdinaryProximity(long now)
 {
  if(save.OrdinaryProximityPolicy is null)return;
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
