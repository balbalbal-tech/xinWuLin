using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;

// All now/Received/clock values are monotonic milliseconds; Advance seconds is a frame duration.
// NEW display-only replay. Caller first admits the COMPLETE ordinary pose batch and
// health root. Authoritative Rows/hit revisions remain outside this component.
public sealed class NewOrdinaryMonsterSegmentReplay
{
 public const double Speed=2,MaximumSegment=.400001,MaximumQueuedSeconds=.5,StartupSeconds=0;
 public const int MaximumPoints=32;
 public readonly record struct Point(double X,double Y,double Z);
 public readonly record struct View(Point Position,double Heading,bool Moving,int Pending,bool WaitingBaseline);
 readonly record struct Sample(Point Point,double Heading);
 sealed class Track
 {
  internal NewOrdinaryMonsterPoseRow Latest;internal Point Position;internal Queue<Sample> Points=new();
  internal double Wait,Received,DisplayHeading;internal double? FacingOverride;internal bool Started,Waiting,Moved,ReactionPaused;
  internal Track(NewOrdinaryMonsterPoseRow row,double now){Latest=row;Position=P(row);Received=now;DisplayHeading=row.Heading;}
  internal Track Copy()=>new(Latest,Received){Position=Position,Points=new(Points),Wait=Wait,Started=Started,Waiting=Waiting,Moved=Moved,DisplayHeading=DisplayHeading,FacingOverride=FacingOverride,ReactionPaused=ReactionPaused};
 }
 Dictionary<uint,Track> tracks=new();readonly NewOrdinaryMonsterPoseOwner owner;bool invalidated,verifying;
 void NoReentry(){if(verifying)throw new InvalidOperationException("monster_replay_verification_reentry");}
 public NewOrdinaryMonsterSegmentReplay(NewOrdinaryMonsterPoseOwner scope)
 {if(scope is null||scope.Transport is null||scope.LocalGeneration<1||scope.ReceiveGeneration<1||scope.ConnectionGeneration<1||scope.MapEpoch<1||scope.MapId is 0 or >65535||scope.RuntimeMapId!=1_000_000+scope.MapId||string.IsNullOrWhiteSpace(scope.CharacterId)||scope.InstanceId.Length!=32)throw new ArgumentException("monster_replay_scope");owner=scope;}
 long world,combat,pose;string checkpoint="";double clock=-1;bool retired=true;
 static Point P(NewOrdinaryMonsterPoseRow r)=>new(r.X,r.Y,r.Z);
 static bool Finite(Point p)=>double.IsFinite(p.X)&&double.IsFinite(p.Y)&&double.IsFinite(p.Z);
 static bool Straight(Point a,Point b,Point c)
 {double ux=b.X-a.X,uz=b.Z-a.Z,vx=c.X-b.X,vz=c.Z-b.Z;double u=Math.Sqrt(ux*ux+uz*uz),v=Math.Sqrt(vx*vx+vz*vz);return u>1e-9&&v>1e-9&&ux*vx+uz*vz>0&&Math.Abs((ux/u)*(vz/v)-(uz/u)*(vx/v))<=1e-12;}
 static double Distance(Point a,Point b)=>Math.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z));
 static bool Row(NewOrdinaryMonsterPoseOwner o,NewOrdinaryMonsterPoseRow r)=>r.EntityId>0&&r.Generation>0&&r.TargetRevision>0&&r.LifeId==$"{o.InstanceId}:{r.EntityId}:{r.Generation}"&&Finite(P(r))&&double.IsFinite(r.Heading)&&Math.Abs(r.Heading)<=360;
 bool Time(double now)=>double.IsFinite(now)&&now>=0&&now>=clock;
 public bool Retired=>retired;
 public long PoseRevision=>pose;
 // Every newly admitted authoritative full is a baseline, even at the same pose revision.
 // Exact maintenance duplicates are no-ops and never renew a movement lease.
 public bool Full(NewOrdinaryMonsterPoseOwner next,long worldRevision,long combatRevision,string healthCheckpoint,long poseRevision,IReadOnlyList<NewOrdinaryMonsterPoseRow> rows,double now)
 {
  NoReentry();
  if(invalidated||!NewOrdinaryMonsterPoseClientState.SameOwner(owner,next)||!Time(now)||worldRevision<1||combatRevision<0||poseRevision<1||healthCheckpoint.Length!=64||rows.Count>960||rows.Any(r=>r is null||!Row(next,r))||rows.Select(r=>r.EntityId).Distinct().Count()!=rows.Count)return false;
  if(owner is not null&&NewOrdinaryMonsterPoseClientState.SameOwner(owner,next)&&(worldRevision<world||combatRevision<combat||poseRevision<pose))return false;
  bool duplicate=combatRevision==combat&&healthCheckpoint==checkpoint&&poseRevision==pose;
  if(duplicate)
  {
   bool equal=rows.Count==tracks.Count&&rows.All(r=>tracks.TryGetValue(r.EntityId,out var old)&&old.Latest==r);
   if(!equal){Retire();return false;} // Same identity never authorizes changed coordinates/heading/life.
   if(!retired){world=worldRevision;clock=now;return true;}
  }
  var fresh=rows.ToDictionary(r=>r.EntityId,r=>new Track(r,duplicate&&tracks.TryGetValue(r.EntityId,out var old)&&old.Latest==r?old.Received:now));
  world=worldRevision;combat=combatRevision;checkpoint=healthCheckpoint;pose=poseRevision;tracks=fresh;clock=now;retired=false;return true;
 }
 public bool Delta(NewOrdinaryMonsterPoseOwner current,long worldRevision,long combatRevision,string healthCheckpoint,long basePose,long nextPose,IReadOnlyList<NewOrdinaryMonsterPoseRow> rows,double now,Func<Point,Point,bool> verifiedSegment)
 {
  NoReentry();
  if(invalidated||!NewOrdinaryMonsterPoseClientState.SameOwner(owner,current))return false; // stale owner cannot retire new presentation
  if(retired||!Time(now)||worldRevision<world||combatRevision!=combat||healthCheckpoint!=checkpoint||basePose!=pose||nextPose<=basePose||rows.Count is <1 or >32||rows.Any(r=>r is null)||rows.Select(r=>r.EntityId).Distinct().Count()!=rows.Count){Retire();return false;}
  var changes=new Dictionary<uint,Track>();
  foreach(var row in rows)
  {
   if(row is null||!Row(current,row)||!tracks.TryGetValue(row.EntityId,out var old)||row.Generation!=old.Latest.Generation||row.TargetRevision!=old.Latest.TargetRevision){Retire();return false;}
   Point from=P(old.Latest),to=P(row);double distance=Distance(from,to);
   bool valid;try{verifying=true;valid=from.Y==to.Y&&distance<=MaximumSegment&&(distance<=1e-9||verifiedSegment(from,to));}catch{Retire();throw;}finally{verifying=false;}
   if(retired||invalidated)return false; // Retirement from a validation callback wins over this batch.
   if(!valid){Retire();return false;}
   var t=old.Copy();t.ReactionPaused=false;t.Latest=row;t.Received=now;t.FacingOverride=distance<=1e-9?row.Heading:null;
   if(t.Waiting){t.Position=to;t.Points.Clear();t.Waiting=false;t.Started=false;t.Wait=0;}
   else if(distance>1e-9)
   {
    if(!t.Started&&t.Points.Count==0)t.Wait=StartupSeconds;
    t.Points.Enqueue(new(to,row.Heading));double queued=0;var at=t.Position;foreach(var point in t.Points){queued+=Distance(at,point.Point);at=point.Point;}
    // No acceleration, silent catch-up chord or unbounded wait for a remote full.
    // Freeze this frame; NEXT valid point becomes an explicit new baseline.
    if(t.Points.Count>MaximumPoints||queued/Speed>MaximumQueuedSeconds+1e-9){t.Points.Clear();t.Waiting=true;t.Started=false;t.Wait=0;}
   }
   changes[row.EntityId]=t;
  }
  foreach(var pair in changes)tracks[pair.Key]=pair.Value;world=worldRevision;pose=nextPose;clock=now;return true;
 }
 public bool TryView(uint entity,out View view)
 {
  view=default;if(retired||!tracks.TryGetValue(entity,out var t)||t.ReactionPaused)return false;
  double heading=t.FacingOverride??(t.Moved?t.DisplayHeading:t.Points.TryPeek(out var segment)?segment.Heading:t.Latest.Heading);
  view=new(t.Position,heading,!t.Waiting&&(t.Points.Count>0||t.Moved||t.Latest.Moving&&clock-t.Received<NewOrdinaryMonsterPoseClientState.MovingLeaseMilliseconds),t.Points.Count,t.Waiting);return true;
 }
 public void Advance(double seconds,double now)
 {
  NoReentry();
  if(retired)return;if(!double.IsFinite(seconds)||seconds<0||!Time(now)){Retire();return;}clock=now;
  foreach(var t in tracks.Values)
  {
   t.Moved=false;var before=t.Position;
   if(seconds>.5||(t.Latest.Moving||t.Points.Count>0)&&now-t.Received>=NewOrdinaryMonsterPoseClientState.MovingLeaseMilliseconds){t.Points.Clear();t.Waiting=true;t.Started=false;continue;}
   double dt=seconds;if(t.Wait>0){double wait=Math.Min(t.Wait,dt);t.Wait-=wait;dt-=wait;}
   if(dt>0&&t.Points.Count>0)t.Started=true;
   double budget=dt*Speed;
   while(t.Points.Count>0&&budget>1e-9)
   {
    var segment=t.Points.Peek();var next=segment.Point;double d=Distance(t.Position,next);t.DisplayHeading=segment.Heading;
    if(d<=budget+1e-9)
    {
     var from=t.Position;t.Position=next;t.Points.Dequeue();budget=Math.Max(0,budget-d);
     // Collinear samples are not turns. Never spend frame budget across an actual corner.
     if(t.Points.Count==0||!Straight(from,next,t.Points.Peek().Point))budget=0;
    }
    else{double f=budget/d;t.Position=new(t.Position.X+(next.X-t.Position.X)*f,t.Position.Y+(next.Y-t.Position.Y)*f,t.Position.Z+(next.Z-t.Position.Z)*f);budget=0;}
   }
   t.Moved=t.Position!=before;
   if(t.Points.Count==0&&!t.Latest.Moving)t.Started=false;
  }
 }
 // Caller has already admitted and applied this reaction. This narrows only the
 // extra display retirement AFTER the mandatory new-health full baseline.
 // It never renews leases, edits authoritative rows, or revives a retired global root.
 public bool RetireEntity(NewOrdinaryMonsterPoseOwner current,NewConfiguredOrdinaryReaction reaction,NewConfiguredAll31HealthRow hp)
 {
  NoReentry();
  if(invalidated||retired||!NewOrdinaryMonsterPoseClientState.SameOwner(owner,current)||
   reaction.Version!=1||reaction.ConnectionGeneration!=owner.ConnectionGeneration||reaction.MapId!=owner.MapId||reaction.MapEpoch!=owner.MapEpoch||
   reaction.WorldRevision!=world||reaction.CombatRevision!=combat||reaction.Checkpoint!=checkpoint||reaction.CombatInstanceId!=owner.InstanceId||
   reaction.TargetCharacterId!=owner.CharacterId||reaction.ReactionSequence<1||
   !tracks.TryGetValue(reaction.EntityId,out var t)||reaction.EntityId!=hp.EntityId||
   reaction.Generation!=t.Latest.Generation||reaction.Generation!=hp.Generation||
   reaction.TargetRevision!=t.Latest.TargetRevision||reaction.TargetRevision!=hp.TargetRevision||
   hp.LifeId!=t.Latest.LifeId||hp.Hp<=0||reaction.Hp!=hp.Hp)return false;
  t.Points.Clear();t.Waiting=true;t.ReactionPaused=true;t.Started=false;t.Moved=false;t.Wait=0;t.FacingOverride=null;
  return true;
 }
 // Health/root replacement, player death, monster death/life change, re-entry and
 // receive retirement call this BEFORE any further animation/transform consumption.
 public void Invalidate(){invalidated=true;Retire();}
 public void Retire(){retired=true;foreach(var t in tracks.Values){t.Points.Clear();t.Waiting=true;t.Started=false;}}
}
