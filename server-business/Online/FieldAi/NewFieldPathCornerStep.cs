namespace Jianxia2.BusinessHost.ConfiguredWorld;

// NEW bounded corner pacing. The caller first validates the COMPLETE authoritative
// route/leash, and still checks the final segment. Unused budget is never carried over.
internal static class NewFieldPathCornerStep
{
 internal static bool TryStep(double startX,double startZ,IEnumerable<(double X,double Z)> route,double budget,
  Func<double,double,bool> directlyReachable,out double x,out double z)
 {
  x=startX;z=startZ;
  if(!double.IsFinite(startX)||!double.IsFinite(startZ)||!double.IsFinite(budget)||budget<0||route is null||directlyReachable is null)return false;
  foreach(var p in route)
  {
   if(!double.IsFinite(p.X)||!double.IsFinite(p.Z))return false;
   double dx=p.X-x,dz=p.Z-z,distance=Math.Sqrt(dx*dx+dz*dz);
   if(!double.IsFinite(distance))return false;
   if(distance==0)continue;
   bool reaches=distance<=budget;
   double nx=reaches?p.X:x+dx*budget/distance,nz=reaches?p.Z:z+dz*budget/distance;
   // If crossing this corner would cut an obstacle, keep the previous safe waypoint
   // instead of rejecting all progress. No speculative coordinate is ever committed.
   if(!directlyReachable(nx,nz))return x!=startX||z!=startZ;
   x=nx;z=nz;
   if(!reaches)return true;
   budget-=distance;
  }
  return true;
 }
}
