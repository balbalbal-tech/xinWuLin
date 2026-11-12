using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.World;

if (args.Length != 3) throw new ArgumentException("repo-root expected-inputs report-output");
string repo=Path.GetFullPath(args[0]);
using var pins=JsonDocument.Parse(File.ReadAllBytes(args[1]));
var manifest=pins.RootElement;
var snapshots=new Dictionary<string,byte[]>(StringComparer.Ordinal);
byte[] ReadPin(JsonElement pin)
{
    string relative=pin.GetProperty("repo_path").GetString()!;
    if(relative.Contains("..")||Path.IsPathRooted(relative))throw new InvalidDataException("path_scope");
    string full=Path.GetFullPath(Path.Combine(repo,relative));
    if(!full.StartsWith(repo+Path.DirectorySeparatorChar,StringComparison.Ordinal))throw new InvalidDataException("path_scope");
    var info=new FileInfo(full);if(info.LinkTarget is not null||info.Length>8*1024*1024)throw new InvalidDataException("input_shape");
    byte[] b=File.ReadAllBytes(full);
    if(pin.TryGetProperty("bytes",out var length)&&b.Length!=length.GetInt32())throw new InvalidDataException("input_length");
    if(Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("input_hash");
    snapshots.Add(relative,b);return b;
}
foreach(var pin in manifest.GetProperty("cores").EnumerateArray())ReadPin(pin);
foreach(var pin in manifest.GetProperty("textures").EnumerateArray())ReadPin(pin);
byte[] configBytes=ReadPin(manifest.GetProperty("configuration"));
using(var d=JsonDocument.Parse(configBytes))NewConfiguredWorldNavigationPolicy.RejectDuplicateProperties(d.RootElement);
var config=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(configBytes,NewConfiguredWorldContract.Json)??throw new InvalidDataException("config_null");
if(config.Version!=1||config.Profile!=NewConfiguredWorldContract.Profile||config.OriginalGsPairingRecovered||config.MapIdentityPolicy!="NEW-client-resource-namespace-not-original-GS")throw new InvalidDataException("config_profile");
var row=config.Maps.Single(x=>x.ClientMapId==168);
var use=NewConfiguredWorldNavigationUse.IsolatedMap168PointRoadTest;
string directory="client/assets/maps/"+row.ResourceName+"/";
byte[] map=snapshots[directory+"map.json"],candidate=snapshots[directory+"NEW-navigation168.json"],ground=snapshots[directory+"ground.json.gz"],rendering=snapshots[directory+"rendering.json.gz"];
var checks=new List<string>();
var negatives=new List<object>();
void Pass(string name){checks.Add(name);Console.WriteLine("CHECK "+name);}
void Reject(string name,Action action,string exact)
{
    try{action();}catch(InvalidDataException e) when(e.Message==exact){negatives.Add(new{name,error=e.Message});Pass(name);return;}
    throw new InvalidDataException("negative_did_not_hit_expected_gate:"+name);
}
NewConfiguredWorldNavigationPolicy.ValidateSelection(row,config.Profile,config.UnityRevision);
NewConfiguredWorldNavigationPolicy.RequireRuntimeAdmission(row,use);Pass("explicit_168_selection");
if(!NewConfiguredWorldNavigationUseParser.RequiredRoadMapIds(use).SequenceEqual(new uint[]{168}))throw new InvalidDataException("scope");Pass("exact_168_option_set_not_catalog_admission");
Reject("native_only_rejects",()=>NewConfiguredWorldNavigationPolicy.RequireRuntimeAdmission(row),"configured_world_navigation_NEW168_pending_root_render_and_server_client_engine_acceptance");
Reject("missing_bundle_rejects",()=>NewConfiguredWorldNavigationPolicy.RequireRuntimeAdmission(row with{ExperimentalNavigation=row.ExperimentalNavigation! with{Bundle=null}},use),"configured_world_navigation_NEW168_pending_root_render_and_server_client_engine_acceptance");
string identity=NewConfiguredJsonInput.NavigationIdentity(candidate,false);
void Identity(string expected){if(NewConfiguredJsonInput.NavigationIdentity(candidate,false)!=expected)throw new InvalidDataException("configured_world_navigation_identity_changed");}
Identity(identity);Pass("semantic_identity_self_consistency_not_server_negotiation");
Reject("wrong_expected_identity",()=>Identity(new string('0',64)),"configured_world_navigation_identity_changed");
byte[] Texture(string path)=>snapshots["client/"+path.Replace("res://","")];
var audit=NewConfiguredWorldRoadBundleContract.Verify(row,config.Profile,config.UnityRevision,map,candidate,ground,rendering,Texture);
if(audit.RuntimeAdmitted||audit.TextureCount!=98)throw new InvalidDataException("audit_scope");Pass("four_core_actual_bundle98");
var road=NewConfiguredWorldRoadNavigationAdapter.Compile(row,config.Profile,config.UnityRevision,candidate);
if(road.RuntimeAdmitted||road.IsOriginalNativeNavigation)throw new InvalidDataException("road_scope");Pass("registered_candidate_not_runtime_authority");
var altered=JsonNode.Parse(candidate)!;altered["clientMapId"]=170;
Reject("wrong_registered_map",()=>NewConfiguredWorldRoadNavigationAdapter.Compile(row,config.Profile,config.UnityRevision,JsonSerializer.SerializeToUtf8Bytes(altered)),"NEW-road:registered_map_identity");
using var gd=NewMapBundleIdentityContract.ParseSidecar(ground);
var sampler=SourceGroundSampler.FromJson(gd.RootElement);var entry=road.EntryCandidate;var samples=new List<object>();
var offsets=new[]{(0d,0d),(.05,0d),(-.05,0d),(0d,.05),(0d,-.05),(.05,.05),(.05,-.05),(-.05,.05),(-.05,-.05)};
void Entry9(SourceGroundSampler value,bool record)
{
    foreach(var offset in offsets){double x=entry.X+offset.Item1,z=entry.Z+offset.Item2;
        if(!road.Contains(x,z)||!value.TrySampleActorGround(new((float)x,(float)entry.Y,(float)z),out float y)||!float.IsFinite(y))throw new InvalidDataException("NEW_source_road_entry_real_ground_coverage");
        if(record)samples.Add(new{x,z,inputY=entry.Y,groundY=y});}
}
Entry9(sampler,true);Pass("entry_real_ground9");
var empty=JsonNode.Parse(gd.RootElement.GetRawText())!;empty["shapes"]=new JsonArray();
using(var ed=JsonDocument.Parse(empty.ToJsonString()))Reject("empty_real_ground_rejects",()=>Entry9(SourceGroundSampler.FromJson(ed.RootElement),false),"NEW_source_road_entry_real_ground_coverage");
var wrong=JsonNode.Parse(gd.RootElement.GetRawText())!;wrong["queriesHitBackfaces"]=true;
using(var wd=JsonDocument.Parse(wrong.ToJsonString()))Reject("wrong_ground_policy_rejects",()=>SourceGroundSampler.FromJson(wd.RootElement),"ground_source_query_policy");
var result=new{scope="MAP168_CPU_FOUR_CORE_ENTRY9_ONLY",checks,negatives,samples,audit,sampler.ShapeCount,sampler.SurfaceCount,navigationIdentity=identity,serverNegotiationTested=false,catalogCompiled=false,mapLoaded=false};
using var output=new FileStream(args[2],FileMode.CreateNew);JsonSerializer.Serialize(output,result,new JsonSerializerOptions{WriteIndented=true});
Console.WriteLine("PASS MAP168 CPU FOUR CORE ENTRY9 ONLY");
