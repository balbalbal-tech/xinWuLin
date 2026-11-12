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
var checks=new List<string>();var negatives=new List<object>();var observations=new List<object>();
void Pass(string n){checks.Add(n);Console.WriteLine("CHECK "+n);}
void Need(bool v,string n){if(!v)throw new InvalidDataException(n);Pass(n);}
void Reject<T>(string n,Action action,string exact)where T:Exception{try{action();}catch(T e)when(e.Message==exact){negatives.Add(new{name=n,error=e.Message});Pass(n);return;}throw new InvalidDataException("wrong_or_missing_negative:"+n);}
byte[] Native(NewConfiguredMap r)=>r.ClientMapId==8?native8:throw new InvalidDataException("unexpected_native_map");
byte[] Road(NewConfiguredMap r)=>r.ClientMapId switch{168=>nav168,170=>nav170,_=>throw new InvalidDataException("unexpected_road_map")};
Need(rows.Select(x=>x.ClientMapId).SequenceEqual(ids),"finite_three_real_rows");
var catalog=NewConfiguredWorldCatalog.Compile(finite,Native,Road,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest);
var travel=new NewConfiguredWorldTravel(catalog,Array.Empty<NewConfiguredPortal>());
var before=catalog.Entry(8,10,20);var snapshot=before with{};
var selected=travel.Prepare(before,"NEW-guide:8:170",10,20);
var competing=travel.Prepare(before,"NEW-guide:8:168",10,20);
Need(selected.Before==before&&competing.Before==before&&before==snapshot,"competing_prepare_preserves_before");
travel.ValidateCommit(before,selected);travel.ValidateCommit(before,selected);Pass("repeated_validation_is_non_consuming");
travel.ValidateCommit(before,competing);Pass("competing_proposal_valid_before_supplied_transition");
// Discard means drop our reference. It is not a production cancellation operation.
var discarded=travel.Prepare(before,"NEW-guide:8:168",10,20);discarded=null;
travel.ValidateCommit(before,selected);travel.ValidateCommit(before,competing);
Need(before==snapshot,"discard_has_no_side_effect_on_other_proposals");
// Local supplied state only: no Store or real trip occurred.
var supplied=selected.After;
Need(supplied==catalog.Entry(170,11,21),"supplied_post_state_matches_selected_after");
Reject<InvalidOperationException>("selected_old_proposal_rejected",()=>travel.ValidateCommit(supplied,selected),"configured_world_travel_commit_stale");
Reject<InvalidOperationException>("competing_old_proposal_rejected",()=>travel.ValidateCommit(supplied,competing),"configured_world_travel_commit_stale");
var back=travel.Prepare(supplied,"NEW-guide:170:8",11,21);travel.ValidateCommit(supplied,back);var returned=back.After;
Need(returned.ClientMapId==before.ClientMapId&&returned.RuntimeMapId==before.RuntimeMapId&&returned.X==before.X&&returned.Z==before.Z&&returned.MapEpoch==12&&returned.Revision==22,"aba_same_location_new_scope");
Reject<InvalidOperationException>("aba_original_proposal_rejected",()=>travel.ValidateCommit(returned,selected),"configured_world_travel_commit_stale");
Reject<InvalidOperationException>("aba_competing_proposal_rejected",()=>travel.ValidateCommit(returned,competing),"configured_world_travel_commit_stale");
var fresh=travel.Prepare(returned,"NEW-guide:8:170",12,22);travel.ValidateCommit(returned,fresh);
Need(fresh.After==catalog.Entry(170,13,23),"fresh_proposal_after_aba_valid");
// Isolate same-epoch coordinate inequality from navigation failure.
var roadBefore=catalog.Entry(170,50,60);var roadProposal=travel.Prepare(roadBefore,"NEW-guide:170:8",50,60);var shifted=roadBefore with{X=roadBefore.X+0.05};
bool shiftedContains=catalog.Contains(170,shifted.X,shifted.Z),shiftedSegment=catalog.ContainsSegment(170,shifted.X,shifted.Z,roadBefore.X,roadBefore.Z);
Need(shiftedContains&&shiftedSegment,"shifted_point_navigation_prerequisites");
Reject<InvalidOperationException>("same_scope_changed_coordinate_rejected",()=>travel.ValidateCommit(shifted,roadProposal),"configured_world_travel_commit_stale");
var other=new NewConfiguredWorldTravel(catalog,Array.Empty<NewConfiguredPortal>());
Reject<InvalidOperationException>("different_travel_instance_owner_rejected",()=>other.ValidateCommit(before,selected),"configured_world_travel_commit_stale");
// Framework overflow messages may be localized. Only exact exception type is asserted.
void Overflow(string label,NewConfiguredWorldPosition p){var saved=p with{};try{travel.Prepare(p,"NEW-guide:8:170",p.MapEpoch,p.Revision);}catch(OverflowException){if(p!=saved)throw new InvalidDataException("overflow_mutated_input");negatives.Add(new{name=label,error="OverflowException"});Pass(label);return;}throw new InvalidDataException("missing_overflow");}
Overflow("epoch_overflow_preserves_input",catalog.Entry(8,long.MaxValue,20));
Overflow("revision_overflow_preserves_input",catalog.Entry(8,10,long.MaxValue));
Need(before==snapshot,"original_input_remains_unchanged");
var assembly=typeof(NewConfiguredWorldConfiguration).Assembly;
var loadedShared=new{name=assembly.GetName().Name,mvid=assembly.ManifestModule.ModuleVersionId.ToString(),location=assembly.Location,sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(assembly.Location))).ToLowerInvariant()};
using(var f=new FileStream(args[1],FileMode.CreateNew))JsonSerializer.Serialize(f,new{scope="FINITE_TRAVEL_PROPOSAL_LIFECYCLE_CPU_ONLY",checks,negatives,before,suppliedPostState=supplied,returnedPostState=returned,freshAfter=fresh.After,shiftedPoint=shifted,shiftedContains,shiftedSegment,loadedShared,validationOnly=true,suppliedPostStateOnly=true,fullCatalog=false,storePersisted=false,realTravel=false,cancellationApiTested=false,authenticationTested=false,hostStarted=false,playerEntry=false},new JsonSerializerOptions{WriteIndented=true});
Console.WriteLine("PASS FINITE TRAVEL PROPOSAL LIFECYCLE CPU ONLY");
