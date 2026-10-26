using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Experimental.SourceRoad;
using Jianxia2.Experimental.Map168;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.World;
string root=Path.GetFullPath(args[0]),task=Path.Combine(root,"experimental-road170-profile-integration-20261026");
string old=Path.Combine(root,"experimental-road-profile-integration-20261026"),newNav=Path.Combine(root,"map170-road-navigation-20261026");
var passed=new List<string>();var failed=new List<string>();
void Test(string n,Action a){try{a();passed.Add(n);Console.WriteLine("PASS "+n);}catch(Exception e){failed.Add(n+":"+e);Console.WriteLine("FAIL "+n+":"+e.Message);}}
void Need(bool b){if(!b)throw new Exception("assertion");}
void Reject(Action a){try{a();}catch(Exception e)when(e is InvalidDataException or JsonException or NotSupportedException or ArgumentException or KeyNotFoundException){return;}throw new Exception("did not reject");}
string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
byte[] b168=File.ReadAllBytes(Path.Combine(old,"overlay/client/assets/maps/10168_yanzhixiaozhu/NEW-navigation168.json")),b170=File.ReadAllBytes(Path.Combine(newNav,"NEW-navigation170.json"));
var n168=NewRegisteredRoadNavigation.LoadRegisteredCandidate(168,b168.AsMemory());var n170=NewRegisteredRoadNavigation.LoadRegisteredCandidate(170,b170.AsMemory());var old168=NewSourceRoadNavigation.LoadMap168Candidate(b168.AsMemory());
Test("frozen candidate byte pins",()=>{Need(Sha(b168)=="72967e5e054038c9014404e92edd84a25c587f261c948d411ad743b9784e0dc9");Need(Sha(b170)=="0c071e687c821ecfa1f5393ae0e43490e0e97ff26a0e8ba3afbdc1baf3004383");});
Test("registry scope exactly168and170 not runtime admission",()=>{Need(SourceRoadRegistry.RegisteredMapIds.Order().SequenceEqual(new[]{168,170}));Need(!n170.IsOriginalNativeNavMesh&&n170.ProductionAdmission=="pending-root-render-and-complete-server-client-validation");Reject(()=>SourceRoadRegistry.Require(169));});
Test("old168 loader rejects170",()=>Reject(()=>NewSourceRoadNavigation.LoadMap168Candidate(b170.AsMemory())));
Test("crossed registry expected-map rejects",()=>{Reject(()=>NewRegisteredRoadNavigation.LoadRegisteredCandidate(168,b170.AsMemory()));Reject(()=>NewRegisteredRoadNavigation.LoadRegisteredCandidate(170,b168.AsMemory()));});
Test("current168 launch parser does not silently add170 mode",()=>Reject(()=>NewConfiguredWorldNavigationUseParser.Parse("NEW-map168-map170-point-agent-isolated-test-v1")));
Test("current168 selection refuses170 row",()=>{var config=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(File.ReadAllBytes(Path.Combine(old,"overlay/config/configured-world/maps.NEW168.v1.json")),NewConfiguredWorldContract.Json)!;var e=config.Maps.Single(m=>m.ClientMapId==168).ExperimentalNavigation!;var row=config.Maps.Single(m=>m.ClientMapId==170) with{ExperimentalNavigation=e};Reject(()=>NewConfiguredWorldNavigationPolicy.ValidateSelection(row,config.Profile,config.UnityRevision));});
Test("point agent positive radius and height remain unsupported",()=>{Reject(()=>n170.Contains(n170.EntryCandidate.X,n170.EntryCandidate.Z,.5));Reject(()=>n170.Contains(n170.EntryCandidate.X,n170.EntryCandidate.Z,0,true));Need(!n170.Contains(double.NaN,0));});
IEnumerable<(double X,double Z)> Targets(byte[] bytes)
{
 using var d=JsonDocument.Parse(bytes);var v=d.RootElement.GetProperty("geometry").GetProperty("verticesUnityXYZ");var t=d.RootElement.GetProperty("geometry").GetProperty("triangleIndices");
 var list=new List<(double,double)>();for(int i=0;i<v.GetArrayLength();i+=3)list.Add((v[i].GetDouble(),v[i+2].GetDouble()));
 for(int i=0;i<t.GetArrayLength();i+=3){double x=0,z=0;for(int j=0;j<3;j++){int k=t[i+j].GetInt32()*3;x+=v[k].GetDouble();z+=v[k+2].GetDouble();}list.Add((x/3,z/3));}return list;
}
int parity=0,routes=0,segments=0;
Test("168 full502 target paths bitwise preserve old adapter",()=>{var p=n168.EntryCandidate;foreach(var t in Targets(b168)){var a=n168.FindPath(p.X,p.Z,t.X,t.Z);var b=old168.FindPath(p.X,p.Z,t.X,t.Z);Need(a is not null&&b is not null&&a.Length==b.Length);for(int i=0;i<a!.Length;i++)Need(a[i].X==b![i].X&&a[i].Y==b[i].Y&&a[i].Z==b[i].Z);parity++;}Need(parity==502);});
Test("170640 realtargets route every segment on original source",()=>{var p=n170.EntryCandidate;Need(n170.TriangleCount==319&&n170.ComponentCount==1);foreach(var t in Targets(b170)){var path=n170.FindPath(p.X,p.Z,t.X,t.Z);Need(path is not null);double x=p.X,z=p.Z;foreach(var q in path!){Need(n170.ContainsSegment(x,z,q.X,q.Z)&&n170.TryResolvePointStep(x,z,q.X,q.Z,out _));x=q.X;z=q.Z;segments++;}routes++;}Need(routes==640);});
string mapDir=Path.Combine(root,"map170-render-source-recovery-20261026/overlay/client/assets/maps/10170_dongfanghuazhu");
Test("170 unifiedentry9 realground samples",()=>{Need(n170.EntryCandidate.X==30.81443920597059&&n170.EntryCandidate.Z==15.549697909108614);using var d=NewMapBundleIdentityContract.ParseSidecar(File.ReadAllBytes(Path.Combine(mapDir,"ground.json.gz")));var sampler=SourceGroundSampler.FromJson(d.RootElement);foreach(double dx in new[]{-.05,0,.05})foreach(double dz in new[]{-.05,0,.05}){double x=n170.EntryCandidate.X+dx,z=n170.EntryCandidate.Z+dz;Need(n170.Contains(x,z)&&sampler.TrySampleActorGround(new((float)x,0,(float)z),out _));}});
Test("170 all115 render files match frozen source manifest",()=>{string dir=Path.Combine(root,"map170-render-source-recovery-20261026");byte[] manifest=File.ReadAllBytes(Path.Combine(dir,"manifest.json"));Need(Sha(manifest)=="44ad1bcbb696c89377307199f507b4221f0d293bfa03263ea704fd33d8aed745");using var d=JsonDocument.Parse(manifest);int count=0;foreach(var f in d.RootElement.GetProperty("files").EnumerateArray()){byte[] b=File.ReadAllBytes(Path.Combine(dir,"overlay",f.GetProperty("path").GetString()!));Need(b.Length==f.GetProperty("bytes").GetInt32()&&Sha(b)==f.GetProperty("sha256").GetString());count++;}Need(count==115);});
Test("168 allfrozen overlay and build files unchanged",()=>{using var d=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(task,"inputs/frozen168-before.json")));Need(Sha(File.ReadAllBytes(Path.Combine(old,"manifest.json")))==d.RootElement.GetProperty("manifestSha256").GetString());foreach(var f in d.RootElement.GetProperty("files").EnumerateArray())Need(Sha(File.ReadAllBytes(Path.Combine(root,f.GetProperty("path").GetString()!)))==f.GetProperty("sha256").GetString());});
var result=new{passed=failed.Count==0,checks=passed.Count,failures=failed,parity168Routes=parity,actual170Routes=routes,actual170Segments=segments,productionChanges=false,engineExecuted=false,serverExecuted=false,runtime170Admitted=false};
File.WriteAllText(Path.Combine(task,"results/independent-design-probe.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(result));return failed.Count==0?0:1;
