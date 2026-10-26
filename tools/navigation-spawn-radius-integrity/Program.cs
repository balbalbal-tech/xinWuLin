using System.Text.Json;using Jianxia2.Shared;
using var doc=JsonDocument.Parse("""
{"kind":"unity-native-navmesh-v16","vertices":[0,0,4,0,4,4,0,4,8,0,8,4,12,0,12,4,16,0,16,4],"polygons":[{"vertices":[0,1,2,3]},{"vertices":[1,4,5,2]},{"vertices":[4,6,7,5]},{"vertices":[6,8,9,7]}],"portals":[[0,1,4,0,4,4],[1,2,8,0,8,4],[2,3,12,0,12,4]]}
""");
var nav=NavigationMesh.FromJson(doc.RootElement);var origin=new Vec3(2,0,2);int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
void Invalid(float min,float max,string param){try{nav.SampleSpawnPoints(origin,2,min,max);}catch(ArgumentOutOfRangeException e){Check(e.ParamName==param,"parameter priority");return;}throw new Exception("missing radius rejection");}
var wide=nav.SampleSpawnPoints(origin,10,0,100);Check(wide.SequenceEqual(new[]{new Vec3(2,0,2),new Vec3(6,0,2),new Vec3(10,0,2),new Vec3(14,0,2)}),"legacy wide output exact");
var bounded=nav.SampleSpawnPoints(origin,10,4,8);Check(bounded.SequenceEqual(new[]{new Vec3(6,0,2),new Vec3(10,0,2)}),"both boundaries inclusive");
Check(nav.SampleSpawnPoints(origin,10,0,0).SequenceEqual(new[]{origin}),"zero radius");
Check(nav.SampleSpawnPoints(origin,10,1,3).Count==0,"no feasible candidate empty");
Check(nav.SampleSpawnPoints(origin,1,0,100).SequenceEqual(new[]{origin}),"count bound");
Check(nav.SampleSpawnPoints(origin,1000,0,100).SequenceEqual(wide),"1000 bounded request");
Check(nav.SampleSpawnPoints(origin,0,float.NaN,float.NaN).Count==0,"zero no-op");
Check(nav.SampleSpawnPoints(origin,-1,-1,-2).Count==0,"negative count legacy no-op");
try{nav.SampleSpawnPoints(origin,1001,float.NaN,-1);throw new Exception("missing count rejection");}catch(ArgumentOutOfRangeException e){Check(e.ParamName=="count","count priority unchanged");}
foreach(float f in new[]{float.NaN,float.PositiveInfinity,float.NegativeInfinity,-1f})Invalid(f,100,"minDistance");
foreach(float f in new[]{float.NaN,float.PositiveInfinity,float.NegativeInfinity,-1f})Invalid(0,f,"maxDistance");
Invalid(8,4,"maxDistance");
Check(nav.SampleSpawnPoints(origin,10,0,float.MaxValue).SequenceEqual(wide),"finite floatMax does not overflow squared float");
Check(nav.SampleSpawnPoints(origin,10,float.MaxValue,float.MaxValue).Count==0,"large finite lower radius excludes all");
Check(nav.SampleSpawnPoints(new(99999,0,99999),10,0,100).Count==0,"outside source component empty");
foreach(var p in bounded){double dx=(double)p.X-origin.X,dz=(double)p.Z-origin.Z,d=Math.Sqrt(dx*dx+dz*dz);Check(d>=4&&d<=8,"all returned inside annulus");}
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,productionCallersObserved=0,engineExecuted=false,scope="API radius contract only; no observed player defect claimed"}));
