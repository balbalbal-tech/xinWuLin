using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;
// NEW client UX only. The ordinary Move server remains the sole path/Visit authority.
internal sealed class NewConfiguredGuideDestinationPlan
{
 internal const double MaximumPathDistance=256;
 internal const int MaximumCorners=4096;
 internal NewGuide1206BindingInput Binding{get;}
 internal NewGuide1206Target Target{get;}
 internal NewConfiguredWorldPosition Start{get;}
 internal double PathDistance{get;}
 internal int PathCorners{get;}
 private NewConfiguredGuideDestinationPlan(NewGuide1206BindingInput binding,NewGuide1206Target target,NewConfiguredWorldPosition start,double distance,int corners)
 {Binding=binding;Target=target;Start=start;PathDistance=distance;PathCorners=corners;}
 internal static bool TryCreate(NavigationMesh? native,NewGuide1206BindingInput? binding,NewConfiguredWorldPosition start,out NewConfiguredGuideDestinationPlan? plan)
 {
  plan=null;if(native is null||!native.IsNative||binding is null||binding.GuideDefinitions.Length!=1||binding.GuideDefinitions[0].QuestId!=1206||!ValidPosition(start))return false;
  var target=binding.GuideDefinitions[0].Target;
  if(start.ClientMapId!=target.MapId||!double.IsFinite(target.X)||!double.IsFinite(target.Z)||target.Y!=0)return false;
  // Do not snap or round the source endpoint. Reject if the native representation cannot express it exactly.
  var to=new Vec3((float)target.X,0,(float)target.Z);var from=new Vec3((float)start.X,0,(float)start.Z);
  if(!from.IsFinite||!to.IsFinite||(double)to.X!=target.X||(double)to.Z!=target.Z||!native.Contains(from.X,from.Z)||!native.Contains(to.X,to.Z))return false;
  if(start.X==target.X&&start.Z==target.Z)return false; // no synthetic movement/arrival at an already-current endpoint
  var path=native.FindPath(from,to);if(path is null||path.Count is 0 or >MaximumCorners)return false;
  double distance=0;var anchor=from;
  foreach(var corner in path)
  {if(!corner.IsFinite||!native.ContainsSegment(anchor,corner))return false;double dx=(double)corner.X-anchor.X,dz=(double)corner.Z-anchor.Z;distance+=Math.Sqrt(dx*dx+dz*dz);if(!double.IsFinite(distance)||distance>MaximumPathDistance)return false;anchor=corner;}
  if(anchor.X!=to.X||anchor.Z!=to.Z)return false;
  plan=new(binding,target,start,distance,path.Count);return true;
 }
 internal static bool ValidPosition(NewConfiguredWorldPosition? p)=>p is not null&&p.ClientMapId>0&&p.RuntimeMapId==(long)p.ClientMapId+1_000_000&&p.MapEpoch>0&&p.Revision>0&&double.IsFinite(p.X)&&double.IsFinite(p.Z);
}
