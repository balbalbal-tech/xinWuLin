namespace Jianxia2.BusinessHost.ConfiguredWorld;

// NEW session-local bounded return; caller restricts automatic/manual-hit eligibility and lifecycle.
// Geometry is only proposed here; the existing Host/store must validate and commit each step.
internal sealed class NewConfiguredOrdinaryReturnRoute
{
 internal const int TickMilliseconds=200,DeadlineMilliseconds=30000,MaximumCorners=64;
 internal const double Speed=2,MaximumLength=48,HomeTolerance=.0001,Leash=12;
 internal readonly record struct Scope(long Connection,uint Map,long Epoch,string Instance,uint Entity,long Generation,long PlayerLife);
 internal readonly record struct Point(double X,double Z);
 internal enum End {None,Arrived,Rejected}
 internal readonly record struct Step(double X,double Z,double Heading,bool Moving,bool NeedsNavigation,End Terminal);
 readonly Scope owner;readonly double homeX,homeZ;readonly long deadline;
 Point[]? route;int corner;double expectedX,expectedZ;bool hasExpected,ended;long last,next;
 internal NewConfiguredOrdinaryReturnRoute(Scope owner,double homeX,double homeZ,long now)
 {this.owner=owner;this.homeX=homeX;this.homeZ=homeZ;last=now;next=now;deadline=checked(now+DeadlineMilliseconds);}
 static double Distance(double x,double z,double tx,double tz)=>Math.Sqrt((x-tx)*(x-tx)+(z-tz)*(z-tz));
 internal Step Next(Scope current,long now,double x,double z,double heading,
  Func<double,double,double,double,bool> segment,Func<double,double,double,double,IReadOnlyList<Point>?> find)
 {
  Step Stop(End end){if(end!=End.None)ended=true;return new(x,z,heading,false,false,end);}
  if(ended||current!=owner||now<0||now<last||now>=deadline||!double.IsFinite(x)||!double.IsFinite(z)||!double.IsFinite(heading)||!double.IsFinite(homeX)||!double.IsFinite(homeZ))return Stop(End.Rejected);
  last=now;if(now<next)return new(x,z,heading,hasExpected,false,End.None);next=checked(now+TickMilliseconds);
  if(hasExpected&&Distance(x,z,expectedX,expectedZ)>HomeTolerance)return Stop(End.Rejected);
  if(Distance(x,z,homeX,homeZ)<=HomeTolerance)return Stop(End.Arrived);
  if(Distance(x,z,homeX,homeZ)>Leash+HomeTolerance)return Stop(End.Rejected);
  if(route is null)
  {
   var proposed=segment(x,z,homeX,homeZ)?new[]{new Point(homeX,homeZ)}:find(x,z,homeX,homeZ);
   if(proposed is null||proposed.Count is <1 or >MaximumCorners)return Stop(End.Rejected);
   double length=0,px=x,pz=z;
   foreach(var p in proposed)
   {
    if(!double.IsFinite(p.X)||!double.IsFinite(p.Z)||Distance(p.X,p.Z,homeX,homeZ)>Leash+HomeTolerance||!segment(px,pz,p.X,p.Z))return Stop(End.Rejected);
    length+=Distance(px,pz,p.X,p.Z);if(length>MaximumLength)return Stop(End.Rejected);px=p.X;pz=p.Z;
   }
   if(Distance(px,pz,homeX,homeZ)>HomeTolerance)return Stop(End.Rejected);
   route=proposed.ToArray();
  }
  while(corner<route.Length&&Distance(x,z,route[corner].X,route[corner].Z)<=HomeTolerance)corner++;
  if(corner==route.Length)return Stop(Distance(x,z,homeX,homeZ)<=HomeTolerance?End.Arrived:End.Rejected);
  var target=route[corner];double dx=target.X-x,dz=target.Z-z,d=Distance(x,z,target.X,target.Z),advance=Math.Min(Speed*TickMilliseconds/1000d,d);
  double nx=x+dx/d*advance,nz=z+dz/d*advance;
  if(!segment(x,z,nx,nz)||Distance(nx,nz,homeX,homeZ)>Leash+HomeTolerance)return Stop(End.Rejected);
  expectedX=nx;expectedZ=nz;hasExpected=true;
  bool arrived=Distance(nx,nz,homeX,homeZ)<=HomeTolerance;if(arrived)ended=true;
  return new(nx,nz,Math.Atan2(dx,dz)*180/Math.PI,!arrived,true,arrived?End.Arrived:End.None);
 }
}
