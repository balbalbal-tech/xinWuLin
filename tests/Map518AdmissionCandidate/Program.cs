using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Tools.MapRecovery;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
var root=args[0];
JsonDocument Read(string p)=>p.EndsWith(".gz")?NewMapBundleIdentityContract.ParseSidecar(File.ReadAllBytes(Path.Combine(root,p))):JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,p)));
using var map=Read("tests/Map518ClientRendering/resources/map.json");using var nav=Read("tests/Map518ClientNavigation/resources/navigation.json.gz");using var ground=Read("tests/Map518ClientGround/resources/ground.json.gz");using var render=Read("tests/Map518Animations/resources/rendering.json.gz");using var entry=Read("docs/map518-original-entry-20261108/entry-candidate.json");
var config=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(File.ReadAllBytes(Path.Combine(root,"config/configured-world/maps.v1.json")),NewConfiguredWorldContract.Json)!;
var result=Map518AdmissionCandidate.Validate(map.RootElement,nav.RootElement,ground.RootElement,render.RootElement,entry.RootElement,config);
int checks=1;void Check(bool b){checks++;if(!b)throw new Exception("preflight_test");}
Check(!result.FormalAdmissionAllowed&&!result.OriginalTravelEligibilityVerified&&result.RuntimeMapId==1000518&&result.ResourceId==10518&&result.TeleportPointId==759);
void RejectEntry(Action<JsonNode> change){var n=JsonNode.Parse(entry.RootElement.GetRawText())!;change(n);using var d=JsonDocument.Parse(n.ToJsonString());bool bad=false;try{Map518AdmissionCandidate.Validate(map.RootElement,nav.RootElement,ground.RootElement,render.RootElement,d.RootElement,config);}catch(InvalidDataException){bad=true;}Check(bad);}
RejectEntry(n=>n["teleportPoint"]!["Id"]=518);RejectEntry(n=>n["teleportPoint"]!["map_id"]=108);RejectEntry(n=>n["teleportPoint"]!["z"]=-35.26380157470703);RejectEntry(n=>n["teleportPoint"]!["x"]=42.64350128173828);RejectEntry(n=>n["teleportPoint"]!["y"]=.009411288425326347);RejectEntry(n=>n["sceneInfo"]!["sceneId"]=10518);RejectEntry(n=>n["sourceWorlddbSha256"]="wrong");RejectEntry(n=>n["travelEligibilityVerified"]=true);
foreach(var row in new[]{config.Maps.Single(x=>x.ClientMapId==518) with{Availability=NewConfiguredWorldContract.NavigationReady},config.Maps.Single(x=>x.ClientMapId==518) with{RuntimeMapId=518},config.Maps.Single(x=>x.ClientMapId==518) with{EntryX=result.X,EntryZ=result.Z}}){var changed=config with{Maps=config.Maps.Select(x=>x.ClientMapId==518?row:x).ToArray()};bool bad=false;try{Map518AdmissionCandidate.Validate(map.RootElement,nav.RootElement,ground.RootElement,render.RootElement,entry.RootElement,changed);}catch(InvalidDataException){bad=true;}Check(bad);}
void RejectNavigation(Action<JsonNode> change){var n=JsonNode.Parse(nav.RootElement.GetRawText())!;change(n);using var d=JsonDocument.Parse(n.ToJsonString());bool bad=false;try{Map518AdmissionCandidate.Validate(map.RootElement,d.RootElement,ground.RootElement,render.RootElement,entry.RootElement,config);}catch(InvalidDataException){bad=true;}Check(bad);}
RejectNavigation(n=>n["navigation"]!["spawn"]![0]=26.0);RejectNavigation(n=>n["navigation"]!["spawnProvenance"]!["teleportPointId"]=518);RejectNavigation(n=>n["navigation"]!["source"]!["sha256"]="wrong");RejectNavigation(n=>n["navigation"]!["source"]!["commit"]=Map518AdmissionCandidate.SchemaRevision);
File.WriteAllText(args[1],JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_ENTRY_PREFLIGHT_FORMAL_ADMISSION_REMAINS_DISABLED",checks,mapOpened=false}));
