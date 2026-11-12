using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
if(args.Length!=2)throw new ArgumentException("input manifest / new report");
using var pins=JsonDocument.Parse(File.ReadAllBytes(args[0]));
byte[] Read(string key){var p=pins.RootElement.GetProperty(key);byte[] b=File.ReadAllBytes(p.GetProperty("path").GetString()!);if(b.Length!=p.GetProperty("bytes").GetInt32()||Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=p.GetProperty("sha256").GetString())throw new InvalidDataException("input_pin");return b;}
byte[] configBytes=Read("configuration"),native8=Read("native8"),nav168=Read("navigation168"),nav170=Read("navigation170");
var full=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(configBytes,NewConfiguredWorldContract.Json)!;
uint[] ids={8,168,170};var rows=ids.Select(id=>full.Maps.Single(x=>x.ClientMapId==id)).ToArray();
byte[] finite=JsonSerializer.SerializeToUtf8Bytes(full with{Maps=rows},NewConfiguredWorldContract.Json);
var checks=new List<string>();var negatives=new List<object>();var transitions=new List<object>();
void Pass(string n){checks.Add(n);Console.WriteLine("CHECK "+n);}
void Need(bool v,string n){if(!v)throw new InvalidDataException(n);Pass(n);}
void Reject<T>(string n,Action action,string exact)where T:Exception{try{action();}catch(T e)when(e.Message==exact){negatives.Add(new{name=n,error=e.Message});Pass(n);return;}throw new InvalidDataException("wrong_or_missing_negative:"+n);}
byte[] Native(NewConfiguredMap r)=>r.ClientMapId==8?native8:throw new InvalidDataException("unexpected_native_map");
byte[] Road(NewConfiguredMap r)=>r.ClientMapId switch{168=>nav168,170=>nav170,_=>throw new InvalidDataException("unexpected_road_map")};
Need(rows.Select(x=>x.ClientMapId).SequenceEqual(ids),"owned_three_row_projection_not_full_catalog");
var native=NewConfiguredWorldCatalog.Compile(finite,Native,Road,NewConfiguredWorldNavigationUse.NativeOnly);
Need(native.PlayableMaps.Select(x=>x.ClientMapId).SequenceEqual(new uint[]{8}),"native_only_one_playable");
Need(native.ExperimentalNavigationCandidates.Select(x=>x.ClientMapId).SequenceEqual(new uint[]{168,170}),"native_only_two_evaluation_candidates");
var nativeTravel=new NewConfiguredWorldTravel(native,Array.Empty<NewConfiguredPortal>());
Need(nativeTravel.Portals.Count==0,"native_only_no_guide_edges");
Reject<InvalidDataException>("native_only_170_not_playable",()=>native.RequirePlayable(170),"configured_world_map_unavailable");
var catalog=NewConfiguredWorldCatalog.Compile(finite,Native,Road,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest);
Need(catalog.PlayableMaps.Select(x=>x.ClientMapId).SequenceEqual(ids)&&!catalog.OriginalGsPairingRecovered,"explicit_pair_three_playable_not_full_catalog");
var travel=new NewConfiguredWorldTravel(catalog,Array.Empty<NewConfiguredPortal>());
var expectedKeys=ids.SelectMany(a=>ids.Where(b=>b!=a).Select(b=>$"NEW-guide:{a}:{b}")).Order().ToArray();
Need(travel.Portals.Count==6&&travel.Portals.All(x=>x.Available&&x.Code=="")&&travel.Portals.Select(x=>x.Portal.Key).Order().SequenceEqual(expectedKeys),"six_actual_new_guide_edges");
foreach(uint from in ids)foreach(uint to in ids.Where(x=>x!=from))
{
 var before=catalog.Entry(from,10,20);var copy=before with{};var proposal=travel.Prepare(before,$"NEW-guide:{from}:{to}",10,20);var target=catalog.Entry(to,11,21);
 if(proposal.Before!=before||proposal.After!=target)throw new InvalidDataException("actual_transition_position");travel.ValidateCommit(before,proposal);
 if(before!=copy)throw new InvalidDataException("input_position_mutated");transitions.Add(new{from,to,before=proposal.Before,after=proposal.After});Pass($"prepare_validate_{from}_to_{to}");
}
var start=catalog.Entry(8,30,40);var outbound=travel.Prepare(start,"NEW-guide:8:170",30,40);travel.ValidateCommit(start,outbound);
var inbound=travel.Prepare(outbound.After,"NEW-guide:170:8",31,41);travel.ValidateCommit(outbound.After,inbound);
Need(inbound.After==catalog.Entry(8,32,42)&&start==catalog.Entry(8,30,40),"round_trip_epoch_revision_without_persistence");
Reject<InvalidOperationException>("stale_epoch_rejected",()=>travel.Prepare(start,"NEW-guide:8:170",29,40),"configured_world_travel_stale_scope");
Reject<InvalidOperationException>("stale_revision_rejected",()=>travel.Prepare(start,"NEW-guide:8:170",30,39),"configured_world_travel_stale_scope");
var other=new NewConfiguredWorldTravel(catalog,Array.Empty<NewConfiguredPortal>());
Reject<InvalidOperationException>("foreign_owner_rejected",()=>other.ValidateCommit(start,outbound),"configured_world_travel_commit_stale");
Reject<InvalidOperationException>("changed_current_rejected",()=>travel.ValidateCommit(start with{Revision=41},outbound),"configured_world_travel_commit_stale");
Reject<InvalidOperationException>("wrong_source_rejected",()=>travel.Prepare(start,"NEW-guide:170:8",30,40),"configured_world_travel_source_scope");
Reject<InvalidOperationException>("unknown_portal_rejected",()=>travel.Prepare(start,"NEW-missing-guide",30,40),"configured_world_travel_portal_unavailable");
var entry170=catalog.Entry(170,50,60);var far=entry170 with{X=entry170.X+2.25};
bool contactContains=catalog.Contains(170,far.X,far.Z),contactSegment=catalog.ContainsSegment(170,far.X,far.Z,entry170.X,entry170.Z);
Need(contactContains&&contactSegment,"actual_far_point_still_navigable");
Reject<InvalidOperationException>("outside_contact_rejected",()=>travel.Prepare(far,"NEW-guide:170:8",50,60),"configured_world_travel_portal_contact_required");
byte[] missing170=JsonSerializer.SerializeToUtf8Bytes(full with{Maps=rows.Where(x=>x.ClientMapId!=170).ToArray()},NewConfiguredWorldContract.Json);
Reject<InvalidDataException>("incomplete_pair_rejected",()=>NewConfiguredWorldCatalog.Compile(missing170,Native,Road,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest),"configured_world_road_test_requires_exact_explicit_selection");
var sharedAssembly=typeof(NewConfiguredWorldConfiguration).Assembly;
var loadedShared=new{name=sharedAssembly.GetName().Name,mvid=sharedAssembly.ManifestModule.ModuleVersionId.ToString(),location=sharedAssembly.Location,sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(sharedAssembly.Location))).ToLowerInvariant()};
using(var f=new FileStream(args[1],FileMode.CreateNew))JsonSerializer.Serialize(f,new{scope="FINITE_REAL_NATIVE8_ROAD168_170_CATALOG_TRAVEL_CPU_ONLY",checks,negatives,projectedIds=ids,nativeOnlyPlayable=new uint[]{8},explicitPairPlayable=ids,guideKeys=expectedKeys,transitions,roundTrip=new{before=start,after=inbound.After},contactProbe=far,contactContains,contactSegment,loadedShared,fullCatalog=false,storePersisted=false,hostStarted=false,networkTested=false,playerEntry=false,nativeEngine=false},new JsonSerializerOptions{WriteIndented=true});
Console.WriteLine("PASS FINITE MIXED CATALOG TRAVEL CPU ONLY");
