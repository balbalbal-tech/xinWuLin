using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// NEW single explicitly clicked life, not autoplay target selection or original GS AI.
internal sealed record NewClickAttackOwner(object Transport,int LocalGeneration,int ReceiveGeneration,uint MapId,long MapEpoch,string InstanceId);
internal sealed class NewConfiguredClickAttackIntent
{
 internal const long LifetimeMilliseconds=30000,RepeatIntervalMilliseconds=800; // NEW Core cooldown is 750ms; 800ms is a conservative local repeat interval, not original-game timing.
 internal NewClickAttackOwner? Owner{get;private set;}internal uint EntityId{get;private set;}internal long LifeGeneration{get;private set;}
 internal long PendingSequence{get;private set;}internal long IssuedTargetRevision{get;private set;}internal bool Committed{get;private set;}
 internal int PoseReobservations{get;private set;}internal long ReobserveAfterPose{get;private set;}
 private long started,high;internal int Legs{get;private set;}
 internal bool Active=>Owner is not null;
 internal void Begin(NewClickAttackOwner owner,uint entity,long life,long now)
 {Cancel();if(owner.Transport is null||owner.LocalGeneration<1||owner.ReceiveGeneration<1||owner.MapId==0||owner.MapEpoch<1||owner.InstanceId.Length!=32||entity==0||life<1||now<0)throw new ArgumentException("click_attack_owner");Owner=owner;EntityId=entity;LifeGeneration=life;started=high=now;}
 internal bool Validate(NewClickAttackOwner? owner,long life,bool alive,long now)
 {if(!Active)return false;if(now<high||now-started>LifetimeMilliseconds||owner is null||!Same(Owner!,owner)||life!=LifeGeneration||!alive){Cancel();return false;}high=now;return true;}
 internal bool AddLeg(){if(!Active||++Legs>16){Cancel();return false;}return true;}
 internal void Issued(long sequence,long revision){if(!Active||PendingSequence!=0||ReobserveAfterPose!=0||sequence<=0||revision<=0)throw new InvalidOperationException("click_attack_pending");PendingSequence=sequence;IssuedTargetRevision=revision;Committed=false;}
 internal void Result(long sequence,bool committed){if(!Active||PendingSequence!=sequence)return;if(!committed){Cancel();return;}Committed=true;}
 internal bool AwaitingCompleteHealth(long revision,bool ready)
 {if(PendingSequence==0)return false;if(!Committed||!ready||revision<=IssuedTargetRevision)return true;PendingSequence=0;Committed=false;return false;}
 // Only an already authenticated, exact non-commit reply may call this. Keep the original intent lifetime.
 internal static bool CanReobservePoseReply(NewClickAttackOwner? captured,NewClickAttackOwner? current,NewConfiguredAll31Attack? request,NewConfiguredAll31AttackResult result,long? currentWorld,uint entity,long generation,NewConfiguredAll31HealthRow? life)
 =>captured is not null&&current is not null&&request is not null&&Same(captured,current)&&result.Version==1&&
   result.Code=="Rejected:runtime_pose"&&request.Version==1&&request.RequestSequence>0&&request.MapId==captured.MapId&&request.MapEpoch==captured.MapEpoch&&request.RuntimePoseRevision is >0&&result.RequestSequence==request.RequestSequence&&
   result.MapId==request.MapId&&result.MapEpoch==request.MapEpoch&&result.WorldRevision==request.WorldRevision&&currentWorld==request.WorldRevision&&
   result.CombatInstanceId==captured.InstanceId&&request.EntityId==entity&&request.Generation==generation&&
   life is not null&&life.EntityId==entity&&life.Generation==generation&&life.LifeId==$"{captured.InstanceId}:{entity}:{generation}"&&life.TargetRevision==request.TargetRevision&&life.Hp>0;
 internal bool ReobserveRejectedPose(long sequence,long issuedPose)
 {if(!Active||PendingSequence!=sequence||sequence<=0||issuedPose<=0||Committed||PoseReobservations>=2)return false;PoseReobservations++;ReobserveAfterPose=issuedPose;PendingSequence=0;return true;}
 internal bool AwaitingNewPose(long? admittedPose)
 {if(ReobserveAfterPose==0)return false;if(admittedPose is null||admittedPose<=ReobserveAfterPose)return true;ReobserveAfterPose=0;return false;}
 internal void Cancel(){Owner=null;EntityId=0;LifeGeneration=PendingSequence=IssuedTargetRevision=0;Committed=false;Legs=0;PoseReobservations=0;ReobserveAfterPose=0;}
 private static bool Same(NewClickAttackOwner a,NewClickAttackOwner b)=>ReferenceEquals(a.Transport,b.Transport)&&a.LocalGeneration==b.LocalGeneration&&a.ReceiveGeneration==b.ReceiveGeneration&&a.MapId==b.MapId&&a.MapEpoch==b.MapEpoch&&a.InstanceId==b.InstanceId;
}
