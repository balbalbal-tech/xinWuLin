using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;
public partial class MapLoader
{
 // NEW approach endpoint only. Core Range1.5 remains server authority; margin0.3 is local UX.
 internal bool TryConfiguredClickAttackPath(NewConfiguredWorldPosition position,double targetX,double targetZ,out double goalX,out double goalZ)
 {
  goalX=goalZ=0;if(UsesExperimentalPointRoad||_navigation is null||!_navigation.IsNative||!double.IsFinite(targetX)||!double.IsFinite(targetZ))return false;
  var from=new Vec3((float)position.X,0,(float)position.Z);var target=new Vec3((float)targetX,0,(float)targetZ);
  if(!from.IsFinite||!target.IsFinite||!_navigation.Contains(from.X,from.Z)||!_navigation.Contains(target.X,target.Z))return false;
  var towards=_navigation.FindPath(from,target);if(towards is null||towards.Count is 0 or >4096)return false;
  var prior=from;for(int i=towards.Count-1;i>=0;i--)if(Distance(towards[i],target)>.0001){prior=towards[i];break;}
  double dx=prior.X-target.X,dz=prior.Z-target.Z,length=Math.Sqrt(dx*dx+dz*dz);if(length<.0001)return false;dx/=length;dz/=length;
  for(int i=0;i<16;i++)
  {
   int step=i==0?0:((i+1)/2)*(i%2==1?1:-1);double angle=step*Math.PI/8,c=Math.Cos(angle),s=Math.Sin(angle);
   var goal=new Vec3((float)(targetX+1.2*(dx*c-dz*s)),0,(float)(targetZ+1.2*(dx*s+dz*c)));
   if(!goal.IsFinite||!_navigation.Contains(goal.X,goal.Z)||!_navigation.ContainsSegment(goal,target))continue;
   var path=_navigation.FindPath(from,goal);if(path is null||path.Count is 0 or >4096)continue;double distance=0;var anchor=from;bool valid=true;
   foreach(var corner in path){if(!corner.IsFinite||!_navigation.ContainsSegment(anchor,corner)){valid=false;break;}distance+=Distance(anchor,corner);if(!double.IsFinite(distance)||distance>128){valid=false;break;}anchor=corner;}
   if(!valid||Distance(anchor,goal)>.0001)continue;goalX=goal.X;goalZ=goal.Z;return true;
  }
  return false;
  static double Distance(Vec3 a,Vec3 b){double dx=a.X-b.X,dz=a.Z-b.Z;return Math.Sqrt(dx*dx+dz*dz);}
 }
}
