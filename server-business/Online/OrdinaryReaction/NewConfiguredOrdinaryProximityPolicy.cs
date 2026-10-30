namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Explicit NEW trusted-server experiment, NOT recovered original hostility or AI.
// Null is disabled. No launcher, client option, persistent target or save schema change.
internal sealed class NewConfiguredOrdinaryProximityPolicy
{
 internal static readonly NewConfiguredOrdinaryProximityPolicy Pilot=new();
 private NewConfiguredOrdinaryProximityPolicy(){}
 internal const string Profile="NEW-ordinary-map3-prototype1183-proximity-pilot-v1";
 internal const uint Map=3,Prototype=1183,Model=4058;
 internal const double Detection=6;
 internal const int ScanMilliseconds=500,RetireBackoffMilliseconds=2000,MaximumSourceCandidates=40;
}

// Pure bounded session-local acquisition gate. Candidates are supplied exclusively by
// the actual owned combat snapshot; this is not a client-facing admission API.
internal sealed class NewConfiguredOrdinaryProximityAcquisition
{
 internal sealed record Scope(long Connection,uint Map,long Epoch,string Instance,long Life);
 internal sealed record Candidate(uint Entity,long Generation,long Life,uint Map,uint Prototype,uint Model,bool Alive,bool SourceEligible,double X,double Z,double HomeX,double HomeZ);
 private Scope? scope;private long last,next;private bool observed;
 private readonly Dictionary<uint,(long Generation,long Life,long Until)> retired=new();
 internal void Reset(){scope=null;last=next=0;observed=false;retired.Clear();}
 private void Clock(long now){if(now<0||observed&&now<last)throw new InvalidOperationException("NEW_ordinary_proximity_clock");last=now;observed=true;}
 internal void Retire(uint entity,long generation,long life,long now)
 {Clock(now);if(!retired.ContainsKey(entity)&&retired.Count>=NewConfiguredOrdinaryProximityPolicy.MaximumSourceCandidates)throw new InvalidOperationException("NEW_ordinary_proximity_retirement_budget");retired[entity]=(generation,life,checked(now+NewConfiguredOrdinaryProximityPolicy.RetireBackoffMilliseconds));}
 internal Candidate? Select(Scope current,long now,bool existingRetaliators,double playerX,double playerZ,Func<IReadOnlyList<Candidate>> readCandidates,Func<double,double,double,double,bool> clearSegment)
 {
  if(scope!=current){Reset();scope=current;}Clock(now);
  if(current.Map!=NewConfiguredOrdinaryProximityPolicy.Map||current.Connection<0||current.Epoch<1||current.Life<1||string.IsNullOrEmpty(current.Instance)||existingRetaliators||now<next)return null;
  next=checked(now+NewConfiguredOrdinaryProximityPolicy.ScanMilliseconds); // no catch-up scanning
  if(!double.IsFinite(playerX)||!double.IsFinite(playerZ))return null;
  var candidates=readCandidates().Where(c=>c.Map==NewConfiguredOrdinaryProximityPolicy.Map&&c.Prototype==NewConfiguredOrdinaryProximityPolicy.Prototype&&c.Model==NewConfiguredOrdinaryProximityPolicy.Model).Take(NewConfiguredOrdinaryProximityPolicy.MaximumSourceCandidates+1).ToArray();
  if(candidates.Length>NewConfiguredOrdinaryProximityPolicy.MaximumSourceCandidates||candidates.Select(c=>c.Entity).Distinct().Count()!=candidates.Length)throw new InvalidOperationException("NEW_ordinary_proximity_source_budget");
  foreach(var c in candidates.OrderBy(c=>DistanceSquared(c.X,c.Z,playerX,playerZ)).ThenBy(c=>c.Entity))
  {
   if(c.Entity==0||c.Generation<1||c.Life!=current.Life||!c.Alive||!c.SourceEligible||!double.IsFinite(c.X)||!double.IsFinite(c.Z)||!double.IsFinite(c.HomeX)||!double.IsFinite(c.HomeZ))continue;
   if(retired.TryGetValue(c.Entity,out var pause)&&pause.Generation==c.Generation&&pause.Life==c.Life&&now<pause.Until)continue;
   double maximum=NewConfiguredOrdinaryProximityPolicy.Detection*NewConfiguredOrdinaryProximityPolicy.Detection;
   if(DistanceSquared(c.X,c.Z,playerX,playerZ)>maximum||DistanceSquared(c.HomeX,c.HomeZ,playerX,playerZ)>maximum||!clearSegment(c.X,c.Z,playerX,playerZ))continue;
   return c; // at most one; the caller binds the existing retaliation/chase entry
  }
  return null;
 }
 static double DistanceSquared(double x,double z,double a,double b){double dx=x-a,dz=z-b;return dx*dx+dz*dz;}
}
