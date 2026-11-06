namespace XinWuLin.GenericNewQuest;
// NEW server rule. Original client source establishes Guide+3D1.5 admission only;
// original GS363 completion authority is NOT recovered. No wire decoder may
// implement this interface or create the opaque capability below.
public sealed record GuideSourceTarget(uint LandmarkId,uint MapId,uint MapType,string SourceIdentity,double X,double Y,double Z);
public sealed record GuideRootObservation(WorldContext World,long StoreRevision,string AggregateSha256,double X,double Y,double Z);
public interface IGuideRootProofAuthority
{
 // Must read real current Store lease/root/pose under the actual serialized owner gate.
 GuideRootObservation ReadCurrent();
 // Must prove this exact source/instance is ACTIVE in that root, with its actual
 // prerequisite receipt; caller strings are not evidence. Check source target too.
 void RequireActiveInstance(GuideRootObservation root,uint quest,string instance,string source,GuideSourceTarget target);
 // Must check THIS transaction's directly preceding root and source-bound instance.
 // A match in any earlier root, self-hash, or client position is insufficient.
 void RequireDirectPreviousRoot(GuideRootObservation expected);
}
public sealed class GuideVisitCapability
{
 internal readonly Guid Owner;internal readonly uint QuestId;internal readonly string InstanceId,QuestSourceIdentity;
 internal readonly GuideSourceTarget Target;internal readonly GuideRootObservation Observation;internal readonly long Expires;
 internal bool Used;
 internal GuideVisitCapability(Guid owner,uint quest,string instance,string source,GuideSourceTarget target,GuideRootObservation observation,long expires)
 {Owner=owner;QuestId=quest;InstanceId=instance;QuestSourceIdentity=source;Target=target;Observation=observation;Expires=expires;}
}
// Called only by the future six QuestEngine / actual Store adapter. It does not
// mutate progress or XP and cannot serve as a substitute for the durable root tx.
internal sealed class GuideVisitProofScope
{
 private readonly Guid owner=Guid.NewGuid();private readonly IGuideRootProofAuthority authority;private readonly IMonotonicClock clock;
 private GuideVisitCapability? pending;private long lastClock;private bool entered,retired;
 internal GuideVisitProofScope(IGuideRootProofAuthority authority,IMonotonicClock clock)
 {this.authority=authority??throw new ArgumentNullException(nameof(authority));this.clock=clock??throw new ArgumentNullException(nameof(clock));}
 private static InvalidOperationException Bad(string why)=>new("new_guide_visit_"+why);
 private static bool Hex(string x)=>x is{Length:64}&&x.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 private static void RequireShape(uint quest,string instance,string source,GuideSourceTarget t,GuideRootObservation o)
 {
  if(quest==0||string.IsNullOrWhiteSpace(instance)||!Hex(source)||t.LandmarkId==0||t.MapId==0||t.MapType!=1||!Hex(t.SourceIdentity)||!double.IsFinite(t.X)||!double.IsFinite(t.Y)||!double.IsFinite(t.Z)||o.StoreRevision<0||!Hex(o.AggregateSha256)||o.World is null||string.IsNullOrWhiteSpace(o.World.CharacterId)||o.World.Connection<=0||o.World.Epoch<=0||o.World.PoseRevision<0||!o.World.Alive||o.World.MapId!=t.MapId||!double.IsFinite(o.X)||!double.IsFinite(o.Y)||!double.IsFinite(o.Z))throw Bad("server_source_root_shape");
  double dx=o.X-t.X,dy=o.Y-t.Y,dz=o.Z-t.Z;if(dx*dx+dy*dy+dz*dz>2.25)throw Bad("server_3d_contact");
 }
 private long Now(){long n=clock.Milliseconds;if(n<0||n<lastClock)throw Bad("clock_regression");lastClock=n;return n;}
 private void Enter(){if(entered)throw Bad("callback_reentry");if(retired)throw Bad("retired");entered=true;}
 private void Clear(){if(pending is not null)pending.Used=true;pending=null;}
 internal GuideVisitCapability Prepare(uint quest,string exactAcceptedInstance,string questSourceIdentity,GuideSourceTarget sourceTarget)
 {
  Enter();try{Clear();var o=authority.ReadCurrent();RequireShape(quest,exactAcceptedInstance,questSourceIdentity,sourceTarget,o);authority.RequireActiveInstance(o,quest,exactAcceptedInstance,questSourceIdentity,sourceTarget);authority.RequireDirectPreviousRoot(o);if(authority.ReadCurrent()!=o)throw Bad("authority_changed_root");
   return pending=new(owner,quest,exactAcceptedInstance,questSourceIdentity,sourceTarget,o,checked(Now()+10000));}
  catch{Clear();throw;}finally{entered=false;}
 }
 internal GuideRootObservation Consume(GuideVisitCapability exact,uint quest,string exactAcceptedInstance,string questSourceIdentity,GuideSourceTarget sourceTarget)
 {
  Enter();try{var cap=pending;pending=null;if(cap is null||!ReferenceEquals(cap,exact)||cap.Owner!=owner||cap.Used)throw Bad("single_use");cap.Used=true;
   if(cap.QuestId!=quest||cap.InstanceId!=exactAcceptedInstance||cap.QuestSourceIdentity!=questSourceIdentity||cap.Target!=sourceTarget||Now()>=cap.Expires)throw Bad("source_instance_or_expiry");
   var o=authority.ReadCurrent();RequireShape(quest,exactAcceptedInstance,questSourceIdentity,sourceTarget,o);if(o!=cap.Observation)throw Bad("exact_before_root_pose");authority.RequireActiveInstance(o,quest,exactAcceptedInstance,questSourceIdentity,sourceTarget);authority.RequireDirectPreviousRoot(o);if(authority.ReadCurrent()!=o)throw Bad("authority_changed_root");if(Now()>=cap.Expires)throw Bad("expired_during_authority");return o;}
  finally{entered=false;}
 }
 // Temporal recheck only after Consume; it does not grant root or instance authority.
 internal void RecheckConsumedDeadline(GuideVisitCapability exact)
 {
  Enter();try{if(exact is null||exact.Owner!=owner||!exact.Used||pending is not null)throw Bad("commit_capability");if(Now()>=exact.Expires)throw Bad("expired_before_journal");}
  finally{entered=false;}
 }
 internal void Cancel(){Enter();try{Clear();}finally{entered=false;}}
 internal void Retire(){if(entered)throw Bad("callback_reentry");Clear();retired=true;}
}
