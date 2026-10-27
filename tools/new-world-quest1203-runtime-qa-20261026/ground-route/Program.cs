using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;

string root=Path.GetFullPath(args[0]);string task=Path.Combine(root,"new-world-quest1201-contact-qa-20261026"),integration=Path.Combine(root,"experimental-road170-profile-integration-20261026");
string cfg=Path.Combine(integration,"overlay/config/configured-world/maps.NEW168-170.v1.json");string assets=Path.Combine(root,"configured-world-client-build-20261026/assets/maps");
byte[] Candidate(NewConfiguredMap m)=>File.ReadAllBytes(m.ClientMapId==168?Path.Combine(root,"experimental-road-profile-integration-20261026/overlay/docs/experimental-road-profile/NEW-navigation168.json"):Path.Combine(root,"map170-road-navigation-20261026/NEW-navigation170.json"));
var catalog=NewConfiguredWorldCatalog.Compile(File.ReadAllBytes(cfg),m=>File.ReadAllBytes(Path.Combine(assets,m.ResourceName,"navigation.json.gz")),Candidate,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest);


var q=Path.Combine(root,"new-world-quest1203-runtime-qa-20261026");
var plan=System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(q,"qa/plan.json")))!;
var options=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true};
var audits=new List<object>();
P Read(System.Text.Json.Nodes.JsonNode node)=>new(node["x"]!.GetValue<double>(),node["z"]!.GetValue<double>());
void Add(string name,System.Text.Json.Nodes.JsonArray route,P start){
 var prior=new List<P>{start};int pairChecks=0;
 for(int index=0;index<route.Count;index++){
  var point=Read(route[index]!);var next=index+1<route.Count?Read(route[index+1]!):point;
  var candidates=new List<P>();
  IEnumerable<P> proposals=index==route.Count-1?new[]{point}:new[]{point}.Concat(new[]{.4,.8,1.2,1.6,2.0,2.4}.SelectMany(radius=>Enumerable.Range(0,16).Select(k=>new P(point.X+radius*Math.Cos(k*Math.PI/8),point.Z+radius*Math.Sin(k*Math.PI/8)))));
  foreach(var candidate in proposals){
   if(!catalog.ContainsSegment(1,candidate.X,candidate.Z,next.X,next.Z))continue;
   if(!prior.All(previous=>catalog.ContainsSegment(1,previous.X,previous.Z,candidate.X,candidate.Z)))continue;
   candidates.Add(candidate);pairChecks+=prior.Count;
  }
  if(candidates.Count==0)throw new Exception("no_pairwise_native_candidate:"+name+":"+index);
  route[index]!["groundCandidates"]=System.Text.Json.JsonSerializer.SerializeToNode(candidates,options);
  prior=candidates;
 }
 audits.Add(new{name,waypoints=route.Count,pairChecks,allAdjacentCandidatePairsOriginalNative=true,selection="read-only projected label+mesh exclusion then ordinary mouse; no product picker changes"});
}
var map=plan["map1"]!;
Add("entry",map["entryToPublisher"]!.AsArray(),new(61.86667251586914,-40.533334732055664));
Add("publisher-verifier",map["publisherToVerifier"]!.AsArray(),Read(map["entryToPublisher"]!.AsArray().Last()!));
var targets=plan["combat"]!["targets"]!.AsArray();var from=Read(map["publisherToVerifier"]!.AsArray().Last()!);
foreach(var target in targets){Add("monster-"+target!["source"]!["spawnId"],target["mouseWaypoints"]!.AsArray(),from);from=Read(target["mouseWaypoints"]!.AsArray().Last()!);}
Add("return",plan["combat"]!["returnToVerifier"]!.AsArray(),from);
from=Read(plan["combat"]!["returnToVerifier"]!.AsArray().Last()!);
foreach(var guideRoute in plan["guide"]!["routes"]!.AsArray()){Add("guide-"+guideRoute!["target"]!["sourceId"],guideRoute["mouseWaypoints"]!.AsArray(),from);from=Read(guideRoute["mouseWaypoints"]!.AsArray().Last()!);}
File.WriteAllText(Path.Combine(q,"qa/plan.json"),plan.ToJsonString(options)+"\n");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_PURE_ALL_ADJACENT_CANDIDATE_SEGMENTS_NATIVE",routes=audits,engineStarted=false},options));
record P(double X,double Z);
