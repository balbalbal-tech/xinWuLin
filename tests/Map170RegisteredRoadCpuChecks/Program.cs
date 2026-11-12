using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
if(args.Length!=2)throw new ArgumentException("input manifest and new report");
using var pins=JsonDocument.Parse(File.ReadAllBytes(args[0]));
byte[] Read(string key){var p=pins.RootElement.GetProperty(key);byte[] b=File.ReadAllBytes(p.GetProperty("path").GetString()!);if(b.Length!=p.GetProperty("bytes").GetInt32()||Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=p.GetProperty("sha256").GetString())throw new InvalidDataException("input_pin");return b;}
byte[] cfg=Read("configuration"),nav170=Read("navigation170"),nav168=Read("navigation168");
var c=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(cfg,NewConfiguredWorldContract.Json)!;var row=c.Maps.Single(x=>x.ClientMapId==170);var row168=c.Maps.Single(x=>x.ClientMapId==168);var checks=new List<string>();var negatives=new List<object>();
void Pass(string n){checks.Add(n);Console.WriteLine("CHECK "+n);}
void Need(bool v,string n){if(!v)throw new InvalidDataException(n);Pass(n);}
void Reject<T>(string n,Action action,string exact)where T:Exception{try{action();}catch(T e)when(e.Message==exact){negatives.Add(new{name=n,error=e.Message});Pass(n);return;}throw new InvalidDataException("negative_wrong_or_missing:"+n);}
NewConfiguredWorldNavigationPolicy.ValidateSelection(row,c.Profile,c.UnityRevision);Pass("170_actual_configuration_policy");
var road=NewConfiguredWorldRoadNavigationAdapter.Compile(row,c.Profile,c.UnityRevision,nav170);Need(road.ClientMapId==170&&!road.RuntimeAdmitted&&!road.IsOriginalNativeNavigation,"170_registered_candidate_not_runtime");var entry=road.EntryCandidate;
Need(road.Contains(entry.X,entry.Z)&&road.TryGetHeight(entry.X,entry.Z,out double y)&&double.IsFinite(y)&&y==entry.Y,"170_point_entry_surface_height_not_ground");
Need(road.TryResolvePointStep(entry.X,entry.Z,entry.X,entry.Z,out var point)&&point.X==entry.X&&point.Z==entry.Z,"170_point_self_step");
const string pending="configured_world_navigation_NEW170_pending_root_render_and_server_client_engine_acceptance";
Reject<InvalidDataException>("170_native_only_denied",()=>NewConfiguredWorldNavigationPolicy.RequireRuntimeAdmission(row),pending);
Reject<InvalidDataException>("170_168_only_denied",()=>NewConfiguredWorldNavigationPolicy.RequireRuntimeAdmission(row,NewConfiguredWorldNavigationUse.IsolatedMap168PointRoadTest),pending);
NewConfiguredWorldNavigationPolicy.RequireRuntimeAdmission(row,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest);Pass("170_explicit_pair_policy_only_not_catalog");
const string pointOnly="NEW point-agent only: positive radius and height clearance are not verified.";
Reject<NotSupportedException>("170_positive_radius_rejected",()=>road.Contains(entry.X,entry.Z,.1),pointOnly);
Reject<NotSupportedException>("170_height_clearance_rejected",()=>road.Contains(entry.X,entry.Z,0,true),pointOnly);
var wrong=JsonNode.Parse(nav170)!;wrong["clientMapId"]=168;
Reject<InvalidDataException>("170_wrong_registered_map_rejected",()=>NewConfiguredWorldRoadNavigationAdapter.Compile(row,c.Profile,c.UnityRevision,JsonSerializer.SerializeToUtf8Bytes(wrong)),"NEW-road:registered_map_identity");
Reject<InvalidDataException>("170_wrong_entry_metadata_rejected",()=>NewConfiguredWorldNavigationPolicy.ValidateSelection(row with{ExperimentalNavigation=row.ExperimentalNavigation! with{EntryX=entry.X+.1}},c.Profile,c.UnityRevision),"configured_world_navigation_explicit_pinned_selection_required");
// Owned finite projection is deliberate; never claim it is the full official catalog.
byte[] finite=JsonSerializer.SerializeToUtf8Bytes(c with{Maps=new[]{row168,row}},NewConfiguredWorldContract.Json);var read=new List<uint>();
byte[] Native(NewConfiguredMap _)=>throw new InvalidDataException("unexpected_native_read_in_two_road_fixture");
byte[] Road(NewConfiguredMap r){read.Add(r.ClientMapId);return r.ClientMapId==168?nav168:nav170;}
Reject<InvalidDataException>("two_roads_alone_catalog_requires_native",()=>NewConfiguredWorldCatalog.Compile(finite,Native,Road,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest),"configured_world_no_playable_maps");Need(read.SequenceEqual(new uint[]{168,170}),"catalog_evaluated_both_real_road_inputs");
Reject<InvalidDataException>("catalog_missing170_candidate_rejected",()=>NewConfiguredWorldCatalog.Compile(finite,Native,r=>r.ClientMapId==168?nav168:null!,NewConfiguredWorldNavigationUse.NativeOnly),"configured_world_experimental_candidate_missing");
byte[] single=JsonSerializer.SerializeToUtf8Bytes(c with{Maps=new[]{row}},NewConfiguredWorldContract.Json);
Reject<InvalidDataException>("catalog170_without168_pair_rejected",()=>NewConfiguredWorldCatalog.Compile(single,Native,_=>nav170,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest),"configured_world_road_test_requires_exact_explicit_selection");
using(var output=new FileStream(args[1],FileMode.CreateNew))JsonSerializer.Serialize(output,new{scope="MAP170_REGISTERED_ROAD_CPU_AND_FINITE_CATALOG_NEGATIVES_ONLY",checks,negatives,entry,groundChecked=false,bundleChecked=false,pngDecoded=false,catalogAccepted=false,playerEntry=false,mapLoaded=false,serverNegotiation=false},new JsonSerializerOptions{WriteIndented=true});
Console.WriteLine("PASS MAP170 ROAD CPU FINITE CATALOG NEGATIVES ONLY");
