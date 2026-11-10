namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Explicit NEW temporary gameplay. Returns only a candidate direct step: the host must
// resolve it against authoritative navigation, then atomically commit the durable pose.
internal static class NewConfiguredOrdinaryChasePolicy
{
 internal const int TickMilliseconds=200;
 internal const double Speed=2,StopRange=1.2,Leash=12;
 internal sealed record Step(double X,double Z,double Heading,bool Moving,bool Retire,bool NeedsNavigation);
 internal static Step Next(double x,double z,double heading,double playerX,double playerZ,double homeX,double homeZ)
 {
  var stopped=new Step(x,z,heading,false,true,false);
  if(!double.IsFinite(x)||!double.IsFinite(z)||!double.IsFinite(heading)||!double.IsFinite(playerX)||!double.IsFinite(playerZ)||!double.IsFinite(homeX)||!double.IsFinite(homeZ))return stopped;
  double leashX=playerX-homeX,leashZ=playerZ-homeZ;
  if(leashX*leashX+leashZ*leashZ>Leash*Leash)return stopped;
  double dx=playerX-x,dz=playerZ-z,d=Math.Sqrt(dx*dx+dz*dz);
  if(!double.IsFinite(d))return stopped;
  // NEW: a live retained target still faces its owner inside stop range, without sliding.
  // Coincident points have no direction; keep the last authoritative heading.
  if(d<=StopRange)return stopped with{Retire=false,Heading=d>1e-9?Math.Atan2(dx,dz)*180/Math.PI:heading};
  double distance=Math.Min(Speed*TickMilliseconds/1000d,d-StopRange);
  double nextX=x+dx/d*distance,nextZ=z+dz/d*distance;
  leashX=nextX-homeX;leashZ=nextZ-homeZ;
  if(leashX*leashX+leashZ*leashZ>Leash*Leash)return stopped;
  return new(nextX,nextZ,Math.Atan2(dx,dz)*180/Math.PI,d-distance>StopRange+1e-9,false,true);
 }
}
