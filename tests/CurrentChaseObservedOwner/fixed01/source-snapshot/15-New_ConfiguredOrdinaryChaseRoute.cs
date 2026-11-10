namespace Jianxia2.BusinessHost.ConfiguredWorld;

// NEW bounded detour cache. Navigation only proposes geometry; Session still resolves and
// commits each individual step through the existing authenticated durable pose path.
internal sealed class NewConfiguredOrdinaryChaseRoute
{
 internal const int MaximumCorners=64,ReplanMilliseconds=1000;
 internal const double MaximumLength=48,GoalTolerance=.5;
 internal readonly record struct Scope(uint Map,long Epoch,string Instance,uint Entity,long Generation,long PlayerLife);
 internal readonly record struct Point(double X,double Z);
 Scope? owner;Point[]? route;int corner;double goalX,goalZ,expectedX,expectedZ;long nextPlan;
 internal void Reset(){owner=null;route=null;corner=0;nextPlan=0;}
 void ForgetRoute(){route=null;corner=0;}
 static double Distance(double x,double z,double a,double b)=>Math.Sqrt((x-a)*(x-a)+(z-b)*(z-b));
 internal NewConfiguredOrdinaryChasePolicy.Step Next(Scope scope,long now,double x,double z,double heading,
  double playerX,double playerZ,double homeX,double homeZ,
  Func<double,double,double,double,bool> segment,
  Func<double,double,double,double,IReadOnlyList<Point>?> find)
 {
  var direct=NewConfiguredOrdinaryChasePolicy.Next(x,z,heading,playerX,playerZ,homeX,homeZ);
  if(owner!=scope){Reset();owner=scope;}
  if(direct.Retire){ForgetRoute();return direct;}
  // Euclidean closeness behind a wall is not contact. The damage path independently retains LOS.
  bool close=Distance(x,z,playerX,playerZ)<=NewConfiguredOrdinaryChasePolicy.StopRange+1e-9;
  if(close&&segment(x,z,playerX,playerZ)){ForgetRoute();return direct with{X=x,Z=z,Moving=false,NeedsNavigation=false};}
  if(route is not null&&(Distance(playerX,playerZ,goalX,goalZ)>GoalTolerance||Distance(x,z,expectedX,expectedZ)>1e-6))ForgetRoute();
  // NEW: a complete authoritative clear segment supersedes a cached detour.
  // Keep nextPlan: losing visibility again must not buy another navigation query.
  if(route is not null&&!close&&segment(x,z,playerX,playerZ)){ForgetRoute();return direct;}
  if(route is null)
  {
   if(!close&&segment(x,z,direct.X,direct.Z))return direct;
   if(now<nextPlan)return direct with{X=x,Z=z,Heading=heading,Moving=false,Retire=false,NeedsNavigation=false};
   nextPlan=checked(now+ReplanMilliseconds);
   var path=find(x,z,playerX,playerZ);
   if(path is null||path.Count is <1 or >MaximumCorners)return direct with{X=x,Z=z,Heading=heading,Moving=false,Retire=true,NeedsNavigation=false};
   double length=0,px=x,pz=z;
   foreach(var point in path)
   {
    if(!double.IsFinite(point.X)||!double.IsFinite(point.Z)||Distance(point.X,point.Z,homeX,homeZ)>NewConfiguredOrdinaryChasePolicy.Leash||!segment(px,pz,point.X,point.Z))
     return direct with{X=x,Z=z,Heading=heading,Moving=false,Retire=true,NeedsNavigation=false};
    length+=Distance(px,pz,point.X,point.Z);if(length>MaximumLength)return direct with{X=x,Z=z,Heading=heading,Moving=false,Retire=true,NeedsNavigation=false};
    px=point.X;pz=point.Z;
   }
   if(Distance(px,pz,playerX,playerZ)>.01)return direct with{X=x,Z=z,Heading=heading,Moving=false,Retire=true,NeedsNavigation=false};
   route=path.ToArray();corner=0;goalX=playerX;goalZ=playerZ;
  }
  while(corner<route.Length&&Distance(x,z,route[corner].X,route[corner].Z)<=1e-6)corner++;
  if(corner==route.Length){ForgetRoute();return direct with{X=x,Z=z,Heading=heading,Moving=false,Retire=false,NeedsNavigation=false};}
  var next=route[corner];double dx=next.X-x,dz=next.Z-z,d=Math.Sqrt(dx*dx+dz*dz);
  double advance=Math.Min(NewConfiguredOrdinaryChasePolicy.Speed*NewConfiguredOrdinaryChasePolicy.TickMilliseconds/1000d,d);
  // Deliberately never spend a remaining tick budget past this corner: that would cut a wall.
  double ux=dx/d,uz=dz/d,rx=x-playerX,rz=z-playerZ;
  double radius=NewConfiguredOrdinaryChasePolicy.StopRange,c=rx*rx+rz*rz-radius*radius;
  if(c>0)
  {
   double b=2*(rx*ux+rz*uz),disc=b*b-4*c;
   if(disc>=0)
   {
    double contact=(-b-Math.Sqrt(disc))/2;
    if(contact>=0&&contact<=advance&&segment(x+ux*contact,z+uz*contact,playerX,playerZ))advance=contact;
   }
  }
  double nx=x+ux*advance,nz=z+uz*advance;
  if(Distance(nx,nz,homeX,homeZ)>NewConfiguredOrdinaryChasePolicy.Leash||!segment(x,z,nx,nz))
  {ForgetRoute();return direct with{X=x,Z=z,Heading=heading,Moving=false,Retire=true,NeedsNavigation=false};}
  expectedX=nx;expectedZ=nz;
  bool moving=Distance(nx,nz,playerX,playerZ)>NewConfiguredOrdinaryChasePolicy.StopRange+1e-9||!segment(nx,nz,playerX,playerZ);
  return new(nx,nz,Math.Atan2(dx,dz)*180/Math.PI,moving,false,true);
 }
}
