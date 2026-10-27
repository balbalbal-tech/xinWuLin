using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;

string root=Path.GetFullPath(args[0]);string task=Path.Combine(root,"new-world-quest1201-contact-qa-20261026"),integration=Path.Combine(root,"experimental-road170-profile-integration-20261026");
string cfg=Path.Combine(integration,"overlay/config/configured-world/maps.NEW168-170.v1.json");string assets=Path.Combine(root,"configured-world-client-build-20261026/assets/maps");
byte[] Candidate(NewConfiguredMap m)=>File.ReadAllBytes(m.ClientMapId==168?Path.Combine(root,"experimental-road-profile-integration-20261026/overlay/docs/experimental-road-profile/NEW-navigation168.json"):Path.Combine(root,"map170-road-navigation-20261026/NEW-navigation170.json"));
var catalog=NewConfiguredWorldCatalog.Compile(File.ReadAllBytes(cfg),m=>File.ReadAllBytes(Path.Combine(assets,m.ResourceName,"navigation.json.gz")),Candidate,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest);

var options=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true};
using var doc=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"new-world-quest1201-interaction-qa-20261026/qa/plan.json")));
P Pos(JsonElement p)=>new(p.GetProperty("x").GetDouble(),p.GetProperty("z").GetDouble());
var points=doc.RootElement.GetProperty("map1").GetProperty("entryToPublisher").EnumerateArray().Select(Pos).Take(71).ToList();
var publisher=Pos(doc.RootElement.GetProperty("map1").GetProperty("publisher").GetProperty("contact"));
var verifier=new P(-26.689899444580078,-27.904599380493164);
List<P> Split(P start,IEnumerable<P> stops){var output=new List<P>();foreach(var stop in stops){double distance=Math.Sqrt(Math.Pow(stop.X-start.X,2)+Math.Pow(stop.Z-start.Z,2));int n=(int)Math.Ceiling(distance/1.2);for(int i=1;i<=n;i++)output.Add(new(start.X+(stop.X-start.X)*i/n,start.Z+(stop.Z-start.Z)*i/n));start=stop;}return output;}
points.AddRange(Split(points[^1],new[]{new P(-18.2774429321289,-30.5),new P(publisher.X,-30.5),publisher}));
var transfer=Split(publisher,new[]{new P(publisher.X,-30.5),new P(verifier.X,-30.5),verifier});
var entry=catalog.Entry(1);P previous=new(entry.X,entry.Z);
foreach(var p in points.Concat(transfer)){if(!catalog.Contains(1,p.X,p.Z)||!catalog.ContainsSegment(1,previous.X,previous.Z,p.X,p.Z))throw new Exception("native_segment_invalid:"+previous+"->"+p);previous=p;}
Console.WriteLine(JsonSerializer.Serialize(new{status="PURE_NATIVE_GROUND_DETOUR_NOT_YET_ACTUAL_PICKING",entryToPublisher=points,publisherToVerifier=transfer,verifierContact=verifier,originalNativeNavigation=true,entryWaypoints=points.Count,transferWaypoints=transfer.Count,engineStarted=false},options));
record P(double X,double Z);
